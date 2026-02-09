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
        public static IServiceCollection AddStudentMathServices(
    this IServiceCollection services,
    IConfiguration configuration)
        {
            services.AddDbContext<StudentMathDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IXmlSchemaValidator, XmlSchemaValidator>();
            services.AddScoped<IXmlExamParser, XmlExamParser>();

            services.AddScoped<IExamProcessingService, ExamProcessingService>();
            services.AddScoped<IExamGradingService, ExamGradingService>();
            services.AddScoped<ITaskGradingService, TaskGradingService>();
            services.AddScoped<IMathEvaluatorService, MathEvaluatorService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IStudentRepository, StudentRepository>();

            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>,
                AppUserClaimsPrincipalFactory>();

            return services;
        }
    }
}
