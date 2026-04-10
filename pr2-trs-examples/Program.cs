using System;
using System.Threading;
using System.Diagnostics;

namespace l_2_1_p
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int pid = Process.GetCurrentProcess().Id;
            Console.WriteLine($"[Процес {pid}] Створений і починає роботу...");

            Console.Write($"[Процес {pid}] Прогрес: ");
            for (int i = 1; i <= 15; i++)
            {
                Console.Write(i + " ");
                Thread.Sleep(400); // Затримка, щоб встигнути побачити паралельність
            }

            Console.WriteLine($"\n[Процес {pid}] Роботу завершено. Натисніть клавішу для закриття.");
            Console.ReadKey();
        }
    }
}