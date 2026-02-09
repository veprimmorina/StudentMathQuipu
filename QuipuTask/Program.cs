using Microsoft.AspNetCore.Identity;
using StudentMath.Infrastructure;
using StudentMath.Infrastructure.Data;
using StudentMath.Infrastructure.Identity;
using StudentMath.Infrastructure.Xml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<StudentMathDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddStudentMathServices(builder.Configuration);
builder.Services.Configure<XmlSchemaOptions>(
    builder.Configuration.GetSection("XmlSchema"));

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
