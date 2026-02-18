# Bolt's Journal

## 2024-05-22 - TCP Polling vs Blocking Read
**Learning:** Polling `NetworkStream.DataAvailable` with `Task.Delay(10)` creates artificial latency (~10ms) and CPU jitter.
**Action:** Always prefer `await stream.ReadAsync` for network streams unless non-blocking check is explicitly required.
