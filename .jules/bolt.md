## 2024-05-24 - TCP Receive Loop Polling Anti-Pattern
**Learning:** Polling `stream.DataAvailable` with `Task.Delay(10)` in a `while` loop introduces an artificial 10ms jitter/latency per read cycle and causes unnecessary idle CPU usage. `NetworkStream.ReadAsync` is designed to block until data is available, making the polling pattern redundant.
**Action:** Always `await stream.ReadAsync` directly with a `CancellationTokenSource` initialized on connect and cancelled on disconnect. Handle graceful disconnects by checking if `ReadAsync` returns 0 bytes.
