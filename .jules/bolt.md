## 2024-04-02 - [Direct NetworkStream.ReadAsync without DataAvailable Polling]
**Learning:** Polling `NetworkStream.DataAvailable` coupled with `Task.Delay(10)` creates unnecessary CPU overhead (busy-waiting) and introduces artificial jitter (up to 10ms) in packet arrival times.
**Action:** Always await `NetworkStream.ReadAsync` directly with a `CancellationToken`. Pass the token to allow immediate task cancellation when disconnecting. A 0-byte return from `ReadAsync` reliably signals client disconnection and should be used to trigger immediate cleanup instead of throwing exceptions.
