## 2024-05-24 - File Truncation in Tooling
**Learning:** `read_file` and `cat` outputs can be silently truncated by the agent tooling when files are large (e.g., `MainFunction.cs` at > 300 lines), causing plans to fail Groundedness reviews because method bodies are missing from context.
**Action:** Always use `grep -n -C 20 "MethodName"` to reliably fetch and verify the exact structure of target functions before proposing a plan, rather than relying on full-file reads.
