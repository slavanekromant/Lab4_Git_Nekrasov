namespace Lab1_ConsoleCalc;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Лабораторная работа №1: Консольный калькулятор (Некрасов) ===");
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введите операцию (+, -, *, /): ");
        string op = Console.ReadLine() ?? "+";

        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine() ?? "0");

        double result = op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b,
            _ => 0
        };

        Console.WriteLine($"Результат: {a} {op} {b} = {result}");
    }
}
