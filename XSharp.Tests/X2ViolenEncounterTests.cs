using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;
using Phase = XSharp.Bosses.X2.ViolenControl.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class ViolenProbe(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ViolenDelayedSpawnUsesThePackagedBodyAndWeaponWithoutFixtureSheets(bool mount)
    {
        using var graphics = new StageGraphics(engine);
        PrepareFortressArt(mount);
        var boss = StartViolen(false, usePackagedArt: true);
        Assert.Equal(27, boss.SpriteSheet.GetFrameSequence("Original").Count);
        Assert.Equal(27, engine.GetSpriteSheetByName("X2.Violen.Flail").GetFrameSequence("Original").Count);
        Assert.Equal(8, engine.GetSpriteSheetByName("X2.Violen.Shot").GetFrameSequence("Original").Count);
    }

    [Fact]
    public void ViolenUsesPreparedBanksAndReplacesTheStageMusicAtEntryAndFullHealth()
    {
        using var graphics = new StageGraphics(engine);
        PrepareFortressArt(false);
        // Exercise the real eight-channel dispatch after sealing level assets.
        // Optional packs are absent here. Even a silent bank must have been declared.
        engine.SoundAssetsDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!.SetValue(engine, new Mock<WaveStreamFactory>().Object);
        Set("soundChannels", new List<SoundChannel>(new SoundChannel[8]));
        Set("precachedSoundsByName", new Dictionary<string, int>());
        List<(OriginalGame Game, byte Command, long Frame)> music = [];
        List<NativeSoundRequest> effects = [];
        engine.NativeMusicRequested += (game, command) => music.Add((game, command, engine.FrameCounter));
        engine.NativeSoundRequested += effects.Add;

        var boss = StartViolen(true, usePackagedArt: true);
        long entry = engine.FrameCounter;
        engine.RNG.UpdateSeed(0x634B);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        VisitViolen(boss, 121);
        Assert.True(engine.Player.InputLocked);
        VisitViolen(boss);
        Assert.False(engine.Player.InputLocked);
        VisitViolen(boss, 51);

        Assert.Contains(effects, e => e.Command == 0x15 && e.Context == "Common" && e.ChannelIndex == 0);
        Assert.Contains(effects, e => e.Command == 0x70 && e.Context == "Overlay-60" && e.Frame == entry + 143);
        Assert.Equal([(OriginalGame.X2, (byte)0x26, entry), (OriginalGame.X2, (byte)0x1B, entry + 122)], music);
    }

    private void PrepareFortressArt(bool mount)
    {
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        Mock.Get(engine).Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        if (mount) engine.RegisterAssetAssembly(GetType().Assembly);
        // The three roots prepare the actual body, child and projectile atlases.
        // Skip only the dependencies' own effects, sound and dialogue assets.
        Type[] unrelated =
        [
            typeof(Boss), typeof(X2CapsuleDialogueHUD),
            typeof(ViolenWeapon), typeof(ViolenVolley), typeof(ViolenEffect),
            typeof(SergesTankPart), typeof(SergesTankShot), typeof(SergesTankFragment),
            typeof(AgileFlyerArm), typeof(AgileFlyerShot), typeof(AgileFlyerSatellite), typeof(AgileFlyerBurst)
        ];
        Get<HashSet<Type>>("preparedEntityAssets").UnionWith(unrelated);
        foreach (var type in unrelated)
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OtherFortressBossesAlsoLoadPackagedSheets(bool mount)
    {
        using var graphics = new StageGraphics(engine);
        PrepareFortressArt(mount);
        engine.CallPrecacheAction<SergesTank>();
        engine.CallPrecacheAction<AgileFlyer>();
        foreach (string name in new[] { SergesTankArt.Equipment, SergesTankArt.Pilot, SergesTankArt.Shots })
            Assert.Equal(46, engine.GetSpriteSheetByName(name).GetFrameSequence(SergesTankArt.Sequence).Count);
        foreach (string name in new[] { AgileFlyerArt.Arms, AgileFlyerArt.Split, AgileFlyerArt.Volley })
            Assert.Equal(22, engine.GetSpriteSheetByName(name).GetFrameSequence("Original").Count);
        Assert.Equal(12, engine.GetSpriteSheetByName(AgileFlyerArt.Satellite).GetFrameSequence("Original").Count);
    }

    private Violen StartViolen(bool limited, bool dialogue = false, int occupied = 0, bool usePackagedArt = false)
    {
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        if (usePackagedArt)
            engine.CallPrecacheAction<Violen>();
        else
        {
            PrepareFacingSprite<Violen>("X2.Violen", "Original", 27);
            PrepareFacingSprite<ViolenWeapon>("X2.Violen.Flail", "Original", 27);
            PrepareFacingSprite<ViolenVolley>("X2.Violen.Shot", "Original", 8);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ViolenEffect).AssemblyQualifiedName!] =
                new PrecacheAction(typeof(ViolenEffect)) { Called = true };
        }
        if (dialogue) PrepareFortressText();

        var room = new Box(2560, 0, 256, 224);
        var package = X2EncounterTerrain("09", room);
        engine.UseOriginalObjectSlots = limited;
        engine.CameraConstraintsBox = room;
        engine.Camera.LeftTop = room.LeftTop;
        var player = NewX2EncounterPlayer();
        player.Origin = (2624, 164);
        player.NoClip = player.Invincible = player.InputLocked = true;
        engine.Content.RegisterModule(new X2BossesModule());
        var marker = package.Entries["events/native.json"][103];
        var location = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, marker.GetProperty("id").GetUInt16(),
            engine, marker.GetProperty("subtype").GetUInt16(), location, out var body));
        var boss = Assert.IsType<Violen>(body);
        Assert.Same(boss, engine.Boss);
        Assert.False(boss.Alive);
        engine.StartBossBattle();
        Assert.True(engine.BossIntroducing && engine.BossBattle);
        Assert.Equal(0, engine.DelayedActionFrames);
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        if (occupied != 0)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0xD18, 64, 15).Pool;
            for (int i = 0; i < occupied; i++)
                Assert.True(pool.TryAllocate(9000 + i, out _));
        }
        VisitViolen(boss);
        Assert.True(boss.Alive);
        Assert.Equal(occupied <= 13, boss.Visible);
        Assert.Equal(new Vector(2768, occupied <= 13 ? 0 : 16), boss.Origin);
        Assert.True(player.InputLocked);
        return boss;
    }

    private void VisitViolen(Violen boss, int count = 1)
    {
        for (int step = 0; step < count; step++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var shot in engine.Entities.OfType<ViolenVolley>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
                VisitViolenSprite(shot);
            VisitViolenSprite(boss);
            foreach (var part in engine.Entities.OfType<ViolenEffect>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
                VisitViolenSprite(part);
            engine.CompleteGameplaySpawns();
        }
    }

    private static void VisitViolenSprite(Sprite actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ViolenAdmitsJustOneBodyAndWeaponAndChangesBothArtAndFloor(bool limited)
    {
        var boss = StartViolen(limited);
        engine.RNG.UpdateSeed(0x634B);
        var flail = Assert.IsType<ViolenWeapon>(boss.WeaponPart);
        Assert.Equal(limited ? (0xD18, 0xD58) : (0, 0), ((int)boss.NativeSlot, (int)flail.NativeSlot));
        Assert.Equal(7, engine.Entities.OfType<ViolenEffect>().Count(p => p.IsLink));
        VisitViolen(boss, 36);
        Assert.Equal(165, boss.Origin.Y.Floor());
        Assert.True(flail.Visible && boss.CameraShakeActive);
        VisitViolen(boss, 86);
        Assert.Equal(32, boss.Health.Floor());
        Assert.True(boss.HealthHUD.Visible);
        Assert.False(engine.BossIntroducing || engine.Player.InputLocked);
        VisitViolen(boss, 50);
        var layout = engine.World.ForegroundLayout;
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0),
            layout.GetMapFrom(new Vector(2688, 96) + Consts.WORLD_OFFSET));
        VisitViolen(boss);
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0x10D),
            layout.GetMapFrom(new Vector(2688, 96) + Consts.WORLD_OFFSET));
        VisitViolen(boss, 82);
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0x53),
            layout.GetMapFrom(new Vector(2592, 112) + Consts.WORLD_OFFSET));
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0x10D),
            layout.GetMapFrom(new Vector(2624, 64) + Consts.WORLD_OFFSET));
        VisitViolen(boss, 61);
        Assert.Equal(new Vector(2655, 78), flail.PixelOrigin);
        Assert.Equal(0x6E54, engine.RNG.Value);
        Assert.Equal(5, engine.Entities.OfType<ViolenEffect>().Count(p => !p.IsLink));
        Assert.Equal(23, flail.CurrentAnimation.CurrentFrame);
        Assert.Equal(6, flail.ContactDamage.Floor());
    }

    [Fact]
    public void ViolenWaitsForTheWeaponSlotAndReleasesInputIfRemovedDuringEntry()
    {
        List<byte> music = [];
        engine.NativeMusicRequested += (_, command) => music.Add(command);
        var boss = StartViolen(true, occupied: 14);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0xD18, 64, 15).Pool;
        VisitViolen(boss, 4);
        Assert.Equal(0, pool.FreeCount);
        Assert.Empty(music);
        Assert.Equal(Phase.Entry, boss.Control.State);
        Assert.Empty(engine.Entities.OfType<ViolenEffect>());
        Assert.Single(engine.Entities.OfType<ViolenWeapon>());
        pool.Release(9000, Vector.NULL_VECTOR);
        VisitViolen(boss);
        Assert.Equal((byte)0x26, Assert.Single(music));
        Assert.Equal(Phase.Falling, boss.Control.State);
        Assert.Equal(0xD18, boss.WeaponPart!.NativeSlot);
        Assert.Equal(7, engine.Entities.OfType<ViolenEffect>().Count());
        Assert.Equal(0, pool.FreeCount);
        boss.Kill();
        Assert.Equal(2, pool.FreeCount);
        Assert.Empty(engine.Entities.OfType<ViolenEffect>().Where(e => e.Alive && !e.MarkedToRemove));
        Assert.False(engine.Player.InputLocked || engine.Player.Invincible || engine.BossIntroducing);
    }

    [Fact]
    public void ViolenProjectileMatchesEveryLaunchHeadingUntilTheSlotIsReleased()
    {
        var boss = StartViolen(false);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        foreach (bool right in new[] { false, true })
        {
            typeof(ViolenControl).GetProperty(nameof(ViolenControl.FacingRight))!.SetValue(boss.Control, right);
            for (int variant = 0; variant < 15; variant++)
            {
                Assert.True(ViolenVolley.Launch(boss, variant));
                engine.CompleteGameplaySpawns();
                var shot = Assert.Single(engine.Entities.OfType<ViolenVolley>().Where(s => s.Alive && !s.MarkedToRemove));
                shot.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(2688, 169), FixedSingle.FromPixelsAndSubPixels(112, 200));
                int t;
                for (t = 0; t < 80; t++)
                {
                    VisitViolenSprite(shot);
                    if (shot.MarkedToRemove || !shot.Alive) break;
                    // The CPU control serializes all three coordinate
                    // bytes, including the sign when the shot clears Y 0.
                    writer.Write((shot.Origin.X.RawValue >> 8) & 0xFFFFFF);
                    writer.Write((shot.Origin.Y.RawValue >> 8) & 0xFFFFFF);
                    writer.Write(shot.Velocity.X.RawValue >> 8);
                    writer.Write(-shot.Velocity.Y.RawValue >> 8);
                    writer.Write((int)shot.CurrentAnimation.CurrentFrame);
                    writer.Write(shot.Visible ? 1 : 0);
                }
                Assert.InRange(t, 1, 79);
                writer.Write(t);
            }
        }
        Assert.Equal("78E23AE8161063C9739290F7270D244B512C96AD7843FC4D2A52136B8AF7FA1C",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void ViolenVolleyRespectsTheSharedPoolAndWaitsForItsFirstMovement()
    {
        var boss = StartViolen(true);
        for (int i = 14; i > 4; i--) Assert.Equal(i >= 7, ViolenVolley.Launch(boss, i));
        engine.CompleteGameplaySpawns();
        var shots = engine.Entities.OfType<ViolenVolley>().OrderBy(shot => shot.NativeSlot).ToArray();
        Assert.Equal(8, shots.Length);
        Assert.Equal(0x1318, shots.First().NativeSlot);
        Assert.Equal(0x14D8, shots.Last().NativeSlot);
        var first = shots.First();
        VisitViolenSprite(first);
        Assert.Equal(new Vector(2786, 41), first.PixelOrigin);
        Assert.Equal(0, first.CurrentAnimation.CurrentFrame);
        var origin = first.Origin;
        // Rendering suppression cannot revoke the native visibility result.
        first.Visible = false;
        VisitViolenSprite(first);
        Assert.True(first.Alive && !first.MarkedToRemove);
        Assert.Equal(origin + first.Velocity, first.Origin);
        Assert.Equal(2, first.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void ViolenDoesNotAcceptTheProtectedDamageExceptionWhileItChangesBlocks()
    {
        var boss = StartViolen(true);
        VisitViolen(boss, 122);
        Assert.False(boss.Control.Scanning);
        VisitViolen(boss);
        Assert.True(boss.Control.Scanning);
        Assert.Equal(0, boss.Control.Receiver);
        new ViolenProbe(4) { Alive = true }.Hurt(boss, 8);
        Assert.Equal(32, boss.Health.Floor());
    }

    [Fact]
    public void ViolenKeepsTheRoomUntilGroundDialogueAndTheFinalDefeatPoll()
    {
        var boss = StartViolen(true, dialogue: true);
        var player = Assert.IsType<LadderGapPhysicsTests.Probe>(engine.Player);
        VisitViolen(boss, 173);
        Assert.Equal(0x1F, boss.Control.Receiver);
        var lemon = new ViolenProbe(0) { Alive = true };
        lemon.Hurt(boss, 20);
        VisitViolen(boss);
        Assert.Equal(31, boss.Health.Floor());
        Assert.Equal(5, boss.Control.Receiver);
        lemon.Hurt(boss, 20);
        Assert.Equal(31, boss.Health.Floor());
        // Protected row five still admits the Giga Crush column.
        var crush = new ViolenProbe(4) { Alive = true };
        for (int i = 1; i <= 4; i++)
        {
            crush.Hurt(boss, 1);
            VisitViolen(boss);
            Assert.Equal(System.Math.Max(0, 31 - i * 8), boss.Control.Health);
        }
        Assert.Equal(Phase.Lethal, boss.Control.State);
        VisitViolen(boss, 61);
        Assert.Equal(Phase.WaitForFloor, boss.Control.State);
        Assert.Null(boss.WeaponPart);
        VisitViolen(boss, 3);
        Assert.Empty(engine.Entities.OfType<X2CapsuleDialogueHUD>());
        player.NoClip = false;
        player.Origin = (2624, 191 - (player.CollisionBox.Bottom - player.Origin.Y));
        player.Velocity = Vector.NULL_VECTOR;
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        VisitViolen(boss);
        var hud = Assert.Single(engine.Entities.OfType<X2CapsuleDialogueHUD>());
        Assert.Equal(0x39, hud.InitialMessageId);
        hud.InputOverride = Keys.START;
        VisitViolen(boss, 2);
        Assert.Equal(Phase.Dialogue, boss.Control.State);
        Assert.False(boss.Exploding);
        AssertFortressFade(boss, started: false);
        for (int i = 0; i < 300 && hud.DialogueSignals.Printing; i++) VisitViolenSprite(hud);
        Assert.False(hud.DialogueSignals.Printing);
        VisitViolen(boss);
        Assert.Equal(Phase.Defeat, boss.Control.State);
        VisitViolen(boss, 61);
        Assert.False(boss.Exploding);
        VisitViolen(boss);
        Assert.True(boss.Exploding);
        AssertFortressFade(boss, started: true);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Boss Defeated", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Defeated"] = 0 });
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        VisitViolen(boss, 581);
        Assert.Equal(0, defeats);
        VisitViolen(boss);
        Assert.Equal(1, defeats);
        Assert.Equal(480, player.VictoryTimer);
    }
}
