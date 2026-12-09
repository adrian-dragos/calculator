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
        int result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0, result);
    }
}
