namespace StudentMath.Application.DTO.XML
{
    public sealed class TaskXmlDto
    {
        public int XmlId { get; set; }
        public string Expression { get; set; } = null!;
        public decimal ExpectedResult { get; set; }
    }
}
