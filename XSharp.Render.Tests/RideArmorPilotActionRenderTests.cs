#nullable enable
using System.Drawing;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;
using GameKeys = XSharp.Engine.Keys;

namespace XSharp.Render.Tests;

public sealed partial class RideArmorPilotRenderTests
{
    private static void AdvanceActor(Sprite actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private static void BoardRabbit(RabbitRideArmor rabbit)
    {
        for (int step = 0; step < 100 && rabbit.Phase != RabbitRideArmorState.Standing; step++)
            AdvanceActor(rabbit);
        Assert.Equal(RabbitRideArmorState.Standing, rabbit.Phase);
    }

    // Use actual action dispatches with the rest of the stage frozen. Each
    // sample specifies the chassis and pilot images separately, followed by
    // the right-facing crop and the equipped pixel count outside the hull.
    // The references use the $6A head positions and the supplied chassis masks.
    private static void VerifyActions(BaseEngine engine, Sprite armor, Vector origin, Bitmap atlas,
        int[] background, Func<Action<IRenderTarget>, int[]> read, Action<IRenderTarget> pair)
    {
        var player = engine.Player;
        var vehicle = (IPlayerVehicle)armor;
        var previous = GameKeys.NONE;
        var x2Part = new ArmorPartEquipment(OriginalGame.X2);
        var x3Part = new ArmorPartEquipment(OriginalGame.X3);
        var native = armor is RabbitRideArmor ? x2Part : x3Part;
        var equipment = new ArmorLoadout { Helmet = native, Arms = native };
        var x2Arms = new ArmorLoadout { Helmet = x3Part, Arms = x2Part, Body = x3Part };
        var x3Arms = new ArmorLoadout { Helmet = x2Part, Arms = x3Part, Body = x2Part };
        var chip = new ArmorPartEquipment(OriginalGame.X3, true);
        var gold = new ArmorLoadout { Helmet = chip, Arms = chip, Legs = chip, Body = chip };
        var goldColors = armor is ChimeraRideArmor ? ReadHyperChipColors() : null;
        engine.EquipArmor(equipment);

        if (armor is RabbitRideArmor rabbit)
        {
            player.Origin = rabbit.Origin;
            player.Velocity = Vector.NULL_VECTOR;
            // Selector 09 closes the hatch in two eight-tick steps. X follows
            // its own head pivots while all three body images remain occupied.
            for (int i = 0; i < 100 && rabbit.Phase != RabbitRideArmorState.Mounting; i++)
                AdvanceActor(rabbit);
            Assert.Equal(RabbitRideArmorState.Mounting, rabbit.Phase);
            Sample(26, 26, new(355, 22, -18, -28), 132);
            Step(GameKeys.NONE, 8);
            Sample(25, 25, new(355, 22, -15, -34), 132, (x2Arms, 137));
            Step(GameKeys.NONE, 8);
            Sample(24, 24, new(355, 22, -12, -38), 132);
            BoardRabbit(rabbit);
            Step(GameKeys.JUMP, 2);
            Assert.Equal(RabbitRideArmorState.Jumping, rabbit.Phase);
            // The thrust companion at 36 must still draw the pilot for 12.
            Sample(36, 12, new(355, 22, -9, -38), 132);
            // Keep the rest of this ascent clear of the room ceiling.
            rabbit.NoClip = true;
            Step(GameKeys.JUMP | GameKeys.SHOT);
            Step(GameKeys.JUMP);
            Assert.Equal(RabbitRideArmorAttack.AirPunch, rabbit.Control.Attack);
            Sample(16, 16, new(383, 17, -6, -38), 195);
            Step(GameKeys.JUMP, 2);
            Sample(17, 17, new(405, 20, -5, -38), 199, (x2Arms, 200), (x3Arms, 202));
            Step(GameKeys.JUMP, 3);
            Sample(18, 18, new(405, 20, -4, -38), 192);
            Step(GameKeys.JUMP, 13);
            Step(GameKeys.UP);
            Step(GameKeys.UP | GameKeys.JUMP);
            Assert.Equal(RabbitRideArmorState.Dismounting, rabbit.Phase);
            var full = equipment with { Body = x2Part, Legs = x2Part };
            Sample(12, 12, new(355, 22, -9, -38), 132, (full, 138));
            engine.EquipArmor(full);
            Launch();
            Assert.Equal(RabbitRideArmorState.Falling, rabbit.Phase);
            Assert.Null(rabbit.Rider);
            return;
        }

        var x3 = (ChimeraRideArmor)armor;
        // Supply the support contact only on ground visits. Terrain in the
        // station room must not redirect the scripted walk, dash or ascent.
        x3.NoClip = true;
        Start(RideArmorModels.Chimera);
        player.DismountVehicle(Vector.NULL_VECTOR);
        player.MakeInvincible(60, blink: true);
        player.InvisibleOnNextFrame = true;
        Ground(GameKeys.NONE, 27);
        Assert.False(player.Blinking);
        Assert.False(player.InvisibleOnNextFrame);
        Assert.Equal(ChimeraState.Boarding, x3.Phase);
        Ground(GameKeys.NONE);
        Sample(1, 1, new(355, 22, -30, -19), 244);
        // $03:9CE0 restarts both boarding clocks. The source overlap
        // probe keeps image 1 through visit seven, then moves both to 2.
        Ground(GameKeys.NONE, 6);
        Sample(1, 1, new(355, 22, -30, -19), 244);
        Ground(GameKeys.NONE);
        Sample(2, 2, new(355, 22, -25, -29), 244);
        Ground(GameKeys.NONE, 12);
        Assert.Equal(ChimeraState.Idle, x3.Phase);

        // $03:9734 advances the walk selector on installation. Both clocks
        // reach 5 and 6 together. The dash below still separates the clocks.
        Ground(GameKeys.RIGHT, 10);
        Sample(5, 5, new(330, 20, -12, -37), 237);
        Ground(GameKeys.RIGHT, 4);
        Sample(6, 6, new(306, 18, -11, -37), 228, (x2Arms, 231), (x3Arms, 232));
        Ground(GameKeys.RIGHT | GameKeys.SHOT);
        Ground(GameKeys.NONE);
        Sample(13, 13, new(383, 17, -9, -35), 197);
        Ground(GameKeys.NONE, 2);
        Sample(14, 14, new(438, 22, -11, -35), 223);

        Start(RideArmorModels.Chimera);
        Ground(GameKeys.DASH, 8);
        Sample(0, 45, new(330, 20, -10, -34), 214);
        Ground(GameKeys.DASH, 8);
        // $6C and $6D move one pixel relative to the helmet on images 46
        // and 25. Exercise each shifted layer independently and together.
        Sample(45, 46, new(306, 18, -5, -33, ShiftShoulders: true), 201,
            (x2Arms, 209), (x3Arms, 205), (gold, 209));
        Ground(GameKeys.DASH | GameKeys.SHOT);
        Ground(GameKeys.DASH, 3);
        Sample(23, 23, new(438, 22, -9, -33), 223);

        Start(RideArmorModels.Chimera);
        Ground(GameKeys.JUMP);
        Step(GameKeys.JUMP, 4);
        Sample(0, 16, new(355, 22, -11, -34), 221);
        Step(GameKeys.JUMP, 4);
        Sample(16, 18, new(355, 22, -12, -35), 249);
        Step(GameKeys.JUMP | GameKeys.SHOT);
        Step(GameKeys.JUMP, 6);
        Assert.Equal(ChimeraState.AirPunch, x3.Phase);
        Sample(21, 21, new(438, 22, -10, -35), 224);

        Start(RideArmorModels.Kangaroo);
        Ground(GameKeys.SHOT, 62);
        Sample(25, 25, new(306, 18, -9, -33, ShiftShoulders: true), 224,
            (x2Arms, 232), (x3Arms, 228), (gold, 232));
        Ground(GameKeys.NONE, 4);
        Sample(30, 30, new(438, 22, -9, -33), 214);
        Ground(GameKeys.NONE, 4);
        Sample(31, 31, new(438, 22, -8, -32), 198);

        Start(RideArmorModels.Hawk);
        Ground(GameKeys.JUMP);
        Step(GameKeys.JUMP, 8);
        Step(GameKeys.JUMP | GameKeys.SHOT);
        Step(GameKeys.JUMP);
        Sample(39, 40, new(330, 20, -11, -35), 172);
        Step(GameKeys.JUMP, 3);
        Sample(40, 41, new(306, 18, -10, -35), 168);

        // Image 44 shares the head pivot of image 25 but retains the
        // ordinary arm and chest positions.
        Start(RideArmorModels.Hawk);
        Ground(GameKeys.DASH | GameKeys.SHOT, 5);
        Sample(43, 44, new(306, 18, -9, -33), 165, (x2Arms, 168), (x3Arms, 169), (gold, 168));

        Start(RideArmorModels.Chimera);
        Damage();
        Ground(GameKeys.NONE, 2);
        Assert.Equal(119, x3.DamageCooldown);
        Check(background, read(pair), "Chimera damage blink");
        Ground(GameKeys.NONE);
        Sample(0, 0, new(355, 22, -12, -35), 244);

        Start(RideArmorModels.Chimera);
        x3.Health = 1;
        Damage();
        Assert.True(x3.Overheating);
        Ground(GameKeys.NONE, 29);
        Sample(0, 0, new(355, 22, -12, -35), 244);
        Ground(GameKeys.NONE);
        // $03:A4B7 hides the chassis alone. Check all previously occluded
        // shoulders against the atlas on the first warning flash.
        var warningAnchor = engine.WorldVectorToScreen(x3.PixelOrigin, false);
        foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
        {
            x3.Direction = facing;
            int[] exposed = Composite(atlas, background, background, (int)warningAnchor.X, (int)warningAnchor.Y,
                new(355, 22, -12, -35), facing, equipment, 250);
            Check(exposed, read(pair), $"Chimera warning {facing}");
        }
        Ground(GameKeys.NONE);
        Sample(0, 0, new(355, 22, -12, -35), 244);

        Start(RideArmorModels.Frog);
        Ground(GameKeys.JUMP);
        Step(GameKeys.JUMP, 9);
        Step(GameKeys.UP);
        Step(GameKeys.UP | GameKeys.JUMP);
        Assert.Equal(ChimeraState.Dismounting, x3.Phase);
        Sample(18, 18, new(355, 22, -12, -35), 229, (gold, 232));
        engine.EquipArmor(gold);
        Launch();
        Assert.Equal(ChimeraState.Falling, x3.Phase);
        Assert.Null(x3.Rider);
        Assert.Null(x3.PilotImage);

        // The exit request still shows a mounted pilot. On the next input
        // visit X must be airborne and the outgoing vehicle must draw alone.
        void Launch()
        {
            // X3 dispatches its pending ejection during the player's visit.
            // Let that same visit consume steering and the first gravity tick.
            player.PushKeys(GameKeys.UP | GameKeys.JUMP);
            if (armor is ChimeraRideArmor)
            {
                armor.PreThink();
                AdvanceActor(player);
                armor.DoFrame();
                armor.PostThink();
            }
            else
                Step(GameKeys.UP | GameKeys.JUMP);
            Assert.Null(player.MountedVehicle);
            Assert.True(player.Visible);
            Assert.False(player.InputLocked);
            Assert.Equal(PlayerState.JUMP, player.State);
            Assert.Equal(FixedSingle.FromSubpixels(armor is ChimeraRideArmor ? -0x513 : -0x553), player.Velocity.Y);
            VerifyAirSeparation(engine, armor, read, pair);
        }

        void Damage()
        {
            // Admit a real one-point hit, then resume isolated positioning.
            x3.NoClip = false;
            player.Hurt(x3, 1);
            x3.NoClip = true;
        }

        void Start(RideArmorModels model)
        {
            Assert.True(x3.DeployAtStation(player, model, origin));
            x3.StationHeld = false;
            previous = GameKeys.NONE;
        }

        void Ground(GameKeys held, int count = 1) => Step(held, count, supported: true);

        void Step(GameKeys held, int count = 1, bool supported = false)
        {
            for (int i = 0; i < count; i++)
            {
                if (supported) ((ChimeraRideArmor)armor).ApplySolidContact(player, Direction.DOWN, 0, 0);
                // X3 can consume its controller on the player's input visit.
                // PreThink must precede that visit to avoid a second dispatch.
                armor.PreThink();
                vehicle.ReadRiderInput(player, held, held & ~previous);
                previous = held;
                armor.DoFrame();
                armor.PostThink();
            }
        }

        void Sample(int bodyImage, int pilotImage, PilotCrop crop, int visible,
            params (ArmorLoadout Equipment, int Visible)[] alternatives)
        {
            Assert.Same(armor, player.MountedVehicle);
            Assert.False(player.Visible);
            var anchor = engine.WorldVectorToScreen(armor.PixelOrigin, false);
            var direction = armor.Direction;
            foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
            {
                armor.Direction = facing;
                int? pilot = armor is RabbitRideArmor x2 ? x2.Control.Image : ((ChimeraRideArmor)armor).PilotImage;
                int body = armor.CurrentAnimation.CurrentFrame;
                if (pilot != pilotImage || body != bodyImage)
                    Assert.Fail($"{armor.CurrentAnimationName} expected body {bodyImage} pilot {pilotImage}, got {body} and {pilot}.");
                var chassis = read(armor.CurrentAnimation.Render);
                // Render the native pair last so each palette change also
                // checks restoration without advancing either actor.
                foreach (var (gear, count) in alternatives.Append((equipment, visible)))
                {
                    if (engine.PlayerArmorEquipment != gear) engine.EquipArmor(gear);
                    var expected = Composite(atlas, chassis, background, (int)anchor.X, (int)anchor.Y,
                        crop, facing, gear, count, gear == gold ? goldColors : null,
                        // Keep the independent counts outside the hull, and compare all pilot pixels.
                        pilotInFront: armor is RabbitRideArmor, countExposedOnly: true,
                        rabbitPunch: armor is RabbitRideArmor && pilotImage is >= 16 and <= 18 &&
                            gear == equipment ? pilotImage : -1);
                    Check(expected, read(pair), $"{armor.CurrentAnimationName} {facing} body {bodyImage} pilot {pilotImage} {gear}");
                }
            }
            armor.Direction = direction;
        }
    }
}
