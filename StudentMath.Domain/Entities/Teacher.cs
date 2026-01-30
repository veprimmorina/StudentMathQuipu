namespace StudentMath.Domain.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
