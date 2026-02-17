## 2026-01-22 - Network Polling Latency
**Learning:** `NetworkStream.DataAvailable` polling with `Task.Delay(10)` creates artificial latency and burns CPU. Replacing it with `await stream.ReadAsync` reduces latency to near-zero and uses IO completion ports.
**Action:** Always check for `DataAvailable` usage in network loops and replace with direct async reads.
