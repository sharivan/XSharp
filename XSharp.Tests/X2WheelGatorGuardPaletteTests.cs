using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;
using Body = XSharp.Bosses.X2.WheelGatorControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WheelGator GuardWithGraphics(bool hit)
    {
        var boss = GatorAtDecision(true);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(WheelGatorShot).AssemblyQualifiedName!] = new PrecacheAction(typeof(WheelGatorShot)) { Called = true };
        Get<Dictionary<string, int>>("spriteSheetsByName").Remove(WheelGatorAtlas.Sheet);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(new MemorySheet());
        engine.PrecachePalette("flashingPalette", Enemy.FLASHING_PALETTE);
        typeof(WheelGatorAtlas).GetMethod("Precache", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [engine]);
        boss.CreateResources();
        boss.CheckTouchingEntities = false;
        boss.KillOnOffscreen = false;
        engine.Player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        var input = new Body.Input(0, 0, 16, 16, ForceGuard: true, ResolvedHit: hit ? new Body.Hit(1, 5, false) : null);
        boss.Control.Advance(input, () => throw new InvalidOperationException());
        boss.Health = boss.Control.Health;
        Assert.Equal(Body.Phase.Guard, boss.Control.Current);
        return boss;
    }

    private void ShowGatorFrame(WheelGator boss, long frame)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        boss.PreThink();
        boss.DoFrame();
    }

    // Rebuild all fifteen visible BGR555 words in OBJ order from the
    // actual indexed atlas. Compare against the CP3 room upload.
    private static byte GatorRow(Palette palette)
    {
        ReadOnlySpan<byte> indices = [8, 4, 11, 9, 15, 6, 7, 10, 12, 13, 14, 5, 2, 3, 1];
        Span<byte> bytes = stackalloc byte[30];
        Assert.Equal(0, palette.GetColor(0).A);
        for (int i = 0; i < indices.Length; i++)
        {
            var color = palette.GetColor(indices[i]);
            Assert.Equal(255, color.A);
            Assert.Equal(0, (color.R | color.G | color.B) & 7);
            int packed = color.R >> 3 | color.G << 2 | color.B << 7;
            BinaryPrimitives.WriteUInt16LittleEndian(bytes[(i * 2)..], (ushort)packed);
        }
        string digest = Convert.ToHexStringLower(SHA256.HashData(bytes));
        return digest switch
        {
            "fa49724cc8eb938e0785afd052c32cb7511fe44e2903e16ddf8e2a8ef5118a8f" => 0,
            "5f10223c097a7025360b87af7c03045575d7a2122ca125155ac1680cafd101a4" => 4,
            "ad60a5b1bd49f94f8db722fe83e9fa02941ba90602843e68f8973f28b8b3f198" => 5,
            _ => throw new InvalidOperationException($"Unknown OBJ colors for {palette.Name} ({digest})")
        };
    }

    [Theory]
    [InlineData(-1, 1, false, 150, "672b599c7fa06a53c406c16556592f584dbe2fd54bcddb0ed3008e0d3f471826")]
    [InlineData(2, 0, false, 169, "e72e3b7bd7b7226da61d06836d862c3ae113cbe1cff55a9b29f934231224b551")]
    [InlineData(0, 1, false, 417, "62e669b9e3767d6f1af4172ba03c60142d1ee3156276c49223616334466059f4")]
    [InlineData(-1, 251, true, 150, "7d7eb430f8843b1681f57deb475d96d3dbb9f0efaaa39dbb7d01e6b98c8e9233")]
    public void WheelGatorGuardPaletteFollowsEveryVisit(int column, int first, bool hit, int turns, string expected)
    {
        using var graphics = new StageGraphics(engine);
        var boss = GuardWithGraphics(hit);
        var rows = new byte[turns];
        for (int i = 0; i < turns; i++)
        {
            Assert.NotEqual(Body.Phase.Decide, boss.Control.Current);
            if (i == 54 && column >= 0)
            {
                Assert.Equal(Body.Phase.Intercept, boss.Control.Current);
                AtGator((byte)column, boss, -38);
            }
            ShowGatorFrame(boss, first + i);
            rows[i] = GatorRow(boss.Palette);
        }
        Assert.Equal(Body.Phase.Decide, boss.Control.Current);
        Assert.Equal(expected, Convert.ToHexStringLower(SHA256.HashData(rows)));
        ShowGatorFrame(boss, first + turns);
        Assert.Equal(WheelGatorAtlas.Sheet, boss.Palette.Name);
    }

    [Fact]
    public void WheelGatorGuardPaletteReflectsTheNewMaskOnAChainHitThenClearsOnRecoil()
    {
        using var graphics = new StageGraphics(engine);
        var boss = GuardWithGraphics(false);
        var chain = AtGator(12, boss, -4);
        byte[] rows = [5, 0, 0, 4, 4, 0];
        for (int i = 0; i < rows.Length; i++)
        {
            ShowGatorFrame(boss, i + 1);
            Assert.Equal(rows[i], GatorRow(boss.Palette));
            if (i == 0)
            {
                Assert.Equal((Body.Phase.Recoil, 27, 59), (boss.Control.Current, boss.Control.Health, boss.Control.Flash));
                chain.Origin += (0, 100);
            }
        }
    }

    [Fact]
    public void WheelGatorGuardPaletteSurvivesNamedRestoreAndClearsOnTheLethalHit()
    {
        var body = GatorAtDecision(true, health: 5).Control;
        var input = new Body.Input(0, 0, 16, 16);
        static byte NoDraw() => throw new InvalidOperationException();
        body.Advance(input with { ForceGuard = true }, NoDraw);
        Assert.False(body.Advance(input with { Frame = 1 }, NoDraw).GuardColors);
        var restored = BossSnapshot.Restore(body);
        Assert.True(restored.Advance(input with { Frame = 2 }, NoDraw).GuardColors);
        var hit = restored.Advance(input with { Frame = 3, ResolvedHit = new Body.Hit(12, 5, false) }, NoDraw);
        Assert.False(hit.GuardColors);
        Assert.Equal(Body.Phase.Defeat, restored.Current);
    }
}
