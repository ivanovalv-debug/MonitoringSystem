using System;
using MonitoringSystem.Observers;
using MonitoringSystem.Handlers;
using MonitoringSystem.Strategies;

namespace MonitoringSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
            EventMonitor monitor = new EventMonitor();

            
            var consoleHandler = new ConsoleHandler(new TextFormatStrategy());
            var fileHandler = new FileHandler(new JsonFormatStrategy());

            
            monitor.OnMetricExceeded += consoleHandler.ProcessEvent;
            monitor.OnMetricExceeded += fileHandler.ProcessEvent;

            Console.WriteLine("=== ЗАПУСК МОНИТОРИНГА ===\n");

            
            monitor.CheckMetric("CPU", 45.0, 80.0); 
            monitor.CheckMetric("RAM", 95.0, 90.0); 

            Console.WriteLine("\n--- Смена стратегии форматирования ---");
            consoleHandler.SetStrategy(new JsonFormatStrategy());
            monitor.CheckMetric("Network", 150.0, 100.0);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}