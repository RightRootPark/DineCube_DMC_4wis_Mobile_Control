
## 2025-02-09 - Zero-Allocation Buffer Parsing
**Learning:** High-frequency packet processing methods (`ReceiveLoop` and `ProcessPacket`) in this application originally allocated a new `byte[]` and copied data into it for every received network packet, which causes significant GC pressure on the UI thread due to the `Dispatcher.Invoke` calls waiting on it.
**Action:** Always parse data directly from the main network receive `buffer` by passing an `offset` index into parsing methods instead of creating intermediate arrays and using `Array.Copy`.
