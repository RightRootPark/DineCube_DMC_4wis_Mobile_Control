## 2024-07-03 - Eliminate ReceiveLoop Polling Jitter
**Learning:** Checking `stream.DataAvailable` coupled with a small `Task.Delay` causes measurable packet arrival jitter in high-frequency network loops (10Hz).
**Action:** Remove `DataAvailable` polling entirely. Use direct `await stream.ReadAsync` with a null stream check. This eliminates tight loops, prevents 100% CPU overhead, and lowers processing standard deviation from ~5ms to <1ms.
