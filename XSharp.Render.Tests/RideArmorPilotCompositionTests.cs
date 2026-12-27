#nullable enable
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;
using GameKeys = XSharp.Engine.Keys;

namespace XSharp.Render.Tests;

public sealed partial class RideArmorPilotRenderTests
{
    // $04:B70A selects X3 resource 01B8 for all four enhancement chips.
    // Resolve the expected colors from the supplied OBJ1 packet without
    // consulting the palette currently bound by the player or its equipment.
    private static IReadOnlyDictionary<int, int> ReadHyperChipColors()
    {
        using var data = Assembly.Load("XSharp.Assets.X3").GetManifestResourceStream("Capsules/X3/ArmorCapsulePalettesX3.json");
        Assert.NotNull(data);
        var row = X3CapsulePalettes.Read(data).Programs.Single(p => p.Resource == 0x1B8).Writes.Single();
        Assert.Equal(0x0CA580, row.SourceAddress);
        Assert.Equal(0x90, row.Destination);
        var colors = new Dictionary<int, int>();
        for (int index = 1; index < 16; index++)
        {
            // The two whites on the common atlas exchange slots in X3 OBJ1.
            int word = row.Colors[index switch { 1 => 13, 13 => 1, _ => index }];
            int r = (word & 31) << 3, g = (word >> 5 & 31) << 3, b = (word >> 10 & 31) << 3;
            colors.Add(Player.PALETTE[index].ToBgra() & 0xFFFFFF, (r << 16) | (g << 8) | b);
        }
        return colors;
    }

    // Keep the actual launch positions. The pilot can still overlap the hull,
    // so compare the bare vehicle and the complete pair in separate passes.
    // The expected pass submits the known jump cell directly, bypassing both
    // vehicle pilot hooks and the player's presentation state selection.
    private static void VerifyAirSeparation(BaseEngine engine, Sprite armor,
        Func<Action<IRenderTarget>, int[]> read, Action<IRenderTarget> pair)
    {
        var player = engine.Player;
        var jump = player.SpriteSheet.GetFrameSequence("Jumping");
        var actorDirection = player.Direction;
        var armorDirection = armor.Direction;
        for (int visit = 1; visit <= 4; visit++)
        {
            if (visit > 1)
            {
                player.PushKeys(GameKeys.JUMP);
                AdvanceActor(player);
                AdvanceActor(armor);
            }
            Assert.Null(player.MountedVehicle);
            Assert.True(player.Visible);
            // X2 $2F and X3 $3F spend the first tick on the launch visit.
            int index = visit < 4 ? 0 : 3;
            Assert.True(player.AirPresentation is { } air && air.Image == (visit < 4 ? 23 : 24) &&
                air.Ticks == (visit < 4 ? 4 - visit : 4), $"Unexpected air pose at visit {visit}: {player.AirPresentation}, {player.State}, position {player.Origin}, velocity {player.Velocity}.");
            if (visit == 3) continue;
            Assert.True(engine.TryGetPlayerArmorLayers(jump[index], engine.PlayerArmorEquipment, out var layers));
            Assert.NotNull(layers.Arms);
            Assert.NotNull(layers.Legs);
            Assert.NotNull(layers.Body);
            foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
            {
                player.Direction = armor.Direction = facing;
                string context = $"{armor.CurrentAnimationName} {facing} airborne visit {visit}";
                var bare = read(armor.CurrentAnimation.Render);
                Check(bare, read(armor.Render), $"{context} empty hull");
                var expected = read(target =>
                {
                    armor.CurrentAnimation.Render(target);
                    player.CurrentAnimation.Render(target, layers.Base);
                    player.CurrentAnimation.Render(target, layers.Arms);
                    player.CurrentAnimation.Render(target, layers.Legs);
                    player.CurrentAnimation.Render(target, layers.Body);
                });
                Assert.False(expected.SequenceEqual(bare), $"{context} has no visible jump pixels.");
                Check(expected, read(pair), context);
            }
            player.Direction = actorDirection;
            armor.Direction = armorDirection;
        }
    }
}
