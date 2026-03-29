
## 2024-03-29 - Zero-allocation Network Packet Parsing in C# WPF
**Learning:** In highly frequent network operations (like receiving 10Hz telemetry data), creating new byte and double arrays on every packet causes massive GC pressure over time. Since WPF's `Dispatcher.Invoke` requires synchronously pushing updates to the UI thread anyway, passing references directly with an offset allows reading payloads instantly from the network buffer and saving data into a shared pre-allocated class field safely without race conditions.
**Action:** When working on real-time hardware telemetry streams in C#, prefer processing packets completely within a sliding buffer and reuse shared objects unless concurrent modifications require copying.
