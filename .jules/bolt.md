## 2024-05-10 - Zero-Allocation Network Parsing Hot Paths
**Learning:** Re-using private arrays (`_statusVals`) and passing buffer offsets rather than `Array.Copy` in hot-path loops (like 10Hz-100Hz packet decoding in `ProcessPacket`) drastically reduces GC allocations. Combined with `System.Buffers.Binary.BinaryPrimitives`, parsing directly from buffers removes intermediary allocations for primitive decoding.
**Action:** Always favor `BinaryPrimitives` and zero-allocation (pre-allocated) buffers for continuous stream and packet processing code.
