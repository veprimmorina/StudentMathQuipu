using StudentMath.Application.DTO;
using StudentMath.Application.Enum;

namespace StudentMath.Application.Interfaces
{
    public interface IExamProcessingService
    {
        Task<List<ExamResultDto>> ProcessXml(string xmlContent, Guid? teacherId, ExamProcessingMode mode);
    }
}
