## 2026-01-22 - [WPF Receive Loop Optimization]
**Learning:** Polling `DataAvailable` with `Task.Delay(10)` introduces significant jitter (0-25ms) even when data is arriving at 100Hz. Using blocking `ReadAsync` eliminates this, reducing jitter to near zero and lowering CPU usage.
**Action:** Avoid polling loops in network receive logic; prefer blocking async reads.
