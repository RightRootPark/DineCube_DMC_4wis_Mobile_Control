## 2025-02-12 - TCP Latency Optimization
**Learning:** Polling `NetworkStream.DataAvailable` in a loop with `Task.Delay` introduces significant latency (~10ms) and CPU overhead.
**Action:** Always prefer `await stream.ReadAsync()` directly, which blocks efficiently until data is available, reducing latency to near-zero (~0.01ms).
