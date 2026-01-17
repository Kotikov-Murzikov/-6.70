
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());

        
        while (a > 0 && b > 0)
        {
            if (a >= b)
            {
                int c = a / b;
                Console.WriteLine($"Kvadrat {b}*{b}: {c} shtuk");
                a %= b;
            }
            else
            {
                int c = b / a;
                Console.WriteLine($"Kvadrat {a}*{a}: {c} shtuk");
                b %= a;
            }
        }

    }
}