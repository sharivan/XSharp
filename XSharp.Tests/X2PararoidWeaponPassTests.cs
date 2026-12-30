using System.Reflection;
using System.Security.Cryptography;

using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Observe the queries in their actual order without consuming the tip
    // or introducing any additional native weapon records.
    private sealed class PararoidScanObserver : Weapon
    {
        public override bool BlocksWeaponSwitch => false;
        internal List<(Enemy Target, Vector Position)> Visits { get; } = [];

        internal void Observe(Player player)
        {
            Shooter = player;
            Alive = true;
        }

        public override bool CanHit(Enemy enemy)
        {
            Visits.Add((enemy, enemy.PixelOrigin));
            return false;
        }

        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    public static IEnumerable<object[]> PararoidChainLaunches()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-s38-strike-chain.csv");
        foreach (var line in File.ReadLines(file).Skip(1))
        {
            string[] fields = line.Split(',');
            yield return [int.Parse(fields[0]), int.Parse(fields[1]), fields[2] == "1", int.Parse(fields[3]),
                int.Parse(fields[4]), int.Parse(fields[5]), int.Parse(fields[6]), fields[7]];
        }
    }

    // test_x2_chain_assembly.py. One visit includes player position, gun pose, tip,
    // routine, phase, energy debit, armor HP before damage and four XY pairs in scan order.
    [Theory]
    [MemberData(nameof(PararoidChainLaunches))]
    public void PararoidScansLinkedPartsInSlotOrderThroughoutTheStrikeChain(
        int parent, int launch, bool charged, int walk, int length, int totalCost, int finalHP, string expected)
    {
        PrepareX2EncounterPlayer();
        var (body, dispatcher) = PreparePararoidEntry(true, underground: true, usePlayerPhysics: true);
        engine.CompleteGameplaySpawns();
        dispatcher.AlignLogicClock(99); // $00:CE8C increments before the first actor visit.
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(X2ActorDispatcher).GetMethod("PrepareEarlyPools", flags)!.Invoke(dispatcher, null);
        var slots = (XSharp.Engine.Parity.ContentObjectSlotPool)typeof(X2ActorDispatcher)
            .GetField("enemySlots", flags)!.GetValue(dispatcher)!;
        Assert.True(slots.TryAllocateAt(body.Index, parent, out _));
        var player = engine.Player;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        engine.PlayerBuster = BusterProfile.X2;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("test", new LevelDefinition("test", () => new MemoryStream())));
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        PrepareFacingSprite<X2StrikeChainWeapon>(BaseEngine.StrikeChainSheet, "Original", 24);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(X2StrikeChainSegment).AssemblyQualifiedName!] = new(typeof(X2StrikeChainSegment)) { Called = true };
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        if (charged) engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        var alive = Get<EntitySet<Entity>>("aliveEntities");

        const string id = BaseEngine.StrikeChainWeaponId;
        var fire = typeof(BaseEngine).GetMethod("FireStrikeChain", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Func<Player, bool, bool>>(engine);
        engine.RegisterSpecialWeapon(new(id, id, 7168, 128)
        {
            SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, ChargedShotCost = 128,
            NativeEnergyCosts = true, MinimumShotEnergy = 256
        }, new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        actions[typeof(PararoidScanObserver).AssemblyQualifiedName!] = new(typeof(PararoidScanObserver)) { Called = true };
        var observer = engine.Entities.Create<PararoidScanObserver>().Target;
        observer.Observe(player);

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        void Position(Vector point)
        {
            writer.Write(point.X.Floor());
            writer.Write(point.Y.Floor());
        }

        var frame = typeof(BaseEngine).GetProperty(nameof(engine.FrameCounter))!;
        int initial = engine.GetWeaponEnergy(id);
        for (int t = 2197; t < launch + length; t++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            // The CPU control queues the charged release at +$59. Keep the
            // approach neutral and start from a full charge on the same visit.
            if (charged && t == launch)
                player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 4, 1, 1));
            Keys keys = charged || t < launch - walk ? Keys.NONE : Keys.RIGHT;
            if (!charged && t >= launch)
                keys |= Keys.SHOT;
            player.PushKeys(keys);
            player.PreThink();
            foreach (var actor in alive) actor.PreThink();
            int energy = engine.GetWeaponEnergy(id);
            int hp = body.Armor?.Health.Floor() ?? -1;
            byte? pose = player.CaptureX2GunPose();
            observer.Visits.Clear();
            engine.AdvanceEntityControllers(false);
            foreach (var actor in alive) engine.CompleteEntityPostThink(actor);
            engine.AdvanceAfterCameraControllers(false);
            engine.CompleteGameplaySpawns();
            if (t < launch) continue;

            var tip = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
            Assert.Equal(charged, tip.Charged);
            Assert.Equal(t == launch + length - 1, tip.MarkedToRemove);
            Assert.Equal(36, body.Health.Floor());
            Position(player.PixelOrigin);
            writer.Write((int)pose!.Value);
            Position(tip.PixelOrigin);
            writer.Write(tip.MarkedToRemove ? 0 : (int)tip.Control.Snapshot.Routine);
            writer.Write(tip.MarkedToRemove ? 0 : (int)tip.Control.Snapshot.Phase);
            writer.Write(energy - engine.GetWeaponEnergy(id));
            writer.Write(hp);
            Assert.Equal(4, observer.Visits.Count);
            var center = Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>());
            int previous = 0;
            foreach (var (target, position) in observer.Visits)
            {
                int rank = dispatcher.LinkedEnemyPriority(target == body.Armor ? center : target);
                Assert.True(rank > previous, $"At visit {t}, priority {rank} followed {previous} out of order.");
                previous = rank;
                Assert.Equal(position, target.PixelOrigin);
                Position(position);
            }
        }
        Assert.Equal(finalHP, body.Armor!.Health.Floor());
        Assert.Equal(totalCost, initial - engine.GetWeaponEnergy(id));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }
}
