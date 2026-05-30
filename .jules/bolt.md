## 2024-05-30 - Remove NetworkStream.DataAvailable polling
**Learning:** Checking `NetworkStream.DataAvailable` and using `Task.Delay(10)` in high-frequency network receive loops causes significant packet arrival jitter. `NetworkStream.ReadAsync` is fundamentally non-blocking underneath and efficiently suspends the async state machine without needing manual delay loops or data availability checks.
**Action:** Use direct `await stream.ReadAsync` in network loops and handle the `read == 0` case for clean disconnects instead of polling.
