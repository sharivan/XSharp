using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Exercise Die, OnDying and the actor's actual physics switch without
    // loading the room props or audio. The movie checks the full state and pose.
    private sealed class PenguinDefeatProbe : ChillPenguin
    {
        protected override void OnCreate()
        {
            SetupStateArray<ChillPenguinState>();
            RegisterState(ChillPenguinState.SHOOTING_ICE, -1);
            RegisterState(ChillPenguinState.DYING, -1);
        }

        protected override void OnDeath() { }
        protected override void PlayExplosionLoop() { }
        public void PhysicsStep() => DoPhysics();
        public void Visit() => OnThink();
    }

    private PenguinDefeatProbe PreparePenguinDefeat(bool strict)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareVictorySound();
        Set("soundChannels", Enumerable.Repeat(engine.GetSoundChannelByIndex(3), 6).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Chill Penguin Breath", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Chill Penguin Breath"] = 0 });
        var type = typeof(PenguinDefeatProbe);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<PenguinDefeatProbe>().Target;
        boss.Alive = boss.Visible = boss.NoClip = true;
        boss.LockPlayerOnDefeat = false;
        boss.State = ChillPenguinState.SHOOTING_ICE;
        boss.Origin = (157.0625, 172.20703125);
        return boss;
    }

    // X1 Rev 1, Penguin Fight, $0E68 + $1A/$1C. The lethal hit at 2172
    // leaves $0080/$FDE1 in the slot even after +$0E bit 7 clears at 2546.
    [Theory]
    [InlineData(true, 128, 543)]
    [InlineData(true, -423, -640)]
    [InlineData(false, 128, 543)]
    public void PenguinDefeatOnlyRetainsMotionRegistersForStrictX1(bool strict, int vx, int vy)
    {
        var boss = PreparePenguinDefeat(strict);
        var start = boss.Origin;
        var entry = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
        boss.Velocity = entry;
        boss.Die();
        Assert.Equal(ChillPenguinState.DYING, boss.State);
        Assert.Equal(strict ? entry : Vector.NULL_VECTOR, boss.Velocity);
        if (!strict)
            return;

        boss.AdvanceX1DefeatBody(holding: true);
        Assert.True(boss.Visible);
        boss.Explode();
        var counter = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        foreach (int tick in new[] { 0, 312, 313, 314, 442 })
        {
            counter.SetValue(boss, tick);
            boss.AdvanceX1DefeatBody(holding: false);
            boss.PhysicsStep();
            Assert.Equal(tick < 313, boss.Visible);
            Assert.Equal(start, boss.Origin);
            Assert.Equal(entry, boss.Velocity);
            Assert.False(boss.MarkedToRemove);
        }
    }

    [Fact]
    public void PenguinRetiresOnTheAwardVisitAfterTheHiddenWait()
    {
        var boss = PreparePenguinDefeat(true);
        int awards = 0;
        boss.BossDefeatedEvent += (_, _) => awards++;
        boss.Die();
        boss.Explode();
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, 442);
        boss.Visit();
        Assert.False(boss.Visible || boss.MarkedToRemove);
        Assert.Equal(0, awards);
        boss.Visit();
        Assert.True(boss.MarkedToRemove);
        Assert.Equal(1, awards);
    }
}
