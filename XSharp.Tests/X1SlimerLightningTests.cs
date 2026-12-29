using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class BoltTarget : Player
    {
        public int Incoming { get; set; }
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Incoming += damage.Floor();
            return false;
        }
    }

    [Theory]
    [InlineData(0, 76, 0, false)]
    [InlineData(-11, 76, 0, true)]
    [InlineData(-10, 76, 4, true)]
    [InlineData(-9, 76, 4, true)]
    [InlineData(10, 76, 4, true)]
    [InlineData(11, 76, 0, true)]
    [InlineData(0, 77, 4, true)]
    [InlineData(0, 78, 0, true)]
    public void X1SlimerLightningThirdDescriptorIncludesTheStandingEdges(int dx, int dy, int damage, bool visible)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var parent = SpawnSlimerBody((3116, 832));
        var player = engine.Entities.Create<BoltTarget>(new
        {
            Origin = new Vector(3116 + dx, 867 + dy),
            CheckTouchingEntities = false
        }).Target;
        player.Alive = true;
        player.Health = 16;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Assert.True(SlimerProjectile.Emit(parent, -1, false));
        var shot = Assert.Single(engine.Entities.OfType<SlimerProjectile>());
        FinishSpawn(shot);
        TickRecoveryActor(shot);
        TickRecoveryActor(shot);
        Assert.Equal(0, player.Incoming);
        shot.Visible = visible;
        TickRecoveryActor(shot);
        Assert.Equal(damage, player.Incoming);
    }

    [Fact]
    public void X1SlimerLightningKeepsItsThirdSlotUntilTheFourthContactPass()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var parent = SpawnSlimerBody((3168, 832));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var bolts = new List<(SlimerProjectile Shot, int Start, int X)>();
        var mask = typeof(SlimerProjectile).GetField("mask", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int t = 925; t <= 1101; t++)
        {
            foreach (var (shot, start, x) in bolts)
            {
                int age = t - start;
                if (age > 34) continue;
                if (age == 1) FinishSpawn(shot);
                TickRecoveryActor(shot);
                Assert.Equal(age == 34, shot.MarkedToRemove);
                if (age == 34) continue;
                int flags = age <= 9 ? (age - 1) * 4 : 64;
                Assert.Equal(flags, Convert.ToInt32(mask.GetValue(shot)));
                Assert.Equal(new Vector(x, 867), shot.Origin.RoundToFloor());
                Assert.Equal(age >= 10, (bool)typeof(SlimerProjectile).GetField("dissipating", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(shot)!);
            }
            if (t == 1006)
                for (int i = 3; i >= 0; i--)
                    Assert.True(SlimerProjectile.Emit(parent, i, false));
            int origin = t switch { 925 => 3168, 987 => 3136, 1036 => 3117, 1067 => 3116, _ => 0 };
            if (origin == 0) continue;
            parent.Origin = (origin, 832);
            Assert.True(SlimerProjectile.Emit(parent, -1, false));
            var projectile = Assert.Single(engine.Entities.OfType<SlimerProjectile>(), s => s.Spawning && !s.Goo);
            Assert.True(pool.TryGetOwnedSlot(projectile.Index, out var slot));
            Assert.Equal(t == 1067 ? 0x1568 : 0x1428, slot.Address);
            bolts.Add((projectile, t, origin));
        }
    }
}
