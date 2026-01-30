using StudentMath.Application.Interfaces;
using StudentMath.Application.Services;
using StudentMath.Infrastructure.Math;
using StudentMath.Infrastructure.Xml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();

builder.Services.AddScoped<IExamGradingService, ExamGradingService>();
builder.Services.AddScoped<IMathEvaluator, MathEvaluator>();
builder.Services.AddScoped<IXmlExamParser, XmlExamParser>();
builder.Services.AddScoped<IExamProcessingService, ExamProcessingService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Map routes
app.MapRazorPages(); 
app.MapControllers(); 

app.Run();
