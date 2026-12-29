using XSharp.Bosses.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterRegistryTests
{
    [Fact]
    public void X2HunterSelectionHasItsOwnPlacedRoomOwner()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X2BossesModule());
        var owner = registry.GetDefaultActorType(OriginalGame.X2, 0x36);
        Assert.NotNull(owner);
        Assert.True(typeof(Boss).IsAssignableFrom(owner));
        Assert.NotEqual(typeof(AgileFlyer), owner);
        Assert.NotEqual(typeof(SergesTank), owner);
        Assert.NotEqual(typeof(Violen), owner);
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X1, 0x36));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X3, 0x36));
    }

    [Fact]
    public void X2FortressBodiesRetainTheirOwnSelectors()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X2BossesModule());
        Assert.Equal(typeof(AgileFlyer), registry.GetDefaultActorType(OriginalGame.X2, 0x59));
        Assert.Equal(typeof(SergesTank), registry.GetDefaultActorType(OriginalGame.X2, 0x61));
        Assert.Equal(typeof(Violen), registry.GetDefaultActorType(OriginalGame.X2, 0x5A));
    }
}
