using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void MountedXKeepsAllFiveImagesAlignedAcrossTheSixteenEquipmentMasks()
    {
        Assert.Null(RideChaserPilot.Select(engine, 104));
        using var graphics = new StageGraphics(engine);
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new RoomObjectSheet());
        ITexture? atlas = null;
        mock.Setup(g => g.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).Returns((int width, int height) =>
            atlas = engine.CreateEmptyTexture(width, height, Format.A8R8G8B8));

        RideChaserPilot.Precache(engine);
        if (typeof(RideChaserPilot).Assembly.GetManifestResourceInfo("Objects/X2/RideChaserPilot.bin") == null)
        {
            Assert.Null(RideChaserPilot.Select(engine, 104));
            return;
        }
        var session = new DemoGameManager("pilot", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        Assert.Null(RideChaserPilot.Select(engine, 103));
        Assert.Null(RideChaserPilot.Select(engine, 109));
        for (int bits = 0; bits < 16; bits++)
        {
            var parts = (ArmorParts)bits;
            engine.EquipArmor(ArmorLoadout.FromParts(parts, OriginalGame.X2));
            for (int n = 0; n < 5; n++)
            {
                var expected = new PlayerPoseOverlay("X2.RideChaserPilot",
                    parts.HasFlag(ArmorParts.Helmet) ? n + 5 : n,
                    parts.HasFlag(ArmorParts.Arms) ? n + 10 : null,
                    parts.HasFlag(ArmorParts.Legs) ? n + 15 : null,
                    parts.HasFlag(ArmorParts.Body) ? n + 20 : null);
                Assert.Equal(expected, RideChaserPilot.Select(engine, n + 104));
            }
        }
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        Assert.Equal(new PlayerPoseOverlay("X2.RideChaserPilot", 5, null, 15, 20), RideChaserPilot.Select(engine, 104));
        RideChaserPilot.Precache(engine);
        mock.Verify(g => g.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        Assert.NotNull(atlas);
        var sheet = engine.GetSpriteSheetByName("X2.RideChaserPilot");
        Assert.Equal(25, sheet.FrameCount);
        var colors = Enumerable.Range(1, 15).ToDictionary(i => sheet.CurrentPalette.GetColor(i).ToBgra(), i => (byte)i);
        colors[0] = 0;
        // Native group assemblies, mirrored about X's anchor. The last
        // leg assembly places a transparent tile 64 pixels above X.
        int[] opaque = [391, 387, 393, 288, 256, 398, 394, 400, 302, 267, 44, 46, 51, 81, 74,
            109, 110, 110, 43, 0, 102, 125, 121, 30, 56];
        byte[] samples = new byte[64 * 80 * sheet.FrameCount];
        var raw = atlas.LockRectangle();
        try
        {
            for (int i = 0; i < sheet.FrameCount; i++)
            {
                var frame = sheet.GetFrame(i);
                int count = 0;
                for (int y = 0; y < frame.SourceBox.Height.Floor(); y++)
                for (int x = 0; x < frame.SourceBox.Width.Floor(); x++)
                {
                    int u = frame.SourceBox.Left.Floor() + x, v = frame.SourceBox.Top.Floor() + y;
                    byte index = colors[Marshal.ReadInt32(raw.DataPointer, v * raw.Pitch + 4 * u)];
                    if (index == 0) continue;
                    int dx = 32 + frame.BoundingBox.Left.Floor() + x;
                    int dy = 64 + frame.BoundingBox.Top.Floor() + y;
                    samples[(i * 80 + dy) * 64 + dx] = index;
                    count++;
                }
                Assert.Equal(opaque[i], count);
            }
        }
        finally { atlas.UnlockRectangle(); }
        Assert.Equal("A132DDA861A5D84D8CE475A76218EFA4BE4D5F0CFE87310CA7FF81AB895D3730",
            Convert.ToHexString(SHA256.HashData(samples)));
    }
}
