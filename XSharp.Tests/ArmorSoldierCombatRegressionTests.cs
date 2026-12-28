using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using ArmorSoldier = XSharp.Enemies.X1.ArmorSoldier;
using ArmorSoldierDebris = XSharp.Enemies.X1.ArmorSoldierDebris;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void OccupiedArmorPunchReachesAStandingPlayerBeyondItsBody(int facing)
    {
        PrepareArmorContent();
        Floor();
        var type = typeof(PunchProbePlayer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PunchProbePlayer player = engine.Entities.Create<PunchProbePlayer>(new
        {
            Origin = new Vector(100 + facing * 40, 176)
        });
        player.Alive = true;
        player.Health = 32;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var actor = SpawnSoldier(0x80);
        actor.Origin = (100, 158);
        actor.Direction = facing < 0 ? Direction.LEFT : Direction.RIGHT;
        typeof(ArmorSoldier).GetMethod("Change", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(actor, new object[] { (byte) 8 });
        for (int i = 0; i < 14; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(3, player.LastDamage);
        Assert.Equal(29, player.Health.Floor());
    }

    [Theory]
    [InlineData(80, 232, Direction.LEFT)]
    // $83:C61D keeps CPX's carry on this side, so the offset is -31.
    [InlineData(320, 169, Direction.RIGHT)]
    public void EmptyRideArmorFacesThePlayerAndCopiesOnlyIntegerPosition(int playerX, int bodyX, Direction facing)
    {
        PrepareArmorContent();
        var player = Target();
        player.Origin = (playerX, 128);
        var vehicle = engine.Entities.Create<XSharp.Objects.X1.RideArmor>(new
        {
            Origin = new Vector(200, 128), NativeEventPlacement = true
        }).Target;
        vehicle.Spawn();
        vehicle.CreateResources();
        vehicle.NotifySpawn();
        vehicle.PostSpawn();
        Assert.Equal(new Vector(bodyX, 112), vehicle.Origin);
        Assert.Equal(facing, vehicle.Direction);
        player.Origin = (bodyX + 0.25, 129.5);
        var stored = new Vector(FixedSingle.FromSubpixels(376), 0);
        player.Velocity = stored;
        Assert.True(vehicle.TryMount(player));
        Assert.Equal(new Vector(bodyX + 0.25, 112.5), player.Origin);
        Assert.Equal(stored, player.Velocity);
    }

    [Fact]
    public void OccupiedArmorPunchDamagesTheMountedVehicleInsteadOfItsProtectedRider()
    {
        PrepareArmorContent();
        Target();
        var vehicle = (XSharp.Objects.X1.RideArmor) engine.Entities.Create<XSharp.Objects.X1.RideArmor>(new
        {
            Origin = new Vector(135, 100)
        });
        vehicle.Spawn();
        vehicle.CreateResources();
        vehicle.NotifySpawn();
        vehicle.PostSpawn();
        var player = engine.Player;
        player.Origin = (135, 100);
        // Use the same mount path as real gameplay, with the pilot protected inside the cockpit.
        Assert.True(vehicle.TryMount(player));
        vehicle.PreThink();
        vehicle.DoFrame();
        vehicle.PostThink();
        var actor = SpawnSoldier(0x80);
        actor.Origin = (100, 100);
        actor.Direction = Direction.RIGHT;
        typeof(ArmorSoldier).GetMethod("Change", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(actor, new object[] { (byte) 8 });
        for (int i = 0; i < 10; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(13, vehicle.Health.Floor());
        Assert.Equal(32, player.Health.Floor());
    }

    [Fact]
    public void ArmoredDestructionEmitsTwentyOriginalFragmentsAndScatteredBurstsBeforeItsFinalExplosion()
    {
        PrepareArmorContent();
        Target();
        var type = typeof(DestructionProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        DestructionProbe actor = engine.Entities.Create<DestructionProbe>(new
        {
            Origin = new Vector(100, 100),
            Subtype = (ushort) 0x80
        });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        int randomDraws = 0;
        engine.RNG.Advanced += (_, _) => randomDraws++;
        actor.Health = 0;
        for (int tick = 0; tick < 31; tick++)
        {
            typeof(BaseEngine).GetProperty("FrameCounter")!.SetValue(engine, (long) tick);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            if (tick == 0)
            {
                var fragments = engine.Entities.OfType<ArmorSoldierDebris>().ToArray();
                foreach (var piece in fragments)
                {
                    piece.CreateResources();
                    piece.NotifySpawn();
                    piece.PostSpawn();
                }
                Assert.Equal(20, fragments.Length);
                Assert.Equal(40, randomDraws);
                Assert.Equal(2, fragments.Count(p => p.Selector is 0x1C or 0x1D));
                Assert.All(fragments, p => { Assert.Equal(0, p.ContactDamage); Assert.False(p.CheckTouchingEntities); });
                foreach (var piece in fragments)
                {
                    var origin = piece.Origin;
                    short vx = piece.NativeVelocityX, vy = piece.NativeVelocityY;
                    piece.PreThink();
                    piece.DoFrame();
                    piece.PostThink();
                    Assert.Equal(origin + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-(vy - 0x30))), piece.Origin);
                }
            }
            if (tick < 30)
                Assert.Equal(0, actor.FinalExplosions);
        }
        Assert.Equal(1, actor.FinalExplosions);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(3, actor.Bursts.Count);
        Assert.Equal(49, randomDraws); // Global updates 8, 16, 24.
        Assert.All(actor.Bursts, p =>
        {
            Assert.InRange((p.X - actor.Origin.X).Floor(), -16, 15);
            Assert.InRange((p.Y - actor.Origin.Y).Floor(), -32, 31);
        });
    }

    [Fact]
    public void NativeArmorExplosionUsesOriginalFramePivotsAndTwentyTwoUpdateAnimation()
    {
        PrepareArmorContent();
        var effect = Spawn(typeof(XSharp.Enemies.X1.ArmorSoldierExplosion));
        Assert.Equal(16, effect.Definition.Art.Frames[5].Width);
        Assert.Equal(16, effect.Definition.Art.Frames[5].OriginY);
        var observed = new List<int>();
        for (int tick = 0; tick < 24 && !effect.MarkedToRemove; tick++)
        {
            observed.Add(effect.CurrentAnimation.CurrentFrame);
            effect.PreThink();
            effect.DoFrame();
            effect.PostThink();
        }
        var expected = new[] { (5, 1), (6, 2), (5, 3), (7, 3), (8, 3), (9, 3), (10, 3), (11, 2), (13, 2) }
            .SelectMany(p => Enumerable.Repeat(p.Item1, p.Item2));
        Assert.Equal(expected, observed);
        Assert.True(effect.MarkedToRemove);
        Assert.Equal(0, effect.ContactDamage);
    }

    [Fact]
    public void FootGunnerShotsDoNotEmitTheMechanicalBreakupCommand()
    {
        PrepareArmorContent();
        Target();
        var actor = Spawn(typeof(XSharp.Enemies.X1.ArmorSoldierPilot));
        var sounds = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        for (int i = 0; i < 60; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Contains(engine.Entities, e => e.GetType().Name == "ArmorSoldierShot");
        Assert.DoesNotContain(sounds, s => s.Command == 0x21);
    }

    private sealed class DestructionProbe : ArmorSoldier
    {
        public DestructionProbe()
        {
        }
        public int FinalExplosions
        {
            get; private set;
        }
        public List<Vector> Bursts { get; } = [];
        protected override void OnExplode()
        {
            FinalExplosions++;
        }

        protected override void CreateDestructionBurst(Vector origin)
        {
            Bursts.Add(origin);
        }
    }

    private sealed class PunchProbePlayer : Player
    {
        public PunchProbePlayer()
        {
        }
        public int LastDamage
        {
            get; private set;
        }
        protected override void OnCreate()
        {
        }
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            if (Invincible)
                return false;
            LastDamage = damage.Floor();
            MakeInvincible(60);
            return true;
        }
        protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
        {
        }
    }
}
