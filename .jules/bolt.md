## 2026-05-02 - Zero-Allocation Offset Pattern & ReceiveLoop Optimization
**Learning:** The ReceiveLoop used `DataAvailable` polling with `Task.Delay(10)` which introduces an additional ~5-10ms of jitter. Calling `ReadAsync` directly with cancellation token removes this overhead while properly handling normal closures.
**Action:** When working on asynchronous loops polling network streams, avoid `DataAvailable` unless strict non-blocking single-threaded checks are needed. Instead, leverage `ReadAsync` blocked naturally with a cancellation token mapped to `Disconnect()` for reliable cleanup.
