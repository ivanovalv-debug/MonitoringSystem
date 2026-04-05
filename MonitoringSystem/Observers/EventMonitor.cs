using System;
using MonitoringSystem.Models;

namespace MonitoringSystem.Observers
{
    public delegate void MetricEventHandler(MetricEventArgs e);

    public class EventMonitor
    {
        public event MetricEventHandler? OnMetricExceeded;

        public void CheckMetric(string metricName, double value, double threshold)
        {
            Console.WriteLine($"[Monitor]: Проверка {metricName} (текущее: {value}, порог: {threshold})");

            if (value > threshold)
            {
                var data = new MetricData(metricName, value, threshold, DateTime.Now);
                OnMetricExceeded?.Invoke(new MetricEventArgs(metricName + "_ПРЕВЫШЕН", data));
            }
        }
    }
}
