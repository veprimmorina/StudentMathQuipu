using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Identity;
using StudentMath.Application.Interfaces;

namespace StudentMath.Infrastructure.Seed
{
    public static class UserSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var studentRepo = services.GetRequiredService<IGenericRepository<Student>>();
            var teacherRepo = services.GetRequiredService<IGenericRepository<Teacher>>();


            string teacherEmail = "teacher@example.com";
            string teacherPassword = "Teacher123!";

            var teacherUser = await userManager.FindByEmailAsync(teacherEmail);
            if (teacherUser == null)
            {
                var teacherEntity = new Teacher
                {
                    Name = "Teacher",
                };

                await teacherRepo.AddAsync(teacherEntity);
                await teacherRepo.SaveChangesAsync();

                teacherUser = new ApplicationUser
                {
                    UserName = teacherEmail,
                    Email = teacherEmail,
                    TeacherId = teacherEntity.Id
                };

                var result = await userManager.CreateAsync(teacherUser, teacherPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(teacherUser, "Teacher");
                }
            }

            string studentEmail = "student@example.com";
            string studentPassword = "Student123!"; 

            var studentUser = await userManager.FindByEmailAsync(studentEmail);
            if (studentUser == null)
            {
                var studentEntity = new Student
                {
                    Name = "John Student",
                    TeacherId = null 
                };

                await studentRepo.AddAsync(studentEntity);
                await studentRepo.SaveChangesAsync();

                studentUser = new ApplicationUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    StudentId = studentEntity.Id
                };

                var result = await userManager.CreateAsync(studentUser, studentPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "Student");
                }
            }
        }
    }
}
