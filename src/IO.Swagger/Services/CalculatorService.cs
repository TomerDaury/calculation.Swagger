using System;

namespace IO.Swagger.Services
{
    public class CalculatorService : ICalculatorService
    {
        public decimal Execute(decimal n1, decimal n2, string operation)
        {
            return operation.ToLower() switch
            {
                "add" => n1 + n2,
                "sub" => n1 - n2,
                "mul" => n1 * n2,
                "div" => n2 != 0 ? n1 / n2 : throw new DivideByZeroException("Cannot divide by zero."),
                _ => throw new ArgumentException("Invalid operation type.")
            };
        }
    }
}
