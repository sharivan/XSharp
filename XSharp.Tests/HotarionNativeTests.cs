using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void StepHotarion(XSharp.Enemies.X1.Hotarion body)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        body.PreThink(); body.DoFrame(); body.PostThink();
    }
    [Fact]
    public void HotarionUsesTheNativeSixPixelHorizontalFlightInsteadOfGenericIdle()
    {
        Prepare(typeof(XSharp.Enemies.X1.Hotarion)); Target().Origin = (200, 100);
        var body = Spawn(typeof(XSharp.Enemies.X1.Hotarion)); body.KillOnOffscreen = false;
        for (int i = 0; i < 2; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            body.PreThink(); body.DoFrame(); body.PostThink();
        }
        Assert.Equal(new Vector(112, 100), body.Origin);
        Assert.Equal("Original", body.CurrentAnimationName);
    }

    [Fact]
    public void HotarionTrailsUseTheirOwnFramesWithoutProjectilesOrRng()
    {
        Prepare(typeof(XSharp.Enemies.X1.Hotarion)); Target().Origin = (200, 100);
        var body = (XSharp.Enemies.X1.Hotarion)Spawn(typeof(XSharp.Enemies.X1.Hotarion)); body.KillOnOffscreen = false;
        int draws = 0; engine.RNG.Advanced += (_, _) => draws++;
        for (int i = 0; i < 30; i++) StepHotarion(body);
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());
        var trails = engine.Entities.OfType<XSharp.Enemies.X1.HotarionTrail>().ToArray();
        Assert.Equal(10, trails.Length); Assert.Equal(0, draws);
        foreach (var trail in trails)
        {
            trail.CreateResources(); trail.NotifySpawn(); trail.PostSpawn();
            trail.PreThink(); trail.DoFrame(); trail.PostThink();
            Assert.InRange(trail.CurrentAnimation.CurrentFrame, 3, 7);
            Assert.False(trail.CheckTouchingEntities);
        }
        Assert.Equal(0, draws);
    }

    [Fact]
    public void HotarionLimitsConcurrentBodiesAndKeepsOneSceneOverlay()
    {
        Prepare(typeof(XSharp.Enemies.X1.Hotarion)); Target();
        var first = Spawn(typeof(XSharp.Enemies.X1.Hotarion)); var second = Spawn(typeof(XSharp.Enemies.X1.Hotarion));
        var rejected = Spawn(typeof(XSharp.Enemies.X1.Hotarion));
        Assert.False(first.MarkedToRemove); Assert.False(second.MarkedToRemove); Assert.True(rejected.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.HotarionLightMask>());
    }

    private sealed class HotarionDamageProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => 0;
    }

    [Fact]
    public void HotarionNormalBusterUsesRowOneAndEmitsOneExplosionAndOneDropDrawBeforeCollapse()
    {
        Prepare(typeof(XSharp.Enemies.X1.Hotarion)); Target();
        var sheet = new MemorySheet(); sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets"); Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count; sheets.Add(sheet);
        var body = (XSharp.Enemies.X1.Hotarion)Spawn(typeof(XSharp.Enemies.X1.Hotarion)); body.KillOnOffscreen = false;
        int draws = 0; engine.RNG.Advanced += (_, _) => draws++;
        var probe = new HotarionDamageProbe(); typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.Hurt(body, 1);
        Assert.Equal(0, body.Health.Floor()); Assert.True(body.OriginalControl.Closing);
        Assert.False(body.MarkedToRemove); Assert.Equal(1, draws); Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 0; i < 25 && !body.MarkedToRemove; i++) StepHotarion(body);
        Assert.True(body.MarkedToRemove); Assert.Equal(1, draws); Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }
}
