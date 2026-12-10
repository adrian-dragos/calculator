using Calculator;

namespace ClaculatorTests;

[TestClass]
internal sealed class ExpressionNormalizerTest
{
    [TestMethod]
    [DataRow("1(5)", "1*(5)")]
    [DataRow("(5)1", "(5)*1")]
    [DataRow("2(3+4)", "2*(3+4)")]
    [DataRow("(2+3)4", "(2+3)*4")]
    [DataRow("(2+3)(4+5)", "(2+3)*(4+5)")]
    public void AlgebraCalculatorTestImplicitMultiplication(string expression, string expextedResult)
    {
        // Arrange

        // Act
        string result = ExpressionNormalizer.Normalize(expression);

        // Assert
        Assert.AreEqual(expextedResult, result);
    }

}
