using Calculator;

namespace CalculatorTest;

[TestClass]
internal sealed class InputWriterTest
{
    private InputWriter _inputWritter;

    [TestInitialize]
    public void Setup()
    {
        _inputWritter = new InputWriter();
    }

    [TestMethod]
    [DataRow("0+1", "0+1")]
    [DataRow("0001+1", "1+1")]
    [DataRow("1+2", "1+2")]
    [DataRow("123", "123")]
    [DataRow("-----5", "-5")]
    [DataRow("123/3------5", "123/3-5")]
    [DataRow("0+1-11/1------5", "0+1-11/1-5")]
    [DataRow("00-124/*/*////------566+0000001+0-", "0-124-566+1+0-")]
    [DataRow(")))124-0+0-0/1/1///1", "124-0+0-0/1/1/1")]
    [DataRow("", "")]
    public void AlgebraCalculatorSomeTests(string input, string expectedResult)
    {
        // Arrange

        // Act
        foreach (char c in input)
        {
            _inputWritter.WriteIfAllowed(c);
        }

        string actualResult = _inputWritter.Input.ToString();

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("-1234", "-1234")]
    [DataRow("---1234", "-1234")]
    [DataRow("---0+01", "-0+1")]
    [DataRow("---0+--", "-0-")]
    [DataRow("-+/+1", "-1")]
    [DataRow("-+/+122", "-122")]
    [DataRow("-+/+1))", "-1")]
    [DataRow("-+/+012-2", "-12-2")]
    [DataRow("-+/+0/12-2", "-0/12-2")]
    public void AlgebraCalculatorTests(string input, string expectedResult)
    {
        // Arrange

        // Act
        foreach (char c in input)
        {
            _inputWritter.WriteIfAllowed(c);
        }

        string actualResult = _inputWritter.Input.ToString();

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [DataRow("-1234)", "-1234")]
    [DataRow("1+(", "1+(")]
    [DataRow("1+())))", "1+(")]
    [DataRow("1+(((())", "1+((((")]
    [DataRow("(-1234)", "(-1234)")]
    [DataRow("(5t)", "(5)")]
    [DataRow("((-1234", "((-1234")]
    [DataRow("(((((((---1234)", "(((((((-1234)")]
    [DataRow("((1)+(1-3)+(2", "((1)+(1-3)+(2")]
    public void AlgebraCalculatorBracketsTests(string input, string expectedResult)
    {
        // Arrange

        // Act
        foreach (char c in input)
        {
            _inputWritter.WriteIfAllowed(c);
        }

        string actualResult = _inputWritter.Input.ToString();

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }
}
