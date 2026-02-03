# 📘 StudentMath – Automatic Arithmetic Exam Checking System

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/en-us/) 
[![C#](https://img.shields.io/badge/C%23-10-blueviolet)](https://docs.microsoft.com/en-us/dotnet/csharp/) 
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-orange)](https://www.microsoft.com/en-us/sql-server/) 
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

StudentMath is a **web-based system** that automatically processes and evaluates arithmetic exams provided in XML format. It is designed for teachers, students, and third-party integrations, following **Clean Architecture** and best software engineering practices.

---

## 📖 Table of Contents
- [🚀 Features](#-features)
  - [👩‍🏫 Teacher Features](#-teacher-features)
  - [👨‍🎓 Student Features](#-student-features)
  - [🔌 API / Integration](#-api--integration)
- [🧠 Architecture Highlights](#-architecture-highlights)
- [🏗️ Tech Stack](#-tech-stack)
- [📂 Project Structure](#-project-structure)
- [📄 XML Format (Example)](#-xml-format-example)
- [🔐 Test Credentials](#-test-credentials)
- [🌐 API Usage](#-api-usage)

---

## 🚀 Features

### 👩‍🏫 Teacher Features
- Upload XML files containing multiple students’ exams  
- Automatic evaluation of arithmetic tasks  
- Persistent storage of students, exams, and task results  
- View aggregated statistics per student:  
  - Total exams  
  - Total tasks  
  - Correct tasks  

### 👨‍🎓 Student Features
- View exam results  
- Review each task:  
  - Expression  
  - Expected result  
  - Calculated result  
  - Correct / Incorrect  

### 🔌 API / Integration
- Independent REST API endpoint for third-party systems  
- Supports **preview mode** (no persistence)  
- XML schema source is external and system-agnostic  

---

## 🧠 Architecture Highlights
- Clean Architecture: **Web → Application → Domain → Infrastructure**  
- Independent math evaluation engine  
- Domain validation via custom exceptions  
- Thin controllers / Razor Pages  
- Repository pattern  
- Role-based authorization  

---

## 🏗️ Tech Stack
- ASP.NET Core Razor Pages  
- ASP.NET Identity  
- Entity Framework Core  
- SQL Server  
- Bootstrap  
- REST API  

---

## 📂 Project Structure

├── StudentMath.Web
├── StudentMath.Application
├── StudentMath.Domain
├── StudentMath.Infrastructure
└── StudentMath.Api

---

## 🔐 Test Credentials

### 👩‍🏫 Teacher Account
- **Email:** `teacher@example.com`  
- **Password:** `Teacher123!`  
- **Role:** `Teacher`  

### 👨‍🎓 Student Account
- **Email:** `student@example.com`  
- **Password:** `Student123!`  
- **Role:** `Student`  

---

## 🌐 API Usage

### Upload & Preview Exams (No Persistence)
POST /api/exams/upload

**Request Body:**
```json
{
  "xmlContent": "<Teacher ID='11111'><Students><Student ID='12345'><Exam Id='1'><Task id='1'>2+3/6-4 = 0.5</Task></Exam></Student></Students></Teacher>"
}
```
**Example xml file to test:**
```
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
```

## 🧪 How to Run the Project

```bash
# 1. Clone the repository
git clone https://github.com/your-username/studentmath.git

# 2. Apply database migrations
dotnet ef database update

# 3. Run the solution
dotnet run

