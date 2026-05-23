## 2024-05-30 - Buffer Allocation in ReceiveLoop
**Learning:** High-frequency packet parsing loops often unnecessarily allocate new arrays (`byte[] payload = new byte[24];`) and use `Array.Copy` per packet when direct buffer offset access is possible.
**Action:** Always check if processing functions can be modified to accept an `offset` parameter to read directly from the existing network `buffer` array, achieving zero-copy parsing.
