
## 2024-05-15 - Zero-Allocation Packet Processing
**Learning:** In C#, manually unpacking big-endian values using bitwise shifts from intermediate `byte[]` arrays inside high-frequency loops (e.g., a 100Hz network receive loop) incurs unnecessary array allocation overhead and misses intrinsic optimizations.
**Action:** Use `ReadOnlySpan<byte>` for array slicing without allocation, and `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` to leverage optimized and intrinsic byte swapping instead of manual bitwise shifts. This provides significant speedup and reduces garbage collection pressure on the hot path.
