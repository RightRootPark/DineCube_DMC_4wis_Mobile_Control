# Bolt's Journal

## 2026-02-21 - TCP Polling Latency in .NET
**Learning:** Using `stream.DataAvailable` with `Task.Delay(10)` in a receive loop introduces significant jitter (StdDev ~5.7ms) and latency floors.
**Action:** Always prefer `await stream.ReadAsync(...)` which blocks efficiently until data arrives, reducing jitter to near-zero (~0.5ms) and CPU usage.
