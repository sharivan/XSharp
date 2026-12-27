using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Initial WRAM from X1 USA Rev 1, "cars before Vile" and "Vile".
    // Keep the retained fractions, timers and camera pulse from the same sample.
    private static byte[] CarrierRam(bool held)
    {
        var ram = new byte[8192];
        ram[0xB9C] = held ? (byte)104 : (byte)127;
        Convert.FromHexString(held
            ? "00021E041A961C7AAF01000000000100FF62004678A30000000000FF0000"
            : "000200027AB31C2FAF01000000000100FF62000AF5A30000000000000000").CopyTo(ram, 0xBA8);
        Convert.FromHexString(held
            ? "01020A04E0071D003F011A00A6FB0200002B200B50015981D000800080FF141A" +
              "C2D0071D40010101030010040000350000001B31003D0001001A040000010000"
            : "0102060080E81B0040011A00A6FB0000002B200B50015981D000600180FF141A" +
              "C2D0E71B40010101030010040000350000001B7D002D00FFFF05000000010000").CopyTo(ram, 0xE68);
        Convert.FromHexString(held
            ? "020000002A1C000001020008002C1C761C00010001761C761CF8FF"
            : "02000000361C00000102000800401B001D00010001401B001DF8FF").CopyTo(ram, 0x1E49);
        Convert.FromHexString(held ? "0000000000000101010103038080" : "010A000000000101010103030080").CopyTo(ram, 0x1E78);
        return ram;
    }

    private RoadAttackerCarrier PrepareCarrierImport(bool held)
    {
        Prepare(typeof(RoadAttacker));
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(4, 32));
        engine.UseOriginalObjectSlots = true;
        engine.Camera.SetOrigin((held ? 7338 : 7347, 384), false);
        engine.CameraConstraintsBox = held ? new Box(7212, 256, 330, 224) : new Box(6976, 256, 704, 224);
        var player = Target();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = held ? new Vector(7318.1015625, 431.4765625) : new Vector(7347.4765625, 431.18359375);
        player.Velocity = held ? new Vector(-1, 0) : Vector.NULL_VECTOR;
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return engine.Entities.Create<RoadAttackerCarrier>(new { Origin = new Vector(6848, 384) }).Target;
    }

    private void AdvanceImportedCarrier(RoadAttackerCarrier carrier)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        carrier.PreThink();
        carrier.DoFrame();
        carrier.PostThink();
        engine.Camera.SetOrigin((System.Math.Max(engine.Camera.Left.Floor(), engine.CameraConstraintsBox.Left.Floor()) + 128, 384), false);
        carrier.OnCameraUpdated();
    }

    [Fact]
    public void IntroCarrierImportResumesDeliveryWithExistingPulseAndNoPageTransfer()
    {
        var ram = CarrierRam(false);
        var carrier = PrepareCarrierImport(false);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.Same(carrier, Assert.Single(engine.Entities.OfType<RoadAttackerCarrier>()));
        Assert.Equal(0xE68, carrier.CameraEventSlotAddress);
        Assert.True(carrier.Alive && carrier.ControlsBackground && carrier.BackgroundVisible);
        Assert.False(engine.Player.EncounterHeld);
        Assert.Equal(new Vector(7144.5, 320), carrier.Origin);
        Assert.Equal(new Vector(3, 0), carrier.CameraShakeOffset);
        Assert.Equal(new Vector(2926, 272), carrier.BackgroundCameraPosition + carrier.CameraShakeOffset);
        for (int tick = 1; tick <= 45; tick++)
        {
            AdvanceImportedCarrier(carrier);
            Assert.Equal(new Vector(tick < 10 && tick % 2 == 0 ? 3 : 0, 0), carrier.CameraShakeOffset);
            if (tick == 1)
                Assert.Equal(new Vector(7145.875, 319), carrier.Origin);
            if (tick == 2)
                Assert.Equal(new Vector(2923, 273), carrier.BackgroundCameraPosition + carrier.CameraShakeOffset);
        }
        Assert.Equal(new Vector(7205, 319), carrier.Origin);
        Assert.Empty(engine.Entities.OfType<RoadAttacker>());
        AdvanceImportedCarrier(carrier);
        Assert.Equal(new Vector(7205, 271), Assert.Single(engine.Entities.OfType<RoadAttacker>()).Origin);
    }

    [Fact]
    public void IntroCarrierImportResumesTheHoldAndClosesOnlyAfterTheCameraScrolls()
    {
        var ram = CarrierRam(true);
        var carrier = PrepareCarrierImport(true);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.SupportsEncounterHold(ram));
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.True(engine.Player.EncounterHeld);
        Assert.Equal(new Vector(-1, 0), engine.Player.ControllerVelocity);
        Assert.Equal(new Vector(7431.875, 319), carrier.Origin);
        Assert.Equal(Vector.NULL_VECTOR, carrier.CameraShakeOffset);
        Assert.Equal(new Vector(2627, 273), carrier.BackgroundCameraPosition);
        for (int tick = 1; tick <= 49; tick++)
        {
            AdvanceImportedCarrier(carrier);
            Assert.Equal(System.Math.Min(7286, 7210 + tick * 2), engine.Camera.Left.Floor());
            Assert.Equal(System.Math.Min(7286, 7212 + tick * 2), engine.CameraConstraintsBox.Left.Floor());
            Assert.Equal(7542, engine.CameraConstraintsBox.Right.Floor());
            Assert.True(engine.Player.EncounterHeld);
            if (tick == 2)
                Assert.Equal(new Vector(2631, 272), carrier.BackgroundCameraPosition);
        }
        Assert.Equal(new Vector(7431.875, 319), carrier.Origin);
        // After the transfer the next distinct logic tick is video sample 60.
        AdvanceImportedCarrier(carrier);
        Assert.Equal(new Vector(7432.375, 320), carrier.Origin);
    }

    [Fact]
    public void IntroCarrierImportFollowsTheActiveSlotAndDoesNotRestartAnAlternatingPulse()
    {
        var ram = CarrierRam(false);
        Array.Copy(ram, 0xE68, ram, 0xEA8, 64);
        ram[0xE68] = 0;
        ram[0x1E84] = 0x80;
        var carrier = PrepareCarrierImport(false);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(0xEA8, carrier.CameraEventSlotAddress);
        Assert.Equal(Vector.NULL_VECTOR, carrier.CameraShakeOffset);
        AdvanceImportedCarrier(carrier);
        Assert.Equal(new Vector(3, 0), carrier.CameraShakeOffset);
        Assert.False(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.True(slots.Pool.IsVacant(0));
    }

    [Theory]
    [InlineData(0xE68, 0)] // Vacant slot with retained bytes
    [InlineData(0xE6B, 10)] // Passenger already dispatched
    [InlineData(0xE6C, 1)] // Fraction outside the controller's eighth-pixel grid
    [InlineData(0xE9B, 0)] // Expired lock timer
    [InlineData(0xBA9, 0)] // Stale action in an inactive player record
    [InlineData(0xBAB, 0)] // A request has no initialized camera pin yet
    [InlineData(0xBAA, 0)] // X not held
    public void IntroCarrierImportRejectsUnrelatedOrIncompleteHoldsBeforeTakingTheSlot(int offset, byte value)
    {
        var ram = CarrierRam(true);
        ram[offset] = value;
        var carrier = PrepareCarrierImport(true);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.False(RoadAttackerCarrier.SupportsEncounterHold(ram));
        Assert.False(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.False(carrier.Alive || carrier.Spawning || engine.Player.EncounterHeld);
        Assert.True(slots.Pool.IsVacant(0));
    }
}
