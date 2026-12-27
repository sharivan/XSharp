using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2ActorDispatcher StartSeaCanthllerPool(int occupied)
    {
        Prepare(typeof(SeaCanthller));
        engine.UseOriginalObjectSlots = true;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var memory = new byte[0x2000];
        for (int i = 0; i < 15; i++)
        {
            int address = 0x0D18 + i * 0x40;
            memory[address] = (byte) (i < occupied ? 1 : 0);
            memory[address + 4] = (byte) (i + 1);
            memory[address + 7] = (byte) (255 - i);
        }
        dispatcher.ImportInitialEnemyPool(memory);
        return dispatcher;
    }

    [Fact]
    public void SeaCanthllerReservesRealActorSlotsAndPreservesEachChildFractionThroughRetirement()
    {
        // X2 USA $07:D7C7 and $00:DAE5. Six occupied + the body leaves eight.
        var dispatcher = StartSeaCanthllerPool(6);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var encounter = body.ActiveEncounter!;
        encounter.Advance(400, false);
        CompleteSpawns();

        Assert.False(dispatcher.HasFreeEnemySlot);
        Assert.True(dispatcher.AllocateLinkedEnemy(body, out var bodySlot));
        Assert.Equal(0x0E98, bodySlot.Address);
        Assert.Equal(106, body.ControllerPriority);
        Assert.Equal(bodySlot.ApplyFractions((-156, 84)), body.Origin);
        var pieces = engine.Entities.OfType<SeaCanthllerPart>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(8, pieces.Length);
        for (int i = 0; i < pieces.Length; i++)
        {
            var part = pieces[i];
            Assert.Equal(7 - i, part.Part);
            Assert.True(dispatcher.AllocateLinkedEnemy(part, out var slot));
            Assert.Equal(0x0ED8 + 0x40 * i, slot.Address);
            Assert.Equal(slot.ApplyFractions(body.PixelOrigin), part.Origin);
            Assert.Equal(107 + i, part.ControllerPriority);
            Assert.True(part.InitializeInCurrentUpdate);
            Assert.False(part.Visible);
        }

        // $03:9487 changes integer coordinates only, including the last
        // $03:946B call that precedes $03:9483 on the release visit.
        var turret = pieces.Single(p => p.Part == 2);
        Assert.True(dispatcher.AllocateLinkedEnemy(turret, out var turretSlot));
        void Visit(int x)
        {
            body.Origin = (FixedSingle.FromPixelsAndSubPixels(x, 99), 333);
            turret.PreThink();
            turret.DoFrame();
            turret.PostThink();
            Assert.Equal(turretSlot.ApplyFractions((x, 333)), turret.Origin);
        }
        Visit(300);
        Assert.True(turret.Visible);
        for (int tick = 1; tick <= 242; tick++)
            encounter.Route.Advance(0, tick, () => 0, broken: true);
        Visit(301);
        Assert.True(turret.MarkedToRemove);
        Assert.True(dispatcher.HasFreeEnemySlot);
        var successor = engine.Entities.Create<SeaCanthllerPart>().Target;
        Assert.True(dispatcher.AllocateLinkedEnemy(successor, out var recycled));
        Assert.Equal(turretSlot, recycled);
        Assert.False(dispatcher.HasFreeEnemySlot);
        body.Kill();
        Assert.All(pieces, p => Assert.True(p.MarkedToRemove));
        Assert.True(dispatcher.HasFreeEnemySlot);
        Assert.True(dispatcher.AllocateLinkedEnemy(successor, out var stillOwned));
        Assert.Equal(recycled, stillOwned);
    }

    [Fact]
    public void SeaCanthllerRefusesScriptedSpawnWithoutAnActorSlot()
    {
        var dispatcher = StartSeaCanthllerPool(15);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        Assert.True(body.MarkedToRemove);
        Assert.Null(body.ActiveEncounter);
        Assert.False(dispatcher.HasFreeEnemySlot);
        Assert.Empty(engine.Entities.OfType<SeaCanthllerPart>());
    }

    [Fact]
    public void SeaCanthllerPartialAllocationKeepsClaimsAndRestartsAtSevenBeforeTraveling()
    {
        // $07:D7CB returns on exhaustion. $07:D7BF resets the subtype even
        // when earlier attempts have already published some of the children.
        var dispatcher = StartSeaCanthllerPool(0);
        var blockers = Enumerable.Range(0, 8).Select(_ => engine.Entities.Create<SeaCanthller>().Target).ToArray();
        foreach (var blocker in blockers)
            Assert.True(dispatcher.AllocateLinkedEnemy(blocker, out _));

        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var encounter = body.ActiveEncounter!;
        int[] Parts() => engine.Entities.OfType<SeaCanthllerPart>().OrderBy(p => p.Index).Select(p => p.Part).ToArray();

        var start = encounter.Route.Origin;
        encounter.Advance(400, false);
        Assert.Equal(new[] { 7, 6, 5, 4, 3, 2 }, Parts());
        Assert.False(dispatcher.HasFreeEnemySlot);
        encounter.Advance(400, false);
        Assert.Equal(6, Parts().Length);
        dispatcher.ReleaseEnemySlot(blockers[0]);
        dispatcher.ReleaseEnemySlot(blockers[1]);
        encounter.Advance(400, false);
        Assert.Equal(new[] { 7, 6, 5, 4, 3, 2, 7, 6 }, Parts());
        Assert.Equal(0, encounter.Route.Cursor);
        Assert.Equal(start, encounter.Route.Origin);

        foreach (var blocker in blockers.Skip(2))
            dispatcher.ReleaseEnemySlot(blocker);
        foreach (var part in engine.Entities.OfType<SeaCanthllerPart>().Take(2).ToArray())
            part.Kill();
        encounter.Advance(400, false);
        Assert.Equal(new[] { 7, 6, 5, 4, 3, 2, 1, 0 }, Parts().Skip(8));
        Assert.Equal(start, encounter.Route.Origin);
        Assert.False(dispatcher.HasFreeEnemySlot);
        encounter.Advance(400, false);
        Assert.Equal(5, encounter.Route.Cursor);
        Assert.Equal(start + new Vector(FixedSingle.FromSubpixels(511), 0), encounter.Route.Origin);
    }
}
