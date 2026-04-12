## 2026-02-04 - Task.Delay Network Polling Anti-Pattern
**Learning:** `Contrul_tester` network receive loops used `stream.DataAvailable` paired with `Task.Delay(10)`. This pattern introduces an artificial, guaranteed 10ms processing latency floor (and jitter) and pointlessly wakes the CPU compared to awaiting asynchronous I/O completion via `ReadAsync`.
**Action:** Always replace `DataAvailable` + `Task.Delay()` busy-wait polling with direct, non-blocking `await stream.ReadAsync(..., cancellationToken)` for minimum latency network streaming.
