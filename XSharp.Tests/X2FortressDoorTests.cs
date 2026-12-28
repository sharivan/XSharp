using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Bosses.X2;
using XSharp.Engine.Entities.Objects;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(9, 0x5A, 2560, 0, typeof(Violen))]
    [InlineData(10, 0x61, 2560, 256, typeof(SergesTank))]
    [InlineData(11, 0x59, 3072, 3072, typeof(AgileFlyer))]
    public void FortressDoorTransfersControlOnceToThePackagedActor(int stage, int id, int left, int top, Type target)
    {
        var (player, boss, panels, scan) = LoadX2BossDoors(stage, left, top, target, id);
        for (int i = 0; i < panels.Length; i++)
        {
            var door = panels[i];
            Assert.Equal(i == 1, door.StartBossBattle);
            engine.Camera.NoConstraints = true;
            engine.Camera.LeftTop = (left - 512 + 256 * i, top);
            scan.OnCameraUpdated();
            engine.CompleteGameplaySpawns();
            var stageDoor = Assert.Single(engine.Entities.OfType<X2VerticalDoor>().Where(d => d.Origin == door.Origin));
            stageDoor.PreThink();
            stageDoor.DoFrame();
            stageDoor.PostThink();
            Assert.True(stageDoor.AdmitsContact,
                $"panel {i}, {stageDoor.Phase}, alive={stageDoor.Alive}, slot={stageDoor.CameraEventSlotAddress}, freeze={engine.FreezingSprites}");
            player.Origin = door.Origin - (4, 0);
            door.PreThink();
            door.DoFrame();
            door.PostThink();
            Assert.True(player.CrossingBossDoor && player.InputLocked, $"panel {i}, {door.State}, player {player.Origin}");
            Assert.Equal(BossDoorState.OPENING, door.State);
            // Supply the animation completion signals. Let the actual
            // crossing move X and expose each entering camera column.
            door.State = BossDoorState.OPEN;
            for (int step = 0; step < 160 && door.State == BossDoorState.OPEN; step++)
            {
                player.Tick(Keys.NONE);
                door.OnPlayerCrossing(step);
                scan.OnCameraUpdated();
            }
            Assert.Equal(BossDoorState.CLOSING, door.State);
            Assert.Equal(left + 256 * (i - 1), engine.Camera.Left.Floor());
            Assert.True(player.Origin.X > door.Origin.X);
            door.State = BossDoorState.READY;
            Assert.False(player.CrossingBossDoor);
            Assert.Equal(i == 1, engine.BossBattle);
            Assert.Equal(i == 1, engine.BossIntroducing);
            Assert.Equal(i == 1, player.InputLocked);
            Assert.Same(boss, engine.Boss);
        }
        Assert.Equal(0, engine.DelayedActionFrames);
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        Assert.True(boss.Alive);
        Assert.Same(boss, Assert.Single(engine.Entities.OfType<Boss>().Where(b => b.Alive)));
        // A cancelled entry has no defeat callback to release its lock.
        boss.Kill();
        Assert.False(engine.BossBattle || engine.BossIntroducing);
        Assert.False(player.InputLocked || player.Invincible);
        Assert.Null(engine.Boss);
    }
}
