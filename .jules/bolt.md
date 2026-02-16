## 2026-01-20 - Polling vs Event-Driven IO
**Learning:** The codebase heavily relied on `NetworkStream.DataAvailable` checks inside a loop with `Task.Delay(10)` to read data. This introduced a minimum latency of ~5-10ms per packet even when the network was idle.
**Action:** Replace such polling loops with direct `await stream.ReadAsync(...)`. This yields the thread until data arrives, reducing CPU usage and dropping latency to sub-millisecond levels (< 1ms). Always verify stream closure (`read == 0`) when using this pattern.
