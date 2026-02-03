using System.Data;
using StudentMath.Application.Interfaces;

namespace StudentMath.Infrastructure.Services
{
    public class MathEvaluatorService : IMathEvaluatorService
    {
        public decimal Evaluate(string expression)
        {
            var table = new DataTable();
            var result = table.Compute(expression, null);

            return Convert.ToDecimal(result);
        }
    }
}
