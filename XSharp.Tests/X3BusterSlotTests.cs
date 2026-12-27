using System.Reflection;
using XSharp.Engine;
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

public partial class CommonEnemyIntegrationTests
{
    private ContentObjectSlotPool PrepareX3ShotSlots(int free)
    {
        var manager = new DemoGameManager("slots", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        PrepareBusterSheet();
        PrepareFacingSprite<X3WeaponImpact>(BaseEngine.X3WeaponEffects, "Impact", 7);
        engine.PlayerBuster = BusterProfile.X3;
        engine.UseOriginalObjectSlots = true;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(SnesObjectPoolController).AssemblyQualifiedName!] =
            new(typeof(SnesObjectPoolController)) { Called = true };
        var pool = engine.X3WeaponPool().Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int address = 0x10D8 + i * 64;
            if (i >= free) memory[address] = 1;
            memory[address + 4] = (byte)(32 + 16 * i);
            memory[address + 7] = (byte)(192 - 16 * i);
            memory[address + 0x20] = 0xEA;
            memory[address + 0x21] = 0xBB;
        }
        pool.ImportInitialState(memory);
        return pool;
    }

    [Theory]
    [InlineData(5, false, 0)]
    [InlineData(7, false, 2)]
    [InlineData(9, false, 4)]
    [InlineData(9, true, 5)]
    public void X3BusterFusionCompetesWithLiveOrbsAndFullShot(int free, bool retireFull, int rays)
    {
        var pool = PrepareX3ShotSlots(free);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Assert.True(engine.FireX3StoredArmShot(owner, false, 2, 84));
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        StartArmWeapon(core);
        foreach (var child in engine.Entities.OfType<X3ArmOrbWeapon>().Where(p => p != core).ToArray())
            StartArmWeapon(child);
        Assert.True(engine.FireX3StoredArmShot(owner, true, 2, 89));
        var full = Assert.Single(engine.Entities.OfType<NativeX3Buster>());
        StartArmWeapon(full);
        void Step(Weapon part)
        {
            part.PreThink();
            part.DoFrame();
            part.PostThink();
        }
        // Keep the other slots occupied until the split dispatcher runs.
        for (int i = 0; i < 24 && full.OriginalState.State == 0; i++) Step(full);
        Assert.Equal(2, full.OriginalState.State);
        // $D567 has durations 9 and 8 before image 2 sets flag 01.
        for (int i = 0; i < 24 && core.OriginalState.AnimationFlags == 0; i++) Step(core);
        Assert.Equal(1, core.OriginalState.State);
        Assert.Equal(2, core.OriginalState.AnimationFrame);
        Assert.Equal(1, core.OriginalState.AnimationFlags);
        Assert.Empty(engine.Entities.OfType<X3CrossShotWeapon>());
        if (retireFull) full.Kill();
        Step(core);
        Assert.Equal(1, core.OriginalState.Substate);
        var pieces = engine.Entities.OfType<X3CrossShotWeapon>().ToArray();
        Assert.Equal(rays, pieces.Length);
        for (int i = 0; i < rays; i++)
        {
            var ray = pieces[i];
            StartArmWeapon(ray);
            Assert.Equal(4 - i, ray.Variant);
            Assert.Equal(i == 4 ? 0xBB98 : 0xBB9C, pool.ReadRetainedWord(ray.Index, 0x20));
            int slot = (retireFull ? 4 : 5) + i;
            Assert.Equal(new Vector((32 + 16 * slot) / 256.0, (192 - 16 * slot) / 256.0), ray.Origin - ray.PixelOrigin);
        }
    }

    [Fact]
    public void FullX3WeaponPoolRejectsShotsWithoutChangingOwnership()
    {
        var pool = PrepareX3ShotSlots(0);
        var owner = Target();
        owner.ShootLemon();
        owner.ShootSemiCharged();
        owner.ShootCharged();
        Assert.False(engine.FireX3StoredArmShot(owner, false, 2, 84));
        Assert.False(engine.FireX3StoredArmShot(owner, true, 2, 89));
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        Assert.Equal(0, owner.shots);
        Assert.False(owner.shootingCharged);
        Assert.Equal(0, pool.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(1)]
    [InlineData(3)]
    public void X3BusterSlotRetainsGunFractionsAndLastWrittenBox(int id)
    {
        var pool = PrepareX3ShotSlots(1);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        var shot = (NativeX3Buster)(id switch
        {
            1 => engine.ShootSemiCharged(owner, (120, 100)),
            3 => engine.ShootCharged(owner, (120, 100)),
            _ => engine.ShootLemon(owner, (120, 100), id == 6)
        }).Target;
        Assert.Equal(0, pool.FreeCount);
        Assert.Null(engine.ShootLemon(owner, (120, 100), false));
        StartArmWeapon(shot);
        Assert.Equal(new Vector(0.125, 0.75), shot.Origin - shot.PixelOrigin);
        // $01:8988 and $01:8FB2 leave +20 untouched until the next dispatch.
        Assert.Equal(id is 1 or 3 ? 0xBBEA : 0xB7FB, pool.ReadRetainedWord(shot.Index, 0x20));
        for (int frame = 0; frame < 12; frame++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            if (frame > 0)
                Assert.Equal(shot.OriginalState.HitboxAddress, pool.ReadRetainedWord(shot.Index, 0x20));
        }
        var expected = shot.Origin - shot.PixelOrigin;
        shot.Kill();
        Assert.Equal(1, pool.FreeCount);
        Assert.True(pool.TryAllocate(1000, out var next));
        Assert.Equal(expected, next.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(shot.OriginalState.HitboxAddress, pool.ReadRetainedWord(1000, 0x20));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void StoredX3BusterAllocatesOrbitersIndividually(int free)
    {
        var pool = PrepareX3ShotSlots(free);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Assert.True(engine.FireX3StoredArmShot(owner, false, 2, 84));
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        StartArmWeapon(core);
        var parts = engine.Entities.OfType<X3ArmOrbWeapon>().ToArray();
        Assert.Equal(free, parts.Length);
        Assert.Equal(0, pool.FreeCount);
        for (int i = 0; i < free; i++)
        {
            var part = parts[i];
            if (i != 0) StartArmWeapon(part);
            Assert.Equal(i == 0 ? 0 : 4 - i, part.Variant);
            Assert.Equal(i == 0 ? 0xBB1A : 0xBB1E, pool.ReadRetainedWord(part.Index, 0x20));
            Assert.Equal(new Vector((32 + i * 16) / 256.0, (192 - i * 16) / 256.0), part.Origin - part.PixelOrigin);
            part.Kill();
        }
        Assert.Equal(free, pool.FreeCount);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(21)]
    [InlineData(81)]
    public void X3BusterReleaseWhileFullDoesNotLeaveAPhantomChargedShot(int heldFrames)
    {
        var player = PrepareNativeChargeHost();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        for (int i = 0; i < heldFrames; i++) TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(0, player.NativeBusterChargeState.Phase);
        Assert.False(player.shootingCharged);
        Assert.Equal(1, player.shots);
        Assert.Equal(0, Assert.Single(engine.Entities.OfType<NativeX3Buster>()).WeaponId);
        pool.Release(1000, Vector.NULL_VECTOR);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(1, pool.FreeCount);
        Assert.Single(engine.Entities.OfType<NativeX3Buster>());
    }
}
