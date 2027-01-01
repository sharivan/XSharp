using XSharp.Engine.Entities.Objects;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PropellerSnapshotTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AQueuedPageAndTheNextScriptStepSurviveASave(bool named)
    {
        var clock = new X3PropellerClock();
        for (int i = 0; i < 4; i++) clock.Advance(false);
        using var bytes = new MemoryStream();
        using (var writer = new BinarySerializer(new BinaryWriter(bytes, System.Text.Encoding.UTF8, true)))
        {
            if (named) writer.WriteSnapshotHeader();
            writer.WriteObject(clock);
            writer.WriteInt(1234);
        }

        bytes.Position = 0;
        using var reader = new BinarySerializer(bytes);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsType<X3PropellerClock>(reader.ReadObject());
        Assert.Equal(1234, reader.ReadInt());
        Assert.Equal(1, restored.Advance(true));
        Assert.Null(restored.Advance(true));
        for (int i = 0; i < 4; i++) Assert.Null(restored.Advance(false));
        Assert.Equal(2, restored.Advance(false));
    }
}
