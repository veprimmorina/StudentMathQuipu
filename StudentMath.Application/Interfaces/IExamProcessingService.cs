using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IExamProcessingService
    {
        List<ExamResult> ProcessXml(string xmlContent);
    }
}
