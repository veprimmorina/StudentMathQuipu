using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Identity;

namespace StudentMath.Infrastructure.Seed
{
    public static class UserSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var teacherRepo = scope.ServiceProvider.GetRequiredService<IGenericRepository<Teacher>>();
            var studentRepo = scope.ServiceProvider.GetRequiredService<IGenericRepository<Student>>();

            var teacherId = await SeedTeacherAsync(userManager, teacherRepo);

            await SeedStudentAsync(userManager, studentRepo, teacherId);
        }


        #region Seed Methods

        private static async Task<Guid> SeedTeacherAsync(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<Teacher> teacherRepo)
        {
            const string email = "teacher@example.com";
            const string password = "Teacher123!";

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                if (existingUser.TeacherId.HasValue)
                {
                    return existingUser.TeacherId.Value;
                }

                throw new InvalidOperationException("Teacher exists but no TeacherId assigned.");
            }

            var teacher = new Teacher
            {
                Name = "Teacher"
            };

            await teacherRepo.AddAsync(teacher);
            await teacherRepo.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                TeacherId = teacher.Id
            };

            await CreateUserWithRoleAsync(userManager, user, password, "Teacher");

            return teacher.Id;
        }


        private static async Task SeedStudentAsync(
            UserManager<ApplicationUser> userManager,
            IGenericRepository<Student> studentRepo,
            Guid teacherId)  
        {
            const string email = "student@example.com";
            const string password = "Student123!";

            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            var student = new Student
            {
                Name = "John Student",
                TeacherId = teacherId,  
                XmlId = 12345
            };

            await studentRepo.AddAsync(student);
            await studentRepo.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                StudentId = student.Id
            };

            await CreateUserWithRoleAsync(userManager, user, password, "Student");
        }


        #endregion

        #region Helpers

        private static async Task CreateUserWithRoleAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string password,
            string role)
        {
            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create user {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await userManager.AddToRoleAsync(user, role);
        }

        #endregion
    }
}