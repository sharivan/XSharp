using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1RetiredCheckpointSlotRestoresTheSavedRecordBeforeNewAdmissions(bool occupied)
    {
        // Admit a checkpoint camera lock behind the highway light, using the
        // normal scanner. It stays resident through the first vacant import.
        var old = PrepareIntroLocks()[0];
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(2271 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(2272 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        Assert.Equal(0x1D18, old.CameraEventSlotAddress);
        engine.spawnedEntities.Remove(old);
        FinishSpawn(old);
        var pool = CameraEventSpawner.IntroEventSlots(engine).Pool;
        var ram = new byte[8192];
        ChangeDynamicPropertyTrigger? line = null;
        if (occupied)
        {
            line = engine.AddChangeDynamicPropertyTrigger(new Vector(5024, 384), DynamicProperty.OBJECT_TILE,
                6, 5, SplitterTriggerOrientation.VERTICAL, true).Target;
            Convert.FromHexString("0102000064A0130F8001155679FB0000").CopyTo(ram, 0x1D18);
        }
        else
            Convert.FromHexString("000000005AC0120E800116016FFB0000").CopyTo(ram, 0x1D18);

        engine.RestoreX1SceneSlots(ram);
        Assert.False(pool.IsVacant(1));
        Assert.True(old.Alive);
        engine.Camera.SetOrigin(4900 + 128, 256 + 128, false);

        engine.RestartImportedCameraEvents([], ram);

        Assert.False(old.Alive);
        Assert.True(old.KilledOnOffscreen);
        Assert.Equal(0, old.CameraEventSlotAddress);
        if (line == null)
        {
            Assert.True(pool.IsVacant(1));
            Assert.Equal(ram[0x1D18..0x1D28], pool.VacantRecord(1).ToArray());
        }
        else
        {
            Assert.True(line.Alive && !line.Spawning);
            Assert.Equal(0x1D18, line.CameraEventSlotAddress);
            Assert.Equal(0x64, pool.ReadRetainedByte(line.Index, 4));
            Assert.Equal(0x0F, pool.ReadRetainedByte(line.Index, 7));
            Assert.Equal(0xFB79, pool.ReadRetainedWord(line.Index, 12));
        }
    }
}
