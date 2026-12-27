using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1EventBankRestoresFreeRecordsAndWaitsForConfirmedOwners()
    {
        PrepareIntroLocks();
        var line = engine.AddChangeDynamicPropertyTrigger(new Vector(5024, 384), DynamicProperty.OBJECT_TILE,
            6, 5, SplitterTriggerOrientation.VERTICAL, true).Target;
        engine.Camera.SetOrigin(4900 + 128, 256 + 128, false);
        var ram = new byte[8192];
        // A retired controller, a live splitter and an unavailable record.
        Convert.FromHexString("000000005AC0120E800116016FFB0000").CopyTo(ram, 0x1D18);
        Convert.FromHexString("0102000064A0130F8001155679FB0000").CopyTo(ram, 0x1D28);
        ram[0x1D39] = 2;
        ram[0x1D3C] = 0xFF;
        ram[0x1DF8 + 4] = 0xA3;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, OriginalGame.X1).Pool;
        Assert.True(pool.TryAllocateAt(1000, 4, out _));
        pool.WriteRetainedByte(1000, 4, 0x81);
        ram[0x1D48 + 4] = 0x35;

        engine.RestoreX1SceneSlots(ram);

        Assert.True(pool.IsVacant(0)); // The light is not admitted by a vacant copy.
        Assert.Equal(ram[0x1D18..0x1D28], pool.VacantRecord(1).ToArray());
        Assert.Equal(new byte[16], pool.VacantRecord(2).ToArray());
        Assert.Equal(new byte[16], pool.VacantRecord(3).ToArray());
        Assert.Equal(0x81, pool.ReadRetainedByte(1000, 4));
        Assert.Equal(0xA3, pool.VacantRecord(15)[4]);

        engine.RestoreX1CameraLocks(ram);

        Assert.True(line.Alive && !line.Spawning);
        Assert.Equal(0x1D28, line.CameraEventSlotAddress);
        Assert.Equal(0x64, pool.ReadRetainedByte(line.Index, 4));
        Assert.Equal(0x0F, pool.ReadRetainedByte(line.Index, 7));
        Assert.Equal(0xFB79, pool.ReadRetainedWord(line.Index, 12));
        Assert.Equal(ram[0x1D18..0x1D28], pool.VacantRecord(1).ToArray());
    }

    [Fact]
    public void X1EventRestoreDoesNotCreateAControllerWithoutOriginalSlots()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = false;
        var ram = new byte[8192];
        ram[0x1D08 + 4] = 0xD0;

        Assert.Null(engine.RestoreX1SceneSlots(ram));

        Assert.DoesNotContain(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x1D08);
    }
}

public sealed partial class PlayerWeaponSchedulingTests
{
    public sealed class RestoredMeter : PlayerHealthHUD
    {
        public int PostThinks { get; private set; }
        protected override Vector ScreenOrigin => (100, 200);
        protected override void OnCreate() => Left = 9;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        protected override void OnPostThink() => PostThinks++;
    }

    [Fact]
    public void X1ImportAndBothHeartTicksRefreshTheLiveMeterWithoutStartingAHudTick()
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var type = typeof(RestoredMeter);
        engine.precacheActions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        RestoredMeter meter = engine.Entities.Create<RestoredMeter>();
        meter.Alive = true;
        Set("hp", engine.Entities.GetReferenceTo<PlayerHealthHUD>(meter));
        RestoredMeter inactive = engine.Entities.Create<RestoredMeter>();
        player.Health = 11;
        engine.HealthCapacity = 16;

        engine.RefreshImportedHudOrigins();

        Assert.Equal(11, (int)meter.Value);
        Assert.Equal(16, (int)meter.Capacity);
        Assert.Equal(new Vector(100, 200) + meter.Offset, meter.Origin);
        Assert.Equal(0, (int)inactive.Value);
        var before = meter.Origin;
        engine.StartHeartTankAcquiring();
        for (int i = 1; i <= 89; i++)
        {
            AdvanceScreenClock();
            int gained = i < 84 ? 0 : i < 88 ? 1 : 2;
            Assert.Equal(11 + gained, (int)meter.Value);
            Assert.Equal(16 + gained, (int)meter.Capacity);
            Assert.Equal(before - new Vector(0, 2 * gained), meter.Origin);
            Assert.Equal(0, meter.PostThinks);
            Assert.Equal(0, (int)inactive.Value);
        }
    }
}
