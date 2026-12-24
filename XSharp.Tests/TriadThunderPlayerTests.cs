using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, X3TriadThunderWeapon Field) BeginTriad(bool airborne = false)
    {
        PrepareSpecialSlots(1);
        RegisterTriadForSlotTests();
        engine.Camera.LeftTop = (0, 128);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Landed);
        if (airborne)
        {
            player.Tick(Keys.RIGHT | Keys.JUMP);
            player.Origin = (72, 160);
            Assert.False(player.Landed);
            Assert.True(player.Velocity.Y < 0);
        }
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var field = Assert.Single(engine.Entities.OfType<X3TriadThunderWeapon>());
        field.CreateResources();
        field.NotifySpawn();
        field.PostSpawn();
        return (player, field);
    }

    [Fact]
    public void TriadThunderAirCastCancelsAscentAndClampsBeforeApplyingAcceleration()
    {
        var (player, field) = BeginTriad(airborne: true);
        Assert.Equal((byte?)27, player.TriadCastImage);
        var origin = player.Origin;
        for (int tick = 1; tick <= 30; tick++)
        {
            player.Tick(Keys.RIGHT | Keys.JUMP);
            AdvanceSpecialSlot(field);
            var step = new Vector(0, System.Math.Min(tick, 23) * 0.25);
            origin += step;
            Assert.Equal(step, player.Velocity);
            Assert.Equal(origin, player.Origin);
            Assert.Equal((byte?)27, player.TriadCastImage);
            Assert.Equal(0, field.Damage);
        }
    }

    [ContactSourceFact]
    public void TriadThunderScriptAndPlayerExitMatchX3()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(rom.Read(0x3FD2B9, 36), X3TriadCastPose.Script.ToArray());
        Assert.Equal(Convert.FromHexString("A50F100320EAA64CFBB8"), rom.Read(0x04A305, 10));
        Assert.Equal(Convert.FromHexString("0000000040"), rom.Read(0x06B320, 5));
        Assert.Equal(Convert.FromHexString("04821BFDFF"), rom.Read(0x3FCF2A, 5));
        Assert.Equal(Convert.FromHexString("34D3"), rom.Read(0x06B26C, 2));
    }

    [Fact]
    public void TriadThunderAndRaySplasherRenderAllOriginalPlayerLayers()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.TriadCastResource);
        Assert.NotNull(stream);
        var mock = Mock.Get(engine);
        mock.Setup(e => e.CreateEmptyTexture(64, 64, Format.L8))
            .Returns(() => new LevelReaderTests.MemoryTexture(64, 64, Format.L8));
        using var sheet = new DashSheet();
        engine.BuildTriadCastGraphics(sheet, stream);
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal(85, sheet.FrameCount);
        // Independently decoded $05:D334 transfers and all five OBJ lists per image.
        string[] digest =
        [
            "9F9DB8D1174F260232215556C5B4C5FD0CA81EA17E9A29394E4DE7A27C952B6F",
            "C70F62D7E4620A952622F08E497B1A064C7967ED6E16D164CFA529C7FD679910",
            "CFDE075B95AE9E8063F62052DFEC6A26B5E3C93063278D0AE0D6932D8442C6E1",
            "AECB8A94C9BC908CA8671555EF697822C11878CD2F4A280242DC4025C0005A7E",
            "7387AA7DC67539A56D6A1044225A0F0881297BD6C7BBA226D0F9E23DF5326054",
            "A12A116B160841009329FDD9B0E154E78098FBABE85D2191628C5873B9C63E41",
            "6E8588C7B0F950D0309F14E63EE5B48749FBEDCB842E319A23ED3722B4E63895",
            "E6B5D83573A96BA986AB9F410B047D28C39A1A8D2ECE9A274287ACF56A41928B",
            // Ray Splasher 35..38, 40, 44..47. All five layers fit, including
            // 152 and 147 visible cannon pixels for both ground and air.
            "541F9FED7133320D6440188B1FB4AFF9A4E2BE74392DF7E228AA7DFDD884E81C",
            "E20217BC9D91E77E036D4C6A59E396239EEFD7C0F13DA39B95F5DE890E5574BC",
            "3B710E20157B636E29866FBFF717C91C1D8B454EC63337E449C5A9CD8B48A27D",
            "A492C5525F466A300607F9E33A4F20C894D037FD5727CE589E7E3D39C334507E",
            "DC17D99FBD6A0F104F845E9B133CCF5FBFA28B4C8C84E8FCA5166A2FF8C506B7",
            "AB9502EE49ACF33555CCFE75FD32AA39DCB4237C1445CCE63A5B4791A74F981A",
            "BA5F618765A4A66E7A59AA8888D4DBFA59F31DF1815C470EA86A94388D138549",
            "BE918B19E23E3E661D61DDDA474E83B8D4E943EF4C5EDC4F3CB3413C9C37A545",
            "BA285DA97896BB17D22CA7CD25FBA3C4FE94234BA2A2C1899251B45258D06EBF"
        ];
        for (int i = 0; i < digest.Length; i++)
        {
            using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            for (int layer = 0; layer < 5; layer++)
            {
                var frame = sheet.GetFrame(5 * i + layer);
                Assert.Equal(new Vector(-32, i is 10 or 11 ? -40 : -32), frame.BoundingBox.Mins);
                var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
                for (int y = 0; y < 64; y++)
                    hash.AppendData(texture.Bytes, texture.Pitch * y, 64);
            }
            Assert.Equal(digest[i], Convert.ToHexString(hash.GetHashAndReset()));
        }

        var (player, field) = BeginTriad();
        var part = new ArmorPartEquipment(OriginalGame.X3);
        engine.EquipArmor(new ArmorLoadout { Arms = part, Body = part, Legs = part });
        for (int tick = 1; tick <= 210; tick++)
        {
            player.Tick(Keys.NONE);
            AdvanceSpecialSlot(field);
            if (tick == 84) engine.EquipArmor(ArmorParts.Helmet, part);
            if (tick is not (1 or 24 or 84 or 210)) continue;
            int first = tick is 1 or 210 ? 30 : 25;
            int[] expected = [first + (tick >= 84 ? 1 : 0), first + 2, first + 3, first + 4];
            mock.Invocations.Clear();
            player.DrawPose();
            var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(expected.Length, draws.Length);
            for (int i = 0; i < expected.Length; i++)
                Assert.Same(sheet.GetFrame(expected[i]).Texture, draws[i].Arguments[0]);
        }
    }

    [Fact]
    public void TriadThunderExitChecksTheEndMarkerBeforeAdvancingThePlayerScript()
    {
        var (player, field) = BeginTriad();
        var start = player.Origin;
        for (int tick = 1; tick <= 211; tick++)
        {
            player.Tick(Keys.RIGHT);
            AdvanceSpecialSlot(field);
            Assert.Equal(start, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            byte? expected = tick switch
            {
                < 3 => 39, < 6 => 41, < 9 => 29, < 12 => 30, < 20 => 31,
                < 22 => 32, < 24 => 33, < 204 => 34, < 207 => 29,
                < 210 => 41, 210 => 39, _ => null
            };
            Assert.Equal(expected, player.TriadCastImage);
            if (expected.HasValue)
                Assert.Equal(tick switch { >= 24 and < 84 => 0x20, >= 84 and < 204 => 0x40, 210 => 0x80, _ => 0 }, field.CastPose!.Value.Flags);
            Assert.Equal(tick <= 210, field.Casting);
            Assert.Equal(tick is >= 25 and <= 210, field.Damage > 0);
        }
        AdvanceSpecialSlot(field);
        Assert.True(field.MarkedToRemove);
    }
}
