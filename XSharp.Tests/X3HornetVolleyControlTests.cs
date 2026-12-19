using System.Security.Cryptography;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.BlastHornetControl;
using Volley = XSharp.Bosses.X3.HornetVolleyControl;
using Phase = XSharp.Bosses.X3.HornetVolleyControl.Phase;

namespace XSharp.Tests;

public sealed class X3HornetVolleyControlTests
{
    private static readonly Volley.Input Room = new((109, 104), false, (0, 0));
    private static readonly Body.ShotBatch Batch = new(Body.ShotKind.Volley, (100.25, 100.5), 5, 5, 8);

    private static Volley.Terrain Air(Vector position) => new(position);
    private static Volley.Terrain UnexpectedTerrain(Vector _) => throw new InvalidOperationException("Unexpected probe.");
    private static bool UnexpectedOverlap(Volley.Contact _) => throw new InvalidOperationException("Unexpected overlap.");

    private static Volley Launch(int first = 8, int index = 0)
    {
        var shot = new Volley();
        shot.Initialize(Batch with { FirstArgument = first }, index, facingRight: false);
        shot.Advance(Room, UnexpectedTerrain, UnexpectedOverlap);
        return shot;
    }

    private static Volley.Result Tick(Volley shot, Volley.Input? input = null) =>
        shot.Advance(input ?? Room, UnexpectedTerrain, UnexpectedOverlap);

