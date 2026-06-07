## 2024-05-24 - [Optimize TCP Receive Parsing]
**Learning:** Manual byte shifting in `ProcessPacket` for 32-bit big-endian parsing `(buffer[idx] << 24) | ...` involves 4 bounds checks per loop and is slower than utilizing `System.Buffers.Binary.BinaryPrimitives`.
**Action:** Replace manual shifting with `BinaryPrimitives.ReadInt32BigEndian(new ReadOnlySpan<byte>(buffer, idx, 4))` to speed up parsing in high-frequency network receivers.
