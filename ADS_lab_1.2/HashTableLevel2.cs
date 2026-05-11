using System;

namespace ADS_Lab_1_2
{
    class HashTableLevel2
    {
        private Vector2D[] table;
        private int size;

        public HashTableLevel2(int size)
        {
            this.size = size;
            table = new Vector2D[size];
        }

        private int HashFunction1(int key)
        {
            return key % size;
        }

        private int HashFunction2(int key)
        {
            int step = 1 + (key % Math.Max(1, size - 1));
            return step;
        }

        public bool Insert(Vector2D vector)
        {
            int key = vector.GetKey();
            int h1 = HashFunction1(key);
            int h2 = HashFunction2(key);

            for (int i = 0; i < size; i++)
            {
                int index = (h1 + i * h2) % size;

                if (table[index] == null)
                {
                    table[index] = vector;
                    return true;
                }
            }

            return false;
        }

        public void PrintTable()
        {
            Console.WriteLine("--- Хеш-таблиця (Рівень 2) ---");
            for (int i = 0; i < size; i++)
            {
                if (table[i] == null)
                {
                    Console.WriteLine($"Позиція [{i,2}]: Порожньо");
                }
                else
                {
                    Console.WriteLine($"Позиція [{i,2}]: Ключ {table[i].GetKey(),3} -> {table[i]}");
                }
            }
        }
    }
}