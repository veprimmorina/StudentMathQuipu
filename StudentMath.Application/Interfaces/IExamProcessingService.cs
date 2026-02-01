using StudentMath.Application.DTO;

namespace StudentMath.Application.Interfaces
{
    public interface IExamProcessingService
    {
        Task<List<ExamResultDto>> ProcessXml(string xmlContent, int? teacherId);
    }
}
