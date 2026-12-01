namespace Lab1_ConsoleCalc;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Лабораторная работа №1: Консольный калькулятор (Некрасов) ===");

        if (!TryReadDouble("Введите первое число: ", out double a)) return;
        Console.Write("Введите операцию (+, -, *, /, ^): ");
        string op = (Console.ReadLine() ?? "+").Trim();
        if (!TryReadDouble("Введите второе число: ", out double b)) return;

        if (op == "/" && b == 0)
        {
            Console.WriteLine("Ошибка: деление на ноль запрещено!");
            return;
        }

        double result = op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b,
            "^" => Math.Pow(a, b),
            _ => throw new InvalidOperationException($"Неизвестная операция: {op}")
        };

        Console.WriteLine($"Результат: {a} {op} {b} = {result:F4}");
    }

    static bool TryReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out value)) return true;
        Console.WriteLine("Ошибка ввода числа.");
        return false;
    }
}
