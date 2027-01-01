using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;
public partial class CommonEnemyIntegrationTests
{
    private Spiky PrepareNativeSpiky(bool probe=false)
    {
        PrepareArmorContent();
        Get<Dictionary<string,PrecacheAction>>("precacheActions")[typeof(Spiky).AssemblyQualifiedName!]=new PrecacheAction(typeof(Spiky)){Called=true};
        Get<Dictionary<string,PrecacheAction>>("precacheActions")[typeof(SpikyLifecycleProbe).AssemblyQualifiedName!]=new PrecacheAction(typeof(SpikyLifecycleProbe)){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"Wheeling","Turning","Skidding"})
        {
            var seq=sheet.AddFrameSquence(name);
            for(int i=0;i<28;i++)seq.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["Spiky"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["spikyPalette"]=0;
        engine.Camera.SetOrigin((128,128),false);Target().Origin=(200,100);
        Spiky body=probe?engine.Entities.Create<SpikyLifecycleProbe>(new{Origin=new Vector(100,100)}):engine.Entities.Create<Spiky>(new{Origin=new Vector(100,100)});
        body.Spawn();body.NotifySpawn();body.PostSpawn();return body;
    }
    private void TickSpiky(Spiky actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void PenguinSpikyStreamsWithItsCameraColumn()
    {
        PrepareNativeSpiky();
        Spiky spiky = engine.AddSpiky(0, (2448,1415));
        Assert.True(spiky.SpawnOnCameraColumn);
        var scanner = new XSharp.Engine.Levels.CameraEventScanner();
        scanner.Reset(2174,1280);
        Assert.Contains(scanner.Step(2176,1280), band => band.Contains(2448,1415));
    }
    [Fact]
    public void SpikyUsesTheOriginalConstantFallingSpeedInsteadOfGenericGravity()
    {
        var body=PrepareNativeSpiky();TickSpiky(body);
        Assert.Equal(new Vector(101.5,104),body.Origin);
        Assert.Equal(new Vector(1.5,4),body.Velocity);
    }
    private sealed class SpikyLifecycleProbe : Spiky
    {
        public int Explosions, Drops;
        public void ReceiveFatalHit()
        {
            health=0;OnDamaged(null!,1);if(Health==0)Break();
        }
        protected override void OnExplode()=>Explosions++;
        protected override void DropItems()=>Drops++;
    }
    [Fact]
    public void SpikyFatalHitsDepleteTheShellThenDeferBareDestructionOnce()
    {
        var body=(SpikyLifecycleProbe)PrepareNativeSpiky(true);
        body.ReceiveFatalHit();Assert.Equal(1,body.Health);Assert.Equal(SpikyState.SKIDDING,body.State);Assert.False(body.MarkedToRemove);
        Assert.False(X1RegistrationState(body).GetProperty("hitMarker").GetBoolean());
        body.ReceiveFatalHit();Assert.Equal(0,body.Health);Assert.False(body.MarkedToRemove);Assert.Equal(0,body.Explosions);
        Assert.True(X1RegistrationState(body).GetProperty("hitMarker").GetBoolean());
        TickSpiky(body);Assert.True(body.MarkedToRemove);Assert.Equal(1,body.Explosions);Assert.Equal(1,body.Drops);
    }
    [Fact]
    public void SpikyRespawnRestoresItsPlacementShellAndDrawableAnimation()
    {
        var body=PrepareNativeSpiky();TickSpiky(body);body.State=SpikyState.SKIDDING;body.Kill();body.Spawn();body.NotifySpawn();body.PostSpawn();
        Assert.Equal(new Vector(100,100),body.Origin);Assert.Equal(SpikyState.WHEELING,body.State);Assert.Equal(2,body.Health);
        Assert.False(body.OriginalControl.Bare);Assert.Equal(0,body.CurrentAnimation.CurrentFrame);
        foreach(string name in new[]{"Wheeling","Turning","Skidding"})Assert.True(body.GetAnimationIndexByName(name)>=0);
    }
    [Fact]
    public void SpikyRuntimePaletteMatchesEveryOpaqueNativeAtlasColor()
    {
        using var data=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/Enemies/Spiky.art.json")));
        byte[] raw=Convert.FromHexString(data.RootElement.GetProperty("paletteBytes").GetString()!);
        for(int i=1;i<16;i++)
        {
            int value=raw[i*2]|raw[i*2+1]<<8;
            int color=unchecked((int)0xFF000000)|((value&31)<<19)|(((value>>5)&31)<<11)|(((value>>10)&31)<<3);
            Assert.Equal(color,Spiky.PALETTE[i].ToBgra());
        }
    }
}
