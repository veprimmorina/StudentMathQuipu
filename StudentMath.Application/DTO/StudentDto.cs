namespace StudentMath.Application.DTO
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } 
        public int TotalExams { get; set; }
        public int TotalTasks { get; set; }
        public int CorrectTasks { get; set; }
    }
}
