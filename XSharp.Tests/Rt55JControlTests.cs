using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Action = XSharp.Bosses.X1.Rt55JControl.Action;
using Motion = XSharp.Bosses.X1.Rt55JClawControl.Action;

namespace XSharp.Tests;

public sealed class Rt55JControlTests
{
    private sealed class Arena : IRt55JScene, IRt55JClawScene
    {
        internal Rt55JControl Body { get; } = new();
        internal Rt55JClawControl? Claw;
        internal bool? Pending;
        internal bool Retired, Full, HitWall;
        internal Vector Held;
        internal int Rolls, Landings, Bursts, Dust;
        internal byte Random;
        internal Func<int, int, byte>? Map;
        public Vector Target { get; set; } = new(1664, 416);
        public bool PlayerLocked { get; set; }
        public int Clock { get; set; }
        public byte Material(int x, int y) => Map?.Invoke(x, y) ?? (byte)(y >= 448 || x < 1568 ? 59 : 0);
        public byte Roll() { Rolls++; return Random; }
        public void Land() => Landings++;
        public void Explode() => Bursts++;
        public void Retire() => Retired = true;
        public void PlaceCaptive(Vector position) => Held = position;
        public void Pull(int pixels) => Body.Pull(pixels);
        public void DragDust() => Dust++;
        public void StrikeWall(bool carrying) => HitWall = carrying;
        public bool RequestClaw(bool throwing)
        {
            if (Full) return false;
            Pending = throwing;
            return true;
        }
        public void Return(bool captured)
        {
            Body.ReturnClaw(captured);
            Claw = null;
        }

        public void Visit(int visit)
        {
            Clock = visit;
            if (Pending is bool throwing)
            {
                Pending = null;
                Claw = new();
                Claw.Initialize(Body.Center.RoundToFloor() + (0, 11), Body.Right, true, throwing);
                if (throwing) PlaceCaptive(Claw.Center);
            }
            else Claw?.Tick(this);
            if (visit == 363) Body.Initialize((1744, 224), 0);
            else Body.Tick(this);
        }
    }

