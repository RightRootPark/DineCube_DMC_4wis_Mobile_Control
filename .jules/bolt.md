## 2024-04-19 - Network I/O GC Pressure Mitigation
**Learning:** Polling `NetworkStream.DataAvailable` coupled with `Task.Delay(10)` creates artificial packet jitter and CPU burn. Additionally, slicing receive buffers with `Array.Copy` to pass payloads creates significant GC pressure in high-frequency 10Hz network loops.
**Action:** Always prefer native asynchronous I/O (`await ReadAsync`). Rather than slicing `byte[]` arrays to pass payloads, modify processing methods like `ProcessPacket` to accept an `int offset` alongside the main buffer to achieve zero-allocation parsing.
