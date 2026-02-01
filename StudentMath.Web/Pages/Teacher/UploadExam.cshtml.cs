using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Infrastructure.Identity;
using StudentMath.Application.Enum;

namespace StudentMath.Web.Pages.Teacher
{
    [Authorize(Roles = "Teacher")]
    public class UploadExamModel : PageModel
    {
        private readonly IExamProcessingService _examProcessingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UploadExamModel(IExamProcessingService examProcessingService, UserManager<ApplicationUser> userManager)
        {
            _examProcessingService = examProcessingService;
            _userManager = userManager;
        }

        [BindProperty]
        public IFormFile? XmlFile { get; set; }

        public List<TaskResultDto>? TaskResults { get; set; }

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

                var user = await _userManager.GetUserAsync(User);
                if (user?.TeacherId == null) return Unauthorized();

                var exams = await _examProcessingService.ProcessXml(xmlContent, user.TeacherId, ExamProcessingMode.Persist);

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
