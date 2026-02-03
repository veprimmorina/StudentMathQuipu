using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using System.Xml.Linq;

namespace StudentMath.Infrastructure.Xml
{
    public class XmlExamParser : IXmlExamParser
    {
        public List<Student> Parse(string xmlContent)
        {
            var document = XDocument.Parse(xmlContent);
            var students = new List<Student>();

            var studentElements = document.Descendants("Student");

            foreach (var studentElement in studentElements)
            {
                var student = new Student
                {
                    XmlId = int.Parse(studentElement.Attribute("ID")!.Value), 
                    Name = $"Student {studentElement.Attribute("ID")!.Value}"
                };

                foreach (var examElement in studentElement.Elements("Exam"))
                {
                    var exam = new Exam
                    {
                        XmlId = int.Parse(examElement.Attribute("Id")!.Value),
                        ExamDate = DateTime.UtcNow,
                        Student = student
                    };

                    foreach (var taskElement in examElement.Elements("Task"))
                    {
                        var taskText = taskElement.Value.Trim();
                        var parts = taskText.Split('=');

                        var taskResult = new TaskResult
                        {
                            XmlId = int.Parse(taskElement.Attribute("id")!.Value),
                            Expression = parts[0].Trim(),
                            ExpectedResult = decimal.Parse(parts[1].Trim())
                        };

                        exam.Tasks.Add(taskResult);
                    }

                    student.Exams.Add(exam);
                }

                students.Add(student);
            }

            return students;
        }
    }
}
