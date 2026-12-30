using System.Reflection;
using System.Security.Cryptography;

using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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
    // test_x2_chain_assembly.py. One visit includes player position, gun pose, tip,
    // routine, phase, energy debit, armor HP before damage and all four XY pairs.
    [Theory]
    [InlineData(2452, true, 0, 48, 288, 30, "1BA0BCECDBACC5EFBC7E5BAE9CC0C98B921541F9789BCE9C9C831DD042AACB28")]
    [InlineData(2475, true, 0, 48, 272, 25, "15A5C8FA72989F5A794CE653F9A6212EDBA865E0BFCA935D86041ACD4A65A3B1")]
    [InlineData(2475, false, 0, 20, 256, 30, "7272BBC729539D2C2B8C8C45FD4ED35ED720B38ECE64447589C02D704E28D941")]
    [InlineData(2505, false, 12, 15, 256, 25, "20AD334324B550914DBBBDE5EA4E15A9AB808E0270B3E381856A5E76F7A10C0E")]
    [InlineData(2505, false, 6, 17, 256, 25, "9E7F40CD7707BA7752EF167D967B546C8DF63A8DD9C4C470C36A7D9C265BE50C")]
    [InlineData(2505, false, 0, 32, 128, 30, "A0E1A9C189B551E2F19D483221AB68F35403679FA1CCA7501B9E1B3115335E4E")]
    [InlineData(2530, true, 0, 48, 224, 28, "4992AF8CF398C31FF8E119C24D6D9E54BE7792AFDA13F6236805B057D9B5F429")]
    [InlineData(2550, false, 18, 15, 256, 30, "393B48A1DC69A80B33B00B821C9AAE9F2AE8F470F63197F99307C2B1BEF541C6")]
    public void PararoidScansTheMovingBodyBeforeTheArmorDuringAnEntireStrikeChain(
        int launch, bool charged, int walk, int length, int totalCost, int finalHP, string expected)
    {
        PrepareX2EncounterPlayer();
        var (body, dispatcher) = PreparePararoidEntry(true, underground: true, usePlayerPhysics: true);
        engine.CompleteGameplaySpawns();
        dispatcher.AlignLogicClock(99); // $00:CE8C increments before the first actor visit.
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

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        void Position(Entity actor)
        {
            writer.Write(actor.PixelOrigin.X.Floor());
            writer.Write(actor.PixelOrigin.Y.Floor());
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
            engine.AdvanceEntityControllers(false);
            foreach (var actor in alive) engine.CompleteEntityPostThink(actor);
            engine.AdvanceAfterCameraControllers(false);
            engine.CompleteGameplaySpawns();
            if (t < launch) continue;

            var tip = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
            Assert.Equal(charged, tip.Charged);
            Assert.Equal(t == launch + length - 1, tip.MarkedToRemove);
            Assert.Equal(36, body.Health.Floor());
            var limbs = engine.Entities.OfType<PararoidS38Limb>().ToDictionary(l => l.Motion.Subtype);
            Position(player);
            writer.Write((int)pose!.Value);
            Position(tip);
            writer.Write(tip.MarkedToRemove ? 0 : (int)tip.Control.Snapshot.Routine);
            writer.Write(tip.MarkedToRemove ? 0 : (int)tip.Control.Snapshot.Phase);
            writer.Write(energy - engine.GetWeaponEnergy(id));
            writer.Write(hp);
            Position(body);
            Position(limbs[0]);
            Position(body.Armor!);
            Position(limbs[10]);
        }
        Assert.Equal(finalHP, body.Armor!.Health.Floor());
        Assert.Equal(totalCost, initial - engine.GetWeaponEnergy(id));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }
}
