using Microsoft.AspNetCore.Identity;

namespace StudentMath.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public Guid? StudentId { get; set; }  
        public Guid? TeacherId { get; set; }
    }
}
