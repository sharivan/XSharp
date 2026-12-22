using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using ProbeShot = XSharp.Tests.LadderGapPhysicsTests.WeaponPolicyProbeShot;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WalkBlaster SpawnWalkBlaster(int playerX = 150, bool support = true)
    {
        Floor();
        for (int x = 0; x < (support ? 320 : 128); x += 16)
            engine.World.ForegroundLayout.AddMap((x, 112), CollisionData.SOLID);
        Target().Origin = (playerX, 100);
        Prepare(typeof(WalkBlaster));
        var body = (WalkBlaster) Spawn(typeof(WalkBlaster));
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickWalkBlaster(Entity entity, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Theory]
    [InlineData(50, -1)]
    [InlineData(150, 1)]
    public void WalkBlasterSwitchesReceiversAtCrouchAndStandAndRequestsBothPuffs(int playerX, int side)
    {
        var body = SpawnWalkBlaster(playerX);
        Assert.Equal(body.Origin + (4 * side, 5), body.Hitbox.Center);
        Assert.Equal(42, body.Hitbox.Width.Floor());
        Assert.Equal(38, body.Hitbox.Height.Floor());
        Assert.Equal((FixedSingle)9, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 3, true), 1));
        Assert.Equal((FixedSingle)0, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 12, true), 1));
        TickWalkBlaster(body, 146);
        Assert.Equal(38, body.Hitbox.Height.Floor());
        TickWalkBlaster(body);
        Assert.Equal(body.Origin + (-16 * side, 18), body.Hitbox.Center);
        Assert.Equal(56, body.Hitbox.Width.Floor());
        Assert.Equal(14, body.Hitbox.Height.Floor());
        TickWalkBlaster(body, 27);
        Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        TickWalkBlaster(body);
        var smoke = engine.Entities.OfType<X3MovementTrail>().OrderBy(e => e.Index).ToArray();
        Assert.Equal(2, smoke.Length);
        Assert.Equal(body.Origin + (-23 * side, 22), smoke[0].Origin);
        Assert.Equal(body.Origin + (-39 * side, 22), smoke[1].Origin);
        // 12 recoil + 16 hold + 1 decision + 29 rise ticks until $07:E867.
        TickWalkBlaster(body, 57);
        Assert.Equal(19, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(14, body.Hitbox.Height.Floor());
        TickWalkBlaster(body);
        Assert.Equal(38, body.Hitbox.Height.Floor());
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void WalkBlasterLeavesBeforeFiringAndRetiresWithoutAnyDefeatEffects()
    {
        var body = SpawnWalkBlaster();
        body.KillOnOffscreen = true;
        engine.Camera.SetOrigin((128, 112), false);
        TickWalkBlaster(body, 145);
        ushort seed = engine.RNG.Value;
        engine.Camera.SetOrigin((body.Origin.X + 161, 112), false);
        TickWalkBlaster(body);
        Assert.False(body.Visible);
        Assert.False(body.CheckTouchingEntities);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 2)]
    public void WalkBlasterUsesIndependentPoolsAndDoesNotRetryFailedRequests(int available, int puffs)
    {
        var body = SpawnWalkBlaster();
        var pool = EnableX3ProjectileSlots(available);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - puffs; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        TickWalkBlaster(body, 187);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(available, engine.Entities.OfType<EnemyShot>().Count());
        Assert.Equal(puffs, engine.Entities.OfType<X3MovementTrail>().Count());
        Assert.Equal(available, cues.Count);
        if (available > 0) Assert.Equal(0x29, cues[0]);
        Assert.Equal(25, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void WalkBlasterShotUsesNativeContactAndBlinkWindowsAndSurvivesItsOwner()
    {
        var body = SpawnWalkBlaster();
        var pool = EnableX3ProjectileSlots(1);
        engine.Camera.SetOrigin((300, 112), false);
        TickWalkBlaster(body, 146);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        var muzzle = body.Origin + (32.25, -2.25);
        Assert.Equal(muzzle, shot.Origin);
        CompleteSpawns();
        body.Kill();
        TickWalkBlaster(shot);
        Assert.Equal(muzzle, shot.Origin);
        Assert.False(shot.Visible);
        Assert.Equal(18, shot.Hitbox.Width.Floor());
        Assert.Equal(8, shot.Hitbox.Height.Floor());
        for (int i = 1; i <= 96; i++)
        {
            TickWalkBlaster(shot);
            Assert.Equal(muzzle + (3 * i, 0), shot.Origin);
            Assert.Equal(i <= 64 || i is 68 or 72 or 76 or 80 or 88, shot.Visible);
            Assert.Equal(i < 64 ? 1 : 0, shot.ContactDamage.Floor());
            Assert.Equal(i == 96, shot.MarkedToRemove);
            Assert.Equal(i == 96 ? 1 : 0, pool.FreeCount);
            if (i < 96) Assert.Equal((i / 2 & 1) * 6, shot.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void WalkBlasterShotLeavesTheDrawWindowBeforeContactAndReleasesOnNextDispatch()
    {
        var body = SpawnWalkBlaster();
        var pool = EnableX3ProjectileSlots(1);
        engine.Camera.SetOrigin((128, 112), false);
        TickWalkBlaster(body, 146);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        CompleteSpawns();
        TickWalkBlaster(shot);
        shot.Origin = (282, 87);
        TickWalkBlaster(shot);
        Assert.True(shot.Visible);
        TickWalkBlaster(shot);
        Assert.Equal(new Vector(288, 87), shot.Origin);
        Assert.False(shot.Visible);
        Assert.False(shot.CheckTouchingEntities);
        Assert.Equal(0, pool.FreeCount);
        TickWalkBlaster(shot);
        Assert.Equal(1, pool.FreeCount);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(new Vector(288, 87), shot.Origin);
    }

    [Theory]
    [InlineData(0, 1035, 189, null)]
    [InlineData(0, 1036, 190, typeof(SmallHealthRecover))]
    [InlineData(0, 523, 231, typeof(SmallHealthRecover))]
    [InlineData(0, 524, 232, typeof(BigHealthRecover))]
    [InlineData(0, 424, 255, typeof(BigHealthRecover))]
    [InlineData(13, 275, 127, typeof(SmallHealthRecover))]
    [InlineData(7, 276, 128, typeof(BigAmmoRecover))]
    public void WalkBlasterDropsAfterItsFourFragments(byte column, ushort seed, byte roll, Type expected)
    {
        var body = SpawnWalkBlaster();
        EnableX3ProjectileSlots();
        PrepareEnemyExplosion();
        if (expected != null) PrepareDropSheet(expected);
        body.Health = 1;
        engine.RNG.UpdateSeed(seed);
        var attacker = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
        attacker.Hurt(body, 1);
        Assert.False(body.MarkedToRemove);
        TickWalkBlaster(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(4, pieces.Length);
        for (int i = 0; i < 4; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(31 + i, pieces[i].CurrentAnimation.CurrentFrame);
        }
        var drops = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(drops);
        else Assert.IsType(expected, Assert.Single(drops));
    }

    [Fact]
    public void X3WalkBlasterStepsOncePerFlagAndReversesGaitAtUnsupportedEdge()
    {
        var body = SpawnWalkBlaster(support: false);
        Assert.False(body.UsesGenericController);
        Assert.Equal(new Vector(100, 90), body.Origin);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body);
        Assert.Equal(18, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 11);
        Assert.Equal(new Vector(100, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(15, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(99, 90), body.Origin);
        Assert.Equal(Direction.RIGHT, body.Direction);
        TickWalkBlaster(body, 3);
        Assert.Equal(new Vector(99, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(new Vector(97, 90), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Theory]
    [InlineData(150, 1)]
    [InlineData(50, -1)]
    public void X3WalkBlasterSeventhEndTickBeginsTwoHeightSalvo(int playerX, int facing)
    {
        var body = SpawnWalkBlaster(playerX);
        TickWalkBlaster(body, 109);
        Assert.Equal(18, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100 + facing * 24, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 35);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        var upper = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(body.Origin + (32 * facing, -3), upper.Origin);
        Assert.Equal(new Vector(3 * facing, 0), upper.LaunchVelocity);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 40);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        var lower = Assert.Single(engine.Entities.OfType<EnemyShot>(), shot => shot != upper);
        Assert.Equal(body.Origin + (4 * facing, 16), lower.Origin);
        Assert.Equal(new Vector(3 * facing, 0), lower.LaunchVelocity);
        Assert.Equal(25, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 69);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
    }

    [Theory]
    [InlineData(211, true)]
    [InlineData(212, false)]
    public void X3WalkBlasterReactsOnlyToRisingNearbyShotCount(int playerX, bool reacts)
    {
        var body = SpawnWalkBlaster(playerX);
        var type = typeof(ProbeShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var probe = engine.Entities.Create<ProbeShot>().Target;
        probe.Prepare(engine.Player);
        TickWalkBlaster(body);
        Assert.Equal(reacts ? 0 : 17, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(reacts ? 14 : 38, body.Hitbox.Height.Floor());
        engine.Player.Origin = (150, 100);
        TickWalkBlaster(body, 39);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        if (!reacts)
        {
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Equal(15, body.CurrentAnimation.CurrentFrame);
            return;
        }
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(body.Origin + (4, 16), shot.Origin);
        TickWalkBlaster(body, 28);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
        Assert.Equal(2, engine.Entities.OfType<X3MovementTrail>().Count());
        probe.Kill();
        TickWalkBlaster(body, 29);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
    }

    [Fact]
    public void X3WalkBlasterShotHasTwoTickFramesAndFiniteIndependentFlight()
    {
        var body = SpawnWalkBlaster();
        TickWalkBlaster(body, 146);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        shot.CheckTouchingEntities = false;
        body.Kill();
        Vector start = shot.Origin;
        Assert.Equal((FixedSingle) 1, shot.ContactDamage);
        TickWalkBlaster(shot);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        TickWalkBlaster(shot);
        Assert.Equal((FixedSingle) 14, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal(start + (6, 0), shot.Origin);
        TickWalkBlaster(shot, 62);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal((FixedSingle) 0, shot.ContactDamage);
        TickWalkBlaster(shot, 31);
        Assert.False(shot.MarkedToRemove);
        TickWalkBlaster(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void X3WalkBlasterQueuesLethalDamageBeforeTheNextShot()
    {
        var body = SpawnWalkBlaster();
        PrepareEnemyExplosion();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        TickWalkBlaster(body, 145);
        engine.Player.Hurt(body, body.Health);
        Assert.Equal((FixedSingle) 0, body.Health);
        Assert.Equal((FixedSingle) 0, body.ContactDamage);
        Assert.False(body.MarkedToRemove);
        TickWalkBlaster(body);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
