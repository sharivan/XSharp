#nullable enable
using SharpDX.Direct3D9;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Graphics.X1;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class Dx9SpriteImageTests
{
    [Fact]
    public void FrostShieldUsesAnchoredWeaponPixelsFromTheMovie()
    {
        WithProjectile("FrostShield", 63, check =>
        {
            // Frost Shield.bk2, BSNESv115+, with the rightward shot flip undone.
            check(6, "AFC80E5D0FDC012837B9D2B75500D88141FD4392740CF7DBA9A4F15EB8136270");
            check(0, "1080B9358AEBC5BA417A7402B8348059DAF4C9FBB3A4C743600B2AEE8F2A4F39");
            // Preserve the original movie's sampled body, then include the three
            // exhaust OBJs starting at x = 8 in the independent full-frame digest.
            check(14, "52930367DF365D5B4D95637EE5E0C1B107B8FD6D5598328DAC39F0342ED55849", 8);
            check(14, "5D9986178306965B9D5E22B825805842F1902B6399A542A2D35B46B85EF45B06");
            check(24, "45D7C907CE4EC49199E439A78EFF2CEAC7566A782222482082CE5A0DB7189B49");
            // Charged selectors 14 and 15 depend on the upload from image 43.
            check(12, "3E539802D333C41B8DB287B55E59AFE16E125102EC2C18B57A3EE075CDEA1A9B");
            check(23, "B29ACF227013B28B970C160206BB01E9DBE0E87B4F3D450E0E34E18FA13A1592");
            check(41, "B4ECD77E3D76D60A0C8007D19859976086220741E120A314699A9B15E66D9BE5");
            check(42, "31FA6FFD725B767B2991E6BEE8E670803034BE5537CBB83AE5FDF8D94B7DC143");
            check(43, "FCAD3FBC957DE2FA05C0886979A7DC9DE42A4D94B650790AA00845CFD86D485A");
            check(44, "4758F7D06EF74D28ABB9B26DE67DC9761455A0BD0A160DB2F335A7A7B39580FB");
            check(50, "DC70BFD45211B635077476A34FFDDE091C6937904F9B0E8EEC5943DCD07F2AC6");
            check(51, "F8786E2E4F17BE5CFE1B745A9AEEC2031DD9755312D307B14497E0377B0D5E82");
            check(52, "2E7C47A2C0A6958FB1F63FEB879D85E53132814B616553F51C7F5547C4AFF6B6");
            check(53, "6C63C69F98F0CFF73E75727DE913E040108941BCBCDF9F7991971184EBC3A91D");
        });
    }

    [Fact]
    public void GravityWellKeepsTheCoreBetweenExpansionAndTheActiveField()
    {
        WithProjectile("GravityWell", 31, check =>
        {
            check(0, "71E58FBB2DBF021D64D9D486BA1BDB793849275D75A2EB4854E65E3AE699D629");
            check(14, "EC69794F22A2857D863480FE038E6C0800D984ED2EE19027EE8E16A9D02A9534");
            check(15, "861D65D05EC8D69BB1584E9CD69262B72EA27D0CE4EA0521CFD6610E8E561E9A");
            check(21, "7DF00AA0E8ABAA16DF2C11F406929E00007CA4E64304BDA6E2C43C66D2E40983");
            check(22, "0ACB5D43808212F9D01D781B34D32053AA625166ACB2C469A860E8E8A2F06C5C");
            check(25, "FEB346B94DAC66BD6227A4E49750A77433AFA685B0DC46C1AD82B2552F4A3B4C");
            check(28, "0199A60A78EC253B442D58FD65886E918EBFE9D59AD3F5B34CE1112BFBF9FC2F");
        });
    }

    private delegate void CheckProjectile(int index, string expected, int rightExclusive = int.MaxValue);

    private static void WithProjectile(string weapon, int count, Action<CheckProjectile> verify)
    {
        WithDevice((engine, device) =>
        {
            using var sheet = engine.NewSheet();
            using var stream = typeof(Dx9SpriteImageTests).Assembly.GetManifestResourceStream($"Weapons/X3/{weapon}.bin");
            Assert.NotNull(stream);
            engine.UploadObjectGroup(sheet, NativeObjectArt.ReadProjectile(stream, count));
            var sequence = sheet.GetFrameSequence("Original");
            Assert.Equal(count, sequence.Count);
            // Hash opaque texels at their actor-relative coordinates in RGB555.
            verify(Check);
            void Check(int index, string expected, int rightExclusive)
            {
                var frame = sequence[index];
                var box = frame.BoundingBox;
                var texture = (DX9Texture) frame.Texture;
                using var source = texture.GetSurfaceLevel(0);
                using var readback = Surface.CreateOffscreenPlain(device, texture.Width, texture.Height, SharpDX.Direct3D9.Format.A8R8G8B8, Pool.SystemMemory);
                Surface.FromSurface(readback, source, Filter.None, 0);
                var data = readback.LockRectangle(LockFlags.ReadOnly);
                try
                {
                    using var pixels = new MemoryStream();
                    for (int y = 0; y < box.Height.Floor(); y++)
                    for (int x = 0; x < box.Width.Floor() && x + box.Left.Floor() < rightExclusive; x++)
                    {
                        int pixel = Marshal.ReadInt32(data.DataPointer + y * data.Pitch + x * 4);
                        if ((pixel >> 24) == 0) continue;
                        pixels.WriteByte(unchecked((byte)(x + box.Left.Floor())));
                        pixels.WriteByte(unchecked((byte)(y + box.Top.Floor())));
                        pixels.WriteByte((byte)((pixel >> 19) & 31));
                        pixels.WriteByte((byte)((pixel >> 11) & 31));
                        pixels.WriteByte((byte)((pixel >> 3) & 31));
                    }
                    Assert.Equal(expected, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels.ToArray())));
                }
                finally { readback.UnlockRectangle(); }
            }
        });
    }

    [Fact]
    public void IntroCarrierClampKeepsTenIndexedPosesAtTheCarrierPivot()
    {
        WithDevice((engine, device) =>
        {
            var definition = RoadAttackerClamp.Data;
            var assembly = definition.ActorType.Assembly;
            using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Assets.Enemies.RoadAttackerClamp.png")!;
            using var bitmap = new System.Drawing.Bitmap(stream);
            var colors = definition.Art.Palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
            colors[0] = Color.Transparent;
            using var texture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
            using var palette = engine.NewPalette(texture, colors.Length);
            for (int i = 0; i < colors.Length; i++)
                palette.SetColor(texture, i, colors[i]);
            using var sheet = engine.NewSheet();
            sheet.CurrentPalette = palette;
            sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(assembly, "Enemies.RoadAttackerClamp.png");
            XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, definition);
            sheet.ReleaseCurrentTexture();

            var poses = sheet.GetFrameSequence("Original");
            int[] counts = [2060, 2132, 2204, 2294, 2348, 2330, 2348, 2348, 2348, 2348];
            Assert.Equal(counts.Length, poses.Count);
            for (int i = 0; i < poses.Count; i++)
            {
                var frame = poses[i];
                var source = definition.Art.Frames[i];
                Assert.Equal(-40, frame.BoundingBox.Left.Floor());
                Assert.Equal(-32, frame.BoundingBox.Top.Floor());
                Assert.Equal(96, frame.BoundingBox.Width.Floor());
                Assert.Equal(source.Height, frame.BoundingBox.Height.Floor());
                var data = frame.Texture.LockRectangle();
                try
                {
                    int opaque = 0;
                    for (int y = 0; y < source.Height; y++)
                    for (int x = 0; x < source.Width; x++)
                    {
                        var pixel = bitmap.GetPixel(source.Left + x, source.Top + y);
                        int index = Marshal.ReadByte(data.DataPointer + y * data.Pitch + x);
                        Assert.Equal(pixel.A == 0 ? Color.Transparent : Color.FromBgra(pixel.ToArgb()), colors[index]);
                        if (index != 0) opaque++;
                    }
                    Assert.Equal(counts[i], opaque);
                }
                finally { frame.Texture.UnlockRectangle(); }
            }
        });
    }

    [Fact]
    public void IntroGripMatchesNativeHelmetHighlights()
    {
        WithDevice((engine, device) =>
        {
            var colors = XSharp.Engine.Entities.Player.PALETTE;
            using var texture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
            using var palette = engine.NewPalette(texture, colors.Length);
            for (int i = 0; i < colors.Length; ++i)
                palette.SetColor(texture, i, colors[i]);
            using var sheet = engine.NewSheet();
            sheet.CurrentPalette = palette;
            sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
            IntroPortraitArt.AddPlayerFrames(sheet);
            sheet.ReleaseCurrentTexture();
            var grip = sheet.GetFrameSequence("Rescue")[4].Texture;
            var data = grip.LockRectangle();
            try
            {
                Assert.Equal(5, Marshal.ReadByte(data.DataPointer + data.Pitch + 5));
                Assert.Equal(5, Marshal.ReadByte(data.DataPointer + data.Pitch + 6));
                Assert.Equal(7, Marshal.ReadByte(data.DataPointer + data.Pitch * 2 + 4));
                Assert.Equal(7, Marshal.ReadByte(data.DataPointer + data.Pitch * 2 + 5));
            }
            finally { grip.UnlockRectangle(); }
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RoadAttackerPassengerRetainsIntroPosesAndShotsWithoutSheetBackground(bool support)
    {
        WithDevice((engine, device) =>
        {
            var assembly = typeof(RoadAttackerPassenger).Assembly;
            string path = support ? "Sprites.NPC.zero.png" : "Sprites.Enemies.Bosses.X1.Vile.png";
            using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Assets.{path}")!;
            using var bitmap = new System.Drawing.Bitmap(stream);
            var background = bitmap.GetPixel(0, 0);
            var colors = support ? ZeroX1Art.Colors : RoadAttackerPassenger.Colors;
            using var texture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
            using var palette = engine.NewPalette(texture, colors.Length);
            for (int i = 0; i < colors.Length; i++)
                palette.SetColor(texture, i, colors[i]);
            using var sheet = engine.NewSheet();
            sheet.CurrentPalette = palette;
            sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(assembly, path);
            if (support)
            {
                ZeroX1Art.AddFrames(sheet);
                sheet.ReleaseCurrentTexture();
                var frames = sheet.GetFrameSequence("Zero");
                Assert.Equal(6, frames.Count);
                Check(frames[0], (189, 16, 28, 44));
                Check(frames[1], (291, 17, 28, 43));
                Check(frames[2], (331, 16, 37, 44));
                Check(frames[3], (220, 80, 57, 38));
                Check(frames[4], (159, 144, 34, 40));
                Check(frames[5], (199, 129, 25, 54));
                var blast = sheet.GetFrameSequence("Blast");
                Assert.Equal(7, blast.Count);
                Check(blast[0], (66, 285, 16, 14));
                Check(blast[1], (88, 280, 24, 24));
                Check(blast[2], (118, 286, 28, 12));
                Check(blast[3], (152, 288, 32, 8));
                Check(blast[4], (193, 281, 40, 19));
                Check(blast[5], (239, 286, 38, 12));
                Check(blast[6], (283, 281, 36, 22));
                return;
            }
            RoadAttackerPassenger.AddFrames(sheet);
            sheet.ReleaseCurrentTexture();

            var poses = sheet.GetFrameSequence("Original");
            // The duplicates on the second idle row match the standing and first contact poses.
            (int X, int Y, int Width, int Height)[] crops =
            [
                (68, 240, 55, 56), (8, 376, 55, 67), (128, 241, 55, 55), (188, 242, 55, 54),
                (248, 243, 55, 53), (139, 385, 55, 58), (8, 306, 55, 60), (68, 307, 55, 59),
                (128, 309, 55, 57), (188, 307, 55, 59), (248, 306, 55, 60), (308, 307, 55, 59),
                (368, 309, 55, 57), (428, 307, 55, 59), (10, 453, 55, 55), (70, 454, 55, 54),
                (130, 456, 55, 52), (15, 519, 47, 55), (67, 518, 75, 56), (147, 518, 81, 56),
                (17, 585, 44, 51), (66, 584, 75, 52), (146, 584, 82, 52),
                (71, 650, 78, 52), (154, 646, 78, 56),
                (15, 859, 52, 56), (72, 860, 47, 55), (124, 859, 47, 56),
                (178, 848, 47, 67), (230, 848, 51, 67)
            ];
            Assert.Equal(crops.Length, poses.Count);
            for (int i = 0; i < crops.Length; i++)
                Check(poses[i], crops[i]);
            var stun = sheet.GetFrameSequence("Stun");
            Assert.Equal(2, stun.Count);
            Check(sheet.GetFrameSequence("Muzzle")[0], (413, 987, 16, 15));
            Check(stun[0], (432, 988, 13, 13));
            Check(stun[1], (449, 990, 9, 9));
            var shock = sheet.GetFrameSequence("Shock");
            Assert.Equal(3, shock.Count);
            Check(shock[0], (414, 1008, 8, 8));
            Check(shock[1], (434, 1008, 8, 8));
            Check(shock[2], (424, 1008, 8, 8));

            void Check(SpriteSheet.Frame frame, (int X, int Y, int Width, int Height) crop)
            {
                var (left, top, width, height) = crop;
                Assert.Equal(width, frame.BoundingBox.Width.Floor());
                Assert.Equal(height, frame.BoundingBox.Height.Floor());
                var data = frame.Texture.LockRectangle();
                try
                {
                    for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        var pixel = bitmap.GetPixel(left + x, top + y);
                        int index = Marshal.ReadByte(data.DataPointer + y * data.Pitch + x);
                        // The three shock cells have their own dark blue backdrop.
                        bool key = pixel == background || !support && top == 1008 && pixel.ToArgb() == unchecked((int)0xFF384058);
                        Assert.Equal(key ? Color.Transparent : Color.FromBgra(pixel.ToArgb()), colors[index]);
                    }
                }
                finally { frame.Texture.UnlockRectangle(); }
            }
        });
    }

    [Theory]
    [InlineData("X1")]
    [InlineData("X2")]
    public void NativeCapsuleCelebrationLayersPreserveAllPixelsAndOrigins(string game)
    {
        WithDevice((engine, device) =>
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/CapsuleCelebration" + game);
            var atlas = System.Text.Json.JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(File.ReadAllText(path + ".json"))!;
            X3CapsulePresentation.ValidatePlayer(atlas, game);
            using var bitmap = new System.Drawing.Bitmap(path + ".png");
            var colors = XSharp.Engine.Entities.Player.PALETTE;
            using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
            using var palette = engine.NewPalette(paletteTexture, colors.Length);
            for (int i = 0; i < colors.Length; i++) palette.SetColor(paletteTexture, i, colors[i]);
            using var sheet = engine.NewSheet(); sheet.CurrentPalette = palette;
            using var input = File.OpenRead(path + ".png");
            sheet.CurrentTexture = engine.CreateImageTextureFromStream(input);
            foreach (var source in atlas.Frames)
            {
                var sequence = sheet.GetFrameSequence("Original") ?? sheet.AddFrameSquence("Original");
                var frame = sequence.AddFrame(source.Origin[0], source.Origin[1], source.Left, source.Top, source.Width, source.Height, 1);
                Assert.Equal(-source.Origin[0], frame.BoundingBox.Left.Floor());
                Assert.Equal(-source.Origin[1], frame.BoundingBox.Top.Floor());
                var data = frame.Texture.LockRectangle();
                try
                {
                    int opaque = 0;
                    for (int y = 0; y < source.Height; y++) for (int x = 0; x < source.Width; x++)
                    {
                        var pixel = bitmap.GetPixel(source.Left + x, source.Top + y);
                        int index = pixel.A == 0 ? 0 : Array.IndexOf(colors, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                        Assert.True(index >= 0, $"Unmapped {game} native palette pixel at {source.Index}/{x}/{y}");
                        Assert.Equal((byte)index, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                        if (index != 0) opaque++;
                    }
                    Assert.True(opaque > 0);
                }
                finally { frame.Texture.UnlockRectangle(); }
            }
            sheet.ReleaseCurrentTexture();
        });
    }
    [Fact]
    public void AllCommonArmorCropsPreserveOwnedPixelsThroughTheGpu()
    {
        WithDevice((engine, device) =>
    {
        using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "common-armor-crops.json")));
        using var stream = engine.OpenAssetForPrecache("Sprites.X.ArmorAtlas.png");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        Assert.Equal(manifest.RootElement.GetProperty("atlasSha256").GetString(), Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(copy.ToArray())));
        var colors = XSharp.Engine.Entities.Player.PALETTE;
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, colors.Length);
        for (int i = 0; i < colors.Length; i++)
            palette.SetColor(paletteTexture, i, colors[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
        int compared = 0;
        foreach (var row in manifest.RootElement.GetProperty("entries").EnumerateArray())
        {
            var a = row.GetProperty("source").EnumerateArray().Select(v => v.GetInt32()).ToArray();
            var source = new XSharp.Math.Fixed.Geometry.Box(a[0] + a[2] / 2, a[1] + a[3] / 2, a[0], a[1], a[2], a[3]);
            int family = row.GetProperty("family").GetInt32(), layer = row.GetProperty("layer").GetInt32();
            var part = layer switch
            {
                1 => ArmorParts.Helmet,
                2 => ArmorParts.Arms,
                3 => ArmorParts.Legs,
                _ => ArmorParts.Body
            };
            Assert.True(ArmorSpriteAtlas.TrySource(source, part, (OriginalGame) family, out var crop));
            var bounds = row.GetProperty("crop").EnumerateArray().Select(v => v.GetInt32()).ToArray();
            Assert.Equal(bounds[0] + (family == 0 ? 0 : family == 1 ? 473 : 947), crop.Left.Floor());
            Assert.Equal(bounds[1] + layer * 369, crop.Top.Floor());
            Assert.Equal(bounds[2], crop.Width.Floor());
            Assert.Equal(bounds[3], crop.Height.Floor());
            Assert.Equal(source.Origin + new XSharp.Math.Fixed.Geometry.Vector(family == 0 ? 0 : family == 1 ? 473 : 947, layer * 369), crop.Origin);
            var frame = sheet.AddFrame(crop, XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
            var data = frame.Texture.LockRectangle();
            int opaque = 0;
            try
            {
                for (int y = 0; y < bounds[3]; y++)
                    for (int x = 0; x < bounds[2]; x++)
                        if (Marshal.ReadByte(data.DataPointer + y * data.Pitch + x) != 0)
                            opaque++;
            }
            finally { frame.Texture.UnlockRectangle(); }
            Assert.True(opaque == row.GetProperty("opaquePixels").GetInt32(), $"Ownership changed for {family}/{part}/{source}: {opaque}");
            compared++;
        }
        Assert.Equal(948, compared);
        sheet.ReleaseCurrentTexture();
    });
    }

    [Fact]
    public void ColorPassReadbackWorksWithinTheActiveSceneWithoutNewTargetsPerFrame()
    {
        WithDevice((engine, device) =>
    {
        using var texture = new DX9Texture(device, 256, 224, 1, Usage.RenderTarget, XSharp.Graphics.Format.A8R8G8B8, Pool.Default);
        using var original = device.GetRenderTarget(0);
        using var surface = texture.GetSurfaceLevel(0);
        engine.PrepareColorReadback(256, 224);
        var pixels = new int[256 * 224];
        try
        {
            for (int frame = 0; frame < 3; frame++)
            {
                device.SetRenderTarget(0, surface);
                device.BeginScene();
                try
                {
                    int color = unchecked((int) 0xFF082110) + frame;
                    device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(color), 1, 0);
                    engine.ReadColor(texture, pixels);
                    Assert.All(pixels, p => Assert.Equal(color, p));
                    byte[] bounds = new byte[448];
                    for (int y = 0; y < 224; y++)
                    {
                        bounds[2 * y] = 10;
                        bounds[2 * y + 1] = 20;
                    }
                    var math = new XSharp.Graphics.Snes.SnesWindowColorFrame();
                    math.Configure(0x13, 0x13, 0, 0, 0x20, 0, 0, 0x12, 0x7F, 8, 16, 31, bounds, bounds);
                    math.Apply(pixels, 256, 224, XSharp.Graphics.Snes.SnesColorLayer.Bg1);
                    Assert.Equal(unchecked((int) 0xFF4AA5FF), pixels[10]);
                    Assert.Equal(color, pixels[9]);
                }
                finally { device.EndScene(); }
            }
        }
        finally { device.SetRenderTarget(0, original); engine.ReleaseColorReadback(); }
    });
    }

    [Theory]
    [InlineData("Sprites.X.X3ArmBuster.png", 9, 1)]
    [InlineData("Sprites.X.X2ChargeParticles.png", 22, 3)]
    [InlineData("Sprites.X.X1ChargeParticles.png", 22, 3)]
    [InlineData("Sprites.X.X3ChargeParticles.png", 22, 3)]
    [InlineData("Sprites.X.X1ArmBuster.png", 6, 1)]
    [InlineData("Sprites.X.X1ArmMuzzle.png", 6, 1)]
    [InlineData("Sprites.X.X2ItemTracer.png", 10, 1)]
    [InlineData("Sprites.X.X3ChargedBuster.png", 5, 1)]
    [InlineData("Sprites.X.X3CrossBuster.png", 8, 1)]
    [InlineData("Sprites.X.X3BusterTrail.png", 4, 1)]
    [InlineData("Sprites.X.X3HelmetRecovery.png", 21, 1)]
    [InlineData("Sprites.X.X1TerrainDebris.png", 17, 1)]
    [InlineData("Sprites.X.X2GigaCrush.png", 5, 5)]
    [InlineData("Sprites.X.X2GigaAmbient.png", 9, 1)]
    public void ExtractedArmAndChargeEffectsPreserveAllNativeRgbaPixelsThroughGpuCrops(string resource, int columns, int rows)
    {
        WithDevice((engine, device) =>
    {
        using var stream = engine.OpenAssetForPrecache(resource);
        using var bitmap = new System.Drawing.Bitmap(stream);
        int size = bitmap.Width / columns, pivot = size / 2 - 1;
        using var sheet = engine.NewSheet();
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset(resource);
        for (int row = 0; row < rows; row++)
            for (int image = 0; image < columns; image++)
            {
                var frame = sheet.AddFrame(new XSharp.Math.Fixed.Geometry.Box(image * size + pivot, row * size + pivot, image * size, row * size, size, size),
                    XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
                using var source = ((DX9Texture) frame.Texture).GetSurfaceLevel(0);
                using var readback = Surface.CreateOffscreenPlain(device, size, size, SharpDX.Direct3D9.Format.A8R8G8B8, Pool.SystemMemory);
                Surface.FromSurface(readback, source, Filter.None, 0);
                var data = readback.LockRectangle(LockFlags.ReadOnly);
                int opaque = 0;
                try
                {
                    for (int y = 0; y < size; y++)
                        for (int x = 0; x < size; x++)
                        {
                            var pixel = bitmap.GetPixel(image * size + x, row * size + y);
                            Assert.Equal(pixel.ToArgb(), Marshal.ReadInt32(data.DataPointer + y * data.Pitch + x * 4));
                            if (pixel.A != 0)
                                opaque++;
                        }
                }
                finally { readback.UnlockRectangle(); }
                Assert.True(opaque > 0);
                Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(-pivot, -pivot), frame.SourceBox.Mins);
            }
        sheet.ReleaseCurrentTexture();
    });
    }

    [Fact]
    public void DamagePosesKeepConnectedPixelsWithinEveryArmorCrop()
    {
        WithDevice((engine, _) =>
        {
            using var stream = engine.OpenAssetForPrecache("Sprites.X.ArmorAtlas.png");
            using var bitmap = new System.Drawing.Bitmap(stream);
            bool Visible(int x, int y)
            {
                var pixel = bitmap.GetPixel(x, y);
                return Array.IndexOf(XSharp.Engine.Entities.Player.PALETTE, new Color(pixel.R, pixel.G, pixel.B, pixel.A)) > 0;
            }
            XSharp.Math.Fixed.Geometry.Box[] poses =
            [
                new(478, 157, 26, 36), new(509, 159, 29, 34), new(543, 159, 29, 34), new(578, 149, 32, 48),
                new(616, 159, 31, 34), new(654, 149, 32, 48), new(692, 159, 29, 34), new(727, 149, 32, 48),
                new(770, 159, 29, 34), new(804, 158, 29, 35)
            ];
            foreach (var pose in poses)
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body })
            {
                Assert.True(ArmorSpriteAtlas.TrySource(pose, part, game, out var crop, pose));
                int l = crop.Left.Floor(), r = crop.Right.Floor(), t = crop.Top.Floor(), b = crop.Bottom.Floor();
                for (int y = t - 1; y <= b; y++)
                for (int x = l - 1; x <= r; x++)
                {
                    if (x >= l && x < r && y >= t && y < b || !Visible(x, y)) continue;
                    for (int j = System.Math.Max(t, y - 1); j <= System.Math.Min(b - 1, y + 1); j++)
                    for (int i = System.Math.Max(l, x - 1); i <= System.Math.Min(r - 1, x + 1); i++)
                        Assert.False(Visible(i, j), $"{game} {part} {pose} clipped at {x},{y}");
                }
            }
        });
    }

    [Fact]
    public void NativeArmAndUpwardPoseCropsPreserveTheirIndexedPixelsAndOriginalPivot()
    {
        WithDevice((engine, device) =>
    {
        using var stream = engine.OpenAssetForPrecache("Sprites.X.ArmorAtlas.png");
        using var bitmap = new System.Drawing.Bitmap(stream);
        var colors = XSharp.Engine.Entities.Player.PALETTE;
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, colors.Length);
        for (int i = 0; i < colors.Length; i++)
            palette.SetColor(paletteTexture, i, colors[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
        engine.BuildNativePlayerArmorGraphics(sheet);
        int frameCount = sheet.FrameCount;
        foreach (var pose in NativeArmorPoseAtlas.Poses.Keys)
        {
            var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body, pose.Game);
            Assert.True(engine.TryGetNativePlayerArmorLayers(pose, equipment, out var layers));
            foreach (var frame in new[] { layers.Base, layers.Arms, layers.Legs, layers.Body })
            {
                var box = frame.SourceBox;
                var expectedMins = NativeArmorPoseAtlas.Poses[pose].Mins;
                if (pose is { Game: OriginalGame.X2, Image: 97 or 98 } && ReferenceEquals(frame, layers.Base))
                {
                    expectedMins -= new XSharp.Math.Fixed.Geometry.Vector(0, 1);
                    Assert.Equal(NativeArmorPoseAtlas.Poses[pose].Height + 1, box.Height);
                }
                Assert.Equal(expectedMins, box.Mins);
                var data = frame.Texture.LockRectangle();
                int opaque = 0;
                try
                {
                    for (int y = 0; y < box.Height.Floor(); y++)
                        for (int x = 0; x < box.Width.Floor(); x++)
                        {
                            var pixel = bitmap.GetPixel(box.Left.Floor() + x, box.Top.Floor() + y);
                            int index = Array.IndexOf(colors, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                            byte expected = (byte) (index < 0 ? 0 : index);
                            Assert.Equal(expected, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                            if (expected != 0)
                                opaque++;
                        }
                }
                finally { frame.Texture.UnlockRectangle(); }
                // Some dedicated charged poses bake their upgraded arm into
                // the base; their additive arm patch is intentionally empty.
                if (ReferenceEquals(frame, layers.Base))
                    Assert.True(opaque > 0, $"Empty native base pose {pose} at {box}");
            }
        }
        Assert.Equal(frameCount, sheet.FrameCount);
        sheet.ReleaseCurrentTexture();
    });
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void ExtractedNativeArmorLayersPreserveEveryIndexedPixelAndTheirSharedOrigin(OriginalGame game)
    {
        WithDevice((engine, device) =>
    {
        string resource = $"Sprites.X.{game}NativeArmorPoses.png";
        using var stream = engine.OpenAssetForPrecache(resource);
        using var bitmap = new System.Drawing.Bitmap(stream);
        var colors = XSharp.Engine.Entities.Player.PALETTE;
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, colors.Length);
        for (int i = 0; i < colors.Length; i++)
            palette.SetColor(paletteTexture, i, colors[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset(resource);
        foreach (var entry in ExtractedArmorPoseLayers.Frames.Where(entry => entry.Game == game))
        {
            var frame = sheet.AddFrame(entry.Source, XSharp.Engine.Consts.HITBOX);
            Assert.Equal(-32, frame.BoundingBox.Left.Floor());
            Assert.Equal(-32, frame.BoundingBox.Top.Floor());
            var data = frame.Texture.LockRectangle();
            try
            {
                for (int y = 0; y < 64; y++)
                    for (int x = 0; x < 64; x++)
                    {
                        var pixel = bitmap.GetPixel(entry.Source.Left.Floor() + x, entry.Source.Top.Floor() + y);
                        int index = Array.IndexOf(colors, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                        byte expected = (byte) (index < 0 ? 0 : index);
                        Assert.Equal(expected, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                    }
            }
            finally { frame.Texture.UnlockRectangle(); }
        }
        sheet.ReleaseCurrentTexture();
    });
    }

    [Fact]
    public void X2ArmProjectileAtlasCropsRetainVisibleSourcePixels()
    {
        WithDevice((engine, device) =>
    {
        using var stream = engine.OpenAssetForPrecache("Sprites.X.Weapons.png");
        using var bitmap = new System.Drawing.Bitmap(stream);
        using var sheet = engine.NewSheet();
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.Weapons.png");
        BusterSprites.AddArmProfiles(sheet);
        foreach (string name in new[] { "X2/ArmCore", "X2/ArmSatellite", "X2/ArmImpact" })
        {
            var sequence = sheet.GetFrameSequence(name);
            for (int i = 0; i < sequence.Count; i++)
            {
                var frame = sequence[i];
                var texture = (DX9Texture) frame.Texture;
                var box = frame.SourceBox;
                using var source = texture.GetSurfaceLevel(0);
                using var readback = Surface.CreateOffscreenPlain(device, texture.Width, texture.Height, SharpDX.Direct3D9.Format.A8R8G8B8, Pool.SystemMemory);
                Surface.FromSurface(readback, source, Filter.None, 0);
                var data = readback.LockRectangle(LockFlags.ReadOnly);
                int opaque = 0;
                try
                {
                    for (int y = 0; y < box.Height.Floor(); y++)
                        for (int x = 0; x < box.Width.Floor(); x++)
                        {
                            var expected = bitmap.GetPixel(box.Left.Floor() + x, box.Top.Floor() + y);
                            int actual = Marshal.ReadInt32(data.DataPointer + y * data.Pitch + x * 4);
                            Assert.Equal(expected.A == 0 ? 0 : expected.ToArgb(), (actual & unchecked((int) 0xFF000000)) == 0 ? 0 : actual);
                            if (expected.A != 0)
                                opaque++;
                        }
                }
                finally { readback.UnlockRectangle(); }
                Assert.True(opaque > 0, $"Empty {name}/{i}");
            }
        }
        sheet.ReleaseCurrentTexture();
    });
    }

    [Fact]
    public void NativeX3BarrierFramesRetainTheirColorAndTransparencyThroughRealGpuCrops()
    {
        WithDevice((engine, device) =>
    {
        using var stream = engine.OpenAssetForPrecache("Sprites.X.X3BodyBarrier.png");
        using var bitmap = new System.Drawing.Bitmap(stream);
        using var sheet = engine.NewSheet();
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.X3BodyBarrier.png");
        for (int image = 0; image < 13; image++)
        {
            var frame = sheet.AddFrame(new XSharp.Math.Fixed.Geometry.Box(image * 64 + 31, 31, image * 64, 0, 64, 64), XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
            using var source = ((DX9Texture) frame.Texture).GetSurfaceLevel(0);
            using var readback = Surface.CreateOffscreenPlain(device, 64, 64, SharpDX.Direct3D9.Format.A8R8G8B8, Pool.SystemMemory);
            Surface.FromSurface(readback, source, Filter.None, 0);
            var data = readback.LockRectangle(LockFlags.ReadOnly);
            int opaque = 0;
            try
            {
                for (int y = 0; y < 64; y++)
                    for (int x = 0; x < 64; x++)
                    {
                        var pixel = bitmap.GetPixel(image * 64 + x, y);
                        Assert.Equal(pixel.ToArgb(), Marshal.ReadInt32(data.DataPointer + y * data.Pitch + x * 4));
                        if (pixel.A != 0)
                            opaque++;
                    }
            }
            finally { readback.UnlockRectangle(); }
            Assert.True(opaque > 0, $"Empty barrier image {image}");
        }
        sheet.ReleaseCurrentTexture();
    });
    }

    [Theory]
    [InlineData(226, 29, 30, 34)]
    [InlineData(50, 67, 20, 34)]
    [InlineData(56, 146, 19, 46)]
    [InlineData(137, 261, 26, 48)]
    [InlineData(34, 341, 38, 26)]
    [InlineData(115, 341, 48, 26)]
    [InlineData(478, 157, 26, 36)]
    public void ArmorLayersRemainVisibleAndMatchTheAtlasThroughRealIndexedGpuCrops(int left, int top, int width, int height)
    {
        WithDevice((engine, device) =>
    {
        using var stream = engine.OpenAssetForPrecache("Sprites.X.ArmorAtlas.png");
        using var bitmap = new System.Drawing.Bitmap(stream);
        var colors = XSharp.Engine.Entities.Player.PALETTE;
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, colors.Length);
        for (int i = 0; i < colors.Length; i++)
            palette.SetColor(paletteTexture, i, colors[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
        var source = new XSharp.Math.Fixed.Geometry.Box(left, top, width, height);
        var cell = ArmorSpriteAtlas.PoseCell(source, left == 34 && top == 341
            ? new[] { new XSharp.Math.Fixed.Geometry.Box(4, 335, 28, 31), source, new XSharp.Math.Fixed.Geometry.Box(76, 335, 37, 31) }
            : Array.Empty<XSharp.Math.Fixed.Geometry.Box>());
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body })
            {
                Assert.True(ArmorSpriteAtlas.TrySource(source, part, game, out var crop, cell));
                var frame = sheet.AddFrame(crop, XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
                var data = frame.Texture.LockRectangle();
                int opaque = 0;
                try
                {
                    for (int y = 0; y < crop.Height.Floor(); y++)
                        for (int x = 0; x < crop.Width.Floor(); x++)
                        {
                            var pixel = bitmap.GetPixel(crop.Left.Floor() + x, crop.Top.Floor() + y);
                            int index = Array.IndexOf(colors, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                            byte expected = (byte) (index < 0 ? 0 : index);
                            Assert.Equal(expected, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                            if (expected != 0)
                                opaque++;
                        }
                }
                finally { frame.Texture.UnlockRectangle(); }
                Assert.True(opaque > 0, $"Missing {game}/{part} pixels in source pose {left},{top}");
            }
        sheet.ReleaseCurrentTexture();
    });
    }

    private sealed class ImageEngine : DX9Engine
    {
        private readonly BaseEngine previous = BaseEngine.Engine;
        internal ImageEngine(Device device)
        {
            typeof(DX9Engine).GetProperty(nameof(Device))!.SetValue(this, device);
            BaseEngine.Engine = this;
        }
        internal SpriteSheet NewSheet()
        {
            return CreateSpriteSheet(true, true);
        }

        internal Palette NewPalette(ITexture texture, int count)
        {
            return CreatePalette(texture, 0, "regression", count);
        }

        internal void Detach()
        {
            BaseEngine.Engine = previous;
        }

        internal void PrepareColorReadback(int width, int height)
        {
            PrepareSnesColorReadback(width, height);
        }

        internal void ReadColor(ITexture texture, int[] pixels)
        {
            ReadSnesColorPixels(texture, pixels);
        }

        internal void ReleaseColorReadback()
        {
            var field = typeof(DX9Engine).GetField("snesReadback", BindingFlags.Instance | BindingFlags.NonPublic)!;
            ((IDisposable?) field.GetValue(this))?.Dispose();
            field.SetValue(this, null);
        }
    }

    private static void WithDevice(Action<ImageEngine, Device> action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new System.Drawing.Size(64, 64), ShowInTaskbar = false };
                using var d3d = new Direct3D();
                using var device = new Device(d3d, 0, DeviceType.Hardware, form.Handle,
                    CreateFlags.SoftwareVertexProcessing | CreateFlags.FpuPreserve,
                    new PresentParameters { Windowed = true, SwapEffect = SwapEffect.Discard, DeviceWindowHandle = form.Handle });
                var engine = new ImageEngine(device);
                try
                {
                    action(engine, device);
                }
                finally { engine.Detach(); }
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The D3D9 image regression timed out.");
        if (failure != null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    // The PNG decoder fixture predates the packed object group used in gameplay.
    private static readonly Color[] LegacyBosspiderPalette =
    [
        Color.Transparent,
        Color.FromBgra(0xFF2838B0), Color.FromBgra(0xFF287858),
        Color.FromBgra(0xFF303030), Color.FromBgra(0xFF38B8A0),
        Color.FromBgra(0xFF5078E0), Color.FromBgra(0xFF686868),
        Color.FromBgra(0xFF7020B0), Color.FromBgra(0xFF888888),
        Color.FromBgra(0xFF98C0F8), Color.FromBgra(0xFFA830E0),
        Color.FromBgra(0xFFB0B0B0), Color.FromBgra(0xFFD080F0),
        Color.FromBgra(0xFFF02810), Color.FromBgra(0xFFF0F0F0),
        Color.FromBgra(0xFFF880F8)
    ];

    private static (Assembly Assembly, string Path, Color[] Palette) Asset(bool boss)
    {
        return boss
        ? (typeof(Bosspider).Assembly, "Sprites.Enemies.Bosses.X1.Bosspider.png",
            LegacyBosspiderPalette)
        : (typeof(Scriver).Assembly, "Sprites.Enemies.X2.scriver-native.png", Scriver.SCRIVER_PALETTE);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ImageLoadingPreservesEverySourcePixelAndOriginalDimensions(bool boss, bool fromFile)
    {
        WithDevice((engine, _) =>
    {
        var asset = Asset(boss);
        using var stream = asset.Assembly.GetManifestResourceStream(asset.Assembly.GetName().Name + ".Assets." + asset.Path)!;
        using var bitmap = new System.Drawing.Bitmap(stream);
        string? temporary = null;
        ITexture texture;
        if (fromFile)
        {
            temporary = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");
            stream.Position = 0;
            using (var file = File.Create(temporary))
                stream.CopyTo(file);
            texture = engine.CreateImageTextureFromFile(temporary);
        }
        else
            texture = engine.CreateImageTextureFromEmbeddedResource(asset.Assembly, asset.Path);
        try
        {
            Assert.Equal(bitmap.Width, texture.Width);
            Assert.Equal(bitmap.Height, texture.Height);
            var rectangle = texture.LockRectangle();
            try
            {
                for (int y = 0; y < bitmap.Height; y++)
                    for (int x = 0; x < bitmap.Width; x++)
                        Assert.Equal(bitmap.GetPixel(x, y).ToArgb(), Marshal.ReadInt32(rectangle.DataPointer + y * rectangle.Pitch + x * 4));
            }
            finally { texture.UnlockRectangle(); }
        }
        finally
        {
            texture.Dispose();
            if (temporary != null)
                File.Delete(temporary);
        }
    });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IndexedSpriteCropsRetainAllOpaquePixels(bool boss)
    {
        WithDevice((engine, device) =>
    {
        var asset = Asset(boss);
        using var stream = asset.Assembly.GetManifestResourceStream(asset.Assembly.GetName().Name + ".Assets." + asset.Path)!;
        using var bitmap = new System.Drawing.Bitmap(stream);
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, asset.Palette.Length);
        for (int i = 0; i < asset.Palette.Length; i++)
            palette.SetColor(paletteTexture, i, asset.Palette[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(asset.Assembly, asset.Path);
        var boxes = boss ? new[] { (137, 4, 65, 74), (26, 62, 25, 18), (80, 62, 25, 18) }
            : new[] { (0, 0, 36, 24), (200, 0, 43, 25), (50, 30, 46, 30) };
        foreach (var (left, top, width, height) in boxes)
        {
            var frame = sheet.AddFrame(left, top, width, height);
            var data = frame.Texture.LockRectangle();
            int opaque = 0;
            try
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        var pixel = bitmap.GetPixel(left + x, top + y);
                        int index = Array.IndexOf(asset.Palette, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                        byte expected = (byte) (index >= 0 ? index : 0);
                        if (expected != 0)
                            opaque++;
                        Assert.Equal(expected, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                    }
            }
            finally { frame.Texture.UnlockRectangle(); }
            Assert.True(opaque > 50, "The source crop should contain a visible sprite.");
        }
        sheet.ReleaseCurrentTexture();
    });
    }
}
