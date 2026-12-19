using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class PendingCrusherEffect : Entity, IX1SmallPoolEffect
    {
        public int NativeSlot { get; set; }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private int AttemptCrusherChain(Crusher body)
    {
        for (int frame = 1; frame < 250; frame++)
        {
            bool windingUp = body.Motion is { HeadPhase: 4, HeadStep: 2 };
            StepCrusher(frame);
            if (windingUp && body.Motion.HeadStep != 2)
                return frame;
        }
        throw new InvalidOperationException("The head never attempted to extend its chain.");
    }

    [Fact]
    public void RestoredHeadRetiresItsCarrierAndAllSevenLinksTogether()
    {
        var body = PrepareCrusher();
        int frame = AttemptCrusherChain(body);
        var head = Assert.Single(engine.Entities.OfType<CrusherHead>());
        var links = engine.Entities.OfType<CrusherChain>().ToArray();
        Assert.Equal(7, links.Length);

        // Each entity's named members deserialize by value. The links may be
        // enumerated before the carrier, so rebinding must not depend on order.
        using var stream = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(head.Motion);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        head.Motion = Assert.IsType<CrusherMotion>(serializer.ReadObject());
        Assert.NotSame(head.Motion, body.Motion);
        foreach (IEntitySnapshotListener link in links)
            link.OnSnapshotRestored();
        ((IEntitySnapshotListener)body).OnSnapshotRestored();
        Assert.Same(head.Motion, body.Motion);
        Assert.All(links, link => Assert.Same(head.Motion, link.Motion));

        head.Motion.Despawn();
        StepCrusher(frame + 1);
        Assert.True(body.MarkedToRemove || !body.Alive);
        Assert.All(links, link => Assert.True(link.MarkedToRemove || !link.Alive));
    }

    [Fact]
    public void CrusherLinksKeepTheirOwnFractionsAndReserveTheFirstSevenSmallSlots()
    {
        engine.UseOriginalObjectSlots = true;
        var body = PrepareCrusher();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        // X1 Intro, first Bee Blader movie, f1372-1389. Also exercise nonzero Y fractions.
        byte[] x = [0, 192, 0, 192, 192, 192, 192];
        for (int i = 0; i < x.Length; i++)
        {
            ram[0x1928 + 32 * i + 4] = x[i];
            ram[0x1928 + 32 * i + 7] = (byte)(32 * (i + 1));
            ram[0x1928 + 32 * i + 26] = (byte)(i + 1);
        }
        pool.RestoreVacantRecords(ram);

        int frame = AttemptCrusherChain(body);
        Assert.True(body.Motion.ChainsPresent);
        Assert.Equal(7, engine.FindFreeX1SmallEffectSlot(31));
        Assert.Equal(24, pool.FreeCount);
        var links = engine.Entities.OfType<CrusherChain>()
            .OrderBy(link => Assert.IsAssignableFrom<IX1SmallPoolEffect>(link).NativeSlot).ToArray();
        Assert.Equal(7, links.Length);
        for (int tick = 0; tick <= 12; tick++)
        {
            if (tick != 0) StepCrusher(++frame);
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i];
                Assert.Equal(6 - i, link.Part);
                Assert.True(pool.TryGetOwnedSlot(link.Index, out var owned));
                Assert.Equal(0x1928 + 32 * i, owned.Address);
                var expected = body.Motion.ChainOrigins[link.Part] +
                    new Vector(FixedSingle.FromSubpixels(x[i]), FixedSingle.FromSubpixels(32 * (i + 1)));
                Assert.Equal(expected, link.Origin);
            }
        }
        body.Motion.Despawn();
        StepCrusher(++frame);
        Assert.Equal(31, pool.FreeCount);
        for (int i = 0; i < links.Length; i++)
        {
            Assert.True(pool.TryAllocate(7000 + i, out var reused));
            Assert.Equal(x[i], reused.FractionX);
            Assert.Equal(32 * (i + 1), reused.FractionY);
            Assert.Equal(i + 1, pool.ReadRetainedWord(7000 + i, 26));
        }
    }

    [Theory]
    [InlineData(23, true)]
    [InlineData(24, false)]
    [InlineData(25, false)]
    public void CrusherNeedsSevenSlotsAfterAccountingForPendingAndNativeEffects(int occupied, bool succeeds)
    {
        engine.UseOriginalObjectSlots = true;
        var body = PrepareCrusher();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(7000 + i, out _));
        engine.Entities.Create<PendingCrusherEffect>(new { NativeSlot = occupied + 1 }).Target.Spawn();
        AttemptCrusherChain(body);
        Assert.Equal(succeeds, body.Motion.ChainsPresent);
        Assert.Equal(31 - occupied - (succeeds ? 7 : 0), pool.FreeCount);
        var links = engine.Entities.OfType<CrusherChain>().Where(c => !c.MarkedToRemove).ToArray();
        if (succeeds)
        {
            Assert.Equal(new[] { 23, 25, 26, 27, 28, 29, 30 }, links
                .Select(c => Assert.IsAssignableFrom<IX1SmallPoolEffect>(c).NativeSlot).Order());
            Assert.Null(engine.FindFreeX1SmallEffectSlot(31));
        }
        else
        {
            Assert.Empty(links);
            Assert.Equal(occupied, engine.FindFreeX1SmallEffectSlot(31));
            Assert.Equal(0, body.Motion.HeadPhase);
            Assert.Equal(0, body.Motion.BodyPhase);
        }
    }
}
