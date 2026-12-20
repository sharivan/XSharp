using System.Security.Cryptography;
using XSharp.Engine.Collision;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X2.MorphMothControl;
using ThreadControl = XSharp.Bosses.X2.MorphMothThread;

namespace XSharp.Tests;

public sealed class X2MorphMothThreadTests
{
    private static CollisionData Ceiling(int x, int y) => (CollisionData)(y < 32 ? 0x33 : 0);

    [Theory]
    [InlineData(0, 1023, 0)]
    [InlineData(127, 0, 1023)]
    [InlineData(128, 0, 1023)]
    [InlineData(129, -13, 1023)]
    [InlineData(160, -392, 941)]
    [InlineData(255, -1024, 0)]
    [InlineData(384, 0, -1024)]
    public void ReleaseUsesCx4SignedComponents(int heading, short x, short y) =>
        Assert.Equal((x, y), ThreadControl.Project(heading, 0x400));

    [Fact]
    public void CocoonSamplesLastLiveLinkBeforeProjectingTheNewAngle()
    {
        var body = new Body();
        body.Initialize(0x1480, 0x710, false, false);
        var thread = new ThreadControl();
        int frame = 0;
        void Tick()
        {
            body.Advance(thread.Apply(body, default), signal => thread.Handle(body, signal));
            thread.Advance(body, frame++, Ceiling);
        }
        for (int i = 0; i < 2 + 96; i++) Tick();
        for (int i = 0; i < 12; i++)
        {
            Assert.True(thread.TryGetPart(i, out var link));
            Assert.Equal(0x148000, link.XRaw);
            Assert.Equal(0x71800 + i * 2047, link.YRaw);
            Assert.Equal(0x4F, link.Group);
            Assert.Equal(1, link.Script);
            Assert.True(link.FacingRight);
        }
        Assert.False(thread.TryGetPart(12, out _));
        for (int i = 0; i < 67; i++) Tick();
        Assert.Equal(Body.Phase.StartSwing, body.State);
        Tick();
        var sample = thread.Apply(body, default);
        Assert.Equal(0x71800 + 11 * 2047, sample.AnchorY);
        Tick();
        Assert.Equal(sample.AnchorX, body.X);
        Assert.Equal(sample.AnchorY, body.Y);
        Assert.Equal(0x7FF0, body.Angle);
        Assert.True(thread.TryGetPart(11, out var rotated));
        Assert.False(rotated.FacingRight);
        thread.Handle(body, new(Body.Event.RemoveLink, 11));
        Assert.Equal(0x71800 + 10 * 2047, thread.Apply(body, default).AnchorY);
        thread.Handle(body, new(Body.Event.ClearLinks));
        Assert.Null(thread.Apply(body, default).AnchorY);
    }

    [Fact]
    public void ReleasePreservesTheProjectedVelocityOnTheClearSignal()
    {
        var body = new Body();
        body.Initialize(0x1480, 0x710, false, false);
        var thread = new ThreadControl();
        for (int i = 0; i < 2200; i++)
        {
            var input = thread.Apply(body, default);
            body.Advance(input, signal => thread.Handle(body, signal));
            thread.Advance(body, i, Ceiling);
            if (body.State != Body.Phase.Drop) continue;
            Assert.Equal(input.ReleaseHorizontal, body.Horizontal);
            Assert.Equal(input.ReleaseUpward, body.Upward);
            Assert.Null(thread.Apply(body, default).AnchorX);
            return;
        }
        Assert.Fail("The cocoon never detached.");
    }

