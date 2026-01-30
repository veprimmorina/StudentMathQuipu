using Microsoft.AspNetCore.Mvc;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;

namespace QuipuTask.Controllers
{
    [ApiController]
    [Route("api/exams")]
    public class ExamsController : ControllerBase
    {
        private readonly IExamProcessingService _processingService;

        public ExamsController(IExamProcessingService processingService)
        {
            _processingService = processingService;
        }

        [HttpPost("upload")]
        public IActionResult UploadExam([FromBody] UploadExamRequest request)
        {
            var results = _processingService.ProcessXml(request.XmlContent);
            return Ok(results);
        }
    }
}
