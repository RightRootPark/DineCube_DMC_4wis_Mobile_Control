## 2025-04-01 - Zero-Allocation Packet Processing
**Learning:** High-frequency (100Hz) TCP receive loops allocating intermediary `byte[]` arrays for packet payloads (`new byte[24]`) cause unnecessary GC pressure.
**Action:** Pass the raw receive buffer along with an `offset` to packet processing methods to decode values directly, avoiding redundant allocations and copies.
