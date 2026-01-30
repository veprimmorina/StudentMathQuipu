using System.Data;
using System.Text.RegularExpressions;
using StudentMath.Application.Interfaces;

namespace StudentMath.Infrastructure.Math
{
    public class MathEvaluator : IMathEvaluator
    {
        public decimal Evaluate(string expression)
        {
            var table = new DataTable();
            var result = table.Compute(expression, null);

            return Convert.ToDecimal(result);
        }
    }
}
