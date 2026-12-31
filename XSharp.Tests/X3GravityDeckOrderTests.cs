using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3GravityDeckOrderTests
{
    private sealed class Piece : Sprite
    {
        protected override byte? OriginalObjectQueue => 6;
        protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CatfishDeckUsesTheEnemyPassBetweenProjectilesAndPieces(bool limited)
    {
        using var stage = new PackagedStage(limited);
        stage.LoadX3(5, 0, levelTest: true);
        var deck = Assert.Single(stage.Game.Entities.OfType<X3GravityWellPlatform>());
        Assert.Equal((byte)6, deck.ReleasedQueue);
        Assert.Equal((byte)2, deck.OriginalObjectPriority);

        // The first pointer on $0800 wins an overlap and draws last.
        // A newly acquired low enemy slot must precede an older high one.
        var rotor = new EarthCommanderRotor { CameraEventSlotAddress = 0x1318 };
        var higher = new Crablaster { CameraEventSlotAddress = 0x0D58 };
        var piece = new Piece { CameraEventSlotAddress = 0x1818 };
        deck.CameraEventSlotAddress = 0x0D18;
        Assert.Equal(2, deck.GetSpawnPriority([piece, higher, rotor]));
        Assert.Equal(0, higher.GetSpawnPriority([deck]));
        Assert.Equal(-1, rotor.GetSpawnPriority([deck]));
        Assert.Equal(0, piece.GetSpawnPriority([deck]));

        deck.CameraEventSlotAddress = 0x0D98;
        Assert.Equal(1, deck.GetSpawnPriority([piece, higher, rotor]));
        Assert.Equal(-1, higher.GetSpawnPriority([deck]));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void GravityDeckKeepsTheSameQueueThroughRiseHoldAndReturn()
    {
        var deck = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        EncounterTerrain(PalettePackage("X3", 5), new Box(1024, 656, 128, 304));
        engine.Camera.SetOrigin(1080, 800, false);
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(deck));
        deck.Spawn();
        deck.NotifySpawn();
        deck.PostSpawn();
        StepGansekiCarrier(deck, 2);
        Assert.True(deck.Visible);
        Assert.Equal((byte)6, deck.ReleasedQueue);
        PrepareFacingSprite<X3GravityWellWeapon>(BaseEngine.GravityWellSheet, "Original", 31);
        var field = engine.Entities.Create<X3GravityWellWeapon>().Target;
        field.Alive = field.Charged = true;
        var control = (X3GravityWellControl)typeof(X3GravityWellWeapon).GetField("control",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(field)!;
        var input = new X3GravityWellControl.Input((1080, 864), 0, 952, 720, ReleaseMarker: true);
        control.Begin(input.Player, false, true, input);
        for (int i = 0; i < 100 && !field.FieldActive; i++) control.Step(input);
        Assert.True(field.FieldActive);
        deck.BindGravityWell(field);
        for (int t = 0; t < 538; t++)
        {
            if (t == 263) field.Alive = false;
            StepGansekiCarrier(deck);
            Assert.Equal((byte)6, deck.ReleasedQueue);
            Assert.Equal((byte)2, deck.OriginalObjectPriority);
            Assert.Equal(0x0D18, deck.CameraEventSlotAddress);
            if (t is 263 or 323) Assert.Equal(704, deck.Origin.Y.Floor());
        }
        Assert.Equal(895, deck.Origin.Y.Floor());
    }
}
