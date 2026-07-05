## 2024-07-05 - Initialized Bolt Journal
**Learning:** Initializing journal to track CRITICAL learnings in this project's performance optimization.
**Action:** Append to this file as specific bottlenecks, failed optimisations, or edge cases are discovered.

## 2026-07-05 - ReceiveLoop Jitter Optimization
**Learning:** Checking `stream.DataAvailable` and falling back to `await Task.Delay(10)` introduces an artificial 10ms polling delay, causing significant packet arrival jitter (~4.9-5.7ms) on high-frequency streams.
**Action:** Instead of polling, use direct `await stream.ReadAsync`. Ensure the stream is initialized (`stream == null` check with a small delay) and cleanly handle disconnection by checking if `read == 0`. This reduces jitter to ~0.5-1.0ms.
