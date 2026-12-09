using System;

class Program
{
    static void Main()
    {
       
        int[] numbers = { 10, 20, 30, 40, 50 }; 

        Console.Write("Прямой порядок: ");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine(); 

        Console.Write("Обратный порядок: ");
        for (int i = numbers.Length - 1; i >= 0; i--)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine();

        Console.ReadKey(); 
    }
}
