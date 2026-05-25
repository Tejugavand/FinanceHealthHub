namespace FinanceApp.UI;

public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔" + new string('═', 48) + "╗");
        Console.WriteLine("║" + title.PadLeft((48 + title.Length) / 2).PadRight(48) + "║");
        Console.WriteLine("╚" + new string('═', 48) + "╝");
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  ✓ " + message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✗ " + message);
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  → " + message);
        Console.ResetColor();
    }

    public static void PrintSeparator()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('─', 46));
        Console.ResetColor();
    }

    public static string ReadInput(string prompt)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  " + prompt + ": ");
        Console.ResetColor();
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string input = ReadInput(prompt);
            if (decimal.TryParse(input, out decimal value))
                return value;
            PrintError("Please enter a valid number.");
        }
    }

    public static void Pause()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n  Press any key to continue...");
        Console.ResetColor();
        Console.ReadKey(true);
    }
}