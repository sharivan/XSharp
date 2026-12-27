using System.Security.Cryptography;
using XSharp.Engine.Games;
using Xunit;
using Body = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public sealed class X2GatorCapsuleIdleTests
{
    // docs/parity/gator-capsule-source.json. The actor occupies $0D58
    // on each visit. Its first two states are allocation and initialization.
    // Hash the flags (+0F), remaining (+13) and image (+17) for every idle
    // update. The final visit continues beyond the end of the recording.
    [Theory]
    [InlineData(1043, 1213, true, "E99F573CA39E0242A4BBD176C16C21EEFA13BDD841E9FD2D35FAAFF328A7AB7F")]
    [InlineData(1514, 1725, true, "62D07438C77341910D981605E715629C4DA94E36571D87CEDF22C2F0866A3242")]
    [InlineData(6134, 6226, true, "C2914F7A8DE931795C62049A507A022E40DE0E2F5B0EC7A6F89F5522E67C8BA3")]
    [InlineData(7156, 7395, false, "A1E80E975EB79C41E805599361AD0FDC059B2F58BE1A869BAF16CC5562D95715")]
    public void X2GatorCapsuleMatchesTheIdleLoopForEachVisit(
        int admission, int lastObserved, bool retired, string digest)
    {
        var body = new Body(8);
        Assert.Equal(ArmorParts.Arms, body.Part);
        var first = body.Advance();
        Assert.Equal(Body.Request.InitializeBody, first.Requests);
        Assert.False(first.Draw);
        using var states = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> record = stackalloc byte[3];
        for (int i = admission + 2; i <= lastObserved; i++)
        {
            var step = body.Advance();
            Assert.Equal(Body.Phase.Idle, body.Snapshot.Phase);
            Assert.Equal(Body.Request.None, step.Requests);
            Assert.True(step.Draw);
            record[0] = step.AnimationFlags;
            record[1] = body.Snapshot.AnimationRemaining;
            record[2] = step.Image;
            states.AppendData(record);
        }
        Assert.Equal(digest, Convert.ToHexString(states.GetHashAndReset()));
        if (retired) Assert.True(body.Advance(new(Despawn: true)).Remove);
        Assert.Equal(!retired, body.Active);
    }
}
