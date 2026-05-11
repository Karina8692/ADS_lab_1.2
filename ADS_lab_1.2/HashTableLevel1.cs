using System;

namespace ADS_Lab_1_2
{
    class HashTableLevel1
    {
        private Vector2D[] table;
        private int size;

        public HashTableLevel1(int size)
        {
            this.size = size;
            table = new Vector2D[size];
        }

        private int HashFunction(int key)
        {
            return key % size;
        }

        public bool Insert(Vector2D vector)
        {
            int key = vector.GetKey();
            int index = HashFunction(key);

            if (table[index] != null)
            {
                return false;
            }

            table[index] = vector;
            return true;
        }

        public void PrintTable()
        {
            Console.WriteLine("--- Хеш-таблиця (Рівень 1) ---");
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