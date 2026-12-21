using System.Security.Cryptography;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Beetle = XSharp.Bosses.X3.GravityBeetleControl;
using Field = XSharp.Bosses.X3.GravityBeetleFieldControl;
using Terrain = XSharp.Bosses.X3.GravityBeetleTerrain;

namespace XSharp.Tests;

public sealed class X3GravityBeetleFieldControlTests
{
    private static readonly Beetle.Projectile Shot = new(Beetle.ShotKind.Field, (6816, 336), (0, -2), true);
    private static readonly Field.Input Room = new((6656, 256), PlayerHealth: 32, PlayerState: 8);
    private static readonly FixedSingle Pull = FixedSingle.FromSubpixels(-32);

    private static Terrain.Contact UnexpectedProbe(Vector _) =>
        throw new InvalidOperationException("Unexpected terrain probe.");

    private static Field Rising()
    {
        var field = new Field();
        field.Initialize(Shot, facingRight: true);
        Assert.Equal(default(Field.Result), field.Advance(Room, UnexpectedProbe));
        Assert.Equal(Field.Phase.Rising, field.State);
        Assert.False(field.Visible);
        Assert.True(field.Right);
        Assert.Equal(new Field.Contact(Shot.Origin, 12, 12, 8), field.Hitbox);
        return field;
    }

