using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Beetron Body, Sprite Drill, Sprite Jet) WakeBeetronWithLinks(bool secondCell = false)
    {
        var (body, _, ram) = PrepareWaitingBeetron();
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.LAVA);
        var collider = new SpriteCollider(engine.Player, new Box(112, 96, 16, 16), true);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(Sprite).GetField("worldCollider", flags)!.SetValue(engine.Player, collider);
        typeof(Player).GetField("originalWallContact", flags)!.SetValue(engine.Player, Direction.RIGHT);
        engine.Camera.SetOrigin(128, 240, false);
        if (secondCell)
        {
            ram[0x1A38 + 4] = 64;
            ram[0x1A38 + 7] = 192;
            ram[0x1A38 + 15] = 128;
            ram[0x1A38 + 19] = 1;
            ram[0x1A38 + 20] = 0x50;
            ram[0x1A38 + 23] = 0x95;
        }
        engine.RestoreX2EnemySlots(ram);
        var links = engine.Entities.OfType<X2BeetronCompanion>().OrderBy(actor => actor.Slot).ToArray();
        Assert.Equal(2, links.Length);
        var drill = Assert.IsAssignableFrom<Sprite>(links[0]);
        var jet = Assert.IsAssignableFrom<Sprite>(links[1]);
        Assert.False(drill.Visible || jet.Visible);
        var group = (body, drill, jet);
        VisitBeetronLinks(group);
        Assert.False(body.WaitingForContact);
        Assert.Equal(new Vector(168, 80), body.Origin);
        Assert.False(drill.Visible || jet.Visible);
        engine.Camera.SetOrigin(128, 128, false);
        return group;
    }

    private static void VisitBeetronLinks((Beetron Body, Sprite Drill, Sprite Jet) group)
    {
        AdvanceBeetron(group.Body);
        foreach (var link in new[] { group.Drill, group.Jet })
        {
            if (link.MarkedToRemove) continue;
            link.PreThink();
            link.DoFrame();
            link.PostThink();
        }
    }

    [Fact]
    public void BeetronThrustersShareThePivotAndSwitchToLiftOnlyOnASelectorChange()
    {
        var group = WakeBeetronWithLinks();
        var (body, drill, jet) = group;
        engine.Player.Origin = body.Origin + (64, 56);
        VisitBeetronLinks(group);
        foreach (var link in new[] { drill, jet })
        {
            Assert.True(link.Visible);
            Assert.Equal(body.PixelOrigin, link.PixelOrigin);
            Assert.Equal(Direction.RIGHT, link.Direction);
            Assert.Equal(Direction.LEFT, link.DefaultDirection);
            Assert.True(link.MirrorAnimationFromDirection);
            Assert.Equal("Original", link.CurrentAnimationName);
            Assert.False(link.Animating || link.CheckTouchingEntities ||
                link.CheckCollisionWithWorld || link.CheckCollisionWithSolidSprites);
        }
        Assert.Equal(12, drill.CurrentAnimation.CurrentFrame);
        Assert.Equal(20, jet.CurrentAnimation.CurrentFrame);
        engine.Player.Origin = body.Origin + (64, -32);
        foreach (int frame in new[] { 20, 20, 21, 21, 22, 22, 23, 23, 22, 22, 23, 23, 22, 22, 20 })
        {
            VisitBeetronLinks(group);
            Assert.Equal(frame, jet.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.PixelOrigin, jet.PixelOrigin);
            Assert.Equal(12, drill.CurrentAnimation.CurrentFrame);
        }
        body.Kill();
        Assert.True(drill.MarkedToRemove && jet.MarkedToRemove);
    }

    [Fact]
    public void BeetronThrustersSpinTheDrillAndRotateTheExhaustBeforeTheHorizontalBurst()
    {
        var group = WakeBeetronWithLinks();
        var (body, drill, jet) = group;
        engine.Player.Origin = body.Origin + (64, 0);
        VisitBeetronLinks(group);
        Assert.Equal(0, body.BodyProgram);
        Assert.Equal("Original", body.CurrentAnimationName);
        for (int visit = 0; visit < 42; visit++)
        {
            VisitBeetronLinks(group);
            if (visit == 0) Assert.Equal(12, drill.CurrentAnimation.CurrentFrame);
            if (visit == 5) Assert.Equal(13, drill.CurrentAnimation.CurrentFrame);
            if (visit == 8) Assert.Equal(24, jet.CurrentAnimation.CurrentFrame);
            if (visit == 10) Assert.Equal(25, jet.CurrentAnimation.CurrentFrame);
            Assert.Equal(visit < 22 ? 3 : 5, body.BodyProgram);
            if (visit is >= 8 and < 20) Assert.Equal(24 + visit / 2 % 2, jet.CurrentAnimation.CurrentFrame);
            if (visit is 20 or 21) Assert.Equal(26, jet.CurrentAnimation.CurrentFrame);
            if (visit is >= 22 and < 30) Assert.Equal(26 + (visit - 22) / 2, jet.CurrentAnimation.CurrentFrame);
            if (visit >= 33) Assert.Equal(16 + (visit - 33) / 2 % 4, drill.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void BeetronThrustersResumeTheLastImportedTickEvenWhileOffscreen()
    {
        var group = WakeBeetronWithLinks(secondCell: true);
        var (body, drill, jet) = group;
        Assert.Equal(20, jet.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(168.25, 80.75), jet.Origin);
        engine.Player.Origin = body.Origin + (64, -32);
        VisitBeetronLinks(group);
        Assert.Equal(20, jet.CurrentAnimation.CurrentFrame);
        VisitBeetronLinks(group);
        Assert.Equal(21, jet.CurrentAnimation.CurrentFrame);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var state = X2MovieActor(jet, dispatcher).GetProperty("controller");
        Assert.True(state.GetProperty("tracking").GetBoolean());
        Assert.Equal(21, state.GetProperty("cell").GetInt32());
        Assert.Equal(2, state.GetProperty("remaining").GetInt32());
        Assert.Equal(drill.PixelOrigin, drill.Origin);
        Assert.Equal(body.PixelOrigin + (0.25, 0.75), jet.Origin);
    }

    [Fact]
    public void BeetronThrustersReleaseTheJetAndBlinkOnlyTheDrillDuringTheFall()
    {
        var group = WakeBeetronWithLinks();
        var (body, drill, jet) = group;
        engine.Player.Origin = body.Origin + (64, 0);
        for (int i = 0; i < 144; i++)
        {
            engine.Camera.SetOrigin(body.PixelOrigin, false);
            VisitBeetronLinks(group);
            Assert.False(drill.MarkedToRemove || jet.MarkedToRemove);
        }
        VisitBeetronLinks(group);
        Assert.True(jet.MarkedToRemove);
        Assert.True(drill.Visible);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        dispatcher.AlignLogicClock(0);
        VisitBeetronLinks(group);
        Assert.False(drill.Visible);
        var hidden = X2MovieActor(drill, dispatcher).GetProperty("controller");
        Assert.False(hidden.GetProperty("tracking").GetBoolean());
        Assert.Equal(drill.CurrentAnimation.CurrentFrame, hidden.GetProperty("cell").GetInt32());
        dispatcher.AlignLogicClock(1);
        VisitBeetronLinks(group);
        Assert.True(drill.Visible);
        Assert.Equal(body.PixelOrigin, drill.PixelOrigin);
    }

    [Theory]
    [InlineData(0x09, 33, 8, 16)]
    [InlineData(0x0B, 26, 16, 12)]
    [InlineData(0x0F, 44, 4, 26)]
    [InlineData(0x10, 32, 4, 20)]
    public void BeetronThrustersRestoreAClockInsideTheRepeatingTail(byte script, int prefix, int period, byte frame)
    {
        var pose = new BeetronPartnerAnimation();
        pose.Set(script);
        for (int i = 0; i < prefix; i++) pose.Advance();
        Assert.Equal(frame, pose.Frame);
        int repeat = pose.ScriptAddress;
        pose.Advance();
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(pose);
        bytes.Position = 0;
        var restored = Assert.IsType<BeetronPartnerAnimation>(serializer.ReadObject());
        serializer.Resolve();
        for (int i = 1; i <= period * 2; i++)
        {
            Assert.Equal(script, restored.Id);
            Assert.Equal(pose.Frame, restored.Frame);
            Assert.Equal(pose.Remaining, restored.Remaining);
            Assert.Equal(pose.ScriptAddress, restored.ScriptAddress);
            if (i % period == 0)
            {
                Assert.Equal(repeat, restored.ScriptAddress);
                Assert.Equal(frame, restored.Frame);
            }
            pose.Advance();
            restored.Advance();
        }
    }
}
