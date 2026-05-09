## 2024-05-09 - Asynchronous Read Cancellation Safety
**Learning:** When replacing `DataAvailable` polling with `await stream.ReadAsync(..., cts.Token)` in long-running background loops (like `ReceiveLoop`), passing `receiveCts.Token` directly can cause `ObjectDisposedException` or `NullReferenceException` if the `receiveCts` is disposed on the main thread (e.g., during `Disconnect`) right as the `while` loop condition is evaluated.
**Action:** Always capture `CancellationTokenSource` instances into a local variable (`var cts = receiveCts; if (cts == null) return;`) before accessing the `.Token` property in background worker loops to ensure thread-safe cleanup.

## 2024-05-09 - Detecting Graceful TCP Closures
**Learning:** Polling `stream.DataAvailable` masks the standard way of detecting a graceful TCP close in .NET (which is when `stream.ReadAsync` returns `0`). In a polling loop, a disconnected stream just sits there forever without reading.
**Action:** When migrating away from `DataAvailable` polling, remember to explicitly handle the `if (read == 0)` case as a signal to trigger disconnection/cleanup logic.
