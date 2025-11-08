namespace CalculatorNamespace;

public class Calculator(double a, double b, char operation)
{
    private readonly double A = a;
    private readonly double B = b;
    private readonly char Operation = operation;

    public double Calculate()
    {
        switch (Operation)
        {
            case '+':
                return A + B;
            case '-':
                return A - B;
            case '*':
                return A * B;
            case '/':
                if (B == 0)
                {
                    Console.WriteLine("Error: cannot divide by zero");
                    return double.NaN;
                }
                return A / B;
            default:
                Console.WriteLine("Error: unknown operation");
                return double.NaN;
        }
    }
}
