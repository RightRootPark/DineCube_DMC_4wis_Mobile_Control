1. **Identify Bottleneck**: In `Contrul_tester/MainFunction.cs`, the `ReceiveLoop` allocates a new `byte[] payload = new byte[24]` for every received packet to extract the data payload after scanning for the `0xFE, 0xFE` header. This creates unnecessary GC pressure during high-frequency packet processing (e.g., 10-100Hz).
2. **Optimize `ProcessPacket`**: Modify `ProcessPacket(byte[] buffer, int offset)` to take an `offset` parameter. Update it to read the packet fields directly from the main receive `buffer` by applying the offset.
3. **Update `ReceiveLoop`**: In `ReceiveLoop`, replace `byte[] payload = new byte[24]; Array.Copy(buffer, 2, payload, 0, 24); ProcessPacket(payload);` with `ProcessPacket(buffer, 2);`. This completely eliminates the per-packet array allocation and copy step.
4. **Compile & Test**: Build the `tmp_compile` project to verify the code changes do not break the build.
5. **Pre-commit Instructions**: Complete pre-commit steps to ensure proper testing, verification, review, and reflection are done.
6. **Submit PR**: Commit and push the changes as a PR with "⚡ Bolt: [performance improvement]" format.
