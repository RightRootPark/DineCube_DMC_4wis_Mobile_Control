## 2024-10-24 - NetworkStream Polling Anti-Pattern
**Learning:** Legacy network loops using `NetworkStream.DataAvailable` combined with `Task.Delay(10)` introduce artificial jitter (up to 10ms) per packet and waste CPU cycles. `ReadAsync` natively blocks until data is available, making the polling unnecessary and harmful to performance.
**Action:** Always replace `DataAvailable` + `Task.Delay` loops with direct `await stream.ReadAsync()` calls. Handle 0-byte reads as server disconnections instead of relying purely on polling to detect dropped connections.
