using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $03:A181..A1A4 chooses the helmet and overlay sheets and calls the
    // equipment palette service. $04:B70A..B719 selects $01B8 for all chips.
    [Theory]
    [InlineData(RideArmorModels.Chimera, false)]
    [InlineData(RideArmorModels.Kangaroo, true)]
    [InlineData(RideArmorModels.Hawk, false)]
    [InlineData(RideArmorModels.Frog, true)]
    public void X3HyperPilotLeavesTheChargeFlashBehindAndRestoresAllFourJumpLayers(
        RideArmorModels model, bool hyperCharge)
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        var pilot = Assert.IsType<Probe>(armor.Rider);
        pilot.DismountVehicle(Vector.NULL_VECTOR);
        pilot.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        engine.PrepareNativeArmorWeapons();
        var gold = Mock.Of<Palette>();
        var flash = Mock.Of<Palette>();
        string normal = X3CapsulePalettes.PlayerKey(0x1B8);
        Set("precachedPalettes", new List<Palette> { gold, flash });
        Set("precachedPalettesByName", new Dictionary<string, int> { [normal] = 0, ["chargeLevel4Palette"] = 1 });
        var chip = new ArmorPartEquipment(OriginalGame.X3, true);
        var equipment = new ArmorLoadout { Helmet = chip, Arms = chip, Body = chip, Legs = chip };
        engine.EquipArmor(equipment);
        Assert.True(engine.TrySelectWeapon(hyperCharge ? BaseEngine.HyperChargeWeaponId : null!));
        Assert.True(engine.UsesX3HyperChipPalette);
        Assert.Same(gold, pilot.Palette);

        // Use the actual palette timer for a stored second shot or Hyper Charge.
        if (hyperCharge)
            engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 7168);
        else
            pilot.RestoreNativeBusterCharge(new(200, 0, 1, 1, 4, 0, 2));
        var update = typeof(Player).GetMethod("UpdateBusterChargeEffects", PilotFlags)!;
        for (int tick = 0; tick < 8 && pilot.Palette != flash; tick++)
        {
            TickOnlyWeaponInput(pilot, Keys.NONE);
            update.Invoke(pilot, null);
        }
        Assert.Same(flash, pilot.Palette);
        Assert.True(armor.DeployAtStation(pilot, model, armor.Origin));
        Assert.False(pilot.HyperChargeActive);
        Assert.Equal(0, pilot.NativeBusterChargeState.PaletteLevel);
        Assert.Same(gold, pilot.Palette);

        // Exercise every cockpit cell reached by the native selector rows.
        var select = typeof(ChimeraRideArmor).GetMethod("SelectPilotPose", PilotFlags)!;
        var seen = new HashSet<PilotCell>();
        foreach (var selector in Enum.GetValues<RidePose>())
        for (int age = 0; age < 128; age++)
        {
            int image = RideArmorArt.Image(engine.RideArmorScripts, selector, age + 1);
            Assert.True(RideArmorPilotPose.TryGet(OriginalGame.X3, image, out var pose));
            if (!seen.Add(pose.Cell)) continue;
            select.Invoke(armor, [selector, age]);
            Assert.Equal(image, armor.PilotImage);
            Assert.True(engine.TryGetRideArmorPilotLayers(pose.Cell, equipment, out var layers));
            var draws = DrawRideArmor(armor);
            Assert.Equal(4, draws.Length);
            Assert.Same(layers.Base.Texture, draws[0].Texture);
            Assert.Same(layers.Arms.Texture, draws[1].Texture);
            Assert.Same(layers.Body.Texture, draws[2].Texture);
            Assert.All(draws.Take(3), part => Assert.Same(gold, part.Palette));
        }
        Assert.Equal(5, seen.Count);

        // $03:A1FB restores the ordinary armor family. The device-free
        // sequence uses a blank texture but the production jump cell bounds.
        var row = pilot.SpriteSheet.GetFrameSequence("Jumping");
        row.Clear();
        row.OriginOffset = -Consts.HITBOX.Origin - Consts.HITBOX.Mins;
        row.Hitbox = Consts.HITBOX;
        var jump = row.AddFrame(1, 0, 6, 148, 25, 37, 3);
        row.AddFrame(-5, 1, 37, 148, 15, 41);
        engine.BuildPlayerArmorGraphics(pilot.SpriteSheet, art);
        Assert.True(engine.TryGetPlayerArmorLayers(jump, equipment, out var airborne));
        armor.CheckTouchingEntities = false;
        armor.StationHeld = false;
        foreach (var keys in new[] { Keys.UP | Keys.JUMP, Keys.JUMP })
        {
            armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
            armor.PreThink();
            pilot.Tick(keys, animate: true);
            armor.DoFrame();
            armor.PostThink();
        }
        Assert.True(pilot.Visible);
        Assert.Null(armor.PilotImage);
        Assert.True(pilot.AirPresentation is { Image: 23, Ticks: 3 });
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        pilot.DrawPose();
        var jumpDraws = mock.Invocations.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(4, jumpDraws.Length);
        Assert.Same(airborne.Base.Texture, jumpDraws[0].Arguments[0]);
        Assert.Same(airborne.Arms.Texture, jumpDraws[1].Arguments[0]);
        Assert.Same(airborne.Legs.Texture, jumpDraws[2].Arguments[0]);
        Assert.Same(airborne.Body.Texture, jumpDraws[3].Arguments[0]);
        Assert.All(jumpDraws, call => Assert.Same(pilot.Palette, call.Arguments[1]));
    }
}
