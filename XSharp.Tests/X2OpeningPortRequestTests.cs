using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningPortRequestTests
{
    [Theory]
    [InlineData(X2OpeningBoundary.PointCommand, 0x50, 0x56, 0x25, 13442, 3360, 4064310)]
    [InlineData(X2OpeningBoundary.GridCommand, 0x4F, 0x55, 0x1E, 14086, 3566, 4257768)]
    public void ImmediateRepliesOnlyBoundCpuWork(X2OpeningBoundary command, byte second,
        byte fourth, byte head, int bytes, int entry, int minimum)
    {
        var request = new X2OpeningPortRequest(command);
        Assert.Equal(entry, request.EntryMasterCycles);
        int clocks = entry;
        int headers = 0, data = 0;
        List<byte> order = [];
        while (request.Poll != X2PortTransferPoll.Completed)
        {
            switch (request.Poll)
            {
                case X2PortTransferPoll.Shadow:
                    order.Add(request.Selector);
                    break;
                case X2PortTransferPoll.Header:
                    headers++;
                    break;
                case X2PortTransferPoll.Data:
                    data++;
                    break;
            }
            clocks += request.Advance(acknowledged: true);
        }
        Assert.Equal(new byte[] { 0x4D, second, 0x53, fourth, head }, order);
        Assert.Equal(18, headers); // Four three-block streams and one one-block stream, plus terminal headers.
        Assert.Equal(bytes, data);
        Assert.Equal(minimum, clocks);
        Assert.Throws<InvalidOperationException>(() => request.Advance(false));
    }

    [Fact]
    public void ReceiverRetriesCanCrossFieldsWithoutReenteringTheRequester()
    {
        static X2OpeningListRequest Read(byte selector) =>
            new(selector, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);
        var clock = new SnesNtscCpuClock(scanline: 225);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        var scheduler = new X2OpeningScheduler(Read, clock, new RNG(), default, 0, 32);
        Assert.Throws<InvalidOperationException>(() => scheduler.StartPortRequest());
        for (int i = 0; i < 16 && scheduler.Boundary == X2OpeningBoundary.Field; i++)
            scheduler.AdvanceField(Keys.NONE);
        Assert.Equal(X2OpeningBoundary.PointCommand, scheduler.Boundary);
        int admitted = scheduler.Admissions;
        scheduler.StartPortRequest();
        Assert.Equal(X2OpeningBoundary.PortPoll, scheduler.Boundary);
        Assert.Equal(X2PortTransferPoll.Shadow, scheduler.PortPoll);
        scheduler.ReplyToPort(true);
        for (int i = 0; i < 4000 && scheduler.Boundary == X2OpeningBoundary.PortPoll; i++)
            scheduler.ReplyToPort(false);
        Assert.Equal(X2OpeningBoundary.Field, scheduler.Boundary);
        Assert.Throws<InvalidOperationException>(() => scheduler.ReplyToPort(true));
        scheduler.AdvanceField(Keys.START);
        Assert.Equal(Keys.START, scheduler.Pad.Pressed);
        Assert.Equal(X2PortTransferPoll.Ready, scheduler.PortPoll);
        Assert.Equal((byte) 0x4D, scheduler.PortSelector);
        while (scheduler.Boundary != X2OpeningBoundary.PointCommand)
        {
            if (scheduler.Boundary == X2OpeningBoundary.Field)
                scheduler.AdvanceField(Keys.NONE);
            else
                scheduler.ReplyToPort(true);
        }
        Assert.Equal(admitted, scheduler.Admissions);
        Assert.Equal(Keys.NONE, scheduler.Pad.Pressed);
        Assert.Throws<InvalidOperationException>(() => scheduler.StartPortRequest());
        Assert.Throws<InvalidOperationException>(() => scheduler.ReplyToPort(true));
    }
}
