using System.Xml.Linq;
using StudentMath.Application.DTO;
using StudentMath.Application.Enum;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        public async Task<List<ExamResultDto>> ProcessXml(string xmlContent, Guid? teacherId, ExamProcessingMode mode)
        {
            var document = XDocument.Parse(xmlContent);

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
                int xmlId = studentXml.XmlId;

                Student student;

                if (mode == ExamProcessingMode.Persist)
                {
                    if (!studentsFromDb.TryGetValue(xmlId, out student))
                    {
                        student = new Student
                        {
                            Id = Guid.NewGuid(),
                            XmlId = xmlId,
                            Name = $"Student {xmlId}",
                            TeacherId = teacherId ?? Guid.NewGuid() 
                        };

                        await _studentRepo.AddAsync(student);
                        studentsFromDb.Add(xmlId, student);
                    }
                }
                else
                {
                    student = new Student
                    {
                        Id = Guid.NewGuid(),
                        XmlId = xmlId,
                    };
                }

                foreach (var examXml in studentXml.Exams)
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
                        var calculated = _gradingService.GradeTask(taskXml.Expression);

                        exam.Tasks.Add(new TaskResult
                        {
                            Id = Guid.NewGuid(),
                            ExamId = exam.Id,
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
    }
}
