using System;
using System.Threading;
using System.Diagnostics;

namespace l_2_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Thread newThrd = Thread.CurrentThread;
            int pid = Process.GetCurrentProcess().Id;

            Console.WriteLine($"Процес {pid}: Початковий пріоритет = {newThrd.Priority}");

            // Демонстрація зміни пріоритетів
            ThreadPriority[] priorities = { ThreadPriority.Lowest, ThreadPriority.Normal, ThreadPriority.Highest };

            foreach (var p in priorities)
            {
                newThrd.Priority = p;
                Console.WriteLine($"\n[Процес {pid}] Змінено пріоритет на: {newThrd.Priority}");

                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"[Процес {pid}] Виконання на рівні {newThrd.Priority}... крок {i}");
                    Thread.Sleep(300);
                }
            }

            Console.WriteLine("\nРоботу з пріоритетами завершено.");
            Console.ReadKey();
        }
    }
}