using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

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

        public List<TaskResult>? TaskResults { get; set; }

        public string? ErrorMessage { get; set; }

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

                var exams = await _examProcessingService.ProcessXml(xmlContent);

                TaskResults = exams.SelectMany(e => e.Tasks).ToList();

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
