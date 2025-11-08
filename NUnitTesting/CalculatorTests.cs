using CalculatorNamespace;

namespace NUnitTesting;

[TestFixture]
public class CalculatorTests
{
    [TestCase(1.0, 2.0, '+', 3.0)]
    [TestCase(5.5, 2.5, '-', 3.0)]
    [TestCase(3.0, 4.0, '*', 12.0)]
    [TestCase(9.0, 3.0, '/', 3.0)]
    public void Calculate_ReturnsExpected_ForBasicOperations(double a, double b, char operation, double expected)
    {
        var calc = new Calculator(a, b, operation);
        var result = calc.Calculate();
        Assert.That(result, Is.EqualTo(expected).Within(1e-12));
    }

    [Test]
    public void Calculate_ReturnsNaN_AndWritesError_OnDivideByZero()
    {
        var calc = new Calculator(1.0, 0.0, '/');

        var sw = new StringWriter();

        Console.SetOut(sw);
        var result = calc.Calculate();
        var consoleOutput = sw.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(double.IsNaN(result));
            Assert.That(consoleOutput, Does.Contain("cannot divide by zero"));
        });
    }

    [Test]
    public void Calculate_ReturnsNaN_AndWritesError_OnUnknownOperation()
    {
        var calc = new Calculator(1.0, 2.0, '%');

        var sw = new StringWriter();

        Console.SetOut(sw);
        var result = calc.Calculate();
        var consoleOutput = sw.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(double.IsNaN(result));
            Assert.That(consoleOutput, Does.Contain("unknown operation"));
        });
    }
}