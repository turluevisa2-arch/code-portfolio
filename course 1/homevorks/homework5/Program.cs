using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите выражение в формате: число операция число (например, 5 + 3)");
        Console.WriteLine("Для выхода введите exit");

        while (true)
        {
            Console.Write("Введите выражение (или exit): ");
            string input = Console.ReadLine()?.Trim();

            if (input == null || input.ToLower() == "exit")
                break;

            // разбираем строку на три части: число, знак, число
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
            {
                Console.WriteLine("Ошибка: введите выражение в формате \"5 + 3\"");
                continue;
            }

            bool ok1 = double.TryParse(parts[0], out double a);
            bool ok2 = double.TryParse(parts[2], out double b);
            string op = parts[1];

            if (!ok1 || !ok2)
            {
                Console.WriteLine("Ошибка: некорректные числа");
                continue;
            }

            double result;
            switch (op)
            {
                case "+": result = Add(a, b); break;
                case "-": result = Subtract(a, b); break;
                case "*": result = Multiply(a, b); break;
                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль");
                        continue;
                    }
                    result = Divide(a, b);
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестная операция (доступны +, -, *, /)");
                    continue;
            }

            Console.WriteLine($"Результат: {result}");
        }

        Console.WriteLine("Программа завершена");
    }

    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b) => a / b;
}