using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Ostrich = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    public void OstrichReceivesCrystalHunterWhileTurningButReflectsItDuringWindup(
        bool rematch, bool right, bool windup)
    {
        int x = rematch ? 1712 : 6240;
        int floor = rematch ? 2016 : 960;
        int y = floor - 35;
        int dx = right ? 1 : -1;
        PrepareX2CameraPool(true);
        X2EncounterTerrain(rematch ? "12" : "07", new Box(x - 128, floor - 192, 256, 224));
        engine.StageSize = (256, 224);
        engine.Camera.LeftTop = (x - 128, floor - 192);
        engine.DrawScale = 1;
        engine.CommonAudio = CommonAudioProfile.X2;
        // Even an installation without an effect bank can use the legacy hit fallback.
        var channel = new Mock<SoundChannel>(MockBehavior.Loose, 0f);
        channel.SetupGet(c => c.MasterVolume).Returns(0f);
        channel.SetupGet(c => c.ConsoleMuted).Returns(true);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0, ["Enemy Helmet Hit"] = 0 });

        using var graphics = new StageGraphics(engine);
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<X2CrystalHunterWeapon>(BaseEngine.CrystalHunterSheet, "Original", 16);
        PrepareIndexedBossAtlas(typeof(OverdriveAtlas));
        typeof(OverdriveIce).GetMethod("Precache", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, null);
        engine.PrecachePalette("flashingPalette", Enemy.FLASHING_PALETTE);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(OverdriveOstrich), typeof(OverdriveIce) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        player.Origin = (x + 96 * dx, y);
        var boss = engine.Entities.Create<OverdriveOstrich>().Target;
        boss.Origin = (x, y - 10);
        boss.Rematch = rematch;
        boss.Spawn();
        engine.CompleteGameplaySpawns();

        // Enter the normal ground run using the controller's handoff. All
        // contacts and effects below run through the placed actor.
        var control = boss.Control;
        var input = new Ostrich.Input(x + 96 * dx, y, x - 128, floor - 192, 1, Grounded: true);
        for (int t = 0; t < 320 && control.Mode != Ostrich.State.Run; t++)
        {
            // The opening turns once. Face the player at the start of
            // the run to enter the protected windup immediately.
            var turn = t == 2 ? input with { ApproachResult = new(x, y - 10, right != windup) } : input;
            control.Advance(turn, p => p.Y >= y ? new((p.X, y), true) : new(p, false), () => 0);
        }
        Assert.Equal(Ostrich.State.Run, control.Mode);
        boss.Health = control.Health;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Visit()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            boss.PreThink();
            boss.DoFrame();
            boss.PostThink();
            foreach (var ice in engine.Entities.OfType<OverdriveIce>().OrderBy(i => i.NativeSlot).ToArray())
            {
                if (ice.Spawning) FinishSpawn(ice);
                else
                {
                    ice.PreThink();
                    ice.DoFrame();
                    ice.PostThink();
                }
            }
        }
        Visit();
        Assert.True(boss.Visible);
        Assert.Equal(windup ? 4 : 2, control.Step);
        var shot = engine.Entities.Create<X2CrystalHunterWeapon>(new
        {
            PlayerOwner = player,
            InitialDirection = right ? Direction.LEFT : Direction.RIGHT,
            Origin = boss.Origin
        }).Target;
        shot.SpawnInSlot(SnesObjectPoolController.X2PlayerWeapons(engine));
        FinishSpawn(shot);
        Assert.True(shot.CanHit(boss));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Visit();
        if (windup)
        {
            Assert.Equal((Ostrich.State.Run, 0, 32, 0),
                (control.Mode, control.ReceiverRow, control.Health, control.HitTimer));
            Assert.False(shot.CanHit(boss));
            Assert.Equal(0, shot.Damage.Floor());
            Assert.Empty(engine.Entities.OfType<OverdriveIce>());
            Assert.Equal((byte)0x2A, Assert.Single(cues).Command);
            return;
        }
        Assert.Equal(new byte[] { 0x20, 0x21 }, cues.Select(c => c.Command));
        Assert.All(cues, c =>
        {
            Assert.Equal(OriginalGame.X2, c.Game);
            Assert.Equal("Common", c.Context);
            Assert.Equal(engine.FrameCounter, c.Frame);
        });
        Assert.Equal((Ostrich.State.Recoil, 0, 29, 59), (control.Mode, control.Step, control.Health, control.HitTimer));
        Assert.False(boss.IsCrystallized);
        Assert.Equal(0, shot.Damage.Floor());
        var hitOrigin = boss.Origin;
        Visit();
        var follower = Assert.Single(engine.Entities.OfType<OverdriveIce>());
        Assert.Equal(hitOrigin.RoundToFloor(), follower.Origin.RoundToFloor());
        Assert.False(follower.Visible);
        Assert.Equal(hitOrigin.X.Floor() - dx, boss.Origin.X.Floor());
        Assert.Equal((4, 65), (control.Step, control.Timer));
        var ordinary = engine.GetPaletteByName("X2.OverdriveOstrich");
        var frozen = engine.GetPaletteByName("X2.OverdriveOstrich.Frozen");
        var sparkle = engine.GetPaletteByName("X2.OverdriveOstrich.Sparkle");
        Assert.Equal(0xE0E0E0, ordinary.GetColor(1).ToBgra() & 0xFFFFFF);
        Assert.Equal(0xB8D0F0, frozen.GetColor(1).ToBgra() & 0xFFFFFF);
        Assert.Equal(0xF8F8F8, sparkle.GetColor(1).ToBgra() & 0xFFFFFF);

        IInvocation Draw(Sprite actor, Palette expected)
        {
            var mock = Mock.Get(engine);
            mock.Invocations.Clear();
            actor.Render(null!);
            var call = Assert.Single(mock.Invocations, c => c.Method.Name == "RenderSprite");
            Assert.Same(expected, call.Arguments[1]);
            return call;
        }
        Draw(boss, frozen);
        for (int age = 1; age <= 65; age++)
        {
            Visit();
            if (age is 1 or 57 or 58 or 59 or 64)
            {
                // The hit timer restores the ordinary colors for exactly one
                // visit. The grounded freeze timer continues independently.
                var bodyDraw = Draw(boss, age == 58 ? ordinary : frozen);
                var iceDraw = Draw(follower, sparkle);
                Assert.Equal(boss.Origin.RoundToFloor(), follower.Origin.RoundToFloor());
                var queue = new Dictionary<Sprite, BaseEngine.MovieDraw>();
                engine.ObserveMovieDrawQueues(queue);
                Assert.Equal(queue[boss].Layer, queue[follower].Layer);
                Assert.True(queue[follower].Order > queue[boss].Order);
                var bodyPixels = X2IndexedActorPlane.Compose(engine, bodyDraw);
                var combined = X2IndexedActorPlane.Compose(engine, bodyDraw, iceDraw);
                int exposed = 0, sparkles = 0;
                for (int i = 0; i < combined.Length; i++)
                {
                    if (combined[i] != bodyPixels[i]) sparkles++;
                    else if (bodyPixels[i] != 0) exposed++;
                }
                Assert.True(sparkles > 0 && exposed > 0,
                    $"At ice age {age}, {sparkles} sparkle pixels and {exposed} body pixels were visible.");
            }
        }
        Assert.Equal(Ostrich.State.Volley, control.Mode);
        Assert.True(follower.Alive && follower.Visible);
        Draw(follower, sparkle);
        var shards = engine.Entities.OfType<OverdriveIce>().Where(i => i != follower).OrderBy(i => i.NativeSlot).ToArray();
        Assert.Equal(new[] { 0x8E, 0x8E, 0x8F, 0x8F, 0x8F }, shards.Select(i => i.Subtype));
        Assert.All(shards, s =>
        {
            Assert.Equal(boss.Direction, s.Direction);
            Assert.Equal("X2.OverdriveOstrich.Frozen", s.PaletteName);
            Assert.False(s.Visible);
        });
        Assert.Equal(new byte[] { 0x20, 0x21 }, cues.Select(c => c.Command));
    }
}
