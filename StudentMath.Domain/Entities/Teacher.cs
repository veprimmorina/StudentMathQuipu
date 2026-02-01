namespace StudentMath.Domain.Entities
{
    public class Teacher
    {
        public Guid Id { get; set; } = Guid.NewGuid();   
        public string Name { get; set; } = default!;
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
