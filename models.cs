using System;

namespace TelemetryProcessor
{
    public enum AlertSeverity
    {
        Normal,
        Warning,
        Critical
    }

    public record SensorReading(
        string NodeId,
        string SensorType,
        double Value,
        double BatteryVoltage,
        DateTime Timestamp
    );

    public record AlertEvent(
        string NodeId,
        AlertSeverity Severity,
        string Message,
        DateTime TriggeredAt
    );
}