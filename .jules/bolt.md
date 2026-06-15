
## 2024-05-24 - Zero-Allocation Buffer Processing and Intrinsic Decoding
**Learning:** `ProcessPacket` methods in high-frequency socket receive loops (like in `Contrul_tester` and `Contrul_tester_WinForms`) were allocating secondary arrays (`byte[] payload`) and performing manual bit shifting for packet decoding, creating unnecessary GC pressure and CPU overhead.
**Action:** When extracting sub-arrays from TCP streams for decoding, avoid `Array.Copy` into a new `byte[]`. Instead, pass the original buffer with an `offset` index, and replace manual bitwise extraction with `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(new ReadOnlySpan<byte>(buffer, offset + idx, 4))` to perform optimized, zero-allocation network parsing.
