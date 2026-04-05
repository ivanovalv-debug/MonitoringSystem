using System;
using MonitoringSystem.Models;
using MonitoringSystem.Strategies;

namespace MonitoringSystem.Handlers
{
    public abstract class EventHandlerBase
    {
        protected IFormatStrategy _formatStrategy;

        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        public void SetStrategy(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        public void ProcessEvent(MetricEventArgs e)
        {
            string message = FormatMessage(e.EventType, e.Data);
            SendMessage(message);
            LogResult();
        }

        protected virtual string FormatMessage(string type, MetricData data)
        {
            return _formatStrategy.Format($"{type}: {data}", data.Timestamp);
        }

        protected abstract void SendMessage(string message);

        protected virtual void LogResult()
        {
            Console.WriteLine("[System]: Обработка события завершена.");
        }
    }
}