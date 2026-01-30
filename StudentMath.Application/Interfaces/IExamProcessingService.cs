using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IExamProcessingService
    {
        Task<List<Exam>> ProcessXml(string xmlContent);
    }
}
