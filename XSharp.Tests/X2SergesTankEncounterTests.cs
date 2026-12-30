using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;
using Phase = XSharp.Bosses.X2.SergesTankPhase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class TankProbe(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    private SergesTank EnterSergesRoom(bool limited)
    {
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        PrepareFacingSprite<SergesTank>(SergesTankArt.Pilot, SergesTankArt.Sequence, 46);
        PrepareFacingSprite<SergesTankPart>(SergesTankArt.Equipment, SergesTankArt.Sequence, 46);
        PrepareFacingSprite<SergesTankShot>(SergesTankArt.Shots, SergesTankArt.Sequence, 46);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(SergesTankFragment).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(SergesTankFragment)) { Called = true };
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", "10.xlevel"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        engine.UseOriginalObjectSlots = limited;
        engine.CameraConstraintsBox = new Box(2560, 256, 256, 224);
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (2560, 256);
        var player = NewX2EncounterPlayer();
        player.Origin = (2600, 383);
        player.NoClip = true;
        player.InputLocked = player.Invincible = true;
        engine.Content.RegisterModule(new X2BossesModule());
        var marker = package.Entries["events/native.json"][69];
        var point = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, marker.GetProperty("id").GetUInt16(),
            engine, marker.GetProperty("subtype").GetUInt16(), point, out var body));
        var boss = Assert.IsType<SergesTank>(body);
        Assert.Same(boss, engine.Boss);
        Assert.False(boss.Alive);
        Assert.Equal(point, boss.Origin);
        engine.StartBossBattle();
        Assert.Equal(0, engine.DelayedActionFrames);
        Assert.True(engine.BossBattle && engine.BossIntroducing);
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        Assert.True(boss.Alive);
        TickTank(boss);
        Assert.False(player.InputLocked);
        return boss;
    }

    private void TickTank(SergesTank boss, int count = 1)
    {
        for (int t = 0; t < count; t++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var shot in engine.Entities.OfType<SergesTankShot>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
            {
                shot.PreThink();
                shot.DoFrame();
                shot.PostThink();
            }
            boss.PreThink();
            boss.DoFrame();
            boss.PostThink();
            foreach (var piece in engine.Entities.OfType<SergesTankFragment>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
            {
                piece.PreThink();
                piece.DoFrame();
                piece.PostThink();
            }
            engine.CompleteGameplaySpawns();
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SergesTankOwnsTheDoorAndAllLinkedRolesAcrossCameraAndGaugeGates(bool limited)
    {
        var boss = EnterSergesRoom(limited);
        TickTank(boss);
        Assert.True(boss.Assembled);
        Assert.Equal(Phase.Waiting, boss.Control.Phase);
        Assert.False(boss.BackgroundVisible);
        var parts = engine.Entities.OfType<SergesTankPart>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(12, parts.Length);
        Assert.All(parts, p => Assert.Same(boss, p.Owner));
        Assert.Equal(4, parts.Count(p => p.Kind == SergesTankPartKind.Cannon));
        Assert.Equal(4, parts.Count(p => p.Kind == SergesTankPartKind.Support));
        if (limited)
        {
            Assert.Equal(0x0ED8, boss.NativeSlot);
            Assert.Equal(new[] { 0x1518, 0x1548, 0x1578, 0x15A8, 0x0D18, 0x0D58, 0x0D98,
                0x0DD8, 0x0E18, 0x0E58, 0x0E98, 0x0F18 }, parts.Select(p => (int)p.NativeSlot));
        }
        engine.Camera.LeftTop = (2687, 256);
        TickTank(boss, 128);
        Assert.Equal(3040, boss.Control.HullX);
        Assert.Equal(Phase.Waiting, boss.Control.Phase);
        Assert.Equal(new[] { 2720, 2752, 2784, 2816 }, parts.Take(4).Select(p => p.Origin.X.Floor()));
        engine.Camera.LeftTop = (2688, 256);
        TickTank(boss);
        Assert.True(engine.Player.InputLocked);
        Assert.True(boss.BackgroundVisible);
        TickTank(boss, 239);
        Assert.Equal(Phase.Approaching, boss.Control.Phase);
        Assert.Equal(2920 * 256 + 128, boss.Control.HullX256);
        TickTank(boss);
        Assert.Equal((Phase.Filling, 2920), (boss.Control.Phase, boss.Control.HullX));
        Assert.Equal(new Vector(408, 1056), boss.BackgroundCameraPosition);
        Assert.Equal(new Vector(2912, 343), boss.Origin);
        Assert.Equal(new[] { 296, 336, 376, 416 }, parts.Where(p => p.Kind == SergesTankPartKind.Cannon)
            .Select(p => p.PixelOrigin.Y.Floor()));
        Assert.True(boss.HealthHUD.Visible);
        TickTank(boss, 59);
        Assert.Equal(0, boss.Health.Floor());
        TickTank(boss);
        Assert.Equal(1, boss.Health.Floor());
        TickTank(boss, 62);
        Assert.Equal(32, boss.Health.Floor());
        Assert.True(engine.BossIntroducing);
        TickTank(boss, 2);
        Assert.Equal(Phase.Cannons, boss.Control.Phase);
        Assert.False(engine.BossIntroducing);
        Assert.False(engine.Player.InputLocked);
        Assert.True(boss.IgnoreShots);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SergesTankTakesThePendingRoomAndLeavesANewerDestinationAlone(bool superseded)
    {
        var boss = EnterSergesRoom(true);
        var before = engine.CameraConstraintsBox;
        engine.Camera.NoConstraints = engine.NoCameraConstraints = false;
        engine.Camera.FocusOn = engine.Player;
        var type = typeof(CentipedeCamera);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var controller = engine.Entities.Create<CentipedeCamera>().Target;
        controller.Spawn();
        engine.CompleteGameplaySpawns();
        controller.PreThink();
        controller.DoFrame();
        var queued = new Box(2304, 256, 512, 224);
        controller.OnCameraConstraintsRequested(queued);
        TickTank(boss);
        Assert.Equal(new Box(2560, 256, 384, 224), controller.RequestedSceneBounds);
        Assert.Equal(before, engine.CameraConstraintsBox);
        Assert.False(controller.HasPendingBoundsRequest);
        var newer = new Box(1024, 256, 768, 224);
        if (superseded) controller.OnCameraConstraintsRequested(newer);
        boss.Kill();
        Assert.Equal(superseded ? newer : queued, controller.RequestedSceneBounds);
        Assert.Equal(superseded, controller.HasPendingBoundsRequest);
    }

    [Fact]
    public void SergesTankSupportsCarryXAndPinTheCameraOnlyAfterTheApproach()
    {
        var tank = EnterSergesRoom(true);
        var player = Assert.IsType<LadderGapPhysicsTests.Probe>(engine.Player);
        TickTank(tank);
        Assert.Equal(new Box(2560, 256, 384, 224), engine.CameraConstraintsBox);
        var support = engine.Entities.OfType<SergesTankPart>().Single(p =>
            p.Kind == SergesTankPartKind.Support && p.Ordinal == 0);
        FallAtX2Encounter(player, (2848 + FixedSingle.FromSubpixels(224), 361.5), Direction.RIGHT);
        TickTank(tank);
        Assert.Equal(Direction.DOWN, support.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(2847 + FixedSingle.FromSubpixels(224), 361.5), player.Origin);
        TickTank(tank, 127);
        Assert.Equal(2720, player.Origin.X.Floor());
        Assert.Equal(2560, engine.CameraConstraintsBox.Left.Floor());
        TickTank(tank);
        Assert.Equal(new Box(2688, 256, 256, 224), engine.CameraConstraintsBox);
        engine.Camera.LeftTop = (2688, 256);
        TickTank(tank, 367);
        Assert.Equal(362, player.Origin.Y.Floor());
        Assert.Equal(Direction.DOWN, support.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(2720 + FixedSingle.FromSubpixels(224), 362.5), player.Origin);
    }

    [Fact]
    public void SergesTankRetriesTheMissingSlotWithoutDuplicatingParts()
    {
        var boss = EnterSergesRoom(true);
        var enemies = SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).Pool;
        for (int i = 0; i < 8; i++) Assert.True(enemies.TryAllocate(5000 + i, out _));
        TickTank(boss, 3);
        Assert.False(boss.Assembled);
        Assert.Equal(11, engine.Entities.OfType<SergesTankPart>().Count());
        Assert.Equal(0, enemies.FreeCount);
        enemies.ReleaseController(5000);
        enemies.ReleaseController(5001);
        TickTank(boss);
        Assert.True(boss.Assembled);
        Assert.Equal(12, engine.Entities.OfType<SergesTankPart>().Count());
        Assert.Equal(0x0D18, boss.NativeSlot);
        boss.Kill();
        Assert.Equal(9, enemies.FreeCount);
        Assert.Equal(16, SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool.FreeCount);
        Assert.All(engine.Entities.OfType<SergesTankPart>(), p => Assert.True(p.MarkedToRemove));
    }

    private SergesTank ChargedTank()
    {
        var boss = EnterSergesRoom(true);
        engine.Camera.LeftTop = (2688, 256);
        TickTank(boss, 365);
        Assert.Equal(Phase.Cannons, boss.Control.Phase);
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SergesTankConsumesTheMatchingGunRequestEvenIfThereIsNoShotSlot(bool full)
    {
        var boss = ChargedTank();
        var shots = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        if (full)
            for (int i = 0; i < 8; i++) Assert.True(shots.TryAllocate(5000 + i, out _));
        engine.Player.Origin = (2720, 360);
        TickTank(boss, 18);
        Assert.Equal((373, 2), (boss.Control.PilotY, boss.Control.RequestedRow));
        TickTank(boss);
        Assert.Equal(-1, boss.Control.RequestedRow);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<SergesTankShot>());
            shots.ReleaseController(5000);
            TickTank(boss);
            Assert.Empty(engine.Entities.OfType<SergesTankShot>());
        }
        else
        {
            var shot = Assert.Single(engine.Entities.OfType<SergesTankShot>());
            Assert.Equal((4, 0x1318, new Vector(2872, 376)), (shot.Variant, (int)shot.NativeSlot, shot.Origin));
            TickTank(boss);
            Assert.Equal(254, shot.Heading);
            Assert.True(shot.Visible);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SergesTankAdvancesAfterEachGunAndDefersTheCommonDefeatUntilLanding(bool text)
    {
        var boss = ChargedTank();
        if (text) PrepareFortressText();
        var attack = new TankProbe(26) { Alive = true };
        var cannons = engine.Entities.OfType<SergesTankPart>().Where(p => p.Kind == SergesTankPartKind.Cannon)
            .OrderBy(p => p.Ordinal).ToArray();
        var original = engine.World.BackgroundLayout.GetMapFrom(new Vector(576, 1088) + Consts.WORLD_OFFSET);
        var player = engine.Player;
        player.Origin = (2700, 360);
        for (int i = 0; i < 4; i++)
        {
            attack.Hurt(cannons[i], 1);
            Assert.Equal(0, cannons[i].Health.Floor());
            Assert.Equal(4 - i, boss.Control.Remaining);
            TickTank(boss);
            Assert.Equal((1 << (i + 1)) - 1, boss.Control.Destroyed);
            if (i == 0)
            {
                var debris = engine.Entities.OfType<SergesTankFragment>().Where(f => !f.MarkedToRemove).ToArray();
                Assert.Equal(6, debris.Length);
                Assert.All(debris, f =>
                {
                    Assert.Equal((0xA7, SergesTankArt.Pilot, false), (f.Subtype, f.PaletteName, f.Visible));
                    Assert.Equal(cannons[0].PixelOrigin, f.PixelOrigin);
                });
                Assert.NotSame(original, engine.World.BackgroundLayout.GetMapFrom(new Vector(576, 1088) + Consts.WORLD_OFFSET));
                Assert.Same(engine.ResolveLevelMap("BackgroundTilemap", 18, true),
                    engine.World.BackgroundLayout.GetMapFrom(new Vector(576, 1088) + Consts.WORLD_OFFSET));
            }
            if (i == 3) break;
            Assert.True(cannons[i].MarkedToRemove);
            TickTank(boss, 65);
            Assert.Equal(2920 - 32 * (i + 1), boss.Control.HullX);
        }
        Assert.Equal((1, 72), (boss.Control.Remaining, cannons[3].Sweep));
        TickTank(boss, 30);
        Assert.Equal(72, cannons[3].Sweep);
        TickTank(boss, 8);
        Assert.Equal(new[] { 0xAC, 0xAD, 0xAE }, engine.Entities.OfType<SergesTankFragment>()
            .Where(f => !f.MarkedToRemove && f.Subtype is >= 0xAC and <= 0xAE)
            .OrderBy(f => f.NativeSlot).Select(f => f.Subtype));
        TickTank(boss, 63);
        Assert.Equal((1, 1), (boss.Control.Remaining, cannons[3].Sweep));
        TickTank(boss);
        Assert.Equal((0, 2), (boss.Control.Remaining, boss.Control.Signal));
        TickTank(boss);
        Assert.Equal(3, boss.Control.Signal);
        foreach (var (x, y, map) in new[] { (576, 1088, 0), (624, 1072, 8), (640, 1072, 9),
            (624, 1216, 10), (640, 1216, 11) })
            Assert.Same(engine.ResolveLevelMap("BackgroundTilemap", map, true),
                engine.World.BackgroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET));

        for (int i = 0; i < 150 && !boss.AcceptShots; i++) TickTank(boss);
        Assert.Equal(Phase.Exposed, boss.Control.Phase);
        Assert.True(boss.AcceptShots);
        Assert.Equal(2816, boss.Origin.X.Floor());
        var lemon = new TankProbe(0) { Alive = true };
        lemon.Hurt(boss, 10);
        TickTank(boss);
        Assert.Equal((31, 59), (boss.Health.Floor(), boss.Control.Flash));
        lemon.Hurt(boss, 10);
        Assert.Equal(31, boss.Health.Floor());
        TickTank(boss, 59);
        Assert.Equal(0, boss.Control.Flash);
        var final = new TankProbe(37) { Alive = true };
        final.Hurt(boss, 1);
        TickTank(boss);
        Assert.Equal(Phase.Defeat, boss.Control.Phase);
        TickTank(boss, 60);
        Assert.Equal(Phase.Defeat, boss.Control.Phase);
        TickTank(boss);
        Assert.Equal(Phase.Dialogue, boss.Control.Phase);
        if (text)
        {
            var hud = Assert.Single(engine.Entities.OfType<X2CapsuleDialogueHUD>());
            Assert.Equal(0x3A, hud.InitialMessageId);
            hud.InputOverride = Keys.START;
            TickTank(boss, 2);
            Assert.Equal(Phase.Dialogue, boss.Control.Phase);
            Assert.False(boss.Exploding);
            AssertFortressFade(boss, started: false);
            for (int i = 0; i < 300 && hud.DialogueSignals.Printing; i++) StepCrystalRoom(hud);
            Assert.False(hud.DialogueSignals.Printing);
        }
        TickTank(boss);
        Assert.Equal(Phase.Falling, boss.Control.Phase);
        TickTank(boss);
        var chips = engine.Entities.OfType<SergesTankFragment>().Where(f => !f.MarkedToRemove)
            .OrderBy(f => f.NativeSlot).ToArray();
        Assert.Equal(new[] { 0xB0, 0xB0, 0xB0, 0xB1 }, chips.Select(f => f.Subtype));
        Assert.Equal(SergesTankArt.Equipment, chips[3].PaletteName);
        for (int i = 0; i < 60 && !boss.Control.PilotLanded; i++) TickTank(boss);
        Assert.Equal((Phase.Landed, 419, 352), (boss.Control.Phase, boss.Control.PilotY, boss.Control.HullY));
        TickTank(boss);
        Assert.Equal(360, boss.Control.HullY);
        TickTank(boss, 39);
        Assert.Equal(Phase.Exit, boss.Control.Phase);
        Assert.False(boss.Exploding);
        TickTank(boss, 62);
        Assert.False(boss.Exploding);
        TickTank(boss);
        Assert.True(boss.Exploding);
        AssertFortressFade(boss, started: true);
        Assert.Equal(0, boss.ExplodingFrameCounter);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Boss Defeated", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Defeated"] = 0 });
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        TickTank(boss, 581);
        Assert.Equal(0, defeats);
        TickTank(boss);
        Assert.Equal(1, defeats);
    }
}
