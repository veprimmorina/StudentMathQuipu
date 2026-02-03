📘 StudentMath – Automatic Arithmetic Exam Checking System
StudentMath is a web-based system that automatically processes and evaluates arithmetic exams provided in XML format.
It is designed for teachers, students, and third-party integrations, following clean architecture and best software engineering practices.

🚀 Features
👩‍🏫 Teacher Features
  Upload XML files containing multiple students’ exams
  Automatic evaluation of arithmetic tasks
  Persistent storage of students, exams, and task results
  View aggregated statistics per student:
  Total exams
  Total tasks
  Correct tasks

👨‍🎓 Student Features
  View exam results
  Review each task:
  Expression
  Expected result
  Calculated result
  Correct / Incorrect

🔌 API / Integration
  Independent REST API endpoint for third-party systems
  Supports preview mode (no persistence)
  XML schema source is external and system-agnostic

🧠 Architecture Highlights
  Clean Architecture (Web → Application → Domain → Infrastructure)
  Independent math evaluation engine
  Domain validation via custom exceptions
  Thin controllers / Razor Pages
  Repository pattern
  Role-based authorization

🏗️ Tech Stack
  ASP.NET Core
  Razor Pages
  ASP.NET Identity
  Entity Framework Core
  SQL Server
  Bootstrap
  REST API

📂 Project Structure
StudentMath
│
├── StudentMath.Web            
├── StudentMath.Application    
├── StudentMath.Domain         
├── StudentMath.Infrastructure
└── StudentMath.Api                  

📄 XML Format (Example)
<Teacher ID="11111">
  <Students>
    <Student ID="12345">
      <Exam Id="1">
        <Task id="1">2+3/6-4 = 0.5</Task>
        <Task id="2">6*2+3-4 = 11</Task>
        <Task id="3">10-2*3+5 = 9</Task>
      </Exam>
    </Student>
    <Student ID="54321">
      <Exam Id="1">
        <Task id="1">1+1 = 2</Task>
        <Task id="2">5*2-3 = 7</Task>
        <Task id="3">4/2+6 = 8</Task>
      </Exam>
    </Student>
  </Students>
</Teacher>

🔐 Test Credentials
  The system is seeded with test users for easy evaluation.

👩‍🏫 Teacher Account
  Email:    teacher@example.com
  Password: Teacher123!
  Role:     Teacher

👨‍🎓 Student Account
  Email:    student@example.com
  Password: Student123!
  Role:     Student

🌐 API Usage
Upload & Preview Exams (No Persistence)
Endpoint
POST /api/exams/upload

Request Body
{
  "xmlContent": "<Teacher ID='11111'><Students><Student ID='12345'><Exam Id='1'><Task id='1'>2+3/6-4 = 0.5</Task></Exam></Student></Students></Teacher>"
}
