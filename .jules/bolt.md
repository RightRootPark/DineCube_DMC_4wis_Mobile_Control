## 2024-04-25 - [Zero-allocation payload processing in receive loop]
**Learning:** Found that the TCP receive loops were allocating a new `byte[24]` payload buffer on every single packet processed (via `Array.Copy`), creating significant short-lived garbage under high-frequency (10Hz+) streaming conditions.
**Action:** Always consider adding an `int offset` parameter to `ProcessPacket()` style methods when reading directly from a network sliding window buffer, avoiding middle-man array allocations and significantly reducing GC pressure.
