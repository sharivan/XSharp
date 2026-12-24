using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine.Levels;
using XSharp.Exporter;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeLevelAnimationTests
{
    [Theory]
    [InlineData("""{"Frames":null}""")]
    [InlineData("""{"Frames":[null]}""")]
    [InlineData("""{"Frames":[{"Duration":1,"Colors":null}]}""")]
    [InlineData("""{"Frames":[{"Duration":1,"Colors":[0]},null]}""")]
    [InlineData("""{"FirstColor":2147483647,"Frames":[{"Duration":1,"Colors":[0,1]}]}""")]
    public void InvalidPaletteSequencesFailBeforePreparingTheLevel(string json)
    {
        var program = JsonSerializer.Deserialize<PaletteAnimationData>(json)!;
        Assert.Throws<InvalidDataException>(program.Validate);
    }

    [SupportedRomFact(0)]
    public void X1FortressPaletteFollowsNineHorizontalCheckpointsInTheSource()
    {
        var rom = File.ReadAllBytes(RomPath(0));
        int header = rom.Length % 32768;
        int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(
            rom.AsSpan(header + ((address >> 16 & 127) * 32768) + (address & 32767), 2));

        var writer = new LevelWriter();
        writer.Load(RomPath(0), 10);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var json = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var actor = Assert.Single(json.RootElement.EnumerateArray(), row =>
            row.GetProperty("ClassName").GetString() == "env_palette_animation" &&
            row.GetProperty("Properties").TryGetProperty("HorizontalStep", out _)).GetProperty("Properties");
        Assert.Equal("2048", actor.GetProperty("origin").GetProperty("x").GetString());
        Assert.Equal("1408", actor.GetProperty("origin").GetProperty("y").GetString());
        Assert.Equal(128, actor.GetProperty("HorizontalStep").GetInt32());
        Assert.True(actor.GetProperty("SpawnOnCameraColumn").GetBoolean());
        Assert.False(actor.GetProperty("Respawnable").GetBoolean());
        Assert.False(actor.GetProperty("KillOnOffscreen").GetBoolean());
        using var input = archive.GetEntry(actor.GetProperty("Program").GetString()!)!.Open();
        var sequence = JsonSerializer.Deserialize<PaletteAnimationData>(input)!;
        sequence.Validate();
        Assert.Equal(80, sequence.FirstColor);
        Assert.Equal(-1, sequence.LoopFrame);
        Assert.Equal(9, sequence.Frames.Length);
        // $82:FF6E starts at $A6. $82:8011 consults bank $86 and transfers
        // the specified colors from bank $85 into the shared palette.
        for (int i = 0; i < sequence.Frames.Length; i++)
        {
            int list = 0x860000 + Word(0x868133 + 0xA6 + 2 * i);
            Assert.Equal(0x10, Word(list) & 255);
            Assert.Equal(0x50, Word(list + 3));
            int colors = 0x850000 + Word(list + 1);
            Assert.Equal(16, sequence.Frames[i].Colors.Length);
            for (int color = 0; color < 16; color++)
                Assert.Equal(Word(colors + color * 2), sequence.Frames[i].Colors[color]);
        }
    }

    private sealed class TileTransferProbe : XSharp.MegaEDX.MMXCore
    {
        internal string Transfer(int game, ushort stage, int selector, int offset, int count)
        {
            LoadNewRom(RomPath(game));
            Init();
            Assert.NotEqual(0, CheckROM());
            SetLevel(stage, 0, 0, selector, 0);
            Array.Fill(vram, (byte)0xCD);
            LoadTiles();
            return Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(vram.AsSpan(offset, count)));
        }
    }

    [SupportedRomFact(0, 1, 2)]
    public void DynamicTileTransferPaletteRequestsAllResolveToEmptyLists()
    {
        foreach (var (game, directory, end, paletteTable) in new[]
            { (0, 0x321D5, 0x34, 0x30133), (1, 0x31D6A, 0x36, 0x3017A), (2, 0x32085, 0x5A, 0x30180) })
        {
            var rom = File.ReadAllBytes(RomPath(game));
            int header = rom.Length % 0x8000;
            int Word(int offset) => BitConverter.ToUInt16(rom, header + offset);
            int requests = 0;
            for (int selector = Word(directory); selector < end; selector += 2)
            {
                int list = directory + Word(directory + selector);
                for (int entry = list; Word(entry) != 0; entry += 9)
                {
                    int request = Word(entry + 7);
                    Assert.Equal(12, request);
                    Assert.Equal(0, rom[header + 0x30000 + (Word(paletteTable + request) & 0x7FFF)]);
                    requests++;
                }
            }
            Assert.Equal(new[] { 7, 3, 17 }[game], requests);
        }
    }

    [SupportedRomFact(0)]
    public void X1AlternateBasePaletteWritesMatchTheInventoryBranchForEverySelector()
    {
        var rom = File.ReadAllBytes(RomPath(0));
        int header = rom.Length % 32768;
        int Word(int offset) => BitConverter.ToUInt16(rom, header + offset);
        var branch = Convert.FromHexString("08C2306402AD7A1F29FF00C90400F011C90600D0162C8F1F5011A90A008502800A2C951F5005A90A008502");
        Assert.Equal(branch, rom.AsSpan(header + 0x34FD, branch.Length).ToArray());
        const int table = 0x32260;
        foreach (int stage in new[] { 4, 6 })
        {
            using var file = File.OpenRead(Path.Combine(Root, $"XSharp.LevelSandbox/Assets/Levels/X1/{stage:00}.xlevel"));
            var package = XSharp.Engine.IO.LevelPackage.Read(file);
            for (int selector = 0; selector < 5; selector++)
            {
                var state = package.AvailableResourceStates.First(s => s.Palette == selector);
                var snapshot = package.ForResources(state);
                foreach (var layer in new[] { "Foreground", "Background" })
                {
                    var colors = snapshot.Entries[$"palettes/{layer}PaletteAlternate.json"].GetProperty("colors");
                    int record = table + Word(table + Word(table + stage * 2) + selector * 2 + 10);
                    Assert.NotEqual(0xFFFF, Word(record));
                    for (; Word(record) != 0xFFFF; record += 3)
                    {
                        int first = rom[header + record + 2];
                        for (int i = 0; i < 16; i++)
                        {
                            int raw = Word(0x20000 + Word(record) + i * 2);
                            int rgba = i == 0 ? 0 : unchecked((int)0xFF000000) |
                                ((raw & 31) << 3) | ((raw & 0x3E0) << 6) | ((raw & 0x7C00) << 9);
                            Assert.Equal($"#{rgba:X8}", colors[first + i].GetString());
                        }
                    }
                }
            }
        }
    }

    [Theory]
    [InlineData(0x9FF, 0, false)]
    [InlineData(0xA00, 0xABF, true)]
    [InlineData(0xA00, 0xAC0, false)]
    [InlineData(0xDFF, 0x880, true)]
    [InlineData(0xE00, 0x880, false)]
    [InlineData(0xF7F, 0x87F, true)]
    [InlineData(0xF80, 0, false)]
    public void ScrollingOverlayTracksCameraAndCompletesItsEnvelope(int x, int y, bool active)
    {
        var overlay = new XSharp.Engine.Entities.Logical.ScrollingOverlay
        {
            ActivationBounds = new(0xA00, 0, 0x400, 0xAC0),
            AdditionalBounds = new(0xE00, 0, 0x180, 0x880)
        };
        for (int i = 0; i < 33; i++)
        {
            overlay.Advance(x, y);
            Assert.False(overlay.Visible);
        }
        overlay.Advance(x, y);
        Assert.Equal(active, overlay.Visible);
        if (!active) return;
        Assert.Equal(65534, overlay.Offset);
        Assert.Equal((2, 1, 1), (overlay.Intensity(0), overlay.Intensity(4), overlay.Intensity(5)));
        for (int i = 1; i < 12; i++) overlay.Advance(x, y);
        Assert.Equal((13, 9, 8), (overlay.Intensity(0), overlay.Intensity(4), overlay.Intensity(5)));
        overlay.Advance(0xB00, y);
        Assert.Equal((ushort)(65536 - 26 + 0xB00 - x), overlay.Offset);
        overlay.Advance(0, 0);
        Assert.Equal(13, overlay.Intensity(0));
        for (int i = 0; i < 15; i++) overlay.Advance(0, 0);
        Assert.True(overlay.Visible);
        overlay.Advance(0, 0);
        Assert.False(overlay.Visible);
    }

    [Theory]
    [InlineData(15, 15)]
    [InlineData(16, 16)]
    [InlineData(17, 16)]
    [InlineData(263, 16)]
    [InlineData(264, 8)]
    [InlineData(530, 274)]
    public void ParallaxPlaneCorrectsBothAxesUsingNativeDistanceThresholds(int distance, int expected)
    {
        var actor = new XSharp.Engine.Entities.Logical.ParallaxPlane
        {
            InitialScroll = new(600, 600), MaxStep = 16, WrapCorrection = 256
        };
        actor.Advance(0, new(1201 + distance * 2, 1201 - distance * 2));
        Assert.Equal(600 + expected, actor.Scroll.X.Floor());
        Assert.Equal(600 - expected, actor.Scroll.Y.Floor());
    }

    [Fact]
    public void ParallaxPlaneLatchesAndCompletesTheIntroRampEvenIfPlayerTurnsBack()
    {
        var actor = new XSharp.Engine.Entities.Logical.ParallaxPlane
        {
            ActivationX = 0x1A10, StartDelay = 140, BackgroundFadeOutFrames = 124, FadeFrames = 127,
            InitialScroll = new(192, 0), CameraOffset = new(-2560, -128), MaxStep = 16, WrapCorrection = 256
        };
        var camera = new XSharp.Math.Fixed.Geometry.Vector(0x1990, 0x100);
        actor.Advance(0x1A0F, camera);
        Assert.False(actor.Active);
        actor.Advance(0x1A10, camera);
        for (int i = 1; i < 140; i++)
        {
            actor.Advance(0, camera);
            Assert.Equal(System.Math.Min(31, i >> 2), actor.BackgroundDarkness);
        }
        Assert.False(actor.Active);
        for (int tick = 1; tick <= 127; tick++)
        {
            actor.Advance(0, camera);
            Assert.True(actor.Active);
            Assert.Equal((127 - tick) >> 2, actor.Darkness);
            Assert.Equal(actor.Darkness, actor.BackgroundDarkness);
            Assert.Equal(0, actor.Scroll.Y.Floor());
            if (tick == 1) Assert.Equal(456, actor.Scroll.X.Floor());
        }
        Assert.Equal(712, actor.Scroll.X.Floor());
    }

    [Fact]
    public void IntroBackgroundResetsBeforePlaneActivationAndTracksTheLastRoom()
    {
        var actor = new XSharp.Engine.Entities.Logical.ParallaxPlane
        {
            ActivationX = 0x1A10, StartDelay = 140, BackgroundSwitchFrame = 132,
            BackgroundOffset = new(0x100, 0x3F0), MaxStep = 16, WrapCorrection = 256
        };
        var camera = new XSharp.Math.Fixed.Geometry.Vector(0x1A00, 0x100);
        for (int i = 0; i < 132; i++)
        {
            actor.Advance(0x1A10, camera);
            Assert.False(actor.ControlsBackground);
        }
        actor.Advance(0, camera);
        Assert.True(actor.ControlsBackground);
        Assert.False(actor.Active);
        Assert.Equal(0, actor.BackgroundCameraPosition.X.Floor());
        actor.Advance(0, camera);
        Assert.Equal(0xD00, actor.BackgroundCameraPosition.X.Floor());
        Assert.Equal(0x370, actor.BackgroundCameraPosition.Y.Floor());
        for (int i = 0; i < 16; i++) actor.Advance(0, camera);
        Assert.True(actor.Active);
        Assert.Equal(0xE00, actor.BackgroundCameraPosition.X.Floor());
        Assert.Equal(0x470, actor.BackgroundCameraPosition.Y.Floor());
        actor.Advance(0, new(0x1A03, 0x103));
        Assert.Equal(0xE01, actor.BackgroundCameraPosition.X.Floor());
        Assert.Equal(0x471, actor.BackgroundCameraPosition.Y.Floor());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    public void IntroBackgroundRiseWaitsForFadeAndPlayerThenRunsToCompletion(int extraWait)
    {
        var actor = new XSharp.Engine.Entities.Logical.ParallaxPlane
        {
            ActivationX = 0x1A10, StartDelay = 140, FadeFrames = 127,
            BackgroundSwitchFrame = 132, BackgroundOffset = new(0x100, 0x3F0),
            BackgroundRiseDelay = 30, BackgroundRiseX = 0x1AFE, BackgroundRisePixels = 157,
            RestoredBackgroundOffset = new(0x80, 0x180), MaxStep = 16, WrapCorrection = 256
        };
        var camera = new XSharp.Math.Fixed.Geometry.Vector(0x1A00, 0x100);
        for (int i = 0; i < 140 + 127 + 30; i++)
            actor.Advance(0x1AFE, camera);
        for (int i = 0; i < extraWait; i++)
            actor.Advance(0x1AFD, camera);
        actor.Advance(0x1AFE, camera);
        Assert.Equal(0x470, actor.BackgroundCameraPosition.Y.Floor());
        for (int i = 1; i <= 170; i++)
        {
            actor.Advance(0x1AFD, camera);
            Assert.Equal(0x470 + System.Math.Min(i, 157), actor.BackgroundCameraPosition.Y.Floor());
        }
        var scroll = actor.Scroll;
        actor.RestoreBackground();
        for (int i = 0; i < 20; i++)
            actor.Advance(0x1AFE, new(0x1A20, 0x100));
        Assert.Equal(0xD90, actor.BackgroundCameraPosition.X.Floor());
        Assert.Equal(0x200, actor.BackgroundCameraPosition.Y.Floor());
        Assert.Equal(scroll, actor.Scroll);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnowWaitsForTheInnerZoneAndFinishesBothRamps(bool stopDuringRise)
    {
        var actor = new XSharp.Engine.Entities.Logical.ScrollingOverlay
        {
            Snowfall = true, ScrollStep = 1, VerticalStep = -1, StartDelay = 1,
            ActivationBounds = new(3841, 513, 1247, 256),
            SustainBounds = new(3825, 497, 1279, 288),
            PresenceBounds = new(3521, 193, 1631, 640)
        };
        void Tick(int count, int x = 3841, int y = 513)
        {
            for (int i = 0; i < count; i++) actor.Advance(x, y);
        }
        Tick(100, 3840);
        Tick(100, 5088);
        Tick(100, 4000, 512);
        Tick(100, 4000, 769);
        Assert.False(actor.Visible);
        Tick(1 + 3 + 63);
        Assert.False(actor.Visible);
        Assert.Equal(7, actor.Darkness);
        Tick(1);
        Assert.True(actor.Visible);
        Assert.Equal(0, actor.Darkness);
        Assert.Equal(new XSharp.Graphics.Color(8, 8, 8, 128), actor.SnowTone(0x72CA));
        Tick(1, 3845, 513);
        Assert.Equal((5, 65535), (actor.Offset, actor.VerticalOffset));
        if (stopDuringRise) actor.StopSnowfall();
        Tick(29, 3840, 512);
        Assert.Equal(new XSharp.Graphics.Color(82, 180, 230, 128), actor.SnowTone(0x72CA));
        if (!stopDuringRise)
        {
            Tick(50, 3825, 497);
            Assert.True(actor.Visible);
            Tick(1, 3824, 497);
        }
        else Tick(1);
        Tick(29);
        Assert.True(actor.Visible);
        Assert.Equal(new XSharp.Graphics.Color(8, 8, 8, 128), actor.SnowTone(0x72CA));
        Tick(1);
        Assert.False(actor.Visible);
        Assert.Equal(7, actor.Darkness);
        Tick(64 + 60 + 3 + 63);
        Assert.False(actor.Visible);
        Tick(1);
        Assert.Equal(!stopDuringRise, actor.Visible);
    }

    [SupportedRomFact(2)]
    public void X3SceneryPlanesMatchTheNativeTwoBitTilePages()
    {
        var writer = new LevelWriter();
        foreach (var (stage, width, digest) in new[]
        {
            (0, 512, "09afc4ef60becebd3a71ae3605aabb2bb377815e8e673261749838f7094cef9f"),
            (3, 512, "58896cdf9df53bc9895d4f3c1b09ad79cdce17acc887254e9d06b1c81e03b606"),
            (2, 256, "be9c46ee9a532aa8a20cf025cb179f211565163aefabc94d907c305deef3ec39"),
            (1, 0, "")
        })
        {
            writer.Load(RomPath(2), stage);
            using var stream = new MemoryStream();
            writer.Save(stream, false);
            stream.Position = 0;
            using var archive = new ZipArchive(stream);
            using var entities = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
            Assert.Equal(stage == 2 ? 3 : stage == 3 ? 1 : 0, entities.RootElement.EnumerateArray()
                .Count(e => e.GetProperty("ClassName").GetString() == "env_scrolling_overlay"));
            Assert.Equal(stage == 0 ? 1 : 0, entities.RootElement.EnumerateArray()
                .Count(e => e.GetProperty("ClassName").GetString() == "env_parallax_plane"));
            if (stage == 0)
            {
                var actor = entities.RootElement.EnumerateArray().Single(e =>
                    e.GetProperty("ClassName").GetString() == "env_parallax_plane");
                Assert.Equal(0x301040, actor.GetProperty("Properties").GetProperty("BackdropRgb").GetInt32());
                Assert.Contains((5, 2, 6), writer.RequiredResourceStates);
                Assert.Contains((0, 2, 0), writer.RequiredResourceStates);
            }
            if (stage == 2)
            {
                var snow = entities.RootElement.EnumerateArray()
                    .Where(e => e.GetProperty("ClassName").GetString() == "env_scrolling_overlay")
                    .Select(e => e.GetProperty("Properties")).ToArray();
                Assert.All(snow, p =>
                {
                    Assert.True(p.GetProperty("Snowfall").GetBoolean());
                    Assert.Equal("buffalo_snow", p.GetProperty("targetname").GetString());
                    Assert.Equal(0x72CA, p.GetProperty("FirstTone").GetInt32());
                    Assert.Equal(0x5585, p.GetProperty("SecondTone").GetInt32());
                    Assert.Equal(0x7F9C, p.GetProperty("ThirdTone").GetInt32());
                });
                var turbine = entities.RootElement.EnumerateArray().Single(e =>
                    e.GetProperty("Properties").TryGetProperty("targetname", out var name) &&
                    name.GetString() == "buffalo_turbine");
                var link = Assert.Single(turbine.GetProperty("Outputs").EnumerateArray());
                Assert.Equal("OnKilled", link.GetProperty("output").GetString());
                Assert.Equal("buffalo_snow", link.GetProperty("target").GetString());
                Assert.Equal("StopSnowfall", link.GetProperty("input").GetString());
            }
            var entry = archive.GetEntry("animations/scenery.json");
            if (width == 0)
            {
                Assert.Null(entry);
                continue;
            }
            Assert.NotNull(entry);
            using var plane = JsonDocument.Parse(entry.Open());
            Assert.Equal(width, plane.RootElement.GetProperty("width").GetInt32());
            Assert.Equal(256, plane.RootElement.GetProperty("height").GetInt32());
            byte[] pixels = plane.RootElement.GetProperty("indices").GetBytesFromBase64();
            Assert.Equal(width * 256, pixels.Length);
            Assert.Equal(digest, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(pixels)));
        }
    }

    [SupportedRomFact(2)]
    public void DynamicTileTransferX3ReconstructsStagedGraphics()
    {
        var rom = File.ReadAllBytes(RomPath(2));
        int header = rom.Length % 32768;
        Assert.Equal("A90F8D181F22DCB100", Convert.ToHexString(rom.AsSpan(header + 0x1ACBB, 9)));
        Assert.Equal("A9018D191F22A5B500", Convert.ToHexString(rom.AsSpan(header + 0x1ACD2, 9)));
        Assert.Equal("A9138D181FA9018D191F22DCB100", Convert.ToHexString(rom.AsSpan(header + 0x1C530, 14)));
        void CheckCode(int address, string code) =>
            Assert.Equal(code, Convert.ToHexString(rom.AsSpan(
                header + ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF), code.Length / 2)));
        // Intro base CGRAM upload and selector 7 both load $2046 into color zero.
        CheckCode(0x86846D, "8000BB00");
        CheckCode(0x8CBB00, "4620");
        CheckCode(0x8CBD40, "4620");
        CheckCode(0x00FACF, "97FC");
        CheckCode(0x00FC97, "22DEE70260");
        CheckCode(0x02E846, "A9D8018508");
        CheckCode(0x02E923, "C220ADDD09C9FE1A301DAFA0CD7F29FF00F0");
        CheckCode(0x02E95C, "A508C93C013006C608EEA41E60");
        CheckCode(0x39BDB5, "2040BEC603D00AE602E602A9018FA0CD7F60");
        CheckCode(0x39BDC7, "AD190DC904F0052040BE800EAD5800C904D00720FFBDA904850160");
        CheckCode(0x39BDFF, "08E220A9178DC100C220A980008DA21EA980018DA41E2860");
        // BG2 controller, direct page $1E98, and the reset before BG3SC changes.
        Assert.Equal("AD5D1E4A18650A850560AD601E4A18650C850860",
            Convert.ToHexString(rom.AsSpan(header + 0x628E, 20)));
        Assert.Equal("A900018DA21EA9F0038DA41E",
            Convert.ToHexString(rom.AsSpan(header + 0x39 * 0x8000 + 0x3DF1, 12)));
        // Hash independent LZ decodes, including transfers outside the map window.
        foreach (var (stage, selector, dest, size, hash) in new[]
        {
            (0, 1, 0x6000, 0x1960, "0c9725f929e096a80d1ccb34adb7f0cef500ae38e4b391c5947271568758755b"),
            (0, 2, 0x6000, 0x2000, "ff563dfcb3687e00a2cd7b1306c4808ebbc3d6e1b8d66f5af3b0d525f8235541"),
            (0, 3, 0xE000, 0x18A0, "e564ad82d4a5be1ddaffce84ba4833035023046d8dbc180199048d709681e19b"),
            (0, 4, 0xEFF8, 0x1000, "48115b9fe0d7ac06dac90a8d71c8947e7591773f210cbb95205a713a29b71616"),
            (3, 1, 0x9000, 0x1000, "eade4e263c07cdeb1d448296153bf34c26b939423dabf7aaf7d9e4b888200a44")
        })
        {
            using var probe = new TileTransferProbe();
            Assert.Equal(hash, probe.Transfer(2, (ushort)stage, selector, dest, size));
        }
    }

    [SupportedRomFact(0)]
    public void DynamicTileTransferX1IntroLoadsSecondBank()
    {
        using var probe = new TileTransferProbe();
        Assert.Equal("e37073b69523e4f8a442de407cc2a07bd73bb27fe27a23ee72a2b31b93cc5ff3",
            probe.Transfer(0, 0, 1, 0x6000, 0x1000));
    }

    [SupportedRomFact(0)]
    public void DynamicTileTransferX1ExportMatchesPlanarPixelsInEveryIntroPalette()
    {
        var rom = File.ReadAllBytes(RomPath(0));
        int Pc(int address) => rom.Length % 32768 + ((address >> 16 & 127) << 15) + (address & 32767);
        int mapBase = Pc(BitConverter.ToInt32(rom, Pc(0x868E71)) & 0xFFFFFF);
        using var file = File.OpenRead(Path.Combine(Root, "XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel"));
        var package = XSharp.Engine.IO.LevelPackage.Read(file);
        var snapshots = package.AvailableResourceStates.Where(s => s.BackgroundTile == 1)
            .Select(package.ForResources).Distinct().ToArray();
        Assert.Equal(4, snapshots.Length);
        foreach (var snapshot in snapshots)
        foreach (string layer in new[] { "Foreground", "Background" })
        {
            var maps = snapshot.Entries[$"tilemaps/{layer}Tilemap.json"].GetProperty("maps");
            var tiles = snapshot.Entries[$"tilesets/{layer}Tileset.json"].GetProperty("tiles");
            int references = 0;
            foreach (var map in maps.EnumerateArray())
            for (int k = 0; k < 4; k++)
            {
                int word = mapBase + 8 * map.GetProperty("id").GetInt32() + 2 * k;
                int tile = BitConverter.ToUInt16(rom, word) & 1023;
                if (tile is < 768 or >= 896)
                    continue;
                references++;
                int offset = Pc(0xACEC18) + 32 * (tile - 768);
                int id = map.GetProperty("cells")[k / 2][k % 2].GetProperty("tile").GetInt32();
                var pixels = tiles[id].GetProperty("data");
                for (int row = 0; row < 8; row++)
                for (int col = 0; col < 8; col++)
                {
                    int expected = 0;
                    for (int plane = 0; plane < 4; plane++)
                        expected |= (rom[offset + 2 * row + plane % 2 + 16 * (plane / 2)] >> (7 - col) & 1) << plane;
                    Assert.Equal(expected, pixels[row][col].GetInt32());
                }
            }
            Assert.Equal(376, references);
        }
    }

    [SupportedRomFact(1)]
    public void DynamicTileTransferX2IntroRetainsSharedBank()
    {
        using var probe = new TileTransferProbe();
        Assert.Equal("9f9e1a52803bd281b8d3fe76aff1860c4f640477f4f02b7dd5c84488eb35ec48",
            probe.Transfer(1, 0, 2, 0x2E00, 0x1140));
    }

    [SupportedRomFact(2)]
    public void DynamicTileTransferX3Stage02ReplacesPreviousBank()
    {
        using var probe = new TileTransferProbe();
        Assert.Equal("f7e680294c6b1454f654c838b3a1ed3ee028e7953207ae62e671adab38112ce4",
            probe.Transfer(2, 2, 3, 0xF000, 0x800));
    }

    [SupportedRomFact(0)]
    public void InventoryLayoutExportsX1SceneReplacementsWithPaddedRows()
    {
        foreach (var (stage, weapon, count) in new[]
        {
            (2, "homing_torpedo", 340), (4, "shotgun_ice", 16), (6, "storm_tornado", 32)
        })
        {
            var writer = new LevelWriter();
            writer.Load(RomPath(0), stage);
            using var stream = new MemoryStream();
            writer.Save(stream, false);
            stream.Position = 0;
            using var archive = new ZipArchive(stream);
            var entry = archive.GetEntry("layouts/variants.json");
            Assert.NotNull(entry);
            using var json = JsonDocument.Parse(entry.Open());
            var variant = json.RootElement[0];
            Assert.Equal(weapon, variant.GetProperty("weapon").GetString());
            Assert.True(variant.TryGetProperty("copies", out _));
            Assert.Equal(count, CountDirectoryChanges(variant));
        }
    }

    [SupportedRomFact(2)]
    public void DopplerAlternateUsesDirectorySixteenAndKeepsEventStageFourteen()
    {
        var writer = new LevelWriter();
        writer.Load(RomPath(2), 14);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var layouts = JsonDocument.Parse(archive.GetEntry("layouts/layouts.json")!.Open());
        Assert.Equal(21, layouts.RootElement[0].GetProperty("width").GetInt32());
        Assert.Equal(10, layouts.RootElement[0].GetProperty("height").GetInt32());
        using var events = JsonDocument.Parse(archive.GetEntry("events/native.json")!.Open());
        Assert.Contains(events.RootElement.EnumerateArray(), e => e.GetProperty("type").GetInt32() == 3 &&
            e.GetProperty("id").GetInt32() == 0x63);
    }

    private static int CountDirectoryChanges(JsonElement data)
    {
        Assert.False(data.TryGetProperty("changes", out _));
        var source = data.GetProperty("original");
        return new XSharp.Engine.IO.ForegroundVariant(data, source.GetProperty("width").GetInt32() * 16,
            source.GetProperty("height").GetInt32() * 16, 65536).Changes().Count();
    }

    [SupportedRomFact(2)]
    public void InventoryLayoutExportsPlayerProgressChangesFromTheX3Directory()
    {
        var rom = File.ReadAllBytes(RomPath(2));
        var code = Convert.FromHexString("ADAE1FC903F013C90EF01AC902D01D2CC01F5015A90E8014800F2CBE1F500AA90F8009");
        Assert.Equal(code, rom.AsSpan(rom.Length % 32768 + 0x3E98, code.Length).ToArray());
        foreach (int stage in new[] { 2, 3 })
        {
            var writer = new LevelWriter();
            writer.Load(RomPath(2), stage);
            using var stream = new MemoryStream();
            writer.Save(stream, false);
            stream.Position = 0;
            using var archive = new ZipArchive(stream);
            var entry = archive.GetEntry("layouts/variants.json");
            Assert.NotNull(entry);
            using var json = JsonDocument.Parse(entry.Open());
            var variant = json.RootElement[0];
            Assert.Equal(stage == 2 ? "triad_thunder" : "parasitic_bomb", variant.GetProperty("weapon").GetString());
            Assert.Equal(stage + 12, variant.GetProperty("directory").GetInt32());
            Assert.True(variant.TryGetProperty("alternate", out _));
            Assert.Equal(stage == 2 ? 154 : 117, CountDirectoryChanges(variant));
        }
    }

    [SupportedRomFact(2)]
    public void X3Stage02PaletteGatesMatchTheOriginalInventoryBranches()
    {
        byte[] rom = File.ReadAllBytes(RomPath(2));
        byte[] code = Convert.FromHexString("E230ADAE1FC902D01D2CC01F7012A50BC9119012C958B004C920B00A5C02D902A50BC91190F6");
        Assert.Equal(code, rom.AsSpan(rom.Length % 32768 + 2 * 32768 + 0x7E77, code.Length).ToArray());
        var writer = new LevelWriter();
        writer.Load(RomPath(2), 2);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var json = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var actors = json.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_palette_animation").ToArray();
        Assert.Equal(23, actors.Length);
        Assert.Equal(9, actors.Count(e => e.GetProperty("Properties").TryGetProperty("ExcludedWeapon", out _)));
        Assert.Equal(11, actors.Count(e => e.GetProperty("Properties").TryGetProperty("RequiredWeapon", out _)));
        Assert.Equal(3, actors.Count(e => !e.GetProperty("Properties").TryGetProperty("RequiredWeapon", out _) &&
            !e.GetProperty("Properties").TryGetProperty("ExcludedWeapon", out _)));
        foreach (var actor in actors)
        {
            var p = actor.GetProperty("Properties");
            int id = Convert.ToInt32(Path.GetFileNameWithoutExtension(p.GetProperty("Program").GetString())![8..], 16);
            Assert.True(p.GetProperty("StartEnabled").GetBoolean());
            Assert.Equal(id < 0x11 ? "triad_thunder" : null,
                p.TryGetProperty("ExcludedWeapon", out var excluded) ? excluded.GetString() : null);
            Assert.Equal(id is >= 0x11 and < 0x20 or >= 0x58 ? "triad_thunder" : null,
                p.TryGetProperty("RequiredWeapon", out var required) ? required.GetString() : null);
        }
    }

    [SupportedRomTheory]
    [InlineData(4, "shotgun_ice", 10, 7)]
    [InlineData(6, "storm_tornado", 14, 3)]
    public void X1PaletteProgressExportsAlternateProgramsWithoutChangingBounds(int stage, string weapon, int delta, int count)
    {
        var rom = File.ReadAllBytes(RomPath(0));
        var code = Convert.FromHexString("ADD200C902F021AD7A1FC904F010C906D0162C901F5011A90E8D0000800A2C961F5005A90A8D0000A50B186D00005C7D8F84");
        Assert.Equal(code, rom.AsSpan(rom.Length % 32768 + 2 * 32768 + 0x7A12, code.Length).ToArray());
        var writer = new LevelWriter();
        writer.Load(RomPath(0), (ushort) stage);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var json = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var actors = json.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_palette_animation").ToArray();
        Assert.Equal(count, actors.Length);
        foreach (var actor in actors)
        {
            var p = actor.GetProperty("Properties");
            int id = Convert.ToInt32(Path.GetFileNameWithoutExtension(p.GetProperty("Program").GetString())![8..], 16);
            Assert.Equal(weapon, p.GetProperty("AlternateWeapon").GetString());
            string alternate = $"animations/palette-{id + delta:X2}.json";
            Assert.Equal(alternate, p.GetProperty("AlternateProgram").GetString());
            using var input = archive.GetEntry(alternate)!.Open();
            var decoded = JsonSerializer.Deserialize<PaletteAnimationData>(input)!;
            Assert.Equal(JsonSerializer.Serialize(NativePalettePrograms.Read(rom, 0, id + delta)), JsonSerializer.Serialize(decoded));
            var bounds = NativePalettePrograms.Bounds(rom, 0, id);
            Assert.Equal(bounds.Left.ToString(), p.GetProperty("ActivationBounds").GetProperty("origin").GetProperty("x").GetString());
        }
    }

    [SupportedRomFact(0)]
    public void X1PaletteActorReadsPlayerXForBothLimitsAndExportsHorizontalTracking()
    {
        byte[] rom = File.ReadAllBytes(RomPath(0));
        int at = (rom.Length % 32768) + 2 * 32768 + 0x79DA + 0x6A;
        Assert.Equal(Convert.FromHexString("ADCF0B297FF01AC230A50B29FF000AAAADAD0BDD24E3900ADD60E3B004"),
            rom.AsSpan(at, 29).ToArray());
        var writer = new LevelWriter();
        writer.Load(RomPath(0), 3);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var json = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var actors = json.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_palette_animation").ToArray();
        Assert.Equal(2, actors.Length);
        foreach (var actor in actors)
        {
            var properties = actor.GetProperty("Properties");
            Assert.False(properties.GetProperty("GateByCamera").GetBoolean());
            Assert.True(properties.GetProperty("HorizontalOnly").GetBoolean());
        }
    }

    [SupportedRomFact(0)]
    public void PenguinAxeMaxPlacementsExportSemanticColumnAdmissionWithoutPackedFields()
    {
        var writer=new LevelWriter();writer.Load(RomPath(0),8);
        using var stream=new MemoryStream();writer.Save(stream,false);stream.Position=0;
        using var zip=new ZipArchive(stream);
        using var json=JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var rows=json.RootElement.EnumerateArray().Where(e=>e.GetProperty("ClassName").GetString()=="enemy_axe_max").ToArray();
        Assert.Equal(2,rows.Length);
        Assert.All(rows,row=>
        {
            var p=row.GetProperty("Properties");
            Assert.True(p.GetProperty("SpawnOnNear").GetBoolean());Assert.True(p.GetProperty("SpawnOnCameraColumn").GetBoolean());Assert.True(p.GetProperty("Respawnable").GetBoolean());
            Assert.False(p.TryGetProperty("id",out _));Assert.False(p.TryGetProperty("subid",out _));
        });
        using var native=JsonDocument.Parse(zip.GetEntry("events/native.json")!.Open());
        Assert.Equal(2,native.RootElement.EnumerateArray().Count(e=>e.GetProperty("type").GetInt32()==3 && e.GetProperty("id").GetInt32()==0x0B));
    }

    [SupportedRomFact(1)]
    public void X2OpeningTracksTheUsMusicDirectoryAndReadyDurations()
    {
        var rom = File.ReadAllBytes(RomPath(1));
        int header = rom.Length % 32768;
        int Offset(int address) => header + (address >> 16) * 32768 + (address & 0x7FFF);
        int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(Offset(address)));
        int Bank(int id)
        {
            int entry = 0x098000 + id * 3;
            return (9 + rom[Offset(entry + 2)]) << 16 | 0x8000 | Word(entry);
        }
        Assert.Equal(0x12, rom[Offset(0x06883B)]);
        Assert.Equal("124D4F50535AFF", Convert.ToHexString(rom.AsSpan(Offset(0x0680AD), 7)));
        Assert.Equal(2260, Word(Bank(0x50) + 18));
        Assert.Equal(5896, Word(Bank(0x53) + 18));
        Assert.Equal(12, Word(Bank(0x5A)));
        Assert.Equal(548, Word(Bank(0x5A) + 16));
        Assert.Equal(1934, Word(Bank(0x12)));
        for (int i = 0; i <= 25; i++)
        {
            int entry = Offset(0x2FC7D1 + 3 * i);
            Assert.Equal(i < 12 ? 2 : i == 12 ? 10 : 8, rom[entry]);
            Assert.Equal(i <= 12 ? i : i == 25 ? 12 : 12 + i % 2, rom[entry + 2]);
        }
        Assert.Equal(0xBECC, Word(0x08946E));
        Assert.Equal(0xBBD1, Word(0x089603));
    }

    [SupportedRomFact(1)]
    public void X2MoviePaletteInstructionDirectoryAndSharedDestinationMatchTheUsRom()
    {
        var rom = File.ReadAllBytes(RomPath(1));
        int header = rom.Length % 32768;
        int start = header + 5 * 32768;
        var pointers = XSharp.Engine.BaseEngine.X2PaletteStarts;
        Assert.Equal(75, pointers.Length);
        for (int id = 0; id < pointers.Length; id++)
            Assert.Equal(2 + System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(start + id * 2)), pointers[id]);
        Assert.Equal("A6017CC0F1C6F1FAF10AF2", Convert.ToHexString(rom.AsSpan(header + 0xF1BB, 11)));
        Assert.Equal("9D0003E8E8C8C8", Convert.ToHexString(rom.AsSpan(header + 8 * 32768 + 0x49A3, 7)));
    }

    [SupportedRomFact(2)]
    public void X3MoviePaletteInstructionDirectoryMatchesAllExportedSelectors()
    {
        var rom = File.ReadAllBytes(RomPath(2));
        int start = rom.Length % 32768 + 5 * 32768;
        var pointers = XSharp.Engine.BaseEngine.X3PaletteStarts;
        Assert.Equal(104, pointers.Length);
        for (int id = 0; id < pointers.Length; id++)
            Assert.Equal(2 + System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(start + id * 2)), pointers[id]);
    }

    [SupportedRomFact(2)]
    public void X3CatfishReadyAndPlayerTransitionsMatchTheUsRom()
    {
        var rom = File.ReadAllBytes(RomPath(2));
        ReadOnlySpan<byte> Read(int address, int count) =>
            rom.AsSpan(rom.Length % 32768 + (address >> 16) * 32768 + (address & 32767), count);
        void Check(int address, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(Read(address, expected.Length / 2)));

        // The four edges use the prior effective bounds to clamp this scroll.
        Check(0x00E379, "A516C50EF03AC505300B");
        Check(0x00E3B9, "A518C510F03AC505100B");
        Check(0x00E3F9, "A520C512F03DC508300B");
        Check(0x00E43C, "A526C514F03DC508100B");
        Check(0x13C1A3, "8D6E1E8D701EBDA1CD8D781E8D7E1E");
        Check(0x05C9E6, "AF00F07F8D6E1EAF02F07F8D701EAF04F07F8D781EAF06F07F8D7E1E");

        Check(0x068910, "2B");
        Check(0x068152, "2B4D4F515CFF");
        for (int i = 0; i <= 25; i++)
        {
            var entry = Read(0x3FAAC4 + 3 * i, 3);
            Assert.Equal(i < 12 ? 2 : i == 12 ? 10 : 8, entry[0]);
            Assert.Equal(i == 25 ? 128 : 0, entry[1]);
            Assert.Equal(i <= 12 ? i : i == 25 ? 12 : 12 + (i & 1), entry[2]);
        }

        Check(0x049216, "A564F002C664A55E8904F00BA9048503");
        Check(0x3FD03E, "020036010137014237028338FDFF");
        Check(0x04831F, "4CFEA6"); // idle
        Check(0x0483B3, "4CFEA6"); // pre-walk
        Check(0x048A7E, "4CFEA6"); // dash
        Check(0x04841C, "20FEA64C5C84"); // full walk enters jump control immediately
        Check(0x06B284, "000053054000");
        Check(0x3FCF03, "040017040118048219FDFF");
        Check(0x04AB4A, "A502C922D00160");
        Check(0x0484A0, "A51D1006205BA74CDA84A5378980D006205BA74CDA84"); // apex and release
        Check(0x048517, "A55E8904F0062067A74CB885"); // previous contact
        Check(0x048602, "A5378903F00620F5A64CE383"); // landing into walk
        Check(0x048A81, "A55E8904D0062045B64C5BA7"); // dash off a ledge
        Check(0x048A99, "2063B5D0034CA8A7");
        Check(0x04A97E, "ADD71F8980F0EB"); // leg chip
        Check(0x018BD5, "ADEF09297F00A8B71029"); // firing image
        Check(0x07B72D, "2274CB04"); // Crablaster weapon scan
        Check(0x3FCF24, "04001904011A04821BFDFF");
        Check(0x3FCFEC, "040022040123048224FDFF");
    }

    private static readonly string[] RomNames = ["ShittyDash.mmx", "BestGame.mmx", "ZeroIsJegue.mmx"];
    private static string RomPath(int game) => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X" + (game + 1)) ??
        Path.Combine(Root, "XSharp/Assets/ROMs", RomNames[game]);
    private sealed class SupportedRomFactAttribute : FactAttribute
    {
        public SupportedRomFactAttribute(params int[] games)
        {
            if (games.Any(game => !File.Exists(RomPath(game)))) Skip = "Provide the supported source ROMs; the regression runner discovers local sources.";
        }
    }
    private sealed class SupportedRomTheoryAttribute : TheoryAttribute
    {
        public SupportedRomTheoryAttribute()
        {
            if (Enumerable.Range(0, 3).Any(game => !File.Exists(RomPath(game)))) Skip = "Provide the supported source ROMs; offline clock/fixture checks still run.";
        }
    }
    internal static string Root
    {
        get
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "ROMExporter/LevelWriter.cs"))) directory = directory.Parent;
            return directory?.FullName ?? throw new DirectoryNotFoundException("Source checkout required by native extraction regressions.");
        }
    }

    [SupportedRomFact(0)]
    public void PenguinRayBitPlacementsExportTheirNativeColumnAndReentryPolicyWithoutPackedFields()
    {
        var writer = new LevelWriter(); writer.Load(RomPath(0), 8);
        using var stream = new MemoryStream(); writer.Save(stream, false); stream.Position = 0;
        using var zip = new ZipArchive(stream);
        using var json = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var rows = json.RootElement.EnumerateArray().Where(e => e.GetProperty("ClassName").GetString() == "enemy_raybit").ToArray();
        Assert.Equal(5, rows.Length);
        Assert.All(rows, row =>
        {
            var properties = row.GetProperty("Properties");
            Assert.True(properties.GetProperty("SpawnOnNear").GetBoolean());
            Assert.True(properties.GetProperty("SpawnOnCameraColumn").GetBoolean());
            Assert.True(properties.GetProperty("Respawnable").GetBoolean());
            Assert.False(properties.TryGetProperty("id", out _));
            Assert.False(properties.TryGetProperty("subid", out _));
        });
        using var native = JsonDocument.Parse(zip.GetEntry("events/native.json")!.Open());
        Assert.Equal(5, native.RootElement.EnumerateArray().Count(e => e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x51));
    }

    [SupportedRomFact(1)]
    public void Stage07ExportIncludesItsStageSpecificPaletteOutsideTheSmall33Directory()
    {
        var writer = new LevelWriter(); writer.Load(RomPath(1), 7);
        using var stream = new MemoryStream(); writer.Save(stream, false); stream.Position = 0;
        using var zip = new ZipArchive(stream);
        using var json = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var entity = Assert.Single(json.RootElement.EnumerateArray(), e =>
            e.GetProperty("ClassName").GetString() == "env_palette_animation" &&
            e.GetProperty("Properties").TryGetProperty("TargetName", out var name) && name.GetString() == "x2_stage07_overlay_palette");
        var props = entity.GetProperty("Properties");
        Assert.Equal("animations/palette-21.json", props.GetProperty("Program").GetString());
        Assert.True(props.GetProperty("InitializeImmediately").GetBoolean());
        Assert.True(props.GetProperty("AdvanceOnInitialization").GetBoolean());
        Assert.False(props.GetProperty("RequireLivingPlayer").GetBoolean());
        Assert.True(props.GetProperty("RetireBeforeLeftBoundary").GetBoolean());
        Assert.False(props.GetProperty("Respawnable").GetBoolean());
        Assert.Equal("2560", props.GetProperty("ActivationBounds").GetProperty("origin").GetProperty("x").GetString());
        Assert.Equal("1472", props.GetProperty("PresenceBounds").GetProperty("origin").GetProperty("x").GetString());
        using var data = JsonDocument.Parse(zip.GetEntry("animations/palette-21.json")!.Open());
        Assert.Equal(5, data.RootElement.GetProperty("FirstColor").GetInt32());
        Assert.Equal(new[] {5,5,5}, data.RootElement.GetProperty("Frames").EnumerateArray().Select(f=>f.GetProperty("Duration").GetInt32()));
    }

    [SupportedRomFact(1)]
    public void GatorTimerAndPaletteDirectoryMatchTheReviewedX2Source()
    {
        byte[] rom = File.ReadAllBytes(RomPath(1));
        int header = rom.Length % 32768 == 512 ? 512 : 0;
        string Hash(int offset, int length) => Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(rom.AsSpan(header + offset, length)));
        // $04:DDB0..DE23 includes initialization, gates, counters and the CGRAM buffer copy.
        Assert.Equal("2E4BA37C6D491EB2DF1F2E75A7F84986FA53BDA49CBB4D4553F1420F967EFF49", Hash(0x25DB0, 116));
        Assert.Equal("5E7B70ACFFB7F4DF6B4900F9FB5C1EEF3CE95C3843364ACFDBC8FD6B06E86054", Hash(0x371A0, 24));
    }

    [SupportedRomFact(1)]
    public void GatorExportContainsNativePaletteScrollAndShakeControllers()
    {
        var writer = new LevelWriter();
        writer.Load(RomPath(1), 8);
        using var stream = new MemoryStream(); writer.Save(stream, false); stream.Position = 0;
        using var zip = new ZipArchive(stream);
        using var json = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var classes = json.RootElement.EnumerateArray().Select(e => e.GetProperty("ClassName").GetString()).ToArray();
        Assert.Contains("env_palette_animation", classes);
        const string sunset = "animations/gator-sunset.json";
        var placements = json.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_palette_animation")
            .Select(e => e.GetProperty("Properties")).Where(p => p.GetProperty("Program").GetString() == sunset)
            .OrderBy(p => int.Parse(p.GetProperty("origin").GetProperty("x").GetString()!)).ToArray();
        Assert.Equal(new[] { 0, 0, 0, 0, 4 }, placements.Select(p => p.GetProperty("StartFrame").GetInt32()));
        Assert.All(placements, p => Assert.Equal(4800, p.GetProperty("InitialDelay").GetInt32()));
        Assert.All(placements, p => Assert.True(p.GetProperty("UseControllerSlot").GetBoolean()));
        var program = JsonSerializer.Deserialize<PaletteAnimationData>(zip.GetEntry(sunset)!.Open())!;
        program.Validate();
        Assert.Equal(80, program.FirstColor);
        Assert.Equal(11, program.Frames.Length);
        Assert.All(program.Frames, f => { Assert.Equal(1201, f.Duration); Assert.Equal(32, f.Colors.Length); });
        var colors = program.Frames.SelectMany(f => f.Colors).SelectMany(c => BitConverter.GetBytes(c)).ToArray();
        Assert.Equal("1421D91E8A247AA4B09CB712ECC009CBCF77E12D443A6B9FA768B67F0E299D4A",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(colors)));
        Assert.Contains("env_background_scroll", classes);
        Assert.Contains("env_shake", classes);
        var scroll = json.RootElement.EnumerateArray().Single(e => e.GetProperty("ClassName").GetString() == "env_background_scroll").GetProperty("Properties");
        Assert.Equal("0.5", scroll.GetProperty("CameraScale").GetProperty("y").GetString());
        Assert.True(scroll.GetProperty("SampleBeforeCameraUpdate").GetBoolean());
    }

    [SupportedRomTheory]
    [InlineData(0, 2)]
    [InlineData(1, 34)]
    [InlineData(2, 0)]
    public void NativeProgramsHaveBoundedDurationsColorsAndLoops(int game, int program)
    {
        var data = NativePalettePrograms.Read(File.ReadAllBytes(RomPath(game)), game, program);
        data.Validate();
        Assert.All(data.Frames, frame => Assert.All(frame.Colors, color => Assert.InRange(color, (ushort)0, (ushort)32767)));
    }

    [Fact]
    public void TimedPaletteWaitsForEligibleUpdatesThenHoldsItsFinalFrame()
    {
        var data = new PaletteAnimationData { LoopFrame = -1, Frames = [
            new() { Duration = 1201, Colors = [1] }, new() { Duration = 1201, Colors = [2] },
            new() { Duration = 1201, Colors = [3] }] };
        data.Validate();
        var clock = new PaletteSequenceControl();
        clock.Reset(1, 4800);
        for (int i = 0; i < 4800; i++)
        {
            Assert.False(clock.Advance(data, false));
            Assert.False(clock.Advance(data, true));
            Assert.False(clock.Started);
        }
        Assert.True(clock.Advance(data, true));
        Assert.Equal(1, clock.Frame);
        for (int i = 0; i < 1200; i++) Assert.False(clock.Advance(data, true));
        Assert.True(clock.Advance(data, true));
        for (int i = 0; i < 2402; i++) Assert.False(clock.Advance(data, true));
        Assert.Equal(2, clock.Frame);
    }

    [Fact]
    public void PaletteClockPreservesVariableDurationsGatedProgressAndIntro()
    {
        var data = new PaletteAnimationData { LoopFrame = 1, Frames = [new() { Duration = 2, Colors = [1] }, new() { Duration = 3, Colors = [2] }, new() { Duration = 1, Colors = [3] }] };
        var clock = new PaletteSequenceControl();
        Assert.True(clock.Advance(data, true)); Assert.Equal(0, clock.Frame);
        for (int i = 0; i < 10; i++) Assert.False(clock.Advance(data, false));
        Assert.Equal(2, clock.Remaining);
        Assert.False(clock.Advance(data, true)); Assert.True(clock.Advance(data, true)); Assert.Equal(1, clock.Frame);
        Assert.False(clock.Advance(data, true)); Assert.False(clock.Advance(data, true));
        Assert.True(clock.Advance(data, true)); Assert.Equal(2, clock.Frame);
        Assert.True(clock.Advance(data, true)); Assert.Equal(1, clock.Frame);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public void DecoderPreservesNativeHeaderBanksAndAnIntroBeforeTheRelativeLoop(int game)
    {
        var rom = new byte[0x70000];
        void Put(int address, ushort value) => System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(
            rom.AsSpan((address >> 16 & 127) * 32768 + (address & 32767), 2), value);
        Put(game == 0 ? 0x858022 : 0x058000, 0x8100);
        int header = 0x28000 + 0x100;
        rom[header] = game == 0 ? (byte)16 : (byte)32;
        if (game != 0) rom[header + 1] = 2;
        int first = game == 0 ? 0x858101 : 0x058102;
        Put(first, 2); Put(first + 1, 0x9000);
        Put(first + 3, 3); Put(first + 4, 0x9040);
        Put(first + 6, 0); Put(first + 7, unchecked((ushort)-4));
        int colors = game == 2 ? 0x0C9000 : 0x059000;
        for (int i = 0; i < 16; i++) { Put(colors + i * 2, (ushort)(0x1234 + i)); Put(colors + 0x40 + i * 2, (ushort)(0x2345 + i)); }
        if (game == 2) Put(0x059000, 0x7777);
        var data = NativePalettePrograms.Read(rom, game, 0);
        Assert.Equal(16, data.FirstColor); Assert.Equal(1, data.LoopFrame);
        Assert.Equal(new[] { 2, 3 }, data.Frames.Select(frame => frame.Duration));
        Assert.Equal(game == 0 ? 16 : 2, data.Frames[0].Colors.Length);
        Assert.Equal((ushort)0x1234, data.Frames[0].Colors[0]); Assert.Equal((ushort)0x2345, data.Frames[1].Colors[0]);
    }

    [SupportedRomFact(0, 1, 2)]
    public void EveryPlacedTrilogyPaletteProgramDecodesWithoutADevice()
    {
        int count = 0;
        for (int game = 0; game < 3; game++)
        {
            var rom = File.ReadAllBytes(RomPath(game));
            foreach (var file in Directory.GetFiles(Path.Combine(Root, "XSharp.LevelSandbox/Assets/Levels", "X" + (game + 1)), "*.xlevel"))
            {
                using var zip = ZipFile.OpenRead(file);
                using var doc = JsonDocument.Parse(zip.GetEntry("events/native.json")!.Open());
                CheckPrograms(doc.RootElement);
                if (zip.GetEntry("events/vile-alive.json") is { } route)
                {
                    using var alternate = JsonDocument.Parse(route.Open());
                    CheckPrograms(alternate.RootElement.GetProperty("events"));
                }
            }

            void CheckPrograms(JsonElement events)
            {
                foreach (var item in events.EnumerateArray())
                {
                    if (item.GetProperty("type").GetInt32() != 1 || item.GetProperty("id").GetInt32() != 0x33)
                        continue;
                    int program = item.GetProperty("subtype").GetInt32();
                    var data = NativePalettePrograms.Read(rom, game, program);
                    data.Validate();
                    Assert.InRange(data.FirstColor + data.Frames[0].Colors.Length, 1, 128);
                    count++;
                }
            }
        }
        Assert.Equal(340, count);
    }

    [Fact]
    public void PaletteClockMatchesConsecutiveNativeGatorUpdatesIncludingLag()
    {
        var data = JsonSerializer.Deserialize<PaletteAnimationData>(File.ReadAllText(Path.Combine(Root, "docs/parity/native-level-animation/gator-program.json")))!;
        var clock = new PaletteSequenceControl(); bool first = true;
        foreach (var line in File.ReadLines(Path.Combine(Root, "docs/parity/native-level-animation/gator-palette.csv")).Skip(1))
        {
            var row = line.Split(','); int frame = int.Parse(row[4]), remaining = int.Parse(row[3]);
            if (first) { clock.Restore(data, frame, remaining); first = false; }
            else clock.Advance(data, row[1] == "0" && row[7] == "0");
            Assert.Equal(frame, clock.Frame); Assert.Equal(remaining, clock.Remaining);
            var words = Convert.FromHexString(row[5]);
            for (int i = 0; i < data.Frames[frame].Colors.Length; i++)
                Assert.Equal(data.Frames[frame].Colors[i], System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(words.AsSpan(i * 2)));
        }
    }

    [Fact]
    public void NativeGatorScrollAndSteppedShakeMatchRetainedStageTrace()
    {
        var clock = new SteppedShakeControl(); int previousX = -1, previousY = -1, requests = 0;
        foreach (var line in File.ReadLines(Path.Combine(Root, "docs/parity/native-level-animation/gator-presentation.csv")).Skip(1))
        {
            var r = line.Split(',').Select(int.Parse).ToArray();
            if (r[9] != 0)
            {
                Assert.Equal(0, r[1] & 63); Assert.True(r[2] < 3840);
                Assert.InRange(r[9], 32, 63); clock.Begin((byte)r[9], 2, 1); requests++;
            }
            if (r[10] == 0 && previousX >= 0) clock.Advance();
            Assert.Equal(r[6], clock.Remaining);
            Assert.Equal(r[6] != 0 && r[8] < 128 ? 2 : 0, clock.Offset);
            if (previousY >= 0 && r[10] == 0) Assert.Equal(previousY / 2, r[5]);
            if (previousX >= 0) Assert.Equal((previousX + (r[10] == 0 ? 1 : 0)) & 8191, r[4]);
            previousX = r[4]; previousY = r[3];
        }
        Assert.Equal(16, requests);
    }
}
