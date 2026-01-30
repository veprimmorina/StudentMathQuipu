using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Services
{
    public class ExamProcessingService : IExamProcessingService
    {
        private readonly IXmlExamParser _xmlParser;
        private readonly IExamGradingService _gradingService;

        public ExamProcessingService(IXmlExamParser xmlParser, IExamGradingService gradingService)
        {
            _xmlParser = xmlParser;
            _gradingService = gradingService;
        }

        public List<ExamResult> ProcessXml(string xmlContent)
        {
            var students = _xmlParser.Parse(xmlContent);
            var results = new List<ExamResult>();

            foreach (var student in students)
            {
                foreach (var exam in student.Exams)
                {
                    var result = _gradingService.GradeExam(student, exam);
                    results.Add(result);
                }
            }

            return results;
        }
    }
}
