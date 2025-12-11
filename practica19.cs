using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Самад");
            queue.Enqueue("Арсений");
            queue.Enqueue("Никита");
            queue.Enqueue("Кирилл");
            queue.Enqueue("Максим");

            Console.WriteLine("Очередь: " + string.Join(", ", queue));

            while (queue.Count > 0)
            {
                Console.WriteLine("Обслуживаем: " + queue.Dequeue());
            }

            Console.WriteLine("Очередь пуста");
            Console.WriteLine();
            // Задание 2
            Stack<string> stack = new Stack<string>();

            Console.WriteLine("Вводите строки (пустая строка - конец ввода):");
            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                    break;
                stack.Push(input);
            }

            Console.WriteLine("Вывод в обратном порядке:");
            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }
            Console.WriteLine();

            // Задание 3
            HashSet<string> namesSet = new HashSet<string>();

            Console.WriteLine("Вводите имена (пустая строка - конец ввода):");
            while (true)
            {
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                    break;
                namesSet.Add(name);
            }

            var sortedNames = namesSet.OrderBy(n => n);
            Console.WriteLine("Уникальные: " + string.Join(", ", sortedNames));
            Console.WriteLine();

            // Задание 4
            LinkedList<string> history = new LinkedList<string>();

            history.AddLast("google.com");
            history.AddLast("youtube.com");
            history.AddLast("github.com");

            LinkedListNode<string> currentNode = history.Last;

            Console.WriteLine("История: " + string.Join(" → ", history));

            Console.WriteLine("\nКоманда 'back':");
            if (currentNode.Previous != null)
            {
                currentNode = currentNode.Previous;
                Console.WriteLine("Текущая страница: " + currentNode.Value);
            }

            Console.WriteLine("\nЕщё раз 'back':");
            if (currentNode.Previous != null)
            {
                currentNode = currentNode.Previous;
                Console.WriteLine("Текущая страница: " + currentNode.Value);
            }
            Console.WriteLine();

            // Задание 5
            Dictionary<string, bool> cache = new Dictionary<string, bool>();
            Queue<string> cacheOrder = new Queue<string>();

            void AddToCache(string page)
            {
                if (cacheOrder.Count >= 3)
                {
                    string oldest = cacheOrder.Dequeue();
                    cache.Remove(oldest);
                    Console.WriteLine("- удаляется " + oldest);
                }

                cache[page] = true;
                cacheOrder.Enqueue(page);
                Console.WriteLine("+ " + page);
            }

            AddToCache("google.com");
            AddToCache("youtube.com");
            AddToCache("github.com");
            AddToCache("vk.com");

            Console.WriteLine("Текущий кэш: " + string.Join(", ", cacheOrder));

            Console.ReadLine();
        }
    }
}
