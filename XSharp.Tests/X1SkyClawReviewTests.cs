using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Blast = XSharp.Enemies.X1.SkyClawBlast;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 1, 3)]
    [InlineData(1, 1, 3)]
    [InlineData(14, 14, 3)]
    [InlineData(15, 15, 0)]
    public void SkyClawBlastChecksContactBeforeAnimationAdvances(int entry, int last, int damage)
    {
        PrepareSkyClawEffects();
        PrepareEnemyExplosion();
        var blast = (Blast) Spawn(typeof(Blast));
        blast.KillOnOffscreen = false;

        var type = typeof(PunchProbePlayer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<PunchProbePlayer>().Target;
        player.Alive = true;
        player.Health = 32;
        player.CheckTouchingEntities = true;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));

        int entries = 0;
        blast.StartTouchEvent += (_, other) => { if (other == player) entries++; };
        for (int i = 0; i <= last; i++)
        {
            if (i > 0)
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            if (i == entry)
            {
                player.Origin = blast.Origin;
                player.UpdatePartition(true);
            }

            blast.PreThink();
            Assert.Equal(i is >= 1 and <= 14 ? 3 : 0, (int) blast.ContactDamage);
            blast.DoFrame();
            blast.PostThink();

            if (i == 13)
            {
                Assert.Equal(3, blast.OriginalControl.Animation.Frame);
                Assert.Equal(1, blast.OriginalControl.Animation.Remaining);
            }
            if (i == 14)
            {
                Assert.Equal(4, blast.OriginalControl.Animation.Frame);
                Assert.Equal(6, blast.OriginalControl.Animation.Remaining);
                Assert.False(blast.OriginalControl.Damaging);
            }
        }
        Assert.Equal(1, entries);
        Assert.Equal(32 - damage, player.Health.Floor());
        Assert.Equal(new Vector(100, 100), blast.Origin);
        Assert.Equal(Vector.NULL_VECTOR, blast.Velocity);
    }
}
