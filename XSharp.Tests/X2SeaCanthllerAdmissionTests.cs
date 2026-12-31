using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    [InlineData(false, true, true)]
    public void SeaProjectileSetupLeavesThePoseHiddenUntilItsNextOwnVisit(bool volley, bool limited, bool reused)
    {
        PrepareEventSpawning();
        Prepare(typeof(SeaCanthller));
        Floor();
        engine.UseOriginalObjectSlots = limited;
        var player = Target();
        player.NoClip = true;
        player.Origin = (200, 162);
        engine.Camera.LeftTop = (0, 0);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        CompleteSpawns();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        if (!dispatcher.Alive)
        {
            dispatcher.NotifySpawn();
            dispatcher.PostSpawn();
        }

        static Vector Speed(int x, int y) => (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        var velocity = volley ? Vector.NULL_VECTOR : Speed(123, -31);
        var origin = new Vector(120, 96);
        var fraction = reused ? Speed(223, 179) : Vector.NULL_VECTOR;
        var retained = reused ? Speed(166, -482) : Vector.NULL_VECTOR;
        var slots = (ContentObjectSlotPool)typeof(X2ActorDispatcher)
            .GetField("projectileSlots", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(dispatcher)!;
        if (reused)
        {
            Assert.True(slots.TryAllocate(9000, out var slot));
            Assert.Equal(0x1318, slot.Address);
            slots.WriteRetainedWord(9000, 0x1A, 166);
            slots.WriteRetainedWord(9000, 0x1C, 482);
            slots.Release(9000, fraction);
            origin += Speed(168, 61);
        }
        var owner = body.ActiveEncounter!;
        if (volley)
            owner.LaunchVolley(origin);
        else
            Assert.True(dispatcher.SpawnSeaCanthllerProjectile(owner, false, 0, origin, velocity));
        var shots = engine.Entities.OfType<SeaCanthllerProjectile>().OrderBy(shot => shot.ControllerPriority).ToArray();
        Assert.Equal(volley ? 3 : 1, shots.Length);
        Assert.All(shots, shot => Assert.True(shot.Spawning));
        // The launcher changed the integer position. The slot still has
        // both speeds from its previous occupant until the next dispatch.
        Assert.Equal(retained, shots[0].Velocity);
        Assert.All(shots.Skip(1), shot => Assert.Equal(Vector.NULL_VECTOR, shot.Velocity));
        var expected = new Vector(120, 96) + fraction;
        Assert.Equal(volley ? expected + (-10, -15) : expected, shots[0].Origin);

        static void Dispatch(SeaCanthllerProjectile shot)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }

        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        frame.SetValue(engine, engine.FrameCounter + 1);
        engine.CompleteGameplaySpawns();
        var starts = shots.Select(s => s.Origin).ToArray();
        if (volley)
            Assert.Equal(new[] { expected + (-10, -15), new Vector(116, 81), new Vector(123, 81) }, starts);
        else
            Assert.Equal(expected, starts[0]);

        for (int i = 0; i < shots.Length; i++)
        {
            var shot = shots[i];
            Dispatch(shot);
            Assert.Equal(starts[i], shot.Origin);
            Assert.Equal(volley && i == 0 ? retained : velocity, shot.Velocity);
            Assert.True(shot.Alive);
            Assert.False(shot.Visible);
            Assert.Equal(volley ? 29 : 16, shot.CurrentAnimation.CurrentFrame);
        }

        frame.SetValue(engine, engine.FrameCounter + 1);
        for (int i = 0; i < shots.Length; i++)
        {
            var shot = shots[i];
            Dispatch(shot);
            Assert.Equal(starts[i] + (volley ? Speed(0, -511) : Speed(115, -27)), shot.Origin);
            Assert.Equal(volley ? Speed(0, -511) : Speed(0, -27), shot.Velocity);
            Assert.True(shot.Visible);
        }

        if (limited)
        {
            var retired = shots[0];
            var lastVelocity = retired.Velocity;
            var lastOrigin = retired.Origin;
            retired.Kill();
            FinishRemoval(retired);
            Assert.True(slots.TryAllocate(9001, out var reusedSlot));
            Assert.Equal(0x1318, reusedSlot.Address);
            Assert.Equal(lastOrigin, reusedSlot.ApplyFractions(lastOrigin.RoundToFloor()));
            Assert.Equal(unchecked((ushort)(lastVelocity.X.RawValue >> 8)), slots.ReadRetainedWord(9001, 0x1A));
            Assert.Equal(unchecked((ushort)(-lastVelocity.Y.RawValue >> 8)), slots.ReadRetainedWord(9001, 0x1C));

            // Cancelling an allocated bubble before initialization must not
            // store the empty motion controller over the old speed words.
            slots.WriteRetainedWord(9001, 0x1A, unchecked((ushort) -111));
            slots.WriteRetainedWord(9001, 0x1C, unchecked((ushort) -452));
            slots.Release(9001, lastOrigin);
            Assert.True(dispatcher.SpawnSeaCanthllerProjectile(owner, false, 0, origin, velocity));
            var cancelled = engine.Entities.OfType<SeaCanthllerProjectile>().Single(s => s.Spawning);
            Assert.Equal(reusedSlot.ApplyFractions(origin), cancelled.Origin);
            Assert.Equal(Speed(-111, 452), cancelled.Velocity);
            cancelled.Kill();
            Assert.True(slots.TryAllocate(9002, out var again));
            Assert.Equal(reusedSlot, again);
            Assert.Equal(unchecked((ushort) -111), slots.ReadRetainedWord(9002, 0x1A));
            Assert.Equal(unchecked((ushort) -452), slots.ReadRetainedWord(9002, 0x1C));
        }
    }
}
