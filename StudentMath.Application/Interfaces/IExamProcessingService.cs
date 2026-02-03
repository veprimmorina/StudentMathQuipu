using StudentMath.Application.Common;
using StudentMath.Application.DTO;
using StudentMath.Application.Enum;

namespace StudentMath.Application.Interfaces
{
    public interface IExamProcessingService
    {
        Task<Result<List<ExamResultDto>>> ProcessXml(string xmlContent, Guid? teacherId, ExamProcessingMode mode);
    }
}
