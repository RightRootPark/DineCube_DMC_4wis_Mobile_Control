## 2024-06-25 - ReceiveLoop Polling Jitter
**Learning:** Checking `stream.DataAvailable` paired with `Task.Delay(10)` causes unnecessary CPU polling overhead and introduces up to 10ms of network packet jitter.
**Action:** Always replace polling network streams with direct `await stream.ReadAsync(...)` calls. This lets the OS network stack natively wake the thread, completely eliminating polling latency and freeing CPU cycles.
