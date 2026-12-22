using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class DashSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = Mock.Of<ITexture>(t => t.Width == box.Width.Floor() && t.Height == box.Height.Floor());
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    // Independent hashes of native sheet 00/18/5D/5F/5E indices from the
    // three transfer payloads, mirrored around the same integer origin.
    [Fact]
    public void X2DashRenderUploadsEveryOriginalLayerWithoutLosingWhiteIndices()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.X2DashResource);
        Assert.NotNull(stream);
        Assert.Equal(4454, stream.Length);
        var mock = Mock.Get(engine);
        mock.Setup(e => e.CreateEmptyTexture(64, 64, Format.L8))
            .Returns(() => new LevelReaderTests.MemoryTexture(64, 64, Format.L8));
        using var sheet = new DashSheet();
        engine.BuildX2DashGraphics(sheet, stream);
        Assert.Equal(30, sheet.FrameCount);
        string[] digest =
        [
            "5D5524A05B98C4E7D718F51213E070002F9314E24E6AB9816938C531B5FAFE3A",
            "9559A01EBB53CB11B27D55B393AEE14903AA152B12D872CC101656256BF1D6AA",
            "752B1DA8375237A9059C147D96A884C2AC8644B5A51A30D87610537A7D6A0D5D",
            "88C95DEFB6DF8B063ADF032994973DF75BE003A10F1919B95DD43819CD630761",
            "1FDC2B014A3693E45B18B46886E4416CA058143AFF9F696F3C050934D5EF2753",
            "82B103B48CDAA2192DB09C1325E82F5E74EFAD674B573E4BE6500E0CEB4B8D8C"
        ];
        for (int i = 0; i < digest.Length; i++)
        {
            using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            for (int layer = 0; layer < 5; layer++)
            {
                var frame = sheet.GetFrame(5 * i + layer);
                Assert.Equal(new Vector(-26, -16), frame.BoundingBox.Mins);
                var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
                for (int y = 0; y < 64; y++)
                    hash.AppendData(texture.Bytes, texture.Pitch * y, 64);
            }
            Assert.Equal(digest[i], Convert.ToHexString(hash.GetHashAndReset()));
        }

        var source = new DashSheet();
        XSharp.Engine.Entities.Player.AddPlayerSequences(source);
        engine.BuildPlayerArmorGraphics(source, sheet);
        PrepareX2Boots();
        ObserveWeaponRequestsWithoutAllocatingEntities(_ => { });
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.LEFT;
        player.Tick(Keys.NONE, true);
        var part = new ArmorPartEquipment(OriginalGame.X2);
        engine.EquipArmor(new ArmorLoadout { Arms = part, Legs = part, Body = part });
        var cell = source.GetFrameSequence("ShootPreDashing")[0];
        void Check(params int[] expected)
        {
            mock.Invocations.Clear();
            engine.RenderX2Dash(player.CurrentAnimation, null!, 58, cell);
            var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(expected.Length, draws.Length);
            for (int i = 0; i < draws.Length; i++)
                if (expected[i] >= 0)
                    Assert.Same(sheet.GetFrame(expected[i]).Texture, draws[i].Arguments[0]);
                else
                    Assert.IsNotType<LevelReaderTests.MemoryTexture>(draws[i].Arguments[0]);
        }
        Check(20, 22, 23, 24);
        engine.EquipArmor(ArmorParts.Helmet, part);
        Check(21, 22, 23, 24);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        Check(21, 22, -1, 24);
        Assert.True(engine.UsesX2DashBase);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
        Check(-1, 22, -1, 24);
        Assert.False(engine.UsesX2DashBase);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2DashRenderKeepsTheNativePivotThroughStop(bool shooting, bool airborne)
    {
        var sheet = new DashSheet();
        XSharp.Engine.Entities.Player.AddPlayerSequences(sheet);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[0] = sheet;
        if (airborne)
            PrepareX2Boots();
        ObserveWeaponRequestsWithoutAllocatingEntities(_ => { });
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        if (airborne)
        {
            player.Origin = (128, 110);
            player.ClearFloorContact();
            player.Fall();
        }
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int step = 1; step <= 8; step++)
        {
            player.Tick((step <= 6 ? Keys.DASH : Keys.NONE) | (shooting && step == 1 ? Keys.SHOT : Keys.NONE), true);
            var before = (player.Origin, player.Velocity, player.Hitbox);
            var calls = Mock.Get(engine).Invocations;
            calls.Clear();
            player.DrawPose();
            var draw = Assert.Single(calls.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)));
            var box = (Box)draw.Arguments[3];
            // X2 sheet 00, images 54/57 and 56/59. Right-facing graphics
            // mirror the native cell at -x-width, before world translation.
            var expected = step is >= 4 and <= 7 ? new Vector(-15, -9) : new Vector(-10, -15);
            Assert.Equal(expected, box.LeftTop - player.PixelOrigin);
            Assert.Equal(before, (player.Origin, player.Velocity, player.Hitbox));
        }
    }
}
