## 2024-05-18 - Avoid DataAvailable Polling for TCP Streams
**Learning:** Using `NetworkStream.DataAvailable` with a `Task.Delay` fallback in network read loops introduces significant artificial jitter (approx 5ms variance). `ReadAsync` already yields execution asynchronously without CPU overhead.
**Action:** Remove `DataAvailable` and `Task.Delay(10)`. Rely directly on `await stream.ReadAsync` to handle async blocking. Check for zero bytes read to handle graceful server disconnects.
