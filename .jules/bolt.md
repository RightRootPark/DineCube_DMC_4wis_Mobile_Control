## 2024-05-23 - [.NET NetworkStream Latency]
**Learning:** Polling `NetworkStream.DataAvailable` combined with `Task.Delay(10)` creates a hard latency floor of ~5-10ms per packet. Direct `await stream.ReadAsync` is fully event-driven and reduces latency to <1ms (measured ~0.3ms locally).
**Action:** Always prefer `await stream.ReadAsync` over `DataAvailable` polling for low-latency TCP communication in .NET.
