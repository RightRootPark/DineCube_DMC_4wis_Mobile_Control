## 2026-02-04 - Remove Polling in TCP Receive Loop
**Learning:** Polling `stream.DataAvailable` coupled with `Task.Delay(10)` causes up to 10ms of extra latency per packet and increased thread-pool overhead.
**Action:** Always prefer direct `await stream.ReadAsync` with a `CancellationTokenSource` in long-running stream loops. Handle 0-byte reads as graceful disconnects instead of letting the connection time out passively.
