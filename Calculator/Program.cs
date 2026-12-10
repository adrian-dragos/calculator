using Calculator;

while (true)
{
    Console.Write("Enter calculation: ");

    InputWriter reader = new();
    string input = reader.Write();


    string normalizedInput = ExpressionNormalizer.Normalize(input);


    Console.WriteLine();
    try
    {
        double result = AlgebraCalculator.Calculate(normalizedInput);
        Console.WriteLine($"Result: {result}");
    }
    catch (Exception)
    {
        Console.WriteLine($"Result: Error");
    }
}
