using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] X2CapsuleBounds(int effectiveLeft)
    {
        byte[] ram = new byte[X2SceneMemory.BytesPerFrame];
        void Word(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
        ram[0x1E59] = 2;
        Word(0x1E62, 2);
        Word(0x1E64, 8);
        Word(0x1E66, effectiveLeft);
        Word(0x1E68, 1408);
        Word(0x1E6A, 1024);
        Word(0x1E6C, 1024);
        Word(0x1E6E, 1280);
        Word(0x1E70, 1408);
        Word(0x1E78, 1024);
        Word(0x1E7E, 1024);
        Word(0x1E80, 96);
        Word(0x1E82, 128);
        Word(0x1E84, 128);
        Word(0x1E86, 128);
        return ram;
    }

    private CameraBoundsController PrepareX2CapsuleCamera(int effectiveLeft)
    {
        PrepareX2PaletteStage(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new XSharp.Engine.World.World(8, 8));
        var player = Target();
        player.Origin = (1562, 1163);
        engine.Camera.FocusOn = player;
        engine.Camera.SetOrigin((1536, 1152), false);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CameraBoundsController).AssemblyQualifiedName!] =
            new(typeof(CameraBoundsController)) { Called = true };
        var controller = engine.Entities.Create<CameraBoundsController>().Target;
        controller.ImportInitialState(X2CapsuleBounds(effectiveLeft));
        controller.BeforePlayerUpdate(player);
        return controller;
    }

    [Fact]
    public void X2CapsuleMovieCameraReplacesTheCheckpointAndItsPendingRequests()
    {
        var controller = PrepareX2CapsuleCamera(1280);
        controller.OnCameraConstraintsRequested(new Box(0, 512, 1024, 472));
        Assert.Same(controller, NativeCameraBoundsController.FindX2(engine));
        var ram = X2CapsuleBounds(1406);
        controller.RestoreMovie(ram);
        var effective = new X2CameraLimits(1406, 1408, 1024, 1024);
        var requested = effective with { MinX = 1280 };
        Assert.Equal(effective, controller.EffectiveBounds);
        Assert.Equal(requested, controller.RequestedBounds);
        Assert.Equal(new Box(1406, 1024, 258, 224), engine.CameraConstraintsBox);
        controller.OnCameraUpdated();
        Assert.Equal(effective, controller.EffectiveBounds);
        Assert.Equal(requested, controller.RequestedBounds);
        Assert.Throws<InvalidOperationException>(() => controller.ImportInitialState(ram));
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (capsule)", 1406, 1408, 1024, 1024, 1280)]
    [InlineData("Moth Stage (reaching the capsule)", 0, 768, 512, 760, 0)]
    [InlineData("Moth Stage (slope jumps)", 0, 2048, 760, 760, 0)]
    public void X2CapsuleCameraLoadsEffectiveAndRequestedEdgesFromTheInitialSample(string clip,
        int left, int right, int top, int bottom, int requestedLeft)
    {
        var controller = PrepareX2CapsuleCamera(1408);
        using var source = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!,
            clip, "scene-memory.bin"));
        var ram = new byte[X2SceneMemory.BytesPerFrame];
        source.ReadExactly(ram);
        controller.RestoreMovie(ram);
        Assert.Equal(new X2CameraLimits(left, right, top, bottom), controller.EffectiveBounds);
        Assert.Equal(new X2CameraLimits(requestedLeft, right, top, bottom), controller.RequestedBounds);
        Assert.Equal(new Box(left, top, right - left + 256, bottom - top + 224), engine.CameraConstraintsBox);
    }

    [Theory]
    [InlineData(1280)]
    [InlineData(1406)]
    public void X2CapsulePinsAndRestoresRequestedBoundsBeforeTheScrollPass(int effectiveLeft)
    {
        // Moth Stage (reaching the capsule), actor $4D at sample 448
        // and the retiring $5C at 846. Also exercise an unfinished edge.
        var controller = PrepareX2CapsuleCamera(effectiveLeft);
        var capsule = new ArmorCapsule { Game = OriginalGame.X2, CameraTarget = (1408, 1024) };
        void Invoke(string name) => typeof(ArmorCapsule).GetMethod(name,
            BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(capsule, null);
        var pinned = new X2CameraLimits(1408, 1408, 1024, 1024);
        var requested = pinned with { MinX = 1280 };
        Invoke("x2EnterCamera");
        Assert.Same(engine.Player, engine.Camera.FocusOn);
        Assert.Equal(pinned, controller.RequestedBounds);
        Assert.Equal(effectiveLeft, controller.EffectiveBounds.MinX);
        controller.OnCameraUpdated();
        Assert.Equal(pinned, controller.EffectiveBounds);

        engine.Player.Origin = (1562, 1183);
        controller.BeforePlayerUpdate(engine.Player);
        Invoke("x2ReleaseScene");
        Assert.Same(engine.Player, engine.Camera.FocusOn);
        Assert.Equal(requested, controller.RequestedBounds);
        Assert.Equal(pinned, controller.EffectiveBounds);
        controller.OnCameraUpdated();
        Assert.Equal(requested with { MinX = 1406 }, controller.EffectiveBounds);
        Assert.Equal(new Vector(1408, 1024), engine.Camera.LeftTop);
    }
}
