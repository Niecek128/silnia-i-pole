using System;
using System.Numerics;
while (true)
{
    Console.Clear();
    Console.WriteLine("1. Pole figury");
    Console.WriteLine("2. Silnia");
    Console.WriteLine("0. Wyjscie");
    string wybor = Console.ReadLine();
    if (wybor == "0")
    {
        break;
    }
    else if (wybor == "1")
    {
        Console.Clear();
        Console.WriteLine("1. Kwadrat");
        Console.WriteLine("2. Prostokat");
        Console.WriteLine("3. Trojkat");
        string figura = Console.ReadLine();
        if (figura == "1")
        {
            Console.Write("Podaj a ");
            if (double.TryParse(Console.ReadLine(), out double a) && a > 0)
            {
                Console.WriteLine("Pole = " + (a * a));
            }
            else
            {
                Console.WriteLine("Podaj liczbe ");
            }
        }
        else if (figura == "2")
        {
            Console.Write("Podaj a ");
            bool g = double.TryParse(Console.ReadLine(), out double a);
            Console.Write("Podaj b ");
            bool g1 = double.TryParse(Console.ReadLine(), out double b);
            if (g && g1 && a > 0 && b > 0)
            {
                Console.WriteLine("Pole = " + (a * b));
            }
            else
            {
                Console.WriteLine("Podaj liczbę ");
            }
        }
        else if (figura == "3")
        {
            Console.Write("Podaj a");
            bool g = double.TryParse(Console.ReadLine(), out double a);
            Console.Write("Podaj h");
            bool g1 = double.TryParse(Console.ReadLine(), out double h);
            if (g && g1 && a > 0 && h > 0)
            {
                Console.WriteLine("Pole = " + (a * h / 2));
            }
            else
            {
                Console.WriteLine("Podaj liczbe ");
            }
        }
        else
        {
            Console.WriteLine("Wybierz poprawną opcję");
        }
    }
    else if (wybor == "2")
    {
        Console.Clear();
        Console.Write("Podaj liczbe ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
        {
            int silnia = 1;
            for (int i = 1; i <= n; i++)
            {
                silnia = silnia * i;
            }
            Console.WriteLine(silnia);
        }
        else
        {
            Console.WriteLine("Podaj liczbe ");
        }
    }
    else
    {
        Console.WriteLine("Wybierz poprawną opcję ");
    }
    Console.ReadKey();
}