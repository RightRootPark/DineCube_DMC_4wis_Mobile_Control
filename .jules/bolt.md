## 2024-05-19 - Zero-Allocation Packet Processing
**Learning:** Network receive loops using `Array.Copy` to slice incoming packets create continuous GC pressure in hot paths.
**Action:** Always prefer passing an `offset` index along with the primary byte buffer instead of allocating new `byte[]` arrays for payload extraction.
