## 2024-05-01 - Optimizing Array Allocations in High-Frequency Loops
**Learning:** The previous implementation of `ReceiveLoop` copied the packet payload into a temporary `byte[]` array 10-100 times a second before parsing, leading to unnecessary GC pressure and CPU overhead.
**Action:** Replaced array slicing/copying with an `offset` parameter in the `ProcessPacket` method to read directly from the main receive buffer. This pattern should be consistently applied to all binary parsing routines in this codebase.
