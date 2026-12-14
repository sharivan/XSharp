using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Engine.Players.GravityWellReaction;

namespace XSharp.Tests;

public class GravityWellReceiverTests
{
    [Fact]
    public void ReviewedActorsUseNativeRowsAndExcludeScriptedActorsAndShots()
    {
        foreach (var enemy in new Enemy[] { new Helit(), new EarthCommander(), new NotorBanger(),
            new Caterkiller(), new WallCancer(), new MineTortoise(), new Blady(), new Tombort() })
        {
            Assert.Equal(enemy is Blady or Tombort ? Pull : Shake, enemy.GetGravityWellReaction(false));
            Assert.Equal(Lift, enemy.GetGravityWellReaction(true));
        }
        foreach (var enemy in new Enemy[] { new RayTrapper(), new Crablaster(), new Escanail() })
        {
            Assert.Equal(None, enemy.GetGravityWellReaction(false));
            Assert.Equal(None, enemy.GetGravityWellReaction(true));
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void PullUsesThreeSpeedBandsAndDoesNotOverwriteStoredSpeed(int sign)
    {
        var control = new X3GravityReaction();
        control.Begin(Pull, 60);
        Vector p = (128.5, 100), target = (128 + sign * 120, 100), speed = (1, 2);
        for (int i = 1; i < 60; i++)
            Assert.Equal(X3GravityReaction.Result.Normal, control.Step(ref p, ref speed, target, true, i));
        Assert.Equal(X3GravityReaction.Result.Controlled, control.Step(ref p, ref speed, target, true, 60));
        Assert.Equal(new Vector(128.5, 100), p);
        for (int tick = 1; tick < 60; tick++)
        {
            var before = p;
            Assert.Equal(X3GravityReaction.Result.Controlled, control.Step(ref p, ref speed, target, tick <= 30, tick));
            var amount = tick <= 30 ? 0.375 : tick <= 38 ? 1.5 : tick <= 46 ? 2 : 4;
            Assert.Equal(before + (sign * amount, 0), p);
            Assert.Equal(new Vector(1, 2), speed);
        }
        Assert.Equal(X3GravityReaction.Result.Destroy, control.Step(ref p, ref speed, target, false, 60));
    }

    [Fact]
    public void ShakeUsesGlobalClockAndReleasesWhenFieldDisappears()
    {
        var control = new X3GravityReaction();
        control.Begin(Shake, 1);
        Vector p = (100, 100), speed = (1, 2);
        control.Step(ref p, ref speed, default, true, 7);
        int[] expected = [101, 100, 99, 100];
        for (int i = 0; i < 4; i++)
        {
            control.Step(ref p, ref speed, default, true, 8 + i);
            Assert.Equal(new Vector(expected[i], 100), p);
        }
        Assert.Equal(X3GravityReaction.Result.Release, control.Step(ref p, ref speed, default, false, 12));
    }
}

public partial class LadderGapPhysicsTests
{
    public sealed class GravityFieldProbe : Sprite, IGravityWellField
    {
        public bool FieldActive { get; set; } = true;
    }

    public sealed class GravityTargetProbe : Enemy
    {
        public int Updates;
        public override GravityWellReaction GetGravityWellReaction(bool charged) => charged ? Lift : Shake;
        protected override void OnThink() => Updates++;
        protected override void OnExplode() { }
        protected override void DropItems() { }
        public void Prepare() { Alive = true; breakable = true; Origin = (120, 100); }
    }

    [Fact]
    public void GravityWellCaptureStopsNormalPhysicsAndHoldsChargedFieldUntilRetirement()
    {
        PrepareFrostShield();
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(GravityFieldProbe), typeof(GravityTargetProbe) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var source = engine.Entities.Create<GravityFieldProbe>().Target;
        source.Alive = true;
        var target = engine.Entities.Create<GravityTargetProbe>().Target;
        target.Prepare();
        target.Velocity = (2, 3);
        bool held = false;
        for (int tick = 0; tick < 80 && !target.MarkedToRemove; tick++)
        {
            target.BindGravityWell(source, true, 1);
            target.PreThink();
            target.DoFrame();
            target.PostThink();
            if (tick <= 30) Assert.Equal(100, target.Origin.Y.Floor());
            if (tick == 31) Assert.Equal(new Vector(0, -0.25), target.Velocity);
            held |= target.HoldsGravityWell(source);
        }
        Assert.True(held);
        Assert.True(target.Broke);
        Assert.False(target.HoldsGravityWell(source));
        Assert.Equal(0, target.Updates);
    }
}
