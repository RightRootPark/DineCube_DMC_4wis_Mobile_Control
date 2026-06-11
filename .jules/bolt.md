
## 2024-06-11 - Removed DataAvailable polling from NetworkStream receive loop
**Learning:** Checking `NetworkStream.DataAvailable` paired with `Task.Delay` inside a receive loop introduces unnecessary artificial polling overhead and packet arrival jitter. `ReadAsync` on an underlying socket stream is inherently non-blocking and will yield efficiently until data arrives.
**Action:** Always rely directly on `await stream.ReadAsync` to block asynchronously for incoming TCP data. Check for `read == 0` to detect a clean socket closure instead of maintaining a complex polling loop.
