## 2024-05-24 - Zero Allocation Packet Parsing
**Learning:** In C# networking streams, using `Array.Copy` to slice incoming packets from a network stream buffer creates a new object on the heap for every packet. At high packet rates (like 10Hz to 100Hz robotic control loops), this puts unnecessary pressure on the Garbage Collector.
**Action:** Instead of slicing `byte[]` arrays, update parsing methods to accept the source `byte[] buffer` along with an `offset` integer (and potentially a `length`). This zero-allocation pattern significantly reduces GC overhead.
