## 2024-05-14 - BinaryPrimitives over bitwise
**Learning:** `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` is not just a stylistic choice; it's a JIT intrinsic that compiles down to a single optimized CPU instruction (like `bswap`), completely avoiding the overhead of manual bitwise operations in C#.
**Action:** Use `BinaryPrimitives` for fast binary parsing instead of manual bitwise shifting.
