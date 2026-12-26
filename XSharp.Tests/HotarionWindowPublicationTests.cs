using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X1;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Firefly = XSharp.Enemies.X1.Hotarion;
using LightMask = XSharp.Enemies.X1.HotarionLightMask;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // X1 USA a544b41e, docs/parity/native-x1-stage-composition/x1.json, lighting.
    // Each digest covers 225 interleaved left/right edge pairs, including row 224.
    private static string HotarionDigest(X1HotarionControl body)
    {
        Span<byte> rows = stackalloc byte[450];
        for (int y = 0; y < 225; y++)
        {
            rows[y * 2] = body.Left[y];
            rows[y * 2 + 1] = body.RightEdge[y];
        }
        return Convert.ToHexStringLower(SHA256.HashData(rows));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void HotarionPhaseTwoPublishesTheLastRasterInSlotOrder(bool reverse, bool resume)
    {
        // Translate camera (6585,768) to (0,0) in the fixture's 1024 x 1024 world.
        Prepare(typeof(Firefly));
        engine.Camera.SetOrigin((128, 128), false);
        Assert.Equal(new Vector(0, 0), engine.Camera.LeftTop);
        Target().Origin = (128, 32);
        int[] order = reverse ? [87, 86] : [86, 87];
        var bodies = order.Select(id =>
        {
            Firefly body = engine.Entities.Create<Firefly>(new
            {
                Origin = id == 86 ? new Vector(52, 110) : new Vector(223, 112)
            });
            body.Spawn();
            body.CreateResources();
            body.NotifySpawn();
            body.PostSpawn();
            return body;
        }).ToArray();
        var mask = Assert.Single(engine.Entities.OfType<LightMask>());
        if (mask.Spawning) { mask.NotifySpawn(); mask.PostSpawn(); }

        const string first86 = "2b871fd4914d8deb3ad36fe3bbe7861b526f71275bd4f419704518d209ed0a9d";
        const string first87 = "a00504433901ca6743ec6b52a10e2ce5fb51eda45a1db85bd1b7219f487e2995";
        const string fourth86 = "ad3eb554e9c5809f203817003ebfedb3d32f9f29f9883ea3cd69dfe64949076b";
        const string fourth87 = "7f13e177f4ef00402e3ed339a69b5a86c4513c9f16cf5fb08786632988d35471";
        for (int visit = 1; visit <= 4; visit++)
        {
            if (visit == 2 && resume)
            {
                int[] ids = bodies.Select(b => b.Index).ToArray();
                using var saved = new MemoryStream();
                using (var writer = new EngineBinarySerializer(saved))
                {
                    writer.WriteSnapshotHeader();
                    engine.Entities.Serialize(writer);
                }
                using var stream = new MemoryStream(saved.ToArray());
                using var reader = new EngineBinarySerializer(stream);
                Assert.True(reader.ReadSnapshotHeader());
                engine.Entities.Deserialize(reader);
                reader.Resolve();
                bodies = ids.Select(id => Assert.IsType<Firefly>(engine.Entities[id])).ToArray();
                mask = Assert.Single(engine.Entities.OfType<LightMask>());
            }
            if (visit > 1)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
                foreach (var body in bodies) { body.PreThink(); body.DoFrame(); body.PostThink(); }
            }

            for (int i = 0; i < order.Length; i++)
            {
                var c = bodies[i].OriginalControl;
                bool east = order[i] == 86;
                int dx = east ? 6 : -6;
                Assert.Equal(new Vector((east ? 52 : 223) + dx * (visit - 1), east ? 110 : 112), c.Origin);
                Assert.Equal(new Vector(dx, 0), c.Velocity);
                Assert.Equal(visit == 1 ? 2 : 4, c.LightPhase);
                Assert.Equal(visit % 2 == 1, c.BufferBank);
                Assert.Equal(visit == 4 ? 1 : 0, c.Animation.Frame);
                Assert.Equal(3 - (visit - 1) % 3, c.Animation.Remaining);
                string expected = visit switch
                {
                    2 => reverse ? first86 : first87,
                    4 => east ? fourth86 : fourth87,
                    _ => east ? first86 : first87
                };
                Assert.Equal(expected, HotarionDigest(c));
            }

            var windows = new PowerPlantWindows();
            windows.Begin(22);
            mask.CollectWindows(windows, 256, 224);
            Assert.Equal(visit == 1 ? 0 : 0x20, windows.MathSelect);
            bool[] lit = new bool[256];
            foreach (var band in windows.Bands)
                if (band.Top <= 110 && 110 < band.Bottom)
                    lit.AsSpan(band.Left, band.Right - band.Left).Fill(true);
            for (int x = 0; x < 256; x++)
                Assert.Equal(visit switch
                {
                    1 => false,
                    2 => reverse ? x <= 40 : x >= 235,
                    3 => x <= 40 || x >= 235,
                    _ => x <= 46 || x >= 229
                }, lit[x]);
        }
    }

    [Theory]
    [InlineData(1303, -6, "a32fa84c231cc97a6c583a50280576ebb2ef8a4927547d4433a85a0cf3d7fc89",
        "e90f8a70856c548a73778bd532418dad801850037fd36c7c9842e19f98d5b003")]
    [InlineData(1494, 6, "c63759d017b9e1d3112697b4f8829db2de8496c0b0144ee5e1cc74cc6f01bc9d",
        "4a5d34b4adb27fc3be51905bc6478e19ef4279f238f2f99cd24ccb3d8b866b74")]
    public void HotarionSingleLaneRetainsItsContourAndExemptsWinningObjects(
        int camera, int dx, string initial, string fourth)
    {
        var pulse = new PowerPlantLightControl();
        pulse.Initialize(false); // First $87:F5FF call.
        for (int call = 2; call <= 48; call++)
        {
            pulse.Advance(true, false, false);
            Assert.Equal(System.Math.Min(22, call / 2 - 1), pulse.Subtraction);
        }
        var c = new X1HotarionControl();
        c.Prepare((1526, 568));
        for (int visit = 1; visit <= 4; visit++)
        {
            c.Advance(camera + 128, camera, 512, 0);
            Assert.Equal(new Vector(1526 + dx * (visit - 1), 568), c.Origin);
            Assert.Equal(new Vector(dx, 0), c.Velocity);
            Assert.Equal(visit == 1 ? 2 : 4, c.LightPhase);
            Assert.Equal(visit == 4 ? 1 : 0, c.Animation.Frame);
            Assert.Equal(visit == 4 ? fourth : initial, HotarionDigest(c));
            if (camera != 1303 || visit != 2) continue;

            var windows = new PowerPlantWindows();
            windows.Begin(pulse.Subtraction);
            windows.Add(c.Left, c.RightEdge, c.LightingActive, 255, 256, 224, 256, 224);
            Assert.Equal(SnesTileRenderer.Color(0x737C), Pixel(219, SnesColorLayer.ObjectHigh, 0x737C));
            Assert.Equal(SnesTileRenderer.Color(0), Pixel(234, SnesColorLayer.Backdrop, 0x0C40));
            Assert.Equal(SnesTileRenderer.Color(0x0C40), Pixel(235, SnesColorLayer.Backdrop, 0x0C40));

            uint Pixel(int x, SnesColorLayer layer, ushort word)
            {
                uint color = SnesTileRenderer.Color(word);
                foreach (var band in windows.Bands)
                    if (band.Top <= 56 && 56 < band.Bottom && band.Left <= x && x < band.Right)
                        return color;
                int level = windows.SubtractionFor(layer);
                return SnesTileRenderer.SubtractFixedColor(color, level, level, level);
            }
        }
    }
}
