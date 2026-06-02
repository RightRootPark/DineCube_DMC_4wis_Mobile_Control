## 2024-05-24 - Zero Allocation Packet Slicing
**Learning:** `ProcessPacket` in `Contrul_tester` and `Contrul_tester_WinForms` can be optimized to accept an offset into the main buffer instead of creating a new payload `byte[]` via `Array.Copy`.
**Action:** Always consider buffer offsets combined with `BinaryPrimitives` when dealing with high-frequency network parsing loops.
## 2024-05-24 - NetworkStream Polling Overhead
**Learning:** `NetworkStream.DataAvailable` paired with `Task.Delay` in high-frequency loops (like the 10Hz/100Hz `ReceiveLoop`) causes unnecessary packet arrival jitter and polling overhead.
**Action:** Use direct `await stream.ReadAsync` for zero-overhead, highly-responsive network loops. Check for zero bytes to cleanly detect disconnects.
