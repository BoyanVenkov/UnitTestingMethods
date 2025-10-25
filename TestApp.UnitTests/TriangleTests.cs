using System;
using NUnit.Framework;

namespace TestApp.Tests;

[TestFixture]
public class TriangleTests
{
    [Test]
    public void Test_Size1_ReturnsCorrectTriangle()
    {
        // Arrange
        int size = 1;
        string expected = "1";

        // Act
        string result = Triangle.PrintTriangle(size);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Size2_ReturnsCorrectTriangle()
    {
        // Arrange
        int size = 2;
        string expected = string.Join(Environment.NewLine, new[]
        {
            "1",
            "1 2",
            "1"
        });

        // Act
        string result = Triangle.PrintTriangle(size);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Size3_ReturnsCorrectTriangle()
    {
        // Arrange
        int size = 3;
        string expected = string.Join(Environment.NewLine, new[]
        {
            "1",
            "1 2",
            "1 2 3",
            "1 2",
            "1"
        });

        // Act
        string result = Triangle.PrintTriangle(size);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Size4_ReturnsCorrectTriangle()
    {
        // Arrange
        int size = 4;
        string expected = string.Join(Environment.NewLine, new[]
        {
            "1",
            "1 2",
            "1 2 3",
            "1 2 3 4",
            "1 2 3",
            "1 2",
            "1"
        });

        // Act
        string result = Triangle.PrintTriangle(size);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_Size5_ReturnsCorrectTriangle()
    {
        // Arrange
        int size = 5;
        string expected = string.Join(Environment.NewLine, new[]
        {
            "1",
            "1 2",
            "1 2 3",
            "1 2 3 4",
            "1 2 3 4 5",
            "1 2 3 4",
            "1 2 3",
            "1 2",
            "1"
        });

        // Act
        string result = Triangle.PrintTriangle(size);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}