using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void X3UpwardRecoveryPresentsTheRetainedTerminalCellBeforeAnyFallAnimationTick(
        bool helmet, bool arms, bool steer)
    {
        PrepareX2Boots("x3");
        using var art = new PilotSheet();
        var chip = new ArmorPartEquipment(OriginalGame.X3, true);
        var equipment = new ArmorLoadout { Helmet = helmet ? chip : null, Arms = arms ? chip : null, Legs = chip };
        engine.EquipArmor(equipment);
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        // Supply texture-backed blue cells too. Unhelmeted X draws
        // the blue frame before the equipped arm and leg layers.
        using var blue = new PilotSheet();
        var row = blue.AddFrameSquence("Falling");
        row.OriginOffset = -Consts.HITBOX.Origin - Consts.HITBOX.Mins;
        row.Hitbox = Consts.HITBOX;
        var first = row.AddFrame(1, 5, 80, 150, 23, 41, 4);
        var last = row.AddFrame(5, 6, 108, 150, 27, 42, 1, true);
        var active = player.SpriteSheet.GetFrameSequence("Falling");
        active.Clear();
        active.AddRepeated(first, 4);
        active.Add(last);
        active.LoopFromFrame = 4;
        engine.BuildPlayerArmorGraphics(blue, art);
        engine.BuildNativePlayerArmorGraphics(art);
        Assert.True(engine.TryGetPlayerArmorLayers(last, equipment, out var falling));

        // Use the controller clock only. The current animation can still
        // point at the first Falling cell when rendering resumes.
        player.Origin = (128, 400);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < 33; i++) player.Tick(Keys.UP | Keys.DASH);
        Assert.True(player.RecoveringAirDash);
        var mock = Mock.Get(engine);
        for (int tick = 1; tick <= (steer ? 7 : 8); tick++)
        {
            player.Tick(steer && tick == 7 ? Keys.LEFT : Keys.NONE);
            var before = player.ArmorAirDashState;
            Assert.True(player.TryGetNativeArmorPose(out var pose));
            Assert.Equal(tick < 3 ? 27 : tick < 6 ? 26 : 40, pose.Image);
            var expected = falling;
            if (tick < 6)
                Assert.True(engine.TryGetNativePlayerArmorLayers(pose, equipment, out expected));
            mock.Invocations.Clear();
            player.DrawPose();
            var draws = mock.Invocations.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(arms ? 3 : 2, draws.Length);
            Assert.Same(expected.Base.Texture, draws[0].Arguments[0]);
            if (arms) Assert.Same(expected.Arms.Texture, draws[1].Arguments[0]);
            Assert.Same(expected.Legs.Texture, draws[^1].Arguments[0]);
            Assert.Equal(before, player.ArmorAirDashState);
        }
        Assert.False(player.RecoveringAirDash);
    }

    // The two $05 tables point to the same three contiguous uploads.
    // The helmet's last tile differs where earlier pieces cover it. The
    // chest has a visible difference, so it cannot use this projection.
    [ContactSourceFact]
    public void X3UpwardTerminalCellSharesOnlyTheVerifiedFallingLayers()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Upload(int pointer, int image)
        {
            int table = rom.Number(pointer, 2);
            return 0x050000 | ((table + rom.Number(0x050000 | (table + 2 * image), 2)) & 0xFFFF);
        }
        int list = Upload(0x06B26C, 40);
        Assert.Equal(Upload(0x06B268, 27), list);
        int start = rom.Number(list + 1, 3);
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(i < 2 ? 512 : 160, 16 * rom.Number(list + 6 * i));
            Assert.Equal(start + 512 * i, rom.Number(list + 6 * i + 1, 3));
            Assert.Equal(i < 2 ? 0x6000 + 256 * i : 0xE200, rom.Number(list + 6 * i + 4, 2));
        }
        SpriteFrame Frame(int sheet, int image) => SpriteExtractor.Frames(rom, sheet).Frames[image];
        foreach (var (up, down) in new[] { (0x33, 0), (0x35, 0x5D), (0x37, 0x5F) })
            Assert.Equal(Frame(up, 40).Address, Frame(down, 27).Address);

        // Compare only visible indices, in OAM priority order. No capture
        // or generated graphics are needed for this equality check.
        int VisibleIndex(SpriteFrame frame, int x, int y)
        {
            foreach (var part in frame.Parts)
            {
                int u = x - part.X, v = y - part.Y;
                if (u < 0 || u >= part.Size || v < 0 || v >= part.Size) continue;
                int tile = part.Tile + (u >> 3) + 16 * (v >> 3);
                int address = start + tile * 32 + (v & 7) * 2;
                int index = 0;
                for (int plane = 0; plane < 4; plane++)
                    if ((rom.Number(address + (plane & 1) + (plane >> 1) * 16) & (128 >> (u & 7))) != 0)
                        index |= 1 << plane;
                if (index != 0) return index;
            }
            return 0;
        }
        bool Equivalent(SpriteFrame first, SpriteFrame second)
        {
            foreach (var part in first.Parts.Concat(second.Parts))
            {
                Assert.Equal(0, part.Flags & 0xC1);
                Assert.InRange(part.Tile + (part.Size == 16 ? 17 : 0), 0, 36);
                for (int x = part.X; x < part.X + part.Size; x++)
                for (int y = part.Y; y < part.Y + part.Size; y++)
                    if (VisibleIndex(first, x, y) != VisibleIndex(second, x, y)) return false;
            }
            return true;
        }
        Assert.True(Equivalent(Frame(0x34, 40), Frame(0x18, 27)));
        Assert.False(Equivalent(Frame(0x36, 40), Frame(0x5E, 27)));
    }
}