    [Fact]
    public void ThreadAdvancesFourPixelsAddsEveryOtherPassAndHoldsTenTicksAtCeiling()
    {
        var body = new Body();
        body.Initialize(128, 160, false, false);
        var thread = new ThreadControl();
        thread.Handle(body, new(Body.Event.RequestThread));
        thread.Advance(body, 0, Ceiling);
        Assert.True(thread.HeadActive);
        Assert.False(thread.TryGetPart(ThreadControl.HeadIndex, out _));
        for (int i = 1; i <= 30; i++)
        {
            thread.Advance(body, i, Ceiling);
            Assert.True(thread.TryGetPart(ThreadControl.HeadIndex, out var head));
            Assert.Equal((160 - 4 * i) << 8, head.YRaw);
            Assert.Null(thread.ThreadLength);
            Assert.True(thread.TryGetPart((i - 1) / 2, out var strand));
            Assert.Equal(9, strand.Script);
            Assert.Equal((156 - 8 * ((i - 1) / 2)) << 8, strand.YRaw);
            Assert.False(thread.TryGetPart((i + 1) / 2, out _));
            if (i == 13) thread = BossSnapshot.Restore(thread);
        }
        thread.Advance(body, 31, Ceiling);
        Assert.Equal((byte)15, thread.Apply(body, default).ThreadLength);
        Assert.True(thread.TryGetPart(ThreadControl.HeadIndex, out var tip));
        Assert.Equal(37 << 8, tip.YRaw);
        Assert.True(thread.TryGetPart(14, out var last));
        Assert.Equal(10, last.Script);
        for (int i = 32; i <= 40; i++)
        {
            thread.Advance(body, i, Ceiling);
            Assert.True(thread.HeadActive);
        }
        thread.Advance(body, 41, Ceiling);
        Assert.False(thread.HeadActive);
        Assert.Equal((byte)15, thread.ThreadLength);
        thread.Handle(body, new(Body.Event.RemoveLink, 0));
        Assert.False(thread.TryGetPart(0, out _));
        Assert.True(thread.TryGetPart(1, out _));
        Assert.Equal((byte)14, thread.ThreadLength);
        thread.Handle(body, new(Body.Event.ClearLinks));
        thread.Handle(body, new(Body.Event.ReleaseThread));
        Assert.Null(thread.ThreadLength);
        Assert.False(thread.TryGetPart(1, out _));
    }

    [Fact]
    public void MissingCeilingDoesNotFabricateThreadReadinessOrOverwriteHeadSlot()
    {
        var body = new Body();
        body.Initialize(128, 400, false, false);
        var thread = new ThreadControl();
        thread.Handle(body, new(Body.Event.RequestThread));
        for (int i = 0; i < 100; i++) thread.Advance(body, i, (_, _) => CollisionData.NONE);
        Assert.Null(thread.ThreadLength);
        Assert.True(thread.TryGetPart(29, out var strand));
        Assert.Equal(9, strand.Script);
        Assert.True(thread.TryGetPart(30, out var head));
        Assert.Equal(0, head.Script);
        Assert.False(thread.TryGetPart(31, out _));
        thread.Handle(body, new(Body.Event.ReleaseThread));
        Assert.False(thread.HeadActive);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 image.";
        }
    }

    [SourceFact]
    public void SourceConfirmsProjectionCallsThreadDispatchAndLinkDescriptors()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Check(0x03B309, 91, "AE393FC7D362C293CDA052E2B8148B403FF7986B9FB7CFE6B2CA7DF42F86409E");
        Check(0x03B3FF, 173, "63C3C037475E18BD0138DF88EDEF342EC53F95A9A7AE65AB5BC210FD355E9C28");
        Check(0x03E768, 464, "22E792911BF8E3103333620D23659F10BFC0A81E24A910908EF2D954348BD338");
        Check(0x06E6C4, 42, "DE8C452BABC825341A7443BC5B20D76805B2798FD2A1EBF62B57B3ED68DC3BC6");
        Check(0x03AE1C, 225, "6286487CFDC73D9BD4B32ADB7FE39B2B92867B6585D5FBBA5EA43F013D83834C");
        Check(0x03B0DF, 118, "5AC3919DA87DB65B8FB162273B88E220BE74C4407261E5AE7E8812A06A42E87D");

        void Check(int address, int size, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(address, size))));
    }
}
