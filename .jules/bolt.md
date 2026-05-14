## 2024-05-14 - Direct Async I/O prevents Jitter in TCP Receivers
**Learning:** Checking `stream.DataAvailable` and falling back to `Task.Delay(10)` creates artificial packet arrival jitter (up to 10ms) and wastes CPU cycles in high-frequency network loops (like robot telemetry).
**Action:** Use direct `await stream.ReadAsync` to block natively without CPU overhead, and rely on `read == 0` to detect graceful disconnects.
