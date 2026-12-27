using System.Reflection;
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1HologramStartsOnItsOwnEnemyVisit(bool native, bool earlier)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = native;
        PrepareFacingSprite<X1ArmorCapsuleHologramEffect>(X1CapsulePresentation.HologramKey, "Original", 11);
        var owner = new ArmorCapsule { Origin = (112.5, 96.75) };
        var pool = native ? SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool : null;
        if (native)
        {
            SelectX1SlotResources(8, 2);
            int body = earlier ? 1 : 0;
            var ram = new byte[8192];
            int child = 0x0E68 + (1 - body) * 64;
            ram[child + 4] = 17;
            ram[child + 7] = 87;
            pool!.RestoreVacantRecords(ram);
            Assert.True(pool.TryAllocateAt(9000, body, out var slot));
            owner.CameraEventSlotAddress = slot.Address;
        }

        Assert.True(X1CapsuleSceneSlots.TryCreateHologram(owner, 8, out var reference));
        var light = reference.Target;
        Assert.Equal(!earlier, light.InitializeInCurrentUpdate);
        Assert.Equal(native ? earlier ? 0x0E68 : 0x0EA8 : 0, light.CameraEventSlotAddress);
        var messages = new List<byte>();
        light.NativeRequest += (_, update) =>
        {
            if (update.DialogueMessage is byte id) messages.Add(id);
        };
        light.Spawn();
        engine.spawnedEntities.Remove(light);
        FinishSpawn(light);
        Assert.Equal(native ? new Vector(112.06640625, 106.33984375) : new Vector(112, 106), light.Origin);
        Assert.False(light.Visible);
        Assert.Equal(X1ArmorCapsuleHologramControl.Phase.MaterializeStart, light.ControlState!.Value.Phase);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 37; visit++)
        {
            Assert.Empty(messages);
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(light);
            if (visit == 1)
            {
                Assert.Equal(6, light.ControlState!.Value.AnimationRemaining);
                Assert.Equal(6, light.CurrentAnimation.CurrentFrame);
                Assert.True(light.Visible);
            }
        }
        Assert.Equal((byte)11, Assert.Single(messages));
        Assert.Equal(2, light.ControlState!.Value.BlinkRemaining);
        light.Kill();
        if (!native) return;
        Assert.Equal(14, pool!.FreeCount);
        Assert.True(pool.TryAllocate(9001, out var reused));
        Assert.Equal(new Vector(0.06640625, 0.33984375), reused.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(0x005C, pool.ReadRetainedWord(9001, 10));
        Assert.Equal(0x28, pool.ReadRetainedByte(9001, 0x11));
        Assert.Equal(0xE365, pool.ReadRetainedWord(9001, 20));
        Assert.Equal(0xB307, pool.ReadRetainedWord(9001, 0x31));
    }

    [Fact]
    public void X1HologramAndPortraitShareTheLimitedSceneBank()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<X1ArmorCapsuleHologramEffect>(X1CapsulePresentation.HologramKey, "Original", 11);
        SelectX1SlotResources(8, 2);
        var portrait = typeof(X1CapsulePortraitHUD);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[portrait.AssemblyQualifiedName!] = new(portrait) { Called = true };
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        var ram = new byte[8192];
        ram[0x0EE8 + 4] = 124;
        ram[0x0EE8 + 7] = 189;
        pool.RestoreVacantRecords(ram);
        for (int i = 0; i < 15; ++i)
            Assert.True(pool.TryAllocate(9000 + i, out _));
        var owner = new ArmorCapsule { Origin = (128, 100), CameraEventSlotAddress = 0x0E68 };
        Assert.False(X1CapsuleSceneSlots.TryCreateHologram(owner, 8, out _));
        pool.Release(9001, Vector.NULL_VECTOR);
        Assert.True(X1CapsuleSceneSlots.TryCreateHologram(owner, 8, out var reference));
        var light = reference.Target;
        Assert.False(X1CapsuleSceneSlots.TryCreatePortrait(light, null, out _));
        pool.Release(9002, (0.484375, 0.73828125));
        Assert.True(X1CapsuleSceneSlots.TryCreatePortrait(light, null, out var face));
        Assert.True(face.Target.InitializeInCurrentUpdate);
        Assert.Equal(0x0EE8, face.Target.CameraEventSlotAddress);
        face.Target.Spawn();
        engine.spawnedEntities.Remove(face.Target);
        FinishSpawn(face.Target);
        Assert.False(face.Target.Visible);
        Assert.Equal(Direction.LEFT, face.Target.Direction);
        Assert.Equal(X1ArmorCapsuleHologramControl.Phase.PortraitStart, face.Target.ControlState!.Value.Phase);
        face.Target.Origin = (8, 8);
        face.Target.Kill();
        Assert.True(pool.TryAllocate(9020, out var reused));
        Assert.Equal(0x015C, pool.ReadRetainedWord(9020, 10));
        Assert.Equal(0x28, pool.ReadRetainedByte(9020, 0x11));
        Assert.Equal(new Vector(0.484375, 0.73828125), reused.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(engine.Camera.Left.Floor() + 192, pool.ReadRetainedWord(9020, 5));
        Assert.Equal(engine.Camera.Top.Floor() + 56, pool.ReadRetainedWord(9020, 8));
    }

    [Fact]
    public void X1CapsuleWindowWaitsForTheHologramImageTransferOnBirth()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<X1CapsuleDialogueHUD>(X1CapsuleDialoguePresentation.Key, "Dialogue", 1);
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Capsules");
        using var manifest = File.OpenRead(Path.Combine(root, "ArmorCapsuleDialogueX1.json"));
        var data = X1CapsuleDialoguePresentation.Read(manifest,
            File.ReadAllBytes(Path.Combine(root, "ArmorCapsuleFontX1.bin")),
            File.ReadAllBytes(Path.Combine(root, "ArmorCapsuleTextPaletteX1.bin")));
        var prepared = (ConditionalWeakTable<BaseEngine, X1CapsuleDialoguePresentation.Data>)
            typeof(X1CapsuleDialoguePresentation).GetField("prepared", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
        prepared.Remove(engine);
        prepared.Add(engine, data);
        Assert.True(X1CapsuleEffectSlots.TryOpenWindow(8, 11, out var reference));
        var panel = reference.Target;
        panel.Spawn();
        engine.spawnedEntities.Remove(panel);
        FinishSpawn(panel);
        Assert.Equal(X1CapsuleDialogueWindowControl.Phase.WaitForResources, panel.WindowState!.Value.Phase);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        foreach (var phase in new[] { X1CapsuleDialogueWindowControl.Phase.Initialize,
            X1CapsuleDialogueWindowControl.Phase.Opening, X1CapsuleDialogueWindowControl.Phase.Opening })
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(panel);
            Assert.Equal(phase, panel.WindowState!.Value.Phase);
        }
        Assert.Equal(1, panel.WindowState!.Value.HalfWidth);
        Assert.Equal(1, panel.WindowState!.Value.HalfHeight);
    }
}
