using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void MagneticDebrisCrossesXWithoutPostingContact(bool limited, bool armor, bool up)
    {
        PrepareX2EncounterPlayer();
        PrepareX2CameraPool(limited);
        var session = new DemoGameManager("magnet", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        var channel = new Mock<SoundChannel>(MockBehavior.Loose, 0f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        PrepareFacingSprite<MagneticScrap>(MagneticScrap.Sheet, "Original", 3);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(MagneticField).AssemblyQualifiedName!] =
            new(typeof(MagneticField)) { Called = true };
        var owner = engine.Entities.Create<MagneticField>().Target;
        // Magnetic area 2, $06:E9EB. Keep the complete vertical traversal,
        // including the boundary pixels that precede retirement.
        owner.FieldBounds = new Box(3424, 1528, 800, 216);
        var player = NewX2EncounterPlayer();
        player.Origin = (3620, 1640);
        player.NoClip = false;
        player.Health = 16;
        engine.Camera.LeftTop = (3492, 1528);
        if (armor)
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        foreach (var kind in new[] { MagneticDebris.Small, MagneticDebris.Large, MagneticDebris.Heavy })
        foreach (int dx in new[] { -32, 32, -1, 0, 1 })
        {
            var piece = engine.Entities.Create<MagneticScrap>().Target;
            piece.Begin(owner, kind, (3620 + dx, up ? 1744 : 1528), up);
            piece.Spawn();
            engine.CompleteGameplaySpawns();
            int crossed = 0;
            for (int visit = 0; visit < 400 && !piece.MarkedToRemove; visit++)
            {
                piece.PreThink();
                piece.DoFrame();
                piece.PostThink();
                if (piece.PixelOrigin.Y >= 1632 && piece.PixelOrigin.Y <= 1648)
                    crossed++;
                Assert.Equal(16, player.Health.Floor());
                Assert.Equal(3620 + dx, piece.PixelOrigin.X.Floor());
                Assert.Equal((int)kind, piece.CurrentAnimation.CurrentFrame);
            }
            Assert.True(crossed > 0);
            Assert.True(piece.MarkedToRemove);
            Assert.True(up ? piece.PixelOrigin.Y < 1528 : piece.PixelOrigin.Y > 1744);
            Assert.Equal(16, player.Health.Floor());
            Assert.False(player.Invincible);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MagneticScrapDrawsOnlyTheIndividualHeavyPieceAheadOfX(bool limited)
    {
        PrepareX2CameraPool(limited);
        PrepareFacingSprite<MagneticScrap>(MagneticScrap.Sheet, "Original", 3);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(MagneticField).AssemblyQualifiedName!] =
            new(typeof(MagneticField)) { Called = true };
        var owner = engine.Entities.Create<MagneticField>().Target;
        owner.FieldBounds = new Box(928, 792, 800, 168);
        var player = Target();
        // Keep one existing player entry in the same world pass while
        // all three kinds cross its position. No player update is needed.
        Get<List<Sprite>[]>("sprites")[0].Add(player);
        engine.Camera.LeftTop = (960, 760);
        player.Origin = (1088, 872);
        var pieces = new Dictionary<MagneticDebris, MagneticScrap>();
        foreach (var kind in new[] { MagneticDebris.Small, MagneticDebris.Heavy, MagneticDebris.Large })
        {
            var piece = engine.Entities.Create<MagneticScrap>().Target;
            pieces.Add(kind, piece);
            if (limited)
                piece.CameraEventSlotAddress = kind switch
                {
                    MagneticDebris.Heavy => 0x1318,
                    MagneticDebris.Small => 0x18B8,
                    _ => 0x18D8
                };
            piece.Begin(owner, kind, player.Origin, true);
            piece.Spawn();
            engine.CompleteGameplaySpawns();
        }
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(drawn);
        foreach (var (kind, piece) in pieces)
        {
            bool heavy = kind == MagneticDebris.Heavy;
            Assert.Equal((byte)(heavy ? 2 : 4), piece.ReleasedQueue);
            Assert.Equal(0, drawn[piece].Layer);
            Assert.Equal(heavy, drawn[piece].Order > drawn[player].Order);
        }
        Assert.True(drawn[pieces[MagneticDebris.Small]].Order > drawn[pieces[MagneticDebris.Large]].Order);
    }
}
