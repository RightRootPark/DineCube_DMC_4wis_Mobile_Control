## 2024-05-24 - Zero-Allocation Buffer Slicing in MainFunction
**Learning:** The `ProcessPacket` method in `Contrul_tester` (WPF) previously allocated a new `byte[24]` payload buffer for every single packet received, causing unnecessary GC pressure at 10Hz. By simply passing the offset into the main receive buffer (`ProcessPacket(byte[] buffer, int offset)`), we entirely eliminated this intermediate allocation without changing the underlying parsing logic.
**Action:** When extracting data from a sliding network buffer, always prefer passing an offset and length rather than calling `Array.Copy` to allocate a new sub-array, especially on hot paths like a continuous network receive loop.

## 2024-05-24 - Network Receive Jitter from Polling
**Learning:** Relying on `stream.DataAvailable` paired with `Task.Delay(10)` introduces up to 10ms of artificial packet jitter and wastes CPU cycles. Switching to a direct `await stream.ReadAsync` with a `CancellationTokenSource` creates a true event-driven network loop that processes data instantly.
**Action:** Never use `DataAvailable` for a blocking receive loop in C#. Always use `ReadAsync` backed by cancellation tokens to efficiently wait for incoming TCP data.
