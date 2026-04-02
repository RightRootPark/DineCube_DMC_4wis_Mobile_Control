using System;
using System.Diagnostics;
using System.Buffers.Binary;

public class Program
{
    public static void Main()
    {
        byte[] buffer = new byte[26];
        buffer[0] = 0xFE;
        buffer[1] = 0xFE;

        // Mock data
        int val1 = 1000;
        buffer[2] = (byte)(val1 >> 24);
        buffer[3] = (byte)(val1 >> 16);
        buffer[4] = (byte)(val1 >> 8);
        buffer[5] = (byte)val1;

        // Process Packet Old
        byte[] payload = new byte[24];
        Array.Copy(buffer, 2, payload, 0, 24);
        double[] valsOld = new double[5];
        int errOld = 0;
        for (int i = 0; i < 6; i++) {
            int idx = i * 4;
            int raw = (payload[idx] << 24) | (payload[idx + 1] << 16) | (payload[idx + 2] << 8) | payload[idx + 3];
            if (i < 5) valsOld[i] = raw / 100.0;
            else errOld = raw;
        }

        // Process Packet New
        double[] valsNew = new double[5];
        int errNew = 0;
        for (int i = 0; i < 6; i++) {
            int idx = 2 + i * 4;
            int raw = BinaryPrimitives.ReadInt32BigEndian(new ReadOnlySpan<byte>(buffer, idx, 4));
            if (i < 5) valsNew[i] = raw / 100.0;
            else errNew = raw;
        }

        Console.WriteLine($"Old: {valsOld[0]} New: {valsNew[0]}");
    }
}
