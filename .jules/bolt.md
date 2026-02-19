## 2025-02-19 - TCP Polling vs Blocking Read
**Learning:** Polling `NetworkStream.DataAvailable` inside a loop with `Task.Delay(10)` introduces significant jitter (measured ~8.75ms vs ~1.50ms) and latency in packet processing.
**Action:** Always prefer `await stream.ReadAsync(...)` which efficiently blocks until data is available, reducing CPU usage and latency. Handle the 0-byte return value to detect disconnection.
