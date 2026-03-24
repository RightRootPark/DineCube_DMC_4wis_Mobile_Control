## 2024-05-24 - TCP ReceiveLoop Jitter Optimization
**Learning:** Using `NetworkStream.DataAvailable` with `Task.Delay(10)` for TCP packet polling introduces significant arrival jitter (~5ms standard deviation), which negatively impacts high-frequency robot control loops.
**Action:** Await `stream.ReadAsync` directly with a `CancellationToken` instead of busy-looping. This allows the OS to resume the thread immediately upon packet arrival, reducing jitter to ~0.5-1.0ms. Handle zero-byte reads to detect disconnects gracefully.
