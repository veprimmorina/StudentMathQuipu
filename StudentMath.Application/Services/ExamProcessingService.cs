using Microsoft.Extensions.Logging;
using StudentMath.Application.Common;
using StudentMath.Application.DTO;
using StudentMath.Application.DTO.XML;
using StudentMath.Application.Enum;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Domain.Exceptions;
using System.Xml;
using System.Xml.Schema;

namespace StudentMath.Application.Services
{
    public class ExamProcessingService : IExamProcessingService
    {
        private readonly IXmlExamParser _xmlParser;
        private readonly IExamGradingService _gradingService;
        private readonly IStudentRepository _studentRepo;
        private readonly IGenericRepository<Exam> _examRepo;
        private readonly ILogger<ExamProcessingService> _logger;

        public ExamProcessingService(
            IXmlExamParser xmlParser,
            IExamGradingService gradingService,
            IStudentRepository studentRepo,
            IGenericRepository<Exam> examRepo,
            ILogger<ExamProcessingService> logger)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
            _studentRepo = studentRepo;
            _examRepo = examRepo;
            _logger = logger;
        }

        public async Task<Result<List<ExamResultDto>>> ProcessXml(
            string xmlContent,
            Guid? teacherId,
            ExamProcessingMode mode)
        {
            try
            {
                _logger.LogInformation("Starting XML processing.");

                TeacherXmlDto teacherXml = _xmlParser.Parse(xmlContent);
                List<StudentXmlDto> studentsFromXml = teacherXml.Students;

                var examEntities = new List<Exam>();
                var newStudents = new List<Student>();
                var newExams = new List<Exam>();

                var studentsFromDb = new Dictionary<int, Student>();

                if (mode == ExamProcessingMode.Persist)
                {
                    if (teacherId == null)
                        return Result<List<ExamResultDto>>
                            .Fail("TeacherId must be provided when persisting exams.");

                    var xmlIds = studentsFromXml.Select(s => s.XmlId).ToList();

                    studentsFromDb = (await _studentRepo.GetByXmlIdsAsync(xmlIds))
                        .ToDictionary(s => s.XmlId);
                }

                foreach (var studentXml in studentsFromXml)
                {
                    var student = EnsureStudentExists(
                        studentXml,
                        teacherId,
                        mode,
                        studentsFromDb,
                        newStudents);

                    studentsFromDb[studentXml.XmlId] = student;
                }

                foreach (var studentXml in studentsFromXml)
                {
                    var student = studentsFromDb[studentXml.XmlId];

                    foreach (var examXml in studentXml.Exams)
                    {
                        var exam = CreateExam(student, examXml);

                        examEntities.Add(exam);

                        if (mode == ExamProcessingMode.Persist)
                            newExams.Add(exam);
                    }
                }

                if (mode == ExamProcessingMode.Persist)
                {
                    await PersistAsync(newStudents, newExams);
                    _logger.LogInformation(
                        "Saved {Students} students and {Exams} exams.",
                        newStudents.Count,
                        newExams.Count);
                }

                _logger.LogInformation("Finished XML processing.");

                return Result<List<ExamResultDto>>
                    .Ok(examEntities.Select(MapExamToDto).ToList());
            }
            catch (XmlSchemaValidationException ex)
            {
                _logger.LogWarning(ex, "XML schema validation failed.");
                return Result<List<ExamResultDto>>
                    .Fail($"XML schema validation error: {ex.Message}");
            }
            catch (XmlException ex)
            {
                _logger.LogWarning(ex, "XML parsing/semantic validation failed.");
                return Result<List<ExamResultDto>>
                    .Fail($"Invalid XML content: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while processing XML.");
                return Result<List<ExamResultDto>>
                    .Fail("An unexpected error occurred while processing the exam XML.");
            }
        }

        #region Helpers

        private Student EnsureStudentExists(
            StudentXmlDto studentXml,
            Guid? teacherId,
            ExamProcessingMode mode,
            Dictionary<int, Student> studentsFromDb,
            List<Student> newStudents)
        {
            if (studentsFromDb.TryGetValue(studentXml.XmlId, out var student))
                return student;

            student = new Student
            {
                Id = Guid.NewGuid(),
                XmlId = studentXml.XmlId,
                Name = $"Student {studentXml.XmlId}"
            };

            if (mode == ExamProcessingMode.Persist)
            {
                student.TeacherId = teacherId!.Value;
                newStudents.Add(student);
            }

            return student;
        }

        private Exam CreateExam(Student student, ExamXmlDto examXml)
        {
            var exam = new Exam
            {
                Id = Guid.NewGuid(),
                XmlId = examXml.XmlId,
                Student = student,
                StudentId = student.Id,
                ExamDate = DateTime.UtcNow
            };

            foreach (var taskXml in examXml.Tasks)
            {
                var taskResult = CreateTaskResult(taskXml, exam.Id);

                if (taskResult.IsSuccess)
                    exam.Tasks.Add(taskResult.Value);
            }

            return exam;
        }

        private Result<TaskResult> CreateTaskResult(
            TaskXmlDto taskXml,
            Guid examId)
        {
            if (string.IsNullOrWhiteSpace(taskXml.Expression))
                return Result<TaskResult>.Fail("Task expression cannot be empty.");

            decimal calculatedResult;
            try
            {
                calculatedResult = _gradingService.GradeTask(taskXml.Expression);
            }
            catch (DomainValidationException ex)
            {
                return Result<TaskResult>.Fail(ex.Message);
            }

            return Result<TaskResult>.Ok(new TaskResult
            {
                Id = Guid.NewGuid(),
                ExamId = examId,
                XmlId = taskXml.XmlId,
                Expression = taskXml.Expression,
                ExpectedResult = taskXml.ExpectedResult,
                CalculatedResult = calculatedResult,
                IsCorrect = calculatedResult == taskXml.ExpectedResult
            });
        }

        private async Task PersistAsync(
            List<Student> newStudents,
            List<Exam> newExams)
        {
            if (newStudents.Any())
                await _studentRepo.AddRangeAsync(newStudents);

            if (newExams.Any())
                await _examRepo.AddRangeAsync(newExams);

            await _studentRepo.SaveChangesAsync();
            await _examRepo.SaveChangesAsync();
        }

        private ExamResultDto MapExamToDto(Exam exam)
        {
            return new ExamResultDto
            {
                StudentId = exam.Student.XmlId.ToString(),
                ExamId = exam.XmlId.ToString(),
                TaskResults = exam.Tasks.Select(t => new TaskResultDto
                {
                    TaskId = t.XmlId,
                    Expression = t.Expression,
                    ExpectedResult = t.ExpectedResult,
                    CalculatedResult = t.CalculatedResult,
                    IsCorrect = t.IsCorrect
                }).ToList()
            };
        }

        #endregion
    }
}