using System.Globalization;
using System.Text.RegularExpressions;
using StudentMath.Application.Interfaces;

namespace StudentMath.Infrastructure.Services
{
    public sealed class MathEvaluatorService : IMathEvaluatorService
    {
        private static readonly Regex ValidExpressionRegex =
            new(@"^[0-9+\-*/().\s]+$", RegexOptions.Compiled);

        public decimal Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Expression cannot be empty.", nameof(expression));

            if (!ValidExpressionRegex.IsMatch(expression))
                throw new InvalidOperationException("Expression contains invalid characters.");

            var tokens = Tokenize(expression);
            var rpn = ConvertToRpn(tokens);
            return EvaluateRpn(rpn);
        }

        private static IEnumerable<string> Tokenize(string expression)
        {
            var matches = Regex.Matches(expression, @"\d+(\.\d+)?|[+\-*/()]");
            return matches.Select(m => m.Value);
        }

        private static Queue<string> ConvertToRpn(IEnumerable<string> tokens)
        {
            var output = new Queue<string>();
            var operators = new Stack<string>();

            foreach (var token in tokens)
            {
                if (IsNumber(token))
                {
                    output.Enqueue(token);
                }
                else if (IsOperator(token))
                {
                    while (operators.Count > 0 &&
                           IsOperator(operators.Peek()) &&
                           Precedence(operators.Peek()) >= Precedence(token))
                    {
                        output.Enqueue(operators.Pop());
                    }

                    operators.Push(token);
                }
                else if (token == "(")
                {
                    operators.Push(token);
                }
                else if (token == ")")
                {
                    while (operators.Peek() != "(")
                        output.Enqueue(operators.Pop());

                    operators.Pop(); 
                }
            }

            while (operators.Count > 0)
                output.Enqueue(operators.Pop());

            return output;
        }

        private static decimal EvaluateRpn(Queue<string> rpn)
        {
            var stack = new Stack<decimal>();

            while (rpn.Count > 0)
            {
                var token = rpn.Dequeue();

                if (IsNumber(token))
                {
                    stack.Push(decimal.Parse(token, CultureInfo.InvariantCulture));
                }
                else
                {
                    var right = stack.Pop();
                    var left = stack.Pop();

                    stack.Push(token switch
                    {
                        "+" => left + right,
                        "-" => left - right,
                        "*" => left * right,
                        "/" => right == 0
                            ? throw new DivideByZeroException()
                            : left / right,
                        _ => throw new InvalidOperationException("Unsupported operator.")
                    });
                }
            }

            return stack.Pop();
        }

        private static bool IsNumber(string token)
            => decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out _);

        private static bool IsOperator(string token)
            => token is "+" or "-" or "*" or "/";

        private static int Precedence(string op)
            => op is "+" or "-" ? 1 : 2;
    }
}
