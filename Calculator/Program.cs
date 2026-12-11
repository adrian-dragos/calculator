using Calculator;

while (true)
{
    Console.Write("Enter calculation: ");

    InputWriter reader = new();
    string? input = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(input) && input[0] == 'q')
    {
        break;
    }


    Console.WriteLine();
    try
    {
        double result = AlgebraCalculator.Calculate(input);
        Console.WriteLine($"Result: {result}");
    }
    catch (Exception)
    {
        Console.WriteLine($"Result: Error");
    }
}
