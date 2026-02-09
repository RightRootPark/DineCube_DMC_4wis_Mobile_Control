using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PerformanceTest
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Performance Benchmark...");

            // 1. Start Mock Server
            TcpListener server = new TcpListener(IPAddress.Any, 5009);
            server.Start();
            Console.WriteLine("Server started on port 5009");

            var serverTask = Task.Run(async () =>
            {
                var clientSocket = await server.AcceptTcpClientAsync();
                return clientSocket;
            });

            // 2. Start Client (MainFunction)
            MainFunction mainFunc = new MainFunction();
            TaskCompletionSource<double> tcs = new TaskCompletionSource<double>();

            // We'll use this to measure latency
            DateTime sendTime = DateTime.MinValue;
            double totalLatency = 0;
            int count = 0;
            int warmup = 10;
            int iterations = 100;

            mainFunc.OnStatusReceived += (vals, err, cycleTime) =>
            {
                DateTime receiveTime = DateTime.Now;
                double latency = (receiveTime - sendTime).TotalMilliseconds;

                if (count >= warmup)
                {
                    totalLatency += latency;
                    // Console.WriteLine($"Packet {count-warmup}: Latency = {latency:F3} ms");
                }

                tcs.TrySetResult(latency);
            };

            await mainFunc.ConnectAsync("127.0.0.1", 5009);
            var serverClient = await serverTask;
            var serverStream = serverClient.GetStream();

            Console.WriteLine("Connected. Starting benchmark...");

            // Prepare Packet
            byte[] packet = new byte[26];
            packet[0] = 0xFE;
            packet[1] = 0xFE;
            // Fill some dummy data (0s are fine for int parsing)

            // Run Loop
            for (int i = 0; i < warmup + iterations; i++)
            {
                tcs = new TaskCompletionSource<double>();
                sendTime = DateTime.Now;

                await serverStream.WriteAsync(packet, 0, packet.Length);
                await serverStream.FlushAsync();

                // Wait for response with timeout
                var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(1000));
                if (completedTask != tcs.Task)
                {
                    Console.WriteLine("Timeout waiting for packet!");
                    break;
                }

                count++;
                // Small delay between packets to simulate 100Hz server or just manual pacing
                await Task.Delay(20);
            }

            double avgLatency = totalLatency / iterations;
            Console.WriteLine($"Average Latency over {iterations} packets: {avgLatency:F3} ms");

            mainFunc.Disconnect();
            serverClient.Close();
            server.Stop();
        }
    }
}
