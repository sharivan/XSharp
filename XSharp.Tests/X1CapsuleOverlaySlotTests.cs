using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1CapsuleOverlayUsesTheReleasedEnemyFractionsThroughTheLastImage(bool native, bool outbound)
    {
        var scene = PrepareCapsuleEmission();
        var player = Target();
        player.Origin = (128.5, 191.125);
        player.Direction = Direction.RIGHT;
        scene.PlayerOwner = player;
        engine.UseOriginalObjectSlots = native;
        PrepareFacingSprite<X1ArmorCapsuleOverlayEffect>(X1CapsulePresentation.OverlayKey(ArmorParts.Legs), "Original", 31);
        var pool = native ? SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool : null;
        if (native)
        {
            SelectX1SlotResources(8, 2);
            var ram = new byte[8192];
            ram[0x0EA8 + 4] = 17;
            ram[0x0EA8 + 7] = 87;
            ram[0x0EA8 + 28] = 0xDA;
            pool!.RestoreVacantRecords(ram);
            Assert.True(pool.TryAllocate(9000, out _));
        }
        var boundary = outbound ? X1ArmorCapsuleAcquisitionControl.Boundary.CreateOutgoingOverlay
            : X1ArmorCapsuleAcquisitionControl.Boundary.CreateIncomingOverlay;
        scene.ApplyAcquisitionUpdate(new(boundary, []), [], ArmorParts.Legs, player.Origin, player.Direction, 0);
        var actor = Assert.Single(engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>());
        Assert.Equal(native ? 0x0EA8 : 0, actor.CameraEventSlotAddress);
        Assert.True(actor.InitializeInCurrentUpdate);
        FinishSpawn(actor);
        Assert.False(actor.Visible);
        Assert.Equal(X1ArmorCapsuleOverlayControl.Phase.StartAnimation, actor.ControlState!.Value.Phase);
        var expected = native ? new Vector(128.06640625, 127.33984375) : new Vector(128, 127);
        Assert.Equal(expected, actor.Origin);
        player.Origin = (96, 192);
        player.Direction = Direction.LEFT;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int visits = outbound ? 13 : 68;
        for (int visit = 1; visit <= visits; visit++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(actor);
            Assert.True(actor.Visible);
            Assert.False(actor.MarkedToRemove);
            Assert.Equal(Direction.RIGHT, actor.Direction);
            Assert.Equal(expected, actor.Origin);
            if (native)
            {
                int key = outbound || visit >= 30 ? 0x3C : 0x7C;
                Assert.Equal(key, pool!.ReadRetainedByte(actor.Index, 0x10));
                Assert.Equal(!outbound && visit is 64 or 65 ? 0x60 : 0x68, pool.ReadRetainedByte(actor.Index, 0x11));
            }
        }
        Assert.Equal(X1ArmorCapsuleOverlayControl.Phase.Retire, actor.ControlState!.Value.Phase);
        Assert.Equal(outbound ? 30 : 0, actor.CurrentAnimation.CurrentFrame);
        clock.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(actor);
        Assert.True(actor.MarkedToRemove);
        if (!native) return;
        Assert.True(pool!.TryAllocate(9001, out var slot));
        Assert.Equal(0x0EA8, slot.Address);
        Assert.Equal(expected, slot.ApplyFractions(new Vector(128, 127)));
        Assert.Equal(0x034E, pool.ReadRetainedWord(9001, 10));
        Assert.Equal(outbound ? 4 : 2, pool.ReadRetainedByte(9001, 19));
        Assert.Equal(outbound ? 0xB18A : 0xB17C, pool.ReadRetainedWord(9001, 20));
        Assert.Equal(outbound ? 0x0A35 : 0x0035, pool.ReadRetainedWord(9001, 22));
        Assert.Equal(0xDA, pool.ReadRetainedWord(9001, 28));
        Assert.Equal(0xB28F, pool.ReadRetainedWord(9001, 0x31));
        Assert.Equal(0x68, pool.ReadRetainedByte(9001, 0x34));
    }

    [Fact]
    public void X1CapsuleOverlayUsesEnemyDispatchOrderAndCannotBypassAnOccupiedBank()
    {
        var scene = PrepareCapsuleEmission();
        var player = Target();
        scene.PlayerOwner = player;
        PrepareFacingSprite<X1ArmorCapsuleOverlayEffect>(X1CapsulePresentation.OverlayKey(ArmorParts.Legs), "Original", 31);
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        for (int i = 0; i < 15; i++)
            Assert.True(bank.Pool.TryAllocate(9000 + i, out _));
        var owner = new ArmorCapsule { CameraEventSlotAddress = 0x0EA8 };
        Assert.False(X1CapsuleOverlaySlots.TryCreate(player, owner, X1CapsuleReward.Legs, false, out _));
        Assert.Empty(engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>());
        bank.Pool.Release(9000, (116.25, 109.5));
        Assert.True(X1CapsuleOverlaySlots.TryCreate(player, owner, X1CapsuleReward.Legs, false, out var child));
        Assert.False(child.Target.InitializeInCurrentUpdate);
        Assert.Equal(new Vector(116.25, 109.5), child.Target.Origin);
        child.Target.Spawn();
        child.Target.Kill();
        Assert.True(bank.Pool.TryAllocate(9100, out _));
        Assert.Equal(0x034E, bank.Pool.ReadRetainedWord(9100, 10));
        Assert.Equal(116, bank.Pool.ReadRetainedWord(9100, 5));
        Assert.Equal(109, bank.Pool.ReadRetainedWord(9100, 8));
    }
}
