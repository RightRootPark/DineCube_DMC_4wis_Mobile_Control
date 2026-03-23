## 2024-03-24 - TCP Polling vs Async Read Wait
**Learning:** Using `NetworkStream.DataAvailable` combined with `Task.Delay(10)` causes artificial packet arrival jitter. Waiting for `stream.ReadAsync` natively with a `CancellationToken` is much faster and more consistent.
**Action:** Remove `DataAvailable` busy-waiting. Always use `ReadAsync` with a `CancellationTokenSource` initialized on connection and canceled on disconnect, and use a zero-byte read check for graceful disconnection.
