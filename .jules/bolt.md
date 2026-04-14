## 2024-06-12 - Eliminate per-packet GC allocations in receive loops
**Learning:** Network receive loops like the one parsing 0xFE, 0xFE headers and packets in this application created high GC pressure by consistently allocating a new `byte[]` array for each processed packet (`Array.Copy(buffer, 2, payload, 0, 24); ProcessPacket(payload);`).
**Action:** Always process the received network buffer directly by modifying processing methods (like `ProcessPacket`) to accept an `offset` index rather than passing newly allocated payload chunks. This provides a zero-allocation parsing path.
