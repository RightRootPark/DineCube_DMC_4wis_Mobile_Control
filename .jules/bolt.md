## 2024-05-07 - Zero-Allocation Buffer Parsing
**Learning:** Network processing loops at 100Hz in `MainFunction.cs` generated unnecessary GC pressure by repeatedly instantiating arrays (`new byte[24]`) and using `Array.Copy` to extract packets.
**Action:** Replace intermediate array allocations by passing the primary receive buffer directly to the parsing method (`ProcessPacket(byte[] buffer, int offset)`), mapping indices using the `offset` to maintain zero-allocation inside the high-frequency loop.
