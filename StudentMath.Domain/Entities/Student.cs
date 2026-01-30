namespace StudentMath.Domain.Entities
{
    public class Student
    {
        public string Id { get; set; } = default!;
        public List<Exam> Exams { get; set; } = new();
    }
}
