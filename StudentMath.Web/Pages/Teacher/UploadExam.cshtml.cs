using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Enum;
using System.Security.Claims;
using StudentMath.Application.Common;

namespace StudentMath.Web.Pages.Teacher
{
    [Authorize(Roles = "Teacher")]
    public class UploadExamModel : PageModel
    {
        private readonly IExamProcessingService _examProcessingService;

        public UploadExamModel(IExamProcessingService examProcessingService)
        {
            _examProcessingService = examProcessingService;
        }

        [BindProperty]
        public IFormFile XmlFile { get; set; } = default!;

        public IReadOnlyList<TaskResultDto> TaskResults { get; private set; } = [];

        public async Task<IActionResult> OnPostAsync()
        {
            var teacherId = User.FindFirstValue("TeacherId");

            using var reader = new StreamReader(XmlFile.OpenReadStream());
            var xmlContent = await reader.ReadToEndAsync();

            var exams = await _examProcessingService.ProcessXml(
                xmlContent,
                Guid.Parse(teacherId!),
                ExamProcessingMode.Persist);

            if (!exams.IsSuccess)
            {
                ModelState.AddModelError("test", exams.Error);
                return Page();
            }

            TaskResults = exams.Value.SelectMany(e => e.TaskResults).ToList();

            return Page();
        }
    }
}
