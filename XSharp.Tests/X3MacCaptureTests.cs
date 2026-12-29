using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MacCaptureTests
{
    private sealed class CaptureFact : FactAttribute
    {
        public CaptureFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    [Theory]
    [InlineData(-15, -1, false)]
    [InlineData(-14, -1, true)]
    [InlineData(14, -1, true)]
    [InlineData(15, -1, false)]
    [InlineData(0, -24, false)]
    [InlineData(0, -23, true)]
    [InlineData(0, 21, true)]
    [InlineData(0, 22, false)]
    [InlineData(14, 21, true)]
    [InlineData(-14, -23, true)]
    public void InclusiveContactUsesIntegerCentresBeforeTheProjectileAdvances(int dx, int dy, bool hit)
    {
        var shot = new X3MacShotControl();
        shot.Start((184 + dx, 116 + dy));
        var player = new Vector(160, 120) + new Vector(FixedSingle.FromSubpixels(255), FixedSingle.FromSubpixels(255));
        Assert.False(shot.Overlaps(player));
        shot.Advance((0, 0), false, (_, _) => 0);
        Assert.Equal(hit, shot.Overlaps(player));
        shot.Advance((0, 0), false, (_, _) => 0);
        if (dx == 15) Assert.True(shot.Overlaps(player));
    }

    [Theory]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    [InlineData(1, 288, true)]
    [InlineData(32, 0, true)]
    [InlineData(33, 0, false)]
    public void SubmissionUsesTheOrdinaryActorMargin(int left, int x, bool visible)
    {
        Assert.Equal(visible, X3MacShotControl.InView((x, 255), (left, 0)));
        Assert.False(X3MacShotControl.InView((x, 256), (left, 0)));
    }

    [CaptureFact]
    public void TheFixedRecordFinishesBothMessagesAndWaitsForTheObjectReader()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }

        // The same input conditions as test_x3_intro_identity.complete_intro.
        X3CapsuleDialogueWindowControl? window = null;
        X3CapsuleDialogueTextControl? text = null;
        var mac = new X3MacEntranceControl();
        X3MacCaptureControl? fixedActor = null;
        X3MacShotControl? shot = null;
        // The approach request has ended by the first fixed visit.
        Vector player = (4415 + FixedSingle.FromSubpixels(40), 1711);
        Vector camera = (4384, 1536);
        bool printing = false;
        int line = 0, objectGrants = 0;
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var events = new List<(int Tick, string Action)>();
        for (int tick = 0; tick <= 1731; tick++)
        {
            if (fixedActor != null)
            {
                fixedActor.Advance(player, camera, shot!, printing, objectGrants > 0, true, Read);
                if (fixedActor.RetireShot) events.Add((tick, "catch"));
                if (fixedActor.Wake) events.Add((tick, "depart"));
                if (fixedActor.OpenCeiling) events.Add((tick, "ceiling"));
                if (fixedActor.StartEntry) events.Add((tick, "entry"));
                if (fixedActor.LoadObjects)
                {
                    events.Add((tick, "objects"));
                    objectGrants = 3;
                }
                if (fixedActor.LoadBackground) events.Add((tick, "background"));
            }
            if (tick == 0)
                mac.Start((4400, 1696), Read);
            else
            {
                mac.Advance(printing, text?.Snapshot is { Visible: 1, Mouth: 0 }, true,
                    fixedActor?.Wake == true, fixedActor?.Completed != true, Read);
            }
            shot?.Advance(camera, fixedActor!.RetireShot, Read);
            if (mac.Launch)
            {
                events.Add((tick, "launch"));
                shot = new();
                shot.Start(mac.Origin);
                fixedActor = new();
            }
            if (mac.StartMessage || fixedActor?.StartMessage == true)
            {
                Assert.False(printing);
                printing = true;
                line = mac.StartMessage ? 0x34 : 0x31;
                window = new();
                text = null;
            }
            if (window?.Active == true)
            {
                var step = window.Advance(new(ResourceBusy: fixedActor?.RequestsTiles == true,
                    TextRunning: text?.Active == true));
                if (step.BeginText)
                {
                    events.Add((tick, "start"));
                    int message = Read(0x39C1BC + 2 * line, false);
                    text = new(image.AsSpan(0x39 * 0x8000 + (message & 32767), line == 0x34 ? 54 : 211));
                }
                if (step.FinishPrinting) printing = false;
            }
            if (text?.Active == true)
            {
                text.Advance(new(AdvanceRequested: true, Frame: unchecked((byte)tick)));
                if (!text.Active) events.Add((tick, "end"));
            }
            if (objectGrants > 0) objectGrants--;
            writer.Write((byte)mac.Action);
            writer.Write((byte)mac.Timer);
            writer.Write((short)mac.Origin.X.Floor());
            writer.Write((short)mac.Origin.Y.Floor());
            writer.Write((byte)mac.Pose);
            writer.Write((byte)mac.Flags);
            writer.Write((byte)mac.Remaining);
            writer.Write((byte)(fixedActor?.Phase ?? 0));
            writer.Write((byte)(fixedActor?.Timer ?? 0));
            writer.Write((short)(fixedActor?.Origin.X.Floor() ?? 0));
            writer.Write((short)(fixedActor?.Origin.Y.Floor() ?? 0));
            writer.Write((byte)(fixedActor?.Group ?? 0));
            writer.Write((byte)(fixedActor?.Pose ?? 0));
            writer.Write((byte)(fixedActor?.Flags ?? 0));
            writer.Write((byte)(fixedActor?.Remaining ?? 0));
            writer.Write((short)(shot is { Visible: true } ? shot.Origin.X.Floor() : 0));
            writer.Write((short)(shot is { Visible: true } ? shot.Origin.Y.Floor() : 0));
            writer.Write((short)(fixedActor is { ShowBeam: true } ? fixedActor.Beam.X.Floor() : 0));
            writer.Write((short)(fixedActor is { ShowBeam: true } ? fixedActor.Beam.Y.Floor() : 0));
        }
        Assert.Equal([(213, "start"), (279, "end"), (398, "launch"), (418, "catch"),
            (630, "start"), (905, "end"), (1326, "depart"), (1507, "ceiling"),
            (1666, "entry"), (1667, "objects"), (1670, "background")], events);
        Assert.True(mac.Completed);
        Assert.True(fixedActor!.Completed);
        Assert.Equal("9F7AB0AF78D66F527C61E915459559B6D4DCE433FDDE97D8CF03544CAB2C5449", Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }
}
