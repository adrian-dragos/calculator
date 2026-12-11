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

    try
    {
        ExpressionValidator.Validate(input);
        double result = AlgebraCalculator.Calculate(input);
        Console.WriteLine($"Result: {result}");
    }
    catch (Exception)
    {
        Console.WriteLine($"Result: Error");
    }
}
