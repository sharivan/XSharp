using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, OriginalGame.X3)]
    [InlineData(true, OriginalGame.X3)]
    [InlineData(true, OriginalGame.X2)]
    public void HeadGunnerRisingTrailMovesOnTheLateX3SpawnVisit(bool right, OriginalGame stage)
    {
        var gun = SpawnHeadGunner(right, false);
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)stage);
        Set("mmx", core);
        EnableX3ProjectileSlots(1);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x181F] = 0xC0;
        effects.RestoreVacantRecords(ram);
        engine.Camera.SetOrigin((128, 112), false);
        StepHeadGunner(gun, 60);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(shot, 6);
        CompleteSpawns();
        var trail = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        var launch = shot.PixelOrigin + (right ? -11 : 10, 0.75);
        Assert.Equal(launch, trail.Origin);
        Assert.False(trail.Visible);
        Assert.False(effects.IsVacant(0));

        // InitializeLateSpawns(afterCamera: true) calls PreThink after the
        // controller loop. Only the end-of-update pass is still pending.
        trail.PreThink();
        trail.PostThink();
        if (stage != OriginalGame.X3)
        {
            Assert.Equal(launch, trail.Origin);
            Assert.False(trail.Visible);
            return;
        }
        // Catfish opening 812. The retained fraction becomes $70.
        Assert.Equal(launch + (0, -0.3125), trail.Origin);
        Assert.True(trail.Visible);
        for (int age = 2; age <= 24; age++)
        {
            StepHeadGunner(trail, 1);
            Assert.False(trail.MarkedToRemove);
            Assert.Equal(launch + new Vector(0, FixedSingle.FromSubpixels(-80 * age)), trail.Origin);
        }
        StepHeadGunner(trail, 1);
        Assert.True(trail.MarkedToRemove);
        Assert.True(effects.IsVacant(0));
    }
}
