using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class RabbitRideArmorVisualTests
{
    private sealed class MetadataSheet : SpriteSheet
    {
        public override Frame AddFrame(Box boundingBox, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, boundingBox - boundingBox.Origin, hitbox, null, false);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void X2ObjectModuleBindsTheSuppliedAtlasInScriptImageOrder()
    {
        var module = typeof(RabbitRideArmor).Assembly;
        using var resource = module.GetManifestResourceStream(RabbitRideArmorVisuals.ResourceName);
        Assert.NotNull(resource);
        Assert.Equal("7F648E07BF486445978D0CD93B47B2837ABE96BEAC8830E7499B28897E10AB84",
            Convert.ToHexString(SHA256.HashData(resource)));
        Assert.DoesNotContain(RabbitRideArmorVisuals.ResourceName, typeof(SpriteSheet).Assembly.GetManifestResourceNames());

        using var sheet = new MetadataSheet();
        RabbitRideArmorVisuals.RegisterFrames(sheet);
        var sequence = Assert.Single(sheet.FrameSequences);
        Assert.Equal(RabbitRideArmorVisuals.SequenceName, sequence.Name);
        Assert.Equal(38, sequence.Count);
        Assert.Equal(RabbitRideArmorVisuals.FrameCount, sequence.Count);
        using var bindings = new MemoryStream();
        using var writer = new BinaryWriter(bindings);
        for (int i = 0; i < sequence.Count; i++)
        {
            var frame = sequence[i];
            var box = frame.SourceBox;
            Assert.Equal(i, frame.Index);
            Assert.InRange(box.Left.Floor(), 0, 1460 - box.Width.Floor());
            Assert.InRange(box.Top.Floor(), 0, 950 - box.Height.Floor());
            writer.Write(box.Left.Floor());
            writer.Write(box.Top.Floor());
            writer.Write(box.Width.Floor());
            writer.Write(box.Height.Floor());
            writer.Write(-frame.BoundingBox.Left.Floor());
            writer.Write(-frame.BoundingBox.Top.Floor());
        }
        Assert.Equal("1D92D3F9158658C0F6518C297AAD51FDC71F37D475F6C55332E4CA67BD06B2EB",
            Convert.ToHexString(SHA256.HashData(bindings.ToArray())));
        Assert.Equal(new RabbitRideArmorVisuals.Frame(8, 22, 62, 46, 38, 19), RabbitRideArmorVisuals.Idle);
        Assert.Equal(26, RabbitRideArmorVisuals.IdleImage);
    }

    [Fact]
    public void ThrustChangesOnlyTheBodyCropAndKeepsThePilotAndFeetAnchored()
    {
        using var sheet = new MetadataSheet();
        RabbitRideArmorVisuals.RegisterFrames(sheet);
        var sequence = sheet.GetFrameSequence(RabbitRideArmorVisuals.SequenceName);
        for (int image = 0; image < 36; image++)
        {
            Assert.Equal(image, RabbitRideArmorVisuals.FrameIndex(image, false));
            int thrust = RabbitRideArmorVisuals.FrameIndex(image, true);
            Assert.Equal(image switch { 12 => 36, 30 => 37, _ => image }, thrust);
            var still = sequence[image].BoundingBox;
            var lit = sequence[thrust].BoundingBox;
            Assert.Equal((still.Right, still.Top, still.Bottom), (lit.Right, lit.Top, lit.Bottom));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => RabbitRideArmorVisuals.FrameIndex(-1, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => RabbitRideArmorVisuals.FrameIndex(36, true));
    }

    [Fact]
    public void PaletteReadsBothSwatchRowsWithPitchAndLeavesTheOpaqueBackdropUnmapped()
    {
        const int pitch = (1460 + 8) * sizeof(int);
        var bytes = new byte[950 * pitch];
        for (int column = 0; column < 16; column++)
        {
            Put(column, 859, column == 0 ? RabbitRideArmorVisuals.BackgroundRgb : 0x102000 + column);
            Put(column, 920, column == 0 ? RabbitRideArmorVisuals.BackgroundRgb : 0x203000 + column);
        }
        var pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try
        {
            var texture = new Mock<ITexture>();
            texture.SetupGet(t => t.Width).Returns(1460);
            texture.SetupGet(t => t.Height).Returns(950);
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), pitch));
            var colors = RabbitRideArmorVisuals.ReadPalette(texture.Object);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
            Assert.Equal(31, colors.Length);
            Assert.Equal(Color.Transparent, colors[0]);
            for (int i = 1; i < 16; i++)
            {
                Assert.Equal(new Color(16, 32, i), colors[i]);
                Assert.Equal(new Color(32, 48, i), colors[i + 15]);
            }

            Put(0, 920, 0xFFFFFF);
            Assert.Throws<InvalidDataException>(() => RabbitRideArmorVisuals.ReadPalette(texture.Object));
            texture.Verify(t => t.UnlockRectangle(), Times.Exactly(2));
        }
        finally
        {
            pinned.Free();
        }

        void Put(int column, int y, int rgb)
            => BitConverter.TryWriteBytes(bytes.AsSpan(y * pitch + (78 + column * 7) * sizeof(int)), rgb | unchecked((int)0xFF000000));
    }

    private sealed class X2SourceFactAttribute : FactAttribute
    {
        public X2SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to verify Rabbit Ride Armor assembly bounds.";
        }
    }

    [X2SourceFact]
    public void TrimmedRightFacingCellsPreserveLeftFacingAssemblyBounds()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var (_, native) = SpriteExtractor.Frames(rom, 0x1E);
        using var sheet = new MetadataSheet();
        RabbitRideArmorVisuals.RegisterFrames(sheet);
        var sequence = sheet.GetFrameSequence(RabbitRideArmorVisuals.SequenceName);
        for (int image = 0; image < 36; image++)
        {
            var parts = native[image].Parts;
            var cell = sequence[image].BoundingBox;
            int topTrim = image switch
            {
                9 or 16 or 21 => 3,
                10 or 11 or 17 or 18 or 22 or 23 or >= 31 => 1,
                _ => 0
            };
            int rightTrim = image is <= 8 or >= 12 and <= 15 or 19 or 20 or >= 24 and <= 30 ? 2 : 0;
            Assert.Equal(parts.Min(p => p.X) + (image == 28 ? 1 : 0), -cell.Right.Floor());
            Assert.Equal(parts.Max(p => p.X + p.Size) - rightTrim, -cell.Left.Floor());
            Assert.Equal(parts.Min(p => p.Y) + topTrim, cell.Top.Floor());
            Assert.Equal(parts.Max(p => p.Y + p.Size) - (image == 26 ? 3 : 0), cell.Bottom.Floor());
        }
    }
}