    private static void Run(Volley shot, int count)
    {
        for (int i = 0; i < count; i++)
            Assert.Equal(default(Volley.Result), Tick(shot));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the reviewed volley source.";
        }
    }

    [SourceFact]
    public void DispatchMarkersReceiverAndAllReachableLaunchVectorsMatchTheSuppliedSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        string Hash(int address, int count) => Convert.ToHexString(SHA256.HashData(rom.Read(address, count)));
        Assert.Equal("3D8F2768288363E70E8024FDE4AAB0BDAD35DD074EFB81F2A064815D8BE68905", Hash(0x39A003, 32));
        Assert.Equal("71CC5BC5DB27D42D693F59AD948C6EF4FC48A87C0E8FA7DD3247017C71BE1A66", Hash(0x39A1DA, 54));
        Assert.Equal("55B003AEE55534637A6B18262D36B9A24F324B69F86D41169AFB790E5FD4DD24", Hash(0x08A1A4, 327));
        Assert.Equal("1D6FC2A478CEA2BFF7062F6AACB30E96EAAEC520070A75114FDC4F367B976443", Hash(0x08A4F1, 54));
        Assert.Equal("678BB77070C773C73E542A8E10AE0B32FE523CD69A8476E0B7F143EEBBA0C1B8", Hash(0x06EE89, 20));
        Assert.Equal(0x3FB1CD, rom.Number(0x3F8000 + Volley.Group * 3, 3));
        Assert.Equal("93B46C9A0E49A5E1A45BFAC42057E24A9CE82A29FB4FA5487E284CD4B876A92E", Hash(0x3FB20D, 123));
        for (int arg = 0; arg < 36; arg++)
        {
            var shot = Launch(System.Math.Min(31, arg), System.Math.Max(0, arg - 31));
            int dx = unchecked((short)rom.Number(0x06E10E + 4 * arg, 2));
            int up = unchecked((short)rom.Number(0x06E110 + 4 * arg, 2));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(2 * dx), FixedSingle.FromSubpixels(-2 * up)), shot.Velocity);
        }
        int row = 0x06E4A5 + rom.Number(0x06E4A5 + 2 * Launch().Receiver, 2);
        Assert.Equal(0x06E583, row);
        for (int i = 0; i < 38; i++)
            Assert.Equal(rom.Number(row + i), Volley.ResponseFor(i));
    }

    [Fact]
    public void OnlySuccessfulVolleyAllocationsAreAdmitted()
    {
        var shot = new Volley();
        Assert.Throws<ArgumentException>(() => shot.Initialize(Batch with { Kind = Body.ShotKind.Tracker }, 0, true));
        Assert.Throws<ArgumentException>(() => shot.Initialize(Batch with { FirstArgument = 32 }, 0, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => shot.Initialize(Batch with { Count = 2 }, 2, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => shot.Initialize(Batch, -1, true));
        Assert.False(shot.Active);
    }

    [Theory]
    [InlineData(0, -186, -744)]
    [InlineData(1, 0, -1024)]
    [InlineData(2, 248, -992)]
    [InlineData(3, 456, -914)]
    [InlineData(4, 614, -818)]
    public void DirectionDoesNotWrapAfterTheFirstArgument(int index, int dx, int dy)
    {
        var shot = Launch(31, index);
        Assert.Equal(31 + index, shot.Argument);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)), shot.Velocity);
        Assert.Equal(Batch.Origin, shot.Origin);
        Assert.Equal((4, 6, 6), (shot.Selector, shot.Frame, shot.Health));
        Assert.False(shot.Visible);
        shot.Advance(Room, Air, _ => false, touch: _ => throw new InvalidOperationException());
        Assert.Equal(Batch.Origin + shot.Velocity, shot.Origin);
        Assert.Equal(7, shot.Frame);
    }

    [Fact]
    public void TerrainWinsOverPlayerResetsTheScriptAndReenablesColumnTwelve()
    {
        var shot = Launch();
        shot.Advance(Room, Air, _ => false);
        Assert.True(shot.SkipColumn12);
        shot.Advance(Room, p =>
        {
            Assert.Equal(new Vector(106.25, 100.5), p);
            return new Volley.Terrain((105.25, 100.5), true);
        }, UnexpectedOverlap);
        Assert.Equal(Phase.TerrainAttached, shot.State);
        Assert.Equal((180, 7), (shot.Timer, shot.Frame));
        Assert.False(shot.SkipColumn12);
        Assert.Equal(new Volley.Contact((105, 100), 6, 6, 2), shot.Hitbox);
        Run(shot, 179);
        Assert.Equal(1, shot.Timer);
        Assert.Equal(new Vector(105.25, 100.5), shot.Origin);
        Tick(shot);
        Assert.Equal(Phase.Warning, shot.State);
        Assert.Equal((0, 5, 15), (shot.Timer, shot.Selector, shot.Frame));
        Assert.Equal(new Volley.Contact((105, 100), 16, 16, 2), shot.Hitbox);
    }

    [Fact]
    public void AttachmentIgnoresDamageEligibilityAndMirrorsOnlyTheIntegerOffsetOnTurns()
    {
        var shot = Launch();
        shot.Advance(Room, Air, box => box.Intersects((115, 112), 6, 6),
            touch: _ => throw new InvalidOperationException());
        Assert.Equal(Phase.PlayerAttached, shot.State);
        Assert.True(shot.SkipColumn12);
        Assert.False(shot.Hitbox.Intersects((116, 112), 6, 6));
        var moved = Room with { Player = (130.75, 125.25) };
        Tick(shot, moved);
        Assert.Equal(new Vector(124.25, 121.5), shot.Origin);
        foreach (var current in new[] { shot, BossSnapshot.Restore(shot) })
        {
            Tick(current, moved with { PlayerRight = true });
            Assert.True(current.Right);
            Assert.Equal(new Vector(136.25, 121.5), current.Origin);
            Tick(current, moved with { PlayerRight = true });
            Assert.True(current.Right);
            Tick(current, moved);
            Assert.False(current.Right);
            Assert.Equal(new Vector(124.25, 121.5), current.Origin);
            Assert.Equal(176, current.Timer);
        }
    }

    [Fact]
    public void DetonationConsumesTheTwoTerminalMarkersBeforeTheirHoldsExpire()
    {
        var shot = Launch();
        shot.Advance(Room, Air, _ => true);
        Run(shot, 179);
        Tick(shot, Room with { Player = (120, 120) });
        var detached = shot.Origin;
        Assert.Equal(new Vector(114.25, 116.5), detached);
        Run(shot, 10);
        Assert.True(shot.EndMarker);
        Assert.Equal((2, 2), (shot.Remaining, shot.Damage));
        foreach (var current in new[] { shot, BossSnapshot.Restore(shot) })
        {
            int damage = 0;
            current.Advance(Room, UnexpectedTerrain, UnexpectedOverlap, touch: box => damage = box.Damage);
            Assert.Equal(4, damage);
            Assert.Equal((6, 17), (current.Selector, current.Frame));
            Run(current, 33);
            Assert.Equal(detached, current.Origin);
            Assert.True(current.EndMarker);
            Assert.Equal((24, 2), (current.Frame, current.Remaining));
            var end = current.Advance(Room, UnexpectedTerrain, UnexpectedOverlap,
                touch: _ => throw new InvalidOperationException());
            Assert.Equal(new Volley.Result(DecrementVolley: true), end);
            Assert.Equal(Phase.Retiring, current.State);
            Assert.Equal(0, current.Health);
            Assert.Equal(default(Volley.Result), Tick(current));
            Assert.False(current.Active);
            Assert.Equal(default(Volley.Result), Tick(current));
        }
    }

    [Fact]
    public void PreviousCameraLatchGatesTouchBeforeWeaponDamageWithoutCulling()
    {
        var shot = Launch();
        shot.Advance(Room, p => new Volley.Terrain(p, true), UnexpectedOverlap);
        Assert.True(shot.Visible);
        int touched = 0;
        var first = shot.Advance(Room with { Camera = (136, 0) }, UnexpectedTerrain, UnexpectedOverlap,
            _ => touched++, _ => { Assert.Equal(1, touched); return Volley.DamageFor(0); });
        Assert.Equal(0x20, first.DamageCue);
        Assert.Equal(3, shot.Health);
        Assert.False(shot.Visible);
        shot.Advance(Room with { Camera = (135, 0) }, UnexpectedTerrain, UnexpectedOverlap,
            _ => throw new InvalidOperationException(), _ => throw new InvalidOperationException());
        Assert.True(shot.Visible);
        var lethal = shot.Advance(Room, UnexpectedTerrain, UnexpectedOverlap,
            _ => touched++, _ => { Assert.Equal(2, touched); return Volley.DamageFor(0); });
        Assert.Equal(new Volley.Result(true, true, 0x23), lethal);
        Assert.Equal(Phase.Retiring, shot.State);
        Assert.Equal(default(Volley.Result), Tick(shot, Room with { OwnerDefeated = true }));
        Assert.False(shot.Active);
    }

    [Theory]
    [InlineData(0x08, 0x82)]
    [InlineData(0x0C, 2)]
    [InlineData(0x15, 4)]
    public void SpecialColumnsStayOutOfOrdinaryDamage(int column, int response)
    {
        Assert.Equal(response, Volley.ResponseFor(column));
        Assert.Equal(0, Volley.DamageFor(column));
    }

    [Fact]
    public void OwnerDefeatBypassesOrdinaryRetirementAndDoesNotRepeatCleanup()
    {
        var shot = Launch();
        var result = Tick(shot, Room with { OwnerDefeated = true });
        Assert.Equal(new Volley.Result(SpawnCleanupEffect: true, Cue: 0x23), result);
        Assert.False(shot.Active);
        Assert.Equal(default(Volley.Result), Tick(shot));
    }
}
