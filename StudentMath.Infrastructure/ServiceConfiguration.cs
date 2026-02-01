using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Services;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Data;
using StudentMath.Infrastructure.Identity;
using StudentMath.Infrastructure.Math;
using StudentMath.Infrastructure.Repositories;
using StudentMath.Infrastructure.Xml;

namespace StudentMath.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddStudentMathServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StudentMathDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IExamGradingService, ExamGradingService>();
            services.AddScoped<IMathEvaluator, MathEvaluator>();
            services.AddScoped<IXmlExamParser, XmlExamParser>();
            services.AddScoped<IExamProcessingService, ExamProcessingService>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IStudentRepository, StudentRepository>();

            return services;
        }
    }
}
