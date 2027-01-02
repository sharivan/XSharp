using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe RecoilAgainstWall(OriginalGame game, bool armored)
    {
        var manager = new LevelTestGameManager(new LevelDefinition("contact", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = game switch
        {
            OriginalGame.X1 => PlayerProfile.X1Strict,
            OriginalGame.X2 => PlayerProfile.X2,
            _ => PlayerProfile.X3
        };
        engine.PlayerPhysics = engine.PlayerProfile.Physics;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        if (armored) engine.EquipArmor(ArmorParts.Body, new(game));
        PrepareHurtSound();
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (192, 208);
        player.DoHurtAnimation(Direction.RIGHT);
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X2RecoilAllocatesOneSmallEffectOnlyWithoutBodyAndWithSpace(bool body, bool full)
    {
        var player = RecoilAgainstWall(OriginalGame.X2, body);
        SelectSparkStage(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(i + 1000, out _));
        for (int i = 1; i <= 4; i++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Empty(engine.Entities.OfType<X2RecoilSpark>());
        }
        player.Tick(Keys.NONE, true);
        if (body || full)
        {
            Assert.Empty(engine.Entities.OfType<X2RecoilSpark>());
            return;
        }
        var spark = Assert.Single(engine.Entities.OfType<X2RecoilSpark>());
        Assert.True(pool.TryGetOwnedSlot(spark.Index, out var slot));
        Assert.Equal(0x1818, slot.Address);
        spark.NotifySpawn();
        spark.PostSpawn();
        Assert.False(spark.Visible);
        for (int age = 0; age <= 16; age++)
        {
            Assert.False(spark.MarkedToRemove);
            Assert.Equal(player.PixelOrigin, spark.PixelOrigin);
            player.Tick(Keys.NONE, true);
            spark.PreThink();
            spark.DoFrame();
            spark.PostThink();
        }
        Assert.True(spark.MarkedToRemove);
    }

    private void PrepareHurtSound()
    {
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(Mock.Of<ISoundStream>());
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
    }

    public static TheoryData<OriginalGame, bool, Keys, Direction, bool> WallRecoilInputs
    {
        get
        {
            var data = new TheoryData<OriginalGame, bool, Keys, Direction, bool>();
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
                foreach (bool body in new[] { false, true })
                {
                    data.Add(game, body, Keys.LEFT, Direction.LEFT, true);
                    data.Add(game, body, Keys.RIGHT, Direction.RIGHT, true);
                    data.Add(game, body, Keys.NONE, Direction.RIGHT, false);
                    data.Add(game, body, Keys.LEFT, Direction.RIGHT, false);
                    data.Add(game, body, Keys.RIGHT, Direction.NONE, false);
                }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(WallRecoilInputs))]
    public void RecoilContactMatchesOnlyTheHeldWallAfterInitialization(
        OriginalGame game, bool body, Keys held, Direction contact, bool exit)
    {
        var player = RecoilAgainstWall(game, body);
        player.ResolvedWallContact = contact;
        player.Tick(held);
        Assert.True(player.TakingDamage);
        player.ResolvedWallContact = contact;
        var before = player.Origin;
        player.Tick(held);
        Assert.Equal(exit, player.WallSliding);
        Assert.Equal(!exit, player.TakingDamage);
        Assert.Equal(exit ? 60 : 0, player.RemainingInvincibilityFrames);
        Assert.Equal(before + player.Velocity, player.Origin);
        if (exit)
        {
            Assert.Equal(contact, player.WallSlideDirection);
            var pose = Assert.IsType<Player.X1RequestPose>(player.MovementRequestPresentation);
            Assert.Equal("TakingDamage", pose.Sequence);
            Assert.Equal(1, pose.Index);
            Assert.Equal((byte) 3, player.X1MovementRequestTicks ?? player.X2MovementRequestTicks ?? player.X3MovementRequestTicks);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X1, false)]
    [InlineData(OriginalGame.X1, true)]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void RecoilContactReadsThePreviousTerrainSweepAndKeepsTheLastHurtImage(OriginalGame game, bool body)
    {
        var player = RecoilAgainstWall(game, body);
        const Keys held = Keys.RIGHT | Keys.JUMP;
        player.Tick(held, true);
        for (int y = 208; y <= 272; y += 16)
            engine.World.ForegroundLayout.AddMap((256, y), CollisionData.SOLID);
        // X1 has seven-pixel terrain probes. Both later games use six.
        int flush = game == OriginalGame.X1 ? 248 : 249;
        player.Origin = (flush + 0.8203125, 250.5703125);
        player.Velocity = (FixedSingle.FromSubpixels(138), body ? -1 : -2);
        player.ClearFloorContact();

        player.Tick(held, true);
        Assert.True(player.TakingDamage);
        Assert.Equal(Direction.RIGHT, player.ResolvedWallContact);
        Assert.Equal(FixedSingle.FromSubpixels(flush * 256 + 92), player.Origin.X);
        var contact = player.Origin;
        player.Tick(held, true);
        Assert.True(player.WallSliding);
        Assert.Equal(Direction.RIGHT, player.WallSlideDirection);
        Assert.Equal(contact + player.Velocity, player.Origin);
        Assert.Equal(60, player.RemainingInvincibilityFrames);
        var pose = Assert.IsType<Player.X1RequestPose>(player.MovementRequestPresentation);
        Assert.Equal((byte)(body ? 0x4D : 0x33), pose.Image);
        Assert.Equal(2, pose.Index);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2RecoilKeepsItsHorizontalSpeedOnSuccessiveWallCorrections(bool left, bool body)
    {
        var player = RecoilAgainstWall(OriginalGame.X2, body);
        player.Tick(Keys.NONE, true);
        for (int y = 208; y <= 272; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 240 : 256, y), CollisionData.SOLID);
        int flush = left ? 262 : 249;
        int speed = left ? -138 : 138;
        int fraction = left ? 6 : 249;
        player.Origin = (FixedSingle.FromSubpixels((flush + (left ? 1 : -1)) * 256 + fraction), 250);
        player.Velocity = (FixedSingle.FromSubpixels(speed), 0);
        player.ClearFloorContact();

        // The first subpixel sweep reaches the wall. On subsequent
        // sweeps only the integer coordinate is corrected ($08:CF94).
        for (int i = 0; i < 5; i++)
        {
            player.Tick(Keys.NONE, true);
            fraction = (fraction + speed) & 255;
            Assert.True(player.TakingDamage);
            Assert.Equal(FixedSingle.FromSubpixels(speed), player.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(flush * 256 + fraction), player.Origin.X);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void RecoilContactOnTheFifthVisitKeepsTheFlashCell(OriginalGame game, bool body)
    {
        var player = RecoilAgainstWall(game, body);
        for (int i = 0; i < 4; i++) player.Tick(Keys.LEFT, true);
        player.ResolvedWallContact = Direction.LEFT;
        player.Tick(Keys.LEFT, true);
        Assert.True(player.WallSliding);
        var pose = Assert.IsType<Player.X1RequestPose>(player.MovementRequestPresentation);
        Assert.Equal((byte)(body ? 0x4E : 0x34), pose.Image);
        Assert.Equal("TakingDamage", pose.Sequence);
        Assert.Equal(4, pose.Index);
    }

    [Theory]
    [InlineData(OriginalGame.X1, false, 31)]
    [InlineData(OriginalGame.X1, true, 30)]
    [InlineData(OriginalGame.X2, false, 31)]
    [InlineData(OriginalGame.X2, true, 22)]
    [InlineData(OriginalGame.X3, false, 31)]
    [InlineData(OriginalGame.X3, true, 22)]
    public void RecoilContactKeepsTheBodyDependentImpulseAndTerminalMarker(OriginalGame game, bool body, int exit)
    {
        var player = RecoilAgainstWall(game, body);
        var origin = player.Origin;
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-138), body ? -1 : -2), player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        for (int i = 2; i < exit; i++)
        {
            player.Tick(Keys.NONE);
            Assert.True(player.TakingDamage, $"Visit {i}");
            var cell = Assert.IsType<Player.X1AirPose>(player.NativeRecoilPresentation);
            int image = body ? 0x4D : 0x33;
            int offset = i <= 4 || i == exit - 1 ? 0 : i is 7 or 8 or 11 or 12 or 15 or 16 ? 2 : 1;
            Assert.Equal(image + offset, cell.Image);
            if (i == exit - 1) Assert.Equal((26, (byte)4), (cell.Index, cell.Ticks));
        }
        // The terminal marker already committed on the previous visit.
        // An otherwise eligible wall contact cannot take priority now.
        var last = player.Origin;
        if (game == OriginalGame.X1)
            Assert.Equal(FixedSingle.FromSubpixels(body ? 1472 : 1344), player.Velocity.Y);
        player.ResolvedWallContact = Direction.RIGHT;
        player.Tick(Keys.RIGHT);
        Assert.True(player.Falling);
        Assert.False(player.WallSliding);
        Assert.Equal(last, player.Origin);
        Assert.Equal(60, player.RemainingInvincibilityFrames);
        if (game == OriginalGame.X1)
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(-138),
                FixedSingle.FromSubpixels(body ? 1408 : 1344)), player.Velocity);
    }
}
