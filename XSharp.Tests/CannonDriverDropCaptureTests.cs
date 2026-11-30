using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void DropSelectionMatchesAll256ControlledNativeDecoderBranchesAndTheNaturalResult()
    {
        var rows = Read("drop-probes");
        Assert.Equal(257, rows.Length);
        Assert.Equal(Enumerable.Range(-1, 257), rows.Select(r => r["probe"]));
        foreach (var row in rows)
        {
            Assert.Equal(2339, row["frame"]);
            Assert.Equal(3352, row["slot"]);
            Assert.Equal(4, row["row"]);
            Assert.Equal(row["probe"] < 0 ? 102 : row["probe"], row["originalRandom"]);
            Assert.Equal(row["originalRandom"], (byte) new RNG((ushort) row["seed"]).NextValue());
            byte value = (byte) (row["probe"] < 0 ? row["originalRandom"] : row["probe"]);
            var selected = CannonDriverDrop.Select(value);
            Assert.Equal(row["selected"], (byte) selected);
            // No-item branches do not call the allocator; both health branches
            // allocate successfully from this same restored native pool state.
            Assert.Equal(selected == CannonDriverDropKind.None ? -1 : 1, row["allocated"]);
            Assert.Equal(selected == CannonDriverDropKind.None ? 0 : 2, row["itemType"]);
            Assert.Equal(selected == CannonDriverDropKind.SmallHealth ? 2 : 0, row["itemSubtype"]);
        }
    }

    [Fact]
    public void SelectedDropAmountsMatchNativeHealthRecoveryInsteadOfWeaponEnergy()
    {
        foreach (var group in Read("drop-pickups").GroupBy(r => r["probe"]))
        {
            Assert.Equal(1, group.First()["hp"]);
            var kind = CannonDriverDrop.Select((byte) group.Key);
            Assert.Equal(CannonDriverDrop.RecoveryAmount(kind), (group.Last()["hp"] & 127) - 1);
            Assert.Equal(0, group.Last()["items"]);
        }
    }

    [Fact]
    public void CommonX2HealthFillProfileMatchesTheNativePickupCueAndFourUpdateIntervals()
    {
        var cue = CommonAudioProfile.X2.ResolveCollection(CollectionAudioAction.HealthFill, OriginalGame.X1);
        Assert.Equal(OriginalGame.X2, cue.Game);
        foreach (var group in Read("drop-pickup-cues").GroupBy(r => r["probe"]))
        {
            var rows = group.ToArray();
            Assert.Equal(CannonDriverDrop.RecoveryAmount(CannonDriverDrop.Select((byte) group.Key)), rows.Length);
            Assert.All(rows, r => Assert.Equal(cue.Command, r["command"]));
            for (int i = 1; i < rows.Length; i++)
                Assert.Equal(4, rows[i]["frame"] - rows[i - 1]["frame"]);
        }
    }
}
