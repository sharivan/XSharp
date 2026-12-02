using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class MixedCapsulePoseTests
{
    [Fact]
    public void EveryMixedLoadoutKeepsItsOwnLayersAndChipsUseTheirSourceFamilyGeometry()
    {
        ArmorPartEquipment?[] parts = [null, new(OriginalGame.X1), new(OriginalGame.X2), new(OriginalGame.X3), new(OriginalGame.X3, true)];
        foreach (var helmet in parts) foreach (var arms in parts) foreach (var body in parts) foreach (var legs in parts)
        {
            var loadout = new ArmorLoadout { Helmet = helmet, Arms = arms, Body = body, Legs = legs };
            var selected = X3CapsulePresentation.SelectPlayerPose(loadout, _ => true);
            Assert.NotNull(selected);
            var pose = selected.Value;
            Assert.Equal(X3CapsulePresentation.PlayerKeyFor(helmet?.Game ?? OriginalGame.X3), pose.Sheet);
            Assert.Equal(helmet == null ? 0 : 1, pose.Base);
            Assert.Equal(arms == null ? null : (int?)2, pose.Arms);
            Assert.Equal(body == null ? null : (int?)3, pose.Body);
            Assert.Equal(legs == null ? null : (int?)4, pose.Legs);
            Assert.Equal(arms == null ? null : X3CapsulePresentation.PlayerKeyFor(arms.Game), pose.ArmsSheet);
            Assert.Equal(body == null ? null : X3CapsulePresentation.PlayerKeyFor(body.Game), pose.BodySheet);
            Assert.Equal(legs == null ? null : X3CapsulePresentation.PlayerKeyFor(legs.Game), pose.LegsSheet);
        }
    }
    [Fact]
    public void MissingOptionalPackagesMatterOnlyWhenTheirPartsAreEquipped()
    {
        bool OnlyX3(string key) => key == X3CapsulePresentation.PlayerKey;
        Assert.NotNull(X3CapsulePresentation.SelectPlayerPose(new(), OnlyX3));
        Assert.NotNull(X3CapsulePresentation.SelectPlayerPose(new() { Arms = new(OriginalGame.X3) }, OnlyX3));
        Assert.Null(X3CapsulePresentation.SelectPlayerPose(new() { Arms = new(OriginalGame.X1) }, OnlyX3));
        Assert.Null(X3CapsulePresentation.SelectPlayerPose(new() { Helmet = new(OriginalGame.X2) }, OnlyX3));
    }
}
