using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, 3)]
    [InlineData(false, 0)]
    public void PararoidChassisOnTheOtherSideOfTheScanCursor(bool limited, int parent)
    {
        var (body, dispatcher) = PreparePararoidEntry(limited, underground: true);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(X2ActorDispatcher).GetMethod("PrepareEarlyPools", flags)!.Invoke(dispatcher, null);
        var slots = (ContentObjectSlotPool)typeof(X2ActorDispatcher).GetField("enemySlots", flags)!.GetValue(dispatcher)!;
        if (limited)
            Assert.True(slots.TryAllocateAt(body.Index, parent, out _));
        bool behind = limited && parent > 0;
        int creation = -1, components = -1, center = -1, attachment = -1;
        for (int n = 0; n < 800 && body.Junk?.Motion.Fighting != true; n++)
        {
            AdvancePararoidEntry(body);
            if (body.Junk == null)
                continue;
            if (creation < 0) creation = n;
            if (attachment < 0 && body.Visible) attachment = n;
            var visual = engine.Entities.OfType<PararoidS38CenterVisual>().SingleOrDefault();
            if (visual == null)
                continue;
            if (components < 0)
            {
                components = n;
                Assert.Equal(limited ? 4 : int.MaxValue, slots.FreeCount);
                Assert.False(visual.Visible);
            }
            if (center < 0 && visual.Visible) center = n;
        }

        var chassis = Assert.IsType<PararoidS38Junk>(body.Junk);
        Assert.True(chassis.Motion.Fighting);
        Assert.True(creation >= 0 && center > creation, $"Chassis {creation}, center {center}");
        Assert.Equal(behind ? 1 : 0, components - creation);
        Assert.Equal(behind ? 0 : 1, attachment - center);
        Assert.Equal(limited ? 6 : int.MaxValue, slots.FreeCount);
        Assert.Equal(limited, slots.TryGetOwnedSlot(chassis.Index, out var record));
        if (limited) Assert.Equal(behind ? 0x0D18 : 0x0D58, record.Address);
        Assert.Equal(Direction.LEFT, chassis.Motion.Facing);
        engine.Player.Origin = chassis.Motion.Origin;
        AdvancePararoidEntry(body);
        Assert.Equal(Direction.RIGHT, chassis.Motion.Facing);
        Assert.Equal(behind ? Direction.RIGHT : Direction.LEFT, body.Direction);
        var sprites = engine.Entities.OfType<Sprite>()
            .Where(actor => actor is PararoidS38Limb or PararoidS38Part or PararoidS38CenterVisual).ToArray();
        Assert.Equal(7, sprites.Length);
        if (limited)
        {
            int[] order = sprites.Select(sprite =>
            {
                Assert.True(slots.TryGetOwnedSlot(sprite.Index, out var slot));
                int sort = sprite switch
                {
                    PararoidS38Limb limb => PararoidS38Components.SubmissionIndex(limb.Motion.Subtype)!.Value,
                    PararoidS38Part side => PararoidS38Components.SubmissionIndex(side.Motion.Subtype)!.Value,
                    _ => 3
                };
                return (sort, slot.Address);
            }).OrderBy(row => row.Address).Select(row => row.sort).ToArray();
            Assert.Equal(new[] { 0, 1, 2, 3, 4, 5, 6 }, order);
        }
        Assert.All(sprites, actor => Assert.Equal(Direction.RIGHT, actor.Direction));
        AdvancePararoidEntry(body);
        Assert.Equal(Direction.RIGHT, body.Direction);
        chassis.Kill();
        engine.CompleteGameplaySpawns();
        Assert.False(slots.TryGetOwnedSlot(chassis.Index, out _));
        Assert.Equal(limited, slots.TryGetOwnedSlot(body.Index, out _));
    }
}
