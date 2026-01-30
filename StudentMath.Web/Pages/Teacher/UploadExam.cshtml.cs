using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.Interfaces;
using System.Text;

namespace StudentMath.Web.Pages.Teacher
{
    public class UploadExamModel : PageModel
    {
        private readonly IExamProcessingService _processingService;

        public UploadExamModel(IExamProcessingService processingService)
        {
            _processingService = processingService;
        }

        [BindProperty]
        public IFormFile XmlFile { get; set; } = default!;

        public string? StatusMessage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (XmlFile == null || XmlFile.Length == 0)
            {
                StatusMessage = "Please select an XML file.";
                return Page();
            }

            string xmlContent;
            using (var reader = new StreamReader(XmlFile.OpenReadStream(), Encoding.UTF8))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            try
            {
                var results = _processingService.ProcessXml(xmlContent);

                StatusMessage = $"Processed {results?.Count} exams successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }

            return Page();
        }
    }
}
