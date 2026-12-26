using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // 0a765fea:tools/parity/test_x3_bank01_03_hud.py, $01:C7A0. The first
    // row starts with synthetic retained bytes. Later volleys reuse real retirements.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(0xFE)]
    [InlineData(0xFF)]
    public void KangarooDrillIncrementsTheRetainedPartnerVariantBeforeDispatch(int retained)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int slot = 0x10D8 + i * 64;
            memory[slot + 11] = (byte)(i == 0 ? 0x7F : i == 1 || retained == 0xFF ? retained : 0);
            memory[slot + 0x30] = 17;
        }
        pool.ImportInitialState(memory);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (128, 96);
        armor.Direction = Direction.RIGHT;
        typeof(ChimeraRideArmor).GetField("rider", flags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        typeof(ChimeraRideArmor).GetProperty(nameof(armor.Model))!.SetValue(armor, RideArmorModels.Kangaroo);
        var advance = typeof(X3KangarooDrill).GetMethod("Advance", flags)!;

        void Volley(params int[] expected)
        {
            X3KangarooDrill.TryLaunch(armor);
            var active = engine.Entities.Where(e => pool.TryGetOwnedSlot(e.Index, out _)).ToArray();
            Assert.Equal(expected.Length, active.Length);
            var heads = active.OfType<X3KangarooDrill>().ToArray();
            Assert.Equal(expected.Count(v => v == 0), heads.Length);
            foreach (var head in heads)
            {
                head.CreateResources();
                head.NotifySpawn();
                head.PostSpawn();
            }
            for (int i = 0; i < active.Length; i++)
            {
                var part = active[i];
                Assert.True(pool.TryGetOwnedSlot(part.Index, out var slot));
                Assert.Equal(0x10D8 + 64 * i, slot.Address);
                Assert.Equal(0x22 + (expected[i] << 8), pool.ReadRetainedWord(part.Index, 10));
                Assert.Equal(expected[i] == 0, part is X3KangarooDrill);
                Assert.Equal(expected[i] == 0 ? new Vector(180, 101) : new Vector(236, 102), part.Origin);
                if (expected[i] == 0) Assert.Equal(0, pool.ReadRetainedByte(part.Index, 0x30));
            }
            for (int age = 2; age <= 44; age++)
            {
                foreach (var head in heads) advance.Invoke(head, null);
                int count = age < 43 ? expected.Length : age == 43 ? heads.Length : 0;
                Assert.Equal(9 - count, pool.FreeCount);
            }
        }

        if (retained == 0xFF) Volley(new int[9]);
        else Volley(0, retained + 1);
        if (retained == 0xFE)
        {
            Volley(0, 0, 1);
            Volley(0, 1);
        }
    }
}
