## 2024-05-24 - Remove stream.DataAvailable polling in TCP ReceiveLoop
**Learning:** Using `stream.DataAvailable` coupled with `Task.Delay(10)` creates unnecessary CPU polling overhead and introduces significant packet arrival jitter (~4.9-5.7ms) in high-frequency network loops.
**Action:** Replace `DataAvailable` polling with direct `await stream.ReadAsync`. Ensure a safe `stream == null` check with a small delay before `ReadAsync` to prevent a 100% CPU tight-loop regression when the stream is initializing. A return value of 0 from `ReadAsync` correctly signals server disconnection.
