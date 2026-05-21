## 2024-05-21 - [Reduce Packet Arrival Jitter in Async TCP Receive Loops]
**Learning:** Checking `stream.DataAvailable` and using `Task.Delay` in a TCP client receive loop introduces unnecessary polling latency and jitter (e.g., from ~1ms up to ~5ms+ depending on the delay).
**Action:** Avoid polling `DataAvailable`. Directly await `stream.ReadAsync(...)` and rely on the OS networking stack to yield and resume the async state machine optimally. Always check for a return value of `0` to properly handle remote disconnects.
