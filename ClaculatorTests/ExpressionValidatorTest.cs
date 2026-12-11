using Calculator;

namespace CalculatorTest;

[TestClass]
public class ExpressionValidatorTest
{
    private ExpressionValidator _validator;

    [TestInitialize]
    public void Setup()
    {
        _validator = new ExpressionValidator();
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("1")]
    [DataRow("912")]
    [DataRow("91123512352")]
    [DataRow("-1")]
    [DataRow("+1")]
    [DataRow("+131")]
    [DataRow("-511")]
    [DataRow("(1)")]
    [DataRow("(1+2)")]
    [DataRow("(12+23)")]
    [DataRow("-3+1")]
    [DataRow("-1-(-1+(-3*0))")]
    [DataRow("-1-(-11+(-3*330))")]
    public void ShouldReturnTrue(string input)
    {
        // Arrange

        // Act
        bool result = _validator.Validate(input);

        // Assert
        Assert.AreEqual(true, result);
    }

    [TestMethod]
    [DataRow(")")]
    [DataRow("(")]
    [DataRow("((")]
    [DataRow("*1")]
    [DataRow("/1")]
    [DataRow("1/")]
    [DataRow("1*")]
    [DataRow("1-")]
    [DataRow("-1+")]
    [DataRow("-1+(")]
    [DataRow("-1+)")]
    [DataRow("-1/())")]
    [DataRow("())")]
    [DataRow("()")]
    [DataRow("a1")]
    [DataRow("2a")]
    [DataRow("aaaa")]
    [DataRow("1+2a")]
    [DataRow("1+a2")]
    [DataRow("1.-2")]
    [DataRow("1(3)")]
    [DataRow("(3)1")]
    [DataRow("--1")]
    [DataRow("++1")]
    [DataRow("+/1")]
    [DataRow("1--2")]
    [DataRow("1-+2")]
    [DataRow("1-2--(")]
    [DataRow("1-2--1124")]
    public void ShouldReturnFalse(string input)
    {
        // Arrange

        // Act
        bool result = _validator.Validate(input);

        // Assert
        Assert.AreEqual(false, result);
    }
}
