## 2024-05-24 - TCP Receive Loop Polling Overhead
**Learning:** Polling via `stream.DataAvailable` and `Task.Delay(10)` introduces unnecessary CPU load and latency spikes (up to 10ms delay per check) during high-frequency network communication tasks like receiving control packets from a robotic device.
**Action:** Use idiomatic asynchronous blocking reads (`await stream.ReadAsync`) combined with a `CancellationTokenSource` for graceful cancellation to optimize thread usage and eliminate artificial polling latency.
