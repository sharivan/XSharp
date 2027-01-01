using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MovieSceneActorTraceDiskReservationKeepsXYAndOwnerThroughInitializationAndOwnerRemoval(bool right)
    {
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(DiskBoy08));
        var player = Target();
        player.Origin = (right ? 150 : 40, 100);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var owner = body.NativeControl;

        // The previous occupant has signed X, a fractional Y and a stale owner.
        var ram = new byte[8192];
        const int address = 0x1318;
        ram[address + 4] = 64;
        ram[address + 5] = 0xFD;
        ram[address + 6] = 0xFF;
        ram[address + 7] = 120;
        ram[address + 8] = 37;
        ram[address + 9] = 1;
        ram[address + 0x37] = 0x58;
        ram[address + 0x38] = 0x0D;
        ((IX2EnemySlotImporter)dispatcher).RestoreVacantEnemySlots(ram, _ => throw new InvalidOperationException());
        Assert.True(dispatcher.SpawnDiskBoyProjectile(body));
        var shot = Assert.Single(engine.Entities.OfType<DiskBoyProjectile>());
        Assert.True(shot.Spawning);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(-2.75, 293.46875), shot.Origin);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, shot.Direction);
        var pending = X2MovieActor(shot, dispatcher);
        Assert.Equal(address, pending.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0x0D18, pending.GetProperty("controller").GetProperty("owner").GetInt32());
        Assert.Equal(0x2FF2BC, pending.GetProperty("controller").GetProperty("animationTable").GetInt32());
        Assert.Null(shot.Motion);

        CompleteDiskSpawns();
        Assert.True(shot.Visible);
        Assert.Equal(0, shot.GetSpawnPriority([player]));
        Assert.Equal(new Vector(right ? 136 : 64, 90), shot.Origin);
        var initial = X2MovieActor(shot, dispatcher).GetProperty("controller");
        Assert.Equal(-3, initial.GetProperty("reference")[0].GetInt32());
        Assert.Equal(293, initial.GetProperty("reference")[1].GetInt32());
        Assert.Equal(2 << 16, initial.GetProperty("contactDamage").GetInt32());
        Assert.Equal(-8 << 16, initial.GetProperty("hitbox")[0].GetInt32());
        Assert.Equal(8 << 16, initial.GetProperty("hitbox")[3].GetInt32());

        body.Kill();
        owner.Kill();
        engine.Entities.Remove(owner);
        Assert.Null(shot.Owner.Target);
        player.Origin = (100, 100);
        engine.Camera.SetOrigin(128, 112, false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        for (int pass = 0; pass < 2; ++pass)
        {
            var live = X2MovieActor(shot, dispatcher).GetProperty("controller");
            Assert.Equal(0x0D18, live.GetProperty("owner").GetInt32());
            Assert.Equal(99, live.GetProperty("lifetime").GetInt32());
            Assert.Equal(24, live.GetProperty("brake").GetInt32());
            Assert.Equal(8, live.GetProperty("gravity").GetInt32());
            Assert.Equal(right ? 136 : 64, live.GetProperty("reference")[0].GetInt32());
            Assert.Equal(90, live.GetProperty("reference")[1].GetInt32());
        }
    }
}
