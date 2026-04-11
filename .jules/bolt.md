
## 2024-04-11 - Zero Allocation in TCP Receive Loops
**Learning:** The C# clients (Contrul_tester and Contrul_tester_WinForms) were allocating a new `byte[24]` payload array inside the `ReceiveLoop` for every single packet received from the robot. At a 10Hz tick rate, this causes unnecessary continuous garbage collection pressure for short-lived arrays.
**Action:** Always prefer zero-allocation patterns in high-frequency network receive loops by passing the original read buffer and an `offset` to processing functions instead of allocating and copying to intermediary byte arrays.
