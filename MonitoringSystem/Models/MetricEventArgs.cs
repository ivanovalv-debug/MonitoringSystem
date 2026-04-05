using System;

namespace MonitoringSystem.Models
{
    public class MetricEventArgs : EventArgs
    {
        public string EventType { get; }
        public MetricData Data { get; }

        public MetricEventArgs(string eventType, MetricData data)
        {
            EventType = eventType;
            Data = data;
        }
    }
}