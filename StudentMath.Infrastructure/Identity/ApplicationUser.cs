using Microsoft.AspNetCore.Identity;

namespace StudentMath.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public int? StudentId { get; set; }

        public int? TeacherId { get; set; }
    }
}
