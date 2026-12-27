using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IceBlockEightSelectorsAtOneMarkerRemainIndependentAndKeepSingleFootSupport()
    {
        PrepareReinforcedBlocks(0x40);
        X2EncounterTerrain("06", new Box(1552, 928, 320, 176));
        Vector marker = (1808, 1008);
        Target().Origin = marker + (128, 0);
        engine.Camera.SetOrigin(marker, false);
        var blocks = new IceBlock[8];
        for (ushort selector = 0; selector < 8; selector++)
        {
            Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x40, engine, selector, marker, out var actor));
            blocks[selector] = Assert.IsType<IceBlock>(actor);
            blocks[selector].CreateResources();
        }
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < blocks.Length; i++)
        {
            var block = blocks[i];
            Assert.True(block.Alive);
            Assert.Equal(new Vector(1584 + i * 32, 1008), block.PixelOrigin);
            StepCrystalRoom(block);
            Assert.Equal(IcePhase.Supported, block.Phase);
            Assert.True(block.AcceptShots);
        }
        TestReinforcedAttack(4).Hit(blocks[0]);
        CrystalMap((1568, 976), 12);
        CrystalMap((1600, 976), 8);
        Assert.Equal(new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 },
            Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).Ice.Damage.Take(8));
    }

    [Fact]
    public void IceBlockInitialPoolHonorsOnlyOccupiedMatchingRecordsAndResetsOnNewLife()
    {
        PrepareReinforcedBlocks(0x40);
        X2EncounterTerrain("06", new Box(2400, 880, 160, 352));
        Target().Origin = (2490, 951);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var ram = new byte[8192];
        ram[0x1FAD] = 6;
        ram[0xD18 + 1] = 2;
        ram[0xD18 + 10] = 0x40;
        ram[0xD18 + 11] = 10;
        ram[0xD58 + 10] = 0x40;
        ram[0xD58 + 11] = 11;
        ram[0xD98] = 1;
        ram[0xD98 + 10] = 0x42;
        ram[0xD98 + 11] = 11;
        dispatcher.ImportInitialEnemyPool(ram);
        Assert.True(SpawnIce(10, IceUpperMarker).MarkedToRemove);
        Assert.False(SpawnIce(11, IceUpperMarker).MarkedToRemove);
        dispatcher.Ice.Damage[10] = 255;
        dispatcher.Ice.Heights[10] = 1023;
        dispatcher.NotifySpawn();
        Assert.Equal(0, dispatcher.Ice.Damage[10]);
        Assert.Equal(960, dispatcher.Ice.Heights[10]);
        Assert.False(SpawnIce(10, IceLowerMarker).MarkedToRemove);
    }

    [Fact]
    public void IceBlockNamedStateRestoresDamageAndHeightsIndependently()
    {
        var memory = new IceBlockMemory();
        memory.Damage[0] = 1;
        memory.Damage[17] = 255;
        memory.Heights[10] = 1023;
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(memory);
        bytes.Position = 0;
        var restored = Assert.IsType<IceBlockMemory>(serializer.ReadObject());
        serializer.Resolve();
        Assert.Equal(memory.Damage, restored.Damage);
        Assert.Equal(memory.Heights, restored.Heights);
        restored.Damage[0] = 0;
        Assert.Equal(1, memory.Damage[0]);
    }
}