    // test_x1_rt55j_motion.py. Every initialized actor visit includes
    // both coordinates and fractions, signed speeds and the pose clock.
    [Theory]
    [InlineData("return", 638, 369, "7DEA995B92474B1CD675045CF8C73AB882302414B6D9FB477329E79D4457AA0F")]
    [InlineData("jump", 602, 240, "C8AFA59CA09D19B8F5AA4E3F4CC7266F6190F0672B18CBF64F9059FB1DF7CD78")]
    [InlineData("throw", 610, 290, "FF0BBD333B869119A170E5A024219DB08FD9AE1067E5837203095C9C22E9A3C0")]
    [InlineData("defeat", 528, 166, "79A9218A07493570A560DF8A37DFC009D3BC4C9A79B69681577A1F722C9A5E36")]
    public void EveryBodyAndClawVisitMatchesTheControlledCpu(string branch, int end, int visits, string digest)
    {
        var room = new Arena { Random = (byte)(branch == "jump" ? 31 : 0) };
        var body = room.Body;
        using var memory = new MemoryStream();
        using var trace = new BinaryWriter(memory);
        for (int visit = 363; visit <= end; visit++)
        {
            if (branch == "throw" && visit == 552) room.Claw!.Capture();
            room.Visit(visit);
            if (branch == "defeat" && visit == 409) body.Defeat();
            Record(trace, visit, 9, (byte)body.Phase, body.Step, body.Center, body.Horizontal, body.Upward, body.PoseClock);
            if (room.Claw is { } claw)
                Record(trace, visit, 7, (byte)claw.Phase, claw.Step, claw.Center, claw.Horizontal, claw.Upward, claw.PoseClock);

            switch (visit)
            {
                case 408:
                    Assert.Equal((4, 415, 1), (body.Step, body.Center.Y.Floor(), room.Landings));
                    break;
                case 428 when branch != "defeat":
                    Assert.Equal((Action.Idle, 60), (body.Phase, body.Remaining));
                    break;
                case 488 when branch != "defeat":
                    Assert.Equal(branch == "jump" ? Action.Jump : Action.Attack, body.Phase);
                    break;
                case 519 when branch == "jump":
                    Assert.Equal((-320, 1512, 1742), (body.Horizontal, body.Upward, body.Center.X.Floor()));
                    break;
                case 544 when branch != "jump":
                    Assert.True(body.GuardOpen);
                    Assert.Null(room.Claw);
                    Assert.False(room.Pending);
                    break;
                case 545 when branch != "jump":
                    Assert.Equal(new Vector(1708, 426), room.Claw!.Center);
                    Assert.Equal(1718, room.Claw.LinkX(1));
                    break;
                case 551 when branch == "jump":
                    Assert.Equal((Action.Fall, -24), (body.Phase, body.Upward));
                    break;
                case 552 when branch == "jump":
                    Assert.Equal(-48, body.Upward);
                    break;
                case 569 when branch == "throw":
                    Assert.Equal(new Vector(1770, 370), room.Held);
                    Assert.False(body.GuardOpen);
                    break;
                case 577 when branch == "return":
                    Assert.Equal((Motion.Wait, 30, 1615), (room.Claw!.Phase, room.Claw.Remaining, room.Claw.Center.X.Floor()));
                    Assert.Equal((1709, 1625), (room.Claw.LinkX(1), room.Claw.LinkX(10)));
                    break;
                case 592 when branch == "throw":
                    Assert.True(room.Pending);
                    Assert.Null(room.Claw);
                    break;
                case 609 when branch == "throw":
                    Assert.False(room.HitWall);
                    Assert.Equal(new Vector(1580, 426), room.Held);
                    break;
            }
        }
        switch (branch)
        {
            case "defeat":
                Assert.False(room.Retired);
                room.Visit(529);
                Assert.Equal(120, room.Bursts);
                Assert.True(room.Retired);
                break;
            case "throw":
                Assert.True(room.HitWall);
                Assert.Equal(new Vector(1580, 426), room.Held);
                Assert.Equal(new Vector(1576, 426), room.Claw!.Center);
                break;
            case "jump":
                Assert.Equal(2, room.Landings);
                Assert.Equal(new Vector(1664, 415 + FixedSingle.FromSubpixels(40)), body.Center);
                break;
            case "return":
                Assert.Null(room.Claw);
                Assert.Equal((Action.Idle, 60), (body.Phase, body.Remaining));
                break;
        }
        Assert.Equal(visits * 28, memory.Length);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(memory.ToArray())));
    }

    private static void Record(BinaryWriter writer, int visit, int actor, byte phase, int step, Vector position,
        short vx, short vy, Rt55JAnimation pose)
    {
        foreach (int value in new[] { visit, actor, phase, step, position.X.Floor(), position.X.RawValue >> 8 & 255,
            position.Y.Floor(), position.Y.RawValue >> 8 & 255, vx, vy, pose.Remaining, pose.Image, pose.Marker, pose.Cursor })
            writer.Write((ushort)value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AttackUsesThreeProbesAndOnlyEligibleTargetsSpendARoll(bool right)
    {
        int sign = right ? 1 : -1;
        var room = new Arena { Target = (256 + sign * 127, 129), Random = 21 };
        var center = new Vector(256, 256);
        foreach (int gap in new[] { 22, 38, 54 })
        {
            room.Map = (x, y) => (byte)(x == 256 + sign * gap && y == 268 ? 52 : 51);
            Assert.False(Rt55JControl.ChooseAttack(center, right, room));
        }
        room.Map = (_, _) => 51;
        room.Target = (256 + sign * 128, 256);
        Assert.False(Rt55JControl.ChooseAttack(center, right, room));
        room.Target = (256 + sign * 127, 128);
        Assert.False(Rt55JControl.ChooseAttack(center, right, room));
        Assert.Equal(0, room.Rolls);
        room.Target = (256 + sign * 127, 129);
        Assert.True(Rt55JControl.ChooseAttack(center, right, room));
        room.Target = (256 + sign * 127, 500);
        Assert.True(Rt55JControl.ChooseAttack(center, right, room));
        room.Random = 22;
        Assert.False(Rt55JControl.ChooseAttack(center, right, room));
        Assert.Equal(3, room.Rolls);
    }

    [Fact]
    public void MissingFirstClawKeepsGuardAndConsumesReplyOnTheFollowingVisit()
    {
        var room = new Arena { Full = true };
        for (int i = 363; i <= 544; i++) room.Visit(i);
        Assert.Equal((Action.Attack, 4, false), (room.Body.Phase, room.Body.Step, room.Body.GuardOpen));
        room.Visit(545);
        Assert.Equal((Action.Idle, 60), (room.Body.Phase, room.Body.Remaining));
        Assert.Null(room.Claw);
    }

    [Fact]
    public void BothSweepReceiversAndRecoveryMatchAllWeaponColumns()
    {
        var rows = File.ReadLines(Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", "native-damage-rows", "x1.csv"))
            .Skip(1).Select(row => row.Split(',')).Where(row => row[0] is "00" or "05" or "06").ToArray();
        Assert.Equal(90, rows.Length);
        foreach (var row in rows)
            Assert.Equal(Convert.ToInt32(row[3], 16), Rt55J.Damage(Convert.ToInt32(row[0], 16), Convert.ToInt32(row[1], 16)));
    }

    [Fact]
    public void FragmentsDrawSignedVelocitiesOnlyAtInitializationAndFlickerByPhysicalSlot()
    {
        int[] variants = [198, 197, 198, 199, 196, 197, 197, 198];
        int[] vx = [384, 128, 512, -512, 384, -384, -640, -512];
        int[] up = [512, 1152, 1152, 768, 640, 1408, 1024, 1152];
        var rng = new XSharp.Engine.RNG();
        rng.UpdateSeed(0x1234);
        foreach (int variant in variants)
            Assert.Equal(variant, 196 + (rng.NextValue() & 3));
        Assert.Equal(6586, rng.Value);
        for (int i = 0; i < variants.Length; i++)
        {
            var control = new X1TerrainDebrisControl();
            control.InitializeBarrier((byte)variants[i], i, (1552, 272), rng.NextValue);
            Assert.Equal((20, 4, variants[i] - 195, false), (control.Sheet, control.Remaining, control.Image, control.Visible));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx[i]), FixedSingle.FromSubpixels(-up[i])), control.Velocity);
            control.Advance(1536, 256);
            Assert.Equal(i % 2 == 0, control.Visible);
            Assert.Equal(3, control.Remaining);
        }
        Assert.Equal(35546, rng.Value);
    }
}
