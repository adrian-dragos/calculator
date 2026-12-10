namespace Calculator;

using System.Text;

internal class InputWriter
{
    private static string _allowedOperations = "+-/*";
    private readonly Stack<char> _roundBrackets = new();

    private int _currentState = 0;

    public string Write()
    {
        StringBuilder input = new();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            WriteIfAllowed(input, key.KeyChar);
        }

        string result = input.ToString();
        
        return result;
    }

    private void WriteIfAllowed(StringBuilder input, char c)
    {
        if (_currentState== 0)
        {
            return;
        }

        if (_currentState== 1)
        {
            return;
        }

        if (_currentState== 2)
        {
            return;
        }

    }
}
