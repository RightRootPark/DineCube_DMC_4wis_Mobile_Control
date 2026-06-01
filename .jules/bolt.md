## 2024-05-24 - Remove NetworkStream polling to reduce packet jitter
**Learning:** Using `stream.DataAvailable` and `Task.Delay(10)` in high-frequency network receive loops introduces significant packet arrival jitter (~5ms instead of ~1ms) and wastes CPU cycles via busy-waiting.
**Action:** Replace `DataAvailable`/`Task.Delay` with direct asynchronous blocking using `await stream.ReadAsync`. Handle clean disconnects by checking if `read == 0`.
