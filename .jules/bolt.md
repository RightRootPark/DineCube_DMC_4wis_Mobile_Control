## 2026-02-04 - BinaryPrimitives over bit-shifting
**Learning:** In C#, replacing manual bit-shifting code with `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` inside a high-frequency packet reading loop creates more efficient and readable code when combined with `ReadOnlySpan<byte>`. Combining this with an `offset` parameter eliminates the need to allocate new sub-arrays per packet.
**Action:** When parsing byte arrays into primitives, look for opportunities to pass the original array buffer with an offset and use `System.Buffers.Binary` rather than slicing with `Array.Copy` or allocating intermediary buffers.

## 2026-02-04 - Code replacement techniques
**Learning:** Using Python scripts to perform `content.replace()` on large multi-line string blocks is significantly more reliable for codebase refactoring inside isolated bash shells than generating `.diff` files and running `patch`, which often fails due to line fuzz.
**Action:** Default to writing and executing small Python string replacement scripts when making precise multi-line source code edits.
