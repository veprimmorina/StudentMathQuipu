namespace StudentMath.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();   
        public int XmlId { get; set; }                    
        public string Name { get; set; } = default!;
        public Guid? TeacherId { get; set; }              
        public Teacher Teacher { get; set; } = default!;
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
