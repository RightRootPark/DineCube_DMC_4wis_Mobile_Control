
## 2024-11-20 - Optimize TCP Packet Parsing with Span and BinaryPrimitives
**Learning:** In C#, parsing high-frequency binary packets (e.g., in a `ReceiveLoop`) using manual array indexing and bit-shifting (`(buffer[idx] << 24) | ...`) combined with creating intermediate `byte[] payload = new byte[24]` arrays causes unnecessary heap allocations and GC overhead.
**Action:** Replace intermediate byte arrays with `ReadOnlySpan<byte>` (e.g., `new ReadOnlySpan<byte>(buffer, offset, length)`) and use `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` for fast, zero-allocation binary parsing.
