using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3Teleport(int free)
    {
        foreach (string name in new[] { "Victory", "PreTeleporting" })
            engine.GetSpriteSheetByName("X").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
        return PrepareSpecialSlots(free);
    }

    private void RegisterRaySplasherForTest()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 32; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.RaySplasherSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        var type = typeof(X3RaySplasherWeapon);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        using var stream = RayAsset();
        BaseEngine.ReadWeaponPoses(stream, 32);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RayProgram), flags)!.SetValue(engine, new X3RayProgram(stream));
        var fire = typeof(BaseEngine).GetMethod("FireRaySplasher", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        const string id = BaseEngine.RaySplasherWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Ray Splasher", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 640 },
            new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
    }

    private (Probe Player, X3RaySplasherWeapon Emitter) StartRayForTeleport(bool charged)
    {
        // Leave room for the first ray if the ordinary emitter fails to stop.
        var player = PrepareX3Teleport(charged ? 1 : 2);
        Assert.False(player.Landed);
        RegisterRaySplasherForTest();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var emitter = Assert.Single(engine.Entities.OfType<X3RaySplasherWeapon>());
        emitter.CreateResources();
        emitter.NotifySpawn();
        emitter.PostSpawn();
        return (player, emitter);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3TeleportCancelsRaySplasherBeforeTheFirstEmission(bool charged, bool victory)
    {
        var (player, emitter) = StartRayForTeleport(charged);
        // The arm counts its spawn as tick 1. The airborne throw starts at 0.
        for (int i = 0; i < (charged ? 24 : 6); i++) AdvanceSpecialSlot(emitter);
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.Equal(charged, player.RayCastImage.HasValue);
        Assert.Equal(!charged, engine.HasPlayerFiringPoseSource(player));
        Assert.Single(engine.ActivePlayerWeapons(player));

        player.StartTeleporting(victory);
        player.Tick(Keys.NONE);
        Assert.Equal(victory ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        AdvanceSpecialSlot(emitter);
        Assert.Null(player.RayCastImage);
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.False(emitter.Casting);
        Assert.True(emitter.MarkedToRemove);
        Assert.Empty(engine.ActivePlayerWeapons(player));
        Assert.False(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.Equal(charged ? 1 : 2, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TeleportEndsRecoveryButKeepsTheReleasedRaySplasherOrb(bool victory)
    {
        var (player, orb) = StartRayForTeleport(true);
        for (int i = 0; i < 25; i++) AdvanceSpecialSlot(orb);
        Assert.True(orb.Visible && orb.Damage > 0);
        Assert.NotNull(player.RayCastImage);
        var released = orb.Origin;
        player.StartTeleporting(victory);
        player.Tick(Keys.NONE);
        AdvanceSpecialSlot(orb);
        Assert.Null(player.RayCastImage);
        Assert.False(orb.Casting);
        Assert.False(orb.MarkedToRemove);
        Assert.True(orb.Origin.Y < released.Y);
        Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(orb.Index, out _));
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    public void X3TeleportRetiresHeldFrostShieldThroughItsRemovalRoutine(
        bool formed, bool victory, bool firstInterception)
        => CheckFrostShieldRelease(formed, firstInterception, player =>
        {
            player.StartTeleporting(victory);
            player.Tick(Keys.NONE);
        });

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    public void FrostShieldControlTransferRetiresTheShieldThroughItsRemovalRoutine(
        bool formed, bool boardVehicle, bool firstInterception)
        => CheckFrostShieldRelease(formed, firstInterception,
            player => TransferWeaponControl(player, boardVehicle));

    private void CheckFrostShieldRelease(bool formed, bool firstInterception, Action<Probe> interrupt)
    {
        var player = PrepareX3Teleport(1);
        // No free effect slots, so no ice fragments can prolong retirement.
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(2000 + i, out _));
        var (shield, advance) = StartHeldShield(player);
        if (formed) FormDryShield(shield, advance, firstInterception);
        var pool = engine.X3WeaponPool().Pool;
        Assert.Equal(formed && firstInterception, shield.Damage > 0);
        Assert.True(engine.HasPlayerFiringPoseSource(player));
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));

        interrupt(player);
        advance();
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.False(shield.Visible);
        Assert.True(shield.Damage == 0);
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));
        advance();
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));
        advance();
        Assert.True(shield.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(shield.Index, out _));
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3TeleportCancelsTheLastHeldTickBeforeItCanCreateAnIceChild(bool departing)
    {
        var player = PrepareX3Teleport(2);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(2000 + i, out _));
        var (shield, advance) = StartHeldShield(player);
        var charge = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon)
            .GetField("charge", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(shield)!;
        for (int i = 0; i < 480 && charge.Timer > 1; i++) advance();
        Assert.Equal(4, charge.Phase);
        Assert.Equal(1, charge.Timer);
        if (departing) player.StartTeleporting(false);
        advance();
        Assert.Equal(!departing, charge.ChildRequested);
        Assert.Equal(departing ? 1 : 2, FrostShots().Length);
        Assert.Equal(10, charge.Routine);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TeleportHoldsFrostShieldSlotUntilTheLastFragmentRetires(bool firstInterception)
    {
        var player = PrepareX3Teleport(1);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var type = typeof(X3FrostFragment);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var (shield, advance) = StartHeldShield(player);
        FormDryShield(shield, advance, firstInterception);
        player.StartTeleporting(false);
        advance();
        var pieces = engine.Entities.OfType<X3FrostFragment>().ToArray();
        Assert.Equal(4, pieces.Length);
        Assert.False(shield.Visible);
        Assert.True(shield.Damage == 0);
        var pool = engine.X3WeaponPool().Pool;
        foreach (var piece in pieces)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
        }
        foreach (var piece in pieces.Take(3)) piece.Kill();
        advance();
        advance();
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));
        pieces[3].Kill();
        advance();
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));
        advance();
        Assert.False(pool.TryGetOwnedSlot(shield.Index, out _));
        Assert.True(shield.MarkedToRemove);
    }

    [Fact]
    public void X3TeleportLetsTheReleasedWaterShieldReachTheSurface()
    {
        // Stage 4 has a surface at Y=960. The enlarged empty layout contains it.
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(5, 3));
        Set("partition", new Partition<Entity>(new Box(0, 0, 768, 1280), 5, 3));
        var player = PrepareX3Teleport(1);
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        engine.Camera.LeftTop = (0, 864);
        player.Origin = (128, 976);
        var (shield, advance) = StartHeldShield(player);
        for (int i = 0; i < 43; i++) advance();
        Assert.Equal(8, shield.TraceController!.Value.Phase);
        Assert.Equal(0, shield.Damage.Floor());
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.False(shield.Detached);
        var pool = engine.X3WeaponPool().Pool;
        Assert.Equal(0xBACE, pool.ReadRetainedWord(shield.Index, 0x20));

        player.StartTeleporting(true);
        advance();
        Assert.True(shield.Visible);
        Assert.Equal(10, shield.TraceController!.Value.Phase);
        Assert.Equal(0, shield.Damage.Floor());
        Assert.True(pool.TryGetOwnedSlot(shield.Index, out _));
        Assert.Equal(240, pool.ReadRetainedByte(shield.Index, 0x3A));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TeleportKeepsOrdinaryAndDetachedFrostShieldShots(bool detached)
    {
        var player = PrepareX3Teleport(1);
        if (detached)
            Assert.True(engine.SpawnFrostShield(player, true, true, Direction.RIGHT, player.Origin));
        else
            Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        player.StartTeleporting(false);
        player.Tick(Keys.NONE);
        AdvanceSpecialSlot(shot);
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.False(shot.MarkedToRemove);
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
        if (detached) Assert.Equal(179, pool.ReadRetainedByte(shot.Index, 0x3A));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3RayCastImageClearsAsSoonAsEmitterIsMarkedForRemoval(bool switchWeapon)
    {
        var (player, emitter) = StartRayForTeleport(true);
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.NotNull(player.RayCastImage);

        if (switchWeapon)
            Assert.True(engine.TrySelectWeapon(null));
        else
            emitter.Kill();

        // The menu can redraw before the next player update or removal pass.
        Assert.True(emitter.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.Null(player.RayCastImage);
    }
}
