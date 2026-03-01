using System.Net.NetworkInformation;

while (true)
{
    double num1 = GetNumber("Enter First Number: ");
    double num2 = GetNumber("Enter Second Number: ");
    string choice = GetOperation();

    double result = Calculate(num1, num2, choice);

    Console.WriteLine($"Resulte: {result}");

    Console.WriteLine();
    Console.Write("Run again? (y/n): ");
    if ((Console.ReadLine() ?? "").ToLower() != "y")
        break;
}

static double GetNumber(string message)
{
    while (true)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? "";

        if (double.TryParse(input, out double number))
            return number;

        Console.WriteLine("Invalid Number. Try again.");   
    }
}

static string GetOperation()
{
    Console.WriteLine();
    Console.WriteLine("Choose Operation:");
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Subtract");
    Console.WriteLine("3. Multiply");
    Console.WriteLine("4. Divide");

    Console.Write("Enter Choice (1-4): ");
    return Console.ReadLine() ?? "";
}

static double Calculate(double num1, double num2, string choice)
{
    if (choice == "1")
        return num1 + num2;

    if (choice == "2")
        return num1 - num2;

    if (choice == "3")
        return num1 * num2;

    if (choice == "4")
    {
        if (num2 == 0)
        {
            Console.WriteLine("Cannot Divide by Zero!");
            return 0;
        }

        return num1 / num2;
    }

    Console.WriteLine("Invalid Choice.");
    return 0;
}