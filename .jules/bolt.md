## 2024-05-20 - Network Stream Read Polling Jitter
**Learning:** Using `stream.DataAvailable` paired with `Task.Delay(10)` in a high-frequency packet reading loop introduces artificial latency and packet arrival jitter (~5ms or more depending on thread scheduling).
**Action:** Remove `DataAvailable` polling and instead rely directly on `await stream.ReadAsync()`, which inherently blocks efficiently without consuming CPU cycles and wakes up immediately when data arrives. Handle server disconnects cleanly by interpreting a `0` byte return from `ReadAsync()`.
