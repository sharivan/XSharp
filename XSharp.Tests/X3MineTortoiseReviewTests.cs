using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceMineTortoise(MineTortoise actor, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(96, 0, true)]
    [InlineData(0, -96, true)]
    [InlineData(-96, 96, true)]
    [InlineData(97, 0, false)]
    [InlineData(0, -97, false)]
    public void X3MineTortoiseUsesAnInclusiveSquareForThePlayer(int dx, int dy, bool chase)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        player.Origin = actor.Origin + (dx, dy);
        actor.Direction = dx < 0 ? Direction.LEFT : Direction.RIGHT;
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.UsesGenericController);
        Assert.Equal(chase ? MineTortoiseMode.Chase : MineTortoiseMode.Drift, actor.Mode);
        Assert.Equal(chase ? start : start + (0, FixedSingle.FromSubpixels(32)), actor.Origin);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseTurnsOnceAndIntegratesDragOnlyDuringTheSwimFrames()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.Direction = Direction.LEFT;
        player.Origin = actor.Origin + (80, 0);
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 24);
        Assert.Equal(MineTortoiseMode.Turn, actor.Mode);
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(9, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(start + (0, 3), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(Direction.RIGHT, actor.Direction);
        Assert.Equal(MineTortoiseMode.Chase, actor.Mode);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 5);
        Assert.Equal(start + (0, 3), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(500), FixedSingle.FromSubpixels(12)), actor.Velocity);
        Assert.Equal(start + (0, 3) + actor.Velocity, actor.Origin);
        AdvanceMineTortoise(actor, 23);
        Vector end = start + (0, 3) + new Vector(FixedSingle.FromSubpixels(8688), FixedSingle.FromSubpixels(3600));
        Assert.Equal(end, actor.Origin);
        Assert.Equal(4, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(end, actor.Origin);
        Assert.Equal(5, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(MineTortoiseMode.Decide, actor.Mode);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseFinishesTheFullDriftBeforeReacquiring()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        var player = Target();
        player.Origin = start + (48, 0);
        actor.Direction = Direction.RIGHT;
        AdvanceMineTortoise(actor, 88);
        Assert.Equal(MineTortoiseMode.Drift, actor.Mode);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(start + (0, FixedSingle.FromSubpixels(90 * 32)), actor.Origin);
        Assert.Equal(MineTortoiseMode.Decide, actor.Mode);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(MineTortoiseMode.Chase, actor.Mode);
    }

    [Theory]
    [InlineData(96, MineTortoiseMode.Turn)]
    [InlineData(97, MineTortoiseMode.Return)]
    public void X3MineTortoiseGivesItsHomeWindowPriorityOverThePlayer(int offset, MineTortoiseMode expected)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.Direction = Direction.LEFT;
        actor.Origin += (offset, 0);
        player.Origin = actor.Origin + (16, 0);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(expected, actor.Mode);
    }

    [Fact]
    public void X3MineTortoiseReleasesThreeNonDamagingBubblesAtDriftTicksEightThirtyAndSixty()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var type = typeof(MineTortoiseBubble);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X3 Frost Bubble"] = sheets.Count;
        sheets.Add(sheet);
        for (int y = 48; y < 192; y += 16)
            for (int x = 48; x < 192; x += 16)
                engine.World.ForegroundLayout.AddMap((x, y), CollisionData.WATER);
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        AdvanceMineTortoise(actor, 7);
        Assert.Empty(engine.Entities.OfType<MineTortoiseBubble>());
        AdvanceMineTortoise(actor, 1);
        var first = Assert.Single(engine.Entities.OfType<MineTortoiseBubble>());
        Assert.Equal(new Vector(110, 114), first.Origin);
        first.NotifySpawn();
        first.PostSpawn();
        Assert.Equal(new Vector(0, -2), first.Velocity);
        Assert.Equal(new Vector(110, 112), first.Origin);
        AdvanceMineTortoise(actor, 21);
        Assert.Single(engine.Entities.OfType<MineTortoiseBubble>());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(2, engine.Entities.OfType<MineTortoiseBubble>().Count());
        AdvanceMineTortoise(actor, 29);
        Assert.Equal(2, engine.Entities.OfType<MineTortoiseBubble>().Count());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(3, engine.Entities.OfType<MineTortoiseBubble>().Count());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseLethalDamageReleasesOneProtectedMineBeforeFinalDestruction()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        player.Hurt(actor, actor.Health);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(MineTortoiseMode.Release, actor.Mode);
        Assert.Equal(16, actor.Health.Floor());
        Assert.Equal(11, actor.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(MineTortoiseMode.Rise, actor.Mode);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(2, sounds.Count(s => s.Command == 0x23));
        Vector beforeRise = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(-16)), actor.Origin);
        Assert.Equal(MineTortoiseMode.Float, actor.Mode);
        Assert.Equal(17, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 28);
        Assert.True(actor.Invincible);
        Assert.Equal(0, actor.ContactDamage.Floor());
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.Invincible);
        Assert.Equal(2, actor.ContactDamage.Floor());
        AdvanceMineTortoise(actor, 2);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(-16)), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(16)), actor.Origin);
        player.Hurt(actor, actor.Health);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(2, engine.Entities.OfType<ExplosionEffect>().Count());
        Assert.Equal(4, sounds.Count(s => s.Command == 0x23));
    }

    [Theory]
    [InlineData(-17)]
    [InlineData(17)]
    public void X3MineTortoiseCannotReleaseAMineThroughABlockedUpperCorner(int dx)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        var corner = actor.Origin + (dx, -17) + Consts.WORLD_OFFSET;
        engine.World.ForegroundLayout.AddMap((corner.X.Floor() & ~15, corner.Y.Floor() & ~15), CollisionData.SOLID);
        actor.Health = 0;
        Assert.True(actor.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }
}
