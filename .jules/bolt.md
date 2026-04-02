
## 2024-03-24 - Network Protocol Packet Processing Allocation
**Learning:** In high-frequency TCP receive loops like `Contrul_tester` handling 10Hz robot status updates, directly extracting data payloads via `Array.Copy` into newly instantiated small `byte[]` arrays causes measurable, continuous GC pressure.
**Action:** Always scan headers using sliding buffers directly on the main TCP stream buffer and process data using `offset` arithmetic rather than intermediary slice allocations.
