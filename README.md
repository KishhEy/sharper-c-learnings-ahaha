# sharper-c-learnings-ahaha

===================================================================================================================================

# C# Telemetry & Alert Processor

A lightweight .NET console application that ingests simulated microcontroller telemetry readings, evaluates threshold breaches asynchronously, and aggregates node alerts using LINQ.

## Highlights
- **Strongly-Typed Models:** Uses C# `record` types and `enum` classifications for immutable sensor payloads and alert events.
- **Asynchronous Batch Processing:** Evaluates telemetry streams via `Task` and `async`/`await`.
- **LINQ Analytics:** Groups and summarizes active warnings and critical breaches per hardware node.