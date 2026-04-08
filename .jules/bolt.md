## 2024-05-14 - DataAvailable Polling Jitter
**Learning:** Polling `NetworkStream.DataAvailable` paired with `Task.Delay(10)` introduces significant jitter (~5-10ms) in packet processing time in `Contrul_tester` clients. Removing it and natively awaiting `ReadAsync` with a `CancellationToken` makes network reads instantly reactive.
**Action:** When implementing C# networking loops, avoid `DataAvailable` polling. Instead, use a non-blocking `ReadAsync` with a proper `CancellationTokenSource` managed by the connection lifecycle.
