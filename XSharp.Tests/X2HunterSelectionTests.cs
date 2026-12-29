using XSharp.Bosses.X2;
using XSharp.Engine.Games;
using Xunit;
using Hunter = XSharp.Engine.Games.X2Hunter;
using Phase = XSharp.Bosses.X2.X2HunterSelection.Phase;

namespace XSharp.Tests;

public sealed class X2HunterSelectionTests
{
    private static X2HunterRooms Room(Hunter hunter, byte stage = 1) => hunter switch
    {
        Hunter.Agile => new(stage, 0, 0),
        Hunter.Serges => new(0, stage, 0),
        Hunter.Violen => new(0, 0, stage),
        _ => throw new ArgumentOutOfRangeException(nameof(hunter))
    };

    [Theory]
    [InlineData(Hunter.Agile, Hunter.Serges, 0x2D)]
    [InlineData(Hunter.Serges, Hunter.Violen, 0x2E)]
    [InlineData(Hunter.Violen, Hunter.Agile, 0x2F)]
    public void X2HunterRechecksTheAssignmentOnEachRetryAndRestoresOnlyTheOriginalSelector(
        Hunter first, Hunter final, byte reward)
    {
        var control = new X2HunterSelection();
        var initial = control.Begin(1, Room(first), 3, 16);
        Assert.True(initial.TakeControl);
        Assert.Equal((byte)(16 + (int)first), initial.Graphics);
        int attempts = 0;
        bool alive = true;
        ushort? Allocate(Hunter requested)
        {
            Assert.Equal(final, requested);
            return ++attempts == 2 ? (ushort)0x1098 : null;
        }
        bool Occupied(ushort address)
        {
            Assert.Equal((ushort)0x1098, address);
            return alive;
        }
        var current = Room(final, 0x41);
        X2HunterSelection.Output Advance(bool loading = false, bool printing = false) =>
            control.Advance(1, current, loading, printing, Allocate, Occupied);
        Assert.Equal(default, Advance(loading: true));
        Assert.Null(control.Body);
        Assert.Equal(0, attempts);
        if (final == Hunter.Agile)
        {
            Assert.True(Advance().StartAgile);
            Assert.Equal(Phase.Agile, control.State);
            Assert.Equal(0, attempts);
            Assert.Equal(default, Advance());
            control.FinishAgile();
            Assert.Equal(32, control.Remaining);
            for (int i = 0; i < 31; i++) Assert.Equal(default, Advance());
        }
        else
        {
            Assert.Equal(default, Advance());
            Assert.Equal(1, attempts);
            Assert.Equal(Phase.Loading, control.State);
            Assert.Equal(default, Advance(loading: true));
            Assert.Equal(1, attempts);
            Assert.Equal(default, Advance());
            Assert.Equal(2, attempts);
            Assert.Equal(Phase.Delegated, control.State);
            Assert.Equal((ushort)0x1098, control.ChildAddress);
            Assert.Equal(default, Advance());
            Assert.Equal(Phase.Delegated, control.State);
            alive = false;
            Assert.Equal(default, Advance());
        }

        Assert.Equal(final, control.Body);
        Assert.Equal(Phase.Departure, control.State);
        Assert.Equal(1, control.Remaining);
        Assert.Equal(reward, Advance().Message);
        Assert.Equal(default, Advance(printing: true));
        Assert.Equal(Phase.Award, control.State);
        Assert.Equal((byte)3, Advance().Graphics);
        Assert.Equal(default, Advance(loading: true));
        Assert.Equal(Phase.Restoring, control.State);
        Assert.True(Advance().Release);
        Assert.Equal(Phase.Released, control.State);
        Assert.True(Advance().Retire);
        Assert.Equal(Phase.Inactive, control.State);
        Assert.Equal(default, Advance());
    }

    [Theory]
    [InlineData(Hunter.Agile, X2ZeroParts.Head)]
    [InlineData(Hunter.Serges, X2ZeroParts.Body)]
    [InlineData(Hunter.Violen, X2ZeroParts.Legs)]
    public void X2HunterConversationAndPartAwardsRespectTheSelectedSlot(Hunter hunter, X2ZeroParts part)
    {
        var context = new CampaignContext { X2HunterRooms = Room(hunter, 7) };
        Assert.False(X2HunterSelection.MarkSeen(context, 6, hunter));
        X2HunterSelection.Recover(context, 6, hunter);
        Assert.Equal(X2ZeroParts.None, context.ZeroParts);
        Assert.True(X2HunterSelection.MarkSeen(context, 7, hunter));
        Assert.False(X2HunterSelection.MarkSeen(context, 7, hunter));
        Assert.Equal(Room(hunter, 0x27), context.X2HunterRooms);
        Assert.True(context.X2HunterRooms.AdmitsDoor(7, context.ZeroParts));
        X2HunterSelection.Recover(context, 7, hunter);
        Assert.Equal(Room(hunter, 0x47), context.X2HunterRooms);
        Assert.Equal(part, context.ZeroParts);
        Assert.False(context.X2HunterRooms.AdmitsDoor(7, context.ZeroParts));
        Assert.Empty(context.DefeatedMavericks);
        context.Validate();
    }

    [Fact]
    public void X2HunterMissingInitialAssignmentRetiresWithoutTouchingTheRoom()
    {
        var control = new X2HunterSelection();
        Assert.Equal(new X2HunterSelection.Output(Retire: true), control.Begin(4, new(3, 5, 6), 2, 6));
        Assert.Equal(Phase.Inactive, control.State);
        Assert.Null(control.Body);
        Assert.Throws<InvalidOperationException>(control.FinishAgile);
    }
}
