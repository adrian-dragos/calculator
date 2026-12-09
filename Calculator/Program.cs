using Calculator;

//int.TryParse("9236432561", out int a);
//Console.WriteLine(a);

Console.Write("Enter calculation: ");

InputWriter reader = new();
string input = reader.Write();

Console.WriteLine();
Console.WriteLine($"You entered: {AlgebraCalculator.Calculate(input)}");
