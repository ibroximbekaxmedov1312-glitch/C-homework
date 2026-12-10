using System;

class Program
{
    static void Main()
    {
        // 1. Сумма четных элементов массива

        Console.WriteLine("Задание 1");
        Console.Write("Введите размер массива: ");
        int n = int.Parse(Console.ReadLine());

        int[] a = new int[n];
        int sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"a[{i}] = ");
            a[i] = int.Parse(Console.ReadLine());

            if (a[i] % 2 == 0)
            {
                sum += a[i];
            }
        }

        Console.WriteLine("Сумма четных элементов: " + sum);


        // 2. Найти наибольший элемент в массиве

        Console.WriteLine("\nЗадание 2");
        Console.Write("Введите размер массива: ");
        int m = int.Parse(Console.ReadLine());

        int[] b = new int[m];

        for (int i = 0; i < m; i++)
        {
            Console.Write($"b[{i}] = ");
            b[i] = int.Parse(Console.ReadLine());
        }

        int max = b[0];

        for (int i = 1; i < m; i++)
        {
            if (b[i] > max)
            {
                max = b[i];
            }
        }

        Console.WriteLine("Наибольший элемент: " + max);


        // 3. Найти сумму наибольшего и наименьшего элементов массива

        Console.WriteLine("\nЗадание 3");
        Console.Write("Введите размер массива: ");
        int k = int.Parse(Console.ReadLine());

        int[] c = new int[k];

        for (int i = 0; i < k; i++)
        {
            Console.Write($"c[{i}] = ");
            c[i] = int.Parse(Console.ReadLine());
        }

        int maximum = c[0];
        int minimum = c[0];

        for (int i = 1; i < k; i++)
        {
            if (c[i] > maximum)
            {
                maximum = c[i];
            }

            if (c[i] < minimum)
            {
                minimum = c[i];
            }
        }

        Console.WriteLine("Наибольший элемент: " + maximum);
        Console.WriteLine("Наименьший элемент: " + minimum);
        Console.WriteLine("Их сумма: " + (maximum + minimum));
    }
}
