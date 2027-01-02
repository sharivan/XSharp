using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FusionStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LowerBodyBlocksAndHurtsFromAboveAndFromTheSide(bool above)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        var p = game.Player;
        game.PlayerGodMode = false;
        p.Invincible = false;
        var hp = p.Health;
        p.Origin = boss.Origin + (above ? (40, 4) : (-29, 36));
        p.Velocity = Vector.NULL_VECTOR;
        stage.Tick();
        var contact = boss.GetPlayerSolidContact(p);
        Assert.Equal(above ? Direction.DOWN : Direction.RIGHT, contact.BlockingSides);
        Assert.True(p.Health < hp);
    }

    [Theory]
    [InlineData(40, -89, Keys.NONE, Direction.DOWN)]
    [InlineData(-108, 39, Keys.RIGHT | Keys.DASH, Direction.RIGHT)]
    [InlineData(68, 39, Keys.LEFT | Keys.DASH, Direction.LEFT)]
    public void LowerBodyStillBlocksWhileProtectedAndHurtsAsSoonAsProtectionEnds(
        int x, int y, Keys input, Direction side)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        var player = game.Player;
        game.PlayerGodMode = true;
        player.Origin = boss.Origin + (x, y);
        player.Velocity = Vector.NULL_VECTOR;
        var hp = player.Health;
        for (int t = 0; t < 64; t++)
        {
            stage.Tick(input);
            var box = player.CollisionBox;
            if (side == Direction.DOWN)
                Assert.True(box.Bottom.Floor() <= boss.Origin.Y.Floor() + 18);
            else if (side == Direction.RIGHT)
                Assert.True(box.Right.Floor() <= boss.Origin.X.Floor() - 24);
            else
                Assert.True(box.Left.Floor() >= boss.Origin.X.Floor() + 64);
            if (t >= 30)
            {
                Assert.Equal(side, boss.GetPlayerSolidContact(player).BlockingSides);
                Assert.True(player.Landed);
            }
        }
        Assert.Equal(hp, player.Health);
        game.PlayerGodMode = false;
        player.Invincible = false;
        stage.Tick(input);
        Assert.Equal(side, boss.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(hp - 8, player.Health);
    }

    [Theory]
    [InlineData(-12, 32, false, 31, 16)]
    [InlineData(-12, 32, true, 32, 8)]
    [InlineData(44, 32, false, 31, 8)]
    [InlineData(44, 32, true, 32, 8)]
    [InlineData(-12, 1, false, 0, 16)]
    [InlineData(44, 1, false, 0, 16)]
    public void PelletAndBodyContactOnTheSameVisit(int offset, int hp, bool guarded, int bossHp, int playerHp)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        var player = game.Player;
        game.PlayerGodMode = false;
        player.Invincible = false;
        boss.Health = hp;
        if (guarded) boss.Invincible = true;
        player.Origin = boss.Origin + (0, offset);
        player.Velocity = Vector.NULL_VECTOR;
        NativeX3Buster shot = game.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = player, WeaponId = (byte)0,
            OverrideProfile = BusterProfile.X3, Origin = boss.Origin
        });
        shot.Spawn();
        stage.Tick();
        Assert.Equal(bossHp, boss.Health.Floor());
        Assert.Equal(playerHp, player.Health.Floor());
    }

    [Fact]
    public void DopplerEntranceUsesNativeMessagesAndReleasesAfterFusion()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var player = stage.Game.Player;
        var row = boss.Palette;
        stage.Game.PlayerGodMode = true;
        player.Hurt(boss, 1);
        Assert.Equal(31, boss.Health.Floor());
        Assert.NotSame(row, boss.Palette);
        Assert.True(boss.BackgroundVisible);
        for (int t = 1; t <= 60; t++)
        {
            stage.Tick();
            Assert.True(boss.BackgroundVisible);
            Assert.Equal(t < 60, boss.Invincible);
            bool flash = t < 60 && (player.X3LogicCounter & 2) == 0;
            Assert.Equal(flash, boss.Palette != row);
            Assert.Equal(flash, boss.OriginalObjectPalette == 0);
            if (t == 22)
            {
                var frozen = boss.Palette;
                stage.Game.FreezeSprites(5, player);
                for (int k = 0; k < 4; k++)
                {
                    stage.Tick();
                    Assert.True(boss.BackgroundVisible);
                    Assert.Same(frozen, boss.Palette);
                }
                stage.Game.UnfreezeSprites();
            }
            if (t == 30) player.Hurt(boss, 1);
            Assert.Equal(31, boss.Health.Floor());
        }
        player.Hurt(boss, 1);
        Assert.Equal(30, boss.Health.Floor());
    }

    private static Godkarmachine EnterBattle(PackagedStage stage)
    {
        stage.LoadX3(10, 2, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<Godkarmachine>());
        var songs = new List<byte>();
        game.NativeMusicRequested += (_, id) => songs.Add(id);
        for (int t = 0; t < 500 && (!player.Alive || !player.Landed || player.InputLocked || player.PlayerSpawning); t++)
            stage.Tick();
        var door = game.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.Y > 1792 && d.Origin.Y < 2048);
        for (int t = 0; t < 200 && door.State != BossDoorState.OPENING; t++) stage.Tick(Keys.RIGHT);
        Assert.Equal(BossDoorState.OPENING, door.State);
        var fade = Assert.IsAssignableFrom<IStageMusicEffect>(door);
        float first = fade.StageMusicGain;
        for (int t = 0; t < 710 && (!boss.Alive || boss.Control.Phase != FusionPhase.Dialogue); t++) stage.Tick();
        Assert.True(boss.Alive);
        Assert.Equal(FusionPhase.Dialogue, boss.Control.Phase);
        stage.Tick();
        Assert.True(fade.StageMusicGain < first);
        Assert.Empty(game.Entities.OfType<Dialogue>().Where(h => h.Alive));
        var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>().Where(h => h.Alive));
        Assert.Equal(0x4C, hud.InitialMessageId);
        Assert.Equal(2, game.Entities.OfType<GodkarmachinePart>().Count(p => p.Alive));
        bool printed = false;
        for (int i = 0; i < 1350 && boss.Control.Phase == FusionPhase.Dialogue; i++)
        {
            Assert.True(player.InputLocked);
            printed |= hud.TextState.HasValue;
            stage.Tick((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
        }
        Assert.True(printed);
        Assert.True(game.GameManager.HasSeenX3Dialogue(game, 0x4C));
        Assert.False(hud.Alive);
        var parts = game.Entities.OfType<GodkarmachinePart>().Where(p => p.Alive).ToArray();
        Assert.Equal(2, parts.Length);
        var colors = parts.Select(p => p.Palette.GetColor(1)).ToArray();
        for (int t = 0; t < 30; t++)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                var pixel = parts[i].Palette.GetColor(1);
                Assert.Equal(System.Math.Min(248, colors[i].R + 8 * t), (int)pixel.R);
                Assert.Equal(System.Math.Min(248, colors[i].G + 8 * t), (int)pixel.G);
                Assert.Equal(System.Math.Min(248, colors[i].B + 8 * t), (int)pixel.B);
                Assert.Equal(0, parts[i].Palette.GetColor(0).A);
            }
            int dx = System.Math.Min(t, 24);
            Assert.Equal(new[] {160 + dx, 208 - dx},
                parts.Select(p => (p.Origin.X - boss.Room.X).Floor()).Order().ToArray());
            stage.Tick();
        }
        Assert.Equal(FusionPhase.Flash, boss.Control.Phase);
        for (int t = 0; t < 65; t++) stage.Tick();
        Assert.Equal(FusionPhase.Reveal, boss.Control.Phase);
        Assert.Equal(1f, game.World.ForegroundLayout.FadingControl.FadingLevel.X);
        Assert.Equal(1f, game.World.BackgroundLayout.FadingControl.FadingLevel.X);
        Assert.Equal(0f, player.FadingControl.FadingLevel.X);
        var sample = new XSharp.Graphics.Color(8, 96, 232, 127);
        var channels = new[] { game.World.ForegroundLayout.FadingControl,
            game.World.BackgroundLayout.FadingControl, boss.FadingControl };
        for (int t = 0; t < 335; t++)
        {
            // WRAM changes after 24 visits. CGRAM presents it one visit later.
            int minimum = t < 24 ? 31 : System.Math.Max(0, 30 - (t - 24) / 8);
            Assert.Equal(FusionPhase.Reveal, boss.Control.Phase);
            Assert.Equal(minimum, boss.Control.RevealWhite);
            int rgb = (minimum << 3) | (minimum >> 2);
            foreach (var control in channels)
            {
                var color = FadingControl.Apply(sample, control);
                Assert.Equal(System.Math.Max(8, rgb), (int)color.R);
                Assert.Equal(System.Math.Max(96, rgb), (int)color.G);
                Assert.Equal(System.Math.Max(232, rgb), (int)color.B);
                Assert.Equal(127, color.A);
            }
            Assert.Equal(sample, FadingControl.Apply(sample, player.FadingControl));
            stage.Tick();
        }
        Assert.Equal(FusionPhase.Filling, boss.Control.Phase);
        for (int t = 0; t < 66; t++)
        {
            Assert.Equal(t / 2, boss.Control.Fill);
            stage.Tick();
        }
        Assert.Equal(0f, game.World.ForegroundLayout.FadingControl.FadingLevel.X);
        Assert.Equal(0f, game.World.BackgroundLayout.FadingControl.FadingLevel.X);
        Assert.True(boss.Control.Fighting);
        Assert.False(player.InputLocked);
        Assert.Equal(32, boss.Control.Fill);
        Assert.Equal(new byte[] { 0x17, 0x22 }, songs);
        return boss;
    }

    [Theory]
    [InlineData("high", "C481A2C21D09FD7A403EE6C805E949FF4C57A66004C9ACF24588A62AB0472428")]
    [InlineData("miss", "8B0A75B67DEC9E0422CFE0997479B8B3487BBAF4B39EEEBBFF4E4FE760C3CD74")]
    [InlineData("throw", "408A92DC434F0F66154DA8EE7B03199485C5D6B4EB6B1628729A412B650072A4")]
    [InlineData("grab", "713F0896E3E6FE0AE90F0FBF215583593054774B447A55DEA59AC0D37F7FA0FF")]
    public void HandsReplayTheDoorwayInputsThroughBothMissesAndTheTwoHealthOutcomes(string trial, string digest)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        var x = game.Player;
        game.PlayerGodMode = false;
        game.HealthCapacity = x.Health = trial == "throw" ? 32 : 16;
        game.RNG.UpdateSeed(1); // Choose the hand branch at the first attack.
        var room = boss.Room;
        using var bytes = new MemoryStream();
        using var record = new BinaryWriter(bytes);
        void Point(Vector position)
        {
            record.Write((position.X - room.X).RawValue >> 8);
            record.Write((position.Y - room.Y).RawValue >> 8);
        }
        void Hand(GodkarmachinePart? part)
        {
            if (part is not { Alive: true, MarkedToRemove: false })
            {
                record.Write(-1);
                return;
            }
            record.Write(part.CurrentAnimation.CurrentFrame);
            Point(part.Origin);
            record.Write(part.Velocity.X.RawValue >> 8);
            record.Write(part.Velocity.Y.RawValue >> 8);
        }

        GodkarmachinePart? palm = null, fist = null;
        int last = trial switch { "grab" => 3149, "throw" => 3261, _ => 2978 };
        for (int t = 2720; t <= last; t++)
        {
            var keys = Keys.NONE;
            if (trial == "high")
            {
                if (t is >= 2736 and < 2807) keys |= Keys.LEFT;
                if (t is >= 2746 and < 2766 or >= 2775 and < 2795 or >= 2800 and < 2820) keys |= Keys.JUMP;
            }
            else
            {
                int start = trial == "miss" ? 2766 : 2770;
                if (t >= start && t < start + 25) keys |= Keys.JUMP;
                if (trial == "miss" && t is >= 2800 and < 2823) keys |= Keys.RIGHT;
                // The reference holds Right outside the room. The impact shake
                // briefly moves the camera off the room anchor on alternate visits.
                if (trial == "throw" && t is >= 3156 and <= 3200 && (t & 1) == 0) keys |= Keys.RIGHT;
            }
            stage.Tick(keys);
            foreach (var hand in game.Entities.OfType<GodkarmachinePart>().Where(h => h.Alive && !h.MarkedToRemove))
            {
                palm ??= hand;
                if (palm != hand) fist ??= hand;
            }
            if (t is 2729 or 2730) Assert.Equal(t == 2729 ? 0 : 6, boss.Control.Pose);
            if (t == 2742) Assert.Null(palm);
            if (t == 2743) Assert.Equal(room + (140, 141), palm!.Origin);
            if (t == 2783) Assert.Equal(room + (130, 141), palm!.Origin);
            if (trial is "high" or "miss") Assert.Equal(16, x.Health.Floor());
            if (trial == "high" && t is >= 2796 and <= 2800)
            {
                Assert.Equal(22, (x.Origin.X - room.X).Floor());
                int target = t switch { 2797 => 20, 2800 => 22, _ => 21 };
                Assert.Equal(target, (x.X3PursuitTarget.X - room.X).Floor());
            }

            Point(x.Origin);
            record.Write(x.Health.Floor());
            Point(boss.Origin);
            record.Write(boss.Control.Pose);
            Hand(palm);
            Hand(fist);
        }
        Assert.NotNull(fist);
        // linux_x3_godkarmachine.hand_fingerprint reads the two BSNES traces.
        Assert.Equal(digest, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(32)]
    [InlineData(16)]
    public void HookLiftsXIntoTheCeilingBeforeTheSecondHandArrives(int health)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        var x = game.Player;
        game.PlayerGodMode = false;
        game.HealthCapacity = x.Health = health;
        x.Origin = boss.Room + (27, 175);
        game.RNG.UpdateSeed(1);
        for (int t = 0; t < 135 && !x.IsCaptured; t++) stage.Tick();
        Assert.Same(boss, x.CaptureOwner);
        var hook = Assert.Single(game.Entities.OfType<GodkarmachinePart>().Where(p => p.Alive));
        Assert.Equal(health - 6, x.Health.Floor());
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(32)), hook.Velocity);
        var contact = hook.Origin;
        var previous = contact;
        for (int t = 1; t <= 40; t++)
        {
            stage.Tick();
            Assert.Equal(previous.RoundToFloor(), x.Origin.RoundToFloor());
            Assert.Equal(contact + new Vector(0, FixedSingle.FromSubpixels(32 * t)), hook.Origin);
            previous = hook.Origin;
        }
        Assert.Equal(new Vector(0, -4), hook.Velocity);
        for (int t = 0; t < 48 && x.Health.Floor() == health - 6; t++) stage.Tick();
        Assert.Equal(health - 12, x.Health.Floor());
        Assert.Equal(20, (hook.Origin - boss.Room).Y.Floor());
        Assert.Equal(34, (x.Origin - boss.Room).Y.Floor());
        var ceiling = hook.Origin;
        for (int t = 0; t < 96; t++)
        {
            stage.Tick();
            Assert.Equal(ceiling, hook.Origin);
            Assert.Same(boss, x.CaptureOwner);
        }
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(32)), hook.Velocity);
        for (int t = 0; t < 60; t++) stage.Tick();
        Assert.Equal(ceiling + new Vector(0, FixedSingle.FromSubpixels(1920)), hook.Origin);
        Assert.Equal(new Vector(0, 4), hook.Velocity);
        for (int t = 0; t < 24; t++) stage.Tick();
        Assert.True(hook.Ready);
        Assert.InRange((hook.Origin - boss.Room).Y.Floor(), 120, 123);
        for (int t = 0; t < 110 && x.Health.Floor() == health - 12; t++) stage.Tick();
        Assert.Equal(System.Math.Max(0, health - 18), x.Health.Floor());
        if (health <= 18)
        {
            Assert.False(x.IsCaptured);
            return;
        }

        var fist = Assert.Single(game.Entities.OfType<GodkarmachinePart>().Where(p => p.Alive && p != hook));
        var strike = fist.Origin;
        var grip = hook.Origin;
        Assert.True(strike.X.Floor() < grip.X.Floor());
        Assert.Equal(new Vector(2, 0), fist.Velocity);
        var carry = strike.RoundToFloor();
        int moves = (carry.X.Floor() - boss.Room.X.Floor() - 20) / 4 + 1;
        for (int t = 1; t <= moves + 48; t++)
        {
            stage.Tick();
            Assert.True(fist.Visible && hook.Visible);
            Assert.Equal(strike, fist.Origin);
            Assert.Equal(grip, hook.Origin);
            var px = System.Math.Max(carry.X.Floor() - 4 * (t - 1), boss.Room.X.Floor() + 22);
            Assert.Equal(new Vector(px, carry.Y), x.Origin.RoundToFloor());
            if (t == moves) Assert.True(game.X3HorizontalImpactActive);
            Assert.Equal(t < moves + 48, x.IsCaptured);
            if (x.IsCaptured)
            {
                int pose = t == 1 ? 0x33 : t <= 4 ? 0x19 : t <= 8 ? 0x1A : 0x1B;
                Assert.Equal(pose, Assert.IsType<Player.X1AirPose>(x.X2CapturePresentation).Image);
            }
        }
        stage.Tick();
        Assert.Equal(grip + (2, 1), hook.Origin);
        Assert.Equal(strike + (2, -1), fist.Origin);
        Assert.True(fist.Returning && hook.Returning);
        for (int t = 0; t < 80 && boss.Control.Phase == FusionPhase.Returning; t++) stage.Tick();
        Assert.Equal(FusionPhase.Idle, boss.Control.Phase);
        Assert.False(x.IsCaptured);
        Assert.True(x.Landed);
    }

    [Theory]
    [InlineData(74)]
    [InlineData(175)]
    public void BothHandsCorrectHeightOnReturnAndDockWithinEightPixels(int playerY)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.Player.NoClip = true;
        game.Player.Origin = boss.Room + (48, playerY);
        game.RNG.UpdateSeed(1); // Select hook, then punch.
        GodkarmachinePart[] Hands() => game.Entities.OfType<GodkarmachinePart>()
            .Where(h => h.Alive && !h.MarkedToRemove).ToArray();

        for (int t = 0; t < 330 && Hands().Count(h => h.Returning) != 2; t++) stage.Tick();
        var hands = Hands();
        Assert.Equal(2, hands.Length);
        Assert.All(hands, h => Assert.True(h.Returning));
        var palm = hands.Single(h => System.Math.Abs((h.Origin.Y - boss.Origin.Y).Floor()) > 8);
        Assert.Equal(playerY < 138, palm.Origin.Y < boss.Origin.Y);
        int corrections = 0;
        for (int t = 0; t < 80 && Hands().Length != 0; t++)
        {
            var previous = Hands().Select(h => (Hand: h, h.Origin, YSpeed: h.Velocity.Y)).ToArray();
            stage.Tick();
            foreach (var (hand, origin, ySpeed) in previous)
            {
                int dy = boss.Origin.Y.Floor() - origin.Y.Floor();
                int correction = System.Math.Abs(dy) >= 4 ? System.Math.Sign(dy) : 0;
                var expected = origin + (2, correction);
                if (System.Math.Abs(expected.X.Floor() - boss.Origin.X.Floor()) < 8)
                    Assert.True(!hand.Alive || hand.MarkedToRemove);
                else
                {
                    Assert.True(hand.Alive);
                    Assert.Equal(expected, hand.Origin);
                    Assert.Equal(new Vector(2, ySpeed), hand.Velocity);
                    if (hand == palm && correction != 0) corrections++;
                }
            }
        }
        // The latch depends on X alone, even when the palm started too high to align.
        Assert.True(corrections > 0);
        Assert.Empty(Hands());
        stage.Tick();
        Assert.Equal(FusionPhase.Idle, boss.Control.Phase);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SplitReusesAnEarlierSlotOnTheNextPassAndKeepsDownFirstWhenShortOnSpace(bool onlyOne)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.Player.NoClip = true;
        game.Player.Origin = boss.Room + (48, 175);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(game).Pool;
        Assert.True(pool.TryAllocate(5000, out var previous));
        game.RNG.UpdateSeed(0);
        GodkarmachineShot[] Shots() => game.Entities.OfType<GodkarmachineShot>()
            .Where(s => (s.Alive || s.Spawning) && !s.MarkedToRemove)
            .OrderBy(s => s.CameraEventSlotAddress).ToArray();
        for (int t = 0; t < 180 && !Shots().Any(s => s.HitResponse == HitResponse.IGNORE); t++) stage.Tick();
        var wave = Assert.Single(Shots());
        Assert.True(previous.Address < wave.CameraEventSlotAddress);
        var origin = wave.Origin;
        if (onlyOne)
            for (int i = 0; i < 6; i++) Assert.True(pool.TryAllocate(5001 + i, out _));
        pool.Release(5000, Vector.NULL_VECTOR);
        for (int t = 0; t < 4; t++) stage.Tick();
        var pair = Shots();
        Assert.Equal(onlyOne ? 1 : 2, pair.Length);
        Assert.Equal(previous.Address, pair[0].CameraEventSlotAddress);
        Assert.True(pair[0].Spawning);
        if (!onlyOne)
        {
            Assert.True(pair[1].Alive);
            Assert.Equal(origin, pair[1].Origin);
            Assert.Equal(new Vector(0, -4), pair[1].Velocity);
        }
        stage.Tick();
        Assert.True(pair[0].Alive);
        Assert.Equal(origin, pair[0].Origin);
        Assert.Equal(new Vector(0, 4), pair[0].Velocity);
        Assert.True(pair[0].CurrentAnimation.Flipped);
        if (!onlyOne) Assert.Equal(origin - (0, 4), pair[1].Origin);
        stage.Tick();
        Assert.Equal(origin + (0, 4), pair[0].Origin);
    }

    [Theory]
    [InlineData(78, true)]
    [InlineData(175, true)]
    [InlineData(175, false)]
    public void WallSplitKeepsBothWavesAlongTheWallUntilFloorAndCeiling(int playerY, bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var boss = EnterBattle(stage);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.Player.NoClip = true;
        game.Player.Origin = boss.Room + (48, playerY);
        game.RNG.UpdateSeed(0); // Single cannon volley.
        GodkarmachineShot[] Shots() => game.Entities.OfType<GodkarmachineShot>()
            .Where(s => s.Alive && !s.MarkedToRemove).ToArray();
        for (int t = 0; t < 180 && !Shots().Any(s => s.HitResponse == HitResponse.IGNORE); t++) stage.Tick();
        var wave = Assert.Single(Shots());
        var impact = wave.Origin;
        Assert.Equal(32, (impact - boss.Room).X.Floor());
        Assert.Equal(playerY < 138, (impact - boss.Room).Y.Floor() < 138);
        Assert.Equal(HitResponse.IGNORE, wave.HitResponse);
        for (int t = 1; t <= 4; t++)
        {
            stage.Tick();
            if (t < 4) Assert.Same(wave, Assert.Single(Shots()));
        }
        var pair = Shots().OrderBy(s => s.Velocity.Y.Floor()).ToArray();
        Assert.Equal(2, pair.Length);
        Assert.All(pair, shot => Assert.Equal(impact, shot.Origin));
        Assert.DoesNotContain(wave, pair);
        Assert.Equal(new Vector(0, -4), pair[0].Velocity);
        Assert.Equal(new Vector(0, 4), pair[1].Velocity);
        Assert.False(pair[0].CurrentAnimation.Flipped);
        Assert.True(pair[1].CurrentAnimation.Flipped);
        var ends = new Dictionary<GodkarmachineShot, int>(ReferenceEqualityComparer.Instance);
        for (int n = 1; n <= 52 && Shots().Length != 0; n++)
        {
            stage.Tick();
            foreach (var shot in Shots())
            {
                Assert.Equal(impact.X, shot.Origin.X);
                var sign = shot == pair[0] ? -1 : 1;
                if (shot.HitResponse == HitResponse.IGNORE)
                {
                    ends.TryAdd(shot, n);
                    Assert.Equal(boss.Room.Y + (sign < 0 ? 24 : 183), shot.Origin.Y);
                    Assert.InRange(n - ends[shot], 0, 3);
                }
                else Assert.Equal(impact + (0, sign * 4 * n), shot.Origin);
            }
        }
        Assert.Equal(2, ends.Count);
        if (playerY == 175)
        {
            Assert.Equal(138, (impact - boss.Room).Y.Floor());
            Assert.Equal(11, ends[pair[1]]);
            Assert.Equal(29, ends[pair[0]]);
        }
        Assert.Empty(Shots());
    }
}
