using XSharp.Engine;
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
}
