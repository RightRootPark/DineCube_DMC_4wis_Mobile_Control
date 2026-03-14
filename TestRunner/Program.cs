using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Contrul_tester;

namespace TestRunner
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Test Runner...");
            int port = 5009;
            var listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            var mf = new MainFunction();
            mf.OnLog += (msg) => Console.WriteLine($"[MainFunction LOG]: {msg}");
            mf.OnStatusReceived += (vals, err) =>
            {
                Console.WriteLine($"[MainFunction] Received: Accel={vals[0]}, RF={vals[1]}, Err={err}");
            };

            var connectTask = mf.ConnectAsync("127.0.0.1", port);

            var client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("Server: Client connected.");

            await connectTask;
            Console.WriteLine("Client: Connected successfully.");

            // Give the ReceiveLoop a moment to start
            await Task.Delay(100);

            var stream = client.GetStream();

            // Send valid 24-byte packet (WinForms format)
            byte[] packet = new byte[24];
            // Just populate with some non-zero data
            packet[3] = 100; // 1.00

            await stream.WriteAsync(packet, 0, packet.Length);
            await stream.FlushAsync();
            Console.WriteLine("Server: Sent 24 bytes.");

            await Task.Delay(500);

            // Test disconnection
            Console.WriteLine("Server: Closing connection to trigger zero-byte read...");
            client.Close();
            listener.Stop();

            await Task.Delay(500);

            if (!mf.IsConnected)
            {
                Console.WriteLine("TEST PASSED: Client disconnected gracefully on zero-byte read.");
            }
            else
            {
                Console.WriteLine("TEST FAILED: Client still reports connected.");
            }
        }
    }
}
