using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Falling shot at a fixed height. Keep the real foreground, hook
    // and body. Omit unrelated actors, drops and new player inputs.
    private sealed class HookApproach(X2StrikeChainWeapon hook, Player owner, bool right) : IX2StrikeChainWorld
    {
        public int Drops { get; private set; }
        public X2StrikeChainPlayer Player => new(owner.Origin, owner.Origin.X.Floor(), new(right ? 25 : -25, -8), right, true);
        public X2StrikeChainContact Probe(Vector origin, Vector velocity) =>
            ((IX2StrikeChainWorld)hook).Probe(origin, velocity);
        public void DropItem(Vector origin) => Drops++;
        public bool TryGrab(Vector origin) => false;
        public void Carry(Vector origin) => throw new InvalidOperationException();
        public void Release() { }
        public void PullPlayer(Vector origin) => owner.Origin = origin;
        public void StopPlayerFall() => owner.Velocity = default;
    }

    private ContentEnemy PrepareChainTarget(Type type, int stage, int markerIndex, int x, int y,
        int dx, int dy, int preparation, bool limited)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        var package = X2EncounterTerrain($"{stage:00}", new Box((x & ~15) - 160, (y & ~15) - 64, 320, 128));
        var marker = package.Entries["events/native.json"][markerIndex];
        var data = Prepare(type);
        Assert.Equal(data.Art.EventId, marker.GetProperty("id").GetInt32());
        Assert.Equal(x, marker.GetProperty("x").GetInt32());
        Assert.Equal(y, marker.GetProperty("y").GetInt32());
        engine.Camera.SetOrigin((x, y), false);
        var player = Target();
        player.Direction = dx > 0 ? Direction.LEFT : Direction.RIGHT;
        player.Origin = (x + dx, y + dy);
        player.CapturePhysics(engine.PlayerPhysics);
        PrepareSlidameDestruction();
        PrepareEnemyExplosion();
        PrepareDropSheet(typeof(SmallHealthRecover));
        var splash = typeof(X3WaterSplash);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[splash.AssemblyQualifiedName!] = new(splash) { Called = true };
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        engine.RNG.UpdateSeed(0);
        var body = Assert.IsAssignableFrom<ContentEnemy>(ContentEnemyRegistration.Create(engine, data,
            marker.GetProperty("subtype").GetUInt16(), new Vector(x, y)));
        body.Spawn();
        body.CreateResources();
        CompleteSpawns();
        for (int visit = 1; visit < preparation; visit++) TickRecoveryActor(body);
        return body;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2PenetrationAtLaunchCanStrikeTheSameRoaderOnConsecutiveVisits(bool charged, bool limited)
    {
        var body = PrepareChainTarget(typeof(CrashRoader), 7, 3, 560, 5262, 25, 8, 1, limited);
        var player = engine.Player;
        player.Origin = body.Origin + new Vector(25, 8);
        var hook = new X2StrikeChainWeapon { Alive = true, Charged = charged, Origin = body.Origin };
        var input = new HookApproach(hook, player, false);
        hook.Control.Begin(hook.Origin, false, charged);
        Assert.Equal(7, body.Health.Floor());
        foreach (int hp in charged ? new[] { 2, 0 } : new[] { 0 })
        {
            hook.Origin = hook.Control.Origin;
            hook.Damage = hook.BaseDamage;
            Assert.True(hook.CanHit(body));
            hook.Hit(body);
            Assert.Equal(hp, body.Health.Floor());
            Assert.Equal(hp == 0 ? 6 : 8, hook.Control.Snapshot.Routine);
            Assert.Equal(hp == 0, hook.Control.CanDamage);
            hook.Control.Step(input);
            Assert.Equal(2, hook.Control.Snapshot.Routine);
            Assert.True(hook.Control.CanDamage);
            Assert.Equal(charged ? 16 : 128, hook.Control.EnergyDebit);
        }
        Assert.Equal(charged ? 1 : 0, input.Drops);
    }

    [Theory]
    [InlineData(49, 1006, 1594, 56, false, false)]
    [InlineData(49, 1006, 1594, 56, false, true)]
    [InlineData(49, 1006, 1594, 56, true, false)]
    [InlineData(49, 1006, 1594, 56, true, true)]
    [InlineData(52, 1058, 1902, -56, true, true)]
    [InlineData(52, 1058, 1902, -56, false, false)]
    [InlineData(62, 1188, 1818, 56, true, true)]
    [InlineData(62, 1188, 1818, 56, false, false)]
    [InlineData(65, 1342, 1824, -56, true, true)]
    [InlineData(65, 1342, 1824, -56, false, false)]
    [InlineData(73, 1484, 1664, 56, true, true)]
    [InlineData(73, 1484, 1664, 56, false, false)]
    [InlineData(75, 1664, 1860, -56, true, true)]
    [InlineData(75, 1664, 1860, -56, false, false)]
    [InlineData(87, 1980, 1625, 56, true, true)]
    [InlineData(87, 1980, 1625, 56, false, false)]
    [InlineData(93, 2218, 1660, -56, true, true)]
    [InlineData(93, 2218, 1660, -56, false, false)]
    [InlineData(94, 2394, 1710, 56, true, true)]
    [InlineData(94, 2394, 1710, 56, false, false)]
    [InlineData(98, 2619, 1634, -56, true, true)]
    [InlineData(98, 2619, 1634, -56, false, false)]
    public void X2StrikeChainHitsTheSwimmingJellyOnEveryOverlap(int index, int x, int y, int dx, bool charged, bool limited)
    {
        var body = PrepareChainTarget(typeof(JellySeeker), 3, index, x, y, dx, 8, 4, limited);
        Assert.Equal(4, body.Health.Floor());
        var player = engine.Player;
        var hook = new X2StrikeChainWeapon { Charged = charged, Direction = player.Direction, Alive = true };
        var input = new HookApproach(hook, player, dx < 0);
        hook.Control.Begin(player.Origin + input.Player.GunOffset, dx < 0, charged);
        int first = charged ? dx > 0 ? 12 : 11 : 6;
        int[] tips = charged ? dx > 0 ? [31, 25, 19, 13] : [-31, -31, -25, -19] : [dx > 0 ? 19 : -19];
        int contacts = 0, debit = 0;
        for (int age = 0; age <= 16; age++)
        {
            if (body.Alive && !body.MarkedToRemove) TickRecoveryActor(body);
            hook.Origin = hook.Control.Origin;
            hook.Damage = hook.Control.CanDamage ? hook.BaseDamage : 0;
            bool overlap = body.Alive && !body.MarkedToRemove && hook.CanHit(body);
            Assert.Equal(age >= first && age < first + tips.Length, overlap);
            if (overlap)
            {
                Assert.Equal(x + tips[contacts], hook.Origin.X.Floor());
                hook.Hit(body);
                contacts++;
                Assert.Equal(charged ? 4 - contacts : 0, body.Health.Floor());
                Assert.Equal(body.Health > 0 ? 8 : 6, hook.Control.Snapshot.Routine);
            }
            hook.Control.Step(input);
            debit += hook.Control.EnergyDebit;
            Assert.Equal(contacts * (charged ? 16 : 128), debit);
        }
        Assert.Equal(charged ? 4 : 1, contacts);
        Assert.Equal(charged ? 1 : 0, input.Drops);
    }

    [Theory]
    [InlineData(false, 5, false, HitResponse.ACCEPT, 0, 6)]
    [InlineData(false, 6, false, HitResponse.ACCEPT, 1, 8)]
    [InlineData(false, 4, true, HitResponse.ACCEPT, 4, 8)]
    [InlineData(true, 4, true, HitResponse.ACCEPT, 4, 8)]
    [InlineData(true, 4, false, HitResponse.IGNORE, 4, 2)]
    [InlineData(true, 4, false, HitResponse.REFLECT, 4, 4)]
    public void X2JellySeekerKeepsTheReceiverVetoAndLethalBoundary(
        bool charged, int hp, bool immune, HitResponse response, int remaining, int routine)
    {
        var body = PrepareChainTarget(typeof(JellySeeker), 3, 49, 1006, 1594, 56, 8, 4, true);
        Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Helmet Hit"] = 0;
        body.Health = hp;
        body.Invincible = immune;
        body.HitResponse = response;
        var hook = new X2StrikeChainWeapon { Alive = true, Charged = charged, Origin = body.Origin };
        hook.Control.Begin(hook.Origin, false, charged);
        hook.Damage = hook.BaseDamage;
        Assert.True(hook.CanHit(body));
        hook.Hit(body);
        Assert.Equal(remaining, body.Health.Floor());
        Assert.Equal(routine, hook.Control.Snapshot.Routine);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ChargedChainOnlyDebitsTheVisitsInsideTheJellyReceiver(bool limited)
    {
        var body = PrepareChainTarget(typeof(JellySeeker), 3, 49, 1006, 1594, 56, 8, 4, limited);
        var hook = new X2StrikeChainWeapon { Alive = true, Charged = true };
        var input = new HookApproach(hook, engine.Player, false);
        hook.Control.Begin(engine.Player.Origin + input.Player.GunOffset, false, true);
        int[] distance = [18, 17, 16, 18, -18, -17, -18, -16];
        int[] expected = [4, 3, 2, 2, 2, 1, 1, 0];
        for (int i = 0; i < distance.Length; i++)
        {
            int previous = body.Health.Floor();
            hook.Origin = body.Origin + new Vector(distance[i], 0);
            hook.Damage = hook.BaseDamage;
            if (hook.CanHit(body))
            {
                hook.Hit(body);
                Assert.False(hook.CanHit(body));
            }
            hook.Control.Step(input);
            Assert.Equal(expected[i], body.Health.Floor());
            Assert.Equal((previous - expected[i]) * 16, hook.Control.EnergyDebit);
        }
        Assert.Equal(1, input.Drops);
    }
}
