using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2WeaponSlots(bool bounded = true, string id = BaseEngine.SpinWheelWeaponId)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var player = PrepareNativeChargeHost();
        player.Origin = (100, 100);
        player.Direction = Direction.RIGHT;
        engine.PlayerProfile = PlayerProfile.X2;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        engine.UseOriginalObjectSlots = bounded;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager(id, new LevelDefinition("test", () => new MemoryStream())));
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        foreach (var (name, count) in new[] { (BaseEngine.SpinWheelSheet, 27), (BaseEngine.StrikeChainSheet, 24),
            (BaseEngine.SpeedBurnerSheet, 17), (BaseEngine.SpeedBurnerAuraSheet, 3) })
        {
            var sheet = new Sheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < count; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
            names[name] = sheets.Count;
            sheets.Add(sheet);
        }
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SpriteEffect), typeof(X2SpinWheelDust), typeof(X2SpinWheelWeapon),
            typeof(X2StrikeChainWeapon), typeof(X2StrikeChainSegment), typeof(X2SpeedBurnerWeapon) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var (weapon, method) in new[] { (BaseEngine.SpinWheelWeaponId, "FireSpinWheel"),
            (BaseEngine.StrikeChainWeaponId, "FireStrikeChain"), (BaseEngine.SpeedBurnerWeaponId, "FireSpeedBurner") })
        {
            var fire = typeof(BaseEngine).GetMethod(method, flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
            engine.RegisterSpecialWeapon(new(weapon, weapon, 7168, 256)
            {
                SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, ChargedShotCost = 768
            }, new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
            Assert.True(engine.TryUnlockWeapon(weapon));
        }
        Assert.True(engine.TrySelectWeapon(id));
        return player;
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 4)]
    [InlineData(true, 9)]
    public void SpinWheelUsesFirstFreeX2WeaponRecords(bool charged, int free)
    {
        var player = PrepareX2WeaponSlots();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X2).Pool;
        for (int i = 0; i < 9; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        for (int i = 0; i < free; i++)
            slots.Release(1000 + i, i == 0 ? new Vector(0.25, 0.75) : new Vector(0.5, 0.0625));
        var energy = engine.GetWeaponEnergy(BaseEngine.SpinWheelWeaponId);
        Assert.Equal(free > 0, engine.TryFireSelectedWeapon(player, charged));
        if (free == 0)
        {
            Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.SpinWheelWeaponId));
            Assert.Empty(engine.Entities.OfType<X2SpinWheelWeapon>());
            return;
        }
        var root = Assert.Single(engine.Entities.OfType<X2SpinWheelWeapon>());
        Assert.Equal(free - 1, slots.FreeCount);
        root.NotifySpawn();
        root.PostSpawn();
        Assert.Equal(new SnesObjectSlot(0x10D8, 64, 192).ApplyFractions(player.SpecialWeaponGunOrigin), root.Origin);
        if (charged)
        {
            for (int i = 0; i < 20 && root.ChargedState.Phase != 4; i++) AdvanceSpecialSlot(root);
            Assert.Equal(4, root.ChargedState.Phase);
            var parts = engine.Entities.OfType<X2SpinWheelWeapon>().Where(w => w.FragmentNumber > 0)
                .OrderByDescending(w => w.FragmentNumber).ToArray();
            Assert.Equal(free - 1, parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                Assert.Equal(8 - i, part.FragmentNumber);
                Assert.True(slots.TryGetOwnedSlot(part.Index, out var slot));
                Assert.Equal(0x1118 + 64 * i, slot.Address);
                part.NotifySpawn();
                part.PostSpawn();
                Assert.Equal(new SnesObjectSlot(0, 128, 16).ApplyFractions(part.Origin), part.Origin);
                part.Kill();
            }
        }
        root.Kill();
        Assert.Equal(free, slots.FreeCount);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void SpinWheelLandingUsesSeparateSmallEffectRecords(bool bounded, bool full)
    {
        var player = PrepareX2WeaponSlots(bounded);
        for (int x = 0; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 144), CollisionData.SOLID2);
        var effects = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0xB48, 32, 12).Pool : null;
        if (effects != null)
        {
            for (int i = 0; i < 12; i++) Assert.True(effects.TryAllocate(1000 + i, out _));
            if (!full) effects.Release(1003, new Vector(0.5, 0.25));
        }
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var root = Assert.Single(engine.Entities.OfType<X2SpinWheelWeapon>());
        root.NotifySpawn();
        root.PostSpawn();
        for (int i = 0; i < 100 && root.OrdinaryState.Phase != 4; i++) AdvanceSpecialSlot(root);
        Assert.Equal(4, root.OrdinaryState.Phase);
        if (full)
        {
            effects!.Release(1003, Vector.NULL_VECTOR);
            AdvanceSpecialSlot(root);
            Assert.Empty(engine.Entities.OfType<X2SpinWheelDust>());
        }
        else
        {
            var dust = Assert.Single(engine.Entities.OfType<X2SpinWheelDust>());
            dust.NotifySpawn();
            dust.PostSpawn();
            if (bounded)
            {
                Assert.Equal(0, effects!.FreeCount);
                Assert.Equal(new SnesObjectSlot(0, 128, 64).ApplyFractions(dust.Origin), dust.Origin);
            }
            else Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
        }
        root.Kill();
        if (bounded) Assert.Equal(1, effects!.FreeCount);
    }

    [Theory]
    [InlineData(BaseEngine.StrikeChainWeaponId, false)]
    [InlineData(BaseEngine.StrikeChainWeaponId, true)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, false)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, true)]
    public void X2WeaponSlotsRejectFullTableAndRecycleFractionsBetweenFamilies(string id, bool charged)
    {
        var player = PrepareX2WeaponSlots(id: id);
        player.Origin = (100.25, 100.5);
        var slots = engine.X2WeaponPool().Pool;
        for (int i = 0; i < 9; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        int energy = engine.GetWeaponEnergy(id);
        Assert.False(engine.TryFireSelectedWeapon(player, charged));
        Assert.Equal(energy, engine.GetWeaponEnergy(id));
        Assert.Empty(engine.Entities.OfType<Weapon>());
        slots.Release(1003, new Vector(0.75, 0.125));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(engine.Entities.OfType<Weapon>());
        Assert.True(slots.TryGetOwnedSlot(shot.Index, out var slot));
        Assert.Equal(new SnesObjectSlot(0x1198, 192, 32), slot);
        shot.NotifySpawn();
        shot.PostSpawn();
        bool aura = id == BaseEngine.SpeedBurnerWeaponId && charged;
        Assert.Equal(slot.ApplyFractions(aura ? player.Origin : player.SpecialWeaponGunOrigin), shot.Origin);
        if (aura)
        {
            player.Origin += (4.5, -0.25);
            AdvanceSpecialSlot(shot);
            Assert.Equal(slot.ApplyFractions(player.Origin), shot.Origin);
        }
        shot.Kill();
        Assert.Equal(1, slots.FreeCount);
        Assert.True(engine.TrySelectWeapon(BaseEngine.SpinWheelWeaponId));
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var wheel = Assert.Single(engine.Entities.OfType<X2SpinWheelWeapon>());
        Assert.True(slots.TryGetOwnedSlot(wheel.Index, out var reused));
        Assert.Equal(slot, reused);
        wheel.Kill();
        Assert.Equal(1, slots.FreeCount);
    }

    [Fact]
    public void SpeedBurnerGroundFlameUsesOwnRecordAndDoesNotRetireTheParentOnFailure()
    {
        var player = PrepareX2WeaponSlots(id: BaseEngine.SpeedBurnerWeaponId);
        var slots = engine.X2WeaponPool().Pool;
        for (int i = 0; i < 8; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        shot.NotifySpawn();
        shot.PostSpawn();
        engine.EmitSpeedBurnerGroundFlame(shot, shot.Origin);
        Assert.Same(shot, Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>()));
        Assert.True(shot.Alive && !shot.MarkedToRemove);
        slots.Release(1001, new Vector(0.25, 0.75));
        engine.EmitSpeedBurnerGroundFlame(shot, shot.Origin);
        var flame = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>(), w => w.GroundFlame);
        flame.NotifySpawn();
        flame.PostSpawn();
        Assert.Equal(new SnesObjectSlot(0, 64, 192).ApplyFractions(shot.Origin), flame.Origin);
        Assert.Equal(0, slots.FreeCount);
        shot.Kill();
        Assert.Equal(1, slots.FreeCount);
        Assert.True(flame.Alive && !flame.MarkedToRemove);
        flame.Kill();
        Assert.Equal(2, slots.FreeCount);
    }

    [Theory]
    [InlineData(BaseEngine.StrikeChainWeaponId, false)]
    [InlineData(BaseEngine.StrikeChainWeaponId, true)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, false)]
    [InlineData(BaseEngine.SpinWheelWeaponId, false)]
    [InlineData(BaseEngine.SpinWheelWeaponId, true)]
    public void X2WeaponSlotsReadDashMuzzleAfterMotionAndKeepTheLaunchPose(string id, bool charged)
    {
        var player = PrepareX2WeaponSlots(id: id);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var slots = engine.X2WeaponPool().Pool;
        Assert.True(slots.TryAllocate(1000, out _));
        slots.Release(1000, new Vector(0.25, 0.75));
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        foreach (var pose in new[] { PlayerState.PRE_DASH, PlayerState.DASH })
        {
            player.SetFiringPose(pose, direction, 0);
            Assert.True(engine.TryFireSelectedWeapon(player, charged));
            var shot = Assert.Single(engine.Entities.OfType<Weapon>(), w => !w.MarkedToRemove);
            // Simulate the player completing motion after the request and before weapon dispatch.
            player.SetFiringPose(PlayerState.DASH, direction, 0);
            typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, new Vector(112.5, 103.25));
            shot.NotifySpawn();
            shot.PostSpawn();
            // $06:B61E and $06:B622 are the two gun offsets read by $01:892B.
            int dx = pose == PlayerState.PRE_DASH ? 29 : 36;
            int dy = pose == PlayerState.PRE_DASH ? -3 : 1;
            Assert.Equal(new Vector(112.25 + (direction == Direction.RIGHT ? dx : -dx), 103.75 + dy), shot.Origin);
            shot.Kill();
        }
    }

    [Fact]
    public void StrikeChainRopeUsesOnlySmallRecordsWhileHookHoldsLastWeaponRecord()
    {
        var player = PrepareX2WeaponSlots(id: BaseEngine.StrikeChainWeaponId);
        var slots = engine.X2WeaponPool().Pool;
        var links = SnesObjectPoolController.GetOrCreate(engine, 0xB48, 32, 12).Pool;
        for (int i = 0; i < 8; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        for (int i = 0; i < 10; i++) Assert.True(links.TryAllocate(2000 + i, out _));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
        hook.NotifySpawn();
        hook.PostSpawn();
        for (int i = 0; i < 20 && links.FreeCount > 0; i++) AdvanceSpecialSlot(hook);
        Assert.Equal(0, slots.FreeCount);
        Assert.Equal(0, links.FreeCount);
        var segments = engine.Entities.OfType<X2StrikeChainSegment>().ToArray();
        Assert.Equal(new[] { 8, 7 }, segments.Select(s => s.SegmentIndex).OrderDescending());
        hook.Kill();
        Assert.Equal(1, slots.FreeCount);
        foreach (var segment in segments) segment.Kill();
        Assert.Equal(2, links.FreeCount);
    }
}
