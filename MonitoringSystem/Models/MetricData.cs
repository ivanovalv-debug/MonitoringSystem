using System;

namespace MonitoringSystem.Models
{
    public class MetricData
    {
        public string MetricName { get; }
        public double Value { get; }
        public double Threshold { get; }
        public DateTime Timestamp { get; }

        public MetricData(string metricName, double value, double threshold, DateTime timestamp)
        {
            MetricName = metricName;
            Value = value;
            Threshold = threshold;
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            return $"Метрика: {MetricName}, Значение: {Value} (Порог: {Threshold})";
        }
    }
}