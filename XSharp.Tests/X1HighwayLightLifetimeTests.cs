using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (HighwayLight Light, ContentObjectSlotPool Effects, ContentObjectSlotPool Events) PrepareHighwayLight()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.Equal(0, engine.CurrentLevel);
        var type = typeof(HighwayLight);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        HighwayLight light = engine.Entities.Create<HighwayLight>();
        light.Spawn();
        engine.spawnedEntities.Remove(light);
        FinishSpawn(light);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var events = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, OriginalGame.X1).Pool;
        return (light, effects, events);
    }

    private static void CheckHighwaySlot(ContentObjectSlotPool pool, HighwayLight light, int address, int capacity)
    {
        bool owned = pool.TryGetOwnedSlot(light.Index, out var slot);
        Assert.Equal(address != 0, owned);
        if (owned)
            Assert.Equal(address, slot.Address);
        Assert.Equal(capacity - (owned ? 1 : 0), pool.FreeCount);
    }

    [Fact]
    public void X1HighwayLightTransfersMarkerToEventOnlyOnFirstReadyDispatch()
    {
        var (light, effects, events) = PrepareHighwayLight();
        CheckHighwaySlot(events, light, 0x1D08, 16);
        light.RestoreIntro(new byte[8192], new X1StageOpening(233));
        CheckHighwaySlot(events, light, 0, 16);
        CheckHighwaySlot(effects, light, 0, 31);

        for (int remaining = 232; remaining >= 0; remaining--)
        {
            var opening = new X1StageOpening(remaining);
            light.AdvanceOpening(opening);
            // The marker at y=368 reaches the entering band when scroll Y
            // becomes 128. READY allocation itself leaves it pending.
            Assert.Equal(remaining is >= 164 and <= 188, opening.HasHighwayMarker);
            CheckHighwaySlot(effects, light, opening.HasHighwayMarker ? 0x1928 : 0, 31);
            CheckHighwaySlot(events, light, remaining < 164 ? 0x1D08 : 0, 16);
            if (remaining == 164)
            {
                Assert.Equal(128, effects.ReadRetainedWord(light.Index, 5));
                Assert.Equal(368, effects.ReadRetainedWord(light.Index, 8));
                Assert.Equal(0x19, effects.ReadRetainedByte(light.Index, 10));
                Assert.Equal(0xFA02, effects.ReadRetainedWord(light.Index, 12));
            }
            if (remaining == 163)
                Assert.Equal("00000000008000007001110002FA0000", Convert.ToHexString(effects.VacantRecord(0)[..16]));
            var c = light.Control;
            Assert.Equal((0, 0, 0, 0, 0, 4), (c.Phase, c.Level, c.Left, c.Gap, c.Wait, c.Parameter));
        }
        light.EndOpening();
        CheckHighwaySlot(events, light, 0x1D08, 16);
        Assert.Equal((0, 4), (light.Control.Gap, light.Control.Parameter));
        light.Control.Advance(0);
        Assert.Equal((367, 0), (light.Control.Gap, light.Control.Parameter));
    }

    [Fact]
    public void X1HighwayLightCancellationReleasesPendingMarkerAndResumesGameplay()
    {
        var (light, effects, events) = PrepareHighwayLight();
        var memory = new byte[8192];
        Convert.FromHexString("01000000008000007001190002FA0000").CopyTo(memory, 0x1928);
        light.RestoreIntro(memory, new X1StageOpening(164));
        CheckHighwaySlot(effects, light, 0x1928, 31);
        CheckHighwaySlot(events, light, 0, 16);
        light.EndOpening();
        light.EndOpening();
        CheckHighwaySlot(effects, light, 0, 31);
        CheckHighwaySlot(events, light, 0x1D08, 16);
        Assert.Equal((0, 4), (light.Control.Gap, light.Control.Parameter));
    }

    [Theory]
    [InlineData(0x1D08)]
    [InlineData(0x1D28)]
    public void X1HighwayLightGameplayImportPreservesSlotAndScratchWordsUntilTheNextScan(int address)
    {
        var (light, effects, events) = PrepareHighwayLight();
        var memory = new byte[8192];
        // The first visible level change clears the previous left anchor.
        Convert.FromHexString("01000000010000B40100110100000000").CopyTo(memory, address);
        light.RestoreIntro(memory, null);
        CheckHighwaySlot(effects, light, 0, 31);
        CheckHighwaySlot(events, light, address, 16);
        var c = light.Control;
        Assert.Equal((0, 1, 0, 436, 0, 1), (c.Phase, c.Level, c.Left, c.Gap, c.Wait, c.Parameter));
        c.Advance(5052);
        Assert.Equal((1, 4975, 435, 1), (c.Level, c.Left, c.Gap, c.Parameter));
    }
}
