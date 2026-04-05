using System;
using MonitoringSystem.Strategies;

namespace MonitoringSystem.Handlers
{
    public class FileHandler : EventHandlerBase
    {
        public FileHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override void SendMessage(string message)
        {
            
            Console.WriteLine($"[FILE LOG]: Запись в файл 'metrics.log' -> {message}");
        }
    }
}
