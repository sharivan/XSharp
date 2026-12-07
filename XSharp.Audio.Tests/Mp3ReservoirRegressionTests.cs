using Moq;
using NLayer;
using NLayer.Decoder;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class Mp3ReservoirRegressionTests
{
    private static IMpegFrame Data(byte value)
    {
        var frame=new Mock<IMpegFrame>();
        frame.SetupGet(f=>f.FrameLength).Returns(4+32+1024);
        frame.SetupGet(f=>f.Version).Returns(MpegVersion.Version1);
        frame.SetupGet(f=>f.ChannelMode).Returns(MpegChannelMode.Stereo);
        frame.Setup(f=>f.ReadBits(8)).Returns(value);
        return frame.Object;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void CircularBufferWrapRetainsThePreviousFrameMainData(int overlap)
    {
        var reservoir=new BitReservoir();
        for(byte frame=0;frame<8;frame++)
        {
            Assert.True(reservoir.AddBits(Data(frame),0));
            for(int i=0;i<1023;i++)Assert.Equal((int)frame,reservoir.GetBits(8));
        }
        // One byte remains from frame7 after the write cursor wraps. A real
        // Layer III frame may refer back to that byte through main_data_begin.
        Assert.True(reservoir.AddBits(Data(8),overlap));
        if(overlap==1)Assert.Equal(7,reservoir.GetBits(8));
        Assert.Equal(8,reservoir.GetBits(8));
    }

    [Fact]
    public void SeekResetStillRejectsUnavailableEarlierMainData()
    {
        var reservoir=new BitReservoir();
        Assert.True(reservoir.AddBits(Data(42),0));
        reservoir.Reset();
        Assert.False(reservoir.AddBits(Data(43),1));
        Assert.True(reservoir.AddBits(Data(44),0));
        Assert.Equal(44,reservoir.GetBits(8));
    }
}
