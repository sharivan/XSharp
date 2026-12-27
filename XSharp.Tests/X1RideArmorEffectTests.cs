using System.Buffers.Binary;
using System.Reflection;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, RideArmor Body, ContentObjectSlotPool Pool) PrepareArmorEffects(bool native)
    {
        using var trace = OpenRideTrace();
        var ram = new byte[8192];
        trace.ReadExactly(ram);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x466D));
        var (player, body) = ImportOccupiedRide(ram);
        engine.UseOriginalObjectSlots = native;

        // Prepare the real atlas lengths without a graphics device.
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var dust = typeof(RideArmorDust);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[dust.AssemblyQualifiedName!] =
            new PrecacheAction(dust) { Called = true };
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")["TombotDust"] = sheets.Count;
        var smoke = new Sheet();
        var sequence = smoke.AddFrameSquence("Expand");
        for (int i = 0; i < 6; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
        sheets.Add(smoke);
        if (!native)
            return (player, body, null!);

        // Translate only the vacant integer words, retaining the original
        // fractions and speeds. The attached effects show these on birth.
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1928 + 5), 80);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1928 + 8), 176);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        pool.RestoreVacantRecords(ram);
        return (player, body, pool);
    }

    private void TickArmorEffect(Sprite actor)
    {
        if (actor is RideArmor)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private void StartArmorEffect(Sprite effect)
    {
        engine.spawnedEntities.Remove(effect);
        effect.NotifySpawn();
        effect.PostSpawn();
    }

    private static void QueueLanding(RideArmorControl control)
    {
        control.Step(Keys.JUMP, Keys.JUMP, true, false, false);
        control.Step(Keys.NONE, Keys.NONE, false, false, false);
        control.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.Equal(RideArmorState.Land, control.State);
    }

    [Theory]
    [InlineData(8, 4, false, 0x40, 0x2B)]
    [InlineData(8, 4, true, 0x40, 0x2B)]
    [InlineData(2, 5, false, 0x3A, 0x2B)]
    [InlineData(9, 4, true, 0x00, 0x29)]
    [InlineData(8, 3, false, null, null)]
    public void X1ArmorEmissionReadsResource49AtDispatchAndKeepsItAfterASelectorChange(
        int stage, int group, bool attached, int? tile, int? attributes)
    {
        var (_, armor, pool) = PrepareArmorEffects(true);
        if (attached) armor.Control.TakeDamage(2, -1);
        else QueueLanding(armor.Control);
        TickArmorEffect(armor);
        var effect = Assert.Single(engine.Entities.OfType<RideArmorEffect>());
        Assert.Equal(attached ? 13 : 11, effect.Selector);
        pool.WriteRetainedByte(effect.Index, 0x11, 0x97);
        pool.WriteRetainedByte(effect.Index, 0x18, 0xC5);

        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", $"{stage:X2}.xlevel"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        var state = typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!;
        state.SetValue(engine, new LevelResourceState(group, 0, 0));
        StartArmorEffect(effect);
        int expected = attributes.HasValue ? attributes.Value | (armor.Direction == Direction.RIGHT ? 0x40 : 0) : 0x97;
        Assert.Equal(expected, pool.ReadRetainedByte(effect.Index, 0x11));
        Assert.Equal(tile ?? 0xC5, pool.ReadRetainedByte(effect.Index, 0x18));

        state.SetValue(engine, new LevelResourceState(group == 4 ? 3 : 4, 0, 0));
        effect.Kill();
        Assert.True(pool.TryAllocateAt(9999, 0, out _));
        Assert.Equal(expected, pool.ReadRetainedByte(9999, 0x11));
        Assert.Equal(tile ?? 0xC5, pool.ReadRetainedByte(9999, 0x18));
    }

    [Theory]
    [InlineData(false, 11)]
    [InlineData(true, 11)]
    [InlineData(false, 12)]
    [InlineData(true, 12)]
    [InlineData(false, 13)]
    [InlineData(true, 13)]
    public void X1ArmorEmissionUsesTheNativeCellsAndReleasesAfterTheFinalMarker(bool native, int selector)
    {
        var (player, armor, pool) = PrepareArmorEffects(native);
        if (selector == 11)
            QueueLanding(armor.Control);
        else if (selector == 12)
        {
            armor.ReadRiderInput(player, Keys.JUMP, Keys.JUMP);
            TickArmorEffect(armor);
            Assert.Empty(engine.Entities.OfType<RideArmorEffect>());
            armor.ReadRiderInput(player, Keys.JUMP, Keys.NONE);
        }
        else
            armor.Control.TakeDamage(2, -1);

        var birth = armor.Origin.RoundToFloor();
        TickArmorEffect(armor);
        var effect = Assert.Single(engine.Entities.OfType<RideArmorEffect>());
        Assert.Equal(0, effect.NativeSlot);
        Assert.Equal(selector, effect.Selector);
        Assert.True(effect.InitializeInCurrentUpdate && effect.UpdateAfterCamera);
        if (selector == 11)
            Assert.Equal(new[] { 1, 2 }, engine.Entities.OfType<RideArmorDust>().Select(d => d.NativeSlot).Order().ToArray());
        StartArmorEffect(effect);
        var fraction = native ? new Vector(0.5, FixedSingle.FromSubpixels(17)) : Vector.NULL_VECTOR;
        Assert.Equal((selector != 11 && native ? new Vector(80, 176) : birth) + fraction, effect.Origin);
        Assert.False(effect.Visible);
        Assert.Equal(armor.PaletteName, effect.PaletteName);

        // The optional enemies module independently packages the complete
        // shared $AF:C2CE table. Production objects do not depend on it.
        var data = ArmorSoldier.Data.Art.OriginalAnimation;
        var animation = new NativeSpriteAnimation();
        animation.Set(data.Table, selector, data.Read);
        int updates = selector == 12 ? 3 : 21;
        for (int age = 0; age < updates; age++)
        {
            Assert.False(effect.MarkedToRemove);
            Assert.Equal((int)animation.Frame, effect.Image);
            Assert.Equal(effect.Image, effect.CurrentAnimation.CurrentFrame);
            Assert.Equal((int)animation.Remaining, effect.Remaining);
            Assert.Equal((int)animation.ScriptAddress, effect.Cursor);
            Assert.Equal((int)animation.Flags, effect.Flags);
            TickArmorEffect(armor);
            TickArmorEffect(effect);
            Assert.Equal((selector == 11 ? birth : armor.Origin.RoundToFloor()) + fraction, effect.Origin);
            if (age + 1 < updates)
            {
                animation.Advance(data.Table & 0xFF0000, data.Read);
                Assert.True(effect.Visible);
            }
        }
        Assert.True(effect.MarkedToRemove);
        if (!native) return;
        Assert.True(pool.TryAllocateAt(9999, 0, out var next));
        Assert.Equal(fraction, next.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal((selector << 8) | (selector == 11 ? 0x10 : 0x2C), pool.ReadRetainedWord(9999, 10));
        Assert.Equal(effect.Remaining, pool.ReadRetainedByte(9999, 19));
        Assert.Equal(effect.Cursor, pool.ReadRetainedWord(9999, 20));
        Assert.Equal(selector == 11 ? 0x4A : 0x4F, pool.ReadRetainedByte(9999, 22));
        Assert.Equal(effect.Image | 128, pool.ReadRetainedByte(9999, 23));
        if (selector != 11)
            Assert.Equal(0x0E18, pool.ReadRetainedWord(9999, 12));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1RideDashSamplesTheCenterBeforeMovementFourTimesWithoutAdvancingRng(bool native)
    {
        var (player, armor, _) = PrepareArmorEffects(native);
        armor.Control.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        var seed = engine.RNG.Value;
        player.AlignX1LogicClock(255);
        var expected = new List<Vector>();
        for (int tick = 0; tick < 20; ++tick)
        {
            if (tick % 4 == 0 && tick < 16)
                expected.Add(armor.Origin.RoundToFloor() + (0, 32));
            armor.ReadRiderInput(player, Keys.RIGHT | Keys.DASH, tick == 0 ? Keys.DASH : Keys.NONE);
            TickArmorEffect(armor);
            var puffs = engine.Entities.OfType<RideArmorDust>().OrderBy(d => d.NativeSlot).ToArray();
            Assert.Equal(expected, puffs.Select(d => d.Origin.RoundToFloor()).ToList());
        }
        Assert.Equal(4, expected.Count);
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BoardingEmitsOneStationaryTrailAfterTheCockpitCloses(bool native)
    {
        var (_, armor, _) = PrepareArmorEffects(native);
        var seed = engine.RNG.Value;
        armor.Control.Reset(-1);
        armor.Control.Mount();
        // The overlap visit only updates the pilot. The $14 handler first
        // runs on the next visit ($0E18 +03 goes from zero to one).
        TickArmorEffect(armor);
        Assert.Equal(RideArmorState.Mount, armor.Control.State);
        Assert.Equal(9, armor.Control.RiderSelector);
        Assert.Equal(26, armor.Control.Animation.Frame);
        Assert.Equal(8, armor.Control.Animation.Remaining);
        int closingVisit = 0;
        for (int visit = 1; visit < 64 && armor.Control.State == RideArmorState.Mount; visit++)
        {
            bool closes = (armor.Control.Animation.Flags & 1) != 0;
            bool empty = !engine.Entities.OfType<RideArmorEffect>().Any();
            TickArmorEffect(armor);
            var trails = engine.Entities.OfType<RideArmorEffect>().ToArray();
            Assert.Equal(closes, empty && trails.Length == 1);
            if (closes) closingVisit = visit;
            if (visit == 8) Assert.Equal(27, armor.Control.Animation.Frame);
            if (visit == 16) Assert.Equal(28, armor.Control.Animation.Frame);
            if (visit == 24) Assert.Equal(1, armor.Control.Animation.Flags);
            if (visit == 32) Assert.Equal(20, armor.Control.Animation.Frame);
            Assert.Empty(engine.Entities.OfType<RideArmorDust>());
        }
        Assert.Equal(25, closingVisit);
        Assert.Equal(RideArmorState.Idle, armor.Control.State);
        Assert.Equal(11, Assert.Single(engine.Entities.OfType<RideArmorEffect>()).Selector);
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Fact]
    public void X1FullEffectPoolLeavesTheLandingAndRandomStreamAlone()
    {
        var (_, armor, pool) = PrepareArmorEffects(true);
        for (int i = 0; i < 31; ++i)
            Assert.True(pool.TryAllocate(9000 + i, out _));
        QueueLanding(armor.Control);
        var seed = engine.RNG.Value;
        TickArmorEffect(armor);
        Assert.True(armor.Control.LandingThisFrame);
        Assert.Empty(engine.Entities.OfType<RideArmorEffect>());
        Assert.Empty(engine.Entities.OfType<RideArmorDust>());
        Assert.Equal(seed, engine.RNG.Value);
    }
}
