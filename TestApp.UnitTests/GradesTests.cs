using NUnit.Framework;

namespace TestApp.UnitTests;

public class GradesTests
{
    [Test]
    public void Test_GradeAsWords_ReturnsCorrectString()
    {
        // Arrange
        double grade = 4.50;
        string expectedResult = "Very Good";

        // Act
        string result = Grades.GradeAsWords(grade);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
    [Test]
    public void Test_GradeAsWords_ReturnsCorrectString_EdgeCases()
    {
        // Arrange
        int grade = 8;
        string expected = "Invalid!";

        // Act
        string result = Grades.GradeAsWords(grade);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
