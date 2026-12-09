using Calculator;

namespace ClaculatorTests;

[TestClass]
public sealed class AlgebraCalculatorTest
{
    [TestMethod]
    public void AlgebraCalculatorTestWhenEmpty()
    {
        // Arrange
        string input = "";

        // Act
        float result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0, result);
    }


    [TestMethod]
    [DataRow("1+1", 2)]
    [DataRow("1+5+9", 15)]
    [DataRow("1+5+5+1+1", 13)]
    public void AlebraCalcualtorAdditionSimpleTest(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5-1", 4)]
    [DataRow("9-5-1", 3)]
    [DataRow("10-2-3", 5)]
    [DataRow("20-5-5-5", 5)]
    public void AlgebraCalculatorSubtractionSimpleTest(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*3", 6)]
    [DataRow("2*3*4", 24)]
    [DataRow("5*5*2", 50)]
    [DataRow("1*5*5*2", 50)]
    public void AlgebraCalculatorMultiplicationSimpleTest(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("6/2", 3.0f)]
    [DataRow("10/2", 5.0f)]
    [DataRow("15/3", 5.0f)]
    [DataRow("20/2/2", 5.0f)]
    [DataRow("7/2", 3.5f)]
    public void AlgebraCalculatorDivisionSimpleTest(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [DataRow("5*(1+5)", 15.0f)]
    [DataRow("5*(1+5+0)", 15.0f)]
    [DataRow("15/(1+2)", 3.0f)]
    [DataRow("20/2/2", 5.0f)]
    [DataRow("7/2", 3.5f)]
    public void AlgebraCalculatorBracketsSimpleTests(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [DataRow("2*(1+5*(1+2))", 32.0f)]
    [DataRow("5*(1+4)+3*(4-4)", 15.0f)]
    [DataRow("5*(1+4+3*(4-4))", 40.0f)]
    public void AlgebraCalculatorBracketsAdvancedTests(string input, float expectedResult)
    {
        // Arrange

        // Act
        float actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
