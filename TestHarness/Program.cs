using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Contrul_tester;

namespace TestHarness
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Mock Server...");
            TcpListener server = new TcpListener(IPAddress.Any, 5009);
            server.Start();

            var serverTask = Task.Run(async () => {
                var client = await server.AcceptTcpClientAsync();
                var stream = client.GetStream();

                // Send some valid packets with 0xFE 0xFE header
                byte[] packet = new byte[26];
                packet[0] = 0xFE;
                packet[1] = 0xFE;

                // Send 3 packets
                for (int i=0; i<3; i++) {
                    await stream.WriteAsync(packet, 0, 26);
                    await Task.Delay(50);
                }

                client.Close();
                server.Stop();
            });

            Console.WriteLine("Starting MainFunction client...");
            var mainFunc = new MainFunction();

            int packetsReceived = 0;
            mainFunc.OnStatusReceived += (vals, err, ms) => {
                packetsReceived++;
                Console.WriteLine($"Received packet {packetsReceived} with {ms}ms delta.");
            };

            mainFunc.OnConnectionChanged += (isConnected) => {
                Console.WriteLine($"Connection changed: {isConnected}");
            };

            await mainFunc.ConnectAsync("127.0.0.1", 5009);

            await Task.Delay(1000);

            mainFunc.Disconnect();
            Console.WriteLine($"Test complete. Packets received: {packetsReceived}");
            if (packetsReceived == 3) {
                Console.WriteLine("SUCCESS!");
            } else {
                Console.WriteLine("FAILED!");
            }
        }
    }
}
