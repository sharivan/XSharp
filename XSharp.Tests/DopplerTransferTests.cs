using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerTransferTests
{
    [Theory]
    [InlineData(0, 3584, 4096, 4, 6)]
    [InlineData(5, 1536, 2816, 6, 3)]
    [InlineData(6, 256, 2048, 12, 8)]
    public void TheSubmissionIsVisibleOnTheFollowingPassIncludingAnExit(byte program,
        int left, int right, int duration, int count)
    {
        Assert.False(X3PropellerTransfer.InCameraWindow(program, left - 1));
        Assert.True(X3PropellerTransfer.InCameraWindow(program, left));
        Assert.True(X3PropellerTransfer.InCameraWindow(program, right - 1));
        Assert.False(X3PropellerTransfer.InCameraWindow(program, right));
        var clock = new X3PropellerClock();
        int? visible = null;
        for (int i = 1; i <= duration * count * 2; i++)
        {
            visible = clock.Advance(false, duration, count) ?? visible;
            if (i == 1) Assert.Null(visible);
            else Assert.Equal((i - 1) / duration % count, visible);
        }
        Assert.Equal(0, clock.Advance(true, duration, count));
        Assert.Null(clock.Advance(true, duration, count));
    }

    private sealed class TileBank : FactAttribute
    {
        public TileBank()
        {
            var names = typeof(DopplerTransferTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerFloor.bin") || !names.Contains("Objects/X3/DopplerBackground.bin"))
                Skip = "Requires the optional X3 stage transfer banks.";
        }
    }

    [TileBank]
    public void BothRangesReplaceOnlyTheirOwnTilesAndRestartWithIndependentOwners()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        var engine = stage.Game;
        void Verify()
        {
            for (int i = 0; i < 24 && !engine.Entities.OfType<X3PropellerTransfer>().Any(x => x.Alive); i++) stage.Tick();
            var actors = engine.Entities.OfType<X3PropellerTransfer>().OrderBy(x => x.Program).ToArray();
            Assert.Equal(new byte[] { 5, 6 }, actors.Select(x => x.Program));
            Assert.False(actors[0].Alive);
            Assert.True(actors[1].Alive);
            Assert.Equal(new Vector(384, 3712), actors[1].Origin.RoundToFloor());
            Assert.InRange((int)actors[1].CameraEventSlotAddress, 0x0D18, 0x1098);
            var slots = CameraEventSpawner.X3EnemySlots.Pool;
            Assert.True(slots.TryGetOwnedSlot(actors[1].Index, out var slot));
            Assert.Equal(slot.Address, actors[1].CameraEventSlotAddress);
            Assert.Null(engine.AddObjectEvent(2, 0, default));
            Assert.Null(engine.AddObjectEvent(2, 4, default));
        }
        Verify();
        var root = engine.CurrentLevelPackage;
        void Pages(byte program, int[] ids, string[] hashes)
        {
            bool floor = program == 5;
            string tilemap = floor ? "ForegroundTilemap" : "BackgroundTilemap";
            int offset = new LevelAtlas(root, [tilemap]).MapOffsets[tilemap];
            var image = Assert.IsType<LevelReaderTests.MemoryTexture>(floor ? engine.ForegroundTilemap : engine.BackgroundTilemap);
            byte[] Cells(bool changed)
            {
                using var data = new MemoryStream();
                for (int i = 0; i < ids.Length; i++)
                {
                    int map = ids[i] + offset;
                    for (int cell = 0; cell < 4; cell++)
                    {
                        bool animated = floor ? i >= 3 || cell >= 2 : (cell & 1) != 0;
                        if (animated != changed) continue;
                        int at = (map / 32 * 16 + (cell >> 1) * 8) * image.Pitch + map % 32 * 16 + (cell & 1) * 8;
                        for (int y = 0; y < 8; y++) data.Write(image.Bytes, at + y * image.Pitch, 8);
                    }
                }
                return data.ToArray();
            }
            var neighbors = Cells(false);
            for (int i = 0; i < hashes.Length; i++)
            {
                engine.UpdateDopplerTiles(program, i);
                Assert.Equal(hashes[i], Convert.ToHexString(SHA256.HashData(Cells(true))));
                Assert.Equal(neighbors, Cells(false));
            }
        }
        Pages(5, [320, 321, 322, 323, 324, 325, 326],
        [
            "7E5EF69E7064D8D06A33C6A93EC55BE4B27092CD19D1C09E318D156CA10390EE",
            "9A69DF1B76247116284CC5DCF638A887623F41EB8D94A3CD1BCC77ED97B77F76",
            "A65F0BBB79BF9CFFE1246B23BC5543D8DD21BFC9DF2C49B1FFDB11E3B24F9102",
        ]);
        Pages(6, [394, 403, 404, 411, 412, 415, 416, 420],
        [
            "51359AF96E8C8986F17B923285301AFBFE9EB0875C38EF8CC32E598820422C19",
            "3DC9F17241123974CE969C980201BBEA72F71A8A9874E29E39E49DDEA71D99F1",
            "4C7CBF84EF19BCD0A5E491EFE5B7F3E124D7EAF1337FCB00CB4A7977F2968671",
            "59F4E7166F638AA2F27639E960A4F1E27A5F0009BAAF643A7FE5A32AF3D7B043",
            "631329349436EB41DA1D84124A77202F9F10BFFE5F15B76E6CED5C320CB03851",
            "D587A94961467CE7A4B2B756CF7525AEF4FEF3A5B578A79F4496B2FC9F33302D",
            "055BF69350B5BBD050FE638772919B5758235F1DE9A12819047463FE810CF7D2",
            "73423F7D72D987A746860E6B1AF2C800D39A179D22603A035D7777DEC23C451B",
        ]);
        engine.ReloadLevel();
        Verify();
    }
}
