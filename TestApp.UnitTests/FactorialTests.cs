using NUnit.Framework;

namespace TestApp.UnitTests;

public class FactorialTests
{
    [Test]
    public void Test_CalculateFactorial_InputZero_ReturnsOne()
    {
        int number = 0;
        int expected = 1;

        int result = Factorial.CalculateFactorial(number);

        Assert.AreEqual(expected, result);

    }

    [Test]
    public void Test_CalculateFactorial_InputPositiveNumber_ReturnsCorrectFactorial()
    {
        // Arrange
        int number = 5;
        int expected = 120;
        // Act
        int result = Factorial.CalculateFactorial(number);

        //Assert
        Assert.AreEqual(expected, result);
    }
}
