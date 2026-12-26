using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2PendingHitSnapshotTests
{
    private sealed class Shot(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    [Theory]
    [InlineData(typeof(BubbleCrab), 0x0A)]
    [InlineData(typeof(CrystalSnail), 0x0D)]
    [InlineData(typeof(FlameStag), 0x08)]
    [InlineData(typeof(MagnaCentipede), 0x0C)]
    [InlineData(typeof(MorphMoth), 0x0E)]
    [InlineData(typeof(WheelGator), 0x0F)]
    [InlineData(typeof(WireSponge), 0x0B)]
    public void SnapshotPreservesTheLethalHitUntilTheControllerConsumesIt(Type actor, byte column)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var pending = actor.GetField("pendingHit", hidden)!;
        var damaged = actor.GetMethod("OnDamaged", hidden)!;
        foreach (bool right in new[] { false, true })
        {
            // The sprite has already reached zero. Its controller still has the
            // pre-hit HP used to compute the debit by Crystal Snail and Wheel Gator.
            var boss = (Boss)Activator.CreateInstance(actor)!;
            var control = actor.GetProperty("Control")!.GetValue(boss)!;
            var hp = control.GetType().GetProperty("Health")!;
            hp.SetValue(control, Convert.ChangeType(3, hp.PropertyType));
            Assert.Equal(0, boss.Health.Floor());
            Assert.Null(pending.GetValue(boss));
            var shot = new Shot(column) { Velocity = (right ? -1 : 1, 0) };
            damaged.Invoke(boss, [shot, (FixedSingle)3]);
            var hit = pending.GetValue(boss);
            Assert.NotNull(hit);

            foreach (bool named in new[] { false, true })
            {
                var restored = Restore(boss, named);
                Assert.Equal(hit, pending.GetValue(restored));
                Assert.Equal(0, restored.Health.Floor());
                Assert.Equal(hp.GetValue(control), hp.GetValue(actor.GetProperty("Control")!.GetValue(restored)));
            }
        }
    }

    private static Boss Restore(Boss boss, bool named)
    {
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        if (named) writer.WriteSnapshotHeader();
        // Serialize the actual entity fields instead of a factory reference.
        writer.WriteObject(boss, ignoreItems: true);
        writer.WriteInt(0x78563412);
        bytes.Position = 0;
        var warnings = new List<string>();
        using var reader = new EngineBinarySerializer(bytes) { CompatibilityWarning = warnings.Add };
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsAssignableFrom<Boss>(reader.ReadObject(ignoreItems: true));
        reader.Resolve();
        Assert.Equal(boss.GetType(), restored.GetType());
        Assert.Empty(warnings);
        Assert.Equal(0x78563412, reader.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
        return restored;
    }
}
