using IO.Swagger.Services;

namespace CalcTests
{
    public class CalculatorTests
    {
        private readonly CalculatorService _service = new();

        [Fact]
        public void Execute_Addition_ReturnsCorrectSum()
        {
            //Arrange
            string operation = "add";

            //Act
            var result = _service.Execute(5, 10, operation);

            //Assert
            Assert.Equal(15, result);
        }

        [Fact]
        public void Execute_OperationNotFound_ThrowsException()
        {
            string operation = "boo";
            Assert.Throws<ArgumentException>(() => _service.Execute(10, 2, operation));
        }

        [Fact]
        public void Execute_DivideByZero_ThrowsException()
        {
            string operation = "div";
            Assert.Throws<DivideByZeroException>(() => _service.Execute(10, 0, operation));
        }
    }
}