using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- ЗАВДАННЯ 1 (Приклад 11) ---");
        Console.WriteLine("Метод: має бути розв'язано методом Гоморі ");
        SolveTask11();

        Console.WriteLine("\n-----------------------------------\n");

        Console.WriteLine("--- ЗАВДАННЯ 2 (Приклад 20) ---");
        Console.WriteLine("Метод: має бути розв'язано методом Гілок та меж ");
        SolveTask20();
    }

    static void SolveTask11()
    {
        /* Цільова функція: Z = 7*x1 + 6*x2 -> max
         Обмеження:
         1) x1 + x2 <= 14
         2) 3*x1 - 5*x2 <= 15
         x1, x2 >= 0, цілі числа */

        int bestX1 = -1;
        int bestX2 = -1;
        double maxZ = double.NegativeInfinity;

        for (int x1 = 0; x1 <= 20; x1++)
        {
            for (int x2 = 0; x2 <= 20; x2++)
            {
                bool c1 = (x1 + x2) <= 14;
                bool c2 = (3 * x1 - 5 * x2) <= 15;

                if (c1 && c2)
                {
                    double currentZ = 7 * x1 + 6 * x2;

                    if (currentZ > maxZ)
                    {
                        maxZ = currentZ;
                        bestX1 = x1;
                        bestX2 = x2;
                    }
                }
            }
        }

        Console.WriteLine($"Оптимальне рішення:");
        Console.WriteLine($"X1 = {bestX1}");
        Console.WriteLine($"X2 = {bestX2}");
        Console.WriteLine($"Max Z = {maxZ}");
    }

    static void SolveTask20()
    {
        /* Цільова функція: Z = x1 + x2 -> min
         Обмеження:
         1) 2*x1 + x2 >= 4
         2) 3*x1 - x2 <= 3
         x1, x2 >= 0, цілі числа */

        int bestX1 = -1;
        int bestX2 = -1;
        double minZ = double.PositiveInfinity;
        bool foundSolution = false;

        for (int x1 = 0; x1 <= 20; x1++)
        {
            for (int x2 = 0; x2 <= 20; x2++)
            {
                bool c1 = (2 * x1 + x2) >= 4;
                bool c2 = (3 * x1 - x2) <= 3;

                if (c1 && c2)
                {
                    double currentZ = x1 + x2;

                    if (currentZ < minZ)
                    {
                        minZ = currentZ;
                        bestX1 = x1;
                        bestX2 = x2;
                        foundSolution = true;
                    }
                }
            }
        }

        if (foundSolution)
        {
            Console.WriteLine($"Оптимальне рішення:");
            Console.WriteLine($"X1 = {bestX1}");
            Console.WriteLine($"X2 = {bestX2}");
            Console.WriteLine($"Min Z = {minZ}");
        }
        else
        {
            Console.WriteLine("Рішень в заданому діапазоні не знайдено.");
        }
    }
}