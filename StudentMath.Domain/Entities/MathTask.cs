namespace StudentMath.Domain.Entities
{
    public class MathTask
    {
        public string Id { get; set; } = default!;
        public string Expression { get; set; } = default!;   
        public decimal ExpectedResult { get; set; }
    }
}
