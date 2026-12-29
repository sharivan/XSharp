using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-113, 1)]
    [InlineData(56, -1)]
    public void HellCrusherTreadsCountMovingVisitsInBothDirections(int dx, int step)
    {
        var body = PrepareHellCrusher();
        engine.Player.Origin = body.PixelOrigin + (dx, 0);
        Assert.Equal(2, body.TreadPose);
        StepGansekiCarrier(body, 60);
        Assert.Equal(2, body.TreadPose);
        for (int visit = 1; visit <= 20; visit++)
        {
            var before = body.BasePosition;
            StepGansekiCarrier(body);
            Assert.Equal(step, System.Math.Sign(before.X.Floor() - body.BasePosition.X.Floor()));
            Assert.Equal((2 + (3 + step) * visit) % 3, body.TreadPose);
        }
    }

    [Fact]
    public void HellCrusherTracksUseTheStageBackgroundStripBetweenCabAndArm()
    {
        using var graphics = new StageGraphics(engine);
        var body = PrepareHellCrusher();
        var root = PalettePackage("X3", 7);
        var loader = new JsonLevelLoader(root);
        loader.ApplyGeometry(engine);
        LoadStageGraphics(root, new LevelResourceState(9, 0, 3));
        var layout = engine.World.BackgroundLayout;
        var tracks = engine.Entities.OfType<HellCrusherPart>().Single(p => !p.IsArm);
        tracks.NotifySpawn();
        tracks.PostSpawn();
        engine.Player.Origin = (20, 144);
        var start = new Vector(0xB50, 0x190) + Consts.WORLD_OFFSET;
        int Map(int col, int row) => layout.GetMapFrom(start + (16 * col, 16 * row)).ID;
        Assert.Equal(engine.ResolveLevelMap("BackgroundTilemap", 0x46, true).ID, Map(1, 0));

        // BSNES inputs 26230, 26231 and 26232, row-major 16x16 maps.
        string[] hashes =
        [
            "E04CFF187460FDBFCBD08D0E37CDADADFC991C83870426582EE2AF9354291106",
            "AA9054188A50D26660160B292753B574A1E1911EBD51ECA0E9CFFEA9DAF234E3",
            "E9F3E043E64E3056DCFF5D4B28BF2DF7004E281B8D136F63EA6DFC3C7C9F462B"
        ];
        var colors = new XSharp.Graphics.Color[engine.BackgroundPalette.Capacity];
        engine.BackgroundPalette.CopyColors(colors);
        using var packed = new MemoryStream();
        using var writer = new BinaryWriter(packed);
        foreach (var c in colors[49..64])
            writer.Write((ushort)((c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10));
        Assert.Equal("D69F94732DBF7E16483AE75A79DD995ABBE41BFE6B312E5CE0B8E756CAF87AFA",
            Convert.ToHexString(SHA256.HashData(packed.ToArray())));

        var scroll = Assert.IsAssignableFrom<IBackgroundScrollSource>(tracks);
        StepGansekiCarrier(body, 60);
        Assert.Equal(HellCrusher.Phase.Recover, body.Action);
        for (int visit = 0; visit < 4; visit++)
        {
            if (visit > 0) StepGansekiCarrier(body);
            StepGansekiCarrier(tracks);
            Assert.Same(tracks, BackgroundLayout.FindScroll());
            Assert.False(scroll.UpperBackgroundOverTerrain);
            Assert.True(scroll.UpperBackgroundOverActors);
            Assert.False(tracks.CurrentAnimation.Visible);
            Assert.Equal(body.BasePosition - (48, 33), start + engine.Camera.LeftTop.RoundToFloor() - scroll.BackgroundCameraPosition);
            var maps = from row in Enumerable.Range(0, 3) from col in Enumerable.Range(0, 6) select Map(col, row);
            var pixels = StageMapPixels(engine.BackgroundTilemap, maps);
            for (int i = 0; i < pixels.Length; i++)
                if ((pixels[i] & 15) == 0) pixels[i] = 0;
            Assert.Equal(2248, pixels.Count(value => value != 0));
            Assert.Equal(hashes[(2 + visit) % 3], Convert.ToHexString(SHA256.HashData(pixels)));
            Assert.True(layout.GetMapFrom(start + (16, 32))[0, 0].UpLayer);
        }

        tracks.Kill();
        Assert.False(scroll.ControlsBackground);
        Assert.NotSame(tracks, BackgroundLayout.FindScroll());
    }
}
