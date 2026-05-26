## 2024-05-14 - Buffer Read Optimization
**Learning:** In high-frequency network loops (like 100Hz packet processing), removing polling (`stream.DataAvailable`) and using direct `await stream.ReadAsync(...)` combined with offset-based processing (`BinaryPrimitives.ReadInt32BigEndian`) significantly reduces jitter and CPU overhead.
**Action:** Use offset parsing directly on the network buffer instead of slicing it into new arrays. Use direct awaits instead of polling network streams.
