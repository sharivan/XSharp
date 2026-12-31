using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using XSharp.Engine.IO;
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
        internal sealed record Reference(string DirectoryVariable, int Displays, int Commands, int Parts,
            string Views, string Oam, string Vram, string Cgram, string Rgb24);

        internal static readonly Reference Neons = new("XSHARP_TEST_X2_NEONS_VIDEO", 918, 892, 24984,
            "35B24719E094B02103C9D161ECB1EB5C3913F0D619FED5B145A74167ADDF6D4F",
            "6016A37A6296494B9DC3AC9B18264B35820C4A7ADD3C30D85398B92790A3EF2F",
            "AFD066D7F0B6E09159628AB2040C46D1F0E3595822D4D59A547B2B28B7D01F13",
            "67DC765EFE9D84F3FE8D52DECDDB8AC1DB9E448260781745B4C8ED290B99117E",
            "CB6CC685B8C1A540836297F38C40BA288265E55718A321A183BDCA4E2488EED2");

        internal static readonly Reference Burner = new("XSHARP_TEST_X2_BURNER_VIDEO", 798, 774, 21088,
            "BEA4F6AB171A4AF71C0F72B1963101EE4414AB26D7B499A7304BC2340FE2F111",
            "85184A374BD55508853782ECDB8C5A9A2C77231AFF83BDE959FA454DBB8B8912",
            "7B17AFE1AE7B1AFF547F704319BC33FF128E61B3A68D583E7AEABB2782DFB4F5",
            "D31A6A57C15F9FB4265B37008A570DE8C9D18438883CCD0767B792A4F7941916",
            "621167209D3C4323D0F395E5558264BD37A7CAD732F1A967508E579A2CA28154");

        internal static readonly Reference Slope = new("XSHARP_TEST_X2_SLOPE_VIDEO", 569, 568, 20809,
            "EE035AB6D58581B9DF519A5791B26C2E38A5E6DDC9055439F20E692BA693AB21",
            "E4FE97BF6FE880594217A4930D8FAD81F72E0CC9A07208AC3A7EF45CA08F70BC",
            "CFE41E55D5CF3E971716AAF6AB1D0065A4920A050004C342683371D0FBCC89EC",
            "29F7DB81621F8736FF8AA367F29D750CE9FFC0996ED40637F04E9E476DDDD46B",
            "87FCC7F798E773687940FE38412657330D130A62CC965C9D67C17753526EF0C0");

        internal readonly record struct View(ushort X, ushort Y, ushort BackX, ushort BackY, byte Brightness);
        private readonly byte[] image, pending;
        private readonly byte[] visible = new byte[X2SpriteProjection.OamSize];
        private readonly Reference reference;
        private readonly BinaryWriter views = new(new MemoryStream());
        private readonly Pixels video;
        internal X2Mode1VideoMemory Memory => video.Memory;
        private View current, next;
        private int displays, commands, parts;

        internal Presentation(BizHawkStart start, byte[] image, int firstPost, Reference reference)
        {
            this.image = image;
            this.reference = reference;
            Assert.Equal(544, start.InitialX2Oam.Length);
            Assert.Equal(544, start.InitialX2PendingOam.Length);
            pending = start.InitialX2PendingOam.ToArray();
            start.InitialX2Oam.Span.CopyTo(visible);
            var ram = start.LowRam.Span;
            current = next = new((ushort)start.CameraX, (ushort)start.CameraY,
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0xB9..]),
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0xBB..]), ram[0xB4]);
            video = new(start, image, current, reference);
            while (displays < firstPost) Hold();
        }

        internal void Hold()
        {
            views.Write(current.X);
            views.Write(current.Y);
            views.Write(current.BackX);
            views.Write(current.BackY);
            views.Write(current.Brightness);
            video.Check(displays, visible, current);
            displays++;
        }

        internal void Ready(BizHawkStart start, X2ReadyAdmission ready)
        {
            var sprite = ready.ReadySprite(next.X);
            Submit(sprite is { } actor ? [actor] : [], next with { Brightness = (byte)ready.Ready.Brightness },
                start.LowRam.Span[0x9FF], (byte)start.HealthCapacity);
        }

        internal void Submit(ReadOnlySpan<X2Cx4SpriteRecord> records, View view, byte hp, byte capacity,
            byte? energy = null)
        {
            pending.CopyTo(visible, 0);
            current = next;
            Hold();
            next = view;
            commands++;
            X2SpriteProjection.HealthMeter(pending, hp, capacity, energy);
            int accepted = X2SpriteProjection.Project(pending, image, view.X, view.Y, X2SpriteProjection.HudSlots, records);
            Assert.Equal(X2Cx4SpriteWork.Measure(image, view.Y, X2SpriteProjection.HudSlots, records).Accepted, accepted);
            parts += accepted;
        }

        internal void Check()
        {
            Assert.Equal((reference.Displays, reference.Commands, reference.Parts), (displays, commands, parts));
            video.Finish();
            Assert.Equal(reference.Views,
                Convert.ToHexString(SHA256.HashData(((MemoryStream)views.BaseStream).ToArray())));
        }

        public void Dispose()
        {
            views.Dispose();
            video.Dispose();
        }
    }

    // Only the opening BK2, the level package, the input stream and the
    // caller's image feed this path. Optional observations are read after
    // each generated output for first-divergence diagnostics.
    private sealed class Pixels : IDisposable
    {
        private readonly X2Mode1Display display = new();
        private readonly Func<bool, ushort, ushort, ushort> readMap;
        private readonly int foreground, background;
        private Presentation.View previous;
        private readonly Control objects, tiles, colors, digests;
        private readonly Presentation.Reference reference;
        private readonly uint[] pixels = new uint[X2Mode1Display.Width * X2Mode1Display.Height];
        private readonly byte[] rgb = new byte[X2Mode1Display.Width * X2Mode1Display.Height * 3];
        internal X2Mode1VideoMemory Memory { get; }

        internal Pixels(BizHawkStart start, byte[] image, Presentation.View initial, Presentation.Reference reference,
            [CallerFilePath] string source = "")
        {
            this.reference = reference;
            objects = new("normal/OAM.bin", 544, reference);
            tiles = new("normal/VRAM.bin", 65536, reference);
            colors = new("normal/CGRAM.bin", 512, reference);
            digests = new("rgb24.sha256", 32, reference);
            var ram = start.LowRam.Span;
            previous = initial;
            Memory = new(image, start.InitialX2Vram.Span, start.InitialX2Cgram.Span, ram.Slice(0x300, 512));
            foreground = BinaryPrimitives.ReadInt32LittleEndian(ram[0x9C5..]) & 0xFFFFFF;
            background = BinaryPrimitives.ReadInt32LittleEndian(ram[0x9C8..]) & 0xFFFFFF;
            using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
                "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", $"{start.Stage:D2}.xlevel"));
            var data = LevelPackage.Read(stream).Entries;
            var layouts = data["layouts/layouts.json"];
            var scenes = data["scenes/scenes.json"];
            var blocks = data["blocks/blocks.json"];
            readMap = (bg, x, y) =>
            {
                int scene = layouts[bg ? 1 : 0].GetProperty("scenes")[y / 256][x / 256].GetInt32();
                int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
                return blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetUInt16();
            };
        }

        internal void Check(int frame, ReadOnlySpan<byte> oam, Presentation.View view)
        {
            Memory.Stream(previous.X, previous.Y, view.X, view.Y, false, foreground, readMap);
            Memory.Stream(previous.BackX, previous.BackY, view.BackX, view.BackY, true, background, readMap);
            previous = view;
            display.Draw(pixels, Memory.Vram, Memory.Cgram,
                oam, view.X, view.Y, view.BackX, view.BackY, view.Brightness);
            for (int i = 0; i < pixels.Length; i++)
            {
                rgb[i * 3] = (byte)(pixels[i] >> 16);
                rgb[i * 3 + 1] = (byte)(pixels[i] >> 8);
                rgb[i * 3 + 2] = (byte)pixels[i];
            }
            objects.Append(frame, oam);
            tiles.Append(frame, Memory.Vram);
            colors.Append(frame, Memory.Cgram);
            digests.Append(frame, SHA256.HashData(rgb));
        }

        internal void Finish()
        {
            objects.Verify(reference.Oam);
            tiles.Verify(reference.Vram);
            colors.Verify(reference.Cgram);
            digests.Verify(reference.Rgb24);
        }

        public void Dispose()
        {
            objects.Dispose();
            tiles.Dispose();
            colors.Dispose();
            digests.Dispose();
        }

        private sealed class Control(string name, int size, Presentation.Reference reference) : IDisposable
        {
            private readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            private readonly byte[] expected = new byte[size];
            private FileStream? stream;

            internal void Append(int frame, ReadOnlySpan<byte> data)
            {
                Assert.Equal(size, data.Length);
                hash.AppendData(data);
                if (frame == 0 && Environment.GetEnvironmentVariable(reference.DirectoryVariable) is { Length: > 0 } path)
                {
                    stream = File.OpenRead(Path.Combine(path, name));
                    Assert.Equal(reference.Displays * size, stream.Length);
                }
                if (stream == null) return;
                stream.ReadExactly(expected);
                int i = data.CommonPrefixLength(expected);
                if (i < data.Length)
                    Assert.Fail($"{name} display {frame} +${i:X4} expected ${expected[i]:X2}, got ${data[i]:X2}.");
            }

            internal void Verify(string digest) => Assert.Equal(digest, Convert.ToHexString(hash.GetHashAndReset()));

            public void Dispose()
            {
                hash.Dispose();
                stream?.Dispose();
            }
        }
    }
}
