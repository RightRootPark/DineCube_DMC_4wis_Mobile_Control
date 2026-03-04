## 2026-02-23 - BinaryPrimitives for Network Packet Parsing
**Learning:** `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` is roughly 10x faster than manual bitwise shifting (`(buffer[0] << 24) | ...`) for decoding large arrays of integer packets in .NET, while remaining strictly more readable.
**Action:** Always prefer `BinaryPrimitives` when converting network byte streams to integers/floats.
