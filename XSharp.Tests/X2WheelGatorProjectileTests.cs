using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Parity;
using XSharp.Tools.Enemies;
using Xunit;
using Kind = XSharp.Bosses.X2.WheelGatorControl.ChildKind;
using Phase = XSharp.Bosses.X2.WheelGatorProjectile.Phase;

namespace XSharp.Tests;

public sealed class X2WheelGatorProjectileTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void UsaSourceCoversAllRolesAndSwallowedColumns()
    {
        var image = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        string Digest(int start, int size) => Convert.ToHexString(SHA256.HashData(image.Read(start, size)));
        Assert.Equal("15D70361B2A38DE2F3A1C96F3613CEF2BD2D3B37616872F5132F182C2D126FFB", Digest(0x03E2C2, 0x4A6));
        Assert.Equal("CEFB2E2E083EA80650C9325902BAAA8D23E7F45E973299F32BAF0681821B3C44", Digest(0x06E131, 0x34));
        Assert.Equal("632F65F24C177B652D30EED48F56C262389E27E7517B7DA80D51AFDAFFF7AFBE", Digest(0x03C043, 0x60));
        Assert.Equal("95CD08977FAEE7F9F78DFFB52F6C04DD58FB3F8C16F6BC8E4B7B1F56A2BCA0A7", Digest(0x01F068, 0xD0));
        var selectors = image.Read(0x06E145, 30);
        for (byte column = 0; column < selectors.Length; column++)
            Assert.Equal(selectors[column], WheelGatorProjectile.SpitScript(column));
        Assert.Equal(new byte[] { 0x62, 0x61, 18, 0 }, image.Read(0x06ED74, 4).ToArray());
    }

    private static CollisionData Room(int x, int y) =>
        x < 16 || x >= 240 || y < 16 ? (CollisionData)0x3B : CollisionData.NONE;

    private static void Tick(WheelGatorProjectile shot, int count = 1)
    {
        for (int i = 0; i < count; i++)
            shot.Advance(0, 0, 83, _ => 0, Room);
    }

    [Fact]
    public void SplashWaitsForGraphicsAndReleasesAtTheTerminalMarker()
    {
        var shot = new WheelGatorProjectile(new(Kind.Splash, 100, 184, true));
        shot.Advance(0, 0, 83, _ => 0, Room, true);
        Assert.False(shot.HoldsDrill);
        Tick(shot, 21);
        Assert.True(shot.HoldsDrill);
        Assert.Equal((21, 0, 2), (shot.Age, shot.Damage, shot.Script));
        Tick(shot);
        Assert.False(shot.Active);
        Assert.False(shot.HoldsDrill);
    }

    [Theory]
    [InlineData(Kind.FirstWheel)]
    [InlineData(Kind.SecondWheel)]
    public void WheelWaitsAtTheWallThenClimbsWithoutMovingSideways(Kind kind)
    {
        var shot = new WheelGatorProjectile(new(kind, 232, 120, true));
        Tick(shot);
        Assert.Equal(Phase.Load, shot.State);
        Assert.True(shot.HoldsDrill);
        Assert.False(shot.Visible);
        Tick(shot);
        Assert.Equal(Phase.WallWait, shot.State);
        Assert.Equal((0x4D, 95, 20, 640, 1216), ((int)shot.Cue, shot.Timer, shot.Pause, shot.Horizontal, shot.Upward));
        Assert.Equal((232 << 8) + 128, shot.X256);
        Tick(shot, 19);
        Assert.Equal(1, shot.Pause);
        Tick(shot);
        Assert.Equal((Phase.Climb, -640, 832), (shot.State, shot.Horizontal, shot.Upward));
        Tick(shot);
        Assert.Equal((232 << 8) + 128, shot.X256);
        for (int i = 0; i < 60 && shot.State == Phase.Climb; i++) Tick(shot);
        Assert.Equal((Phase.Drop, 23, 0), (shot.State, shot.Y, shot.Upward));
        int age = shot.Age;
        Tick(shot);
        Assert.Equal((230, -64, age), (shot.X, shot.Upward, shot.Age));
        Tick(shot, 60);
        Assert.False(shot.HoldsDrill);
    }

    [Fact]
    public void LureUsesThePlayersColumnAndWaitsElevenTicksAtTheCeiling()
    {
        var shot = new WheelGatorProjectile(new(Kind.Lure, 100, 100, false));
        Tick(shot);
        Assert.Equal((88, 192 * 256 - 832, 95, 15, 2), (shot.X, shot.Y256, shot.Timer, shot.Pause, shot.Damage));
        Tick(shot, 52);
        Assert.Equal((Phase.CeilingWait, 23, 832, 0), (shot.State, shot.Y, shot.Horizontal, shot.Upward));
        var restored = BossSnapshot.Restore(shot);
        foreach (var actor in new[] { shot, restored })
        {
            Tick(actor, 10);
            Assert.Equal(Phase.CeilingWait, actor.State);
            Tick(actor);
            Assert.Equal((Phase.Cross, 88, 32), (actor.State, actor.X, actor.Timer));
            Tick(actor, 32);
            Assert.Equal((Phase.Fall, 192, 0), (actor.State, actor.X, actor.Upward));
            Tick(actor);
            Assert.Equal(-64, actor.Upward);
            Tick(actor, 60);
            Assert.False(actor.Active);
        }
    }

    [Fact]
    public void SurfKeepsItsFractionThroughWallCeilingAndRetirement()
    {
        static CollisionData Contact(int x, int y)
        {
            Assert.InRange(x, 3840, 4095);
            Assert.InRange(y, 1280, 1503);
            if (x < 3856 && y is >= 1360 and < 1408) return CollisionData.DOOR;
            return x is < 3856 or >= 4080 || y < 1296 ? CollisionData.SOLID : CollisionData.NONE;
        }

        var shot = new WheelGatorProjectile(new(Kind.Submerged, 4024, 1745, false));
        var wave = new WheelGatorControl.Arena();
        for (int t = 203; t < 787; t++) wave.Advance(t == 541);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int t = 787; t <= 980; t++)
        {
            shot.Advance(3840, 1280, 3867, wave.Sample, Contact);
            wave.Advance();
            if (t == 788) Assert.Equal((1029312, 377984, 832), (shot.X256, shot.Y256, shot.Upward));
            if (t == 837) Assert.Equal((Phase.Rise, 376128), (shot.State, shot.Y256));
            if (t == 889) Assert.Equal((Phase.CeilingWait, 333632), (shot.State, shot.Y256));
            if (t == 933) Assert.Equal((Phase.Fall, 1016512), (shot.State, shot.X256));
            if (t == 979) Assert.Equal((false, 64, 128), (shot.Active, shot.X256 & 255, shot.Y256 & 255));

            // test_x2_gator_surf.snap records every field, including the now inactive slot.
            writer.Write(t);
            writer.Write(shot.State switch
            {
                Phase.Surf => 4, Phase.Rise => 6, Phase.CeilingWait => 8, Phase.Cross => 10,
                Phase.Fall => 12, Phase.Removed => 0, _ => throw new InvalidOperationException()
            });
            writer.Write(shot.X256);
            writer.Write(shot.Y256);
            writer.Write(shot.Horizontal);
            writer.Write(shot.Upward);
            writer.Write(shot.Timer);
            writer.Write(shot.Pause & 255);
            writer.Write(shot.HoldsDrill ? 1 : 0);
        }
        Assert.Equal("CA2770EA58DE469225C3A445C72057D6A46BA62416BABF284A87DAFE50FAE25F",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(4024, 1745, false)]
    [InlineData(3775, 1472, false)]
    [InlineData(3776, 1472, true)]
    [InlineData(4159, 1216, true)]
    [InlineData(4160, 1216, false)]
    [InlineData(4000, 1215, false)]
    [InlineData(4000, 1567, true)]
    [InlineData(4000, 1568, false)]
    public void PendingLureChecksTheOriginalRequestBeforeWaiting(int x, int y, bool inside)
    {
        var shot = new WheelGatorProjectile(new(Kind.Lure, x, y, false));
        shot.Advance(3840, 1280, 3862, _ => 0, Room, loading: true);
        Assert.Equal((inside, inside, x, y, false, 0), (shot.Active, shot.HoldsDrill, shot.X, shot.Y, shot.Visible, (int)shot.Cue));
        shot.Advance(3840, 1280, 3862, _ => 0, Room);
        if (inside)
            Assert.Equal((Phase.Rise, 3864, 1472 * 256 - 832), (shot.State, shot.X, shot.Y256));
        else
            Assert.Equal((Phase.Removed, 0, false), (shot.State, (int)shot.Cue, shot.HoldsDrill));
    }

    [Theory]
    [InlineData(20, 32, 832)]
    [InlineData(240, 224, -832)]
    public void SubmergedChildTracksTheMovingSurfaceUntilAHorizontalWall(int initial, int x, int speed)
    {
        var shot = new WheelGatorProjectile(new(Kind.Submerged, initial, 490, false));
        Tick(shot);
        Assert.Equal((Phase.Surf, x, 192, speed, 832), (shot.State, shot.X, shot.Y, shot.Horizontal, shot.Upward));
        Assert.Equal(192, shot.Y256 & 255);
        shot.Advance(0, 0, 83, _ => 252, Room);
        Assert.Equal((188, 128), (shot.Y, shot.Y256 & 255));
        for (int i = 0; i < 80 && shot.State == Phase.Surf; i++) Tick(shot);
        Assert.Equal((Phase.Rise, 0, 832, 96, 16), (shot.State, shot.Horizontal, shot.Upward, shot.Timer, shot.Pause));
    }

    [Theory]
    [InlineData(Kind.SpitA, true, 13, 15, 0)]
    [InlineData(Kind.SpitB, false, 9, 13, 640)]
    public void SpitMovesImmediatelyAndNeverHoldsTheDrill(Kind kind, bool right, byte column, int script, int upward)
    {
        var shot = new WheelGatorProjectile(new(kind, 128, 128, right), column);
        Tick(shot);
        Assert.Equal((right ? 132 : 124, (128 << 8) - upward, script, 2), (shot.X, shot.Y256, shot.Script, shot.Damage));
        Assert.False(shot.HoldsDrill);
        Tick(shot, 27);
        Assert.False(shot.Active);
        Assert.Equal(0x23, shot.Cue);
        Assert.Equal(0, shot.Damage);
    }

    [Fact]
    public void RejectedDebrisConsumesNoDrawsAndAcceptedSlotsAlternateVisibility()
    {
        var pool = new ContentObjectSlotPool(0x1818, 32, 40, true);
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(i, out _));
        var draws = new Queue<ushort>([0xFFFF, 0x0400, 0xFFFF, 0x0400]);
        WheelGatorProjectile? Spawn(int id) => pool.TryAllocate(id, out var slot)
            ? WheelGatorProjectile.Chip(128, 96, true, (slot.Address - 0x1818) / 32, draws.Dequeue) : null;
        Assert.Null(Spawn(40));
        Assert.Equal(4, draws.Count);
        for (int i = 0; i < 2; i++)
        {
            pool.Release(i, (128, 96));
            var chip = Spawn(40 + i)!;
            Assert.Equal((163, -1023, 0, 18), (chip.X, chip.Horizontal, chip.Upward, chip.Script));
            Tick(chip);
            Assert.False(chip.Visible);
            Tick(chip);
            Assert.Equal((i == 0, -64, 0), (chip.Visible, chip.Upward, chip.Damage));
            Tick(chip);
            Assert.Equal(i == 1, chip.Visible);
        }
        Assert.Empty(draws);
    }
}
