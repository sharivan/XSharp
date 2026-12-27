using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WheelGatorBarrierTakesOnlyLiveFistOverlapsFromTheMountedRabbit(bool full)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        if (full)
            for (int i = 0; i < 9; i++) Assert.True(weapons.TryAllocate(700 + i, out _));

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", flags)!.GetValue(engine)!;
        var type = typeof(WheelGatorBarrier);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Camera.SetOrigin(armor.Origin, false);
        var barrier = engine.Entities.Create<WheelGatorBarrier>(new
        {
            Origin = armor.Origin + (58, 0)
        }).Target;
        barrier.Spawn();
        barrier.CreateResources();
        barrier.NotifySpawn();
        barrier.PostSpawn();
        Assert.True(enemies.TryReserveCameraActorUntilDeath(barrier, out _));
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int contacts = 0;
        for (int visit = 0; visit < 60 && barrier.Phase == BarrierPhase.Intact; visit++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            barrier.PreThink();
            barrier.DoFrame();
            barrier.PostThink();
            var input = visit % 20 == 0 ? Keys.SHOT : Keys.NONE;
            armor.ReadRiderInput(player, input, input);
            AdvanceRabbit(armor);
            if (armor.PunchActive)
            {
                Assert.Equal(0x19, armor.NativeWeaponIndex);
                contacts++;
            }
            Assert.Equal(32 - contacts, barrier.Health.Floor());
        }
        Assert.Equal(full ? 0 : 32, contacts);
        Assert.Equal(full ? BarrierPhase.Intact : BarrierPhase.Columns, barrier.Phase);
        Assert.Same(player, armor.Rider);
    }
}
