using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2StageSelectControlTests
{
    private const string OpeningCapture = "XSHARP_TEST_X2_OPENING";
    private const string SourceRevision = "637079014421563283CDED6AEAA0604597B2E33C";

    // These are two continuous component windows. The caller supplies the prior
    // progression and services. No reference state sets timing or pad history.
    [BizHawkCaptureTheory(OpeningCapture)]
    [InlineData("4284DDFA18A9059375A9D37CC7DA4D8EA7477BBA942AF43EE8B3E1F8607C196F",
        "7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2")]
    public void OriginalSelectorAndPresentationMatchAcrossTheExternalLoads(string sourceHash, string sceneHash)
    {
        string folder = Environment.GetEnvironmentVariable(OpeningCapture)!;
        using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder, "metadata.json")));
        var scene = metadata.RootElement.GetProperty("scene_memory");
        Assert.Equal("x2-usa-low-wram-v1", scene.GetProperty("layout").GetString());
        Assert.Equal(0, scene.GetProperty("first_frame").GetInt32());
        Assert.Equal(8192, scene.GetProperty("bytes_per_frame").GetInt32());
        using var source = File.OpenRead(Path.Combine(folder, "source.bk2"));
        using var capture = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        Assert.Equal(sourceHash, Convert.ToHexString(SHA256.HashData(source)));
        Assert.Equal(sceneHash, Convert.ToHexString(SHA256.HashData(capture)));
        source.Position = capture.Position = 0;
        var movie = Bk2MovieFile.Read(source);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.PowerOn, movie.Start);
        Assert.Equal("BSNESv115+", movie.Core);
        Assert.Equal(SourceRevision, movie.Headers["SHA1"]);
        Assert.Equal((movie.FrameCount + 1L) * 8192, capture.Length);

        var pad = new X2OpeningPad();
        int sample = 0;
        byte[] ram = new byte[8192];
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
        static int Bits(Keys keys) => (keys.HasLeft() ? 2 : 0) | (keys.HasRight() ? 1 : 0) |
            (keys.HasUp() ? 8 : 0) | (keys.HasDown() ? 4 : 0) | (keys.HasSelect() ? 32 : 0) |
            (keys.HasStart() ? 16 : 0) | (keys.HasShot() ? 64 : 0) | (keys.HasJump() ? 128 : 0);
        void ReadSample(int target)
        {
            for (; sample < target; sample++)
                pad = pad.Poll(movie[sample]);
            capture.Position = (long) target * ram.Length;
            capture.ReadExactly(ram);
            Assert.Equal(0, ram[0x1F63]);
            Assert.Equal(Bits(pad.Held), ram[0xA9]);
            Assert.Equal(Bits(pad.Previous), ram[0xAB]);
            Assert.Equal(Bits(pad.Pressed), ram[0xAD]);
            Assert.Equal(0x885C, Word(0x9D6));
        }

        var progress = X2StageProgress.Read(X2SelectedStageTests.Progress());
        var route = progress.Route;
        var control = progress.Selector;
        void CheckMode()
        {
            Assert.Equal(2, ram[0xD0]);
            Assert.Equal(control.Mode, ram[0xD1]);
            Assert.Equal(control.Submode, ram[0xD2]);
            Assert.Equal(control.Stage, ram[0x1FAD]);
            Assert.Equal(control.SavedCursor, ram[0x1FD5]);
            Assert.Equal(control.BypassPresentation ? 1 : 0, ram[0x1FD4]);
            Assert.Equal(control.Hunters, new X2HunterPositions(ram[0x1FD6], ram[0x1FD7], ram[0x1FD8]));
        }

        ReadSample(1774);
        Assert.True(progress.Bytes.SequenceEqual(ram.AsSpan(X2StageProgress.Address, X2StageProgress.ByteCount)));
        CheckMode();
        Assert.Equal(route.Gate, ram[0x1FD2]);
        Assert.Equal(route.Variant, ram[0x1FAE]);
        Assert.Equal(route.CheckpointOverride, ram[0x1FB2]);
        ushort[] words = Enumerable.Range(0, 11).Select(i => Word(0x1FBA + 2 * i)).ToArray();
        Assert.Equal(route.WeaponMask, X2StageSelectRoute.PackWeapons(words));

        CompleteServices(control);
        for (int frame = 1879; frame <= 2125; frame++)
        {
            int previous = ram[0x9CB];
            ReadSample(frame);
            if (frame != 1879)
            {
                Assert.Equal((previous + 1) & 255, ram[0x9CB]);
                control.Advance(pad.Pressed);
            }
            CheckMode();
            Assert.Equal(control.Phase, ram[0x1E59]);
            Assert.Equal(control.Step, ram[0x1E5A]);
            Assert.Equal(control.Delay, ram[0x1E7E]);
            Assert.Equal(control.Ordinal, ram[0x1E7F]);
            Assert.Equal(control.NextBrightness, ram[0x1E80]);
            Assert.Equal(control.Cursor, ram[0x1E81]);
            Assert.Equal(control.PreviousCursor, ram[0x1E82]);
            Assert.Equal(control.Toggle, ram[0x1E83]);
            Assert.Equal(control.WeaponCount, ram[0x1E84]);
            Assert.Equal(control.Brightness, ram[0xB4]);
            Assert.Equal(control.Flash, ram[0xCB]);
            Assert.Equal(control.Flash, ram[0xCC]);
            Assert.Equal(control.Flash, ram[0xCD]);
            for (int i = 0; i < 3; i++)
                Assert.Equal(control.MarkerFlags[i], ram[0x1F54 + i]);
            Assert.Equal(control.Map.Phase, ram[0x1E99]);
            Assert.Equal(control.Map.Position, Word(0x1EA0));
            Assert.Equal(control.Map.Shadow, Word(0xB7));
            Assert.Equal(control.Map.Latch, ram[0x1EBF]);
            Assert.Equal(control.Map.Moving ? 1 : 0, ram[0x1EC1]);
            Assert.Equal(control.Map.Band, ram[0x1EC2]);
            Assert.Equal(control.Map.PreviousBand, ram[0x1EC3]);
            Assert.Equal(control.Map.Grid.X, Word(0xD1D));
            Assert.Equal(control.Map.Grid.Y, Word(0xD20));
            Assert.Equal(control.Map.Marker.X, Word(0xD5D));
            Assert.Equal(control.Map.Marker.Y, Word(0xD60));
            Assert.Null(control.Handoff);
        }

        control.Advance(Keys.NONE);
        foreach (int request in new[] { 0x34, 0x36, 0x38, 0x20 })
            Service(control, X2StageService.DisplayList, request);
        ReadSample(2147);
        CheckMode();
        Assert.Equal(control.PresentationStage, ram[0xD4B]);
        Assert.Equal(control.PresentationStage - 1, ram[0x1F18]);
        CompleteServices(control);
        for (int frame = 2196; frame <= 2629; frame++)
        {
            int previous = ram[0x9CB];
            ReadSample(frame);
            if (frame != 2196)
            {
                Assert.Equal((previous + 1) & 255, ram[0x9CB]);
                control.Advance(pad.Pressed);
            }
            CheckMode();
            Assert.Equal(control.PresentationStage, ram[0xD4B]);
            Assert.Equal(control.PresentationPhase, ram[0xD3]);
            Assert.Equal(control.PresentationStep, ram[0xD4]);
            Assert.Equal(control.PresentationTimer, ram[0xD4C]);
            Assert.Equal(control.Brightness, ram[0xB4]);
            Assert.Null(control.Handoff);
        }
        var result = Finish(control);
        ReadSample(2682);
        CheckMode();
        Assert.Equal(result.Checkpoint, ram[0x1FB4]);
        var selected = progress.PrepareStage(X2SelectedStageTests.LevelDirectory());
        Assert.True(selected.Progress.SequenceEqual(ram.AsSpan(X2StageProgress.Address, X2StageProgress.ByteCount)));
        result.RefillWeapons(words);
        for (int i = 0; i < words.Length; i++)
            Assert.Equal(words[i], Word(0x1FBA + 2 * i));

        // External stage setup owns the intervening clocks. Compare what
        // the selected package supplies at the first published checkpoint.
        var manager = selected.CreateCampaign("capture");
        using var levelInput = manager.InitialLevel.OpenPackage();
        var package = LevelPackage.Read(levelInput);
        var point = package.Entries["checkpoints/checkpoints.json"][manager.InitialCheckpoint];
        var spawn = JsonLevelLoader.Position(point.GetProperty("spawn"));
        var camera = JsonLevelLoader.Position(point.GetProperty("camera"));
        ReadSample(2763);
        Assert.Equal(package.Stage, ram[0x1FAD]);
        Assert.Equal(manager.InitialCheckpoint, ram[0x1FB4]);
        Assert.Equal(spawn.X.Floor(), Word(0x09DD));
        Assert.Equal(spawn.Y.Floor(), Word(0x09E0));
        Assert.Equal(camera.X.Floor(), Word(0x1E5D));
        Assert.Equal(camera.Y.Floor(), Word(0x1E60));
        Assert.Equal(JsonLevelLoader.ReadTeleportCollisionDelay(package.Game, package.Entries["level.json"], point),
            ram[0x0A3C]);
        Assert.Equal(manager.Context.Lives, ram[0x1FB3]);
        ReadSample(2812);
        Assert.Equal(progress.MaxHealth, ram[0x09FF] & 127);
    }
}
