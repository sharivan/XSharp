using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

// Observe the draw queues after actor processing and before culling.
// The three fixed armor slots are part of X's render entry.
internal static class X3ActorSubmissions
{
    internal readonly record struct Actor(ushort Slot, Sprite Sprite);

    internal static IEnumerable<Actor> FrontToBack(BaseEngine game, Dictionary<Sprite, BaseEngine.MovieDraw> queues)
    {
        game.ObserveMovieDrawQueues(queues);
        var pools = game.Entities.OfType<SnesObjectPoolController>()
            .Where(p => p.BelongsToGame(OriginalGame.X3) && p.StartAddress is >= 0xB48 and < 0x1D18).ToArray();
        foreach (var (sprite, entry) in queues.OrderByDescending(pair => pair.Value.Order))
        {
            if (!sprite.Alive || !sprite.Visible || entry.Group != "actors") continue;
            if (sprite == game.Player)
            {
                Assert.Equal(sprite.ObjectPlane, entry.Layer);
                yield return new(0x09D8, sprite);
                continue;
            }
            foreach (var pool in pools)
            {
                if (!pool.Pool.TryGetOwnedSlot(sprite.Index, out var record)) continue;
                Assert.Equal(sprite.ObjectPlane, entry.Layer);
                yield return new(record.Address, sprite);
            }
        }
    }
}
