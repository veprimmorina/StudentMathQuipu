namespace StudentMath.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public int XmlId { get; set; }
        public string Name { get; set; }
        public int? TeacherId { get; set; }
        public Teacher Teacher { get; set; } = default!;
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
