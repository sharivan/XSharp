using System.Security.Cryptography;
using System.Text;
using XSharp.Bosses.X2;
using XSharp.Serialization;
using Xunit;
using Phase = XSharp.Bosses.X2.MechaniloidControl.Phase;
using Move = XSharp.Bosses.X2.MechaniloidControl.Move;

namespace XSharp.Tests;

public class X2MechaniloidControlTests
{
    private static MechaniloidControl Opening()
    {
        var owner = new MechaniloidControl();
        owner.Enter(7220);
        return owner;
    }

    private static void Visit(MechaniloidControl owner, int t) =>
        owner.Advance(7220, false, owner.X - 128, (t & 1) != 0, static () => 0);

    [Theory]
    [InlineData(16, false)]
    [InlineData(285, true)]
    [InlineData(734, true)]
    public void MechaniloidSnapshotResumesAllMotionGroupsAndLinks(int frame, bool metadata)
    {
        var owner = Opening();
        for (int t = 0; t < frame; t++) Visit(owner, t);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = metadata };
        serializer.WriteObject(owner);
        stream.Position = 0;
        var restored = Assert.IsType<MechaniloidControl>(serializer.ReadObject());
        Assert.Equal(stream.Length, stream.Position);
        Assert.NotSame(owner.Pieces[0], restored.Pieces[0]);
        for (int t = frame; t < frame + 320; t++)
        {
            Assert.Equal((owner.State, owner.Action, owner.Step, owner.Timer, owner.Completed, owner.Follow, owner.Cue),
                (restored.State, restored.Action, restored.Step, restored.Timer, restored.Completed, restored.Follow, restored.Cue));
            Assert.Equal((owner.X256, owner.Y256, owner.Horizontal, owner.Upward, owner.HeadX, owner.HeadY, owner.Pose, owner.EyePose),
                (restored.X256, restored.Y256, restored.Horizontal, restored.Upward, restored.HeadX, restored.HeadY, restored.Pose, restored.EyePose));
            Assert.Equal(20, restored.Pieces.Count);
            for (int i = 0; i < owner.Pieces.Count; i++)
            {
                var a = owner.Pieces[i];
                var b = restored.Pieces[i];
                Assert.Equal((a.X256, a.Y256, a.Horizontal, a.Upward, a.Pose, a.Attribute, a.Priority, a.Tag, a.Remaining, a.Bounce),
                    (b.X256, b.Y256, b.Horizontal, b.Upward, b.Pose, b.Attribute, b.Priority, b.Tag, b.Remaining, b.Bounce));
            }
            Visit(owner, t);
            Visit(restored, t);
        }
    }

    [Theory]
    [InlineData(0, 830, "4DB59D94FFE9C875263183D30E1C8A07F10C8F2BCEC671BF7429C8438881537A")]
    [InlineData(1, 1090, "D9DD9C31383B90A38423F45EA9B9F5A27F63E67E70D3D7CA3CE70D3ADA28D6C9")]
    public void OpeningPunchAndRepeatedJumpsMatchTheOwnerHeadAndAllTwentyLinks(byte seed, int length, string digest)
    {
        var owner = Opening();
        var buffer = new StringBuilder();
        for (int t = 0; t < length; t++)
        {
            owner.Advance(7220, false, owner.X - 128, (t & 1) != 0, () => seed);
            if (t < 34)
            {
                Assert.False(owner.Assembled);
                continue;
            }
            List<int> fields = [t, owner.X256, owner.Y256, owner.Horizontal, owner.Upward, (int)owner.Action,
                owner.Step, owner.Gauge, owner.Completed, owner.Follow, owner.HeadX, owner.HeadY, owner.Pose, owner.EyePose];
            foreach (var part in owner.Pieces)
                fields.AddRange([part.X256, part.Y256, part.Pose, part.Attribute, part.Priority, part.Tag]);
            buffer.AppendJoin(' ', fields).Append('\n');
        }
        var bytes = Encoding.UTF8.GetBytes(buffer.ToString());
        // Same ordered fields as tools/parity/test_x2_mechaniloid.py.
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(bytes)));
    }

    [Fact]
    public void EyeOpeningAndGaugeCompleteBeforeXCanFight()
    {
        var owner = Opening();
        for (int t = 0; t <= 342; t++)
        {
            Visit(owner, t);
            if (t < 342) Assert.False(owner.Hit(0));
            if (t == 116) Assert.Equal((1200, 0x25, 72), (owner.Y, owner.Cue, owner.Shake));
            if (t == 172) Assert.Equal(Move.Open, owner.Action);
            if (t == 215) Assert.Equal(0x74, owner.Cue);
            if (t == 275) Assert.Equal(0, owner.EyePose);
            if (t is >= 276 and < 342)
            {
                Assert.Equal(Phase.Fill, owner.State);
                Assert.Equal((t - 276) / 2, owner.Gauge);
                Assert.Equal(t > 276 && (t & 1) == 0 ? 0x15 : 0, owner.Cue);
            }
        }
        Assert.Equal((Phase.Battle, Move.WalkLeft, 32), (owner.State, owner.Action, owner.Gauge));
        Assert.Equal(new byte[] { 3, 5, 10, 8, 48, 4, 5, 128 }, Enumerable.Range(0, 8).Select(owner.Response));
        Assert.True(owner.Hit(29));
        Assert.Equal((5, 59, (byte)0), (owner.Receiver, owner.Flash, owner.Response(0)));
        for (int t = 343; t <= 401; t++) Visit(owner, t);
        Assert.Equal((3, 0), (owner.Receiver, owner.Flash));
    }

    [Fact]
    public void LethalHitKeepsTheBodyUntilTheExpandingWindowCoversBothSides()
    {
        var owner = Opening();
        for (int t = 0; t <= 342; t++) Visit(owner, t);
        Assert.True(owner.Hit(0));
        List<int> pulses = [];
        for (int t = 1; t <= 768; t++)
        {
            Visit(owner, t);
            Assert.Equal(t == 2, owner.Freeze);
            Assert.Equal(t == 62, owner.Release);
            Assert.Equal(t == 365, owner.Detached);
            Assert.Equal(t < 365, owner.Assembled);
            Assert.Equal(t == 768, owner.State == Phase.Victory);
            if (owner.White && owner.State <= Phase.Window && t <= 351) pulses.Add(t);
            if (t == 365) Assert.Equal(28, owner.Brightness);
            if (t == 513) Assert.Equal((Phase.Delay, 0), (owner.State, owner.Brightness));
        }
        Assert.Equal((50, 82, 291, 351), (pulses.Count, pulses.First(), pulses[19], pulses.Last()));
    }
}
