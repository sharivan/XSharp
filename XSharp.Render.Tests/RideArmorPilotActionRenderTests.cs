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
    private static void AdvanceVehicle(Sprite armor)
    {
        armor.PreThink();
        armor.DoFrame();
        armor.PostThink();
    }

    private static void BoardRabbit(RabbitRideArmor rabbit)
    {
        for (int step = 0; step < 100 && rabbit.Phase != RabbitRideArmorState.Standing; step++)
            AdvanceVehicle(rabbit);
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
        var part = new ArmorPartEquipment(armor is RabbitRideArmor ? OriginalGame.X2 : OriginalGame.X3);
        var equipment = new ArmorLoadout { Helmet = part, Arms = part };
        engine.EquipArmor(equipment);

        if (armor is RabbitRideArmor rabbit)
        {
            player.Origin = rabbit.Origin;
            player.Velocity = Vector.NULL_VECTOR;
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
            Sample(17, 17, new(405, 20, -5, -38), 202);
            Step(GameKeys.JUMP, 3);
            Sample(18, 18, new(405, 20, -4, -38), 195);
            Step(GameKeys.JUMP, 13);
            Step(GameKeys.UP);
            Step(GameKeys.UP | GameKeys.JUMP);
            Assert.Equal(RabbitRideArmorState.Dismounting, rabbit.Phase);
            Sample(12, 12, new(355, 22, -9, -38), 132);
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
        Ground(GameKeys.NONE, 27);
        Assert.Equal(ChimeraState.Boarding, x3.Phase);
        Ground(GameKeys.NONE);
        Sample(1, 1, new(355, 22, -30, -19), 244);
        Ground(GameKeys.NONE, 7);
        Sample(1, 2, new(355, 22, -25, -29), 250);
        Ground(GameKeys.NONE, 12);
        Assert.Equal(ChimeraState.Idle, x3.Phase);

        // $04:A009 advances X on the installation visit. These boundaries
        // catch a renderer that borrows the chassis clock for the pilot.
        Ground(GameKeys.RIGHT, 10);
        Sample(4, 5, new(330, 20, -12, -37), 239);
        Ground(GameKeys.RIGHT, 4);
        Sample(5, 6, new(306, 18, -11, -37), 228);
        Ground(GameKeys.RIGHT | GameKeys.SHOT);
        Ground(GameKeys.NONE);
        Sample(13, 13, new(383, 17, -9, -35), 197);
        Ground(GameKeys.NONE, 2);
        Sample(14, 14, new(438, 22, -11, -35), 223);

        Start(RideArmorModels.Chimera);
        Ground(GameKeys.DASH, 8);
        Sample(0, 45, new(330, 20, -10, -34), 214);
        Ground(GameKeys.DASH, 8);
        Sample(45, 46, new(306, 18, -5, -33), 201);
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
        Sample(25, 25, new(306, 18, -9, -33), 224);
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

        Start(RideArmorModels.Frog);
        Ground(GameKeys.JUMP);
        Step(GameKeys.JUMP, 9);
        Step(GameKeys.UP);
        Step(GameKeys.UP | GameKeys.JUMP);
        Assert.Equal(ChimeraState.Dismounting, x3.Phase);
        Sample(18, 18, new(355, 22, -12, -35), 229);
        Launch();
        Assert.Equal(ChimeraState.Falling, x3.Phase);
        Assert.Null(x3.Rider);
        Assert.Null(x3.PilotImage);

        // The exit request still shows a mounted pilot. On the next input
        // visit X must be airborne and the outgoing vehicle must draw alone.
        void Launch()
        {
            Step(GameKeys.UP | GameKeys.JUMP);
            Assert.Null(player.MountedVehicle);
            Assert.True(player.Visible);
            Assert.False(player.InputLocked);
            Assert.Equal(PlayerState.JUMP, player.State);
            Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
            foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
            {
                armor.Direction = facing;
                Check(read(armor.CurrentAnimation.Render), read(armor.Render),
                    $"{armor.CurrentAnimationName} {facing} after airborne exit");
            }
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
                vehicle.ReadRiderInput(player, held, held & ~previous);
                previous = held;
                AdvanceVehicle(armor);
            }
        }

        void Sample(int bodyImage, int pilotImage, PilotCrop crop, int visible)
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
                var expected = Composite(atlas, chassis, background, (int)anchor.X, (int)anchor.Y,
                    crop, facing, equipment, visible);
                Check(expected, read(pair), $"{armor.CurrentAnimationName} {facing} body {bodyImage} pilot {pilotImage}");
            }
            armor.Direction = direction;
        }
    }
}
