namespace StudentMath.Application.DTO.XML
{
    public sealed class TeacherXmlDto
    {
        public int XmlId { get; set; }
        public List<StudentXmlDto> Students { get; set; } = new();
    }
}
