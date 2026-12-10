using Calculator;

namespace CalculatorTest;

[TestClass]
internal sealed class ExpressionNormalizerTest
{
    [TestMethod]
    [DataRow("1(5)", "1*(5)")]
    [DataRow("(5)1", "(5)*1")]
    [DataRow("2(3+4)", "2*(3+4)")]
    [DataRow("(2+3)4", "(2+3)*4")]
    [DataRow("(2+3)(4+5)", "(2+3)*(4+5)")]
    public void AlgebraCalculatorTestImplicitMultiplication(string expression, string expectedResult)
    {
        // Arrange

        // Act
        string result = ExpressionNormalizer.Normalize(expression);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }


    [TestMethod]
    [DataRow("1+(5)/", "1+(5)")]
    [DataRow("(5)1-", "(5)*1")]
    [DataRow("2(3+4)*******", "2*(3+4)")]
    [DataRow("(2+3)4/-+", "(2+3)*4")]
    [DataRow("(2+3)(4+5)----", "(2+3)*(4+5)")]
    [DataRow("----", "")]
    public void AlgebraCalculatorTestRemovalOfLastOperation(string expression, string expectedResult)
    {
        // Arrange

        // Act
        string result = ExpressionNormalizer.Normalize(expression);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("(-1", "(-1)")]
    [DataRow("1+(5", "1+(5)")]
    [DataRow("((5+1)-(2+4)", "((5+1)-(2+4))")]
    [DataRow("((5+1)-(2+4", "((5+1)-(2+4))")]
    [DataRow("(5+1)-(2+4", "(5+1)-(2+4)")]
    [DataRow("((2+3)+((4+5)+6", "((2+3)+((4+5)+6))")]
    [DataRow("(2+3)(4+5----", "(2+3)*(4+5)")]
    public void AlgebraCalculatorTestAddMissingBrackets(string expression, string expectedResult)
    {
        // Arrange

        // Act
        string result = ExpressionNormalizer.Normalize(expression);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}
