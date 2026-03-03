using Microsoft.Extensions.Logging;
using StudentMath.Application.Common;
using StudentMath.Application.DTO;
using StudentMath.Application.Enum;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Domain.Exceptions;

namespace StudentMath.Application.Services
{
    public class ExamProcessingService : IExamProcessingService
    {
        private readonly IXmlExamParser _xmlParser;
        private readonly IExamGradingService _gradingService;
        private readonly IGenericRepository<Student> _studentRepo;
        private readonly IGenericRepository<Exam> _examRepo;
        private readonly ILogger<ExamProcessingService> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public ExamProcessingService(
            IXmlExamParser xmlParser,
            IExamGradingService gradingService,
            IGenericRepository<Student> studentRepo,
            IGenericRepository<Exam> examRepo,
            ILogger<ExamProcessingService> logger,
            IUnitOfWork unitOfWork)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
            _studentRepo = studentRepo;
            _examRepo = examRepo;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<ExamResultDto>>> ProcessXml(string xmlContent, Guid? teacherId, ExamProcessingMode mode)
        {
                _logger.LogInformation("Starting XML processing.");

                var studentsFromXml = _xmlParser.Parse(xmlContent);
                var examEntities = new List<Exam>();
                var newStudents = new List<Student>();
                var newExams = new List<Exam>();
                
                var studentsFromDb = new Dictionary<int, Student>();
                if (mode == ExamProcessingMode.Persist)
                {
                    if (teacherId == null)
                    {
                        return Result<List<ExamResultDto>>.Fail("TeacherId must be provided when persisting exams.");
                    }

                    studentsFromDb = (await _studentRepo.GetAllAsync())
                        .ToDictionary(s => s.XmlId);
                }

                foreach (var studentXml in studentsFromXml)
                {
                    var student = EnsureStudentExists(studentXml.XmlId, teacherId, mode, studentsFromDb, newStudents);
                    studentsFromDb[studentXml.XmlId] = student;
                }

                foreach (var studentXml in studentsFromXml)
                {
                    var student = studentsFromDb[studentXml.XmlId];
                    foreach (var examXml in studentXml.Exams)
                    {
                        var exam = CreateExam(student, examXml, out var taskResults);

                        examEntities.Add(exam);

                        if (mode == ExamProcessingMode.Persist)
                        {
                            newExams.Add(exam);
                        }
                    }
                }

                if (mode == ExamProcessingMode.Persist)
                {
                    await PersistAsync(newStudents, newExams);
                    _logger.LogInformation($"Saved {newStudents.Count} students and {newExams.Count} exams to database.");
                }

                _logger.LogInformation("Finished XML processing.");
                return Result<List<ExamResultDto>>.Ok(examEntities.Select(MapExamToDto).ToList());
        }

        #region Private Helpers

        private Student EnsureStudentExists(
            int studentXmlId,
            Guid? teacherId,
            ExamProcessingMode mode,
            Dictionary<int, Student> studentsFromDb,
            List<Student> newStudents)
        {
            if (studentsFromDb.TryGetValue(studentXmlId, out Student student))
            {
                return student;
            }

            student = new Student
            {
                Id = Guid.NewGuid(),
                XmlId = studentXmlId,
                Name = $"Student {studentXmlId}",
                TeacherId = teacherId ?? Guid.Empty
            };

            if (mode == ExamProcessingMode.Persist)
            {
                newStudents.Add(student);
            }

            return student;
        }

        private Exam CreateExam(Student student, dynamic examXml, out List<Result<TaskResult>> taskResults)
        {
            var exam = new Exam
            {
                Id = Guid.NewGuid(),
                XmlId = examXml.XmlId,
                Student = student,
                StudentId = student.Id,
                ExamDate = DateTime.UtcNow
            };

            taskResults = new List<Result<TaskResult>>();

            foreach (var taskXml in examXml.Tasks)
            {
                var taskResult = CreateTaskResult(taskXml, exam.Id);
                taskResults.Add(taskResult);

                if (taskResult.IsSuccess)
                {
                    exam.Tasks.Add(taskResult.Value);
                }
            }

            return exam;
        }

        private Result<TaskResult> CreateTaskResult(dynamic taskXml, Guid examId)
        {
            if (string.IsNullOrWhiteSpace(taskXml.Expression))
            {
                return Result<TaskResult>.Fail("Task expression cannot be empty.");
            }

            if (taskXml.ExpectedResult is null)
            {
                return Result<TaskResult>.Fail("Task expected result cannot be null.");
            }

            decimal calculatedResult;
            try
            {
                calculatedResult = _gradingService.GradeTask(taskXml.Expression);
            }
            catch (DomainValidationException dex)
            {
                return Result<TaskResult>.Fail("Task grading failed: " + dex.Message);
            }

            var taskResult = new TaskResult
            {
                Id = Guid.NewGuid(),
                ExamId = examId,
                XmlId = taskXml.XmlId,
                Expression = taskXml.Expression,
                ExpectedResult = taskXml.ExpectedResult,
                CalculatedResult = calculatedResult,
                IsCorrect = calculatedResult == taskXml.ExpectedResult
            };

            return Result<TaskResult>.Ok(taskResult);
        }

        private async Task PersistAsync(List<Student> newStudents, List<Exam> newExams)
        {
            await _unitOfWork.BeginTransaction();

            try
            {
                if (newStudents.Count > 0)
                {
                    await _studentRepo.AddRangeAsync(newStudents);
                }

                if (newExams.Count > 0)
                {
                    await _examRepo.AddRangeAsync(newExams);
                }

                await _unitOfWork.SaveChanges();
                await _unitOfWork.CommitTransaction();
            }
            catch
            {
                await _unitOfWork.RollBackTransaction();
                throw;
            }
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