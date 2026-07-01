## 2024-05-15 - Eliminating per-packet GC allocations in high-frequency network loops
**Learning:** High-frequency network receive loops that allocate a new byte array for every packet (e.g., `new byte[24]` at 100Hz) cause unnecessary GC pressure and CPU overhead.
**Action:** Use buffer offsets (e.g., passing `buffer` and `offset = 2` to processing methods) instead of slicing with `Array.Copy` to completely eliminate per-packet heap allocations.
