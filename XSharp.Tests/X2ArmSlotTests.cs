using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Player PrepareX2ArmSlotHost(OriginalGame game = OriginalGame.X2, bool bounded = true)
    {
        var manager = new DemoGameManager("slots", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var stage = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        stage.SetupGet(r => r.Type).Returns((byte)game);
        Set("mmx", stage.Object);
        PrepareBusterSheet();
        engine.PlayerBuster = BusterProfile.X2;
        engine.UseOriginalObjectSlots = bounded;
        engine.UpdatePlayerPhysicsBeforeActors = false;
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(PlayerWeaponController), typeof(NativeBuster) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, new Vector(128, 100));
        return owner;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2PurpleBusterEachPartKeepsItsOwnContactAfterDepletion(bool bounded)
    {
        var owner = PrepareX2ArmSlotHost(bounded: bounded);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        Assert.Equal(new byte[] { 0, 2, 1 }, parts.Select(p => p.Variant));
        foreach (var part in parts) StartArmWeapon(part);
        foreach (var part in parts)
        {
            Assert.Equal(10, part.Damage.Floor());
            LadderGapPhysicsTests.CheckX2BusterHandoff(part, 10, bounded);
            Assert.Equal(bounded ? 8 : 6, part.OriginalState.Routine);
            Assert.Equal(bounded ? 1 : 0, part.OriginalState.DamageFlags);
        }
    }

    private X2StoredBuster QueueX2FirstStock(Player owner, byte level = 2)
    {
        Assert.True(engine.FireX2StoredArmShot(owner, false, level, 120));
        return Assert.Single(engine.Entities.OfType<X2StoredBuster>(), w => !w.MarkedToRemove);
    }

    private static ContentObjectSlotPool ImportX2ArmSlots(ContentObjectSlotPool slots, int free)
    {
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int address = 0x10D8 + i * 64;
            if (i >= free) memory[address] = 1;
            memory[address + 4] = (byte)(32 + 16 * i);
            memory[address + 7] = (byte)(192 - 16 * i);
            memory[address + 0x1B] = i == 0 ? (byte)0xFB : (byte)2;
            memory[address + 0x1C] = 0x40;
            memory[address + 0x1D] = 1;
        }
        slots.ImportInitialState(memory);
        return slots;
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void X2ArmSlotFullChargeKeepsBothSpeedsUntilTheHorizontalLaunch(bool right, bool reused)
    {
        var owner = PrepareX2ArmSlotHost();
        var slots = engine.X2WeaponPool().Pool;
        if (reused) ImportX2ArmSlots(slots, 1);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var first = QueueX2FirstStock(owner);
        Assert.True(slots.TryGetOwnedSlot(first.Index, out var slot));
        Assert.Equal(0x10D8, slot.Address);
        var muzzle = slot.ApplyFractions(new Vector(right ? 152 : 104, 97));
        var previous = reused ? new Vector(-5, -1.25) : Vector.NULL_VECTOR;
        var launched = new Vector(right ? 8 : -8, previous.Y);
        StartArmWeapon(first);
        Assert.False(first.OriginalState.CanDamage);
        long frame = engine.FrameCounter;
        void Step()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame++);
            first.PreThink();
            first.DoFrame();
            first.PostThink();
        }

        // Moth $03 on an empty record keeps VX zero through the marker.
        // The following visit writes +$1A without integrating it or touching +$1C.
        for (int i = 0; i < 6; i++)
        {
            Step();
            Assert.Equal(muzzle, first.Origin);
            Assert.Equal(previous, first.Velocity);
            Assert.Equal(i == 5 ? 2 : 0, (int)first.OriginalState.State);
            Assert.Equal(i is 0 or 5 ? 0 : 1, (int)first.OriginalState.Substate);
        }
        Assert.Equal(0xD5B4, first.OriginalState.AnimationScript);
        Assert.Equal(1, first.OriginalState.AnimationRemaining);
        Assert.Equal(0x80, first.OriginalState.AnimationFlags);
        Step();
        Assert.Equal(muzzle, first.Origin);
        Assert.Equal(launched, first.Velocity);
        Assert.Equal(0xD5B9, first.OriginalState.AnimationScript);
        Assert.Equal(3, first.OriginalState.AnimationFrame);
        Assert.Equal(2, first.OriginalState.AnimationRemaining);
        Step();
        Assert.Equal(1, first.OriginalState.AnimationRemaining);
        Assert.Equal(muzzle + (right ? 8 : -8, 0), first.Origin);
        first.Kill();

        owner.Direction = right ? Direction.LEFT : Direction.RIGHT;
        var next = QueueX2FirstStock(owner);
        StartArmWeapon(next);
        Assert.Equal(launched, next.Velocity);
        Assert.Equal(muzzle - muzzle.RoundToFloor(), next.Origin - next.PixelOrigin);
    }

    [Fact]
    public void X2ArmSlotCancellationAndOutOfOrderDispatchPreserveTheSelectedRecord()
    {
        var owner = PrepareX2ArmSlotHost();
        var slots = ImportX2ArmSlots(engine.X2WeaponPool().Pool, 2);
        var canceled = QueueX2FirstStock(owner, 1);
        canceled.Kill();
        Assert.Equal(2, slots.FreeCount);
        var first = QueueX2FirstStock(owner);
        Assert.True(engine.FireX2StoredArmShot(owner, false, 2, 120));
        var other = Assert.Single(engine.Entities.OfType<X2StoredBuster>(), w => !w.MarkedToRemove && w != first);
        Assert.Equal(0, slots.FreeCount);
        StartArmWeapon(other);
        StartArmWeapon(first);
        Assert.Equal(new Vector(-5, -1.25), first.Velocity);
        Assert.Equal(new Vector(2, -1.25), other.Velocity);
        Assert.Equal(new Vector(152.125, 97.75), first.Origin);
        first.Kill();
        Assert.True(engine.FireX2StoredArmShot(owner, false, 1, 120));
        var semi = Assert.Single(engine.Entities.OfType<X2StoredBuster>(), w => !w.MarkedToRemove && w != other);
        StartArmWeapon(semi);
        Assert.Equal(new Vector(6, 0), semi.Velocity);
        Assert.Equal(new Vector(2, -1.25), other.Velocity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void X2ArmSlotPurplePartsClaimIndependentFractionsInNativeOrder(int free)
    {
        var owner = PrepareX2ArmSlotHost();
        var slots = ImportX2ArmSlots(engine.X2WeaponPool().Pool, free);
        Assert.Equal(free != 0, engine.FireX2StoredArmShot(owner, true, 2, 132));
        Assert.Equal(0, slots.FreeCount);
        Assert.False(engine.FireX2StoredArmShot(owner, false, 2, 120));
        Assert.Equal(free > 0 ? 1 : 0, owner.shots);
        Assert.Equal(free > 0, owner.shootingCharged);
        Assert.Empty(engine.Entities.OfType<X2StoredBuster>());
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        Assert.Equal(new byte[] { 0, 2, 1 }.Take(free), parts.Select(p => p.Variant));
        var origins = new Vector[] { (152, 97), (144, 118), (160, 76) };
        for (int i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            Assert.True(slots.TryGetOwnedSlot(part.Index, out var slot));
            Assert.Equal(0x10D8 + 64 * i, slot.Address);
            StartArmWeapon(part);
            Assert.Equal(slot.ApplyFractions(origins[i]), part.Origin);
        }
        foreach (var part in parts) part.Kill();
        Assert.Equal(free, slots.FreeCount);
        Assert.Equal(0, owner.shots);
        Assert.False(owner.shootingCharged);
        if (free == 0) return;
        var next = QueueX2FirstStock(owner);
        StartArmWeapon(next);
        Assert.Equal(new Vector(2, 0), next.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ArmSlotSatelliteRetainsTheReservationAfterCoreReuse(bool shifted)
    {
        var owner = PrepareX2ArmSlotHost();
        var slots = engine.X2WeaponPool().Pool;
        if (shifted) Assert.True(slots.TryAllocate(700, out _));
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        Assert.Equal(3, parts.Length);
        foreach (var part in parts) StartArmWeapon(part);
        Assert.True(slots.TryGetOwnedSlot(parts[0].Index, out var root));
        Assert.Equal(shifted ? 0x1118 : 0x10D8, root.Address);
        parts[0].Kill();
        Assert.True(slots.TryAllocate(701, out var reused));
        Assert.Equal(root.Address, reused.Address);
        foreach (var part in parts.Skip(1))
        {
            part.Core = null!;
            var trace = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X2, part));
            Assert.Equal(JsonValueKind.Null, trace.GetProperty("coreIndex").ValueKind);
            Assert.True(trace.TryGetProperty("launchCoreAddress", out var address));
            Assert.Equal(root.Address, address.GetUInt16());
        }
    }

    [Fact]
    public void X2ArmSlotSharesTheNinthRecordWithTheNativeAdapterAndBasicCharge()
    {
        var owner = PrepareX2ArmSlotHost();
        PlayerWeaponController adapter = engine.Entities.Create<PlayerWeaponController>();
        adapter.Spawn();
        adapter.NotifySpawn();
        adapter.PostSpawn();
        var slots = engine.X2WeaponPool().Pool;
        for (int i = 0; i < 9; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        slots.Release(1008, new Vector(0.25, 0));

        // As in the cross capture, the earlier lemon leaves +6 and a quarter pixel.
        var lemon = Assert.IsType<NativeBuster>(adapter.Create(owner, PlayerWeaponKind.Lemon, true));
        lemon.Spawn();
        StartArmWeapon(lemon);
        Assert.Equal(0x12D8, lemon.NativeSlotAddress);
        Assert.Equal(new Vector(6, 0), lemon.Velocity);
        Assert.False(engine.FireX2StoredArmShot(owner, false, 2, 120));
        lemon.Kill();

        owner.Direction = Direction.LEFT;
        var full = QueueX2FirstStock(owner);
        Assert.Null(adapter.Create(owner, PlayerWeaponKind.Lemon, false));
        Assert.True(slots.TryGetOwnedSlot(full.Index, out var record));
        Assert.Equal(0x12D8, record.Address);
        // The request retained its facing and arm pose, then reads the moved player.
        owner.Direction = Direction.RIGHT;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(owner, true);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, new Vector(120.5, 105.5));
        StartArmWeapon(full);
        Assert.Equal(new Vector(96.25, 102), full.Origin);
        Assert.Equal(new Vector(6, 0), full.Velocity);
        Assert.Equal(Direction.LEFT, full.Direction);
        full.Kill();

        owner.Direction = Direction.LEFT;
        var basic = Assert.IsType<X2StoredBuster>(engine.ShootCharged(owner, (100, 100)).Target);
        StartArmWeapon(basic);
        Assert.Equal(new Vector(6, 0), basic.Velocity);
        basic.Kill();
        var semi = QueueX2FirstStock(owner, 1);
        StartArmWeapon(semi);
        Assert.Equal(new Vector(-6, 0), semi.Velocity);
        semi.Kill();

        owner.Direction = Direction.RIGHT;
        var successor = Assert.IsType<NativeBuster>(adapter.Create(owner, PlayerWeaponKind.Charged, false));
        successor.Spawn();
        StartArmWeapon(successor);
        Assert.Equal(new Vector(-6, 0), successor.Velocity);
        Assert.Equal(new Vector(0.25, 0), successor.Origin - successor.PixelOrigin);
    }

    [Fact]
    public void X2ArmSlotStoredSpeedsSurviveANamedSnapshotAndResetOnAnUnpooledShot()
    {
        var model = new X2BusterControl();
        var previous = new Vector(4.25, 2.5);
        model.Initialize(3, 120, false, (104, 97), previous);
        using var stream = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(stream) { MemberMetadata = true };
        serializer.WriteObject(model);
        stream.Position = 0;
        var restored = Assert.IsType<X2BusterControl>(serializer.ReadObject());
        Assert.Equal(previous, restored.Velocity);
        for (int i = 0; i < 7; i++)
        {
            model.Step((128, 100), 0, 0);
            restored.Step((128, 100), 0, 0);
            Assert.Equal(model.Origin, restored.Origin);
            Assert.Equal(model.Velocity, restored.Velocity);
            Assert.Equal(model.OriginalState, restored.OriginalState);
        }
        Assert.Equal(new Vector(96, 97), restored.Origin);
        Assert.Equal(new Vector(-8, 2.5), restored.Velocity);
        restored.Initialize(3, 120, false, (104, 97));
        Assert.Equal(new Vector(-6, 0), restored.Velocity);
    }

    [Theory]
    [InlineData(OriginalGame.X1, true)]
    [InlineData(OriginalGame.X3, true)]
    [InlineData(OriginalGame.X2, false)]
    public void X2ArmSlotFallbackDoesNotReserveInOtherGamesOrWithoutSlotLimits(OriginalGame game, bool bounded)
    {
        var owner = PrepareX2ArmSlotHost(game, bounded);
        var first = QueueX2FirstStock(owner);
        StartArmWeapon(first);
        Assert.Equal(new Vector(6, 0), first.Velocity);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        Assert.Equal(3, engine.Entities.OfType<X2PurpleBuster>().Count());
        Assert.All(engine.Entities.OfType<X2PurpleBuster>(), part => Assert.Null(part.LaunchCoreAddress));
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }
}
