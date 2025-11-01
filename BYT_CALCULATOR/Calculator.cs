public interface ICalculator
{
    public double GetResult();
}

public class Calculator: ICalculator
{
    private double a;
    private double b;
    private char operation;
    private double res;

    public Calculator(double a, double b, char operation)
    {
        this.a = a;
        this.b = b;
        this.operation = operation;
        this.res = Calculate();
    }

    private double Calculate()
    {
        switch (operation)
        {
            case '+':
                return a + b;
            case '-':
                return a - b;
            case '*':
                return a * b;
            case '/':
                if (b != 0)
                    return a / b;
                
                throw new DivideByZeroException("Cannot divide by zero!");
            default:
                throw new InvalidOperationException("Invalid operation.");
        }
    }

    public double GetResult()
    {
        return res;
    }
}