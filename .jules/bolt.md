## 2024-05-24 - [Avoid DataAvailable Polling in Async TCP Loops]
**Learning:** Checking `NetworkStream.DataAvailable` paired with `Task.Delay()` in asynchronous TCP read loops is a codebase-specific anti-pattern that creates busy-waiting CPU overhead and introduces unnecessary latency (jitter) when receiving packets.
**Action:** When working with network streams, directly `await stream.ReadAsync()`. Rely on the operating system to wake up the task only when data arrives. Handle a return value of `0` bytes as a clean client disconnection.
