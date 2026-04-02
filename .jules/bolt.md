## 2024-05-18 - C# TCP ReceiveLoop Polling Jitter
**Learning:** Checking `stream.DataAvailable` and using `Task.Delay(10)` creates a busy-wait loop that introduces artificial latency and high GC pressure. Benchmark results for the optimized receive loops show that removing `DataAvailable` polling reduces packet arrival jitter (standard deviation) from ~4.9-5.7ms to ~0.5-1.0ms.
**Action:** In long-running background tasks parsing TCP streams, always await `stream.ReadAsync` directly with a `CancellationToken` instead of polling.
