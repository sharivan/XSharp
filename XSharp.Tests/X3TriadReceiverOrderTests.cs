using System.Reflection;
using Moq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Start the normal cast or the grounded charged one. Keep the
    // original $10D8 order, including new arcs allocated by a node.
    private (List<X3TriadThunderWeapon> parts, Action advance) StartReceiverTriad(bool charged, int contact)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareCrablasterHost();
        var level = new Mock<Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, charged ? 144 : 0);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        engine.UseOriginalObjectSlots = true;
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(X3TriadParticle) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        RegisterTriadForSlotTests();
        if (charged)
        {
            player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
            Set("player", engine.Entities.GetReferenceTo<Player>(player));
            player.PushKeys(Keys.NONE);
            player.PushKeys(Keys.NONE);
            player.Tick(Keys.NONE, true);
            Assert.True(player.Landed);
        }
        else player.Origin = (128, 112);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        List<X3TriadThunderWeapon> parts = [];
        void Admit()
        {
            var pool = engine.X3WeaponPool().Pool;
            while (engine.Entities.OfType<X3TriadThunderWeapon>().OrderBy(w => w.Index)
                .FirstOrDefault(w => !parts.Contains(w)) is { } shot)
            {
                shot.CreateResources();
                shot.NotifySpawn();
                shot.PostSpawn();
                Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
                Assert.Equal(0x10D8 + 64 * parts.Count, slot.Address);
                parts.Add(shot);
            }
        }
        Admit();
        void Advance()
        {
            if (charged) player.Tick(Keys.NONE, false);
            AdvanceDepartureParts(parts.ToArray());
            Admit();
        }
        for (int tick = 2; tick < contact; tick++) Advance();
        return (parts, Advance);
    }

    [Theory]
    [InlineData(31, 12, 16, 12)]
    [InlineData(12, 31, 0, 16)]
    [InlineData(12, 12, 0, 0)]
    public void NodeLinksBreakOnlyAfterASurvivingReceiver(int first, int second, int left, int right)
    {
        var (parts, advance) = StartReceiverTriad(false, 9);
        var a = SpawnCrablaster(parts[0].Origin);
        var b = SpawnCrablaster(parts[0].Origin);
        a.Health = first;
        b.Health = second;
        advance();
        AdvanceSparkActor(a);
        AdvanceSparkActor(b);
        Assert.Equal((left, right), (a.Health.Floor(), b.Health.Floor()));
        Assert.Equal(3, parts.Count);
        advance();
        bool survive = left + right != 0;
        Assert.Equal(survive ? 6 : 3, parts.Count);
        Assert.All(parts.Take(3), node =>
        {
            Assert.Equal(!survive, node.Damage > 0);
            Assert.Equal(survive ? 0 : 128, engine.X3WeaponPool().Pool.ReadRetainedByte(node.Index, 0x3A));
        });
        if (survive) Assert.All(parts.Skip(3), part =>
        {
            Assert.Equal(27, part.Actor);
            // $01:9D48 skips the box update on an outgoing part's
            // first pass. These previously vacant slots contain zero.
            Assert.Equal(0, engine.X3WeaponPool().Pool.ReadRetainedWord(part.Index, 0x20));
        });
        var later = SpawnCrablaster(parts[0].Origin);
        later.Health = 31;
        AdvanceSparkActor(later);
        Assert.Equal(survive ? 31 : 16, later.Health.Floor());
    }

    [Theory]
    [InlineData(12, 12, 4, 5, 2, 7)]
    [InlineData(1, 12, 3, 4, 0, 2)]
    [InlineData(12, 1, 4, 4, 2, 0)]
    public void EachArcRetainsItsOwnResponseAcrossOrderedContacts(
        int first, int second, int nextOwner, int followingOwner, int left, int right)
    {
        var (parts, advance) = StartReceiverTriad(false, 44);
        engine.Player.Invincible = true;
        Assert.Equal(6, parts.Count);
        var a = SpawnCrablaster(parts[3].Origin);
        var b = SpawnCrablaster(parts[3].Origin);
        a.Health = first;
        b.Health = second;
        List<int> owners = [];
        void Track(Sprite _, Sprite attacker, FixedSingle amount) =>
            owners.Add(parts.IndexOf(Assert.IsType<X3TriadThunderWeapon>(attacker)));
        a.TakeDamageEvent += Track;
        b.TakeDamageEvent += Track;
        void Step()
        {
            owners.Clear();
            advance();
            if (a.Health > 0) AdvanceSparkActor(a);
            if (b.Health > 0) AdvanceSparkActor(b);
        }
        Step();
        Assert.Equal([3, nextOwner], owners);
        Step();
        Assert.Equal([followingOwner], owners);
        Assert.Equal((left, right), (a.Health.Floor(), b.Health.Floor()));
        // $00:D98B runs the player before the next weapon pass. The
        // original contact changes Y by -2. This isolated scanner test
        // supplies the player delta while the weapon follows normally.
        Assert.Equal(32, (parts[1].Origin.Y - parts[3].Origin.Y).Floor());
        Assert.False(parts[1].CanHit(a));
        engine.Player.Origin -= (0, 2);
        Step();
        Assert.Equal(0, a.Health.Floor() + b.Health.Floor());
        Assert.All(owners, owner => Assert.Equal(1, owner));
    }

    [Theory]
    [InlineData(26, 31, 12, 16, 12, 1, 12, 0, 0)]
    [InlineData(26, 12, 31, 0, 16, 0, 1, 0, 0)]
    [InlineData(26, 12, 12, 0, 0, 0, 0, 0, 0)]
    [InlineData(82, 31, 12, 16, 12, 1, 12, 1, 12)]
    [InlineData(83, 31, 12, 16, 12, 1, 12, 1, 12)]
    [InlineData(84, 31, 12, 16, 12, 16, 12, 16, 12)]
    public void ChargedFieldNeedsANewMarkerAfterSurvival(int entry, int first, int second,
        int a0, int b0, int a2, int b2, int a4, int b4)
    {
        var (parts, advance) = StartReceiverTriad(true, entry);
        var a = SpawnCrablaster((128, 256));
        var b = SpawnCrablaster((128, 256));
        a.Health = first;
        b.Health = second;
        void Record(Sprite _, Sprite attacker, FixedSingle damage) => Assert.Same(parts[0], attacker);
        a.TakeDamageEvent += Record;
        b.TakeDamageEvent += Record;
        for (int step = 0; step < 5; step++)
        {
            advance();
            Assert.Equal(entry + step < 85 ? 0x20 : 0x40, parts[0].CastPose!.Value.Flags);
            if (a.Health > 0) AdvanceSparkActor(a);
            if (b.Health > 0) AdvanceSparkActor(b);
            var expected = step < 2 ? (a0, b0) : step < 4 ? (a2, b2) : (a4, b4);
            Assert.Equal(expected, (a.Health.Floor(), b.Health.Floor()));
        }
    }

    [Theory]
    [InlineData(12, 12, 2, 3, 3)]
    [InlineData(1, 12, 1, 0, 0)]
    [InlineData(12, 1, 2, 0, 0)]
    public void TheGroundPairSharesOnlyTheShotsThatKilledTheirPreviousReceiver(
        int first, int second, int secondIndex, int left, int right)
    {
        var (parts, advance) = StartReceiverTriad(true, 85);
        Assert.Equal(3, parts.Count);
        advance();
        var a = SpawnCrablaster(parts[1].Origin);
        var b = SpawnCrablaster(parts[1].Origin);
        a.Health = first;
        b.Health = second;

        // The CPU control sets +$2F on both targets. Skip the field
        // here to isolate the ground controllers in the same slot order.
        int Ground(Crablaster target)
        {
            if (target.Health <= 0) return -1;
            foreach (var shot in parts.Skip(1))
            {
                if (!shot.CanHit(target)) continue;
                shot.Hit(target);
                return parts.IndexOf(shot);
            }
            return -1;
        }
        Assert.Equal(1, Ground(a));
        Assert.Equal(secondIndex, Ground(b));
        Assert.Equal((System.Math.Max(0, first - 9), System.Math.Max(0, second - 9)),
            (a.Health.Floor(), b.Health.Floor()));
        var firstLaunch = parts[1].Origin;
        var secondLaunch = parts[2].Origin;
        advance();
        Assert.Equal(firstLaunch, parts[1].Origin);
        Assert.Equal(first != 1, secondLaunch == parts[2].Origin);
        Assert.Equal(second == 1 ? 2 : -1, Ground(a));
        Assert.Equal(first == 1 ? 2 : -1, Ground(b));
        Assert.Equal((left, right), (a.Health.Floor(), b.Health.Floor()));
        advance();
        Assert.True(parts[1].MarkedToRemove);
        Assert.Equal(first == 12 && second == 12, parts[2].MarkedToRemove);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(0x1B)]
    [InlineData(0x12)]
    [InlineData(0x0F)]
    public void TheZeroDebitCellStillClosesTheReceiverGate(int actor)
    {
        var (parts, advance) = StartReceiverTriad(actor is 0x12 or 0x0F,
            actor switch { 9 => 9, 0x1B => 44, 0x12 => 26, _ => 85 });
        advance();
        var shot = parts.First(s => s.Actor == actor);
        var target = SpawnCrablaster(shot.Origin);
        Assert.True(shot.CanHit(target));
        shot.NotifyHit(target, 0);
        Assert.False(shot.CanHit(target));
        advance();
        Assert.False(shot.CanHit(target));
        Assert.Equal(12, target.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TriadReflectionOnlyLeavesTheChargedFieldOpenForAnotherReceiver(bool charged)
    {
        var (parts, advance) = StartReceiverTriad(charged, charged ? 26 : 9);
        var target = SpawnCrablaster(charged ? new Vector(128, 256) : parts[0].Origin);
        advance();
        Assert.True(parts[0].CanHit(target));
        parts[0].Reflect();
        Assert.Equal(charged, parts[0].CanHit(target));
        AdvanceSparkActor(target);
        Assert.Equal(charged ? 0 : 12, target.Health.Floor());
    }
}
