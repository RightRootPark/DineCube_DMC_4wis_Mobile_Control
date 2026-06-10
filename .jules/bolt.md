## 2026-02-04 - Remove DataAvailable Polling for Network Loops
**Learning:** Using `stream.DataAvailable` coupled with `Task.Delay` in high-frequency network loops (like 10Hz-100Hz packet parsing) causes unnecessary packet arrival jitter (e.g., standard deviation going from ~4.9-5.7ms to ~0.5-1.0ms when fixed).
**Action:** Always use direct `await stream.ReadAsync` blocking rather than polling with `DataAvailable` to eliminate CPU polling overhead and improve timing stability.
