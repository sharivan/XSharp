using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 0, 4)]
    [InlineData(true, 0, 4)]
    [InlineData(true, 14, 2)]
    [InlineData(true, 16, 0)]
    public void SeaCanthllerDropsUseWeaponFactoriesAndAvailableStageSlots(bool native, int occupied, int count)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        foreach (Type type in new[] { typeof(SmallAmmoRecover), typeof(BigAmmoRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = native;
        var pool = native ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 0x30, 16).Pool : null;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool!.TryAllocate(10000 + i, out _));

        SeaCanthllerRoute.AmmoDrop[] requests =
        [
            new((100, 80), false),
            new((163, 111), false),
            new((102, 96), true),
            new((132, 80), true)
        ];
        SeaCanthllerEncounter.SpawnAmmoDrops(engine, requests);
        var items = engine.Entities.OfType<Item>().OrderBy(item => item.Index).ToArray();
        Assert.Equal(count, items.Length);
        for (int i = 0; i < items.Length; i++)
        {
            var item = items[i];
            Assert.IsType(requests[i].Large ? typeof(BigAmmoRecover) : typeof(SmallAmmoRecover), item);
            Assert.Equal(requests[i].Origin, item.Origin);
            Assert.Equal(Consts.ITEM_DURATION_FRAMES, item.DurationFrames);
            if (pool == null)
                continue;
            Assert.True(pool.TryGetOwnedSlot(item.Index, out var slot));
            Assert.Equal(0x1518 + (occupied + i) * 0x30, slot.Address);
            item.Kill();
            Assert.False(pool.TryGetOwnedSlot(item.Index, out _));
        }
        if (!native)
            Assert.DoesNotContain(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x1518);
    }
}
