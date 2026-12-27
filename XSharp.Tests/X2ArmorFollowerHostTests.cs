using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2ArmorFollowersExposeIndependentOwnersAndFollowTheManagedWalkWithoutAllocatingEntities()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UseOriginalObjectSlots = true;
        player.Origin = (49, 303);
        var equipment = new ArmorLoadout { Body = new(OriginalGame.X2) };
        var ram = new byte[8192];
        const int slot = 0xB08;
        ram[0x9D8 + 0x11] = 0x62;
        ram[slot] = 2;
        ram[slot + 1] = ram[slot + 11] = ram[slot + 14] = 1;
        ram[slot + 16] = 0x5D;
        ram[slot + 22] = 0x5E;
        ram[slot + 23] = 0x99;
        int count = engine.Entities.Count;
        player.RestoreX2ArmorFollowers(ram, equipment);
        ram[slot] = 0; // The component must never consult the source again.
        JsonElement Observe() => JsonSerializer.SerializeToElement(
            MovieSceneActors.X2Armor(player, "entity:1:1"), JsonSerializerOptions.Web)
            .GetProperty("entity:1:1/armor/1");
        var initial = Observe();
        Assert.Equal(typeof(X2ArmorFollower).FullName, initial.GetProperty("type").GetString());
        Assert.Equal(player.Index, initial.GetProperty("state").GetProperty("parent").GetInt32());
        Assert.Equal(slot, initial.GetProperty("slot").GetInt32());
        Assert.Equal("Body", initial.GetProperty("nativeActor").GetProperty("part").GetString());
        Assert.True(initial.GetProperty("nativeActor").GetProperty("pending").GetBoolean());
        Assert.Equal(2, initial.GetProperty("nativeActor").GetProperty("activation").GetInt32());
        Assert.Equal(count, engine.Entities.Count);
        player.Walk(Direction.RIGHT);
        for (int i = 0; i < 7; i++)
        {
            player.Tick(Keys.RIGHT, true);
            player.AdvanceX2ArmorFollowers();
            var body = Observe();
            Assert.Equal(player.Origin.X.RawValue & ~0xFFFF, body.GetProperty("position")[0].GetInt32());
            Assert.Equal(player.Origin.Y.RawValue & ~0xFFFF, body.GetProperty("position")[1].GetInt32());
            int[] indices = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
            int cell = Array.IndexOf(indices, player.WalkingPresentationIndex!.Value);
            Assert.Equal(3 + cell, body.GetProperty("nativeActor").GetProperty("image").GetInt32());
            Assert.Equal(body.GetRawText(), Observe().GetRawText());
        }
        player.RestoreX2ArmorFollowers(ram, equipment);
        Assert.Empty(MovieSceneActors.X2Armor(player, "entity:1:1"));
    }
}
