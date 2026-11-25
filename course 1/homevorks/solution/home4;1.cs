using System;

class Program
{
    static void Main()
    {
        
        int[] grades = { 4, 5, 3, 5, 2, 4, 5 }; 

        
        int sum = 0;
        int countFives = 0;
        int countTwos = 0;

        
        foreach (int grade in grades)
        {
            sum += grade;

            if (grade == 5)
                countFives++;
            else if (grade == 2)
                countTwos++;
        }

       
        double average = (double)sum / grades.Length;

        
        Console.WriteLine("Оценки за неделю: " + string.Join(", ", grades));
        Console.WriteLine($"Средний балл: {average:F2}"); 
        Console.WriteLine($"Количество пятёрок: {countFives}");
        Console.WriteLine($"Количество двоек: {countTwos}");

        Console.ReadKey(); 
    }
}
