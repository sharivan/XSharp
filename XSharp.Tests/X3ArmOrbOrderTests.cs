using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3ArmOrbitersFollowTheMovingListsAndResolveTiesByWeaponSlot()
    {
        var (core, children, _) = StartOrbVolley("X3", 40);
        Assert.Equal((byte)12, core.ReleasedQueue);
        Assert.Equal(-1, core.GetSpawnPriority([core.PlayerOwner]));
        Assert.Equal(new byte[] { 3, 2, 1 }, children.Select(c => c.Variant));
        var pool = engine.X3WeaponPool().Pool;
        int Address(X3ArmOrbWeapon orb)
        {
            Assert.True(pool.TryGetOwnedSlot(orb.Index, out var slot));
            return slot.Address;
        }
        Assert.Equal(new[] { 0x1118, 0x1158, 0x1198 }, children.Select(Address));
        Assert.Equal(new byte?[] { 6, 2, 2 }, children.Select(c => c.ReleasedQueue));

        static void Step(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        Step(core);
        var selectors = new HashSet<(byte Variant, byte Selector)>();
        for (int visit = 0; visit < 24; visit++)
        {
            foreach (var orb in children)
            {
                byte selector = orb.OriginalState.RenderClass;
                Assert.Equal(selector, orb.ReleasedQueue);
                selectors.Add((orb.Variant, selector));
                Assert.Equal(selector == 2 ? -1 : 0, orb.GetSpawnPriority([core.PlayerOwner]));
                foreach (var peer in children.Where(other => other != orb && other.ReleasedQueue == selector))
                    Assert.Equal(Address(orb) < Address(peer) ? -1 : 0, orb.GetSpawnPriority([peer]));
            }
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            Step(core);
            foreach (var child in children) Step(child);
        }
        foreach (byte variant in new byte[] { 1, 2, 3 })
        {
            Assert.Contains((variant, (byte)2), selectors);
            Assert.Contains((variant, (byte)6), selectors);
        }
    }

    [Fact]
    public void ImportedArmOrbitersPreserveTheHostsObjectOrder()
    {
        var (core, children, _) = StartOrbVolley("X2", 40);
        Assert.Null(core.ReleasedQueue);
        Assert.All(children, c => Assert.Null(c.ReleasedQueue));
    }
}
