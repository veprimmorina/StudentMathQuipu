namespace StudentMath.Application.DTO.XML
{
    public sealed class ExamXmlDto
    {
        public int XmlId { get; set; }
        public List<TaskXmlDto> Tasks { get; set; } = new();
    }
}
