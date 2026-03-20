
## 2024-05-15 - [Reduce CPU Usage and Jitter in TCP Receive Loop]
**Learning:** Polling `NetworkStream.DataAvailable` inside a `while` loop with `Task.Delay` introduces significant jitter (varies depending on task scheduler, minimum delay is often larger than 10ms) and CPU overhead.
**Action:** Always replace `DataAvailable` + `Task.Delay` busy-wait loops with a direct `await stream.ReadAsync(..., CancellationToken)`. Pass a `CancellationTokenSource` initialized on connect and canceled on disconnect to immediately terminate pending reads when the connection is intentionally closed, and handle 0-byte reads as disconnect events.
