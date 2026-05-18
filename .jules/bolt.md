
## 2024-05-18 - [Zero-Allocation Packet Processing with BinaryPrimitives]
**Learning:** The `ReceiveLoop` in `Contrul_tester` was allocating a `new byte[24]` for every single 10Hz network packet, followed by manual, slow bit-shifting to parse Big-Endian integers in `ProcessPacket`. Array allocations in high-frequency network loops cause unnecessary GC pressure.
**Action:** Always refactor high-frequency array slices (`Array.Copy`) into method signatures that accept the main buffer and an `offset` (`ProcessPacket(byte[] buffer, int offset)`). Replace manual bit-shifting with `System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian` to leverage optimized, intrinsic framework instructions for parsing binary data.
