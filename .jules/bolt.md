## 2024-06-28 - Zero-Allocation Binary Parsing Optimization
**Learning:** In high-frequency network loops (10Hz-100Hz), creating `new byte[24]` for slicing packets and manually bit-shifting bytes (e.g. `buffer[idx] << 24 | buffer[idx+1] << 16`) creates unnecessary GC overhead and execution cost.
**Action:** Use `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(new ReadOnlySpan<byte>(buffer, offset, 4))` instead of manual bit-shifting, and pass an `offset` integer instead of copying slices of arrays.
