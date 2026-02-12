## 2025-05-15 - Polling vs Async Wait in Network Streams
**Learning:** Checking `NetworkStream.DataAvailable` in a loop with `Task.Delay(10)` introduces significant latency (avg ~8ms) compared to blocking `await stream.ReadAsync` (<1ms). This pattern was likely used to avoid blocking the thread, but `await` handles this correctly without polling.
**Action:** Always prefer `await stream.ReadAsync` over `DataAvailable` polling for low-latency network communication.
