using System.Xml.Linq;
using StudentMath.Application.DTO;
using StudentMath.Application.Enum;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Services
{
    public class ExamProcessingService : IExamProcessingService
    {
        private readonly IXmlExamParser _xmlParser;
        private readonly IExamGradingService _gradingService;
        private readonly IGenericRepository<Student> _studentRepo;
        private readonly IGenericRepository<Exam> _examRepo;

        public ExamProcessingService(
            IXmlExamParser xmlParser,
            IExamGradingService gradingService,
            IGenericRepository<Student> studentRepo,
            IGenericRepository<Exam> examRepo)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
            _studentRepo = studentRepo;
            _examRepo = examRepo;
        }

        public async Task<List<ExamResultDto>> ProcessXml(string xmlContent, int? teacherId, ExamProcessingMode mode)
        {
            var document = XDocument.Parse(xmlContent);

            if (teacherId == null)
            {
                var teacherIdAttr = document.Root?.Attribute("ID")?.Value;
                if (!int.TryParse(teacherIdAttr, out var parsedTeacherId))
                    throw new ArgumentException("Teacher ID is missing or invalid.");

                teacherId = parsedTeacherId;
            }

            var studentsFromXml = _xmlParser.Parse(xmlContent);
            var examEntities = new List<Exam>();

            Dictionary<int, Student> studentsFromDb = new();

            if (mode == ExamProcessingMode.Persist)
            {
                studentsFromDb = (await _studentRepo.GetAllAsync())
                    .ToDictionary(s => s.XmlId);
            }

            foreach (var studentXml in studentsFromXml)
            {
                int studentId = studentXml.Id;

                Student student;

                if (mode == ExamProcessingMode.Persist)
                {
                    if (!studentsFromDb.TryGetValue(studentXml.Id, out student))
                    {
                        student = new Student
                        {
                            Name = $"Student {studentXml.Id}",
                            TeacherId = teacherId.Value,
                            XmlId = studentXml.Id
                        };

                        await _studentRepo.AddAsync(student);
                        studentsFromDb.Add(studentXml.Id, student);
                    }
                }
                else
                {
                    student = new Student { XmlId = studentXml.Id };
                }

                foreach (var examXml in studentXml.Exams)
                {
                    var exam = new Exam
                    {
                        Student = student,
                        ExamDate = DateTime.UtcNow
                    };

                    foreach (var taskXml in examXml.Tasks)
                    {
                        var calculated = _gradingService.GradeTask(taskXml.Expression);

                        exam.Tasks.Add(new TaskResult
                        {
                            TaskId = taskXml.TaskId.ToString(), 
                            Expression = taskXml.Expression,
                            ExpectedResult = taskXml.ExpectedResult,
                            CalculatedResult = calculated,
                            IsCorrect = calculated == taskXml.ExpectedResult
                        });
                    }

                    examEntities.Add(exam);

                    if (mode == ExamProcessingMode.Persist)
                    {
                        await _examRepo.AddAsync(exam);
                    }
                }
            }

            if (mode == ExamProcessingMode.Persist)
            {
                await _studentRepo.SaveChangesAsync();
                await _examRepo.SaveChangesAsync();
            }

            return examEntities.Select(MapExamToDto).ToList();
        }

        private ExamResultDto MapExamToDto(Exam exam)
        {
            return new ExamResultDto
            {
                StudentId = exam.Student.Id.ToString(),       
                ExamId = exam.Id.ToString(),                 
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
    }
}
