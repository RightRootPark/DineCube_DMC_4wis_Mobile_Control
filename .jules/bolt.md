## 2024-05-23 - Remove Polling in Network Receive Loop
**Learning:** Polling `stream.DataAvailable` coupled with `Task.Delay(10)` introduces up to ~10ms jitter in packet arrival times. Network streams should use standard asynchronous reading (`ReadAsync`) combined with a `CancellationTokenSource` for graceful interruption and shutdown.
**Action:** Replace `DataAvailable` + `Task.Delay` with `ReadAsync(..., cancellationToken)` whenever polling network sockets. Ensure `CancellationTokenSource` is cancelled upon disconnection to avoid deadlocks.
