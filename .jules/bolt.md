## 2024-05-24 - Zero-allocation packet parsing
**Learning:** High-frequency network parsing loops (like 10Hz-100Hz packet parsing) suffer from GC pressure when extracting payloads using `Array.Copy` into a new `byte[]` for every packet.
**Action:** Avoid using `Array.Copy` to slice packets; instead, pass the main `byte[] buffer` with an `offset` integer, and use `System.Buffers.Binary.BinaryPrimitives` for zero-allocation data extraction.
