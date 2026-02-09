namespace StudentMath.Application.DTO.XML
{
    public sealed class StudentXmlDto
    {
        public int XmlId { get; set; }
        public List<ExamXmlDto> Exams { get; set; } = new();
    }
}
