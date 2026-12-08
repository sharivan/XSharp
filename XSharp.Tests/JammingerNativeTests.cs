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
    private Jamminger PrepareNativeJamminger(Vector target)
    {
        PrepareArmorContent();
        Get<Dictionary<string,PrecacheAction>>("precacheActions")[typeof(Jamminger).AssemblyQualifiedName!]=new PrecacheAction(typeof(Jamminger)){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"Idle","Laughing1","Laughing2"})
        {
            var seq=sheet.AddFrameSquence(name);
            for(int i=0;i<10;i++)seq.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["Jamminger"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["jammingerPalette"]=0;
        engine.Camera.SetOrigin((128,128),false);Target().Origin=target;
        Jamminger body=engine.Entities.Create<Jamminger>(new{Origin=new Vector(100,100)});
        body.Spawn();body.NotifySpawn();body.PostSpawn();return body;
    }
    private void TickJamminger(Jamminger actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void JammingerUsesNativeQuantizedAimRatherThanANormalizedVector()
    {
        var body=PrepareNativeJamminger((200,102));TickJamminger(body);
        Assert.Equal(new Vector(103,100),body.Origin);
        Assert.Equal(new Vector(3,0),body.Velocity);
    }
    [Fact]
    public void JammingerContactLatchEntersTheNativeLaughAndRespawnRestoresItsPlacement()
    {
        var body=PrepareNativeJamminger((120,100));TickJamminger(body);
        Assert.Equal((byte)4,body.OriginalControl.Phase);
        typeof(Jamminger).GetMethod("OnHurt",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(body,[engine.Player,(XSharp.Math.Fixed.FixedSingle)1]);
        TickJamminger(body);Assert.Equal(JammingerState.LAUGHING,body.State);Assert.Equal(5,body.CurrentAnimation.CurrentFrame);
        Vector p=body.Origin;for(int i=0;i<12;i++)TickJamminger(body);
        Assert.Equal(new Vector(p.X,p.Y-48),body.Origin);
        body.Kill();body.Spawn();body.NotifySpawn();body.PostSpawn();
        Assert.Equal(new Vector(100,100),body.Origin);Assert.Equal((byte)2,body.OriginalControl.Phase);
        Assert.Equal(1,body.CurrentAnimation.CurrentFrame);Assert.Equal(2,body.Health);Assert.Equal(1,body.ContactDamage);
    }
    [Fact]
    public void JammingerDoesNotLaughWhenInvulnerabilityRejectsContactDamage()
    {
        var body=PrepareNativeJamminger((120,100));TickJamminger(body);engine.Player.MakeInvincible();
        typeof(Jamminger).GetMethod("OnContactDamage",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(body,[engine.Player]);
        TickJamminger(body);Assert.Equal((byte)4,body.OriginalControl.Phase);
    }
    private sealed class JammingerDamageProbe : Jamminger
    {
        public XSharp.Math.Fixed.FixedSingle Evaluate(Sprite attack,int damage) => GetWeaponDamage(attack,damage);
    }
    private sealed class JammingerAttack : Sprite,INativeWeaponAttack
    {
        public XSharp.Engine.Content.OriginalGame WeaponGame { get; set; }=XSharp.Engine.Content.OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage { get; set; }=true;
    }
    [Fact]
    public void JammingerUsesItsStandardNativeWeaponRowAndPreservesCustomAttackDamage()
    {
        var body=new JammingerDamageProbe();var attack=new JammingerAttack();
        foreach(var entry in new (byte column,int damage)[]{(0,1),(1,2),(2,4),(3,4),(6,2),(7,3),(9,4),(17,0),(26,10)})
        {
            attack.NativeWeaponIndex=entry.column;Assert.Equal((XSharp.Math.Fixed.FixedSingle)entry.damage,body.Evaluate(attack,99));
        }
        attack.UsesOriginalWeaponDamage=false;Assert.Equal((XSharp.Math.Fixed.FixedSingle)99,body.Evaluate(attack,99));
        attack.UsesOriginalWeaponDamage=true;attack.WeaponGame=XSharp.Engine.Content.OriginalGame.X2;
        Assert.Equal((XSharp.Math.Fixed.FixedSingle)99,body.Evaluate(attack,99));Assert.Equal(XSharp.Math.Fixed.FixedSingle.ZERO,body.Evaluate(attack,0));
    }
}
