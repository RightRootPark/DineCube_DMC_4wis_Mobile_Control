## 2024-04-17 - TCP Receive Loop Jitter Bottleneck
**Learning:** Polling `stream.DataAvailable` with `Task.Delay(10)` in the TCP receive loop introduces a ~5ms jitter (standard deviation) to packet arrival times, which is significant for a 10Hz control loop.
**Action:** Use direct, blocking `await stream.ReadAsync()` without checking `DataAvailable` or sleeping. A 0-byte return natively indicates a closed connection, avoiding the need for manual polling.
