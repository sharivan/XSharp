using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FrostSlotOrderTests
{
    public sealed class Actor : Sprite
    {
        public bool Late { get; init; }
        public int Pass { get; init; }
        public override int ControllerPriority => Pass;
        protected override byte? OriginalObjectQueue => 0;
        protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress, Late);
    }

    private static Actor Slot(ushort address, bool late = false) => new() { CameraEventSlotAddress = address, Late = late };

    [Theory]
    [InlineData(OriginalGame.X1, true)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void TheReleasedEntryOnlyStopsParticipatingInTheNativeX3Pass(OriginalGame game, bool limited)
    {
        using var stage = new PackagedStage(limited);
        switch (game)
        {
            case OriginalGame.X1: stage.LoadX1(1, 0, levelTest: true); break;
            case OriginalGame.X2: stage.LoadX2(1, 0, levelTest: true); break;
            case OriginalGame.X3: stage.LoadX3(5, 0, levelTest: true); break;
        }
        var empty = stage.Game.Entities.Create<Actor>().Target;
        empty.Spawn();
        empty.Kill();
        Assert.True(empty.MarkedToRemove);
        Assert.Equal(0, empty.CameraEventSlotAddress);
        var shot = Slot(0x10D8);
        bool ignore = limited && game == OriginalGame.X3;
        // $18B8 cleared its record between $18D8 and $1878. No free
        // entry, including the two pool edges, can split these records.
        Assert.Equal(ignore ? -1 : 1, shot.GetSpawnPriority([Slot(0x18D8), empty, Slot(0x1878), Slot(0x1858)]));
        Assert.Equal(ignore ? -1 : 0, shot.GetSpawnPriority([empty, Slot(0x1818)]));
        Assert.Equal(ignore ? -1 : 1, shot.GetSpawnPriority([Slot(0x1CF8), empty]));
        Assert.Equal(-1, shot.GetSpawnPriority([Slot(0x1CF8), Slot(0x1818)]));
    }

    [Fact]
    public void X3BodyDispatchOrdersOnlyPhysicalBodySlotsInTheOrdinaryPass()
    {
        var last = Slot(0x1098);
        var first = Slot(0x0D18);
        var middle = Slot(0x0D98);
        var projectile = Slot(0x1318);
        var unassigned = Slot(0);
        var explicitPass = new Actor { CameraEventSlotAddress = 0x0D58, Pass = 1 };
        Entity[] actors = [last, projectile, middle, unassigned, first, explicitPass];
        SnesObjectPoolController.OrderX3Bodies(actors);
        Assert.Equal(new Entity[] { first, projectile, middle, unassigned, last, explicitPass }, actors);
    }

    [Fact]
    public void TheChargedPassStaysBetweenTheItemAndTheSmallEffectSweep()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(5, 0, levelTest: true);
        Sprite[] layer = [Slot(0x1818), Slot(0x1518)];
        Assert.Equal(-1, Slot(0x10D8).GetSpawnPriority(layer));
        Assert.Equal(1, Slot(0x10D8, late: true).GetSpawnPriority(layer));
        Assert.Equal(1, Slot(0x1118, late: true).GetSpawnPriority(layer));
        Assert.Equal(0, Slot(0x0D58).GetSpawnPriority([Slot(0x1318)]));
    }
}
