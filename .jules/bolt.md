## 2024-04-06 - Network Polling Latency
**Learning:** Polling `NetworkStream.DataAvailable` coupled with a `Task.Delay` in receive loops introduces artificial latency (jitter) equal to the delay interval (e.g., ~5ms for `Task.Delay(10)`) and wastes CPU cycles.
**Action:** Always prefer awaiting `stream.ReadAsync(..., CancellationToken)` directly for network streams. It yields the thread efficiently, handles disconnections gracefully (returns 0 bytes), and responds instantly when data arrives without polling jitter.
