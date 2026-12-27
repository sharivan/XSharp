using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // tools/parity/test_x3_player_requests.py, $04:A009. A mapped Jump
    // edge requests the vehicle action. The pilot's first visit already
    // consumes one tick of selector 03 even before the chassis moves.
    [Fact]
    public void RideArmorPilotJumpStartsOnTheFollowingDispatchAndRenderingDoesNotAdvanceIt()
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        armor.StationHeld = false;
        armor.Direction = Direction.RIGHT;
        armor.ApplySolidContact(armor.Rider, Direction.DOWN, 0, 0);
        var think = typeof(ChimeraRideArmor).GetMethod("OnThink", PilotFlags)!;
        for (int visit = 1; visit <= 12; visit++)
        {
            var keys = visit == 4 ? Keys.JUMP : Keys.NONE;
            armor.ReadRiderInput(armor.Rider, keys, keys);
            think.Invoke(armor, null);
            Assert.Equal(visit < 4 ? ChimeraState.Idle : ChimeraState.Jumping, armor.Phase);
            Assert.Equal(visit < 8 ? 0 : visit < 12 ? 16 : 18, armor.PilotImage);
            Assert.Equal(FixedSingle.FromSubpixels(visit <= 4 ? 0 : -0x553), armor.Velocity.Y);
            Assert.Equal(new Vector(128.75, 159.125), armor.Origin);
            var draws = DrawRideArmor(armor);
            Assert.Equal(2, draws.Length);
            Assert.Equal(new Vector(visit is >= 8 and < 12 ? 117 : 116, visit is >= 8 and < 12 ? 125 : 124),
                draws[0].Box.LeftTop);
            Assert.Equal(draws, DrawRideArmor(armor));
        }
    }

    [Fact]
    public void RideArmorPilotKeepsItsOwnClockDuringRecoilAndBlinksOnlyWithDamage()
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        armor.StationHeld = false;
        var type = typeof(ChimeraRideArmor);
        var think = type.GetMethod("OnThink", PilotFlags)!;
        type.GetMethod("Enter", PilotFlags)!.Invoke(armor, [ChimeraState.Boarding]);
        for (int visit = 1; visit <= 7; visit++)
        {
            think.Invoke(armor, null);
            Assert.Equal(1, armor.PilotImage);
        }
        type.GetField("recoil", PilotFlags)!.SetValue(armor, 0x100);
        think.Invoke(armor, null);
        Assert.Equal(2, armor.PilotImage);
        Assert.Equal(1, armor.CurrentAnimation.CurrentFrame);
        armor.InvisibleOnNextFrame = true;
        Assert.Empty(DrawRideArmor(armor));
        type.GetField("warningInterval", PilotFlags)!.SetValue(armor, 29);
        type.GetField("warningTicks", PilotFlags)!.SetValue(armor, 30);
        var pilot = Assert.Single(DrawRideArmor(armor));
        Assert.NotSame(chassis.GetFrameSequence("Chimera")[1].Texture, pilot.Texture);
    }

    [Fact]
    public void RideArmorPilotUsesTheEquippedHelmetArmsAndChestBeforeTheChassis()
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        var equipment = new ArmorLoadout
        {
            Helmet = new(OriginalGame.X3, true),
            Arms = new(OriginalGame.X1),
            Legs = new(OriginalGame.X3, true),
            Body = new(OriginalGame.X2)
        };
        engine.EquipArmor(equipment);
        int count = art.FrameCount;
        var draws = DrawRideArmor(armor);
        Assert.Equal(4, draws.Length);
        Assert.True(engine.TryGetRideArmorPilotLayers(PilotCell.Wide, equipment, out var layers));
        Assert.Null(layers.Legs);
        Assert.Same(layers.Base.Texture, draws[0].Texture);
        Assert.Same(layers.Arms.Texture, draws[1].Texture);
        Assert.Same(layers.Body.Texture, draws[2].Texture);
        Assert.Same(chassis.GetFrameSequence("Chimera")[0].Texture, draws[3].Texture);
        Assert.Equal(new Vector(1301, 674), layers.Base.SourceBox.LeftTop);
        Assert.Equal(new Vector(355, 1043), layers.Arms.SourceBox.LeftTop);
        Assert.Equal(new Vector(828, 1781), layers.Body.SourceBox.LeftTop);
        Assert.All(draws.Take(3), draw => Assert.Equal(draws[0].Box, draw.Box));

        engine.EquipArmor(ArmorParts.Helmet, null);
        var blue = DrawRideArmor(armor);
        Assert.Equal(4, blue.Length);
        Assert.NotSame(draws[0].Texture, blue[0].Texture);
        Assert.Same(draws[1].Texture, blue[1].Texture);
        Assert.Same(draws[2].Texture, blue[2].Texture);
        Assert.Equal(count, art.FrameCount);
    }
}
