using Calculator;


Console.Write("Enter calculation: ");

InputWriter reader = new();
string input = reader.Write();

Console.WriteLine();
Console.WriteLine($"You entered: {AlgebraCalculator.Calculate(input)}");
