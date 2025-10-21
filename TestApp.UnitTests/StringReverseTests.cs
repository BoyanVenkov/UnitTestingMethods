using NUnit.Framework;

namespace TestApp.UnitTests;

public class StringReverseTests
{
    [Test]
    public void Test_Reverse_WhenGivenEmptyString_ReturnsEmptyString()
    {
        // Arrange
        string input = "";
        string expected = "";

        // Act
        string reverse = StringReverse.Reverse(input);

        //StringReverse.Reverse(input);

        // Assert
        Assert.AreEqual(expected, reverse);
    }

    [Test]
    public void Test_Reverse_WhenGivenSingleCharacterString_ReturnsSameCharacter()
    {
        //Arrange
        string input = "A";
        string expected = "A";
        //Act
        string result = StringReverse.Reverse(input);
        //Assert
        Assert.AreEqual(expected, result);

    }

    [Test]
    public void Test_Reverse_WhenGivenNormalString_ReturnsReversedString()
    {
        // Arrange
        string inut = "Hello";
        string expected = "olleH";

        // Act
        string result = StringReverse.Reverse(inut);

        //Assert
        Assert.AreEqual(expected, result);

    }
}
