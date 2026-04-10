using System;
using System.Diagnostics;
using System.Collections.Generic;

namespace l_2_1_m
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Title = "МАЙСТЕР-ПРОЦЕС (Керування)";
            Console.Write("Введіть кількість процесів для запуску (N): ");
            if (!int.TryParse(Console.ReadLine(), out int n)) n = 1;

            string exePath = @"F:\projects\pr2-trs-examples\pr2-trs-examples\bin\Debug\net8.0\l_2_1_p.exe";

            List<Process> activeProcesses = new List<Process>();

            Console.WriteLine($"\nСпроба запустити {n} процесів паралельно...");

            for (int i = 1; i <= n; i++)
            {
                try
                {
                    Process p = new Process();
                    p.StartInfo.FileName = exePath;
                    p.StartInfo.UseShellExecute = true;
                    p.Start();
                    activeProcesses.Add(p);
                    Console.WriteLine($"Успішно запущено процес №{i} (ID: {p.Id})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка запуску: {ex.Message}");
                }
            }

            Console.WriteLine("\nВсі процеси працюють. Очікую завершення всіх вікон...");

            foreach (var p in activeProcesses)
            {
                p.WaitForExit();
                p.Close();
            }

            Console.WriteLine("\nУсі дочірні процеси закінчили роботу.");
            Console.WriteLine("Тепер головний процес може бути завершений.");
            Console.ReadKey();
        }
    }
}