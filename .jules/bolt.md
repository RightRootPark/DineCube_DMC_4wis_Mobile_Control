## 2024-06-12 - Remove DataAvailable Polling
**Learning:** Checking `stream.DataAvailable` paired with `Task.Delay` in network receive loops introduces significant CPU polling overhead and packet arrival jitter (up to ~5ms variation) which affects smooth robotic control packet parsing.
**Action:** Always replace `DataAvailable` polling with direct `await stream.ReadAsync`, and handle `0` byte returns correctly to detect graceful server disconnections. Include a small `stream == null` safety delay to prevent 100% CPU spinning during initialization.
