using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using WorldControl = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ArmorCapsule PrepareMothCapsule(bool limited)
    {
        PrepareX2PaletteStage(limited);
        PrepareFacingSprite<ArmorCapsule>(X2CapsulePresentation.BodyKey, "Original", 14);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(CapsuleSolid), typeof(X2CapsulePlayerScene) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var capsule = engine.Entities.Create<ArmorCapsule>(new
        {
            Game = OriginalGame.X2, Part = ArmorParts.Body, Origin = new Vector(1600, 1154),
            CameraTarget = (Vector?)new Vector(1408, 1024)
        }).Target;
        capsule.Place();
        Assert.False(capsule.Alive || capsule.Spawning);
        engine.Camera.SetOrigin(1536, 1152, false);
        Target().Origin = (1562, 1183);
        return capsule;
    }

    // Sparse fields from Moth Stage (capsule) sample zero. The second route
    // exercises a different slot and the last cell shared with image 9.
    private static byte[] OpenMothCapsule(int slot = 0xD18, int entry = 0, byte remaining = 6)
    {
        var ram = new byte[8192];
        ram[0x1FAD] = 1;
        var row = ram.AsSpan(slot, 64);
        row[0] = 1;
        row[1] = 2;
        row[2] = 6;
        row[3] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(row[5..], 1600);
        row[7] = 192;
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 1154);
        row[10] = 0x4D;
        row[15] = entry == 3 ? (byte)0x88 : (byte)8;
        row[16] = row[22] = 0x88;
        row[19] = remaining;
        BinaryPrimitives.WriteUInt16LittleEndian(row[20..], (ushort)(0xD78A + 3 * entry));
        row[23] = entry switch { 0 => (byte)10, 2 => (byte)11, _ => (byte)9 };
        return ram;
    }

    [Theory]
    [InlineData(false, 0xD18, 0, 6, 10, 9)]
    [InlineData(true, 0xD18, 0, 6, 10, 9)]
    [InlineData(true, 0xD58, 1, 1, 9, 11)]
    [InlineData(false, 0x1098, 3, 9, 9, 10)]
    public void X2CapsuleImportResumesTheOpenCellAndSolidsWithoutReplayingDialogue(
        bool limited, int slot, int entry, byte remaining, int image, int nextImage)
    {
        var capsule = PrepareMothCapsule(limited);
        var ram = OpenMothCapsule(slot, entry, remaining);
        engine.RestoreOpenX2Capsule(ram);
        Assert.True(capsule.Alive && capsule.Visible);
        Assert.False(capsule.Animating);
        Assert.Equal(new Vector(1600, 1154.75), capsule.Origin);
        Assert.Equal(capsule.Origin, capsule.LastOrigin);
        Assert.Equal(new Vector(1600, 1154), capsule.ProximitySpawnOrigin);
        Assert.Equal(WorldControl.Phase.Open, capsule.X2ControlState!.Value.Phase);
        Assert.Equal(entry, capsule.X2ControlState.Value.Entry);
        Assert.Equal(remaining, capsule.X2ControlState.Value.AnimationRemaining);
        Assert.Equal(image, capsule.CurrentAnimation.CurrentFrame);
        var solids = capsule.Childs.OfType<CapsuleSolid>().ToArray();
        Assert.Equal(2, solids.Length);
        Assert.All(solids, solid =>
        {
            Assert.True(solid.Alive);
            Assert.Equal(capsule.PixelOrigin, solid.Origin);
            Assert.Equal(solid.Origin, solid.LastOrigin);
        });
        Assert.Contains(solids, solid => solid.Bounds == new Box(-18, 28, 36, 20));

        engine.RestartImportedCameraEvents([]);
        for (int i = 1; i <= remaining; i++)
        {
            TickImportedCapsule(capsule);
            Assert.Equal(i == remaining ? nextImage : image, capsule.CurrentAnimation.CurrentFrame);
            Assert.Equal(i == remaining ? 10 : remaining - i, capsule.X2ControlState.Value.AnimationRemaining);
            Assert.Equal(WorldControl.Phase.Open, capsule.X2ControlState.Value.Phase);
            Assert.False(capsule.PlayerControlled || capsule.Acquiring);
            Assert.Null(capsule.X2PlayerScene);
        }
        Assert.Equal(2, engine.Entities.OfType<CapsuleSolid>().Count());
    }

    private void TickImportedCapsule(ArmorCapsule capsule)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        capsule.PreThink();
        capsule.DoFrame();
        capsule.PostThink();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 8)]
    [InlineData(3, 0)]
    [InlineData(5, 0)]
    [InlineData(8, 0)]
    [InlineData(10, 0x5C)]
    [InlineData(15, 0x88)]
    [InlineData(19, 0)]
    [InlineData(19, 11)]
    [InlineData(20, 0x8B)]
    [InlineData(20, 0x96)]
    [InlineData(23, 9)]
    public void X2CapsuleImportRejectsUnrelatedOrInconsistentRecords(int offset, byte value)
    {
        var capsule = PrepareMothCapsule(true);
        var ram = OpenMothCapsule();
        ram[0xD18 + offset] = value;
        engine.RestoreOpenX2Capsule(ram);
        Assert.False(capsule.Alive || capsule.Spawning);
        Assert.Null(capsule.X2ControlState);
        Assert.Empty(capsule.Childs);
    }

    [Fact]
    public void X2CapsuleImportDoesNotStealAnActiveHologramOrScript()
    {
        var capsule = PrepareMothCapsule(true);
        var ram = OpenMothCapsule();
        ram[0xD58] = 1;
        ram[0xD62] = 0x5C;
        engine.RestoreOpenX2Capsule(ram);
        Assert.Null(capsule.X2ControlState);
        ram[0xD58] = 0;
        ram[0x1F63] = 0x14;
        engine.RestoreOpenX2Capsule(ram);
        Assert.Null(capsule.X2ControlState);
    }
}
