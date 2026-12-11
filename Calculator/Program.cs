using Calculator;

while (true)
{
    Console.Write("Enter calculation: ");

    InputWriter reader = new();
    string input = reader.Write();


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
