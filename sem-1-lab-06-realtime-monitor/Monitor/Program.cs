
using System;

internal class Program
{
    private static readonly object ConsoleLock = new object();

    private static void Main(string[] args)
    {
        Monitor monitor = new Monitor();
        ServerMonitor serverMonitor = new ServerMonitor();

        serverMonitor.DataReceived += (cpu, ram, temperature) =>
        {
            OnDataReceived(monitor, cpu, ram, temperature);
        };

        Console.WriteLine("Мониторинг сервера запущен.");
        Console.WriteLine("Нажмите Enter для остановки.");

        serverMonitor.Start();

        Console.ReadLine();

        serverMonitor.Stop();

        Console.WriteLine();
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void OnDataReceived(
        Monitor monitor,
        double cpu,
        double ram,
        double temperature)
    {
        lock (ConsoleLock)
        {
            monitor.AddMeasurement(cpu, ram, temperature);

            Console.WriteLine();
            Console.WriteLine("=== Показатели сервера ===");

            Console.WriteLine($"CPU: {cpu}%");
            Console.WriteLine(monitor.GetCpuGraph());

            Console.WriteLine($"RAM: {ram}%");
            Console.WriteLine(monitor.GetRamGraph());

            Console.WriteLine($"Температура: {temperature} °C");
            Console.WriteLine(monitor.GetTemperatureGraph());

            Console.WriteLine("==========================");
        }
    }
}
