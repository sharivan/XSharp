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
    private Igloo PrepareIglooGenerator()
    {
        PrepareArmorContent();
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        foreach(var type in new[]{typeof(Igloo),typeof(Tombot),typeof(TombotLoad)})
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
}
