using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Enum;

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
        public IFormFile? XmlFile { get; set; }

        public List<TaskResultDto>? TaskResults { get; private set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (XmlFile == null || XmlFile.Length == 0)
            {
                ErrorMessage = "Please select an XML file.";
                return Page();
            }

            try
            {
                string xmlContent;
                using (var reader = new StreamReader(XmlFile.OpenReadStream()))
                {
                    xmlContent = await reader.ReadToEndAsync();
                }

                var teacherIdClaim = User.FindFirst("TeacherId")?.Value;

                var exams = await _examProcessingService.ProcessXml(xmlContent, new Guid(teacherIdClaim!), ExamProcessingMode.Persist);

                TaskResults = exams.SelectMany(e => e.TaskResults).ToList();

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error processing XML: {ex.Message}";
                return Page();
            }
        }
    }
}
