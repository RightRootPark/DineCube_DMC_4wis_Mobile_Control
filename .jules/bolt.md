## 2024-06-09 - Remove DataAvailable Polling to Eliminate Network Jitter
**Learning:** Polling `stream.DataAvailable` coupled with `Task.Delay(10)` introduces significant jitter (~10ms) and CPU overhead in tight TCP network loops like `ReceiveLoop`, which was directly affecting the smooth reception of drive status packets in this robotics dashboard.
**Action:** Always replace `DataAvailable` + `Task.Delay` polling patterns with direct, blocking `await stream.ReadAsync(...)` calls, and handle clean disconnections by checking if the read returns `0` bytes.
