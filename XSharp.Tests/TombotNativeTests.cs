using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, "Automatic", 1, 1)]
    [InlineData(0x10, "Automatic", 1, 1)]
    [InlineData(0x12, "Automatic", 0, 1)]
    [InlineData(0x12, AboveTiles, 1, 1)]
    [InlineData(0x12, BehindTiles, 0, 0)]
    public void TombotRaisesItsPriorityBeforeTheTwoFragments(int subtype, string actors, int start, int finish)
    {
        PrepareEventSpawning();
        PrepareIglooGenerator();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LayerFixture("Automatic", actors));
        Tombot body = engine.AddTombot((ushort)subtype, (100, 100));
        body.Spawn();
        FinishSpawn(body);
        for (int i = 0; i < (body.ImmediateTakeoff ? 61 : 77); ++i)
        {
            Assert.Equal(start, body.Layer);
            TickTombotActor(body);
        }
        Assert.Contains(body, engine.GetSprites(start));
        Assert.Equal(3, engine.Entities.OfType<TombotTakeoffDust>().Count());
        Assert.All(engine.Entities.OfType<TombotTakeoffDust>(), dust => Assert.Equal(start, dust.Layer));
        Assert.Empty(engine.Entities.OfType<TombotLoad>());
        TickTombotActor(body);
        Assert.Equal(finish, body.Layer);
        Assert.Contains(body, engine.GetSprites(finish));
        Assert.DoesNotContain(body, engine.GetSprites(1 - finish));
        Assert.Equal(2, engine.Entities.OfType<TombotLoad>().Count());
        Assert.All(engine.Entities.OfType<TombotLoad>(), part => Assert.Equal(finish, part.Layer));
    }

    [Fact]
    public void TombotFromIglooStartsBelowHighTilesAndChangesPlaneEvenWithAFullEffectPool()
    {
        PrepareEventSpawning();
        var igloo = PrepareIglooGenerator();
        Tombot body = igloo.SpawnTombot();
        FinishSpawn(body);
        engine.UseOriginalObjectSlots = true;
        for (int i = 0; i < 31; i++)
        {
            TombotLoad part = engine.Entities.Create<TombotLoad>();
            part.NativeSlot = i;
            part.Spawn();
        }
        Assert.Contains(body, engine.GetSprites(0));
        for (int i = 0; i < 62; i++) TickTombotActor(body);
        Assert.Contains(body, engine.GetSprites(1));
        Assert.Equal(31, engine.Entities.OfType<TombotLoad>().Count());
    }

    private Igloo PrepareIglooGenerator()
    {
        PrepareArmorContent();
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        foreach(var type in new[]{typeof(Igloo),typeof(Tombot),typeof(TombotLoad),typeof(TombotTakeoffDust)})
            actions[type.AssemblyQualifiedName!]=new PrecacheAction(type){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"LiftOff","Chasing","Turning","Load"})
        {
            var sequence=sheet.AddFrameSquence(name);
            for(int i=0;i<24;i++)sequence.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["Tombot"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["tombotPalette"]=0;
        var smokeSheet=new MemorySheet();var smoke=smokeSheet.AddFrameSquence("Expand");
        for(int i=0;i<11;i++)smoke.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        Get<Dictionary<string,int>>("spriteSheetsByName")["TombotDust"]=sheets.Count;sheets.Add(smokeSheet);
        engine.Camera.SetOrigin((128,128),false);Target().Origin=(200,100);
        Igloo igloo=engine.Entities.Create<Igloo>(new{Origin=new Vector(100,100)});
        igloo.Spawn();igloo.NotifySpawn();igloo.PostSpawn();typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(igloo,false);
        return igloo;
    }
    private void TickTombotActor(Sprite actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void IglooCountsTombotsAcrossGeneratorsAndStopsAtSixQueuedOrLivingActors()
    {
        var igloo=PrepareIglooGenerator();
        for(int i=0;i<6;i++)
        {
            Tombot body=engine.Entities.Create<Tombot>(new{Origin=new Vector(100,138)});body.Spawn();
        }
        for(int i=0;i<61;i++)TickTombotActor(igloo);
        Assert.Equal((byte)6,igloo.OriginalSpawner.Phase);
        Assert.Equal((ushort)288,igloo.OriginalSpawner.Remaining);
        Assert.Equal(6,engine.Entities.OfType<Tombot>().Count());
    }

    [Fact]
    public void IglooRespawnRestartsItsNativeInitialWait()
    {
        var igloo=PrepareIglooGenerator();
        for(int i=0;i<70;i++)TickTombotActor(igloo);
        igloo.Kill();igloo.Spawn();igloo.NotifySpawn();igloo.PostSpawn();
        Assert.Equal((byte)2,igloo.OriginalSpawner.Phase);
        Assert.Equal((ushort)60,igloo.OriginalSpawner.Remaining);
    }

    [Fact]
    public void IglooFirstNativeReleaseIsAfterSixtyPlusNinetySixUpdates()
    {
        var igloo=PrepareIglooGenerator();
        for(int i=0;i<155;i++)TickTombotActor(igloo);
        Assert.Empty(engine.Entities.OfType<Tombot>());
        TickTombotActor(igloo);
        var body=Assert.Single(engine.Entities.OfType<Tombot>());
        Assert.Equal(new Vector(100,138),body.Origin);
    }
    [Fact]
    public void OrdinaryTombotUsesFifteenNativeLiftUpdatesBeforeTakeoff()
    {
        PrepareIglooGenerator();
        Tombot body=engine.Entities.Create<Tombot>(new{Origin=new Vector(100,100)});
        body.Spawn();body.NotifySpawn();body.PostSpawn();
        for(int i=0;i<15;i++)TickTombotActor(body);
        Assert.Equal(new Vector(100,77.5),body.Origin);
        TickTombotActor(body);
        Assert.Equal(new Vector(100,77.5),body.Origin);
        Assert.Equal(Vector.NULL_VECTOR,body.Velocity);
    }
    [Fact]
    public void NativeTombotReleasesTwoDistinctPiecesAndThreeTakeoffDustWithoutRng()
    {
        PrepareIglooGenerator();ushort seed=engine.RNG.Value;
        Tombot body=engine.Entities.Create<Tombot>(new{Origin=new Vector(100,100),ImmediateTakeoff=true,Direction=Direction.RIGHT});
        body.Spawn();body.NotifySpawn();body.PostSpawn();
        for(int i=0;i<62;i++)TickTombotActor(body);
        Assert.Equal(2,engine.Entities.OfType<TombotLoad>().Count());
        Assert.Equal(3,engine.Entities.OfType<TombotTakeoffDust>().Count());
        Assert.Equal(5,engine.Entities.Where(e=>e is TombotLoad or TombotTakeoffDust).Cast<IX1SmallPoolEffect>().Select(e=>e.NativeSlot).Distinct().Count());
        Assert.Equal(seed,engine.RNG.Value);
    }
    [Fact]
    public void NativeTombotFactoryTranslatesLaunchAndPageOptionsWithoutAnEntitySubid()
    {
        PrepareIglooGenerator();
        Tombot immediate=engine.AddTombot(0x12,(100,100));
        Assert.True(immediate.ImmediateTakeoff);
        Tombot page=engine.AddTombot(0x80,(100.25,356.5));
        Assert.Equal(new Vector(100.25,100.5),page.Origin);
        Assert.False(page.ImmediateTakeoff);
        Assert.DoesNotContain(typeof(Tombot).GetProperties(),p=>p.Name.Equals("subid",StringComparison.OrdinalIgnoreCase));
    }
    [Fact]
    public void NativeTombotSmallPoolExhaustionDropsEffectsWithoutStallingTheBodyOrDrawingRng()
    {
        PrepareIglooGenerator();engine.UseOriginalObjectSlots=true;
        for(int i=0;i<31;i++)
        {
            TombotLoad piece=engine.Entities.Create<TombotLoad>(new{Origin=new Vector(100,100),NativeSlot=i});
            piece.NativeSlot=i;piece.Spawn();
        }
        ushort seed=engine.RNG.Value;
        Tombot body=engine.Entities.Create<Tombot>(new{Origin=new Vector(100,100),ImmediateTakeoff=true});
        body.Spawn();body.NotifySpawn();body.PostSpawn();
        for(int i=0;i<62;i++)TickTombotActor(body);
        Assert.Equal((byte)6,body.OriginalControl.Phase);
        Assert.Equal(31,engine.Entities.OfType<TombotLoad>().Count());
        Assert.Empty(engine.Entities.OfType<TombotTakeoffDust>());
        Assert.Equal(seed,engine.RNG.Value);
    }
    [Theory]
    [InlineData("Tombot")] [InlineData("TombotDust")]
    public void NativeTombotArtworkIsEmbeddedInTheRuntimeAssembly(string image)
    {
        using var stream=typeof(BaseEngine).Assembly.GetManifestResourceStream($"XSharp.Assets.Sprites.Enemies.X1.{image}.png");
        Assert.NotNull(stream);
        byte[] header=new byte[8];Assert.Equal(8,stream.Read(header));
        Assert.Equal(new byte[]{137,80,78,71,13,10,26,10},header);
    }
    [Fact]
    public void NativeTombotHasDrawableFramesThroughoutItsMarkerDrivenTurn()
    {
        PrepareIglooGenerator();engine.Player.Origin=(0,100);
        Tombot body=engine.Entities.Create<Tombot>(new{Origin=new Vector(150,100),ImmediateTakeoff=true,Direction=Direction.RIGHT});
        body.Spawn();body.NotifySpawn();body.PostSpawn();
        for(int i=0;i<63;i++)TickTombotActor(body);
        Assert.Equal(TombotState.TURNING,body.State);
        Assert.NotNull(body.CurrentAnimation);
        Assert.True(body.GetAnimationIndexByName("Turning")>=0);
        for(int i=0;i<14;i++)
        {
            Assert.Equal((int)body.OriginalControl.Animation.Frame,body.CurrentAnimation.CurrentFrame);
            Assert.False(body.Animating);TickTombotActor(body);
        }
        Assert.Equal(Direction.RIGHT,body.Direction);
        TickTombotActor(body);
        Assert.Equal(TombotState.CHASING,body.State);Assert.Equal(Direction.LEFT,body.Direction);
        Assert.NotNull(body.CurrentAnimation);
        Assert.Equal((int)body.OriginalControl.Animation.Frame,body.CurrentAnimation.CurrentFrame);
    }
}
