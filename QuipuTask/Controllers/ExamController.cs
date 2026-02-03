using Microsoft.AspNetCore.Mvc;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Enum;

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
        public async Task<IActionResult> UploadExam([FromBody] UploadExamRequest request)
        {
            var exams = await _processingService.ProcessXml(request.XmlContent, null, ExamProcessingMode.Preview);

            return Ok(exams);
        }

        [HttpPost("uploadFromFile")]
        public async Task<IActionResult> UploadFromFile(IFormFile file)
        {
            string xmlContent;
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            var exams = await _processingService.ProcessXml(xmlContent, null, ExamProcessingMode.Preview);

            return Ok(exams);
        }
    }
}
