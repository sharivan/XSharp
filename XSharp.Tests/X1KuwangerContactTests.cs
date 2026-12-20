using System.Runtime.CompilerServices;
using XSharp.Bosses.X1;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X1.KuwangerContact;

namespace XSharp.Tests;

public sealed class X1KuwangerContactTests
{
    [Theory]
    [InlineData(7, 1792, 0)]
    [InlineData(9, 4096, 256)]
    public void BothRoomsResolveTheDashOnTheFirstObstructedUpdate(int stage, int left, int top)
    {
        var sample = RoomTiles(stage);
        var body = new BoomerKuwangerControl(left + 128, top + 40);
        var input = new KuwangerInput(left + 16, top + 175, left, OddFrame: true, Fortress: stage == 9);
        for (int i = 0; i < 300 && body.Phase != KuwangerPhase.StartDash; i++)
            body.Advance(input, () => 0);
        Assert.Equal(KuwangerPhase.StartDash, body.Phase);
        Assert.Equal((left + 208, top + 168), (body.X, body.Y));
        var floor = Resolve(body.X, body.Y - 3, 0, sample);
        Assert.Equal(4, floor.Contact);
        Assert.Equal(body.Y, floor.Origin.Y.Floor());
        Assert.Equal(0, Resolve(body.X, body.Y - 4, 0, sample).Contact);
        Assert.Null(WallX(body, sample));
        for (int i = 0; i < 7 + 45; i++)
        {
            Assert.Null(WallX(body, sample));
            body.Advance(input, () => 6);
        }

        Assert.Equal((left + 28, KuwangerPhase.Dash), (body.X, body.Phase));
        var corrected = WallX(body, sample);
        Assert.Equal(left + 28, corrected);
        body.Advance(input with { WallX = corrected }, () => 6);
        Assert.Equal((left + 28, KuwangerPhase.Rest, 20), (body.X, body.Phase, body.Timer));
        Assert.Null(WallX(body, sample));

        // The lower side-probe row is open at the tower wall in 07.
        // Both rooms still block the center probe.
        Assert.Equal(left + 227, Resolve(left + 224, body.Y, 8, sample).Origin.X.Floor());
        Assert.Equal(left + 28, Resolve(left + 29, body.Y, -2, sample).Origin.X.Floor());
        Assert.Equal(left + 227, Resolve(left + 227, body.Y, 2, sample).Origin.X.Floor());
    }

    [Fact]
    public void WallResolutionUsesTheSignedStepAndOrderedDescriptorOffsets()
    {
        var samples = new List<(int, int)>();
        var hit = Resolve(80, 100, -8, (x, y) =>
        {
            samples.Add((x, y));
            return y == 111 ? CollisionData.SOLID : CollisionData.NONE;
        });
        Assert.Equal((60, 102), samples[0]);
        Assert.Equal((60, 93), samples[1]);
        Assert.Equal((60, 111), samples[2]);
        Assert.Equal(2, hit.Contact);
        Assert.Equal(76, hit.Origin.X.Floor());
        Assert.Equal(0, Resolve(80, 100, 0, (_, _) => CollisionData.NONE).Contact);
    }

    [Fact]
    public void ImmunityLeavesOnlyTheLethalColumnAndTwoWeaponsExtendRecoil()
    {
        Assert.Equal((byte)1, Response(13, 0));
        Assert.Equal((byte)32, Response(13, 4));
        Assert.Equal((byte)3, Response(13, 7));
        Assert.Equal((byte)4, Response(13, 16));
        for (int column = 0; column < ColumnCount; column++)
        {
            Assert.Equal(column == 27 ? 127 : 0, (int)Response(5, column));
            Assert.Equal(column is 7 or 16, ExtendedHurt(column));
        }
        Assert.Equal((byte)0, Response(13, -1));
        Assert.Equal((byte)0, Response(13, ColumnCount));
        Assert.True(FromRight(-1, 110, 120));
        Assert.False(FromRight(1, 130, 120));
        Assert.False(FromRight(0, 119, 120));
        Assert.True(FromRight(0, 120, 120));
    }

    [SourceFact]
    public void DamageAndGeometryFollowTheReviewedImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        foreach (int row in new[] { 5, 13 })
        {
            int table = 0x86EF37 + rom.Number(0x86EF37 + 2 * row, 2);
            for (int column = 0; column < ColumnCount; column++)
                Assert.Equal(rom.Number(table + column), (int)Response(row, column));
        }
        Verify(0x86C58D, Hitbox);
        Verify(0x86C592, CollisionBox);
        Verify(0x86C319, HornHitbox);
        Assert.Equal(rom.Number(0x86C596), (int)Terrain.Inset);
        Assert.Equal(BoomerKuwangerControl.ContactDamage, rom.Number(0x878AC2));
        Assert.Equal(BoomerKuwangerControl.CeilingDamage, rom.Number(0x87917E));
        Assert.Equal(BoomerKuwangerControl.LiftPixels, rom.Number(0x87919F));

        void Verify(int address, Box box)
        {
            Assert.Equal(unchecked((sbyte)rom.Number(address)), box.Center.X.Floor());
            Assert.Equal(unchecked((sbyte)rom.Number(address + 1)), box.Center.Y.Floor());
            Assert.Equal(rom.Number(address + 2) * 2, box.Width.Floor());
            Assert.Equal(rom.Number(address + 3) * 2, box.Height.Floor());
        }
    }

    internal static Func<int, int, CollisionData> RoomTiles(int stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", $"{stage:D2}.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the reviewed X1 image.";
        }
    }
}
