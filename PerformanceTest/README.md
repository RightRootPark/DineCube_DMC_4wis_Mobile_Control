# Performance Test Harness

This directory contains a standalone test harness to verify the latency improvements in `Contrul_tester_WinForms/MainFunction.cs`.

## How to Run

1.  Navigate to this directory.
2.  Run `dotnet run`.

## What it does

1.  Starts a local TCP server on port 5009.
2.  Connects `MainFunction` to the server.
3.  Sends 100 packets with random jitter.
4.  Measures the round-trip time (Server Send -> Client Process -> Event Fired).

## Expected Results

-   **Before Optimization:** Average Latency ~7-8 ms (due to 10ms polling interval).
-   **After Optimization:** Average Latency < 1 ms (typically ~0.2-0.3 ms).
