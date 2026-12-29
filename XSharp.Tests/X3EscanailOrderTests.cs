using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void EscanailHeadStaysBehindTheRiderOnEitherWall(bool reversed, bool slots)
    {
        PrepareEventSpawning();
        if (slots) EnableX3ProjectileSlots(1);
        var definition = Prepare(typeof(Escanail));
        var piece = typeof(EscanailShellPiece);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[piece.AssemblyQualifiedName!] = new(piece) { Called = true };
        Floor();
        var player = Target();
        Get<List<Sprite>[]>("sprites")[0].Add(player);
        player.Origin = (48, 72);
        var body = (Escanail)ContentEnemyRegistration.Create(engine, definition,
            (ushort)(reversed ? 0x40 : 0), (128, 100));
        if (!body.Spawning) body.Spawn();
        engine.CompleteGameplaySpawns();
        body.KillOnOffscreen = false;
        StepEscanail(body, 2);
        body.Hurt(body, 8);
        StepEscanail(body, 1);
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        for (int tick = 0; tick < 24; tick++)
        {
            player.Origin = body.Hitbox.Center + (0, -16);
            StepEscanail(body, 1);
            engine.ObserveMovieDrawQueues(drawn);
            Assert.True(body.Visible, $"Head hidden on ride visit {tick}");
            Assert.Equal(drawn[player].Layer, drawn[body].Layer);
            Assert.True(drawn[body].Order < drawn[player].Order,
                $"Head {drawn[body].Order}, player {drawn[player].Order} on ride visit {tick}");
            Assert.Equal((byte)6, body.ReleasedQueue);
            Assert.Equal((byte)2, body.OriginalObjectPriority);
        }
    }
}
