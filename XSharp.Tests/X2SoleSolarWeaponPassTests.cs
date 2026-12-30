using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2StrikeChainDispatchesAfterMovingSeekersAndBeforeAdvancingTheTip(bool charged, bool left)
    {
        // test_x2_solar_chain.py runs the falling request at $08:98CD.
        // Keep the fall pose and Y fixed, including the held ordinary shot.
        var (body, player, dispatcher) = PrepareSolarFlight(true, left, 0, false);
        PrepareFacingSprite<X2StrikeChainWeapon>(BaseEngine.StrikeChainSheet, "Original", 24);
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var precache = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        precache[typeof(X2StrikeChainSegment).AssemblyQualifiedName!] = new(typeof(X2StrikeChainSegment)) { Called = true };
        PrepareDropSheet(typeof(SmallHealthRecover));
        PrepareDropSheet(typeof(SmallAmmoRecover));
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        engine.AllowSimultaneousWeaponFamilies = true;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        player.Origin = (left ? 840 : 968, 888);
        typeof(Player).GetField("state", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(player, PlayerState.FALL);
        Assert.Equal((byte)8, player.CaptureX2GunPose());
        engine.HoldPlayerForCurrentUpdate();
        var alive = new EntitySet<Entity>();
        alive.Add(body);
        Set("aliveEntities", alive);
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        Set("spawnedEntities", new EntitySet<Entity>());
        var seekerHits = new List<int>();
        var bodyHits = new List<int>();
        int[] ordinary = [39, 39, 39, 35, 31, 31, 27, 23, 19, 15, 15];
        X2StrikeChainWeapon? hook = null;
        for (int age = 1; age <= 24; age++)
        {
            typeof(BaseEngine).GetProperty(nameof(engine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            var shot = engine.Entities.OfType<SoleSolarSeeker>().SingleOrDefault(s => !s.MarkedToRemove);
            if (shot is { Spawning: true })
            {
                engine.spawnedEntities.Remove(shot);
                FinishSpawn(shot);
            }
            if (age == 3)
            {
                if (!charged) player.PushKeys(Keys.SHOT);
                hook = engine.Entities.Create<X2StrikeChainWeapon>(new { PlayerOwner = player, Charged = charged,
                    InitialDirection = player.Direction, Origin = player.SpecialWeaponGunOrigin }).Target;
                hook.SpawnInSlot(engine.X2WeaponPool());
            }
            foreach (var actor in alive) actor.PreThink();
            int hp = body.Health.Floor(), seekerHP = shot?.Health.Floor() ?? 0;
            engine.AdvanceEntityControllers(false);
            foreach (var actor in alive) engine.CompleteEntityPostThink(actor);
            engine.AdvanceAfterCameraControllers(false);
            if (body.Health < hp) bodyHits.Add(age);
            if (shot != null && shot.Health < seekerHP) seekerHits.Add(age);
            int release = charged ? 12 : 9;
            Assert.Equal(age >= release && age < 20 ? 0 : 1, dispatcher.SolarCount(body));
            if (age < 3) continue;
            Assert.NotNull(hook);
            Assert.Equal(!charged && age >= 14, hook.MarkedToRemove);
            if (hook.MarkedToRemove) continue;
            int distance = charged ? 39 - 6 * System.Math.Max(0, age - 14) : ordinary[age - 3];
            Assert.Equal(new Vector(904 + (left ? -distance : distance), 880), hook.Origin);
            Assert.Equal(!charged && age == 13 ? 10 : 2, hook.Control.Snapshot.Routine);
            bool extending = charged ? age >= 14 : age is >= 5 and <= 12;
            Assert.Equal(extending ? 2 : 0, hook.Control.Snapshot.Phase);
            bool hit = charged ? age is 10 or 11 or >= 19 : age is 8 or 13;
            Assert.Equal(hit ? (charged ? 16 : 128) : 0, hook.Control.EnergyDebit);
        }
        Assert.Equal(charged ? 2 : 3, body.Health.Floor());
        Assert.Equal(charged ? new[] { 10, 11 } : [8], seekerHits);
        Assert.Equal(charged ? new[] { 19, 20, 21, 22, 23, 24 } : [13], bodyHits);
    }
}