    private static Field Anchor()
    {
        var field = Rising();
        var result = field.Advance(Room, _ => new Terrain.Contact((6816, 300), 8));
        Assert.Equal(new Field.Result(SpawnEffect: true), result);
        Assert.True(field.Anchored);
        return field;
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the original field and player displacement routines.";
        }
    }

    [SourceFact]
    public void FieldDispatchMotionEffectHitboxesAndPullMatchTheSupportedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0xF9E3, rom.Number(0x80F91C, 2));
        Assert.Equal(0x08A5BE, rom.Number(0x80F9E4, 3));
        Assert.Equal(0x3FB42C, rom.Number(0x3F8000 + Field.Group * 3, 3));
        string Hash(int address, int count) => Convert.ToHexString(SHA256.HashData(rom.Read(address, count)));
        Assert.Equal("33AF61AE48628D45CB7A29C7438DEE3017A6A11AD7F6F94163B46301E1F88E0D", Hash(0x13F920, 89));
        Assert.Equal("34F9C7053185DEC0DEE898C61E76FCFC6156BF965ED68D538C432A5258AE7031", Hash(0x08A5BE, 73));
        Assert.Equal("34E250EA304F63C6A507B9C6A9E76DA32921BA808BE6F8CE64642B728B99EB09", Hash(0x08A64A, 32));
        Assert.Equal("CB2FF96F0FA04F7B9ACEF53259940591E2015246876EA13A29386FD5367E38DB", Hash(0x08A70B, 87));
        Assert.Equal("8BE50EE2A390CBEBCA3DA4F11C80EBE74591AEF47975B4BC4070F79818658208", Hash(0x08A7A1, 41));
        Assert.Equal("41CB93541DFA6D4148730C28F48CDA167B3B931126A42D0F34423FCB9678D860", Hash(0x04DBC6, 122));
        Assert.Equal("8FD6E2E580FCE95AA33B9160F99FF9AB6ADB4275370830F0227C2A27FF22F67B", Hash(0x06EF27, 41));
        Assert.Equal("88B5CCE315BCA6E9DED369924A7A18064BE494A7C432958D5877FAD092596878", Hash(0x3FB476, 50));
    }

    [SourceFact]
    public void RideArmorBoardingRequestsTheActionExcludedByBothCurrentAndGravityField()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        void Expect(int address, string hex)
        {
            byte[] expected = Convert.FromHexString(hex.Replace(" ", ""));
            Assert.Equal(expected, rom.Read(address, expected.Length).ToArray());
        }

        // Vehicle action zero tests contact with the player and requests a forced action.
        Assert.Equal(0x960E, rom.Number(0x039516, 2));
        Expect(0x03964A, "C2 10 A2 D8 09 22 5C CC 04");
        Expect(0x03967F, "20 49 A1");
        Expect(0x03A149, "A9 AC 8D 7B 0A");
        Expect(0x03A39E, "C2 20 A5 05 8D DD 09 A5 08 8D E0 09");

        // $09D8 + $A3 = $0A7B. Strip the request bit, dispatch and consume the pilot pose.
        Expect(0x048227, "A5 A3 29 7F 20 00 B9");
        Expect(0x04B900, "85 02 64 03 60");
        int action = rom.Number(0x03A14A) & rom.Number(0x04822A);
        Assert.Equal(0x2C, action);
        Expect(0x04823F, "A6 02 FC 4B 82");
        Assert.Equal(0xA009, rom.Number(0x04824B + action, 2));
        Expect(0x04A015, "A5 7B 20 F4 B8");

        Expect(0x04DB77, "20 23 DC F0 27");
        Expect(0x04DBE5, "20 23 DC F0 36");
        Expect(0x04DC2A, "AD DA 09");
        Expect(0x04DC3D, "C9 2C 60");
        Assert.False(Field.CanPull(Room with { PlayerState = action }));
    }

    [Fact]
    public void OnlyARealFieldAllocationCanCreateThePullSource()
    {
        var field = new Field();
        Assert.Throws<ArgumentException>(() => field.Initialize(Shot with { Allocated = false }));
        Assert.Throws<ArgumentException>(() => field.Initialize(Shot with { Kind = Beetle.ShotKind.Vertical }));
        Assert.False(field.Active);
        Assert.Equal(default(Field.Result), field.Advance(Room, UnexpectedProbe));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    public void AnyContactAnchorsAfterVerticalMotionAndPublishesTheCorrectedIntegerCenter(int flags)
    {
        var field = Rising();
        Assert.Equal((3, 12, 2), (field.Selector, field.Frame, field.Remaining));
        var rising = field.Advance(Room, position => new Terrain.Contact(position));
        Assert.Equal(default(Field.Result), rising);
        Assert.Equal(new Vector(6816, 334), field.Origin);
        Assert.True(field.Visible);
        Assert.False(field.Anchored);
        var anchored = field.Advance(Room, position =>
        {
            Assert.Equal(new Vector(6816, 332), position);
            return new Terrain.Contact((6815.25, 333.5), flags);
        });
        Assert.Equal(new Field.Result(SpawnEffect: true), anchored);
        Assert.Equal((1, 2), (field.Frame, field.Remaining));
        Assert.Equal(new Vector(6815.25, 333.5), field.Origin);
        Assert.Equal(new Vector(6815, 333), field.Center);
        Assert.Equal(new Field.Contact(field.Center, 64, 24, 8), field.Hitbox);
        Assert.Equal(new Field.Result(PullY: Pull, CheckPlayer: true), field.Advance(Room, UnexpectedProbe));
        Assert.Equal(new Vector(6815.25, 333.5), field.Origin);
        Assert.Equal(Shot.Velocity, field.Velocity);
    }

    [Fact]
    public void PullChangesTheSubpixelPositionBeforeInclusivePlayerContact()
    {
        var field = Anchor();
        var player = new Vector(6888, 341);
        Assert.False(field.Hitbox.Intersects(player, 8, 16));
        for (int i = 0; i < 8; i++)
        {
            var result = field.Advance(Room, UnexpectedProbe);
            Assert.Equal(Pull, result.PullY);
            player += (0, result.PullY);
            Assert.True(result.CheckPlayer);
            Assert.True(field.Hitbox.Intersects(player, 8, 16));
        }
        Assert.Equal(new Vector(6888, 340), player);
        Assert.False(field.Hitbox.Intersects(player + (1, 0), 8, 16));
    }

    [Fact]
    public void NativeActionFilterExcludesOnlyTheFiveReviewedActions()
    {
        var field = Anchor();
        int[] excluded = [0x10, 0x12, 0x2C, 0x4A, 0x4C];
        for (int state = 0; state < 256; state++)
        {
            var result = field.Advance(Room with { PlayerState = state }, UnexpectedProbe);
            Assert.Equal(excluded.Contains(state) ? default(FixedSingle) : Pull, result.PullY);
            Assert.True(result.CheckPlayer);
            Assert.False(result.SpawnEffect);
        }
    }

    [Theory]
    [InlineData(0, false, false, false)]
    [InlineData(0x80, false, false, false)]
    [InlineData(0x81, false, false, true)]
    [InlineData(1, false, false, true)]
    [InlineData(32, true, false, false)]
    [InlineData(32, false, true, false)]
    [InlineData(32, true, true, false)]
    public void PullGatesLeaveThePlayerContactPassIndependent(int hp, bool floor, bool ceiling, bool pulled)
    {
        var field = Anchor();
        var result = field.Advance(Room with { PlayerHealth = hp, Grounded = floor, Ceiling = ceiling }, UnexpectedProbe);
        Assert.Equal(pulled ? Pull : default, result.PullY);
        Assert.True(result.CheckPlayer);
    }

    [Fact]
    public void VisibilityLagsContactByOneUpdateAndNeverGatesTheGlobalPull()
    {
        var field = Anchor();
        var first = field.Advance(Room with { Camera = (6849, 256) }, UnexpectedProbe);
        Assert.Equal(new Field.Result(Pull, true), first);
        Assert.False(field.Visible);
        var second = field.Advance(Room with { Camera = (6848, 256) }, UnexpectedProbe);
        Assert.Equal(new Field.Result(Pull, false), second);
        Assert.True(field.Visible);
        Assert.True(field.Advance(Room, UnexpectedProbe).CheckPlayer);
    }

    [Fact]
    public void AnchoredSnapshotKeepsTheLoopAndDoesNotRetryTheEffectOrExpire()
    {
        var field = Anchor();
        int[] images = [12, 1, 13, 6, 12, 11, 13, 5, 12, 2, 13, 7, 12, 9, 13, 6];
        var copy = BossSnapshot.Restore(field);
        for (int update = 2; update <= 640; update++)
        {
            var expected = new Field.Result(Pull, true);
            Assert.Equal(expected, field.Advance(Room, UnexpectedProbe));
            Assert.Equal(expected, copy.Advance(Room, UnexpectedProbe));
            Assert.Equal((images[update / 2 % 16], 2 - update % 2), (copy.Frame, copy.Remaining));
            Assert.Equal((field.Frame, field.Remaining, field.Center), (copy.Frame, copy.Remaining, copy.Center));
        }
        Assert.True(copy.Active);
        Assert.True(copy.Anchored);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OwnerDefeatCancelsMotionPullAndContactAndRetiresOnTheNextDispatch(bool anchored)
    {
        var field = anchored ? Anchor() : Rising();
        var input = Room with { OwnerDefeated = true };
        Assert.Equal(new Field.Result(Cue: 0x72), field.Advance(input, UnexpectedProbe));
        Assert.Equal(Field.Phase.Retiring, field.State);
        Assert.True(field.Active);
        var restored = BossSnapshot.Restore(field);
        Assert.Equal(default(Field.Result), restored.Advance(input, UnexpectedProbe));
        Assert.False(restored.Active);
        Assert.False(restored.Visible);
        Assert.Equal(default(Field.Result), restored.Advance(input, UnexpectedProbe));
    }
}
