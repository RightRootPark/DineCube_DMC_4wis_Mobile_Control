## 2024-04-02 - Remove DataAvailable busy-waiting for lower latency
**Learning:** Polling `stream.DataAvailable` combined with `Task.Delay(10)` causes unnecessary CPU wakeups and introduces ~5-10ms of latency (jitter) for real-time packet processing over TCP connections.
**Action:** Instead of busy-waiting, directly `await stream.ReadAsync(buffer, offset, length, cts.Token)`. Pass a `CancellationTokenSource` initialized on connect and cancelled on disconnect to prevent `ReadAsync` from blocking indefinitely.
