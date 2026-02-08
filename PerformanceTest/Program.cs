using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Diagnostics;
using Contrul_tester;

namespace Contrul_tester
{
    public enum DriveMode { FourWS, Crab, Pivot }
}

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting Performance Test...");

        // Start Server
        var server = new TcpListener(IPAddress.Any, 5009);
        server.Start();

        var mainFunc = new MainFunction();

        var connectTask = mainFunc.ConnectAsync("127.0.0.1", 5009);
        var client = await server.AcceptTcpClientAsync();
        await connectTask;

        Console.WriteLine("Connected.");

        // Measure Latency
        int packetCount = 100;
        double totalLatency = 0;

        var stream = client.GetStream();
        byte[] packet = new byte[24];
        // Fill packet with dummy data
        for (int i = 0; i < 24; i++) packet[i] = (byte)i;

        var stopwatch = new Stopwatch();

        // We need a mechanism to signal when a packet is received
        TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
        int receivedCount = 0;

        mainFunc.OnStatusReceived += (vals, err) =>
        {
            stopwatch.Stop();
            // Console.WriteLine($"Packet {receivedCount} received in {stopwatch.Elapsed.TotalMilliseconds}ms");
            totalLatency += stopwatch.Elapsed.TotalMilliseconds;
            receivedCount++;
            tcs.TrySetResult(true);
        };

        Console.WriteLine($"Measuring latency for {packetCount} packets...");

        var random = new Random();

        for (int i = 0; i < packetCount; i++)
        {
            await Task.Delay(random.Next(5, 15)); // Random delay to desynchronize

            tcs = new TaskCompletionSource<bool>();
            stopwatch.Restart();
            await stream.WriteAsync(packet, 0, 24);
            await stream.FlushAsync();

            // Wait for receipt with timeout
            var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(1000));
            if (completedTask != tcs.Task)
            {
                Console.WriteLine($"Timeout waiting for packet {i}");
                break;
            }
        }

        Console.WriteLine($"Average Latency: {totalLatency / packetCount:F2} ms");

        mainFunc.Disconnect();
        server.Stop();
    }
}
