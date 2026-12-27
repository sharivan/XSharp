using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    public void X2DashLemonRequiresThePreviousDashPelletToRetire(bool nativeAdapter, bool active)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        Assert.True(engine.TrySelectWeapon(null!));
        player.Dash(Direction.RIGHT);
        player.Fall();
        Weapon previous;
        if (nativeAdapter)
        {
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            actions[typeof(NativeBuster).AssemblyQualifiedName!] = new(typeof(NativeBuster)) { Called = true };
            var adapter = engine.Entities.Create<NativeBuster>().Target;
            adapter.PlayerOwner = player;
            adapter.WeaponId = 6;
            previous = adapter;
        }
        else
        {
            var pellet = engine.Entities.Create<BusterLemon>().Target;
            pellet.Shooter = player;
            pellet.DashLemon = true;
            previous = pellet;
        }
        // Even the terminal contact routine holds +$63 until the next weapon pass.
        previous.Alive = active;
        previous.Damage = 0;

        player.ShootLemon();

        var next = Assert.Single(engine.Entities.OfType<BusterLemon>(), shot => shot != previous);
        Assert.Equal(!active, next.DashLemon);
    }
}
