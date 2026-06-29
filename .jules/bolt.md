## 2023-11-20 - TCP ReceiveLoop Polling Jitter
**Learning:** Polling `stream.DataAvailable` paired with `Task.Delay` in high-frequency network receive loops (like robot packet parsing) introduces significant packet arrival jitter (~4.9-5.7ms variance). Replacing it with a blocking `await stream.ReadAsync` reduces jitter to ~0.5-1.0ms by allowing the thread to wake up immediately upon packet arrival.
**Action:** When implementing C# TCP loop read mechanisms, use direct `ReadAsync` with a `stream == null` init-check, rather than polling `DataAvailable`.
