# Bolt's Journal

## 2024-05-18 - Fast Binary Parsing in .NET
**Learning:** Manual bit-shifting for binary parsing is slower and more error-prone than using optimized framework utilities.
**Action:** When parsing binary data from network streams, use `ReadOnlySpan<byte>` and `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` for fast, memory-safe, and zero-allocation parsing operations.
