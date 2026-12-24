using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [X1RomFact]
    public void IntroRescueShotChecksEveryAttachedStunPieceAgainstTheOriginal()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var frames = XSharp.Tools.Enemies.SpriteExtractor.Frames(rom, 0x52).Frames;
        for (int pose = 0; pose < 3; pose++)
        {
            var parts = frames[55 + pose].Parts;
            var actual = IntroStunShot.ShockPieces(pose);
            Assert.Equal(parts.Count, actual.Length);
            for (int i = 0; i < actual.Length; i++)
            {
                var p = parts[i];
                Assert.Equal(new IntroStunShot.Piece(p.X, p.Y, p.Tile, p.Flags), actual[i]);
            }
        }
    }

    [Theory]
    [InlineData(7370, 7365)]
    [InlineData(7371, 7366)]
    [InlineData(7374, 7367)]
    public void IntroRescueShotRetainsTheContactComputedBeforeRecoil(int left, int point)
    {
        var armor = new IntroArmorCombat(new RoadAttackerArrival((left, 414))) { Phase = 26 };
        var rescue = new IntroRescueMotion(armor, (7330, 417), 7203, Vector.NULL_VECTOR);
        for (int tick = 0; tick < 244; ++tick)
            rescue.Advance(armor, _ => 0);
        Assert.True(rescue.HitThisUpdate);
        Assert.Equal(new Vector(7342, 420), rescue.Shot);
        rescue.Advance(armor, _ => 0);
        Assert.Equal(new Vector(point, 420), rescue.Shot);
    }

    [Fact]
    public void IntroRescueShotReservesAndReleasesTwoIndependentWeaponSlots()
    {
        PrepareEventSpawning();
        PrepareSupport();
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        Assert.True(slots.TryAllocate(5000, out _));
        slots.Release(5000, (0.75, 0));
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "rescue.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        static Vector Position(int[] r, int n) => new(r[n] / 256.0, r[n + 1] / 256.0);
        var first = rows[0];
        var armor = new IntroArmorCombat(new RoadAttackerArrival(Position(first, 4)))
        {
            Phase = 26, Horizontal = first[6], Upward = first[7], Image = 32, ImageTime = 6
        };
        var rescue = new IntroRescueMotion(armor, Position(first, 10), 7203, new Vector(.25, .9375));
        int clock = first[1], count = 0, visible = 0, launches = 0;
        IntroRescueShot? actor = null;
        foreach (var r in rows)
        {
            int frame = r[0];
            if (clock != r[1])
            {
                clock = r[1];
                rescue.Advance(armor, p => p.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0,
                    frame < 1674 ? 7459 : 7507);
                if (rescue.Fired)
                {
                    Assert.Null(actor);
                    actor = IntroRescueShot.Launch(rescue);
                    Assert.NotNull(actor);
                    Assert.True(actor.Spawning);
                    launches++;
                }
                else if (actor != null)
                {
                    if (actor.Spawning)
                    {
                        engine.spawnedEntities.Remove(actor);
                        FinishSpawn(actor);
                    }
                    if (rescue.ShotActive)
                        actor.Sync(rescue);
                    else
                    {
                        actor.Kill();
                        FinishRemoval(actor);
                        actor = null;
                    }
                }
            }

            Assert.Equal(frame is >= 1504 and <= 1574 or >= 1935 and <= 1979, actor != null);
            if (actor == null)
            {
                Assert.Equal(8, slots.FreeCount);
                continue;
            }
            count++;
            Assert.True(slots.TryGetOwnedSlot(actor.Index, out var owner));
            Assert.Equal(0x1228, owner.Address);
            Assert.Equal(Position(r, 19), actor.Origin);
            Assert.Equal(frame is >= 1505 and <= 1574 or >= 1936 and <= 1978, actor.Visible);
            if (!actor.Spawning)
            {
                Assert.Equal("Blast", actor.CurrentAnimation.Name);
                Assert.Equal(rescue.ShotState.Image, actor.CurrentAnimation.CurrentFrame);
            }
            if (actor.Visible)
                visible++;
            if (frame is 1504 or 1935)
                Assert.Equal((0, 0, 0, 0), rescue.ShotState);
            if (frame == 1547)
                Assert.Equal((8, 0, 6, 2), rescue.ShotState);
            if (frame is >= 1549 and <= 1565)
                Assert.Equal((8, 4, 0, 2), rescue.ShotState);
            if (frame == 1574)
                Assert.Equal((8, 6, 0, 1), rescue.ShotState);
            if (frame == 1979)
                Assert.Equal((8, 6, 6, 1), rescue.ShotState);
        }
        Assert.Equal((2, 116, 113), (launches, count, visible));
    }
}
