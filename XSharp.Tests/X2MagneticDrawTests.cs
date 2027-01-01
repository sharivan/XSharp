using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-33, 48, false)]
    [InlineData(-32, 48, true)]
    [InlineData(287, 48, true)]
    [InlineData(288, 48, false)]
    [InlineData(124, -17, false)]
    [InlineData(124, -16, true)]
    [InlineData(124, 239, true)]
    [InlineData(124, 240, false)]
    public void X2MagneticScrapMovesOutsideTheDrawWindowWithoutReleasingTheSlot(int x, int y, bool draw)
    {
        var piece = SmallMagneticPiece(x, y, lateSlot: true);
        var start = piece.Origin;
        TickRecoveryActor(piece);
        Assert.Equal(start.X, piece.Origin.X);
        Assert.Equal(start.Y.RawValue - 8 * 256, piece.Origin.Y.RawValue);
        Assert.False(piece.MarkedToRemove);
        Assert.Equal(draw, piece.Visible);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MagneticScrapWaitsUntilTheFirstMotionVisitToDraw(bool lateSlot)
    {
        var piece = SmallMagneticPiece(124, 48, lateSlot);
        Assert.False(piece.Visible);
        var start = piece.Origin;
        if (!lateSlot)
        {
            TickRecoveryActor(piece);
            Assert.Equal(start, piece.Origin);
            Assert.False(piece.Visible);
        }
        TickRecoveryActor(piece);
        Assert.True(piece.Visible);
        Assert.NotEqual(start, piece.Origin);
    }

    private MagneticScrap SmallMagneticPiece(int x, int y, bool lateSlot)
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<MagneticScrap>(MagneticScrap.Sheet, "Original", 3);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(MagneticField).AssemblyQualifiedName!] =
            new(typeof(MagneticField)) { Called = true };
        var owner = engine.Entities.Create<MagneticField>().Target;
        owner.FieldBounds = new Box(0, 0, 1024, 1024);
        owner.CameraEventSlotAddress = 0x1878;
        var camera = engine.Camera;
        camera.SetOrigin(512, 512, false);
        var origin = new Vector(camera.Left.Floor() + x + 0.25, camera.Top.Floor() + y + 0.75);
        var piece = engine.Entities.Create<MagneticScrap>().Target;
        piece.CameraEventSlotAddress = (ushort)(lateSlot ? 0x1898 : 0x1858);
        piece.Begin(owner, lateSlot ? MagneticDebris.Small : MagneticDebris.Large, origin, true);
        piece.Spawn();
        engine.CompleteGameplaySpawns();
        return piece;
    }
}
