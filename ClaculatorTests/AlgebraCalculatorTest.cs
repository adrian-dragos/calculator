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
    [DataRow("1+1", 2.0)]
    [DataRow("1+50+9", 60.0)]
    [DataRow("1+5+5+1+1", 13.0)]
    [DataRow("-100+5+5+1+1", -88.0)]
    public void AlebraCalcualtorAdditionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5-1", 4.0)]
    [DataRow("9-5-1", 3.0)]
    [DataRow("10-2-3", 5.0)]
    [DataRow("20-5-50-5", -40.0)]
    public void AlgebraCalculatorSubtractionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*3", 6.0)]
    [DataRow("200*3*4", 2400.0)]
    [DataRow("5*5*2", 50.0)]
    [DataRow("1*5*500*2", 5000.0)]
    [DataRow("200*344", 68800.0)]
    [DataRow("(-2)*3", -6.0)]
    [DataRow("20*(-3)", -60.0)]
    [DataRow("(-20)*3", -60.0)]
    [DataRow("(-20)*(-3)", 60.0)]
    [DataRow("(-2)*(-3)", 6.0)]
    [DataRow("(-2)*3*4", -24.0)]
    [DataRow("(-1)*5*(-5)*2*(-1)*(-1)", 50.0)]
    public void AlgebraCalculatorMultiplicationSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("6/2", 3.0)]
    [DataRow("10/2", 5.0)]
    [DataRow("15/3", 5.0)]
    [DataRow("20/2/2", 5.0)]
    [DataRow("7/2", 3.5)]
    public void AlgebraCalculatorDivisionSimpleTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2+1*5", 7.0)]
    [DataRow("10-2*3", 4.0)]
    [DataRow("2+3*4-5", 9.0)]
    [DataRow("20/5+3", 7.0)]
    [DataRow("20-12/4", 17.0)]
    [DataRow("2*3+4*5", 26.0)]
    [DataRow("24/4*2", 12.0)]
    [DataRow("24/4/2", 3.0)]
    [DataRow("10-2+3", 11.0)]
    [DataRow("20/5*2+3", 11.0)]
    [DataRow("2+3*4/2-1", 7.0)]
    [DataRow("100-5*6+20/4", 75.0)]
    [DataRow("8*3/4+5*2", 16.0)]
    [DataRow("50/2-3*4+6", 19.0)]
    [DataRow("4*5+18/3-7*2", 12.0)]
    public void AlgebraCalculatorSimpleOrderOfOperationsTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*(1+5)", 30.0)]
    [DataRow("5*(1+5+0)", 30.0)]
    [DataRow("15/(1+2)", 5.0)]
    [DataRow("20/(2/2)", 20.0)]
    [DataRow("7/(1*2)", 3.5)]
    public void AlgebraCalculatorRoundBracketsSimpleTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*(1+5*(1+2))", 32.0)]
    [DataRow("5*(1+4)+3*(4-4)", 25.0)]
    [DataRow("5*(1+4+3*(4-4))", 25.0)]
    public void AlgebraCalculatorRoundBracketsAdvancedTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*-2", -10.0)]
    [DataRow("5*5(-3)", -75.0)]
    [DataRow("2+3-(98-10)*2", -171.0)]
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
