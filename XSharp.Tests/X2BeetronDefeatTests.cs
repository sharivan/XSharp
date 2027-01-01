using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2HurtSound()
    {
        var channel = new Mock<SoundChannel>((object)0f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(Mock.Of<ISoundStream>());
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
    }

    private void PrepareBeetronEffects()
    {
        PrepareX2HurtSound();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var t in new[] { typeof(X2EnemyDebris), typeof(X2EnemyExplosion), typeof(BeetronProbe) })
            actions[t.AssemblyQualifiedName!] = new PrecacheAction(t) { Called = true };
        if (!Get<Dictionary<string, int>>("spriteSheetsByName").ContainsKey("X2 Enemy Explosion"))
            PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
    }

    [Theory]
    [InlineData(31, 0)]
    [InlineData(32, 3)]
    [InlineData(40, 2)]
    public void BeetronSpinKillFreesTheJetNextAndRollsBeforeLookingForSpace(byte counter, int expectedDraws)
    {
        var group = WakeBeetronWithLinks();
        var (body, drill, jet) = group;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        engine.Player.Origin = body.Origin + (64, 0);
        for (int tick = 0; tick <= 17; tick++) VisitBeetronLinks(group);
        var shot = engine.Entities.Create<BeetronProbe>().Target;
        shot.Bind(engine.Player);
        shot.Alive = true;
        shot.Damage = 1;
        shot.Origin = body.PixelOrigin;
        body.Health = 3;
        shot.Hit(body);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove || jet.MarkedToRemove || drill.MarkedToRemove);
        var at = body.Origin;
        VisitBeetronLinks(group);
        Assert.True(jet.MarkedToRemove);
        Assert.False(drill.MarkedToRemove);
        Assert.Equal(at, body.Origin);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 39; i++) Assert.True(pool.TryAllocate(100 + i, out _));
        Assert.False(pool.HasFree);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        dispatcher.AlignLogicClock(counter);
        VisitBeetronLinks(group);
        Assert.Equal(expectedDraws, draws);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(at + (0, 0.125), body.Origin);
        Assert.Equal((counter & 1) != 0, drill.Visible);
        for (int i = 1; i < 179; i++) VisitBeetronLinks(group);
        Assert.False(body.MarkedToRemove || drill.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        VisitBeetronLinks(group);
        Assert.True(body.MarkedToRemove && drill.MarkedToRemove);
        var first = Assert.Single(engine.Entities.OfType<X2EnemyDebris>());
        Assert.Equal(0xC4, first.FragmentSubtype);
        Assert.Equal(body.PixelOrigin + (-18, 5), first.PixelOrigin);
    }

    [Theory]
    [InlineData(55, false, true, 357, 2866)]
    [InlineData(56, false, false, 357, 2866)]
    [InlineData(57, true, true, 581, 2786)]
    public void BeetronLastHitCanCancelAPendingEditButCannotUndoCompletedWrites(
        int impactVisit, bool open, bool burst, int finalX, int finalY)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(Beetron));
        PrepareBeetronEffects();
        X2EncounterTerrain("04", new Box(192, 2608, 448, 336));
        engine.Camera.SetOrigin(320, 2768, false);
        var player = Target();
        player.Origin = (377, 2752);
        var body = (Beetron)Spawn(typeof(Beetron));
        body.Origin = (280, 2747.53125);
        body.KillOnOffscreen = false;
        // Start at the integer alignment gate, with the last three
        // points of health. The first 15 hits have no motion effect.
        for (int i = 0; i <= impactVisit; i++) AdvanceBeetron(body);
        var shot = engine.Entities.Create<BeetronProbe>().Target;
        shot.Bind(player);
        shot.Alive = true;
        shot.Damage = 1;
        shot.Origin = body.PixelOrigin;
        body.Health = 3;
        shot.Hit(body);
        Assert.Equal(0, body.Health.Floor());
        var wall = engine.World.ForegroundLayout.GetMapFrom((384, 2720));
        Assert.Equal(!open, wall.CollisionData == XSharp.Engine.Collision.CollisionData.LAVA);
        int initial = open ? 23 : 0;
        Assert.Equal(initial, engine.Entities.OfType<X2EnemyDebris>().Count());
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        // Leave the small slots available for the final burst in this
        // isolated body test. Separate controls fill the pool on a roll.
        dispatcher.AlignLogicClock(31);
        for (int i = 0; i < 180; i++) AdvanceBeetron(body);
        Assert.False(body.MarkedToRemove);
        AdvanceBeetron(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(initial + (burst ? 7 : 0), engine.Entities.OfType<X2EnemyDebris>().Count());
        Assert.Equal(new Vector(finalX, finalY), body.PixelOrigin);
        Assert.Same(wall, engine.World.ForegroundLayout.GetMapFrom((384, 2720)));
    }

    [Theory]
    [InlineData(0xC4, 0x1818, 6, 12, 384, 1280)]
    [InlineData(0xC5, 0x1838, 0, 14, -512, 512)]
    [InlineData(0xCC, 0x1878, 2, 8, -256, 896)]
    public void BeetronFragmentsMoveOnBothDrawPhasesAndCheckThePreviousPosition(
        byte kind, ushort slot, ushort dx, ushort dy, int vx, int vy)
    {
        int draws = 0;
        var piece = new X2DebrisMotion();
        piece.Initialize((128, 112), kind, () => ++draws == 1 ? dx : dy);
        Assert.Equal(2, draws);
        Assert.Equal(0, piece.Counter);
        Assert.Equal(new Vector(128, 112), piece.Origin);
        for (int age = 1; age < 128; age++)
        {
            bool active = piece.Origin.X.Floor() is >= -64 and < 320 &&
                piece.Origin.Y.Floor() is >= -64 and < 288;
            Assert.Equal(active, piece.Step(0, 0));
            if (!active) return;
            Assert.Equal(age * vx, (piece.Origin.X.RawValue >> 8) - 128 * 256);
            Assert.Equal(24 * age * (age + 1) - age * vy, (piece.Origin.Y.RawValue >> 8) - 112 * 256);
            if (age <= 2)
                Assert.Equal((age & 1) != ((slot >> 5) & 1), piece.RequestsDraw(slot, 0, 0));
        }
        Assert.Fail("Expected the pre-step camera check to retire the fragment.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(23)]
    [InlineData(24)]
    public void BeetronReservesFragmentsBeforeTheExplosionAtTheBrokenWall(int free)
    {
        PrepareX2CameraPool(true);
        PrepareBeetronEffects();
        var body = ApproachBeetron(64, 0);
        var layout = engine.World.ForegroundLayout;
        var wall = layout.AddMap(XSharp.Engine.Collision.CollisionData.LAVA);
        var cap = layout.AddMap(XSharp.Engine.Collision.CollisionData.SOLID);
        for (int i = 0; i < 6; i++)
            layout.SetMap((160, 48 + 16 * i), i is 0 or 5 ? cap : wall);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(100 + i, out _));
        for (int i = 0; i < 90 && !body.MarkedToRemove; i++) AdvanceBeetron(body);
        Assert.True(body.MarkedToRemove);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().OrderBy(p => p.NativeSlotAddress).ToArray();
        byte[] order = [0xC4, 0xC5, 0xC6, 0xC7, 0xC8, 0xCB, 0xCA];
        Assert.Equal(order.Concat(Enumerable.Repeat((byte)0xCC, 16)).Take(free), pieces.Select(p => p.FragmentSubtype));
        Assert.Equal(free == 24 ? 1 : 0, engine.Entities.OfType<X2EnemyExplosion>().Count());
        Vector[] offsets = [(-18, 5), (9, -7), (0, 8), (42, 0), (48, 0), (-8, -24), (-16, -8)];
        for (int i = 0; i < pieces.Length; i++)
        {
            if (i < 7) Assert.Equal(body.PixelOrigin + offsets[i], pieces[i].PixelOrigin);
            else
            {
                Assert.InRange(pieces[i].Origin.X.Floor(), 160, 175);
                Assert.Equal(72 + (i - 7) * 4, pieces[i].Origin.Y.Floor());
            }
        }
    }
}
