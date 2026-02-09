using StudentMath.Application.DTO.XML;
using StudentMath.Application.Interfaces;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

public sealed class XmlExamParser : IXmlExamParser
{
    private readonly IXmlSchemaValidator _validator;

    public XmlExamParser(IXmlSchemaValidator validator)
    {
        _validator = validator;
    }

    public TeacherXmlDto Parse(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            throw new XmlException("XML content cannot be empty.");

        _validator.Validate(xmlContent);

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var reader = XmlReader.Create(new System.IO.StringReader(xmlContent), settings);
        var doc = XDocument.Load(reader);

        var teacherEl = doc.Root
            ?? throw new XmlException("Root element missing in XML.");

        var teacherIdAttr = teacherEl.Attribute("ID")
            ?? throw new XmlException("Teacher ID attribute missing.");

        var studentsEl = teacherEl.Element("Students")
            ?? throw new XmlException("Students element missing.");

        var students = studentsEl.Elements("Student")
            .Select(ParseStudent)
            .ToList();

        var duplicateStudents = students.GroupBy(s => s.XmlId)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateStudents != null)
            throw new XmlException($"Duplicate Student ID '{duplicateStudents.Key}' in XML.");

        return new TeacherXmlDto
        {
            XmlId = (int)teacherIdAttr,
            Students = students
        };
    }

    private static StudentXmlDto ParseStudent(XElement studentEl)
    {
        var idAttr = studentEl.Attribute("ID")
            ?? throw new XmlException("Student ID attribute missing.");

        var exams = studentEl.Elements("Exam")
            .Select(ParseExam)
            .ToList();

        var duplicateExams = exams.GroupBy(e => e.XmlId)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateExams != null)
            throw new XmlException($"Duplicate Exam ID '{duplicateExams.Key}' for Student '{idAttr.Value}'.");

        return new StudentXmlDto
        {
            XmlId = (int)idAttr,
            Exams = exams
        };
    }

    private static ExamXmlDto ParseExam(XElement examEl)
    {
        var idAttr = examEl.Attribute("Id")
            ?? throw new XmlException("Exam ID attribute missing.");

        var tasks = examEl.Elements("Task")
            .Select(ParseTask)
            .ToList();

        var duplicateTasks = tasks.GroupBy(t => t.XmlId)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateTasks != null)
            throw new XmlException($"Duplicate Task ID '{duplicateTasks.Key}' in Exam '{idAttr.Value}'.");

        return new ExamXmlDto
        {
            XmlId = (int)idAttr,
            Tasks = tasks
        };
    }

    private static TaskXmlDto ParseTask(XElement taskEl)
    {
        var idAttr = taskEl.Attribute("id")
            ?? throw new XmlException("Task ID attribute missing.");

        var raw = taskEl.Value.Trim();

        var eqIndex = raw.LastIndexOf('=');
        if (eqIndex <= 0 || eqIndex == raw.Length - 1)
            throw new XmlException($"Invalid task format. Expected 'expression = result' but got '{raw}'.");

        var expression = raw[..eqIndex].Trim();
        var resultPart = raw[(eqIndex + 1)..].Trim();

        if (!decimal.TryParse(resultPart, NumberStyles.Number, CultureInfo.InvariantCulture, out var expected))
            throw new XmlException($"Invalid expected result '{resultPart}'.");

        return new TaskXmlDto
        {
            XmlId = (int)idAttr,
            Expression = expression,
            ExpectedResult = expected
        };
    }
}
