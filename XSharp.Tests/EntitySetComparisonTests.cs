using XSharp.Engine.Entities;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed class EntitySetComparisonTests
{
    private static EntitySet<Entity> Set(params int[] indices)
    {
        var mask = new BitSet();
        foreach (int index in indices)
            mask.Add(index);
        return new EntitySet<Entity>(mask);
    }

    [Fact]
    public void ALoadedSceneCanCompareItsLiveEntitiesWithNullFromEitherSide()
    {
        var live = Set(3);
        EntitySet<Entity>? missing = null;

        Assert.True(live != missing);
        Assert.True(missing != live);
        Assert.False(live.Equals(missing));
        Assert.True(missing == (EntitySet<Entity>?) null);
        Assert.False(missing < live);
        Assert.False(live > missing);
        Assert.False(live <= missing);
        Assert.False(missing >= live);
    }

    [Fact]
    public void EqualityAndContainmentIncludeIdentityAndEqualCopies()
    {
        var live = Set(2, 129);
        var alias = live;
        var copy = new EntitySet<Entity>(live);

        Assert.True(live == alias);
        Assert.True(live == copy);
        Assert.False(live != alias);
        Assert.True(live <= alias);
        Assert.True(live >= copy);
        Assert.False(live < copy);
        Assert.False(live > alias);
        Assert.Equal(live.GetHashCode(), copy.GetHashCode());
    }

    [Fact]
    public void StrictContainmentRequiresAnActualSubset()
    {
        var live = Set(2, 4, 129);
        var active = Set(2, 129);
        var different = Set(2, 7);

        Assert.True(active < live);
        Assert.True(active <= live);
        Assert.True(live > active);
        Assert.True(live >= active);
        Assert.True(live.IsProperSupersetOf(active));
        Assert.False(live.IsProperSupersetOf(live));
        Assert.False(live < different);
        Assert.False(live <= different);
        Assert.False(live >= different);
        Assert.False(live > different);
    }
}
