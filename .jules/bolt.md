## 2026-01-20 - High Jitter in Polling Loop
**Learning:** Using `NetworkStream.DataAvailable` with `Task.Delay(10)` in a receive loop creates a minimum latency floor of 10ms and significant jitter (StdDev ~5.7ms).
**Action:** Always prefer blocking `await stream.ReadAsync` for TCP receive loops. It wakes up immediately upon data arrival, reducing jitter to near-zero (~0.5ms) and removing the artificial latency floor.
