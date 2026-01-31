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

            var studentsFromDb = (await _studentRepo.GetAllAsync())
                .ToDictionary(s => s.Id);

            var newStudents = new List<Student>();
            var examsToInsert = new List<Exam>();

            foreach (var studentXml in studentsFromXml)
            {
                int studentId = int.Parse(studentXml.Id.ToString());

                if (!studentsFromDb.TryGetValue(studentId, out var dbStudent))
                {
                    dbStudent = new Student
                    {
                        Name = $"Student {studentId}",
                        TeacherId = 3
                    };

                    newStudents.Add(dbStudent);
                    studentsFromDb.Add(studentId, dbStudent);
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
                        decimal calculated = _gradingService.GradeTask(
                            taskXml.Expression,
                            taskXml.ExpectedResult
                        );

                        examEntity.Tasks.Add(new TaskResult
                        {
                            TaskId = taskXml.Id.ToString(),
                            Expression = taskXml.Expression,
                            ExpectedResult = taskXml.ExpectedResult,
                            CalculatedResult = calculated,
                            IsCorrect = calculated == taskXml.ExpectedResult
                        });
                    }

                    examsToInsert.Add(examEntity);
                    examsToReturn.Add(examEntity);
                }
            }

            if (newStudents.Count > 0)
            {
                await _studentRepo.AddRangeAsync(newStudents);
            }

            if (examsToInsert.Count > 0)
            {
                await _examRepo.AddRangeAsync(examsToInsert);
            }

            await _studentRepo.SaveChangesAsync();
            await _examRepo.SaveChangesAsync();

            return examsToReturn;
        }
    }
}
