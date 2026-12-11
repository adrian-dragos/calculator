using Calculator;

while (true)
{
    Console.Write("Enter calculation: ");

    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    if (input[0] == 'q')
    {
        break;
    }

    if (!ExpressionValidator.Validate(input))
    {
        Console.WriteLine($"Invalid expression!");
    }
    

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

