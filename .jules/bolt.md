## 2023-10-27 - Remove DataAvailable Polling
**Learning:** Polling `NetworkStream.DataAvailable` coupled with `Task.Delay` in a while loop introduces unnecessary CPU overhead and artificial latency (jitter) equal to the delay duration.
**Action:** Always prefer native asynchronous I/O by directly awaiting `stream.ReadAsync()`, which blocks cleanly without consuming CPU and immediately unblocks when data arrives or the connection drops (returns 0).
