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
        double result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0, result);
    }


    [TestMethod]
    [DataRow("1+1", 2)]
    [DataRow("1+5+9", 15)]
    [DataRow("1+5+5+1+1", 13)]
    public void AlebraCalcualtorAdditionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5-1", 4)]
    [DataRow("9-5-1", 3)]
    [DataRow("10-2-3", 5)]
    [DataRow("20-5-5-5", 5)]
    public void AlgebraCalculatorSubtractionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*3", 6)]
    [DataRow("2*3*4", 24)]
    [DataRow("5*5*2", 50)]
    [DataRow("1*5*5*2", 50)]
    public void AlgebraCalculatorMultiplicationSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("6/2", 3.0f)]
    [DataRow("10/2", 5.0f)]
    [DataRow("15/3", 5.0f)]
    [DataRow("20/2/2", 5.0f)]
    [DataRow("7/2", 3.5f)]
    public void AlgebraCalculatorDivisionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2+1*5", 7.0f)]
    [DataRow("10-2*3", 4.0f)]
    [DataRow("2+3*4-5", 9.0f)]
    [DataRow("20/5+3", 7.0f)]
    [DataRow("20-12/4", 17.0f)]
    [DataRow("2*3+4*5", 26.0f)]
    [DataRow("24/4*2", 12.0f)]
    [DataRow("24/4/2", 3.0f)]
    [DataRow("10-2+3", 11.0f)]
    [DataRow("20/5*2+3", 11.0f)]
    [DataRow("2+3*4/2-1", 7.0f)]
    [DataRow("100-5*6+20/4", 75.0f)]
    [DataRow("8*3/4+5*2", 16.0f)]
    [DataRow("50/2-3*4+6", 19.0f)]
    [DataRow("4*5+18/3-7*2", 12.0f)]
    public void AlgebraCalculatorSimpleOrderOfOperationsTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*(1+5)", 30.0f)]
    [DataRow("5*(1+5+0)", 30.0f)]
    [DataRow("15/(1+2)", 5.0f)]
    [DataRow("20/(2/2)", 20.0f)]
    [DataRow("7/(1*2)", 3.5f)]
    public void AlgebraCalculatorRoundBracketsSimpleTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*(1+5*(1+2))", 32.0f)]
    [DataRow("5*(1+4)+3*(4-4)", 15.0f)]
    [DataRow("5*(1+4+3*(4-4))", 40.0f)]
    public void AlgebraCalculatorRoundBracketsAdvancedTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*-2", -10.0f)]
    [DataRow("5*5(-3)", -75.0f)]
    [DataRow("2+3-(98-10)*2", -171)]
    public void AlgebraCalculatorSpecialTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5+10/0")]
    [DataRow("10/0+5")]
    public void DevideByZeroExceptionTest(string input)
    {
        // Arrange

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => AlgebraCalculator.Calculate(input));
    }

    [TestMethod]
    [DataRow("10/0")]
    [DataRow("10/(0)")]
    public void DevideByZeroInfinityTest(string input)
    {
        // Act
        double result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(double.PositiveInfinity, result);
    }
}
