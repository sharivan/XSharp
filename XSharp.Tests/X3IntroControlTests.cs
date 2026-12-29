using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IntroControlTests
{
    private static int Raw(FixedSingle value) => value.RawValue >> 8;
    private static int? Floor(int x, int y) => y >= 1216 ? 1216 : null;
    private static int Visible(bool value) => value ? 0x81 : 0;
    private static void Write(BinaryWriter stream, params int[] values)
    {
        foreach (int value in values) stream.Write(value);
    }

    private static string Digest(MemoryStream stream)
    {
        return Convert.ToHexStringLower(SHA256.HashData(stream.ToArray()));
    }

    [Fact]
    public void BothRidersUseThePriorCarrierPositionAndRestoreTheSavedSeed()
    {
        var scene = new X3IntroControl((256, 256), (2560, 1024), 384);
        using var ready = new MemoryStream();
        using var player = new MemoryStream();
        using var partner = new MemoryStream();
        using var aircraft = new MemoryStream();
        using var rw = new BinaryWriter(ready);
        using var pw = new BinaryWriter(player);
        using var zw = new BinaryWriter(partner);
        using var aw = new BinaryWriter(aircraft);
        for (int visit = 0; visit < 164; visit++)
        {
            scene.AdvanceReady();
            Write(rw, scene.SpawnX << 8, 256 << 8, scene.CameraX << 8, scene.CameraY << 8);
        }
        var random = new RNG(0x43B7);
        Vector origin = (scene.SpawnX, 256);
        bool landed = false;
        var shots = new List<int>();
        var cuts = new List<int>();
        for (int turn = 0; turn <= 1824; turn++)
        {
            var zero = scene.Partner;
            // The window is external to both movement routines. Supply
            // the printing latch and mouth transitions of the CPU test.
            zero.Speaking = turn is >= 1296 and < 1336 && ((turn - 1296) & 8) == 0 ||
                turn is >= 1378 and < 1418 && ((turn - 1378) & 8) == 0;
            var frame = scene.Advance(origin, landed, turn < 1494, random, Floor);
            origin += frame.Motion;
            if (scene.State == X3IntroControl.Phase.Fall && Floor(origin.X.Floor(), origin.Y.Floor() + 17) is int floor)
            {
                origin += (0, floor - 17 - origin.Y.Floor());
                landed = true;
            }
            if (scene.LaunchShot) shots.Add(turn);
            if (zero.Slash) cuts.Add(turn);
            if (turn == 1) Assert.Equal(RNG.INITIAL_SEED, random.Value);
            if (turn == 1195) Assert.True(zero.BeginDialogue);
            if (turn == 1823) Assert.Equal(X3IntroControl.Phase.Return, scene.State);
            Write(pw, Raw(origin.X), Raw(origin.Y), Raw(frame.Velocity.X), -Raw(frame.Velocity.Y),
                scene.State == X3IntroControl.Phase.Done ? 0 : (int)scene.State, scene.Pose,
                scene.CameraX << 8, scene.CameraY << 8);
            if (turn is >= 878 and <= 1583)
                Write(zw, zero.Active ? 1 : 0, (int)zero.State, Raw(zero.Origin.X), Raw(zero.Origin.Y),
                    Raw(zero.Speed.X), -Raw(zero.Speed.Y), zero.Group, zero.Pose, Visible(zero.Visible));
            if (turn is >= 62 and <= 1140)
                for (int slot = 0; slot < scene.Planes.Length; slot++)
                {
                    var plane = scene.Planes[slot];
                    if (plane.Active)
                        Write(aw, 0x14, Raw(plane.Origin.X), Raw(plane.Origin.Y),
                            Raw(plane.Speed.X), -Raw(plane.Speed.Y), Visible(plane.Visible), plane.Pose);
                    else if (slot == 3 && scene.CarrierPresent)
                        Write(aw, 0x17, Raw(scene.Carrier.X), Raw(scene.Carrier.Y),
                            Raw(scene.CarrierSpeed.X), -Raw(scene.CarrierSpeed.Y), Visible(scene.CarrierVisible), 8);
                    else Write(aw, 0, 0, 0, 0, 0, 0, 0);
                }
        }
        string[] actual = [Digest(ready), Digest(player), Digest(partner), Digest(aircraft)];
        Assert.Equal(new[] {
            "e8d6c8d5a944e26e6269f2c33085c04c17a4cba209faab03c72d1fc613fb245a",
            "764ad891e91abfdcdfc0b655079976db3833c196b0871ec14749d8af4080e67b",
            "c408913981cd87c252a5e424c3a574d7429ce8b4e2757f90948048b001260759",
            "ce12ed3d8f8df2d2687328e48e8df9ac0b620f3ef7b440f704ddc460c9bbd279" }, actual);
        Assert.Equal(Enumerable.Range(0, 14).Select(i => 879 + 8 * i), shots);
        Assert.Equal(new[] { 978 }, cuts);
        Assert.Equal(X3IntroControl.Phase.Done, scene.State);
        Assert.Equal((ushort)0x43B7, random.Value);
        Assert.Throws<InvalidOperationException>(() => scene.Advance(origin, true, false, random, Floor));
    }

    [Fact]
    public void ThePrintingLatchCanDelayReleaseAndOnlyChangesTheFinalCountdown()
    {
        var scene = new X3IntroControl((256, 256), (2560, 1024), 384);
        for (int visit = 0; visit < 164; visit++) scene.AdvanceReady();
        var random = new RNG(0x1234);
        Vector x = (scene.SpawnX, 256);
        for (int step = 0; step <= 1884; step++)
        {
            x += scene.Advance(x, x.Y.Floor() >= 1199, step < 1554, random, Floor).Motion;
            if (x.Y.Floor() > 1199) x = (x.X, 1199);
            if (step == 1553) Assert.Equal(X3IntroPartner.Phase.Talk, scene.Partner.State);
            if (step == 1554) Assert.Equal(X3IntroPartner.Phase.Pause, scene.Partner.State);
            if (step == 1883) Assert.Equal(X3IntroControl.Phase.Return, scene.State);
        }
        Assert.Equal(X3IntroControl.Phase.Done, scene.State);
        Assert.Equal((ushort)0x1234, random.Value);
    }

    [Theory]
    [InlineData(-96, -80, true)]
    [InlineData(351, 303, true)]
    [InlineData(352, 303, false)]
    [InlineData(-97, -80, false)]
    [InlineData(351, 304, false)]
    [InlineData(-96, -81, false)]
    public void AircraftUseTheExtendedDriftBox(int x, int y, bool visible) =>
        Assert.Equal(visible, X3IntroAircraft.InView(400 + x, 920 + y, 400, 920));
}
