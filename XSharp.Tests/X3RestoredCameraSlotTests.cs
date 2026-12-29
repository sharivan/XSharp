using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3RestoredCameraSlotTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Catfish Stage (climbing to body armor)", 6)]
    [InlineData("Catfish Stage (heart tank)", 4)]
    [InlineData("Catfish Stage (neons to heart tank)", 2)]
    [InlineData("Frost Shield", 3)]
    [InlineData("Tornado Fang", 5)]
    public void ImportedCameraOwnersRetainTheirAdmissionAddresses(string title, int count)
    {
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            title + ".bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var engine = stage.Game;
        MovieSceneTrace.WaitForStand(engine, 1200);
        engine.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, engine.Demo.Position);
            var occupants = engine.Entities.OfType<BaseTrigger>()
                .Where(actor => actor.CameraEventSlotAddress is >= 0x1D18 and < 0x1E18 && !actor.MarkedToRemove)
                .ToDictionary(actor => actor.CameraEventSlotAddress);
            Assert.Equal(count, occupants.Count);
            using var zip = ZipFile.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
                "XSharp.LevelSandbox", "Assets", "Levels", "X3", "05.xlevel"));
            using var events = JsonDocument.Parse(zip.GetEntry("events/native.json")!.Open());
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3).Pool;
            Assert.Equal(16 - count, slots.FreeCount);
            for (ushort address = 0x1D18; address < 0x1E18; address += 16)
            {
                var row = start.LowRam.Span.Slice(address, 16);
                if (row[0] == 0)
                {
                    Assert.True(slots.IsVacant((address - 0x1D18) / 16));
                    continue;
                }
                int source = (BinaryPrimitives.ReadUInt16LittleEndian(row[12..]) - 0xFA02) / 5;
                var placement = events.RootElement[source];
                Assert.True(occupants.TryGetValue(address, out var owner), $"Missing owner at ${address:X4}.");
                Assert.True(slots.TryGetOwnedSlot(owner.Index, out var slot));
                Assert.Equal(address, slot.Address);
                Assert.True(owner.Alive);
                Assert.Equal(placement.GetProperty("x").GetInt32(), owner.ProximitySpawnOrigin.X.Floor());
                Assert.Equal(placement.GetProperty("y").GetInt32(), owner.ProximitySpawnOrigin.Y.Floor());
                switch (row[10])
                {
                    case 0:
                        Assert.IsType<CameraLockTrigger>(owner);
                        break;
                    case 4:
                        Assert.IsType<BackgroundScrollTrigger>(owner);
                        break;
                    default:
                        var line = Assert.IsType<ChangeDynamicPropertyTrigger>(owner);
                        Assert.Equal((row[10] - 0x15) % 3, (int)line.Property);
                        Assert.Equal(row[11] & 15, line.Forward);
                        Assert.Equal(row[11] >> 4, line.Backward);
                        break;
                }
            }
        }
        finally
        {
            engine.Demo.StopPlayback();
        }
    }
}
