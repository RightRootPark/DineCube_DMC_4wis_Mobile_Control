## 2024-05-16 - Removed DataAvailable polling from NetworkStream
**Learning:** Checking `NetworkStream.DataAvailable` coupled with `Task.Delay(10)` creates unnecessary CPU overhead and causes artificial jitter (up to 10ms) in packet parsing loops.
**Action:** Always replace `DataAvailable` + `Task.Delay` polling loops with direct `await stream.ReadAsync`, handling `0` return as graceful connection closure, to eliminate polling overhead and ensure near-zero latency packet reading.
