using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void X2ControllerWallExcludesOnlyTheSolidWhoseContactWasResolved(Direction side)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(CapsuleSolid).AssemblyQualifiedName!] = new(typeof(CapsuleSolid)) { Called = true };
        var solid = engine.Entities.Create<CapsuleSolid>(new
        {
            Origin = new Vector(side == Direction.LEFT ? 242 : 271, 256),
            Bounds = new Box(-8, -16, 16, 32)
        }).Target;
        solid.Spawn();
        solid.NotifySpawn();
        solid.PostSpawn();

        var source = SolidSource(default);
        var player = SolidPlayer("x2");
        player.RefreshSolidContacts();
        Assert.Equal(side, player.GetWallJumpDir());

        source.ResolvedSolid = solid;
        player.RefreshSolidContacts();
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());

        source.Contact = new(Direction.NONE, side);
        player.RefreshSolidContacts();
        Assert.Equal(side, player.GetWallJumpDir());

        source.Contact = default;
        source.ResolvedSolid = null;
        player.RefreshSolidContacts();
        Assert.Equal(side, player.GetWallJumpDir());
    }
}
