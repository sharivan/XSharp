using System.IO.Compression;
using System.Reflection;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PenguinAxeMaxAllocatesBothLogsInPlaceAndRegeneratesFromBelow()
    {
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/penguin-stage-begin/native/scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        int frame = -1;
        void ReadTo(int target)
        {
            while (frame < target)
            {
                scene.ReadExactly(ram);
                ++frame;
            }
        }

        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var pile = StartAxeMaxProjectilePile().TrunkBase;
        void Compare(int slot, AxeMaxTrunk log)
        {
            Assert.Equal(8, ram[slot + 10]);
            Assert.Equal(3, ram[slot + 12]);
            Assert.Equal(ram[slot + 1] == 0, log.Spawning);
            if (log.Alive)
            {
                Assert.Equal(ram[slot + 13], ram[slot + 1]);
                Assert.Equal(ram[slot + 1] == 4, log.Idle);
                Assert.Equal(ram[slot + 1] == 2, log.Rising);
            }
            var position = new Vector(BitConverter.ToUInt16(ram, slot + 5), BitConverter.ToUInt16(ram, slot + 8));
            var origin = new Vector(BitConverter.ToUInt16(ram, 0x142D), BitConverter.ToUInt16(ram, 0x1430));
            Assert.Equal(position - origin, log.Origin - pile.Origin);
        }

        ReadTo(293);
        Compare(0x1468, pile.TrunkPile[0].Target);
        Compare(0x14A8, pile.TrunkPile[1].Target);
        InitializePendingAxeMaxSprites();
        ReadTo(294);
        Compare(0x1468, pile.TrunkPile[0].Target);
        Compare(0x14A8, pile.TrunkPile[1].Target);

        // Remove the pile contents directly to isolate the replacement path.
        foreach (var log in pile.TrunkPile.ToArray())
            log.Target.Kill();
        var step = typeof(AxeMaxTrunkBase).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int i = 0; i < 16; i++)
            step.Invoke(pile, null);
        var replacement = Assert.Single(pile.TrunkPile).Target;
        ReadTo(381);
        Compare(0x1468, replacement);
        InitializePendingAxeMaxSprites();
        ReadTo(382);
        Compare(0x1468, replacement);
    }
}
