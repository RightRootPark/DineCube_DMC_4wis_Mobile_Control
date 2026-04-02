## 2024-04-02 - [Replace Network Busy-Waiting with Async Reads]
**Learning:** In C# network receive loops, polling `stream.DataAvailable` paired with `Task.Delay()` introduces significant latency jitter (e.g. from 0.5ms up to 5.7ms variance in packet processing).
**Action:** Always use direct OS-level blocking operations like `await stream.ReadAsync(...)` combined with a `CancellationTokenSource` to optimize for near-zero jitter while still supporting graceful loop cancellation upon disconnects. Treat a 0-byte return as a connection close.
