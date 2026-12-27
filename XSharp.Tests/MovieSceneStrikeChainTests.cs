using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 0xEF1F, 1, 0xEF27, 5)]
    [InlineData(true, 0xEF4E, 2, 0xEF66, 20)]
    public void MovieSceneActorTraceStrikeChainKeepsIndependentHookAndLinkClocks(
        bool charged, int hookScript, int hookTicks, int linkScript, int image)
    {
        var player = PrepareX2WeaponSlots(id: BaseEngine.StrikeChainWeaponId);
        var weapons = engine.X2WeaponPool().Pool;
        var links = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12).Pool;
        for (int i = 0; i < 8; i++) Assert.True(weapons.TryAllocate(1000 + i, out _));
        for (int i = 0; i < 11; i++) Assert.True(links.TryAllocate(2000 + i, out _));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, hook));
        hook.NotifySpawn();
        hook.PostSpawn();
        for (int i = 0; i < 20 && links.FreeCount > 0; i++) AdvanceSpecialSlot(hook);
        var link = Assert.Single(engine.Entities.OfType<X2StrikeChainSegment>());
        link.NotifySpawn();
        link.PostSpawn();

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        JsonElement State(Entity actor) =>
            JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X2, actor), options);
        var initial = hook.Control.Snapshot;
        for (int pass = 0; pass < 2; pass++)
        {
            var shot = State(hook);
            var part = State(link);
            Assert.Equal(0x12D8, shot.GetProperty("slotAddress").GetInt32());
            Assert.Equal(0x0CA8, part.GetProperty("slotAddress").GetInt32());
            Assert.Equal(hook.Index, part.GetProperty("ownerIndex").GetInt32());
            Assert.Equal(8, part.GetProperty("segmentIndex").GetInt32());
            var control = shot.GetProperty("controller");
            var segment = part.GetProperty("controller");
            Assert.Equal(charged, control.GetProperty("charged").GetBoolean());
            Assert.Equal(charged, segment.GetProperty("charged").GetBoolean());
            Assert.True(control.GetProperty("ropeActive").GetBoolean());
            Assert.Equal(2, control.GetProperty("phase").GetInt32());
            Assert.Equal(charged ? 18 : 16, control.GetProperty("timer").GetInt32());
            Assert.Equal(hookScript, control.GetProperty("animationScript").GetInt32());
            Assert.Equal(hookTicks, control.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(linkScript, segment.GetProperty("animationScript").GetInt32());
            Assert.Equal(2, segment.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(image, segment.GetProperty("animationFrame").GetInt32());
            Assert.Equal(initial, hook.Control.Snapshot);
            Assert.Equal(0, weapons.FreeCount);
            Assert.Equal(0, links.FreeCount);
        }

        hook.Control.Hit(true);
        var reflection = State(hook).GetProperty("controller");
        Assert.Equal(4, reflection.GetProperty("routine").GetInt32());
        Assert.Equal(0, reflection.GetProperty("phase").GetInt32());
        Assert.Equal(charged ? 2 : 0, reflection.GetProperty("savedPhase").GetInt32());
        hook.Kill();
        link.Kill();
        Assert.Equal(1, weapons.FreeCount);
        Assert.Equal(1, links.FreeCount);
    }
}
