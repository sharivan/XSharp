using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(4, 267, 21, -12, 1)]
    [InlineData(5, 265, 25, -10, -23)]
    [InlineData(5, 259, 25, -4, -12)]
    [InlineData(16, 238, 9, 17, -4)]
    public void RoadAttackerChassisRejectsTheLastColumnObjectOnly(int image, int x, int count, int dx, int dy)
    {
        using var sheet = new MemorySheet();
        XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, RoadAttacker.Data);
        var pieces = sheet.GetFrameSequence("Original")[image].X1Pieces;
        Assert.NotNull(pieces);
        Assert.Equal(count, pieces.Parts.Length);
        Assert.True(pieces.NeedsSplit(x, 256, false));
        Assert.False(pieces.NeedsSplit(128, 256, false));
        var edge = Assert.Single(pieces.Parts, part => part.X == dx && part.Y == dy);
        Assert.False(X1SpritePieces.Submitted(x + edge.X, 131 + edge.Y, 256, 224));
        Assert.True(X1SpritePieces.Submitted(x + edge.X - 1, 131 + edge.Y, 256, 224));
        Assert.Contains(pieces.Parts, part => X1SpritePieces.Submitted(x + part.X, 131 + part.Y, 256, 224));
    }

    [Fact]
    public void RoadAttackerChassisHidesWithShellAndContinuesAnimatingOffscreen()
    {
        var slots = PrepareStoppedRoadAttacker(out var ram);
        Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        var car = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());

        // The imported car at X=67.25 has a separate wheel sprite, upper
        // shell and retirement test. $82:80B4 accepts -32 but rejects -33.
        void Tick(int left, bool submitted, int shellImage)
        {
            engine.Camera.SetOrigin((128 + left, 112), false);
            foreach (var sprite in new Sprite[] { car, shell })
            {
                sprite.PreThink();
                sprite.DoFrame();
                sprite.PostThink();
                Assert.False(sprite.MarkedToRemove);
                Assert.Equal(submitted, sprite.Visible);
            }
            Assert.Equal(14, car.CurrentAnimation.CurrentFrame);
            Assert.Equal(shellImage, shell.CurrentAnimation.CurrentFrame);
            Assert.Equal(13, slots.Pool.FreeCount);
        }

        Tick(99, true, 2);
        Tick(100, false, 2);
        Tick(100, false, 3);
        Tick(99, true, 3);
    }
}
