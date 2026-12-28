using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (ShaftLift Lift, Player Player) PrepareShaftLift(int stage, int id, int parameter, int x, int y)
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<ShaftLift>(nameof(ShaftLift), "Hornet", 3);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        var alternate = sheet.AddFrameSquence("Beetle");
        for (int i = 0; i < 3; i++) alternate.Add(sheet.GetFrameSequence("Hornet")[i]);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)stage);
        var player = Target();
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = new Vector(x + 48.25, y - 15 + 0.5);
        engine.Camera.SetOrigin(x + 48, y - 48, false);
        var lift = Assert.IsType<ShaftLift>(engine.AddObjectEvent((ushort)id, (ushort)parameter, new Vector(x, y)));
        Assert.True(lift.UseX3CameraEventSlot);
        Assert.False(lift.KillOnOffscreen);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(lift.Spawning);
        Assert.Equal(0x0D18, lift.CameraEventSlotAddress);
        Assert.Equal(14, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
        FinishSpawn(lift);
        Assert.Equal(x, lift.ProximitySpawnOrigin.X.Floor());
        Assert.Equal(new Vector(x + 48, y), lift.Origin);
        Assert.Equal(96, lift.Hitbox.Width.Floor());
        Assert.Equal(y - 2, lift.Hitbox.Top.Floor());
        Assert.Equal((byte)2, lift.OriginalObjectPriority);
        Assert.Equal((byte)(stage == 3 ? 4 : 6), lift.OriginalObjectPalette);
        Assert.Equal((byte)10, lift.ReleasedQueue);
        Assert.False(lift.Visible);
        TickShaftLift(lift);
        Assert.Equal(ShaftLift.Phase.Waiting, lift.State);
        Assert.False(lift.Visible);
        return (lift, player);
    }

    private static void TickShaftLift(ShaftLift lift)
    {
        lift.PreThink();
        lift.DoFrame();
    }

    [Theory]
    [InlineData(1, 0x05, 0x00, 1104, 1198, 688, 1021)]
    [InlineData(3, 0x19, 0x11, 4432, 2464, 1472, 1985)]
    public void X3ShaftLiftRegistersAtTheEventColumnAndCarriesXToTheUpperStop(
        int stage, int id, int parameter, int x, int y, int stop, int steps)
    {
        var (lift, player) = PrepareShaftLift(stage, id, parameter, x, y);
        var start = player.Origin;
        player.Origin -= (55, 0);
        TickShaftLift(lift);
        Assert.True(lift.Visible);
        Assert.Equal(ShaftLift.Phase.Waiting, lift.State);
        player.Origin = start;
        TickShaftLift(lift);
        Assert.Equal(ShaftLift.Phase.Rising, lift.State);
        Assert.Equal(0, lift.CurrentAnimation.CurrentFrame);
        Assert.Equal(y, lift.Origin.Y.Floor());

        for (int i = 1; i <= steps; i++)
        {
            engine.Camera.SetOrigin(x + 48, lift.Origin.Y - 48, false);
            TickShaftLift(lift);
            Assert.Equal(ShaftLift.Phase.Rising, lift.State);
            Assert.Equal(FixedSingle.FromSubpixels(y * 256 - i * 128), lift.Origin.Y);
            Assert.Equal(start - (0, i / 2), player.Origin);
            Assert.Equal((i & 3) == 3 ? 1 : i & 3, lift.CurrentAnimation.CurrentFrame);
            Assert.True(lift.Visible);
        }

        for (int i = 0; i <= 40; i++)
        {
            TickShaftLift(lift);
            int integer = (i == 40 || (i & 1) == 1) ? stop - 3 : stop - 1;
            Assert.Equal(i == 40 ? ShaftLift.Phase.Stopped : ShaftLift.Phase.Shaking, lift.State);
            Assert.Equal(40 - i, lift.Delay);
            Assert.Equal(FixedSingle.FromSubpixels(integer * 256 + 128), lift.Origin.Y);
            Assert.Equal(start + (0, integer - y), player.Origin);
            Assert.Equal(2, lift.CurrentAnimation.CurrentFrame);
        }

        TickShaftLift(lift);
        Assert.Equal(ShaftLift.Phase.Stopped, lift.State);
        Assert.False(lift.MarkedToRemove);
        Assert.True(lift.Visible);

        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            engine.CurrentResourceState with { ObjectTile = 2 });
        TickShaftLift(lift);
        Assert.False(lift.MarkedToRemove);
        TickShaftLift(lift);
        Assert.True(lift.MarkedToRemove || !lift.Alive);
        Assert.Equal(Direction.NONE, lift.GetPlayerSolidContact(player).BlockingSides);
    }

    [Theory]
    [InlineData(54, -15, false, Direction.DOWN)]
    [InlineData(-55, -15, false, Direction.NONE)]
    [InlineData(0, -16, true, Direction.NONE)]
    [InlineData(0, -15, true, Direction.DOWN)]
    [InlineData(0, -8, false, Direction.RIGHT)]
    [InlineData(-54, 20, false, Direction.RIGHT)]
    [InlineData(0, 45, false, Direction.UP)]
    public void X3ShaftLiftOnlyBoardsOnTop(int dx, int dy, bool dash, Direction side)
    {
        Assert.Equal(side, X3VerticalLiftControl.ShaftContact(dx, dy + (dash ? 5 : -1), dash).Side);
    }

    [Theory]
    [InlineData(900, ShaftLift.Phase.Rising)]
    [InlineData(1024, ShaftLift.Phase.Returning)]
    public void X3ShaftLiftWaitsForTheCameraBeforeReappearing(int top, ShaftLift.Phase expected)
    {
        var (lift, player) = PrepareShaftLift(1, 5, 0, 1104, 1198);
        TickShaftLift(lift);
        player.Origin -= (120, 0);
        engine.Camera.SetOrigin(1152, 1280, false);
        for (int i = 0; i < 200 && lift.State == ShaftLift.Phase.Rising; i++) TickShaftLift(lift);
        Assert.Equal(ShaftLift.Phase.Hidden, lift.State);
        engine.Camera.SetOrigin(1152, top + 128, false);
        Assert.Equal(top, engine.Camera.Top.Floor());
        for (int i = 96; i > 0; i--)
        {
            Assert.False(lift.Visible);
            Assert.Equal(i, lift.Delay);
            TickShaftLift(lift);
        }
        Assert.Equal(expected, lift.State);
        Assert.Equal(top + 256, lift.Origin.Y.Floor());
        Assert.False(lift.Visible);
        if (expected != ShaftLift.Phase.Returning) return;
        for (int i = 0; i < 240 && lift.State != ShaftLift.Phase.Waiting; i++) TickShaftLift(lift);
        Assert.Equal(ShaftLift.Phase.Waiting, lift.State);
        Assert.Equal(1196, lift.Origin.Y.Floor());
        Assert.True(lift.Visible);
    }
}
