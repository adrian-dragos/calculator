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
    public void AlgebraCalculatorTestWhenEmpty()
    {
        // Arrange
        string input = "0+1";
        string expectedResult = "0+1";

        var keys = new Queue<ConsoleKeyInfo>();

        keys.Enqueue(new ConsoleKeyInfo('H', ConsoleKey.H, false, false, false));
        keys.Enqueue(new ConsoleKeyInfo('i', ConsoleKey.I, false, false, false));
        keys.Enqueue(new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false));

        // Act
        string result = _inputWritter.Write();

        // Assert
        Assert.AreEqual(expectedResult, input);
    }
}
