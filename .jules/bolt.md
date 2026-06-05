## 2024-05-24 - Zero-Allocation Binary Parsing in ReceiveLoop
**Learning:** In a 100Hz high-frequency packet loop, allocating `byte[] payload = new byte[24]` per packet and using `Array.Copy` causes constant GC pressure. Furthermore, manual bit shifts (`raw = (buffer[idx] << 24) | ...`) are slower than built-in span-based APIs.
**Action:** Always avoid per-packet allocation by passing the main buffer and an `offset` integer directly to `ProcessPacket`. Use `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(buffer.AsSpan(idx, 4))` for optimal and safe integer parsing.
