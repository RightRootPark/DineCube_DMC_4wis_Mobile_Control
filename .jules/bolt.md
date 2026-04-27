
## 2024-05-24 - Thread-safe CancellationToken Capture Pattern
**Learning:** When using `CancellationTokenSource` to break out of blocking networking tasks like `ReadAsync`, directly referencing a disposable class field (like `receiveCts.Token`) within a `while` loop can cause `NullReferenceException`s if the `Disconnect()` method executes concurrently on another thread and sets `receiveCts = null`.
**Action:** Always capture the `CancellationTokenSource` in a local variable before loop evaluation (`var cts = receiveCts; while (... && cts != null)`), and wrap the inner operations in a try-catch for `OperationCanceledException`.
