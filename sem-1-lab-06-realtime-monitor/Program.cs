using System;

class Program
{
    static int[] cpuHistory = new int[Monitor.HistorySize];
    static int[] ramHistory = new int[Monitor.HistorySize];
    static int[] tempHistory = new int[Monitor.HistorySize];

    static int count = 0;

    static void Main()
    {
        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения нажмите Enter.");

        Console.ReadLine();

        monitor.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }

    static void OnDataReceived(double cpu, double ram, double temperature)
    {
        Monitor.AddValue(cpuHistory, (int)Math.Round(cpu));
        Monitor.AddValue(ramHistory, (int)Math.Round(ram));
        Monitor.AddValue(tempHistory, (int)Math.Round(temperature));

        if (count < Monitor.HistorySize)
        {
            count++;
        }

        DrawScreen();
    }

    static void DrawScreen()
    {
        Console.Clear();

        int last = Monitor.HistorySize - 1;
        int first = Monitor.HistorySize - count;

        Console.WriteLine("МОНИТОРИНГ СЕРВЕРА");
        Console.WriteLine("Измерений: " + count + " из " + Monitor.HistorySize);
        Console.WriteLine();

        Console.WriteLine("Процессор   " + Monitor.RenderGraph(cpuHistory) + "  " + cpuHistory[last] + " %");
        Console.WriteLine("Память      " + Monitor.RenderGraph(ramHistory) + "  " + ramHistory[last] + " %");
        Console.WriteLine("Температура " + tempHistory[last] + " C");

        Console.WriteLine();
        Console.Write("История CPU: ");

        for (int i = first; i < Monitor.HistorySize; i++)
        {
            Console.Write(cpuHistory[i] + " ");
        }

        Console.WriteLine();
        Console.Write("История RAM: ");

        for (int i = first; i < Monitor.HistorySize; i++)
        {
            Console.Write(ramHistory[i] + " ");
        }

        Console.WriteLine();
    }
}
