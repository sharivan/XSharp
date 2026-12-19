using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-160 * 256 + 255, false)]
    [InlineData(-159 * 256, true)]
    [InlineData(160 * 256 - 1, true)]
    [InlineData(160 * 256, false)]
    public void X3WindTurbineActivationReadsIntegerX(int dxSubpixels, bool active)
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        player.Origin = turbine.Origin + new Vector(FixedSingle.FromSubpixels(dxSubpixels), -10);

        UpdateWindTurbine(turbine);

        Assert.Equal(active, turbine.WindActive);
        Assert.Equal(active, turbine.Visible);
        Assert.Equal(!active, turbine.Invincible);
        Assert.Equal(active, turbine.CheckTouchingEntities);
    }

    [Theory]
    [InlineData(-32 * 256 + 255, 0, false)]
    [InlineData(-31 * 256, 0, true)]
    [InlineData(32 * 256 - 1, 0, true)]
    [InlineData(32 * 256, 0, false)]
    [InlineData(0, 255, true)]
    [InlineData(0, 256, false)]
    public void X3WindTurbineReadsIntegerCoordinatesAndPreservesSubpixels(int dxSubpixels, int dySubpixels, bool lifted)
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        Vector start = turbine.Origin + new Vector(FixedSingle.FromSubpixels(dxSubpixels), FixedSingle.FromSubpixels(dySubpixels));
        player.Origin = start;
        player.Velocity = (2, -1);

        UpdateWindTurbine(turbine);
        Assert.True(turbine.WindActive);
        Assert.False(player.InUpdraft);
        Assert.Equal(start, player.Origin);

        UpdateWindTurbine(turbine);
        Assert.Equal(lifted, player.InUpdraft);
        Assert.Equal(start + (0, lifted ? -6 : 0), player.Origin);
        Assert.Equal(new Vector(2, -1), player.Velocity);
        Assert.Equal(0, turbine.CurrentAnimation.CurrentFrame);

        player.Origin = turbine.Origin + new Vector(FixedSingle.FromSubpixels(-32 * 256 + 255), -1);
        UpdateWindTurbine(turbine);
        Assert.False(player.InUpdraft);
    }

    private static void UpdateWindTurbine(WindTurbine turbine)
    {
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
    }
}
