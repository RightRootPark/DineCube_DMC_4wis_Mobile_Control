
## 2024-05-24 - Async Network Read Instead of Polling
**Learning:** Polling `NetworkStream.DataAvailable` coupled with `Task.Delay(10)` causes up to 10ms of packet arrival jitter. `await ReadAsync` natively parks the thread, eliminating this jitter.
**Action:** When working on C# TCP receive loops, never poll `DataAvailable`. Directly await `ReadAsync` with a proper `CancellationTokenSource` correctly scoped to safely handle disconnection.
