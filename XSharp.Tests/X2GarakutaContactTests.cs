using System.Reflection;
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
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class GarakutaTarget : Player
    {
        public List<int> Requests { get; } = [];
        public bool DashBox { get; set; }
        protected override Box GetHitbox() => DashBox ? Consts.DASHING_HITBOX : Consts.HITBOX;
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Requests.Add(damage.Floor());
            return false;
        }
    }

    private GarakutaPiece Returner(byte subtype, Vector point, Direction facing)
    {
        var owner = engine.Entities.Create<GarakutaRobot>().Target;
        owner.Origin = point + (64, 0);
        owner.Direction = facing;
        owner.Alive = true;
        var piece = engine.Entities.Create<GarakutaPiece>().Target;
        piece.Initialize(owner, subtype, new SnesObjectSlot((ushort)(0x1318 + (subtype & 1) * 64), 0xC0, 0x40));
        piece.Spawn();
        piece.CreateResources();
        piece.NotifySpawn();
        piece.PostSpawn();
        return piece;
    }

    // Place the moving piece just before its next home step. The supplied
    // point is the measured anchor after movement, not the previous one.
    private void VisitReturner(GarakutaPiece piece, Vector point, bool initialization = false)
    {
        var sample = new GarakutaPieceMotion(point - (0, 64), piece.Direction, piece.Motion.Subtype, () => 128);
        sample.Advance(piece.Body.Target.Origin);
        var position = point - sample.Velocity + (.75, .25);
        typeof(GarakutaPieceMotion).GetProperty(nameof(GarakutaPieceMotion.Origin), BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(piece.Motion, position);
        piece.Origin = position;
        if (!initialization)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        piece.PreThink();
        piece.DoFrame();
        piece.PostThink();
        Assert.Equal(initialization ? position : point + (.75, .25), piece.Origin);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void GarakutaHomeStepsUseOneMirrorAndClosedEdges(bool limited, bool right)
    {
        PrepareX2CameraPool(limited);
        Prepare(typeof(GarakutaRobot));
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(GarakutaTarget).AssemblyQualifiedName!] =
            new(typeof(GarakutaTarget)) { Called = true };
        var player = engine.Entities.Create<GarakutaTarget>().Target;
        player.Alive = true;
        player.Health = 16;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.Camera.NoConstraints = true;
        // Event 112. Each pair is released by a different layer.
        (int X, int Y, int Dx, int Dy, int W, int H)[] cases =
            [(3980, 1758, 2, -33, 4, 4), (3865, 1757, 8, -14, 6, 7),
             (3963, 1757, 2, -29, 6, 6), (3814, 1757, 5, -13, 6, 6)];
        for (byte i = 0; i < cases.Length; i++)
        {
            var (x, y, dx, dy, rx, ry) = cases[i];
            if (right) dx = -dx;
            var point = new Vector(x, y);
            engine.Camera.SetOrigin(point, false);
            var piece = Returner(i, point, right ? Direction.RIGHT : Direction.LEFT);
            Assert.Equal(1, piece.ContactDamage.Floor());
            Assert.False(piece.Visible);
            Assert.Equal<byte?>(2, piece.ReleasedQueue);
            var contact = Assert.IsAssignableFrom<INativeProjectileContact>(piece);
            Assert.Equal(4, contact.NativeProjectileId);
            Assert.Equal<byte?>(0, contact.ShieldResponse);

            // The vertical check narrows the gate to the prior submission
            // byte. A fresh piece cannot hurt until its first draw request.
            piece.Body.Target.Origin = point + (0, 64);
            player.DashBox = false;
            player.Origin = point + (dx, dy + 1);
            player.Requests.Clear();
            VisitReturner(piece, point);
            Assert.Empty(player.Requests);
            Assert.True(piece.Visible);
            VisitReturner(piece, point);
            Assert.Equal(1, Assert.Single(player.Requests));

            // A displacement along X of at least two keeps the status word
            // wide. The populated animation flags admit an unsubmitted piece.
            piece.Body.Target.Origin = point + (64, 0);
            piece.Visible = false;
            foreach (bool dash in new[] { false, true })
            {
                player.DashBox = dash;
                int rxSum = rx + 6, rySum = ry + (dash ? 8 : 14);
                void Check(int ox, int oy)
                {
                    player.Origin = point + (dx + ox, dy + oy + (dash ? -5 : 1)) + (.25, .75);
                    player.Requests.Clear();
                    VisitReturner(piece, point);
                    var hit = piece.Hitbox.RoundOriginToFloor();
                    Assert.Equal(x + dx - rx, hit.Left.Floor());
                    Assert.Equal(x + dx + rx, hit.Right.Floor());
                    Assert.Equal(y + dy - ry, hit.Top.Floor());
                    Assert.Equal(y + dy + ry, hit.Bottom.Floor());
                    if (System.Math.Abs(ox) <= rxSum && System.Math.Abs(oy) <= rySum)
                        Assert.Equal(1, Assert.Single(player.Requests));
                    else
                        Assert.Empty(player.Requests);
                }
                Check(0, 0);
                Check(-2 * dx, 0);
                for (int boundary = -1; boundary <= 1; boundary++)
                {
                    Check(rxSum + boundary, 0);
                    Check(-rxSum - boundary, 0);
                    Check(0, rySum + boundary);
                    Check(0, -rySum - boundary);
                }
            }
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void GarakutaOnlyAnActiveReturnerCanDebitXAtTheCorrectSide(bool limited, bool armor)
    {
        PrepareX2EncounterPlayer();
        PrepareX2CameraPool(limited);
        Prepare(typeof(GarakutaRobot));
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
        engine.Camera.LeftTop = (3736, 1632);
        if (armor) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        var point = new Vector(3865, 1757);
        var piece = Returner(1, point, Direction.LEFT);
        player.Origin = (3873, 1744);
        VisitReturner(piece, point, initialization: true);
        Assert.Equal(16, player.Health.Floor());
        player.Origin = (3857, 1744);
        VisitReturner(piece, point);
        Assert.Equal(16, player.Health.Floor());
        player.Origin = (3873, 1744);
        VisitReturner(piece, point);
        Assert.Equal(15, player.Health.Floor());
        VisitReturner(piece, point);
        Assert.Equal(15, player.Health.Floor());
    }
}
