## 2024-03-20 - Eliminate Network Polling Jitter
**Learning:** Polling `NetworkStream.DataAvailable` coupled with `Task.Delay(10)` introduces significant ~10ms jitter in packet reception and wastes CPU cycles. This is an anti-pattern for real-time control systems.
**Action:** Always use `CancellationTokenSource` linked to the connection lifecycle to safely await `stream.ReadAsync(...)` natively. This yields near-zero latency on packet arrival, natively handles socket closures (returning 0 bytes), and eliminates unnecessary thread waking.
