using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    // X2 USA $03:95C5 at heading 128, the controlled native command from
    // tools/parity/test_x2_cx4_windows.py. The matching device digest is in
    // docs/parity/native-cx4-windows/windows.json (h = 124, low = 65520).
    [InlineData(false, "195E81DAC8B15212A0A3F7C94ACD017E4B01D7E054577C24C1D8B8EF656C7EF0")]
    // $03:9324, first narrow write in native-cx4-windows/movie.json (input
    // 432). Run native_cx4_windows.edges on (272,1135,359,1224,94,94,256).
    [InlineData(true, "764CF754A695032B836B7F23B1C38032752F3ABE6A0F852A29CE5E78FA081485")]
    public void SeaCanthllerMaskUsesTheCx4PrefixSignedSlopesAndInclusiveEdges(bool narrow, string expected)
    {
        Prepare(typeof(SeaCanthller));
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var encounter = body.ActiveEncounter!;
        encounter.Route.Reset((384, 1216));
        encounter.Advance(400, false);
        CompleteSpawns();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        var part = engine.Entities.OfType<SeaCanthllerPart>().Single(p => p.Part == 1);
        var light = engine.Entities.Create<SeaCanthllerSearchlight>().Target;
        light.Part = engine.Entities.GetReferenceTo(part);
        light.Spawn();
        CompleteSpawns();

        engine.StageSize = (256, 224);
        engine.Camera.SetOrigin(narrow ? (400, 1263) : (428, 428), false);
        part.Origin = narrow ? (336, 1200) : (400, 400);
        Target().Origin = narrow ? (313, 1263) : (323, 379);
        light.Advance(part, encounter);
        Assert.False(light.Visible);
        if (narrow)
        {
            for (int i = 0; i < 194 && encounter.Route.Attack != 0x40; i++)
                light.Advance(part, encounter);
            Assert.Equal(0x40, encounter.Route.Attack);
            light.Advance(part, encounter);
        }
        else
        {
            for (int i = 0; i < 96; i++)
                light.Advance(part, encounter);
            Assert.Equal(0, encounter.Route.Attack);
        }
        Assert.True(light.Visible);

        // Inspect the real renderer's shaded spans without a graphics device.
        // Device pages are left then right, with (255, 0) for disabled rows.
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        light.Render(engine);
        var mask = new bool[224, 256];
        foreach (var call in mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.FillRectangle)))
        {
            var rect = Assert.IsType<RectangleF>(call.Arguments[0]);
            for (int y = (int) rect.Top; y < rect.Bottom; y++)
                for (int x = (int) rect.Left; x < rect.Right; x++)
                    mask[y, x] = true;
        }

        var pages = new byte[512];
        Array.Fill(pages, (byte) 255, 0, 256);
        for (int y = 0; y < 224; y++)
            for (int x = 0; x < 256; x++)
                if (!mask[y, x])
                {
                    if (pages[y] == 255)
                        pages[y] = (byte) x;
                    pages[y + 256] = (byte) x;
                }
        int anchor = narrow ? 89 : 124;
        Assert.Equal((255, 0), ((int) pages[anchor], (int) pages[anchor + 256]));
        Assert.Equal(narrow ? (89, 90) : (122, 123), ((int) pages[anchor + 1], (int) pages[anchor + 257]));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(pages)));
    }
}
