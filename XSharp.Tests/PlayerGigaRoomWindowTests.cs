using System.Reflection;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;
using Crab = XSharp.Bosses.X2.BubbleCrabControl;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareGigaRoom(string game, int stage)
    {
        var player = PrepareGigaPlayer();
        var data = LevelPackageTests.Fixture();
        data["level.json"]["game"] = game;
        data["level.json"]["stageId"] = stage;
        data["level.json"]["nativeControllers"] = true;
        using var archive = LevelPackageTests.Archive(data);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        player.Origin = (128, 80);
        return player;
    }

    // $08:9E96, $08:A012, $08:A0BD. Count state $58 visits, excluding the request.
    // The three saved selectors differ so release cannot pass by merely clearing the window.
    private void VerifyGigaRoom(Probe player, int first, int second, int third, Action<int> beforeVisit)
    {
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((128, 112), false);
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168));
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        for (int visit = 1; visit <= 137; visit++)
        {
            beforeVisit(visit);
            if (visit is 32 or 109 or 123 or 137)
                Assert.Equal(visit switch { 32 => 26, 109 => 8, 123 => 14, _ => 16 }, player.GigaCrushState.Phase);
            player.Tick(Keys.NONE);
            var window = player.GigaWindow!;
            if (visit == 1)
            {
                var state = window.Snapshot;
                // Include BG3 on the main screen and a nonempty subscreen.
                state.Registers[0] = 0x17;
                state.Registers[1] = 0x13;
                state.Registers[4] = 0x11;
                state.Registers[5] = 0x22;
                state.Registers[7] = 0x44;
                window.Restore(state);
            }
            var expected = visit switch
            {
                < 32 or 137 => (0x11, 0x22, 0x44),
                < 109 => (first, first, 0x20),
                < 123 => (second, second, 0xA0),
                _ => (third, third, 0x20)
            };
            var r = window.Registers;
            Assert.Equal((visit, expected), (visit, ((int)r[4], (int)r[5], (int)r[7])));
            bool active = visit is >= 32 and < 137;
            Assert.Equal(active, window.Active);
            // $08:9EB2 clears BG3, $08:9EBE blanks the subscreen.
            Assert.Equal(active ? 0x13 : 0x17, r[0]);
            Assert.Equal(active ? 0 : 0x13, r[1]);
            Assert.Equal(active ? 0x13 : 0, window.MainWindowMask);
        }
    }

    [Theory]
    [InlineData(3, false, 0, 0x33, 0xBB, 0x33)]
    [InlineData(3, true, 0, 0x03, 0x0B, 0x03)]
    [InlineData(12, true, 0, 0x03, 0x0B, 0x03)]
    [InlineData(3, true, 109, 0x03, 0xBB, 0x33)]
    [InlineData(12, true, 123, 0x03, 0x0B, 0x33)]
    public void GigaRoomCrabUsesFirstShieldVisitAndLethalBodyHitIndependentlyOfWater(
        int stage, bool shield, int defeatAt, int first, int second, int third)
    {
        var player = PrepareGigaRoom("X2", stage);
        var water = PrepareCrabWater();
        var boss = Assert.IsType<BubbleCrab>(engine.Boss);
        var crab = Crab.Start(rematch: stage == 12);
        var host = new Mock<Crab.IHost>();
        host.Setup(h => h.Resolve(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<short>(), It.IsAny<bool>())).Returns(new Crab.Terrain(208 << 8, 256 << 8, 4));
        var room = new Crab.Input(0, 256, 0, 256, 1);
        crab.Advance(room, host.Object);
        crab.Advance(room, host.Object);
        Assert.Equal(Crab.Phase.Drop, crab.State);
        if (shield) crab.AdvanceBarrier(host.Object); // $07:CB25, before the receiver is visible.
        Assert.False(crab.BarrierActive);
        for (int i = 0; i < 400 && crab.State != Crab.Phase.Battle; i++)
            crab.Advance(room, host.Object);
        Assert.Equal(Crab.Phase.Battle, crab.State);

        void Hit(byte health)
        {
            host.Setup(h => h.ReceiveWeapon(It.IsAny<Crab.Receiver>())).Returns(new Crab.Hit(health, false, 2));
            crab.Advance(room, host.Object);
            Assert.Equal(health, crab.Health);
        }
        Hit(15);
        Assert.Equal(Crab.Phase.Battle, crab.State);
        crab = BossSnapshot.Restore(crab);
        typeof(BubbleCrab).GetProperty(nameof(BubbleCrab.Control))!.SetValue(boss, crab);
        VerifyGigaRoom(player, first, second, third, visit =>
        {
            if (visit != defeatAt) return;
            Hit(0); // $07:C34D precedes the linked water actor's next update.
            Assert.Equal(Crab.Phase.Defeat, crab.State);
            Assert.Equal(115, water.Waterline);
        });
    }

    [Theory]
    [InlineData("X2", 2, 0, false, 0x33, 0xBB)]
    [InlineData("X2", 2, 34, false, 0x33, 0x0B)]
    [InlineData("X2", 2, 35, false, 0x03, 0x0B)]
    [InlineData("X2", 2, 35, true, 0x03, 0x0B)]
    [InlineData("X2", 7, 35, false, 0x33, 0xBB)]
    [InlineData("X2", 8, 35, false, 0x33, 0xBB)]
    [InlineData("X1", 2, 35, false, 0x33, 0xBB)]
    [InlineData("X3", 2, 35, false, 0x33, 0xBB)]
    public void GigaRoomSamplesCompletedShutterAtEachGateAndSkipsWideStages(
        string game, int stage, int passes, bool reenter, int first, int second)
    {
        var player = PrepareGigaRoom(game, stage);
        T Spawn<T>() where T : Entity, new()
        {
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            actions[typeof(T).AssemblyQualifiedName!] = new(typeof(T)) { Called = true };
            var entity = engine.Entities.Create<T>().Target;
            entity.Spawn();
            entity.NotifySpawn();
            entity.PostSpawn();
            return entity;
        }
        var follow = Spawn<BackgroundFollow>();
        follow.TargetName = "shutter";
        var shutter = Spawn<BackgroundTransition>();
        shutter.Target = follow.TargetName;
        shutter.FirstX = 100;
        shutter.SecondX = 160;
        shutter.MaximumX = shutter.MaximumY = 256;
        void Pass()
        {
            follow.PreThink();
            follow.DoFrame();
            shutter.PreThink();
            shutter.DoFrame();
        }
        // A manually held camera is not a completed transition.
        if (passes == 0) follow.Change(default, BackgroundFollowMode.Hold);
        for (int i = 0; i < passes; i++) Pass();
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        Assert.Equal(passes != 34, follow.BackgroundVisible);
        VerifyGigaRoom(player, first, second, 0x33, visit =>
        {
            if (visit == 109 && reenter)
            {
                // $04:DD40 records a rejected right crossing. Returning to the
                // middle starts a hidden rise without releasing the previous hold.
                var origin = player.Origin;
                player.Origin = (160, 256);
                Pass();
                Assert.True(follow.BackgroundVisible);
                player.Origin = origin;
                Pass();
                Assert.False(follow.BackgroundVisible);
                Assert.True(follow.Rising);
            }
            else if (visit == 109 && passes != 0)
            {
                Pass();
                Assert.True(follow.BackgroundVisible);
            }
            if (visit == 123)
            {
                var origin = player.Origin;
                player.Origin = (99, 80);
                Pass();
                player.Origin = origin;
                Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
            }
        });
    }
}
