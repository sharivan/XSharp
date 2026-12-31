using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // The first upload reuses the table in the BK2. Each following
    // granted post displays the previous command, including stale bytes.
    internal sealed class Presentation : IDisposable
    {
        internal readonly record struct View(ushort X, ushort Y, ushort BackX, ushort BackY, byte Brightness);
        private readonly byte[] image, pending;
        private readonly byte[] visible = new byte[X2SpriteProjection.OamSize];
        private readonly IncrementalHash tables = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        private readonly BinaryWriter views = new(new MemoryStream());
        private readonly Pixels? video;
        private View current, next;
        private int displays, commands, parts;

        internal Presentation(BizHawkStart start, byte[] image, int firstPost)
        {
            this.image = image;
            Assert.Equal(544, start.InitialX2Oam.Length);
            Assert.Equal(544, start.InitialX2PendingOam.Length);
            pending = start.InitialX2PendingOam.ToArray();
            start.InitialX2Oam.Span.CopyTo(visible);
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_NEONS_VIDEO") is { Length: > 0 } path)
                video = new(path);
            var ram = start.LowRam.Span;
            current = next = new((ushort)start.CameraX, (ushort)start.CameraY,
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0xB9..]),
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0xBB..]), 0);
            while (displays < firstPost) Hold();
        }

        internal void Hold()
        {
            tables.AppendData(visible);
            views.Write(current.X);
            views.Write(current.Y);
            views.Write(current.BackX);
            views.Write(current.BackY);
            views.Write(current.Brightness);
            video?.Check(displays, visible, current);
            displays++;
        }

        internal void Ready(BizHawkStart start, X2ReadyAdmission ready)
        {
            var sprite = ready.ReadySprite(next.X);
            Submit(sprite is { } actor ? [actor] : [], next with { Brightness = (byte)ready.Ready.Brightness },
                start.LowRam.Span[0x9FF], (byte)start.HealthCapacity);
        }

        internal void Submit(ReadOnlySpan<X2Cx4SpriteRecord> records, View view, byte hp, byte capacity)
        {
            pending.CopyTo(visible, 0);
            current = next;
            Hold();
            next = view;
            commands++;
            X2SpriteProjection.HealthMeter(pending, hp, capacity);
            int accepted = X2SpriteProjection.Project(pending, image, view.X, view.Y, X2SpriteProjection.HudSlots, records);
            Assert.Equal(X2Cx4SpriteWork.Measure(image, view.Y, X2SpriteProjection.HudSlots, records).Accepted, accepted);
            parts += accepted;
        }

        internal void Check()
        {
            Assert.Equal((918, 892, 24984), (displays, commands, parts));
            Assert.Equal("6016A37A6296494B9DC3AC9B18264B35820C4A7ADD3C30D85398B92790A3EF2F",
                Convert.ToHexString(tables.GetHashAndReset()));
            Assert.Equal("35B24719E094B02103C9D161ECB1EB5C3913F0D619FED5B145A74167ADDF6D4F",
                Convert.ToHexString(SHA256.HashData(((MemoryStream)views.BaseStream).ToArray())));
        }

        public void Dispose()
        {
            tables.Dispose();
            views.Dispose();
        }
    }

    // These private memories supply the physical tile maps, tiles and colors
    // only. The command stream, scroll, fade and every OBJ come from XSharp.
    private sealed class Pixels
    {
        private readonly X2Mode1Display display = new();
        private readonly byte[] vram, cgram, hashes;
        private readonly uint[] pixels = new uint[X2Mode1Display.Width * X2Mode1Display.Height];
        private readonly byte[] rgb = new byte[X2Mode1Display.Width * X2Mode1Display.Height * 3];

        internal Pixels(string path)
        {
            byte[] Read(string name, int block, string expected)
            {
                var data = File.ReadAllBytes(Path.Combine(path, name));
                Assert.Equal(918 * block, data.Length);
                Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(data)));
                return data;
            }
            vram = Read("normal/VRAM.bin", 65536, "AFD066D7F0B6E09159628AB2040C46D1F0E3595822D4D59A547B2B28B7D01F13");
            cgram = Read("normal/CGRAM.bin", 512, "67DC765EFE9D84F3FE8D52DECDDB8AC1DB9E448260781745B4C8ED290B99117E");
            hashes = Read("rgb24.sha256", 32, "CB6CC685B8C1A540836297F38C40BA288265E55718A321A183BDCA4E2488EED2");
        }

        internal void Check(int frame, ReadOnlySpan<byte> oam, Presentation.View view)
        {
            display.Draw(pixels, vram.AsSpan(frame * 65536, 65536), cgram.AsSpan(frame * 512, 512),
                oam, view.X, view.Y, view.BackX, view.BackY, view.Brightness);
            for (int i = 0; i < pixels.Length; i++)
            {
                rgb[i * 3] = (byte)(pixels[i] >> 16);
                rgb[i * 3 + 1] = (byte)(pixels[i] >> 8);
                rgb[i * 3 + 2] = (byte)pixels[i];
            }
            Assert.True(hashes.AsSpan(32 * frame, 32).SequenceEqual(SHA256.HashData(rgb)),
                $"Native RGB24 mismatch at display {frame}, {view}.");
        }
    }
}
