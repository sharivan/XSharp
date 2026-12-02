using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class BallDeVouxMotionTests
{
    private sealed class Rig(byte subtype = 0, ushort playerX = 200)
    {
        internal BallDeVouxMotion Body = new((100.5, 100.25), subtype, playerX);
        internal byte Contact;
        internal Func<Vector, byte> Tile = _ => 1;
        internal List<BallDeVouxTerrainQuery> Queries = [];
        internal void Step()
        {
            Body.Advance(q => { Queries.Add(q); return new(q.Moved, Contact, 1, 1, (Contact & 4) != 0 ? (byte) 0 : q.Airborne, q.Gravity); }, Tile);
        }

        internal void Ground()
        {
            Contact = 4;
            Step();
        }
        internal void Until(Func<bool> done)
        {
            for (int i = 0; i < 250 && !done(); i++)
                Step();
            Assert.True(done());
        }
    }
    [Theory]
    [InlineData(0, 200, Direction.LEFT, 2)]
    [InlineData(1, 200, Direction.RIGHT, 2)]
    [InlineData(1, 50, Direction.LEFT, 2)]
    [InlineData(128, 100, Direction.RIGHT, 6)]
    [InlineData(128, 50, Direction.LEFT, 6)]
    public void SubtypeSelectsFixedFacingPlayerFacingAndInitialBall(byte subtype, ushort playerX, Direction facing, int mode)
    {
        var b = new Rig(subtype, playerX).Body;
        Assert.Equal(facing, b.Facing);
        Assert.Equal(mode, b.Mode);
        Assert.Equal(mode == 6 ? 1 : 3, b.DamageSelector);
        Assert.Equal(mode == 6 ? 0x86CD52 : 0x86CD48, b.ColliderAddress);
    }
    [Fact]
    public void FallingUsesFortyEightSubpixelsAndPreservesTheLiteralClampInstruction()
    {
        var r = new Rig();
        r.Step();
        Assert.Equal(-48, r.Body.Upward);
        Assert.Equal(new Vector(100.5, 100.4375), r.Body.Origin);
        Assert.Equal(new X1TerrainCollider(-1, 0, 11, 9, 7), Assert.Single(r.Queries).Collider);
        for (int i = 0; i < 29; i++)
            r.Step();
        Assert.Equal(-1440, r.Body.Upward); // Source's apparent -1280 clamp is unreachable.
    }
    [Fact]
    public void FastLandingBouncesUpwardBeforeEnteringGroundDeceleration()
    {
        var r = new Rig();
        for (int i = 0; i < 14; i++)
            r.Step();
        r.Contact = 4;
        r.Step();
        Assert.Equal(512, r.Body.Upward);
        Assert.Equal(0, r.Body.Phase);
        Assert.Equal(2, r.Body.Mode);
    }
    [Fact]
    public void GroundDecelerationReachesZeroAfterSixtyFourStepsAndStartsUnfolding()
    {
        var r = new Rig();
        r.Ground();
        Assert.Equal(-384, r.Body.Horizontal);
        Assert.Equal(6, r.Body.Drag);
        for (int i = 0; i < 63; i++)
            r.Step();
        Assert.Equal(-6, r.Body.Horizontal);
        Assert.Equal(2, r.Body.Mode);
        r.Step();
        Assert.Equal(0, r.Body.Horizontal);
        Assert.Equal(4, r.Body.Mode);
        Assert.Equal(8, r.Body.Animation.Frame);
        Assert.Equal(3, r.Body.Animation.Remaining);
    }
    [Fact]
    public void UnfoldingContactPulsesOnlyWhenItsScriptEntersAnAttackFrame()
    {
        var r = new Rig();
        r.Ground();
        r.Until(() => r.Body.Mode == 4);
        r.Until(() => r.Body.RequestsAttackContact);
        Assert.Equal(13, r.Body.Animation.Frame);
        r.Step();
        Assert.False(r.Body.RequestsAttackContact);
        Assert.Equal(13, r.Body.Animation.Frame);
    }
    [Fact]
    public void UnfoldingUsesNativeDiscreteXAndUpwardOffsetsThenChangesColliderAndDamageRow()
    {
        var r = new Rig();
        r.Ground();
        r.Until(() => r.Body.Mode == 4);
        r.Until(() => r.Body.Animation.Frame == 21);
        Assert.Equal(768, r.Body.Horizontal);
        Assert.Equal(1280, r.Body.Upward);
        Vector position = r.Body.Origin;
        r.Step();
        Assert.Equal(position, r.Body.Origin);
        r.Until(() => r.Body.Mode == 6);
        Assert.Equal(1, r.Body.DamageSelector);
        Assert.Equal(0x86CD52, r.Body.ColliderAddress);
    }
    [Fact]
    public void BallTravelMovesAtFrameEntryAndPausesBetweenEntries()
    {
        var r = new Rig(128);
        r.Contact = 4;
        Vector start = r.Body.Origin;
        r.Step();
        Assert.Equal(start + (7, 0), r.Body.Origin);
        for (int i = 0; i < 10; i++)
            r.Step();
        Assert.Equal(start + (7, 0), r.Body.Origin);
        r.Step();
        Assert.Equal(start + (13, 0), r.Body.Origin);
        Assert.All(r.Queries, q => Assert.Equal(new X1TerrainCollider(-1, 16, 9, 25, 10), q.Collider));
    }
    [Fact]
    public void BallWithoutFloorReturnsToFallingWithItsOwnTransitionScript()
    {
        var r = new Rig(128);
        r.Step();
        Assert.Equal(2, r.Body.Mode);
        Assert.Equal(20, r.Body.Animation.Frame);
        Assert.Equal(255, r.Body.Airborne);
        Assert.Equal(48, r.Body.Gravity);
        Assert.Equal(3, r.Body.DamageSelector);
    }
    [Fact]
    public void BallAtEdgeUsesTurnScriptThenReversesFacing()
    {
        var r = new Rig(128);
        r.Contact = 4;
        r.Tile = p => p.Y.Floor() >= 150 ? (byte) 0 : (byte) 1;
        r.Step();
        Assert.Equal(2, r.Body.Phase);
        r.Step();
        Assert.Equal(4, r.Body.Phase);
        Assert.Equal(32, r.Body.Animation.Frame);
        r.Until(() => r.Body.Phase == 0);
        Assert.Equal(Direction.LEFT, r.Body.Facing);
    }
    [Fact]
    public void EmbeddedLandingRequestsSelfDestructionWithoutInventingAProjectile()
    {
        var r = new Rig();
        r.Tile = _ => 52;
        r.Ground();
        Assert.True(r.Body.SelfDestruct);
        var origin = r.Body.Origin;
        r.Step();
        Assert.Equal(origin, r.Body.Origin);
    }
    [Fact]
    public void SnapshotPreservesPendingFrameEventsAndContinuation()
    {
        var r = new Rig();
        r.Ground();
        r.Until(() => r.Body.Mode == 4 && r.Body.Animation.Frame == 21);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(r.Body);
        var expected = Observe();
        stream.Position = 0;
        r.Body = (BallDeVouxMotion) serializer.ReadObject();
        Assert.Equal(expected, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 80; i++)
            {
                r.Step();
                rows.Add($"{r.Body.Origin}:{r.Body.Mode}:{r.Body.Phase}:{r.Body.Animation.Frame}:{r.Body.RequestsAttackContact}");
            }
            return rows.ToArray();
        }
    }
}
