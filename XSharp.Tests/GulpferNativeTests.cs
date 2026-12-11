using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareGulpferBubble()
    {
        Get<Dictionary<string,PrecacheAction>>("precacheActions")[typeof(GulpferBubble).AssemblyQualifiedName!]=new(typeof(GulpferBubble)){Called=true};
        if(Get<Dictionary<string,int>>("spriteSheetsByName").ContainsKey("GulpferBubble"))return;
        using var stream=typeof(Gulpfer).Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.GulpferBubble.json")!;
        var art=JsonSerializer.Deserialize<EnemyArt>(stream)!;var sheet=new MemorySheet();var sequence=sheet.AddFrameSquence("Original");
        foreach(var f in art.Frames)sequence.AddFrame(f.OriginX,f.OriginY,f.Left,f.Top,f.Width,f.Height,1);
        var sheets=Get<List<SpriteSheet>>("spriteSheets");Get<Dictionary<string,int>>("spriteSheetsByName")["GulpferBubble"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["GulpferBubble"]=0;
    }
    [Fact]
    public void GulpferBeginsItsNativeHalfPixelDriftInsteadOfRemainingInGenericIdle()
    {
        Prepare(typeof(Gulpfer)); Target().NoClip=true;
        var fish=(Gulpfer)Spawn(typeof(Gulpfer)); fish.KillOnOffscreen=false;
        for(int i=0;i<2;i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
            fish.PreThink();fish.DoFrame();fish.PostThink();
        }
        Assert.Equal(new Vector(101,100),fish.Origin);
    }
    [Theory]
    [InlineData(true,-13)] [InlineData(false,-11)]
    public void GulpferCombatBoxIsMirroredExactlyOnceByTheEntity(bool right,int left)
    {
        Prepare(typeof(Gulpfer));var player=Target();player.NoClip=true;player.Origin=(right?200:0,100);
        var fish=(Gulpfer)Spawn(typeof(Gulpfer));fish.KillOnOffscreen=false;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        fish.PreThink();fish.DoFrame();fish.PostThink();
        Assert.Equal(fish.Origin+new Box(left,-17,24,34),fish.Hitbox);
    }
}
