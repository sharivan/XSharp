using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GarakutaWorkTests
{
    private sealed class WithStageAttribute : TheoryAttribute
    {
        public WithStageAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 image.";
        }
    }

    [Theory]
    [InlineData(2401, 336, 514)]
    [InlineData(2210, 481, 662)]
    [InlineData(2210, 128, 662)]
    [InlineData(2016, 336, 514)]
    public void TheRobotReleasesThePlacementOneVisitAfterLeavingTheCamera(ushort x, ushort y, int clocks)
    {
        Assert.Equal(clocks + 104, X2GarakutaWork.BeginRetirement(2336, 416, x, y));
        Assert.Equal(764 + 104, X2GarakutaWork.Retire(true));
        Assert.Equal(616 + 104, X2GarakutaWork.Retire(false));
    }

    [Fact]
    public void TheLastPixelOnEachSideStillRunsTheRobot()
    {
        Assert.Null(X2GarakutaWork.BeginRetirement(2336, 416, 2400, 336));
        Assert.Null(X2GarakutaWork.BeginRetirement(2336, 416, 2017, 336));
        Assert.Null(X2GarakutaWork.BeginRetirement(2336, 416, 2210, 129));
        Assert.Null(X2GarakutaWork.BeginRetirement(2336, 416, 2210, 480));
    }

    [Fact]
    public void TheFirstPaletteSeesItsLaterSiblingAndRetiresBeforeTheSecondScan()
    {
        var pool = new X2PaletteUploadPool();
        ulong used = 0x82;
        pool.Admit(new(2, 31, 0, 0, 100), ref used);
        pool.Admit(new(3, 31, 0, 0, 105), ref used);
        Assert.Equal(new ushort[] { 100, 105 }, pool.Links);
        var clocks = new int[2];
        ulong before = used;
        // A lower slot has retired. The later slot seven still appears
        // occupied to both callers, even if it retires on this same pass.
        used &= ~0x82UL;
        Assert.Equal(2, pool.Visit(new(), [], [], 1, 0, 0, 1, before, ref used, clocks));
        Assert.Equal(X2SmallObjectWorkPlanner.StartPalette(2, 0x8C, 0x0C, true).IntrinsicMasterCycles, clocks[0]);
        Assert.Equal(X2SmallObjectWorkPlanner.StartPalette(3, 0x88, 0x08, true).IntrinsicMasterCycles, clocks[1]);
        Assert.Equal(8UL, used);
        Assert.Equal(105, Assert.Single(pool.Links));
        Assert.Throws<InvalidOperationException>(() => pool.Admit(new(3, 32, 0, 0, 110), ref used));
    }

    [WithStage]
    [InlineData(2230, 128, 32, false, "9CF6549873D5181373ACC91BD6FAF79CAD12BD3301B6FA55E6D3300D6A6FB278")]
    [InlineData(2455, 128, 32, false, "D7A293AE6B8AFB24A0375A0B0A685EF418CBFDB2A1BADFFB5C2A03B317497276")]
    [InlineData(2230, 0, 0, false, "0C5E1E758D0625E008AA9D055EC47AB890F60A782E5DBACC65F55B92DE16C946")]
    [InlineData(2455, 0, 0, false, "8F9242FF586FEBAFCF7434F76961480629168193285C465C6CA9C658D54CD998")]
    [InlineData(2230, 255, 230, true, "D3FDB777FE4F402BA45C5CFFBEF4A2159BA54DBA5ABDE08AAF39568007E3975F")]
    [InlineData(2455, 255, 230, true, "02B49B49B4D6A8B08FAD8A0221D770DF4D40BCAAB358D4521D8C08B7FC5C7614")]
    public void FallingAndWalkingMatchTheCpuWithRetainedFractions(int playerX, byte fx, byte fy, bool cross,
        string expected)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var terrain = X2LatePlayerWorkPlannerTests.StageForeground(1);
        var body = new GarakutaRobotMotion((FixedSingle.FromPixelsAndSubPixels(2336, fx),
            FixedSingle.FromPixelsAndSubPixels(416, fy)));
        X2GarakutaWork work = default;
        for (byte count = 186; count <= 210; count++)
        {
            if (cross && count == 190) playerX = playerX == 2230 ? 2455 : 2230;
            var player = new X2PlayerDispatchState(new(playerX << 8, 350 << 8, 0, 0, 0, 0, 0),
                default, default, 0, 0, 0, 0xA153, 0x40, 0, 0);
            int x = body.Origin.X.RawValue >> 8, y = body.Origin.Y.RawValue >> 8;
            short velocity = (short)-(body.Velocity.Y.RawValue >> 8);
            byte gravity = body.Gravity;
            bool entering = body.Mode == 0;
            body.Advance(playerX, count, p => (CollisionData)terrain((ushort)p.X.Floor(), (ushort)p.Y.Floor()),
                _ => throw new InvalidOperationException(), () => throw new InvalidOperationException(),
                () => throw new InvalidOperationException());
            if (entering)
                work = X2GarakutaWork.Initialize((ushort)(x >> 8), (ushort)playerX, bank);
            else
            {
                work = X2GarakutaWork.Approach(x, y, velocity, gravity, body.Facing == Direction.RIGHT,
                    2200, 336, work.Sprite.HasValue, count, work.Animation, bank, player, [], terrain, out var result);
                Assert.Equal(body.Origin.X.Floor(), result.X);
                Assert.Equal(body.Origin.Y.Floor(), result.Y);
                Assert.Equal(body.Contact, result.Contacts2B);
            }
            writer.Write(checked((ushort)work.HandlerMasterCycles));
            Record(writer, body, work, 0x2D);
        }
        Assert.Equal(25 * 20, stream.Length);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    // GARAKUTA from test_x2_garakuta_work.py in address order.
    internal static void Record(BinaryWriter writer, GarakutaRobotMotion body, X2GarakutaWork work, byte flags)
    {
        writer.Write((byte)(body.Origin.X.RawValue >> 8));
        writer.Write((ushort)body.Origin.X.Floor());
        writer.Write((byte)(body.Origin.Y.RawValue >> 8));
        writer.Write((ushort)body.Origin.Y.Floor());
        writer.Write(work.Sprite.HasValue ? (byte)0x81 : (byte)0);
        writer.Write(work.Animation.Flags);
        writer.Write((byte)(flags | (body.Facing == Direction.RIGHT ? 64 : 0)));
        writer.Write(work.Animation.Remaining);
        writer.Write(work.Animation.ScriptAddress);
        writer.Write(work.Animation.FrameFlags);
        writer.Write((short)(body.Velocity.X.RawValue >> 8));
        writer.Write((short)-(body.Velocity.Y.RawValue >> 8));
        writer.Write(body.Gravity);
    }
}
