using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TelemetryProcessor
{
    public class TelemetryMonitor
    {
        private readonly double _maxTempThreshold;
        private readonly double _minBatteryVoltage;

        public TelemetryMonitor(double maxTempThreshold = 25.0, double minBatteryVoltage = 3.15)
        {
            _maxTempThreshold = maxTempThreshold;
            _minBatteryVoltage = minBatteryVoltage;
        }

        public async Task<List<AlertEvent>> EvaluateBatchAsync(IEnumerable<SensorReading> readings)
        {
            var alerts = new List<AlertEvent>();

            await Task.Run(() =>
            {
                foreach (var reading in readings)
                {
                    if (reading.SensorType == "TEMPERATURE" && reading.Value > _maxTempThreshold)
                    {
                        alerts.Add(new AlertEvent(
                            reading.NodeId,
                            AlertSeverity.Critical,
                            $"Temperature spike ({reading.Value:F1}C) exceeded {_maxTempThreshold:F1}C limit.",
                            reading.Timestamp
                        ));
                    }

                    if (reading.BatteryVoltage < _minBatteryVoltage)
                    {
                        alerts.Add(new AlertEvent(
                            reading.NodeId,
                            AlertSeverity.Warning,
                            $"Low battery voltage detected: {reading.BatteryVoltage:F2}V.",
                            reading.Timestamp
                        ));
                    }
                }
            });

            return alerts;
        }
    }

    class Program
    {
        static async Task Main()
        {
            var incomingLogs = new List<SensorReading>
            {
                new("ESP32-TEMP-01", "TEMPERATURE", 21.4, 3.30, DateTime.UtcNow.AddMinutes(-20)),
                new("ESP32-TEMP-01", "TEMPERATURE", 26.2, 3.25, DateTime.UtcNow.AddMinutes(-10)),
                new("ESP32-TEMP-03", "TEMPERATURE", 24.5, 3.10, DateTime.UtcNow.AddMinutes(-5)),
                new("STM32-FLOW-02", "FLOW_RATE",   16.8, 4.92, DateTime.UtcNow)
            };

            var monitor = new TelemetryMonitor(maxTempThreshold: 25.0, minBatteryVoltage: 3.15);
            var triggeredAlerts = await monitor.EvaluateBatchAsync(incomingLogs);

            // Group alerts by node using LINQ
            var summaryByNode = triggeredAlerts
                .GroupBy(a => a.NodeId)
                .Select(g => new { Node = g.Key, Count = g.Count(), Alerts = g.ToList() });

            Console.WriteLine($"Processed {incomingLogs.Count} readings. Found {triggeredAlerts.Count} alerts:\n");

            foreach (var group in summaryByNode)
            {
                Console.WriteLine($"Node: {group.Node} ({group.Count} alert(s))");
                foreach (var alert in group.Alerts)
                {
                    Console.WriteLine($"  [{alert.Severity}] {alert.Message}");
                }
            }
        }
    }
}