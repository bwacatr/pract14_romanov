using System;
using System.Collections;

namespace pract14_romanov
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {


                int n = 0;

                do
                {
                    Console.WriteLine("Введите значение n, которое больше 0");
                    n = int.Parse(Console.ReadLine());
                }
                while (n < 1);

                Stack stack = new Stack();

                for (int i = 1; i <= n; i++)
                {
                    stack.Push(i);
                }

                Console.WriteLine($"Размерность стека: {stack.Count}");
                Console.WriteLine($"Верхний элемент стека: {stack.Peek()}");
                Console.WriteLine($"Размерность стека: {stack.Count}");
                Console.Write($"Содержимое стека = ");

                foreach (var item in stack)
                {
                    Console.Write(item + " ");
                }

                stack.Clear();

                Console.WriteLine($"\n Новая размерность стека: {stack.Count}");
            }
            catch
            {
                Console.WriteLine("Неверный тип данных");
            }
        }
    }
}
