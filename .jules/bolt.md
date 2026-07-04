
## 2024-05-18 - Optimized C# Network Packet Parsing
**Learning:** Using `BinaryPrimitives.ReadInt32BigEndian` with a struct offset (`ReadOnlySpan`) over raw byte array avoids GC allocation entirely while offering improved type safety during big-endian conversions, especially effective for avoiding heavy array copy allocations in high-frequency network receive loops (like 10Hz+ continuous streams).
**Action:** When extracting sub-arrays to pass down through network layers, prefer modifying parser signatures to accept an array and an offset, allowing full pass-through of the main receive buffer. Coupled with `BinaryPrimitives`, this offers clean zero-allocation network parsing.
