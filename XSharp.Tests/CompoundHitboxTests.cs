using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class HitboxPartsProbe(params Box[] parts) : Entity
    {
        public Box[] Parts=parts;
        public override int HitboxPartCount=>Parts.Length;
        public override Box GetHitboxPart(int i)=>Origin+Parts[i];
        protected override Box GetHitbox()=>Parts.Aggregate(Box.EMPTY_BOX,(bound,part)=>bound|part);
    }
    [Fact]
    public void CompoundContactChecksEveryComponentPairRatherThanOverlappingBroadBounds()
    {
        var a=new HitboxPartsProbe(new Box(-10,-10,6,6),new Box(4,4,6,6));
        var b=new HitboxPartsProbe(new Box(4,-10,6,6),new Box(-10,4,6,6));
        Assert.True(a.Hitbox.IsOverlaping(b.Hitbox));
        Assert.False(a.IntersectsHitboxes(b));Assert.False(b.IntersectsHitboxes(a));
        b.Parts[0]=new Box(-9,-9,2,2);
        Assert.True(a.IntersectsHitboxes(b));Assert.True(b.IntersectsHitboxes(a));
    }
    [Fact]
    public void SinglePartContactRetainsExistingFlooredOriginAndEdgeRules()
    {
        var a=new HitboxPartsProbe(new Box(0,0,8,8)){Origin=(.75,.75)};
        var b=new HitboxPartsProbe(new Box(0,0,8,8)){Origin=(8.25,.25)};
        Assert.Equal(a.Hitbox.RoundOriginToFloor().IsOverlaping(b.Hitbox.RoundOriginToFloor()),a.IntersectsHitboxes(b));
        b.Origin=(7.25,.25);
        Assert.Equal(a.Hitbox.RoundOriginToFloor().IsOverlaping(b.Hitbox.RoundOriginToFloor()),a.IntersectsHitboxes(b));
    }
}
