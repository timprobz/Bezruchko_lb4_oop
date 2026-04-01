using System;
using System.Linq;

namespace Lab04_Variant2
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("--- Завдання 1: Одновимірний масив ---");

            
            double[] array = { 3.5, -2.1, 0.5, -4.0, 1.2, -0.8, 2.2 };
            int n = array.Length;
            Console.WriteLine("Початковий масив: " + string.Join(", ", array));

            
            double productPositive = 1;
            bool hasPositive = false;
            foreach (var x in array)
            {
                if (x > 0)
                {
                    productPositive *= x;
                    hasPositive = true;
                }
            }
            Console.WriteLine($"Добуток додатних елементів: {(hasPositive ? productPositive : 0)}");

            
            double minVal = array[0];
            int minIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (array[i] < minVal)
                {
                    minVal = array[i];
                    minIndex = i;
                }
            }

            double sumBeforeMin = 0;
            for (int i = 0; i < minIndex; i++)
            {
                sumBeforeMin += array[i];
            }
            Console.WriteLine($"Сума елементів до мінімального (індекс {minIndex}): {sumBeforeMin}");

            
            for (int i = 0; i < n; i += 2)
            {
                for (int j = i + 2; j < n; j += 2)
                {
                    if (array[i] > array[j])
                    {
                        double temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }
            
            for (int i = 1; i < n; i += 2)
            {
                for (int j = i + 2; j < n; j += 2)
                {
                    if (array[i] > array[j])
                    {
                        double temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }
            Console.WriteLine("Масив після сортування парних/непарних місць: " + string.Join(", ", array));

            Console.WriteLine("\n--- Завдання 2: Двовимірний масив ---");

            
            int[,] matrix = {
                { 10, 11, 12 },
                { 20, 21, 22 },
                { 30, 31, 32 }
            };

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            
            Console.WriteLine("Увесь масив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            
            Console.WriteLine($"Елемент у правому нижньому куті: {matrix[rows - 1, cols - 1]}");

            
            Console.WriteLine($"Елемент у лівому верхньому куті: {matrix[0, 0]}");

            Console.ReadKey();
        }
    }
}
