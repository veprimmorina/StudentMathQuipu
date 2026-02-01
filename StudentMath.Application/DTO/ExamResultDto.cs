namespace StudentMath.Application.DTO
{
    public class ExamResultDto
    {
        public string StudentId { get; set; }
        public string ExamId { get; set; }
        public List<TaskResultDto> TaskResults { get; set; }
    }
}
