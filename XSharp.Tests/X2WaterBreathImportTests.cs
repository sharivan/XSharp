using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte[] X2BreathStart()
    {
        // Selected scalar fields from the X2 USA stage 03 start.
        // Native frame log SHA-256
        // 273EAA00A2BC46BDFFCFF3A460F54CCD359117700DC35DDA4156448C0FA21565.
        byte[] ram = new byte[8192];
        void Word(int index, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(index), value);
        ram[0x1FAD] = 3;
        ram[0x09D9] = 2;
        ram[0x09D8 + 0x70] = 1;
        ram[0x09D8 + 0x71] = 35;

        ram[0x1838] = 1;
        ram[0x1839] = 2;
        ram[0x1838 + 10] = 0x20;
        Word(0x1838 + 5, 128);
        Word(0x1838 + 8, 384);
        Word(0x1838 + 20, 626);
        foreach (int slot in new[] { 0x1878, 0x18B8 })
        {
            ram[slot] = ram[slot + 1] = 1;
            Word(slot + 5, 425);
            ram[slot + 7] = (byte) (slot == 0x1878 ? 64 : 128);
            Word(slot + 8, (ushort) (slot == 0x1878 ? 650 : 725));
            ram[slot + 10] = 0x0C;
            ram[slot + 11] = 3;
            ram[slot + 14] = 0x81;
            ram[slot + 15] = 0x80;
            ram[slot + 19] = 5;
            Word(slot + 20, 0xC872);
            ram[slot + 22] = 0x1A;
            ram[slot + 23] = 0x88;
            Word(slot + 28, 320);
        }
        return ram;
    }

    private Probe PrepareX2BreathImport()
    {
        var player = WaterPlayer();
        var loader = new JsonLevelLoader(ReadWaterPackage("X2", 3));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 3);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        engine.UseOriginalObjectSlots = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((432, 775), false);
        player.CapturePhysics(engine.PlayerPhysics);
        player.Origin = (FixedSingle.FromSubpixels(110762), FixedSingle.FromSubpixels(198565));
        // ApplyBizHawkPlayer sets the entity facing from +$11 ($22) before the standing pose.
        player.Direction = Direction.LEFT;
        player.SetStandState(player.Direction);
        player.ConfirmFloorContact();
        return player;
    }

    [Fact]
    public void X2WaterBreathResumesBothLiveBubblesAndReusesTheFirstRetiredSlot()
    {
        var player = PrepareX2BreathImport();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        // Two previously admitted palette owners bracket the $20 controller.
        Assert.True(pool.TryAllocateAt(3000, 0, out _));
        Assert.True(pool.TryAllocateAt(3001, 2, out _));
        engine.RestoreX2WaterEffects(X2BreathStart());
        var bubbles = engine.Entities.OfType<X3WaterSplash>().OrderBy(e => e.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, bubbles.Length);
        var first = bubbles[0];
        Assert.Equal(0x1878, first.CameraEventSlotAddress);
        Assert.Equal(0x18B8, bubbles[1].CameraEventSlotAddress);
        Assert.Equal(new Vector(425, FixedSingle.FromPixelsAndSubPixels(650, 64)), first.Origin);
        Assert.Equal(new Vector(425, FixedSingle.FromPixelsAndSubPixels(725, 128)), bubbles[1].Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-320)), first.Velocity);
        Assert.Equal(1, first.CurrentAnimation.CurrentFrame);
        Assert.True(player.X2WaterActive);
        Assert.Equal(626, player.WaterReference);
        Assert.False(pool.IsVacant(1));
        for (int tick = 1; tick <= 24; tick++)
        {
            player.Tick(Keys.NONE);
            Assert.DoesNotContain(engine.Entities.OfType<X3WaterSplash>(), actor => actor.Spawning);
            foreach (var bubble in bubbles)
                if (!bubble.MarkedToRemove)
                    bubble.AdvanceSplash();
            if (tick == 1) Assert.Equal((FixedSingle) 649, first.Origin.Y);
            if (tick == 4) Assert.Equal(1, first.CurrentAnimation.CurrentFrame);
            if (tick == 5) Assert.Equal(0, first.CurrentAnimation.CurrentFrame);
            if (tick == 15) Assert.Equal(FixedSingle.FromPixelsAndSubPixels(631, 128), first.Origin.Y);
            Assert.Equal(tick >= 16, first.MarkedToRemove);
        }
        // $00:D859 retires Y=630 at top 647. $08:C135 reaches 60
        // on the next player update, preserving the reclaimed +07.
        Assert.True(pool.IsVacant(3));
        Assert.False(bubbles[1].MarkedToRemove);
        player.Tick(Keys.NONE);
        var next = Assert.Single(engine.Entities.OfType<X3WaterSplash>().Where(actor => actor.Spawning));
        Assert.True(pool.TryGetOwnedSlot(next.Index, out var slot));
        Assert.Equal(0x1878, slot.Address);
        Assert.Equal(new Vector(425, FixedSingle.FromPixelsAndSubPixels(770, 64)), next.Origin);
        next.NotifySpawn();
        Assert.Equal(new Vector(425, 769), next.Origin);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(11, 2)]
    [InlineData(15, 0)]
    [InlineData(19, 0)]
    [InlineData(19, 6)]
    [InlineData(20, 0x71)]
    [InlineData(22, 0)]
    [InlineData(23, 7)]
    [InlineData(28, 0)]
    public void X2WaterBreathRejectsInactiveOrInconsistentRecords(int offset, byte wrong)
    {
        var record = X2BreathStart().AsSpan(0x1878, 32);
        Assert.True(X3WaterSplash.TryReadX2Breath(record, out int phase));
        Assert.Equal(16, phase);
        record[offset] = wrong;
        Assert.False(X3WaterSplash.TryReadX2Breath(record, out _));
    }

    [Theory]
    [InlineData(0xC869, 0, 0x87, 5, 1)]
    [InlineData(0xC86C, 0, 0x88, 1, 10)]
    [InlineData(0xC86F, 0, 0x89, 5, 11)]
    [InlineData(0xC872, 0x80, 0x88, 1, 20)]
    public void X2WaterBreathClockResumesAtAnyOfTheFourPoses(ushort address, byte flags, byte image,
        byte remaining, int expected)
    {
        var record = X2BreathStart().AsSpan(0x1878, 32);
        BinaryPrimitives.WriteUInt16LittleEndian(record[20..], address);
        record[15] = flags;
        record[19] = remaining;
        record[23] = image;
        Assert.True(X3WaterSplash.TryReadX2Breath(record, out int phase));
        Assert.Equal(expected, phase);
    }

    [Fact]
    public void X2WaterBreathImportRequiresOriginalSlotsAndMatchingPlayerStageAndProfile()
    {
        var player = PrepareX2BreathImport();
        var ram = X2BreathStart();
        engine.UseOriginalObjectSlots = false;
        engine.RestoreX2WaterEffects(ram);
        engine.UseOriginalObjectSlots = true;
        engine.RestoreX2WaterEffects(ram.AsSpan(0, 8000));
        ram[0x1FAD] = 10;
        engine.RestoreX2WaterEffects(ram);
        ram[0x1FAD] = 3;
        ram[0x09D9] = 0;
        engine.RestoreX2WaterEffects(ram);
        ram[0x09D9] = 2;
        player.CapturePhysics(PlayerPhysicsProfile.Legacy);
        engine.RestoreX2WaterEffects(ram);
        Assert.Empty(engine.Entities.OfType<X2WaterBand>());
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
    }

    [Theory]
    [InlineData(4, 0, 640, 738, true)]
    [InlineData(2, 0, 640, 738, false)]
    [InlineData(4, 48, 640, 738, false)]
    [InlineData(4, 0, 384, 738, false)]
    [InlineData(4, 0, 640, 626, false)]
    public void X2WaterBreathFixedStageKeepsOnlyOneValidatedBand(byte state, byte blocked,
        ushort y, ushort reference, bool expected)
    {
        var player = LoadX2WaterStage(10, 0, 2);
        engine.UseOriginalObjectSlots = true;
        Set("aliveEntities", new EntitySet<Entity>());
        byte[] ram = new byte[8192];
        ram[0x1FAD] = 10;
        ram[0x09D9] = 2;
        ram[0x60] = blocked;
        foreach (int slot in new[] { 0x1838, 0x1858 })
        {
            ram[slot] = 1;
            ram[slot + 1] = state;
            ram[slot + 10] = 0x20;
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 5), 128);
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 8), y);
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 20), reference);
        }
        engine.RestoreX2WaterEffects(ram);
        var markers = engine.Entities.OfType<X2WaterBand>();
        if (!expected)
        {
            Assert.Empty(markers);
            return;
        }
        var marker = Assert.Single(markers);
        Assert.Equal(0x1838, marker.CameraEventSlotAddress);
        Assert.Equal(738, player.WaterReference);
        Assert.False(player.X2WaterFirstFixedVisit);
        player.X2WaterActive = false;
        marker.PreThink();
        marker.DoFrame();
        marker.PostThink();
        Assert.True(marker.MarkedToRemove);
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.IsVacant(1));
    }

    [Fact]
    public void X2WaterBreathDryStartWithoutAValidRecordDoesNotAllocateAnEffectPool()
    {
        _ = LoadX2WaterStage(10, 1, 6);
        engine.UseOriginalObjectSlots = true;
        byte[] ram = new byte[8192];
        ram[0x1FAD] = 10;
        ram[0x09D9] = 2;
        // A recycled selector or an incomplete clock cannot justify a new owner.
        ram[0x1818 + 10] = 0x20;
        ram[0x1838] = 1;
        ram[0x1838 + 10] = 0x0C;
        ram[0x1838 + 11] = 3;
        int count = engine.Entities.Count;
        engine.RestoreX2WaterEffects(ram);
        Assert.Equal(count, engine.Entities.Count);
    }

    [Fact]
    public void X2WaterBreathNewImportReleasesAFormerControllerAndItsBubbles()
    {
        var player = PrepareX2BreathImport();
        var ram = X2BreathStart();
        engine.RestoreX2WaterEffects(ram);
        Assert.True(player.X2WaterActive);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.Equal(37, pool.FreeCount);
        ram.AsSpan(0x1818, 32 * 40).Clear();
        ram[0x09D8 + 0x70] = ram[0x09D8 + 0x71] = 0;
        engine.RestoreX2WaterEffects(ram);
        Assert.False(player.X2WaterActive);
        Assert.Equal(0, player.WaterReference);
        Assert.Equal(40, pool.FreeCount);
        Assert.Empty(engine.Entities.OfType<X2WaterBand>());
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
    }

    [Fact]
    public void X2WaterBreathCounterStillTicksDuringAnUnderwaterGateWait()
    {
        var (player, encounter) = ApproachSeaCanthllerGate();
        var package = LevelPackageTests.Fixture();
        package["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(package);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        actions[typeof(X3WaterSplash).AssemblyQualifiedName!] = new(typeof(X3WaterSplash)) { Called = true };
        player.RestoreX2Breath(58);
        encounter.Advance(313, false);
        Assert.Same(encounter, engine.GetPlayerControlSource(player));
        player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        player.Tick(Keys.NONE);
        Assert.Equal(3, Assert.Single(engine.Entities.OfType<X3WaterSplash>()).Selector);
    }
}
