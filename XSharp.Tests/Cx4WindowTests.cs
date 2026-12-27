using System.Security.Cryptography;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class Cx4WindowTests
{
    [Fact]
    public void BothDevicePagesMatchThe79X2AndX3Command22Trials()
    {
        // SHA256 of the concatenated binary digests in direct.trials[*][3]
        // of docs/parity/native-cx4-windows/windows.json, in source order.
        using var hashes = new MemoryStream();
        var pages = new byte[512];
        void Check(int left, int top, int x, int y, int lo, int hi, int bias)
        {
            Array.Fill(pages, (byte) 0x5A);
            Cx4Window.Generate(pages, left, top, x, y, lo, hi, bias);
            hashes.Write(SHA256.HashData(pages));
        }

        foreach (int dy in new[] { -224, -2, -1, 0, 1, 2, 95, 190, 221, 222, 223, 224, 225 })
            Check(256, 224, 380, 224 + dy, 240, 16, 0);
        foreach (int x in new[] { 0, 255, 256, 257, 511, 512, 513 })
            foreach (int bias in new[] { 0, 1, 255, 256 })
                Check(256, 224, x, 224, 0, 0, bias);
        foreach (int angle in new[] { 0, 1, 16, 32, 64, 96, 110, 111, 112, 126, 127, 128, 129, 160, 192, 224, 239, 254, 255 })
        {
            Check(0, 0, 126, 94, angle, angle, 256);
            Check(128, 123, 251, 247, (angle - 16) & 65535, angle + 16, 0);
        }

        Assert.Equal(79 * 32, hashes.Length);
        Assert.Equal("0214401FFB84777EEC6697B1397EF3C656A117F93A23BCD364BE33F21CB79303",
            Convert.ToHexString(SHA256.HashData(hashes.ToArray())));
    }
}
