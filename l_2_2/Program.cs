using System;
using System.Diagnostics;
using System.Threading;

namespace l_2_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Process current = Process.GetCurrentProcess();

            Console.WriteLine($"--- Діагностика процесу {current.Id} ---");

            for (int i = 0; i < 10; i++)
            {
                // Оновлення даних про використання пам'яті в реальному часі
                current.Refresh();
                Console.WriteLine($"[{DateTime.Now.ToLongTimeString()}] " +
                    $"Процес: {current.ProcessName}, " +
                    $"Пам'ять: {current.WorkingSet64 / 1024 / 1024} МБ");

                Thread.Sleep(600);
            }

            Console.WriteLine("Діагностику завершено.");
            Console.ReadKey();
        }
    }
}