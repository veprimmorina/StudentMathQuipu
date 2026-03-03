using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Services;
using StudentMath.Infrastructure.Data;
using StudentMath.Infrastructure.Identity;
using StudentMath.Infrastructure.Repositories;
using StudentMath.Infrastructure.Services;
using StudentMath.Infrastructure.Xml;

namespace StudentMath.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddStudentMathServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StudentMathDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.Scan(scan => scan
                .FromAssemblies(typeof(IExamGradingService).Assembly, typeof(StudentMathDbContext).Assembly)
                .AddClasses()
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AppUserClaimsPrincipalFactory>();

            return services;
        }
    }
}
