using Microsoft.Extensions.Logging;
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

        public ExamProcessingService(
            IXmlExamParser xmlParser,
            IExamGradingService gradingService,
            IGenericRepository<Student> studentRepo,
            IGenericRepository<Exam> examRepo,
            ILogger<ExamProcessingService> logger)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
            _studentRepo = studentRepo;
            _examRepo = examRepo;
            _logger = logger;
        }

        public async Task<List<ExamResultDto>> ProcessXml(string xmlContent, Guid? teacherId, ExamProcessingMode mode)
        {
            try
            {
                _logger.LogInformation("Starting XML processing.");

                var studentsFromXml = _xmlParser.Parse(xmlContent);
                var examEntities = new List<Exam>();
                var newStudents = new List<Student>();
                var newExams = new List<Exam>();

                var studentsFromDb = new Dictionary<int, Student>();
                if (mode == ExamProcessingMode.Persist)
                {
                    studentsFromDb = (await _studentRepo.GetAllAsync())
                        .ToDictionary(s => s.XmlId);
                }

                foreach (var studentXml in studentsFromXml)
                {
                    var student = EnsureStudentExists(studentXml, teacherId, mode, studentsFromDb, newStudents);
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
                    _logger.LogInformation("Saved {NewStudents} students and {NewExams} exams to database.", newStudents.Count, newExams.Count);
                }

                _logger.LogInformation("Finished XML processing.");
                return examEntities.Select(MapExamToDto).ToList();
            }
            catch (DomainValidationException dex)
            {
                _logger.LogWarning(dex, "Domain validation failed while processing XML.");
                throw; 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while processing XML.");
                throw new ApplicationException("An error occurred while processing the exam XML.", ex);
            }
        }


        #region Private Helpers

        private Student EnsureStudentExists(
            dynamic studentXml,
            Guid? teacherId,
            ExamProcessingMode mode,
            Dictionary<int, Student> studentsFromDb,
            List<Student> newStudents)
        {
            if (studentsFromDb.TryGetValue(studentXml.XmlId, out Student student))
            {
                return student;
            }

            student = new Student
            {
                Id = Guid.NewGuid(),
                XmlId = studentXml.XmlId,
                Name = $"Student {studentXml.XmlId}",
                TeacherId = teacherId
            };

            if (mode == ExamProcessingMode.Persist)
            {
                newStudents.Add(student);
            }

            return student;
        }

        private Exam CreateExam(Student student, dynamic examXml)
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
                exam.Tasks.Add(CreateTaskResult(taskXml, exam.Id));
            }

            return exam;
        }

        private TaskResult CreateTaskResult(dynamic taskXml, Guid examId)
        {
            if (string.IsNullOrWhiteSpace(taskXml.Expression))
            {
                throw new DomainValidationException("Task expression cannot be empty.");
            }

            if (taskXml.ExpectedResult is null)
            {
                throw new DomainValidationException("Task expected result cannot be null.");
            }

            var calculatedResult = _gradingService.GradeTask(taskXml.Expression);

            return new TaskResult
            {
                Id = Guid.NewGuid(),
                ExamId = examId,
                TaskId = taskXml.TaskId.ToString(),
                Expression = taskXml.Expression,
                ExpectedResult = taskXml.ExpectedResult,
                CalculatedResult = calculatedResult,
                IsCorrect = calculatedResult == taskXml.ExpectedResult
            };
        }

        private async Task PersistAsync(List<Student> newStudents, List<Exam> newExams)
        {

            if (newStudents.Count > 0)
            {
                await _studentRepo.AddRangeAsync(newStudents);
            }

            if (newExams.Count > 0)
            {
                await _examRepo.AddRangeAsync(newExams);
            }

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
                    TaskId = t.TaskId,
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
