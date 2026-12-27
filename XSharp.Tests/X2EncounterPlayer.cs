using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2EncounterPlayer()
    {
        // Reuse the input/physics probe's device-free sheets with the actual
        // foreground and the encounter's ordinary entity and sound fixtures.
        using (var physics = new LadderGapPhysicsTests())
        {
            var host = BaseEngine.Engine;
            foreach (string name in new[] { "spriteSheets", "spriteSheetsByName" })
                Set(name, typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!);
            foreach (var item in (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!)
                Get<Dictionary<string, PrecacheAction>>("precacheActions")[item.Key] = item.Value;
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!.SetValue(null, engine);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = engine.UseOriginalObjectSlots = true;
    }

    private LadderGapPhysicsTests.Probe NewX2EncounterPlayer()
    {
        var player = engine.Entities.Create<LadderGapPhysicsTests.Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        Set("player", engine.Entities.GetReferenceTo((Player)player));
        return player;
    }

    private static void FallAtX2Encounter(LadderGapPhysicsTests.Probe player, Vector origin, Direction direction)
    {
        player.NoClip = false;
        player.ClearFloorContact();
        player.Fall();
        player.Origin = origin;
        player.Velocity = Vector.NULL_VECTOR;
        player.Direction = direction;
        Assert.True(player.CheckCollisionWithWorld && player.CheckCollisionWithSolidSprites);
    }
}
