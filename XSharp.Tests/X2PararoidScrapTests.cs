using System.Reflection;
using System.Runtime.InteropServices;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.LevelEditing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 0, 4, 4, 8, 8, 6)]
    [InlineData(3, 1, 10, 10, 16, 12, 10)]
    [InlineData(5, 1, 10, 10, 16, 12, 10)]
    [InlineData(7, 2, 7, 8, 16, 16, 14)]
    public void PararoidScrapArtAndBoxUseTheSameRoll(
        ushort seed, int frame, int dx, int dy, int side, int width, int height)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(PararoidS38));
        using var graphics = new StageGraphics(engine);
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns((bool dispose, bool precache) => new PackagedStage.Sheet(dispose, precache) { KeepFrames = true });
        mock.Setup(h => h.CreateImageTextureFromStream(It.IsAny<Stream>(), It.IsAny<bool>()))
            .Returns((Stream stream, bool _) =>
            {
                using var png = new MemoryStream();
                stream.CopyTo(png);
                var (width, height, pixels) = ProjectPng.Decode(png.ToArray());
                var texture = engine.CreateEmptyTexture(width, height, Format.A8R8G8B8);
                var rect = texture.LockRectangle();
                try
                {
                    var row = new byte[4 * width];
                    for (int y = 0; y < height; y++)
                    {
                        Buffer.BlockCopy(pixels, y * row.Length, row, 0, row.Length);
                        Marshal.Copy(row, 0, rect.DataPointer + y * rect.Pitch, row.Length);
                    }
                }
                finally { texture.UnlockRectangle(); }
                return texture;
            });
        typeof(PararoidS38Debris).GetMethod("Precache", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, null);
        var dispatcher = PrepareScrapProjectiles();
        foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
        {
            engine.RNG.UpdateSeed(seed);
            Assert.True(dispatcher.SpawnPararoidScrap((3024, 406), facing));
            CompleteSpawns();
            var shot = engine.Entities.OfType<PararoidS38Scrap>().Last();
            var animation = shot.CurrentAnimation;
            Assert.Equal(frame, animation.CurrentFrame);
            Assert.Equal("Pararoid S-38 Debris", shot.SpriteSheetName);
            var local = animation.CurrentFrameBoundingBox;
            Assert.Equal(-dx, local.Left.Floor());
            Assert.Equal(-dy, local.Top.Floor());
            Assert.Equal(side, local.Width.Floor());
            Assert.Equal(side, local.Height.Floor());
            int left = facing == Direction.LEFT ? -dx : dx - side;
            Assert.Equal(3024 + left, animation.DrawBox.Left.Floor());
            Assert.Equal(406 - dy, animation.DrawBox.Top.Floor());
            Assert.Equal(width, shot.Hitbox.Width.Floor());
            Assert.Equal(height, shot.Hitbox.Height.Floor());
            Assert.Equal<byte?>(0, shot.ReleasedQueue);
            var contact = Assert.IsAssignableFrom<INativeProjectileContact>(shot);
            Assert.Equal(6, contact.NativeProjectileId);
            Assert.Equal<byte?>(3, contact.ShieldResponse);
            Assert.False(typeof(INativeProjectileContact).IsAssignableFrom(typeof(PararoidS38Debris)));
        }
    }

    private X2ActorDispatcher PrepareScrapProjectiles()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(PararoidS38Scrap), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(3008, 384, false);
        Assert.Equal(new Vector(2880, 256), engine.Camera.EventScroll);
        return dispatcher;
    }

    [Theory]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    [InlineData(false, false, false, false)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, false, true)]
    [InlineData(false, true, true, true)]
    public void PararoidScrapChecksThePlayerAfterSubmissionAndNeverDuringRebound(
        bool limited, bool armor, bool right, bool crossing)
    {
        PrepareX2EncounterPlayer();
        PrepareX2CameraPool(limited);
        Prepare(typeof(PararoidS38));
        var session = new DemoGameManager("scrap", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        var channel = new Mock<SoundChannel>(MockBehavior.Loose, 0f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        var player = NewX2EncounterPlayer();
        player.NoClip = false;
        player.Health = 16;
        if (armor) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        var dispatcher = PrepareScrapProjectiles();
        int sign = right ? 1 : -1;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        if (crossing)
        {
            // Uninterrupted throw in room one, and a mirrored armor control.
            engine.Camera.SetOrigin(right ? 3136 : 2944, 384, false);
            player.Origin = (3024 + sign * 133, 431);
            engine.RNG.UpdateSeed(3);
            clock.SetValue(engine, engine.FrameCounter + ((63 - dispatcher.CurrentLogicCounter) & 255));
        }
        else
        {
            player.Origin = (3024 + sign * 7, 407);
            engine.RNG.UpdateSeed((ushort)(1 + (limited ? 2 : 0) + (armor ? 4 : 0)));
        }
        Assert.True(dispatcher.SpawnPararoidScrap((3024, 406), right ? Direction.RIGHT : Direction.LEFT));
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<PararoidS38Scrap>());
        void Visit()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        int contact = crossing ? 35 : 2;
        for (int i = 1; i <= contact; i++)
        {
            Visit();
            Assert.Equal((FixedSingle)(3024 + sign * 3.5 * i), shot.Origin.X);
            Assert.Equal((FixedSingle)406 + FixedSingle.FromSubpixels(48 * i), shot.Origin.Y);
            Assert.True(shot.Visible, $"Visible at {i}, scroll {engine.Camera.EventScroll}, shot {shot.Origin}.");
            if (i < contact) Assert.Equal(16, player.Health.Floor());
        }
        Assert.Equal(armor ? 15 : 14, player.Health.Floor());
        player.Health = 16;
        player.Invincible = false;
        for (int i = 1; i <= (crossing ? 12 : 1); i++)
        {
            Visit();
            Assert.Equal(16, player.Health.Floor());
            Assert.Equal((FixedSingle)(-sign * 1.75), shot.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(48 + i * 64), shot.Velocity.Y);
            Assert.Equal(0, shot.ContactDamage.Floor());
            Assert.Equal(0, shot.Hitbox.Width.Floor());
            if (crossing) Assert.Equal(i % 2 == 0, shot.Visible);
        }
    }
}
