## 2024-03-22 - Optimize NetworkStream ReadAsync Polling
**Learning:** Checking `NetworkStream.DataAvailable` in a `while` loop combined with `Task.Delay(10)` causes unnecessary CPU usage and adds significant packet arrival jitter.
**Action:** Always use a blocking `await stream.ReadAsync(buffer, offset, count, cancellationToken)` which suspends the task until data arrives without spinning, completely eliminating the ~5ms polling delay jitter and ensuring near-instant packet pickup.
