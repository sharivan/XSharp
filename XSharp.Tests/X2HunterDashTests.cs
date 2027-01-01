using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, true, 39, false, true)]
    [InlineData(true, true, 39, true, true)]
    [InlineData(true, true, 40, true, false)]
    [InlineData(true, false, 39, true, false)]
    [InlineData(false, true, 40, false, true)]
    public void X2HunterDashSharesSmallCapacityAndLeavesTheDirectionToTheBody(
        bool limited, bool enabled, int filled, bool right, bool accepted)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        var type = typeof(PlayerWeaponController);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PrepareFacingSprite<NativeDashDust>("X Effects", "WallSlideEffect", 6);
        var controller = engine.Entities.Create<PlayerWeaponController>(new { EnableNativeDust = enabled }).Target;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < filled; i++) Assert.True(pool.TryAllocate(i + 100, out _));
        var initial = new Vector(146, 108);
        Assert.Equal(accepted, controller.TryEmitDashDust(initial, right));
        var pending = engine.Entities.OfType<NativeDashDust>().ToArray();
        if (!accepted)
        {
            Assert.Empty(pending);
            Assert.Equal(40 - filled, pool.FreeCount);
            return;
        }

        var effect = Assert.Single(pending);
        Assert.True(effect.Spawning);
        Assert.Equal(0x31, effect.NativeDispatchId);
        Assert.Equal(initial, effect.Origin);
        Assert.Equal(right, effect.FacingRight);
        Assert.Equal(limited ? 0x1CF8 : 0, (int)effect.NativeSlotAddress);
        Assert.Equal(!limited, pool.HasFree);
    }

    [Theory]
    [InlineData(true, 23)]
    [InlineData(false, 23)]
    [InlineData(true, 6)]
    public void X2HunterDashUsesTheNativeDustImageThroughoutEachHold(bool right, int count)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<NativeDashDust>("X Effects", "WallSlideEffect", count);
        var controller = SpawnTestController<PlayerWeaponController>();
        controller.EnableNativeDust = true;
        Assert.True(controller.TryEmitDashDust((146, 108), right));
        var dust = Assert.Single(engine.Entities.OfType<NativeDashDust>());
        FinishSpawn(dust);

        int[] images = [3, 4, 5, 6, 7, 31];
        int[] starts = [0, 4, 9, 14, 17, 20];
        var visited = new List<int>();
        for (int age = 0; age < 25; age++)
        {
            Assert.False(dust.MarkedToRemove);
            int image = dust.OriginalState.AnimationFrame;
            if (visited.Count == 0 || visited[^1] != image)
                visited.Add(image);
            int index = Array.IndexOf(images, image);
            Assert.InRange(index, 0, images.Length - 1);
            Assert.Equal(count == 6 ? index : starts[index], dust.CurrentAnimation.CurrentFrame);
            int dx = count == 23 && image == 5 ? (right ? -1 : 1) : 0;
            int dy = count == 6 ? 0 : image is 4 or 5 ? 1 : image == 31 ? -5 : 0;
            Assert.Equal(new Vector(dx, dy), dust.CurrentAnimation.Offset);
            if (count == 23)
                Assert.Equal(right, dust.CurrentAnimation.Mirrored);
            dust.PreThink();
            dust.DoFrame();
            dust.PostThink();
        }
        Assert.True(dust.MarkedToRemove);
        Assert.Equal(images, visited);
    }
}
