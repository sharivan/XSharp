using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(7222, 256)]
    [InlineData(7210, 256)]
    public void ImportedCameraRefreshesGameplayHudBeforeTheFirstInput(int x, int y)
    {
        PrepareMenuHost();
        engine.Camera.SetOrigin((3648, 384), false);
        var menu = engine.Stage.GetMenuLayout("shared");
        var health = menu.AddHUD<SharedHUDProbe>(new { Offset = new Vector(9, 48) });
        var ammo = menu.AddHUD<SharedHUDProbe>(new { Offset = new Vector(25, 48) });
        var caption = menu.AddHUD<SharedHUDProbe>(new { Offset = new Vector(20, 30) });
        menu.Active = true;
        menu.Advance(Keys.NONE);
        menu.Detach(health);
        menu.Detach(ammo);
        ammo.Visible = false;
        engine.Camera.SetOrigin((x + 128, y + 128), false);
        Assert.NotEqual(engine.Camera.LeftTop + health.Offset, health.Origin);

        engine.RefreshImportedHudOrigins();

        Assert.Equal(engine.Camera.LeftTop + health.Offset, health.Origin);
        Assert.Equal(engine.Camera.LeftTop + ammo.Offset, ammo.Origin);
        Assert.Equal(caption.Offset, caption.Origin);
        Assert.False(ammo.Visible);
        Assert.All(new[] { health, ammo, caption }, hud =>
        {
            Assert.Equal(1, hud.Thinks);
            Assert.Equal(1, hud.AnimationSteps);
        });
    }
}
