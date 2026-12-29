using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void VisitChainReceiver(X2StrikeChainWeapon hook, Enemy target, HashSet<Enemy> touching)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var type = typeof(X2StrikeChainWeapon);
        if (target.Alive && !target.MarkedToRemove &&
            (bool)type.GetMethod("CheckTouching", flags)!.Invoke(hook, [target])!)
            type.GetMethod(touching.Add(target) ? "OnStartTouch" : "OnTouching", flags)!.Invoke(hook, [target]);
        else
            touching.Remove(target);
    }

    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(false, false, true, true)]
    [InlineData(false, true, false, true)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    [InlineData(true, true, true, true)]
    public void ChainCanReachTheNextSwimmerAfterALethalHitBeforeItsSingleDebit(
        bool charged, bool reverse, bool right, bool limited)
    {
        var (index, x, y, x2, y2) = reverse ? (65, 1342, 1824, 1188, 1818) : (62, 1188, 1818, 1342, 1824);
        var first = PrepareChainTarget(typeof(JellySeeker), 3, index, x, y, 1265 - x, 1828 - y, 1, limited);
        engine.Camera.SetOrigin((1264, 1818), false);
        engine.RNG.UpdateSeed(1);
        var second = ContentEnemyRegistration.Create(engine, JellySeeker.Data, 0, (x2, y2));
        second.Spawn();
        second.CreateResources();
        CompleteSpawns();

        var player = engine.Player;
        for (int n = 2; n <= 121; n++)
        {
            player.Origin = (1265 + (right ? -2 : 2) * System.Math.Max(0, n - 106), 1828);
            TickRecoveryActor(first);
            TickRecoveryActor(second);
        }
        Assert.Equal(4, first.Health.Floor());
        Assert.Equal(4, second.Health.Floor());
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var hook = new X2StrikeChainWeapon { Alive = true, Charged = charged, Direction = player.Direction };
        var input = new HookApproach(hook, player, right);
        hook.Control.Begin(player.Origin + input.Player.GunOffset, right, charged);
        var touching = new HashSet<Enemy>();
        int total = 0;
        for (int age = 0; age < 10; age++)
        {
            hook.Damage = hook.Control.CanDamage ? hook.BaseDamage : 0;
            hook.Origin = hook.Control.Origin;
            if (first.Alive && !first.MarkedToRemove) TickRecoveryActor(first);
            VisitChainReceiver(hook, first, touching);
            if (age == (charged ? 3 : 0))
            {
                Assert.Equal(0, first.Health.Floor());
                Assert.Equal(6, hook.Control.Snapshot.Routine);
                Assert.False(hook.CanHit(first));
            }
            if (second.Alive && !second.MarkedToRemove) TickRecoveryActor(second);
            VisitChainReceiver(hook, second, touching);
            Assert.Equal(charged ? System.Math.Max(0, 3 - age) : 0, first.Health.Floor());
            Assert.Equal(charged ? System.Math.Clamp(6 - age, 0, 4) : 0, second.Health.Floor());
            if (age == 0 || charged && age == 3) Assert.Equal(charged ? 8 : 6, hook.Control.Snapshot.Routine);
            hook.Control.Step(input);
            int cost = charged ? age < 7 ? 16 : 0 : age == 0 ? 128 : 0;
            Assert.Equal(cost, hook.Control.EnergyDebit);
            total += hook.Control.EnergyDebit;
            Assert.Equal(charged && age >= 6 ? 1 : 0, input.Drops);
        }
        Assert.Equal(charged ? 112 : 128, total);
    }
}
