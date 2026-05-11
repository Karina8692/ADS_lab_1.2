using System;

namespace ADS_Lab_1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random random = new Random();

            Console.Write("Введіть розмір хеш-таблиці: ");
            if (!int.TryParse(Console.ReadLine(), out int tableSize) || tableSize <= 0)
            {
                Console.WriteLine("Помилка: розмір має бути додатнім цілим числом!");
                return;
            }

            HashTableLevel1 table1 = new HashTableLevel1(tableSize);
            HashTableLevel2 table2 = new HashTableLevel2(tableSize);

            Console.WriteLine("\nГенеруємо та вставляємо випадкові вектори...\n");

            for (int i = 0; i < tableSize; i++)
            {
                double x = (random.NextDouble() * 40) - 20;
                double y = (random.NextDouble() * 40) - 20;

                if (Math.Abs(x) < 0.01 && Math.Abs(y) < 0.01)
                {
                    x = 1.0;
                }

                Vector2D vec = new Vector2D(x, y);
                Console.WriteLine($"Згенеровано: {vec} (Ключ: {vec.GetKey()})");

                bool success1 = table1.Insert(vec);
                if (!success1) Console.WriteLine($"   -> Таблиця 1: КОЛІЗІЯ! Елемент не додано.");

                bool success2 = table2.Insert(vec);
                if (!success2) Console.WriteLine($"   -> Таблиця 2: Помилка! Таблиця переповнена.");
            }

            Console.WriteLine("\n======================================================\n");

            table1.PrintTable();
            Console.WriteLine();
            table2.PrintTable();

            Console.ReadLine();
        }
    }
}