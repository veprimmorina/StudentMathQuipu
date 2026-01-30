using StudentMath.Application.Interfaces;
using StudentMath.Application.Services;
using StudentMath.Infrastructure.Math;
using StudentMath.Infrastructure.Xml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<IExamGradingService, ExamGradingService>();
builder.Services.AddScoped<IMathEvaluator, MathEvaluator>();
builder.Services.AddScoped<IXmlExamParser, XmlExamParser>();
builder.Services.AddScoped<IExamProcessingService, ExamProcessingService>();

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
