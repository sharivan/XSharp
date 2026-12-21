using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HeadGunner SpawnHeadGunner(bool right, bool cleared = true)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new XSharp.Engine.Games.DemoGameManager("gunner", new("test", () => new MemoryStream())));
        engine.RegisterSpecialWeapon(new("parasitic_bomb", "Bomb", 28, 1) { SourceGame = OriginalGame.X3 }, _ => false);
        if (cleared) Assert.True(engine.TryUnlockWeapon("parasitic_bomb"));
        var shot = typeof(HeadGunnerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
        Prepare(typeof(HeadGunner));
        Target().Origin = new Vector(right ? 150 : 50, 100);
        return (HeadGunner) Spawn(typeof(HeadGunner));
    }

    private static void StepHeadGunner(ContentEnemy entity, int count)
    {
        for (int i = 0; i < count; i++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Theory]
    [InlineData(false, 18, 6)]
    [InlineData(true, 12, 4)]
    public void HeadGunnerUsesBlastHornetProgressAtSpawn(bool cleared, int health, int contact)
    {
        var gunner = SpawnHeadGunner(false, cleared);
        Assert.Equal(health, gunner.Health.Floor());
        Assert.Equal(contact, gunner.ContactDamage.Floor());
        Assert.False(gunner.IsCustom);
        CheckGunnerRegions(gunner, !cleared);
    }

    [Fact]
    public void HeadGunnerBeforeHornetUsesReinforcedCycleWithItsOwnSheet()
    {
        var gunner = SpawnHeadGunner(true, cleared: false);
        StepHeadGunner(gunner, 48);
        Assert.Equal(3, gunner.AnimationSelector);
        Assert.Equal(64, gunner.AttackTicks);
        StepHeadGunner(gunner, 12);
        var first = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.Same(HeadGunner.Data, first.Definition);
        Assert.True(first.Reinforced);
        Assert.Equal(FixedSingle.FromSubpixels(0x370), first.LaunchVelocity.X);
        StepHeadGunner(gunner, 52);
        Assert.Equal(5, gunner.AnimationSelector);
        Assert.Equal(144, gunner.AttackTicks);
        StepHeadGunner(gunner, 144);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), shot => shot.IsBallistic);
    }

    private static void CheckGunnerRegions(HeadGunnerBase gunner, bool reinforced)
    {
        Assert.Equal(2, gunner.HitboxPartCount);
        int sign = gunner.Direction == Direction.RIGHT ? -1 : 1;
        var upper = gunner.GetHitboxPart(0);
        var lower = gunner.GetHitboxPart(1);
        Assert.Equal(gunner.Origin + (reinforced ? (sign * -3, -6) : (0, -10)), upper.Center);
        Assert.Equal(reinforced ? 24 : 32, upper.Width.Floor());
        Assert.Equal(reinforced ? 16 : 22, upper.Height.Floor());
        Assert.Equal(gunner.Origin + (sign * -4, 12), lower.Center);
        Assert.Equal(38, lower.Width.Floor());
        Assert.Equal(24, lower.Height.Floor());
        Assert.Equal((upper | lower).LeftTop, gunner.Hitbox.LeftTop);
        Assert.Equal((upper | lower).RightBottom, gunner.Hitbox.RightBottom);
        var corner = new Box(gunner.Origin + (-21 * sign, -10), 2, 2);
        Assert.True(gunner.Hitbox.IsOverlaping(corner));
        Assert.False(gunner.IntersectsHitbox(corner));
    }

    [Fact]
    public void HeadGunnerMirrorsBothRegionsAndCustomerKeepsReinforcedShape()
    {
        CheckGunnerRegions(SpawnHeadGunner(true, cleared: false), true);
        CheckGunnerRegions(SpawnCustomGunner(), true);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeadGunnerUsesBothMuzzlesOncePerMarkerAndHoldsItsPosition(bool right)
    {
        int side = right ? 1 : -1;
        var body = SpawnHeadGunner(right);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        Assert.False(body.UsesGenericController);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, body.Direction);
        Assert.Equal(new Vector(100, 92), body.Origin);
        Assert.Equal(1, body.AnimationSelector);
        StepHeadGunner(body, 47);
        Assert.Equal(1, body.AttackTicks);
        Assert.Equal(0, body.AnimationSelector);
        StepHeadGunner(body, 1);
        Assert.Equal(48, body.AttackTicks);
        Assert.Equal(2, body.AnimationSelector);
        Assert.Equal(3, body.AnimationTicks);
        StepHeadGunner(body, 11);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 1);
        var first = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.Equal(new Vector(100 + 12 * side, 84), first.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(side * 0x270), 0), first.LaunchVelocity);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        StepHeadGunner(body, 4);
        Assert.Equal(0, body.AnimationSelector);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 32);
        Assert.Equal(4, body.AnimationSelector);
        Assert.Equal(96, body.AttackTicks);
        StepHeadGunner(body, 11);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 1);
        var second = Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), s => s != first);
        Assert.Equal(new Vector(100 + 15 * side, 88), second.Origin);
        Assert.Equal(new byte[] { 0x13, 0x13 }, sounds.Select(s => s.Command));
        Assert.Equal(new Vector(100, 92), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void HeadGunnerPausesCountdownBehindItsBackButFinishesCommittedAttack()
    {
        var body = SpawnHeadGunner(true);
        engine.Player.Origin = (101, 80);
        StepHeadGunner(body, 47);
        engine.Player.Origin = (100, 80);
        StepHeadGunner(body, 2);
        Assert.Equal(1, body.AttackTicks);
        engine.Player.Origin = (101, 80);
        StepHeadGunner(body, 1);
        engine.Player.Origin = (99, 80);
        StepHeadGunner(body, 12);
        Assert.Equal(48, body.AttackTicks);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 4);
        Assert.Equal(0, body.AnimationSelector);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
    }

    [Fact]
    public void HeadGunnerHorizontalShotMovesBeforeAnimationAndExpiresOnUpdate48()
    {
        var body = SpawnHeadGunner(true);
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        // Isolate the 48-update projectile clock from the test camera's culling.
        shot.KillOnOffscreen = false;
        Assert.Equal(19, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(1, shot.Health.Floor());
        Assert.Equal(1, shot.ContactDamage.Floor());
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(112 + FixedSingle.FromSubpixels(0x270), 84), shot.Origin);
        Assert.Equal(19, shot.CurrentAnimation.CurrentFrame);
        StepHeadGunner(shot, 1);
        Assert.Equal(20, shot.CurrentAnimation.CurrentFrame);
        StepHeadGunner(shot, 45);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(47, shot.FlightTicks);
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, HeadGunnerFacing.Player)]
    [InlineData(1, HeadGunnerFacing.Right)]
    [InlineData(2, HeadGunnerFacing.Left)]
    [InlineData(127, HeadGunnerFacing.Left)]
    public void HeadGunnerDecodesFacingAtPlacement(int placement, HeadGunnerFacing expected)
    {
        Prepare(typeof(HeadGunner));
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x18, engine, (ushort) placement, (100, 100), out var actor));
        var body = Assert.IsType<HeadGunner>(actor);
        Assert.Equal(expected, body.InitialFacing);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(new Vector(100, 100), body.Origin);
    }

    [Fact]
    public void HeadGunnerCustomSteeringStartsAfterTenMovesAndCannotReverse()
    {
        Prepare(typeof(HeadGunnerCustomer));
        var type = typeof(HeadGunnerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        var body = (HeadGunnerCustomer) Spawn(typeof(HeadGunnerCustomer));
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.IsCustom);
        Assert.False(shot.IsBallistic);
        var vx = FixedSingle.FromSubpixels(0x370);
        StepHeadGunner(shot, 9);
        Assert.Equal(new Vector(vx, 0), shot.Velocity);
        player.Origin = (166, 64); // After the tenth move the shot occupies (146, 84).
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-361)), shot.Velocity);
        player.Origin = (170, 103);
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-361)), shot.Velocity);
    }

    [Fact]
    public void GunnerReservesTheLastX3SlotAndReturnsItAfterTheWallImpact()
    {
        Floor();
        var gunner = SpawnHeadGunner(true);
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        byte[] ram = new byte[8192];
        for (int i = 0; i < 7; i++) ram[0x1318 + 64 * i] = 1;
        ram[0x14D8 + 4] = 117;
        ram[0x14D8 + 7] = 41;
        pool.ImportInitialState(ram);
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        StepHeadGunner(gunner, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
        Assert.Equal(0x14D8, slot.Address);
        Assert.False(pool.HasFree);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        StepHeadGunner(shot, 1);
        Assert.Equal(slot.ApplyFractions((112, 84)), shot.Origin);
        Assert.Equal(0, shot.FlightTicks);
        StepHeadGunner(shot, 3);
        Assert.Equal(119, shot.Origin.X.Floor());
        Assert.True(shot.Visible);
        StepHeadGunner(shot, 1);
        Assert.False(shot.Visible);
        Assert.False(shot.CheckTouchingEntities);
        Assert.False(pool.HasFree);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(119, 53),
            FixedSingle.FromPixelsAndSubPixels(84, 41)), shot.Origin);
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.True(pool.TryAllocate(500, out var next));
        Assert.Equal(0x14D8, next.Address);
        Assert.Equal(53, next.FractionX);
        Assert.Equal(41, next.FractionY);
    }

    [Fact]
    public void HeadGunnerShotExpiresAtLeadingEdgeOnSolidTerrain()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        var body = SpawnHeadGunner(true);
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        StepHeadGunner(shot, 3);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(119, shot.Origin.X.Floor());
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }
}
