using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HyperChipWorldTests
{
    [Fact]
    public void SemanticInventoryAdmissionMatchesEveryNativeArmorChipAndRideModelMask()
    {
        var slots = new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs };
        int cases = 0;
        for (int armor = 0; armor < 16; armor++)
        for (int chips = 0; chips < 16; chips++)
        {
            var equipment = ArmorLoadout.Empty;
            for (int bit = 0; bit < 4; bit++) if ((armor & (1 << bit)) != 0)
                equipment = equipment.With(slots[bit], new(OriginalGame.X3, (chips & (1 << bit)) != 0));
            for (int models = 0; models < 16; models++)
            foreach (int hearts in new[] { 0, 7, 8 })
            foreach (int tanks in new[] { 0, 3, 4 })
            foreach (bool full in new[] { false, true })
            {
                //13:C018..C030 tests the packed source progress bytes. The
                //semantic engine policy receives counts and named models.
                int native1FD1 = armor | (((1 << tanks) - 1) << 4);
                int native1FD4 = (1 << hearts) - 1;
                int native1FD7 = models | chips << 4;
                bool native = (native1FD1 & native1FD4) == 255 && native1FD7 == 15 && full;
                var admission = X3HyperChipCapsulePolicy.Inspect(equipment, hearts, tanks, (RideArmorModels)models, full);
                Assert.Equal(native, admission == ArmorCapsuleAdmission.Available); cases++;
            }
        }
        Assert.Equal(73728, cases);
        Assert.False(X3ArmorCapsulePolicy.IsPresent(ArmorCapsuleAdmission.RequirementsNotMet));
        var mixed = new ArmorLoadout { Helmet = new(OriginalGame.X1), Arms = new(OriginalGame.X3),
            Body = new(OriginalGame.X3), Legs = new(OriginalGame.X3) };
        Assert.Equal(ArmorCapsuleAdmission.RequirementsNotMet, X3HyperChipCapsulePolicy.Inspect(mixed, 8, 4, (RideArmorModels)15, true));
    }

    [Theory]
    [InlineData(ArmorCapsuleAdmission.RequirementsNotMet)]
    [InlineData(ArmorCapsuleAdmission.AlreadyAcquired)]
    public void HiddenOrCollectedHyperCapsuleCannotEnterTheWorldScene(ArmorCapsuleAdmission admission)
    {
        var world = new X3ArmorCapsuleWorldControl(10, admission);
        var step = world.Advance(new(OuterContact: true, InnerContact: true));
        Assert.True(step.Remove); Assert.False(step.Draw); Assert.False(world.Active);
        Assert.Equal(X3ArmorCapsuleWorldControl.Request.None, step.Requests);
    }

    [Fact]
    public void HyperSequenceUsesItsRealPositionCameraMessagesAndNeverCreatesTheOutgoingOverlay()
    {
        var body = new X3ArmorCapsuleWorldControl(10);
        Assert.Equal((3632, 1682), (body.OriginX, body.OriginY));
        Assert.Equal((3584, 1536), (body.CameraTargetX, body.CameraTargetY));
        Assert.Equal(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs, body.Part);
        var accepted = new X3ArmorCapsuleAcquisitionControl(10, true);
        int incoming = 0, outgoing = 0;
        for (int i = 0; accepted.Active && i < 1500; i++)
        {
            var step = accepted.Advance(false, () => false, () => 0);
            if (step.Boundary == X3ArmorCapsuleAcquisitionControl.Boundary.CreateIncomingOverlay) incoming++;
            if (step.Boundary == X3ArmorCapsuleAcquisitionControl.Boundary.CreateOutgoingOverlay) outgoing++;
        }
        Assert.False(accepted.Active); Assert.Equal(1, incoming); Assert.Equal(0, outgoing);
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-hologram-source.json")));
        var message = source.RootElement.GetProperty("messages").EnumerateArray().Single(m => m.GetProperty("stage").GetInt32() == 10);
        Assert.Equal(0x46, message.GetProperty("first").GetInt32()); Assert.Equal(0x14, message.GetProperty("followup").GetInt32());
        Assert.True(new X3ArmorCapsuleHologramControl(10).Active);
    }
}
