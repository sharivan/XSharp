using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X2.AgileFlyerPhase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class AgileAttack(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    private AgileFlyer EnterAgileRoom(bool limited = true, bool text = false)
    {
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        var type = typeof(AgileFlyer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        PrepareFacingSprite<AgileFlyerArm>(AgileFlyerArt.Arms, "Original", 22);
        PrepareFacingSprite<AgileFlyerShot>(AgileFlyerArt.Volley, "Original", 22);
        PrepareFacingSprite<AgileFlyerBurst>(AgileFlyerArt.Split, "Original", 22);
        PrepareFacingSprite<AgileFlyerSatellite>(AgileFlyerArt.Satellite, "Original", 12);
        if (text) PrepareFortressText();

        var package = X2EncounterTerrain("11", new Box(3072, 2960, 256, 384));
        engine.UseOriginalObjectSlots = limited;
        engine.CameraConstraintsBox = new Box(2816, 3072, 512, 224);
        engine.Camera.LeftTop = (3072, 3072);
        var player = NewX2EncounterPlayer();
        player.Origin = (3200, 3248);
        player.NoClip = true;
        player.InputLocked = player.Invincible = true;
        engine.Content.RegisterModule(new X2BossesModule());
        var marker = package.Entries["events/native.json"][104];
        var point = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, marker.GetProperty("id").GetUInt16(),
            engine, marker.GetProperty("subtype").GetUInt16(), point, out var body));
        var boss = Assert.IsType<AgileFlyer>(body);
        Assert.Same(boss, engine.Boss);
        Assert.False(boss.Alive);
        Assert.Equal(point, boss.Origin);
        engine.StartBossBattle();
        Assert.Equal(0, engine.DelayedActionFrames);
        Assert.True(engine.BossBattle && engine.BossIntroducing);
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        Assert.True(boss.Alive);
        return boss;
    }

    private void TickAgile(AgileFlyer boss, int count = 1)
    {
        static void Visit(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        for (int t = 0; t < count; t++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var shot in engine.Entities.OfType<AgileFlyerShot>().Where(s => s.Alive && !s.MarkedToRemove)
                         .OrderBy(s => s.ControllerPriority).ToArray())
                Visit(shot);
            Visit(boss);
            foreach (var piece in engine.Entities.OfType<AgileFlyerBurst>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
                Visit(piece);
            engine.CompleteGameplaySpawns();
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AgileFlyerAdmitsExactlyThreeRecordsAndHonorsTheGaugeAndCameraGates(bool limited)
    {
        var boss = EnterAgileRoom(limited);
        TickAgile(boss);
        Assert.Equal(new Box(3072, 3072, 256, 224), engine.CameraConstraintsBox);
        Assert.True(boss.ControlsBackground && !boss.BackgroundVisible);
        TickAgile(boss, 2);
        Assert.Equal((Phase.Descending, 3192, 3048), (boss.Control.Phase, boss.Control.X, boss.Control.Y));
        Assert.Equal(new Vector(1520, 1360), boss.BackgroundCameraPosition);
        Assert.True(boss.BackgroundVisible && boss.UpperBackgroundOverTerrain);
        Assert.False(boss.RepeatHorizontally);
        Assert.Equal((31, 31, 31), boss.BackgroundAddition);
        var arms = engine.Entities.OfType<AgileFlyerArm>().OrderBy(a => a.Index).ToArray();
        Assert.Equal(2, arms.Length);
        Assert.All(arms, arm => Assert.True(arm.Alive && !arm.Visible && arm.Owner == boss));
        Assert.Equal((false, true), (arms[0].Mirrored, arms[1].Mirrored));
        if (limited) Assert.Equal((0xD18, 0xD58, 0xD98),
            ((int)boss.NativeSlot, (int)arms[0].NativeSlot, (int)arms[1].NativeSlot));
        TickAgile(boss, 31);
        Assert.Equal((Phase.Descending, 3110), (boss.Control.Phase, boss.Control.Y));
        TickAgile(boss);
        Assert.Equal((Phase.Fading, 3112), (boss.Control.Phase, boss.Control.Y));
        TickAgile(boss, 60);
        Assert.Equal(1, boss.Control.Brightness);
        while (boss.Control.Phase == Phase.Fading && engine.FrameCounter < 102) TickAgile(boss);
        Assert.Equal(Phase.Filling, boss.Control.Phase);
        TickAgile(boss);
        Assert.Equal(0, boss.Health.Floor());
        TickAgile(boss);
        Assert.Equal(1, boss.Health.Floor());
        TickAgile(boss, 63);
        Assert.Equal(32, boss.Health.Floor());
        Assert.True(engine.Player.InputLocked && engine.BossIntroducing);
        TickAgile(boss);
        Assert.Equal((Phase.Active, 0x1E), (boss.Control.Phase, boss.Control.Receiver));
        Assert.False(engine.Player.InputLocked || engine.Player.Invincible || engine.BossIntroducing);
    }

    [Fact]
    public void AgileFlyerBackgroundAdditionLeavesTransparentPixelsAndNeutralNeighborsUntouched()
    {
        var transparent = new Color(172, 198, 150, 0);
        Assert.Equal(transparent, BaseEngine.HighwayPalette.AddFixedColor(transparent, (31, 31, 31)));
        var color = new Color(0xC6, 0x84, 0x42, 143);
        Assert.Equal(color, BaseEngine.HighwayPalette.AddFixedColor(color, default));
        Assert.Equal(new Color(255, 132, 66, 143), BaseEngine.HighwayPalette.AddFixedColor(color, (31, 0, 0)));
        Assert.Equal(new Color(255, 255, 255, 143), BaseEngine.HighwayPalette.AddFixedColor(color, (31, 31, 31)));
        Assert.Equal(default, ((IBackgroundScrollSource)new OverdriveRocket()).BackgroundAddition);
    }
}
