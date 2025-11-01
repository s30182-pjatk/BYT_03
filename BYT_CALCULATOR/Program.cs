namespace BYT_CALCULATOR;

public class Program
{
    // Valid cases
    
    // Invalid
    // private readonly ICalculator divisionByZero = new Calculator(10, 0, '/');
    // private readonly ICalculator invalidOperation = new Calculator(10, 2, '#');

    // Tests
    [Test]
    public void TestCalculatorSumming()
    {
        ICalculator sum = new Calculator(5, 10, '+');
        Assert.That(sum.GetResult(), Is.EqualTo(15.0).Within(0.001));
    }
    
    [Test]
    public void TestCalculatorSubtracting()
    {
        ICalculator substraction = new Calculator(12, 2, '-');
        Assert.That(substraction.GetResult(), Is.EqualTo(10.0).Within(0.001));
    }

    [Test]
    public void TestCalculatorMultiplying()
    {
        ICalculator multiplication = new Calculator(5, 10, '*');
        Assert.That(multiplication.GetResult(), Is.EqualTo(50.0).Within(0.001));
    }

    [Test]
    public void TestCalculatorDivision()
    {
        ICalculator division = new Calculator(10, 2, '/');
        Assert.That(division.GetResult(), Is.EqualTo(5.0).Within(0.001));

    }

    [Test]
    public void TestCalculatorDivideByZero()
    {
        Assert.Throws<DivideByZeroException>(() => new Calculator(10, 0, '/'));
    }
    
    [Test]
    public void TestCalculatorInvalidOperation()
    {
        Assert.Throws<InvalidOperationException>(() => new Calculator(10, 10, '#'));
    }
    
}