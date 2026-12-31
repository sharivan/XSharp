using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1DRexControlTests
{
    // The companion CPU probe uses the ordinary slots $0E68, $0EA8
    // and the eight independent projectile slots, including reservations.
    private const int Lower = 0xE68, Head = 0xEA8, Shots = 0x1428;

    private static int[] Record(int visit, int slot, DRexMotion body)
    {
        static int[] Animation(DRexAnimation a)
        {
            ReadOnlySpan<int> first = [0xE5DF, 0xE5ED, 0xE604, 0xE612, 0xE620, 0xE628, 0xE630, 0xE63E, 0xE64C, 0xE651, 0xE656];
            int cursor = a.Remaining == 0 ? 0 : first[a.Sequence] + a.Cell * 3;
            return [cursor, a.Last ? 128 : 0, a.Remaining, a.Image];
        }

        int[] Main(DRexPhase phase, int action, int step) =>
            [visit, slot, 2 * (int)phase, action, step, body.PixelsX, body.X & 255,
                body.PixelsY, body.Y & 255, (ushort)body.Horizontal, (ushort)body.Upward];
        switch (body)
        {
            case DRexLower lower:
                int action = lower.Phase switch
                {
                    DRexPhase.Setup => 2 * lower.RisePass,
                    DRexPhase.Ending => lower.EndStep,
                    _ => 2 * (int)lower.Action
                };
                return [..Main(lower.Phase, action, lower.Step),
                    lower.Health, lower.Ticks, lower.IgnoreTerrain ? 64 : lower.Filling ? 128 : 0];
            case DRexHeadControl head:
                return [..Main(head.Phase, head.Phase == DRexPhase.Ending ? head.EndStep : 2 * (int)head.Action, head.Step),
                    head.Health, head.Ticks, head.IgnoreTerrain ? 64 : 0, head.ContactDamage,
                    head.Choices * 16, head.Volleys * 16, head.Attempts, ..Animation(head.Animation)];
            case DRexBlast shot:
                int descriptor = shot.Radius switch { 38 => 0xD5A7, 20 => 0xD5AB, 26 => 0xD5AF, _ => 0 };
                return [..Main(shot.Phase, 2 * (int)shot.Stage, shot.Entered ? 1 : 0),
                    shot.Secondary ? 1 : 0, shot.Lift, shot.Ticks, shot.Delay, descriptor, ..Animation(shot.Animation)];
            default:
                throw new InvalidDataException();
        }
    }

    private static IEnumerable<int[]> Sequence(int visits, bool defeat)
    {
        var tiles = X1KuwangerContactTests.RoomTiles(11);
        var rng = new RNG(0x1234);
        int Draw() => rng.NextValue();
        byte Surface(X1TerrainSample point) => (byte)tiles(point.X, point.Y);
        var lower = new DRexLower();
        lower.Place((4576, 640));
        DRexHeadControl? head = null;
        var shots = new DRexBlast?[8];
        // No player dispatch. The lower platform can still displace X
        // before the head reads his position in the same enemy pass.
        int playerX = lower.Left + 80, playerY = lower.Top + 176;
        void Emit(DRexMotion owner, bool secondary)
        {
            int i = Array.FindIndex(shots, shot => shot == null || shot.Phase == DRexPhase.Gone);
            if (i < 0) return;
            var shot = new DRexBlast();
            shot.Place(new Vector(owner.PixelsX, owner.PixelsY + (secondary ? 0 : 26)), secondary, shots[i]);
            shots[i] = shot;
        }

        for (int t = 0; t < visits; t++)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                if (shots[i] is not { Phase: not DRexPhase.Gone } shot) continue;
                shot.Advance(lower.Left, playerY, lower.CancelShots);
                if (shot.Emit) Emit(shot, true);
            }
            var previous = lower.Position;
            lower.Advance(head!, true, Draw, Surface);
            if (lower.Phase == DRexPhase.Active && !lower.CreateHead)
            {
                var push = DRexPlatformContact.Resolve(previous, lower.ContactPosition, playerX, playerY,
                    new(0, -1, 6, 14), false, false, true);
                playerX += push.X;
                playerY += push.Y;
            }
            if (lower.CreateHead)
            {
                head = new DRexHeadControl();
                head.Place(lower.Position);
            }
            else if (head != null)
            {
                head.Advance(lower, playerX, true, (t & 1) != 0, Draw);
                head.ResolveDamage(defeat && t == 246 ? 32 : 0);
                if (!defeat && t is >= 832 and <= 953)
                {
                    // $88:BD97 runs after the joint attack has created the first
                    // shot. Its odd passes use OBJ 6, never the white hit row.
                    bool pulse = t is >= 833 and <= 952;
                    var row = pulse && (t & 1) != 0 ? DRexColor.Charge : DRexColor.Normal;
                    Assert.Equal(row, head.Color);
                    Assert.Equal(pulse ? row : (DRexColor?)null, head.JawWrite);
                }
                if (head.Shoot) Emit(head, false);
            }
            if (lower.Phase != DRexPhase.Gone) yield return Record(t, Lower, lower);
            if (head != null && head.Phase != DRexPhase.Gone) yield return Record(t, Head, head);
            for (int i = 0; i < shots.Length; i++)
                if (shots[i] is { Phase: not DRexPhase.Gone } occupied)
                    yield return Record(t, Shots + i * 64, occupied);
        }
    }

    private static (string Body, string Projectiles) Fingerprints(int count, bool defeat)
    {
        using var body = new MemoryStream();
        using var ammo = new MemoryStream();
        using var parts = new BinaryWriter(body);
        using var shots = new BinaryWriter(ammo);
        foreach (int[] row in Sequence(count, defeat))
            foreach (int value in row)
                (row[1] < Shots ? parts : shots).Write(checked((ushort)value));
        return (Convert.ToHexString(SHA256.HashData(body.ToArray())), Convert.ToHexString(SHA256.HashData(ammo.ToArray())));
    }

    [Fact]
    public void LowerPlatformAndHeadShareTheMeetingButAdvanceTheirOwnClocks()
    {
        var result = Fingerprints(2000, false);
        Assert.Equal("01D20CAA3E1A19299C425B98FEA5F9A952B10AB92E076D7478AFC1B4484D8675", result.Body);
        Assert.Equal("7BFEC57E64771A66CD6D87901F64378461B7AA7013BF63ADD5D2320FA06836CF", result.Projectiles);
    }

    [Fact]
    public void DefeatDuringTheLandingRecoveryReleasesThePlatformBeforeTheFinalRequest()
    {
        var result = Fingerprints(799, true);
        Assert.Equal("EC77A7A976BDFDD08DB26B8DD4A6EECDB3064D3B4CFC714249C86C6DB965AB59", result.Body);
    }

    [Theory]
    [InlineData(-53, 0, 0, 0, 0)]
    [InlineData(-52, 0, 0, 0, 128)]
    [InlineData(-45, 0, 0, 0, 128)]
    [InlineData(-44, 0, 0, 0, 129)]
    [InlineData(-43, 0, -1, 0, 129)]
    [InlineData(0, 0, -6, 0, 129)]
    [InlineData(1, 0, 6, 0, 194)]
    [InlineData(43, 0, 1, 0, 194)]
    [InlineData(44, 0, 0, 0, 194)]
    [InlineData(45, 0, 0, 0, 192)]
    [InlineData(52, 0, 0, 0, 192)]
    [InlineData(53, 0, 0, 0, 0)]
    [InlineData(-15, -30, 0, 0, 0)]
    [InlineData(-15, -29, 3, -2, 132)]
    [InlineData(-15, -28, 3, -3, 132)]
    [InlineData(-15, -23, 3, -4, 132)]
    [InlineData(-15, -22, -6, 0, 129)]
    [InlineData(-15, 24, -6, 0, 129)]
    [InlineData(-15, 25, 0, 3, 136)]
    [InlineData(-15, 28, 0, 3, 136)]
    [InlineData(-15, 29, 0, 3, 8)]
    [InlineData(-15, 31, 0, 1, 8)]
    [InlineData(-15, 32, 0, 0, 0)]
    public void WiderWallProbeReadsThePushBeforeTransferringThePlatform(int dx, int dy, int x, int y, int flags)
    {
        var result = DRexPlatformContact.Resolve((4541.25, 665.5), (4544.125, 663), 4544 + dx, 663 + dy,
            new(0, -1, 6, 14), false, false, false);
        Assert.Equal((x, y, 0), (result.X, result.Y, result.Damage));
        Assert.Equal((flags & 15) switch
        {
            1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
        }, result.Sides.BlockingSides);
        Assert.Equal((flags & 192) switch
        {
            128 => Direction.RIGHT, 192 => Direction.LEFT, _ => Direction.NONE
        }, result.Sides.WallJumpSide);
        Assert.Equal((flags & 4) != 0, result.Sides.CarriesUp);
    }

    [Theory]
    [InlineData(24, true, false, false, 0)]
    [InlineData(25, true, false, false, 127)]
    [InlineData(31, true, false, false, 127)]
    [InlineData(32, true, false, false, 0)]
    [InlineData(32, false, true, false, 6)]
    [InlineData(32, false, true, true, 0)]
    public void GroundedCrushAndPriorPinMakeDistinctRequests(int y, bool grounded, bool pinned, bool guarded, int request)
    {
        var result = DRexPlatformContact.Resolve((4544, 663), (4544, 663), 4529, 663 + y,
            new(0, -1, 6, 14), grounded, pinned, guarded);
        Assert.Equal(request, result.Damage);
    }
}
