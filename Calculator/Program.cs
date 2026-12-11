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

    ExpressionValidator expressionValidator = new();
    if (!expressionValidator.Validate(input))
    {
        Console.WriteLine($"Invalid input. Please write a valid expression!");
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

