## 2025-02-04 - Packet Parsing Zero-Allocation
**Learning:** `Contrul_tester` and `Contrul_tester_WinForms` allocate `byte[24]` on every valid packet received (100Hz) inside the hot `ReceiveLoop`.
**Action:** Used `ReadOnlySpan<byte>` slicing and `BinaryPrimitives.ReadInt32BigEndian` to eliminate the heap allocation and replace manual bitwise operations with intrinsic methods.
