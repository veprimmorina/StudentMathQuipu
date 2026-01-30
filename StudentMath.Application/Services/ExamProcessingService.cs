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
        private readonly IGenericRepository<TaskResult> _taskRepo;

        public ExamProcessingService(
            IXmlExamParser xmlParser,
            IExamGradingService gradingService,
            IGenericRepository<Student> studentRepo,
            IGenericRepository<Exam> examRepo,
            IGenericRepository<TaskResult> taskRepo)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
            _studentRepo = studentRepo;
            _examRepo = examRepo;
            _taskRepo = taskRepo;
        }

        public async Task<List<Exam>> ProcessXml(string xmlContent)
        {
            var studentsFromXml = _xmlParser.Parse(xmlContent);
            var examsToReturn = new List<Exam>();

            foreach (var studentXml in studentsFromXml)
            {
                int studentId = int.Parse(studentXml.Id.ToString());

                var dbStudent = await _studentRepo.GetByIdAsync(studentId);
                if (dbStudent == null)
                {
                    dbStudent = new Student
                    {
                        Name = $"Student {studentId}",
                        TeacherId = 2
                    };
                    await _studentRepo.AddAsync(dbStudent);
                }

                foreach (var examXml in studentXml.Exams)
                {
                    var examEntity = new Exam
                    {
                        Student = dbStudent,
                        ExamDate = DateTime.UtcNow
                    };

                    foreach (var taskXml in examXml.Tasks)
                    {
                        decimal calculated = _gradingService.GradeTask(taskXml.Expression, taskXml.ExpectedResult);

                        examEntity.Tasks.Add(new TaskResult
                        {
                            TaskId = taskXml.Id.ToString(), 
                            Expression = taskXml.Expression,
                            ExpectedResult = taskXml.ExpectedResult,
                            CalculatedResult = calculated,
                            IsCorrect = calculated == taskXml.ExpectedResult
                        });
                    }

                    examsToReturn.Add(examEntity);
                    await _examRepo.AddAsync(examEntity);
                }
            }

            await _studentRepo.SaveChangesAsync();
            await _examRepo.SaveChangesAsync();

            return examsToReturn;
        }
    }
}
