namespace StudentMath.Domain.Entities
{
    public class Exam
    {
        public string Id { get; set; } = default!;
        public List<MathTask> Tasks { get; set; } = new();
    }
}
