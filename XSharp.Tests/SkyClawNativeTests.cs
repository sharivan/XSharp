using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Util;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Claw = XSharp.Enemies.X1.SkyClaw;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareSkyClawEffects()
    {
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        foreach(var type in new[]{typeof(XSharp.Enemies.X1.SkyClawFragment),typeof(XSharp.Enemies.X1.SkyClawBlast)})
            actions[type.AssemblyQualifiedName!]=new(type){Called=true};
        Prepare(typeof(XSharp.Enemies.X1.SkyClawBlast));
    }
    [Fact]
    public void SkyClawBeginsTheNativeOneAndHalfPixelPatrolInsteadOfRemainingIdle()
    {
        Prepare(typeof(Claw)); var p = Target(); p.NoClip = true; p.Origin = (200, 100);
        var body = (Claw)Spawn(typeof(Claw)); body.KillOnOffscreen = false;
        for (int i = 0; i < 3; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            body.PreThink(); body.DoFrame(); body.PostThink();
        }
        Assert.Equal(new Vector(103, 100), body.Origin);
        Assert.Equal("Original", body.CurrentAnimationName);
    }

    [Theory]
    [InlineData(0,false,SkyClawCaptureDirection.Right)]
    [InlineData(1,false,SkyClawCaptureDirection.Left)]
    [InlineData(128,true,SkyClawCaptureDirection.Right)]
    [InlineData(255,true,SkyClawCaptureDirection.Left)]
    public void SkyClawPlacementBitsBecomeNamedBehaviorProperties(int source,bool rises,SkyClawCaptureDirection carry)
    {
        var values=Claw.Data.PlacementParameters((ushort)source,(100,100));
        Assert.Equal(rises,values.GetType().GetProperty(nameof(Claw.EmergesFromBelow))!.GetValue(values));
        Assert.Equal(carry,values.GetType().GetProperty(nameof(Claw.CaptureTravelDirection))!.GetValue(values));
        Assert.Null(values.GetType().GetProperty("Subtype"));
    }

    [Theory]
    [InlineData(0,true)] [InlineData(128,false)] [InlineData(255,false)]
    public void SkyClawNativePlacementUsesTheExistingRespawnProperty(int source,bool respawns)
    {
        Prepare(typeof(Claw));var registry=engine.Content;new XSharp.Enemies.X1.X1EnemiesModule().Register(registry);
        Assert.True(registry.TryCreate(XSharp.Engine.Content.OriginalGame.X1,0x49,engine,(ushort)source,(100,100),out var body));
        Assert.Equal(respawns,body.Respawnable);
    }

    [Fact]
    public void SkyClawDeathAllocatesTwoHalvesBeforeSixChipChoicesAndDefersVelocityRngToEachChild()
    {
        DestructionUsesTheNormalEngineDeathPathAndLeavesConfiguredSurvivors(typeof(Claw));
        var children=engine.Entities.OfType<XSharp.Enemies.X1.SkyClawFragment>().OrderBy(e=>e.NativeSlot).ToArray();
        Assert.Equal(SkyClawFragmentKind.ClawHalf,children[0].Kind);
        Assert.Equal(SkyClawFragmentKind.ClawHalf,children[1].Kind);
        var expected=new RNG(1);
        for(int i=2;i<8;i++)
            Assert.Equal((expected.NextValue()&1)==0 ? SkyClawFragmentKind.AmberChip : SkyClawFragmentKind.GrayChip,children[i].Kind);
        Assert.Equal(expected.Value,engine.RNG.Value);
        for(int i=0;i<children.Length;i++)
        {
            var child=children[i];
            child.NotifySpawn();child.PostSpawn();
            child.PreThink();child.DoFrame();child.PostThink();
            expected.NextValue();expected.NextValue();
            Assert.True(child.OriginalControl.Initialized);
            Assert.InRange(child.CurrentAnimation.CurrentFrame,12,14);
            Assert.Equal(i==0 ? Direction.RIGHT : Direction.LEFT,child.Direction);
        }
        Assert.Equal(expected.Value,engine.RNG.Value);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)]
    [InlineData(7)] [InlineData(8)] [InlineData(9)] [InlineData(31)]
    public void SkyClawFragmentAllocationFailureConsumesNoUnadmittedChipRng(int freeSlots)
    {
        Prepare(typeof(Claw));engine.UseOriginalObjectSlots=true;
        for(int i=0;i<31-freeSlots;i++)
        {
            XSharp.Enemies.X1.SkyClawFragment f=engine.Entities.Create<XSharp.Enemies.X1.SkyClawFragment>(new{NativeSlot=i,Origin=new Vector(100,100)});
            f.Spawn();
        }
        var sheet=new MemorySheet();sheet.AddFrameSquence("Explosion").AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        var sheets=Get<List<SpriteSheet>>("spriteSheets");Get<Dictionary<string,int>>("spriteSheetsByName")["Explosion"]=sheets.Count;sheets.Add(sheet);
        var body=(Claw)Spawn(typeof(Claw));body.KillOnOffscreen=false;body.Break();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        body.PreThink();body.DoFrame();body.PostThink();
        int admitted=System.Math.Min(8,System.Math.Max(0,freeSlots-1));
        Assert.Equal(31-freeSlots+admitted,engine.Entities.OfType<XSharp.Enemies.X1.SkyClawFragment>().Count());
        var explosion=engine.Entities.OfType<XSharp.Engine.Entities.Effects.ExplosionEffect>().SingleOrDefault();
        if(freeSlots==0)Assert.Null(explosion);
        else Assert.Equal(31-freeSlots,Assert.IsAssignableFrom<IX1SmallPoolEffect>(explosion).NativeSlot);
        var expected=new RNG(1);
        for(int i=0;i<System.Math.Max(0,admitted-2);i++)expected.NextValue();
        Assert.Equal(expected.Value,engine.RNG.Value);
        var children=engine.Entities.OfType<XSharp.Enemies.X1.SkyClawFragment>()
            .Where(f=>f.NativeSlot>31-freeSlots).OrderBy(f=>f.NativeSlot).ToArray();
        Assert.Equal(admitted,children.Length);
        for(int i=0;i<children.Length;i++)
        {
            var child=children[i];child.NotifySpawn();child.PostSpawn();
            child.PreThink();child.DoFrame();child.PostThink();
            expected.NextValue();expected.NextValue();
            Assert.Equal(i==0 ? Direction.RIGHT : Direction.LEFT,child.Direction);
        }
        Assert.Equal(expected.Value,engine.RNG.Value);
    }

    [Fact]
    public void SkyClawAdmitsTwoConcurrentBodiesAndAllowsAnExplicitContentOverride()
    {
        Prepare(typeof(Claw));Target().NoClip=true;
        var first=Spawn(typeof(Claw));var second=Spawn(typeof(Claw));var third=Spawn(typeof(Claw));
        Assert.True(first.Alive && second.Alive);Assert.True(third.MarkedToRemove);
        Claw extra=engine.Entities.Create<Claw>(new{Origin=new Vector(100,100),ConcurrentLimit=0});
        extra.Spawn();extra.CreateResources();extra.NotifySpawn();extra.PostSpawn();
        Assert.True(extra.Alive && !extra.MarkedToRemove);
    }
}
