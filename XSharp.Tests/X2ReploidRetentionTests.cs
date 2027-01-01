using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 0x07)]
    [InlineData(true, 0x2B)]
    public void X2ReploidRetentionSuppliesTheNextDiskBoyBandOnlyAfterInitialization(bool run, byte expected)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(HangedReploid));
        Prepare(typeof(DiskBoy08));
        Target().Origin = (220, 100);
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort)HangedReploid.Data.Art.EventId,
            engine, 0, (100, 100), out var body));
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var ram = new byte[8192];
        ram[0xD18 + 0x34] = 7;
        dispatcher.ImportInitialEnemyPool(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        var hanging = Assert.IsType<HangedReploid>(body);
        hanging.CreateResources();
        hanging.NotifySpawn();
        hanging.PostSpawn();
        if (run) TickPlatformSprite(hanging);
        hanging.Kill();

        var disk = engine.Entities.Create<DiskBoy08>().Target;
        Assert.True(dispatcher.AllocateLinkedEnemy(disk, out var slot));
        Assert.Equal(0x0D18, slot.Address);
        Assert.Equal(expected, dispatcher.ReadDiskBoyBand(disk));
    }
}
