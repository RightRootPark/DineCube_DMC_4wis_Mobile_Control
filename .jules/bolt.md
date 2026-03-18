## 2024-03-18 - TCP ReceiveLoop Polling Jitter
**Learning:** Using `DataAvailable` + `Task.Delay(10)` causes latency jitter in TCP packets. Awaiting `ReadAsync` with a `CancellationToken` directly avoids busy-waiting polling and reduces latency.
**Action:** Always prefer cancellable `ReadAsync` over busy-waiting polling loops in C# socket programming.
