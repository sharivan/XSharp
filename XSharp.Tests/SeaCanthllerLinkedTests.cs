using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(512)]
    public void SeaCanthllerCameraSpawnReusesTheBodyReservationAndForcesAllPartsRight(int playerX)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(SeaCanthller));
        var player = Target();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort) SeaCanthller.Data.Art.EventId,
            engine, 0, (100, 100), out var placed));
        var body = Assert.IsType<SeaCanthller>(placed);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();

        // $07:D778 and $03:90DC set bit 6 independently of X. This applies
        // to the contacts as well as to the part poses.
        player.Origin = body.Origin + (playerX - 256, 0);
        body.ActiveEncounter!.Advance(player.Origin.X.Floor(), false);
        CompleteSpawns();
        var parts = engine.Entities.OfType<SeaCanthllerPart>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(8, parts.Length);
        Assert.All(parts, part =>
        {
            Assert.Equal(Direction.RIGHT, part.Direction);
            Assert.True(part.CurrentAnimation.Mirrored);
        });
        Assert.Equal(32, (parts.Single(p => p.Part == 4).Hitbox.Center.X - body.PixelOrigin.X).Floor());
        Assert.Equal(100, body.ControllerPriority);
        Assert.Equal(Enumerable.Range(101, 8), parts.Select(p => p.ControllerPriority));
        body.Kill();
        var successor = engine.Entities.Create<SeaCanthller>().Target;
        Assert.True(dispatcher.AllocateLinkedEnemy(successor, out var slot));
        Assert.Equal(0x0D18, slot.Address);
    }

    [Fact]
    public void SeaCanthllerLinkedCommandsMatch491CommonBodyAndSearchlightUpdates()
    {
        // Same controlled checkpoint probe, mode zero. Supply external
        // player/camera observations and body RNG draws. No attack command,
        // part timer or route state is restored between controller visits.
        static IEnumerable<int[]> Rows(string name) =>
            File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", name))
                .Skip(1).Select(line => line.Split(',').Select(v => int.Parse(v, CultureInfo.InvariantCulture)).ToArray());

        Prepare(typeof(SeaCanthller));
        engine.UseOriginalObjectSlots = true;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var route = body.ActiveEncounter!.Route;
        route.Reset((384, 1216));
        body.Origin = route.Origin;
        body.ActiveEncounter.Advance(368, false);
        CompleteSpawns();
        var parts = engine.Entities.OfType<SeaCanthllerPart>().OrderBy(p => p.ControllerPriority).ToArray();
        Assert.Equal(Enumerable.Range(0, 8).Reverse(), parts.Select(p => p.Part));

        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var player = Target();
        player.NoClip = true; // The checkpoint's player motion and damage are outside this command comparison.
        int count = 0, draws = 0, commands = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        var inputs = Rows("sea-canthller-searchlight.csv").TakeWhile(row => row[0] == 0);
        foreach (var (r, s) in Rows("sea-canthller-body.csv").Zip(inputs))
        {
            Assert.Equal((r[0], r[1], r[2]), (s[1], s[2], s[8]));
            clock.SetValue(engine, 36L + count++);
            Assert.Equal(r[1], dispatcher.CurrentLogicCounter);
            player.Origin = (s[8], s[9]);
            engine.Camera.SetOrigin((s[10] + 128, s[11] + 128), false);
            Assert.Equal((r[3], r[4]), ((int) route.Attack, route.AttackCooldown));

            int index = 5;
            var update = route.Advance(s[8], dispatcher.CurrentLogicCounter, () =>
            {
                Assert.True(index <= 6 && r[index] >= 0);
                return (ushort) r[index++];
            }, false);
            Assert.True(index > 6 || r[index] < 0);
            body.Origin = route.Origin;
            body.Velocity = route.Velocity;
            Assert.Equal((r[7], r[8], r[9], r[10], r[11], r[12], r[13], r[14]),
                (body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
                    body.Velocity.X.RawValue >> 8, body.Velocity.Y.RawValue >> 8,
                    route.Cursor, route.Heading, route.NextMagnitude, (int) update.Sound));

            int before = draws;
            foreach (var part in parts)
            {
                if (part.Part == 1)
                    Assert.Equal(s[14], route.Attack);
                part.PreThink();
                part.DoFrame();
                part.PostThink();
                Assert.Equal(new Vector(s[6], s[7]), part.PixelOrigin);
                if (part.Part == 1 && s[19] >= 0)
                {
                    Assert.Equal(s[19], route.Attack);
                    commands++;
                }
            }
            CompleteSpawns();
            Assert.Equal(s[20], draws - before);
        }
        Assert.Equal((491, 193, 2), (count, draws, commands));
        var shots = engine.Entities.OfType<SeaCanthllerProjectile>().ToArray();
        Assert.Single(shots.Where(p => !p.Volley));
        Assert.Equal(3, shots.Count(p => p.Volley));
    }
}
