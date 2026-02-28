## 2024-05-XX - [TCP Polling Jitter]
**Learning:** Using `NetworkStream.DataAvailable` with `Task.Delay(10)` in `ReceiveLoop` introduces up to 10ms of artificial jitter per packet. For a 100Hz (10ms) control loop, this means up to 100% latency variance, which degrades real-time responsiveness.
**Action:** Remove `DataAvailable` check and rely entirely on `await stream.ReadAsync(...)` blocking. This eliminates the jitter, responds instantly to incoming data using I/O completion ports, and reduces CPU usage by avoiding a busy-polling loop.
