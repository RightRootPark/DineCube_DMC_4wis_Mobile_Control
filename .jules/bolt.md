## 2024-05-24 - TCP Receive Loop Jitter Optimization
**Learning:** Using `stream.DataAvailable` coupled with `Task.Delay(10)` as a fallback for asynchronous network reading in high-frequency (10Hz-100Hz) loops introduces unnecessary artificial polling overhead and packet arrival jitter in this codebase's architecture.
**Action:** Always favor direct, blocking `await stream.ReadAsync(...)` and gracefully handling `read == 0` for disconnects over `DataAvailable` polling in C# network loops to let the OS minimize jitter natively.
