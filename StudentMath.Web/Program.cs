using Microsoft.EntityFrameworkCore;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Services;
using StudentMath.Infrastructure.Data;
using StudentMath.Infrastructure.Math;
using StudentMath.Infrastructure.Repositories;
using StudentMath.Infrastructure.Xml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<IExamGradingService, ExamGradingService>();
builder.Services.AddScoped<IMathEvaluator, MathEvaluator>();
builder.Services.AddScoped<IXmlExamParser, XmlExamParser>();
builder.Services.AddScoped<IExamProcessingService, ExamProcessingService>();

builder.Services.AddDbContext<StudentMathDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
