1. **Analyze target:** Eliminate GC allocation in high-frequency packet parsing.
2. **Current state:** `Contrul_tester/MainFunction.cs` inside `ReceiveLoop` allocates `byte[] payload = new byte[24]` on every received packet.
3. **Proposed change:**
   - Modify `ProcessPacket(byte[] buffer)` in `Contrul_tester/MainFunction.cs` to `ProcessPacket(byte[] buffer, int offset)`.
   - Update `ReceiveLoop` to call `ProcessPacket(buffer, 2)` instead of copying to a new `payload` array.
   - For consistency, apply the same method signature change to `Contrul_tester_WinForms/MainFunction.cs` (`ProcessPacket(byte[] buffer, int offset = 0)`).
   - Test both via isolated dummy .NET projects to confirm they compile and pass logic tests (using `/p:EnableWindowsTargeting=true` or similar approach as per memory).
4. **Pre-commit step:** "Complete pre-commit steps to ensure proper testing, verification, review, and reflection are done."
5. **Submit:** Commit and submit with title "⚡ Bolt: Remove array allocation in packet processing".
