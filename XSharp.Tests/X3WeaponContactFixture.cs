using Moq;
using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3ContactPlayer(bool standing)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareCrablasterHost();
        Set("mmx", Mock.Of<IRomLevelRuntime>(r => r.Type == (byte)OriginalGame.X3));
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        engine.UseOriginalObjectSlots = true;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var pool = typeof(SnesObjectPoolController);
        actions[pool.AssemblyQualifiedName!] = new(pool) { Called = true };
        if (standing)
        {
            engine.Camera.LeftTop = (0, 144);
            player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
            Set("player", engine.Entities.GetReferenceTo<Player>(player));
            player.PushKeys(Keys.NONE);
            player.PushKeys(Keys.NONE);
            player.Tick(Keys.NONE, true);
            Assert.True(player.Landed);
        }
        else
            player.Origin = (128, 112);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        player.Direction = Direction.LEFT;
        engine.EquipArmor(new ArmorLoadout { Arms = new ArmorPartEquipment(OriginalGame.X3) });
        player.Invincible = true;
        return player;
    }

    private static Sprite? CheckWeaponContact(Crablaster receiver)
    {
        Assert.True(receiver.OwnsWeaponCollisionPass);
        Sprite? source = null;
        void Report(Sprite sender, Sprite attacker, FixedSingle damage)
        {
            Assert.Null(source);
            source = attacker;
        }
        receiver.TakeDamageEvent += Report;
        receiver.PreThink();
        receiver.DoFrame();
        receiver.PostThink();
        receiver.TakeDamageEvent -= Report;
        return source;
    }
}
