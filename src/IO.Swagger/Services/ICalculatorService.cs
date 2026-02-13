namespace IO.Swagger.Services
{
    public interface ICalculatorService
    {
        decimal Execute(decimal n1, decimal n2, string operation);
    }
}
