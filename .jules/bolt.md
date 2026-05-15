## 2024-05-15 - C# Network Stream Polling Anti-pattern
**Learning:** Polling `stream.DataAvailable` coupled with `Task.Delay(10)` creates artificial latency/jitter in high-frequency packet loops. Removing `DataAvailable` and directly awaiting `stream.ReadAsync` natively yields the thread until data arrives, optimizing latency without CPU burn. Furthermore, using `ReadAsync` allows checking for `read == 0` for clean disconnection detection.
**Action:** Always favor direct asynchronous waits on sockets over polling loops when building network receive cycles in .NET.

## 2024-05-15 - Zero-Allocation Buffer Processing
**Learning:** Creating a new `byte[]` payload for every incoming network packet (e.g., `new byte[24]; Array.Copy(...)`) stresses the Garbage Collector in high-throughput loops.
**Action:** Process packets by passing the primary receive buffer along with an `offset` index down the pipeline instead of slicing arrays.
