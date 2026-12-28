using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class CrystalFloor : IX2CrystalHunterTerrain
    {
        public X2CrystalContact Probe(Vector origin) => new(origin, 4);
    }

    private static void VisitClimbable(Entity actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private (Probe Player, X2CrystalHunterWeapon Block) SettledCrystal()
    {
        var player = PrepareX2Departure(BaseEngine.CrystalHunterWeaponId);
        player.Fall();
        player.ClearFloorContact();
        player.Velocity = (0, 1);
        var block = FireX2DepartureAttack<X2CrystalHunterWeapon>(player, false);
        var control = (X2CrystalHunterControl)typeof(X2CrystalHunterWeapon)
            .GetField("control", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(block)!;
        control.Capture((128, 112));
        var floor = new CrystalFloor();
        for (int i = 0; i < 50 && control.Phase == CrystalHunterPhase.Capture; i++)
            control.Step(floor, 0, 0);
        Assert.Equal(CrystalHunterPhase.Settled, control.Phase);
        VisitClimbable(block);
        return (player, block);
    }

    [Theory]
    [InlineData(-23, 0, Direction.NONE, Direction.NONE)]
    [InlineData(-22, 0, Direction.RIGHT, Direction.RIGHT)]
    [InlineData(22, 0, Direction.LEFT, Direction.LEFT)]
    [InlineData(23, 0, Direction.NONE, Direction.NONE)]
    [InlineData(-20, -34, Direction.DOWN, Direction.RIGHT)]
    [InlineData(20, -33, Direction.DOWN, Direction.LEFT)]
    [InlineData(0, 36, Direction.UP, Direction.NONE)]
    [InlineData(0, 0, Direction.RIGHT, Direction.RIGHT)]
    public void X2FrozenBlockRechecksWallContactAfterPush(int dx, int dy, Direction blocking, Direction wall)
    {
        var (player, block) = SettledCrystal();
        player.Origin = block.Origin.RoundToFloor() + new Vector(dx + 0.75, dy + 0.25);
        VisitClimbable(block);
        Assert.Equal(new PlayerSolidContact(blocking, wall), block.GetPlayerSolidContact(player));
        player.RefreshSolidContacts();
        Assert.Equal(wall, player.GetWallJumpDir());
        Assert.Equal(new Vector(0.75, 0.25), player.Origin - player.Origin.RoundToFloor());
        if (blocking == Direction.DOWN) Assert.True(player.Landed);
        block.Kill();
        player.RefreshSolidContacts();
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());
    }

    [Theory]
    [InlineData(-22, Keys.RIGHT)]
    [InlineData(22, Keys.LEFT)]
    public void X2FrozenBlockAllowsAnImmediateKick(int dx, Keys toward)
    {
        var (player, block) = SettledCrystal();
        player.Origin = block.Origin.RoundToFloor() + (dx, 0);
        VisitClimbable(block);
        player.Tick(toward | Keys.JUMP);
        Assert.True(player.WallJumping);
        for (int i = 0; i < 8; i++) player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Assert.True(dx < 0 ? player.Velocity.X < 0 : player.Velocity.X > 0);
    }

    [Theory]
    [InlineData(-22, Keys.RIGHT, Direction.RIGHT)]
    [InlineData(22, Keys.LEFT, Direction.LEFT)]
    public void X2PillarAllowsClimbingAfterSideContactWithoutGivingAFreeKick(int dx, Keys toward, Direction wall)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        var player = SolidPlayer("x2");
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(BaseEngine).GetField("player", hidden)!.SetValue(engine, (EntityReference<Player>)player);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", hidden)!.GetValue(engine)!;
        actions[typeof(X2StagPillar).AssemblyQualifiedName!] = new(typeof(X2StagPillar)) { Called = true };
        var pillar = engine.Entities.Create<X2StagPillar>(new { Origin = new Vector(256 - dx, 168) }).Target;
        pillar.Spawn();
        pillar.NotifySpawn();
        pillar.PostSpawn();
        VisitClimbable(pillar);
        VisitClimbable(pillar);
        Assert.Equal(new PlayerSolidContact(wall), pillar.GetPlayerSolidContact(player));
        player.RefreshSolidContacts();
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());
        player.Tick(toward);
        Assert.True(player.WallSliding);
        VisitClimbable(pillar);
        player.Tick(toward);
        Assert.True(player.WallSliding);
        VisitClimbable(pillar);
        player.Tick(toward | Keys.JUMP);
        Assert.True(player.WallJumping);
        for (int i = 0; i < 8; i++) player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Assert.True(dx < 0 ? player.Velocity.X < 0 : player.Velocity.X > 0);
    }
}
