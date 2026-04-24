## 2024-04-24 - Array Allocations in High-Frequency Network Receive Loops
**Learning:** Allocating a new `byte[]` array for every network packet inside a high-frequency `ReceiveLoop` (such as using `Array.Copy` to extract a payload from a receive buffer) causes unnecessary Garbage Collection (GC) pressure, which can lead to micro-stutters in real-time control applications.
**Action:** Always process binary network packets directly from the pre-allocated read buffer by passing the buffer and an offset to the processing method, avoiding intermediate array allocations.
