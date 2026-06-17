## 2024-06-17 - Zero-Allocation Buffer Parsing
**Learning:** High-frequency network loops processing packets (10-100Hz) incur significant garbage collection jitter when allocating sub-arrays per packet (e.g., `byte[] payload = new byte[24]; Array.Copy(...)`).
**Action:** Avoid copying memory buffers for packet slicing. Instead, extend parsing methods to accept an `int offset`, pass the main circular/receive buffer directly, and use `System.Buffers.Binary.BinaryPrimitives` with `ReadOnlySpan<byte>` to parse binary structures efficiently without intermediate array allocations.
