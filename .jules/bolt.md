## 2026-05-11 - Optimization of Network Packet Processing
**Learning:** Polling `DataAvailable` and using `Task.Delay` in high-frequency network loops creates measurable packet arrival jitter. Direct zero-allocation reading (`stream.ReadAsync`) reduces standard deviation jitter.
**Action:** Always prefer direct asynchronous reading loops without sleep/polling overhead when processing high-frequency data streams.
