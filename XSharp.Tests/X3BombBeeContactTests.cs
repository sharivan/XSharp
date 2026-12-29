using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(12, false, 7, 12, 2, 12)]
    [InlineData(5, false, 0, 7, 0, 2)]
    [InlineData(6, false, 1, 12, 0, 7)]
    [InlineData(12, true, 7, 12, 2, 12)]
    public void ParasiticBombLaunchesFourCursorsAndGuidesBothBeesThroughRelease(
        int hp, bool release, int first, int second, int final, int remaining)
    {
        VisitBombBees(hp, release, null, (t, parts, left, right) =>
        {
            Assert.Equal(t < 34 ? 4 : t < 40 ? 5 : 6, parts.Count);
            var player = engine.Player.PixelOrigin;
            if (t == 1)
                for (int k = 0; k < 4; k++)
                {
                    Assert.Equal(k, parts[k].Cursor);
                    Assert.Equal(player + (k < 2 ? -16 : 16, k % 2 == 0 ? -20 : 20), parts[k].PixelOrigin);
                }
            if (t is 17 or 23)
                Assert.Equal(player + (-83, -4), parts[t == 17 ? 0 : 1].PixelOrigin);
            if (t is 34 or 40)
                Assert.Equal(player + (-14, -4), parts[^1].PixelOrigin);
            Assert.Equal(t < 34 ? 7168 : t < 40 ? 6912 : 6656, engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
            if (t < 2) return;
            Assert.Equal(t < 53 ? hp : t < 59 ? first : final, left!.Health.Floor());
            Assert.Equal(t < 53 ? 12 : t < 59 ? second : remaining, right!.Health.Floor());
            if (t is 53 or 59)
                Assert.Equal(player + (-75, -4), parts[t == 53 ? 4 : 5].PixelOrigin);
        });
    }

    [Theory]
    [InlineData(-67, 54)]
    [InlineData(-68, 53)]
    public void ParasiticBeeChecksTheIncomingPositionBeforeIntegrating(int incoming, int firstHit)
    {
        VisitBombBees(12, false, (t, parts) =>
        {
            if (t != 53) return;
            parts[4].Origin = engine.Player.PixelOrigin + (incoming, -4);
            parts[4].Velocity = (-4, 0);
        }, (t, parts, left, right) =>
        {
            if (t == 53) Assert.Equal(engine.Player.PixelOrigin + (incoming - 4, -4), parts[4].PixelOrigin);
            if (t >= 2 && t <= 54) Assert.Equal(t < firstHit ? 12 : 7, left!.Health.Floor());
        });
    }

    [Theory]
    [InlineData(1, 7)]
    [InlineData(12, 12)]
    public void ParasiticBeeCanHitDuringItsImpactOnlyAfterALethalHit(int hp, int expected)
    {
        Crablaster? other = null;
        VisitBombBees(hp, false, (t, _) =>
        {
            if (t is 53 or 54)
                other!.Origin = engine.Player.PixelOrigin + (t == 53 ? -143 : -83, -4);
        }, (t, _, left, right) =>
        {
            if (t == 2)
            {
                other = right;
                other!.KillOnOffscreen = false; // Keep the second receiver while it is outside this fixture's camera.
            }
            if (t == 53) Assert.Equal(12, right!.Health.Floor());
            if (t == 54) Assert.Equal(expected, right!.Health.Floor());
        });
    }

    [Theory]
    [InlineData(0, 7168, 0)]
    [InlineData(1, 7168, 1)]
    [InlineData(3, 7168, 3)]
    [InlineData(4, 7168, 4)]
    [InlineData(9, 7168, 4)]
    [InlineData(9, 0, 0)]
    [InlineData(9, 255, 0)]
    [InlineData(9, 256, 4)]
    public void ParasiticBombAdmitsOneBatchUpToTheFirstMissingSlot(int free, int energy, int granted)
    {
        var player = PrepareBombForContact(true);
        var pool = engine.X3WeaponPool().Pool;
        var records = new byte[8192];
        for (int k = 0; k < 9 - free; k++) records[0x10D9 + k * 64] = 2;
        pool.ImportInitialState(records);
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.ParasiticBombWeaponId, energy));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 4, 1, 1));
        player.PushKeys(Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.SHOT);
        var cursors = engine.Entities.OfType<X3ParasiticBombWeapon>().OrderBy(w => w.Cursor).ToArray();
        Assert.Equal(granted, cursors.Length);
        Assert.Equal(free - granted, pool.FreeCount);
        for (int k = 0; k < granted; k++)
        {
            Assert.Equal(k, cursors[k].Cursor);
            Assert.True(pool.TryGetOwnedSlot(cursors[k].Index, out var slot));
            Assert.Equal(0x10D8 + (9 - free + k) * 64, slot.Address);
        }
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
    }

    [Theory]
    [InlineData(256)]
    [InlineData(512)]
    public void ParasiticBombBothLockedCursorsCanLaunchWithOneOrTwoUnits(int energy)
    {
        VisitBombBees(12, false, null, (t, parts, left, _) =>
        {
            Assert.Equal(t < 34 ? energy : t < 40 ? energy - 256 : 0,
                engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
            if (t is 34 or 40)
            {
                var pool = engine.X3WeaponPool().Pool;
                Assert.True(pool.TryGetOwnedSlot(parts[^1].Index, out var slot));
                Assert.Equal(t == 34 ? 0x11D8 : energy == 256 ? 0x1158 : 0x1218, slot.Address);
                Assert.Equal(slot.Address, pool.ReadRetainedWord(parts[t == 34 ? 0 : 1].Index, 0x39));
            }
            if (t == 35) Assert.Equal(energy == 256, parts[2].MarkedToRemove);
            if (t >= 2) Assert.Equal(t < 53 ? 12 : t < 59 ? 7 : 2, left!.Health.Floor());
        }, energy);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void ParasiticBombDebitsEachBeeRequestOnceEvenWhenAllocationFails(int free)
    {
        VisitBombBees(12, false, (t, _) =>
        {
            if (t != 34) return;
            var pool = engine.X3WeaponPool().Pool;
            for (int k = 4 + free; k < 9; k++) Assert.True(pool.TryAllocateAt(1000 + k, k, out var occupied));
            Assert.Equal(free, pool.FreeCount);
        }, (t, parts, left, _) =>
        {
            Assert.Equal(t < 34 ? 4 : 4 + free, parts.Count);
            Assert.Equal(t < 34 ? 7168 : t < 40 ? 6912 : 6656, engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
            if (t >= 2) Assert.Equal(t < 53 || free == 0 ? 12 : 7, left!.Health.Floor());
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(255)]
    public void ParasiticBombAnAlreadyLockedRequestClampsTheRemainder(int raw)
    {
        VisitBombBees(12, false, (t, _) =>
        {
            if (t == 34) Assert.True(engine.TrySetWeaponEnergy(BaseEngine.ParasiticBombWeaponId, raw));
        }, (t, parts, left, _) =>
        {
            if (t < 34) return;
            Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
            Assert.Equal(t < 40 ? 5 : 6, parts.Count);
            Assert.Equal(t < 53 ? 12 : t < 59 ? 7 : 2, left!.Health.Floor());
        });
    }

    [Theory]
    [InlineData(-40, -20)]
    [InlineData(-16, -45)]
    [InlineData(-35, -17)]
    public void ParasiticBombImmediateLockOnOneAxisKeepsTheOtherCursorsIdle(int dx, int dy)
    {
        var offset = new Vector(dx, dy);
        VisitBombBees(12, false, null, (t, parts, _, _) =>
        {
            var player = engine.Player.PixelOrigin;
            Assert.Equal(t < 21 ? 4 : 5, parts.Count);
            Assert.Equal(player + (t < 4 ? new Vector(-16, -20) : offset), parts[0].PixelOrigin);
            Assert.Equal(player + (-16, 20), parts[1].PixelOrigin);
            Assert.Equal(t < 21 ? 7168 : 6912, engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId));
        }, target: offset, last: 27);
    }

    private void VisitBombBees(int hp, bool release,
        Action<int, List<X3ParasiticBombWeapon>>? before,
        Action<int, List<X3ParasiticBombWeapon>, Crablaster?, Crablaster?> after, int energy = 7168,
        Vector? target = null, int last = 59)
    {
        var player = PrepareBombForContact(true);
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.ParasiticBombWeaponId, energy));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 4, 1, 1));
        player.PushKeys(Keys.SHOT);
        var parts = new List<X3ParasiticBombWeapon>();
        var slots = engine.X3WeaponPool().Pool;
        void Admit()
        {
            foreach (var part in engine.Entities.OfType<X3ParasiticBombWeapon>().Except(parts).OrderBy(w => w.Index))
            {
                part.CreateResources();
                part.NotifySpawn();
                part.PostSpawn();
                Assert.True(slots.TryGetOwnedSlot(part.Index, out var slot));
                if (parts.Count < 5 || !parts[2].MarkedToRemove)
                    Assert.Equal(0x10D8 + parts.Count * 64, slot.Address);
                parts.Add(part);
            }
        }
        Crablaster? left = null, right = null;
        for (int t = 1; t <= last; t++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)t);
            TickOnlyWeaponInput(player, release && t >= 53 ? Keys.NONE : Keys.SHOT);
            if (t == 2)
            {
                left = SpawnCrablaster(player.Origin + (target ?? new Vector(-83, -4)));
                right = SpawnCrablaster(left.Origin);
                left.Health = hp;
                right.Health = 12;
            }
            Admit();
            Assert.True(parts.Count >= 4);
            before?.Invoke(t, parts);
            foreach (var part in parts)
            {
                if (!part.Alive || part.MarkedToRemove) continue;
                part.PreThink();
                part.DoFrame();
                part.PostThink();
            }
            Admit();
            if (left is { MarkedToRemove: false } && left.Health > 0) CheckWeaponContact(left);
            if (right is { MarkedToRemove: false } && right.Health > 0) CheckWeaponContact(right);
            after(t, parts, left, right);
        }
    }
}
