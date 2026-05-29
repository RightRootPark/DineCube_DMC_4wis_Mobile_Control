## 2024-05-29 - NetworkStream.DataAvailable Polling Anti-pattern
**Learning:** Using `stream.DataAvailable` paired with `Task.Delay()` in high-frequency network receive loops (`ReceiveLoop`) introduces unnecessary polling overhead and significant packet arrival jitter.
**Action:** Always replace `DataAvailable` polling loops with direct asynchronous waits (`await stream.ReadAsync(...)`) to let the OS notify the thread immediately when data arrives, reducing latency and eliminating artificial delay loops.
