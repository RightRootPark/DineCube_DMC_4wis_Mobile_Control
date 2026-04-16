## 2026-04-16 - Network Receive Buffer Zero Allocation Pattern
**Learning:** Frequent small packet processing (10Hz) in network receive loops can cause GC pressure if intermediate arrays (`new byte[24]`) are allocated per packet just for extracting payload data.
**Action:** Always prefer zero-allocation patterns in TCP/UDP receive loops by passing the primary receive buffer along with an offset to the parsing function, avoiding intermediary `byte[]` allocations.
