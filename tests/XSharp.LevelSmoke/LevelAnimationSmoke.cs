using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;
using CrusherPhase = XSharp.Enemies.X3.HellCrusher.Phase;

internal static class LevelAnimationSmoke
{
    private static bool CheckStationPixels(BaseEngine engine, RideArmorStation station, string? capture)
    {
        using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
        using var stream = SharpDX.Direct3D9.Surface.ToStream(surface, SharpDX.Direct3D9.ImageFileFormat.Png);
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var output = File.Create(capture);
            stream.CopyTo(output);
            stream.Position = 0;
        }
        using var image = new System.Drawing.Bitmap(stream);
        var center = station.StationCenter - engine.Camera.LeftTop.RoundToFloor();
        int x = center.X.Floor() + station.SelectorOffsetX + 16;
        int y = center.Y.Floor() - 72;
        int Pixel(int px, int py) => image.GetPixel((2 * px + 1) * image.Width / 512,
            (2 * py + 1) * image.Height / 448).ToArgb() & 0xFFFFFF;

        // SHA-256 over 16x16 RGB cells, in row order, from X3 group $3E
        // images 00 and 08 on black. The cursor leaves the center untouched.
        bool arrow = false;
        var bytes = new byte[16 * 16 * 3];
        for (int row = 0; row < 4; row++)
        {
            int offset = 0;
            for (int dy = -8; dy < 8; dy++)
            for (int dx = -8; dx < 8; dx++)
            {
                int rgb = Pixel(x + dx, y + 24 * row + dy);
                bytes[offset++] = (byte)(rgb >> 16);
                bytes[offset++] = (byte)(rgb >> 8);
                bytes[offset++] = (byte)rgb;
            }
            string actual = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes));
            // The lower arrow of cursor $13 extends into the next (locked) cell.
            if (row == 1 && actual == "132120f484fad7fad025a2dd13ccc8f3a6eb0c86942d7f846540b4c450d0da08")
            {
                arrow = true;
                continue;
            }
            string expected = row switch
            {
                0 => "b594b319f2af5810ac7d18bde92add16b7c2d28ddbde084068e2458e0dad627a",
                2 => "36ddfab04a3de0c6a621c09b206c67cfa0f9b65ab7606874a6bdc587082cbb32",
                _ => "ef115a0e0c15cdc41958ca46b5b14b456115f4baec5e3ca68599d2a8f435e3b8"
            };
            Require(actual == expected, $"Station row {row} at {x},{y + 24 * row} has RGB hash {actual}.");
        }
        return arrow;
    }

    private static void CheckDeploymentPixels(BaseEngine engine, RideArmorStation station)
    {
        using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
        using var stream = SharpDX.Direct3D9.Surface.ToStream(surface, SharpDX.Direct3D9.ImageFileFormat.Png);
        using var image = new System.Drawing.Bitmap(stream);
        var center = station.StationCenter - engine.Camera.LeftTop.RoundToFloor();
        // $03:DB86 masks the cockpit too, even when a new vehicle was spawned last.
        for (int x = center.X.Floor() - 31; x <= center.X.Floor() + 31; x++)
        {
            int y = center.Y.Floor() - 39;
            var color = image.GetPixel((2 * x + 1) * image.Width / 512, (2 * y + 1) * image.Height / 448);
            Require(color.R == 198 && color.G >= 198 && color.B == 0,
                $"Deployment beam at {x},{y} exposed {color}.");
        }
    }

    // Present catches device exceptions. Propagate readback failures to the test runner.
    internal static void CheckPresentedFrame(Action<Action?> beforePresent, Action advance, Action check)
    {
        bool called = false;
        Exception? error = null;
        beforePresent(() =>
        {
            called = true;
            try { check(); }
            catch (Exception e) { error = e; }
        });
        try { advance(); }
        finally { beforePresent(null); }
        if (error != null) throw new InvalidOperationException("Frame readback failed.", error);
        Require(called, "No frame was presented.");
    }

    internal static int RunStation(BaseEngine engine, Action<XSharp.Engine.Keys> input,
        Action<Action?> beforePresent, string? capture)
    {
        void Drive(XSharp.Engine.Keys keys, int frames = 1)
        {
            input(keys);
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
        }
        Drive(XSharp.Engine.Keys.NONE, 300);
        static string Describe(IEnumerable<X3RideArmorShot> shots) => string.Join(", ", shots.Select(s =>
            $"{s.Model} id={s.NativeWeaponIndex} pos={s.Origin} vel={s.Velocity} hp={s.Damage} box={s.Hitbox}"));

        void CheckPresentation(Action check) =>
            CheckPresentedFrame(beforePresent, () => Drive(XSharp.Engine.Keys.NONE), check);

        var station = engine.Entities.OfType<RideArmorStation>().Single();
        var player = engine.Player;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.GodMode = player.NoClip = true;
        var inventory = engine.GameManager.Context;
        inventory.RideArmors = RideArmorModels.Hawk;
        var center = station.StationCenter;
        var anchor = station.Origin;
        for (int x = anchor.X.Floor() - 256; x <= anchor.X.Floor() + 128; x += 16)
        {
            player.Origin = (x, anchor.Y);
            engine.Camera.SetOrigin(player.Origin, false);
            Drive(XSharp.Engine.Keys.NONE);
        }
        engine.Camera.SetOrigin(center + (0, -64), false);
        player.Origin = center + (-12, -54);
        player.NoClip = false;
        Drive(XSharp.Engine.Keys.NONE, 40);
        Require(station.SpriteSheet.GetFrameSequence("StationSelector") is { Count: 20 },
            "Missing X3 station icons and cursor assemblies.");
        Require(station.CurrentAnimation.CurrentFrameBoundingBox.Width == 96 &&
            station.CurrentAnimation.CurrentFrameBoundingBox.Height == 24, "Expected the 18-part station deck.");
        Require(station.Alive && station.Origin == center && station.Phase == StationPhase.Ready &&
            !player.InputLocked && (player.Hitbox.Bottom - center.Y + 8).Abs <= 1,
            $"Deck at {station.Origin}, expected {center}, alive={station.Alive}, phase={station.Phase}, player {player.Origin} bottom={player.CollisionBox.Bottom} hit={player.Hitbox.Bottom}.");
        void Wait(StationPhase phase, int limit)
        {
            for (int i = 0; i < limit && station.Phase != phase; i++) Drive(XSharp.Engine.Keys.NONE);
            Require(station.Phase == phase, $"Expected {phase}, saw {station.Phase} at {player.Origin}.");
        }
        inventory.RideArmors |= RideArmorModels.Chimera;
        if (engine.CurrentStage == 4)
        {
            inventory.RideArmors |= RideArmorModels.Frog;
            Wait(StationPhase.Selecting, 120);
            Drive(XSharp.Engine.Keys.DOWN);
            Drive(XSharp.Engine.Keys.NONE);
            Drive(XSharp.Engine.Keys.DOWN);
            Drive(XSharp.Engine.Keys.SHOT);
            Wait(StationPhase.WaitingForExit, 440);
            var frog = player.MountedVehicle as ChimeraRideArmor ??
                throw new InvalidOperationException("Failed to board Frog.");
            Require(frog.Model == RideArmorModels.Frog && frog.CurrentAnimationName == "Frog", "Unexpected station model.");
            Drive(XSharp.Engine.Keys.NONE, 6);
            var start = frog.Origin;
            Drive(XSharp.Engine.Keys.LEFT, 6);
            Require(frog.Phase == ChimeraState.FrogHop && frog.Origin.X == start.X - XSharp.Math.Fixed.FixedSingle.FromSubpixels(0x140),
                $"Frog step failed at {frog.Origin}, started at {start}, phase {frog.Phase}.");
            Drive(XSharp.Engine.Keys.RIGHT, 9);
            Require(frog.Velocity.X == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-0x178) &&
                frog.Velocity.Y == -3, $"Wrong dry hop {frog.Velocity} at {frog.Origin}.");
            Drive(XSharp.Engine.Keys.NONE, 36);
            // Enter the camera band that deploys both motors before moving underwater.
            engine.Camera.SetOrigin((2592, 640), false);
            frog.Origin = (2592, 640);
            Drive(XSharp.Engine.Keys.NONE);
            engine.Camera.SetOrigin((2560, 640), false);
            Drive(XSharp.Engine.Keys.NONE, 6);
            engine.Camera.SetOrigin((3750, 1152), false);
            frog.Origin = (3750, 1152);
            frog.Velocity = Vector.NULL_VECTOR;
            Drive(XSharp.Engine.Keys.NONE, 55);
            Require(!frog.Flooded && frog.Landed && frog.Health == 32, $"Underwater Frog at {frog.Origin}, HP {frog.Health}, phase {frog.Phase}.");
            Drive(XSharp.Engine.Keys.DASH, 2);
            Require(frog.Phase == ChimeraState.Swimming &&
                frog.Velocity.Y == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-0x320),
                $"Wrong swim impulse {frog.Velocity} in {frog.Phase} at {frog.Origin}.");
            Drive(XSharp.Engine.Keys.SHOT);
            Drive(XSharp.Engine.Keys.NONE);
            var rockets = engine.Entities.OfType<X3RideArmorShot>().Where(s => s.Alive && s.Launcher == frog && s.Shooter == player).ToArray();
            Require(frog.Phase == ChimeraState.Swimming && rockets.Length == 2 &&
                rockets.All(s => s.NativeWeaponIndex == 0x24 && s.Damage == 7 && s.Velocity.X.Abs == 4 && s.Velocity.Y == 0) &&
                (rockets[0].Origin.X - rockets[1].Origin.X).Abs == 26,
                $"Frog volley during {frog.Phase}: {Describe(rockets)}.");
            Require(rockets.All(s => s.CurrentAnimationName == "Frog" &&
                s.CurrentAnimation.CurrentFrame == (s.Velocity.X > 0 ? 4 : 12) && !s.MirrorAnimationFromDirection),
                "Frog did not select the absolute launch heading.");
            Require(!engine.Entities.OfType<X3HawkVapor>().Any(e => e.Alive), "Frog emitted Hawk launch vapor.");
            Drive(XSharp.Engine.Keys.NONE, 24);
            Drive(XSharp.Engine.Keys.DASH);
            Require(frog.Phase == ChimeraState.Swimming && frog.Velocity.Y < -3, $"Second stroke failed at {frog.Origin}, speed {frog.Velocity}.");
            Drive(XSharp.Engine.Keys.NONE, 70);

            var lower = engine.Entities.OfType<Breakable>().Single(b => b.TargetName == "lower_current_motor");
            var upper = engine.Entities.OfType<Breakable>().Single(b => b.TargetName == "upper_current_motor");
            engine.Camera.SetOrigin((3960, 1152), false);
            frog.Origin = (3960, 1184);
            frog.Direction = Direction.RIGHT;
            frog.Velocity = Vector.NULL_VECTOR;
            Drive(XSharp.Engine.Keys.NONE, 3);
            Require(lower.Alive && upper.Alive && lower.Health == 15 && upper.Health == 15, "Missing intact motors.");
            Drive(XSharp.Engine.Keys.SHOT);
            Drive(XSharp.Engine.Keys.NONE, 18);
            Require(lower.GroupBroken && !upper.GroupBroken &&
                engine.Entities.OfType<TriggerPush>().Where(t => t.TargetName == "lower_current").All(t => !t.Enabled),
                $"Frog volley at {frog.Origin} in {frog.Phase} left motors at {lower.Health}/{upper.Health} HP.");

            engine.Camera.SetOrigin(center + (0, -64), false);
            frog.Origin = center + (0, -40);
            frog.Velocity = Vector.NULL_VECTOR;
            Wait(StationPhase.Selecting, 120);
            Require(station.Selection == RideArmorModels.Chimera, "The Frog return did not start on Chimera.");
            Drive(XSharp.Engine.Keys.SHOT);
            Wait(StationPhase.WaitingForExit, 440);
            Require(frog.Model == RideArmorModels.Chimera, "Failed to replace Frog.");
            engine.Camera.SetOrigin((3750, 1050), false);
            // Isolate the water counter from the enemies in this current.
            frog.Invincible = true;
            frog.Origin = (3750, 975);
            Drive(XSharp.Engine.Keys.NONE);
            Require(!frog.Flooded && frog.Health == 32, "Flooded before the Y-16 sensor reached water.");
            frog.Origin = (3750, 976);
            Drive(XSharp.Engine.Keys.NONE);
            Require(frog.Flooded && frog.Health == 24, $"First water hit left {frog.Health} HP.");
            engine.Camera.SetOrigin((3750, 1152), false);
            frog.Origin = (3750, 1152);
            Drive(XSharp.Engine.Keys.NONE, 190);
            Require(frog.Health == 8 && !station.Disabled, $"Early overheat at {frog.Origin} ({frog.Health}).");
            Drive(XSharp.Engine.Keys.NONE);
            Require(frog.Health == 0 && frog.Overheating && station.Disabled, "Flooding failed to disable the station.");
            Console.WriteLine("PASS Frog hop, swim, second stroke, module change, water boundary and Chimera failure.");
            return 0;
        }
        var pulse = engine.Entities.Create<ScreenShake>(new { Duration = (byte)32, StartOnSpawn = true }).Target;
        pulse.Spawn();
        Wait(StationPhase.Centering, 4);
        var startX = player.Origin.X;
        Drive(XSharp.Engine.Keys.NONE, 3);
        Require(player.Walking && player.Direction == Direction.RIGHT &&
            player.Origin.X == startX + FixedSingle.FromSubpixels(0x178),
            $"Unexpected station walk from {startX} to {player.Origin.X}, state {player.State}.");
        Wait(StationPhase.Opening, 20);
        Require(pulse.CameraShakeActive && player.Standing && player.Direction == Direction.RIGHT &&
            player.Origin.X == startX + FixedSingle.FromSubpixels(8 * 0x178),
            $"Station did not open on foot during shake at {player.Origin}, {station.Phase}.");
        pulse.Kill();
        Drive(XSharp.Engine.Keys.DOWN, 52);
        Require(station.Phase == StationPhase.Selecting && player.InputLocked &&
            station.Selection == RideArmorModels.Chimera, "Wrong initial station selection.");
        bool arrow = false, alternate = false;
        CheckPresentation(() => arrow = CheckStationPixels(engine, station, capture));
        Drive(XSharp.Engine.Keys.NONE, 7);
        CheckPresentation(() => alternate = CheckStationPixels(engine, station, null));
        Require(arrow != alternate, "Expected the cursor arrow to alternate every eight updates.");
        Drive(XSharp.Engine.Keys.DOWN);
        Require(station.Selection == RideArmorModels.Hawk, "Did not skip Kangaroo.");
        Drive(XSharp.Engine.Keys.JUMP);
        Wait(StationPhase.WaitingForExit, 53);
        Require(!player.InputLocked && player.MountedVehicle == null, "Cancel left controls locked.");
        Drive(XSharp.Engine.Keys.NONE, 4);
        Require(station.Phase == StationPhase.WaitingForExit, "Station incorrectly rearmed.");
        player.NoClip = true;
        player.Origin = center + (96, -48);
        Drive(XSharp.Engine.Keys.NONE, 3);
        Require(station.Phase == StationPhase.Ready, "Station did not rearm.");
        player.Origin = center + (10, -48);
        player.NoClip = false;
        Wait(StationPhase.Centering, 40);
        Drive(XSharp.Engine.Keys.NONE, 8);
        Require(station.Phase == StationPhase.Centering && player.WalkingLeft &&
            player.Origin.X == center.X + 10 - FixedSingle.FromSubpixels(6 * 0x178),
            $"Wrong last left step or early station opening, {player.Origin}.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(station.Phase == StationPhase.PreparingWindow && player.Standing && player.Direction == Direction.RIGHT,
            "Station did not open facing right after a stationary sample.");
        Wait(StationPhase.Selecting, 120);
        Require(station.Selection == RideArmorModels.Chimera, "Cancel and reentry failed to reset the row.");
        Drive(XSharp.Engine.Keys.DOWN);
        Drive(XSharp.Engine.Keys.SHOT);
        Wait(StationPhase.Deploying, 325);
        Require(player.MountedVehicle is ChimeraRideArmor { Model: RideArmorModels.Hawk } &&
            player.Origin.RoundToFloor() == center + (0, -39), $"Deployment failed at {player.Origin}.");
        CheckPresentation(() => CheckDeploymentPixels(engine, station));
        Drive(XSharp.Engine.Keys.NONE, 90);
        Require(station.Phase == StationPhase.Releasing, "Lost the final one-pixel beam.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(station.Phase == StationPhase.WaitingForExit, "Station held the pilot after the beam.");
        Drive(XSharp.Engine.Keys.NONE, 4);
        Require(player.MountedVehicle is ChimeraRideArmor { Landed: true } && !player.EncounterHeld,
            "Vehicle was not released on the deck.");
        var vehicle = player.MountedVehicle as ChimeraRideArmor ??
            throw new InvalidOperationException("Pilot lost control of the deployed vehicle.");
        Drive(XSharp.Engine.Keys.SHOT);
        Require(vehicle.Phase == ChimeraState.Shooting, $"Hawk dispatched {vehicle.Phase} instead of a volley.");
        var bolts = engine.Entities.OfType<X3RideArmorShot>().Where(s => s.Alive && s.Launcher == vehicle && s.Shooter == player).ToArray();
        var smoke = engine.Entities.OfType<X3HawkVapor>().Where(s => s.Alive).ToArray();
        Require(bolts.Length == 2 && smoke.Length == 2 && bolts.All(b => smoke.Any(e =>
            e.PixelOrigin == b.PixelOrigin - (8 * b.Direction.GetHorizontalSignal(), 0) && !e.Visible)),
            $"Hawk launch: {Describe(bolts)}, smoke: {string.Join(", ", smoke.Select(e => $"{e.Origin} visible={e.Visible}"))}.");
        var starts = smoke.Select(e => e.Origin).ToArray();
        Drive(XSharp.Engine.Keys.NONE);
        Require(smoke.All(e => e.Visible && e.CurrentAnimation.CurrentFrame == 0) &&
            smoke.Select(e => e.Origin).SequenceEqual(starts.Select(o => o - (0, 1))),
            $"Wrong first Hawk smoke update: {string.Join(", ", smoke.Select(e => $"{e.Origin} visible={e.Visible}"))}.");
        Require(bolts.Length == 2 && bolts.All(s => s.NativeWeaponIndex == 0x23 && s.Damage == 1 &&
            s.Velocity.X.Abs == 6 && s.Velocity.Y == 0 && s.Origin.Y == vehicle.Origin.Y.Floor() + 2 &&
            s.Hitbox.Width == 18 && s.Hitbox.Height == 10) && (bolts[0].Origin.X - bolts[1].Origin.X).Abs == 42,
            $"Hawk volley at {vehicle.Origin}: {Describe(bolts)}.");
        Require(bolts.All(s => s.CurrentAnimationName == "Hawk" && s.CurrentAnimation.CurrentFrame == 0 &&
            s.MirrorAnimationFromDirection && s.Direction == (s.Velocity.X > 0 ? Direction.RIGHT : Direction.LEFT)), "Wrong Hawk launch frame or facing.");
        SpinWheelSmoke.Target receiver = engine.Entities.Create<SpinWheelSmoke.Target>(new
        {
            Origin = bolts[0].Origin + bolts[0].Velocity
        });
        receiver.Spawn();
        Drive(XSharp.Engine.Keys.SHOT);
        Drive(XSharp.Engine.Keys.NONE, 3);
        Require(engine.Entities.OfType<X3WeaponImpact>().Count(e => e.Alive) == 1,
            "Hawk contact did not produce exactly one impact.");
        Require(receiver.Health == 31 && bolts.Count(s => s.Alive && !s.MarkedToRemove) == 1,
            $"Hawk hit left {receiver.Health} HP, shots {Describe(bolts)}.");
        receiver.Kill();
        var remaining = bolts.Single(s => s.Alive && !s.MarkedToRemove);
        var point = remaining.PixelOrigin;
        int explosions = 0;
        engine.NativeSoundRequested += cue => { if (cue.Command == 0x23) explosions++; };
        remaining.Reflect();
        remaining.Reflect();
        Require(remaining.Alive && !remaining.MarkedToRemove && remaining.Damage == 0 && explosions == 0,
            "Ricochet skipped the pending response.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(explosions == 1 && engine.Entities.OfType<SpriteEffect>().Any(e => e.Alive && e.CurrentAnimationName == "Explosion" && e.PixelOrigin == point),
            $"Hawk ricochet at {point}, explosion cues {explosions}.");
        Drive(XSharp.Engine.Keys.NONE, 11);
        Require(smoke.All(e => e.Visible && e.CurrentAnimation.CurrentFrame == 3) &&
            smoke.Select(e => e.Origin).SequenceEqual(starts.Select(o => o - (0, 17))),
            "Muzzle vapor did not outlive the projectiles.");
        Require(vehicle.Phase == ChimeraState.Shooting && !vehicle.PunchActive &&
            engine.Entities.OfType<X3RideArmorShot>().Count(s => s.Alive) <= 2, "Hawk repeated or ended the ground volley too early.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(vehicle.Phase == ChimeraState.Idle && vehicle.CurrentAnimationName == "Hawk", "Hawk did not release the ground selector.");
        Drive(XSharp.Engine.Keys.NONE, 4);
        Drive(XSharp.Engine.Keys.JUMP, 10);
        Require(vehicle.Phase == ChimeraState.Jumping && vehicle.Velocity.Y < 0,
            $"Hawk failed to launch at {vehicle.Origin} in {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(vehicle.Phase == ChimeraState.Falling,
            $"Hawk should end ascent on release, got {vehicle.Phase} at {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.JUMP);
        Require(vehicle.Velocity.Y == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-0xC0),
            $"Unexpected Hawk thrust: {vehicle.Velocity}.");
        int landingTick = 0;
        for (int i = 0; i < 48; i++)
        {
            if (vehicle.Phase == ChimeraState.Landing || landingTick > 0) landingTick++;
            Drive(XSharp.Engine.Keys.NONE);
            var expected = landingTick is > 0 and < 10 && landingTick % 2 == 0 ? new Vector(0, 2) : Vector.NULL_VECTOR;
            Require(vehicle.CameraShakeOffset == expected, $"Hawk landing tick {landingTick}, shake {vehicle.CameraShakeOffset}.");
        }
        Require(landingTick >= 10, "Hawk did not finish its landing shake.");
        vehicle.Origin = center + (-90, -56);
        Drive(XSharp.Engine.Keys.NONE, 3);
        Require(station.Phase == StationPhase.Ready, "Pilot failed to clear the station.");
        vehicle.Origin = center + (9, -40);
        vehicle.Velocity = Vector.NULL_VECTOR;
        Wait(StationPhase.Centering, 4);
        Drive(XSharp.Engine.Keys.NONE, 2);
        Require(vehicle.Origin.X == center.X + 9 - FixedSingle.FromSubpixels(0x130) &&
            vehicle.Direction == Direction.LEFT, $"Station vehicle did not walk left, {vehicle.Origin}.");
        Wait(StationPhase.Selecting, 96);
        Require(station.Selection == RideArmorModels.Chimera, "Hawk reentry failed to reset the row.");
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.JUMP);
        Wait(StationPhase.WaitingForExit, 430);
        Require(vehicle.Model == RideArmorModels.Chimera && vehicle.Rider == player &&
            engine.Entities.OfType<ChimeraRideArmor>().Count(v => v.Alive) == 1,
            "Changing modules failed to preserve a single occupied chassis.");
        inventory.RideArmors |= RideArmorModels.Kangaroo;
        vehicle.Origin = center + (-90, -56);
        Drive(XSharp.Engine.Keys.NONE, 3);
        vehicle.Origin = center + (0, -40);
        vehicle.Velocity = Vector.NULL_VECTOR;
        Wait(StationPhase.Selecting, 96);
        Drive(XSharp.Engine.Keys.DOWN);
        Drive(XSharp.Engine.Keys.SHOT);
        Wait(StationPhase.WaitingForExit, 440);
        Require(vehicle.Model == RideArmorModels.Kangaroo && vehicle.CurrentAnimationName == "Kangaroo", "Kangaroo deployment failed.");
        Drive(XSharp.Engine.Keys.NONE, 6);
        Drive(XSharp.Engine.Keys.SHOT, 60);
        Require(!vehicle.PunchActive && vehicle.Phase == ChimeraState.Idle, "Kangaroo charged early.");
        Drive(XSharp.Engine.Keys.SHOT);
        Require(vehicle.Phase == ChimeraState.Drilling && !vehicle.PunchActive, "Wrong drill entry tick.");
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.RIGHT);
        Require(vehicle.PunchActive && vehicle.Direction == Direction.RIGHT, $"Kangaroo lost the held drill in {vehicle.Phase}.");
        Require(vehicle.NativeWeaponIndex == 0x19 && vehicle.AttackIdentity == new WeaponAttackIdentity("ride_armor", "punch"),
            "The attached drill must use the punch damage column.");
        var drillStart = vehicle.Origin;
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.DASH);
        Require(vehicle.Phase == ChimeraState.DrillDash && vehicle.Origin == drillStart, "Unexpected dash setup.");
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.DASH, 2);
        Require(vehicle.Origin.X == drillStart.X + 8 && vehicle.PunchActive, $"Wrong drill dash from {drillStart} to {vehicle.Origin}, phase {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.SHOT);
        Require(vehicle.Phase == ChimeraState.Drilling && vehicle.Origin.X == drillStart.X + 12,
            $"Wrong final drill dash step at {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.LEFT);
        var release = vehicle.Origin;
        Drive(XSharp.Engine.Keys.NONE);
        Require(vehicle.Phase == ChimeraState.DrillRelease && vehicle.PunchActive &&
            vehicle.Direction == Direction.LEFT && vehicle.Velocity.X == -6, $"Wrong release at {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.NONE, 7);
        Require(!vehicle.PunchActive && !engine.Entities.OfType<X3KangarooDrill>().Any(d => d.Alive),
            "Drill did not leave a gap between the fist and the extension.");
        SpinWheelSmoke.Target drillTarget = engine.Entities.Create<SpinWheelSmoke.Target>(new
        {
            Origin = release.RoundToFloor() + (-92, 12)
        });
        drillTarget.Spawn();
        Drive(XSharp.Engine.Keys.NONE);
        var bit = engine.Entities.OfType<X3KangarooDrill>().Single(d => d.Alive);
        Require(bit.Origin == release.RoundToFloor() + (-52, 5) && bit.Damage == 30 &&
            bit.NativeWeaponIndex == 0x22 && bit.AttackIdentity == new WeaponAttackIdentity("ride_armor", "drill"), $"Wrong bit at {bit.Origin} on release from {release}.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(bit.CurrentAnimationName == "Head" && bit.CurrentAnimation.CurrentFrame == 2 &&
            bit.Direction == Direction.LEFT, "Wrong rotating drill head after two updates.");
        Require(drillTarget.Health == 2 && bit.Alive, $"Drill left {drillTarget.Health} HP at {bit.Origin}.");
        drillTarget.Kill();
        Drive(XSharp.Engine.Keys.NONE, 5);
        Require(bit.Origin == release.RoundToFloor() + (-100, 5) && vehicle.Origin == release,
            $"Wrong full extension at {bit.Origin} from {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.NONE, 29);
        Require(bit.Origin == release.RoundToFloor() + (-100, 5), "Drill retracted prematurely.");
        Drive(XSharp.Engine.Keys.NONE, 7);
        Require(bit.Alive && bit.Origin == release.RoundToFloor() + (-44, 5) &&
            vehicle.Phase == ChimeraState.DrillRecovery, "Wrong drill recovery overlap.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(!bit.Alive, "Drill persisted after retraction.");
        Drive(XSharp.Engine.Keys.NONE, 14);
        Require(vehicle.Phase == ChimeraState.Idle && vehicle.Origin == release && vehicle.Velocity == Vector.NULL_VECTOR,
            $"Kangaroo ended in {vehicle.Phase} at {vehicle.Origin}.");
        // Cancel just before arming, then use a directional double tap. Release
        // both controls together and verify that only the last dash step moves.
        Drive(XSharp.Engine.Keys.SHOT, 60);
        Drive(XSharp.Engine.Keys.NONE, 2);
        Require(vehicle.Phase == ChimeraState.Idle, "An incomplete charge survived release.");
        Drive(XSharp.Engine.Keys.SHOT, 62);
        Require(vehicle.Phase == ChimeraState.Drilling, "Failed to charge again after cancellation.");
        var tapStart = vehicle.Origin;
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.LEFT);
        Drive(XSharp.Engine.Keys.SHOT);
        Drive(XSharp.Engine.Keys.SHOT | XSharp.Engine.Keys.LEFT);
        Require(vehicle.Phase == ChimeraState.DrillDash && vehicle.Origin == tapStart, "Double tap did not enter the drill dash.");
        Drive(XSharp.Engine.Keys.NONE);
        Require(vehicle.Phase == ChimeraState.DrillRelease && vehicle.Origin.X == tapStart.X - 4,
            $"Dash release moved from {tapStart} to {vehicle.Origin} in {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.NONE, 65);
        Require(vehicle.Phase == ChimeraState.Idle && vehicle.Origin.X == tapStart.X - 4 &&
            !engine.Entities.OfType<X3KangarooDrill>().Any(d => d.Alive), "Drill dash drifted or left an active weapon.");
        Console.WriteLine($"Ride Armor station at {center} passed Hawk fire, replacement, Kangaroo charge, dash and drill.");
        return 0;
    }

    internal static int RunDrillWaying(BaseEngine engine, string stage)
    {
        var (x, y) = stage switch
        {
            "07" => (1520, 2224), "08" => (1864, 416), "09" => (2928, 1184), "10" => (4192, 1376),
            _ => throw new ArgumentException($"No Drill Waying placement selected for {stage}.")
        };
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        for (int cx = x - 224; cx <= x - 88; cx += 8)
        {
            engine.Camera.SetOrigin((cx, y - 40), false);
            player.Origin = (cx, y - 40);
            BaseEngine.RunSingleFrame();
        }
        var shaft = engine.Entities.OfType<XSharp.Enemies.X3.DrillWayingPart>().Single(p => p.Alive &&
            p.Role == XSharp.Enemies.X3.DrillWayingPart.Kind.Shaft && p.PixelOrigin.X == x);
        var body = shaft.Owner.Target;
        Require(body.Alive && shaft.Hitbox.Height == 16, $"Wrong initial shaft at {shaft.Origin}.");
        player.NoClip = false;
        player.Velocity = Vector.NULL_VECTOR;
        player.Origin = shaft.PixelOrigin + (0, 39);
        BaseEngine.RunSingleFrame();
        var contact = shaft.GetPlayerSolidContact(player);
        Require(contact.BlockingSides == Direction.DOWN && player.PixelOrigin.Y == shaft.PixelOrigin.Y + 38,
            $"Failed shaft support at {player.Origin}, shaft {shaft.Origin}, {contact}.");
        player.NoClip = true;
        player.Origin = (x - 64, y - 40);
        for (int i = 0; i < 40 && shaft.Hitbox.Height == 16; i++) BaseEngine.RunSingleFrame();
        Require(shaft.Alive && shaft.Hitbox.Height == 32 && shaft.GetPlayerSolidContact(player) == default,
            $"Failed extension or retained contact at {shaft.Origin}.");
        // $08:C6DC requests selector 05 relative to the bit at release.
        var smoke = engine.Entities.OfType<XSharp.Enemies.X3.DrillWayingEffect>().Single(e => e.Alive &&
            e.Visible && e.PixelOrigin == new Vector(x, y - 1));
        Require(smoke.CurrentAnimation.CurrentFrame is >= 5 and <= 13 && smoke.Velocity == Vector.NULL_VECTOR,
            $"Unexpected Drill Waying release pose or speed at {smoke.Origin}.");
        var start = body.Origin;
        var hub = engine.Entities.OfType<XSharp.Enemies.X3.DrillWayingPart>().Single(p =>
            p.Role == XSharp.Enemies.X3.DrillWayingPart.Kind.Hub && p.Owner?.Target == body);
        // Use actual X3 buster projectiles at the receiver. The hub runs
        // before the bit moves it and publishes the kill on hit five.
        for (int n = 1; n <= 5; n++)
        {
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = XSharp.Engine.Players.BusterProfile.X3,
                InitialDirection = Direction.RIGHT, Origin = hub.PixelOrigin
            });
            shot.Spawn();
            BaseEngine.RunSingleFrame();
            Require(hub.Health == 15 - n * 3 && body.Health == 15 && hub.Disabled == (n == 5),
                $"Hit {n} at {hub.Origin} left hub {hub.Health}, base {body.Health}, shot {shot.Origin}.");
        }
        Require(hub.Disabled && shaft.Disabled && body.Alive, "The hub failed to signal collapse.");
        for (int i = 0; i < 96; i++)
        {
            BaseEngine.RunSingleFrame();
            int count = 96 - i;
            bool drawn = count % (count >= 32 ? 2 : count >= 16 ? 4 : 8) == 0;
            if (i < 95) Require(body.Alive && body.Visible == drawn, $"Incorrect base blink at {count}.");
            Require(hub.Alive && shaft.Alive && shaft.Visible == hub.Visible, $"Early release at {count}.");
        }
        Require(!body.Alive || body.MarkedToRemove, "Base retained after 96 countdown updates.");
        BaseEngine.RunSingleFrame();
        Require((!hub.Alive || hub.MarkedToRemove) && shaft.Alive && !shaft.MarkedToRemove, "Wrong hub release pass.");
        BaseEngine.RunSingleFrame();
        Require(!shaft.Alive || shaft.MarkedToRemove, "Shaft outlived its final cleanup pass.");
        Require(!engine.Entities.OfType<XSharp.Enemies.X3.DrillWayingEffect>().Any(e =>
            e.Alive && !e.MarkedToRemove && e.PixelOrigin.X == x), "Drill effects survived base cleanup.");
        Console.WriteLine($"Drill Waying at {start} supported X, emitted smoke, extended, took five buster hits and released its parts in order.");
        return 0;
    }

    internal static int RunHellCrusher(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        engine.PlayerGodMode = true;
        var layout = engine.World.ForegroundLayout;
        int Cell(int row) => layout.GetMapFrom(new Vector(4344, 1280 + row) + Consts.WORLD_OFFSET)?.ID ?? -1;
        var door = engine.Entities.OfType<XSharp.Engine.Entities.Objects.BossDoor>().Single(d => d.Origin.X == 4088);
        player.Origin = door.Origin - (40, 6);
        player.Velocity = Vector.NULL_VECTOR;
        engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
            new XSharp.Engine.Entities.CameraConstraintRequest(3840, 4096, 1280, 1536,
                XSharp.Engine.Entities.CameraConstraintEdges.Left | XSharp.Engine.Entities.CameraConstraintEdges.Right |
                XSharp.Engine.Entities.CameraConstraintEdges.Top | XSharp.Engine.Entities.CameraConstraintEdges.Bottom));
        engine.Camera.FocusOn = player;
        engine.Camera.SetOrigin((3968, 1408), false);
        input(XSharp.Engine.Keys.RIGHT);
        for (int i = 0; i < 90 && !player.CrossingBossDoor; i++) BaseEngine.RunSingleFrame();
        input(XSharp.Engine.Keys.NONE);
        Require(player.CrossingBossDoor, "Room door did not start.");
        for (int i = 0; i < 520 && player.CrossingBossDoor; i++) BaseEngine.RunSingleFrame();
        Require(!player.CrossingBossDoor, "Room door did not finish.");
        var boss = engine.Entities.OfType<XSharp.Enemies.X3.HellCrusher>().Single(e => e.Alive);
        var poses = engine.GetSpriteSheetByName(nameof(XSharp.Enemies.X3.HellCrusher)).GetFrameSequence("Original");
        Require(poses.Count == 24, $"Unexpected Hell Crusher pose count {poses.Count}.");
        string[] tileHashes = ["D5D5FDC93AB441C9E9A0BA4709999F4B89D43355A9BD2503CC1587CE2AE42A6E",
            "16EBBEC2AE5514C103149107AB5B9DEF7B2F760215A869C0B4BF7D395AA994DE"];
        for (int axis = 0; axis < 2; axis++)
        {
            var frame = poses[17 + axis];
            int width = axis == 0 ? 16 : 8, height = axis == 0 ? 8 : 16;
            Require(frame.BoundingBox.Left == -width / 2 && frame.BoundingBox.Top == -height / 2 &&
                frame.BoundingBox.Width == width && frame.BoundingBox.Height == height, $"Link origin {frame.BoundingBox}.");
            var pixels = new byte[64];
            var locked = frame.Texture.LockRectangle();
            try
            {
                for (int half = 0; half < 2; half++)
                {
                    int offset = 8 * half * (axis == 0 ? 1 : locked.Pitch);
                    for (int y = 0; y < 8; y++)
                        System.Runtime.InteropServices.Marshal.Copy(locked.DataPointer + offset + y * locked.Pitch, pixels, y * 8, 8);
                    Require(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels)) == tileHashes[axis],
                        $"Hell Crusher link {axis} half {half} does not match the source tile.");
                }
            }
            finally { frame.Texture.UnlockRectangle(); }
        }
        long startCycle = -1;
        bool verticalCycle = false;
        void Advance()
        {
            BaseEngine.RunSingleFrame();
            if (startCycle < 0) return;
            int tick = (int)(engine.FrameCounter - startCycle);
            var phase = verticalCycle ? tick switch
            {
                < 63 => CrusherPhase.Raise,
                < 117 => CrusherPhase.Lift,
                < 460 => CrusherPhase.Slide,
                < 583 => CrusherPhase.Lower,
                < 616 => CrusherPhase.Fold,
                _ => CrusherPhase.Idle
            } : tick < 202 ? CrusherPhase.Charge : CrusherPhase.Idle;
            Require(boss.Action == phase, $"Attack {tick} expected {phase}, got {boss.Action} at {boss.Origin}.");
            Require(boss.CurrentAnimation.CurrentFrame == boss.BodyPose, $"Body pose {boss.BodyPose} at {tick}.");
            int armTick = verticalCycle ? tick - 116 : tick;
            if (armTick is >= 1 and <= 202)
            {
                int pose = armTick switch
                {
                    <= 6 => 11, <= 12 => 13, <= 18 => 14, <= 20 => 15, < 183 => 16,
                    < 188 => 15, < 194 => 14, < 200 => 13, _ => 11
                };
                Require(boss.ArmPose == pose, $"Arm {tick} expected {pose}, got {boss.ArmPose}.");
            }
            if (verticalCycle)
            {
                int x = tick switch
                {
                    <= 213 => 143, <= 244 => System.Math.Max(52, 143 - 3 * (tick - 213)),
                    <= 364 => 52, <= 416 => 52 + 3 * (tick - 364),
                    <= 459 => 208 - (3 * (tick - 416) + 1) / 2, _ => 143
                };
                Require(boss.BasePosition.X.Floor() == 4096 + x, $"Tracks {tick} expected {x}, got {boss.BasePosition}.");
                if (tick is 63 or 117 or 514 or 583)
                    Require(boss.PixelOrigin.Y == (tick == 117 ? 1360 : 1424), $"Body {tick} at {boss.Origin}.");
            }
            int horizontal = armTick switch
            {
                < 22 or >= 184 => 0, < 28 or >= 169 => 1, < 34 or >= 153 => 2,
                < 40 or >= 137 => 3, < 47 or >= 121 => 4, _ => 5
            };
            int vertical = !verticalCycle ? 0 : tick switch
            {
                < 36 or >= 584 => 0, < 40 or >= 573 => 1, < 46 or >= 557 => 2,
                < 53 or >= 541 => 3, < 59 or >= 525 => 4, _ => 5
            };
            var live = engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherLink>().Where(e => e.Alive).ToArray();
            Require(live.Length == vertical + horizontal, $"Attack {tick} has {live.Length} links, expected {vertical}+{horizontal}.");
            if (armTick == 47 || (verticalCycle && tick == 63))
            {
                int y = verticalCycle ? 1371 : 1435;
                for (int i = 0; i < horizontal; i++)
                    Require(live.Any(l => l.PixelOrigin == new Vector(4227 - System.Math.Max(1, 16 * i), y) &&
                        l.CurrentAnimation.CurrentFrame == 17), $"Missing horizontal link {i} at {tick}.");
                for (int i = 0; i < vertical; i++)
                    Require(live.Any(l => l.PixelOrigin == new Vector(4220, 1379 - 16 * i) &&
                        l.CurrentAnimation.CurrentFrame == 18), $"Missing vertical link {i} at {tick}.");
            }
        }
        void Until(Func<bool> condition, int limit)
        {
            while (!condition() && limit-- > 0) Advance();
            Require(condition(), $"Hell Crusher stalled in {boss.Action}, at {boss.Origin}, set {engine.ObjectTile}.");
        }

        Until(() => boss.Action == XSharp.Enemies.X3.HellCrusher.Phase.Breaching, 8);
        Require(engine.ObjectTile == 9 && player.InputLocked && !boss.Visible && boss.Origin == new Vector(4480,1424),
            $"Loading {boss.Origin}, set {engine.ObjectTile}, input lock {player.InputLocked}.");
        int[] rows = [136, 152, 120, 168, 104, 184];
        int[] initial = rows.Select(Cell).ToArray();
        int[] expected = [0x2D, 0x2D, 0x195, 0x2D, 0x196, 0x2D];
        for (int i = 1; i <= 60; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(boss.Impacts == i / 10, $"Wall impact {boss.Impacts} at {i}.");
            int shift = i > 10 && (i & 1) != 0 ? 3 : 0;
            Require(engine.Camera.Left == 4096 && engine.WorldCameraLeftTop.X == 4096 + shift,
                $"Breach tick {i}: camera {engine.Camera.Left}, display {engine.WorldCameraLeftTop.X}, expected offset {shift}.");
            for (int row = 0; row < 6; row++)
                Require(Cell(rows[row]) == (row < i / 10 ? expected[row] : initial[row]),
                    $"Wall row {row} at {i} has map {Cell(rows[row])}.");
        }
        Require(boss.Velocity == new Vector(-2.25, 0) && boss.IgnoreShots, "Incorrect entry motion.");
        Until(() => boss.AcceptShots, 110);
        Require(boss.Visible && boss.Origin == new Vector(4239.25,1424) && boss.Health == 32 && !player.InputLocked,
            $"Combat handoff {boss.Origin}, locked {player.InputLocked}.");
        player.NoClip = true;
        var parts = engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherPart>().Where(p => p.Alive).ToArray();
        var arm = parts.Single(p => p.IsArm);
        var chassis = parts.Single(p => !p.IsArm);
        Require(arm.Visible && chassis.Visible && arm.Origin == boss.PixelOrigin - (2, 0) &&
            chassis.Origin == boss.BasePosition && chassis.HitboxPartCount == 2, "Incorrect arm or tread placement.");
        Require(chassis.ControlsBackground && chassis.UpperBackgroundOverActors && !chassis.CurrentAnimation.Visible &&
            chassis.BackgroundCameraPosition == engine.Camera.LeftTop.RoundToFloor() + (0xB80, 0x1B0) - chassis.PixelOrigin,
            "Hell Crusher's tread page was not following the base.");
        player.Origin = (4200, 1424);
        Until(() => boss.Action == XSharp.Enemies.X3.HellCrusher.Phase.Charge, 61);
        startCycle = engine.FrameCounter - 1;
        Until(() => engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherDrill>().Any(d => d.Alive && !d.Vertical), 85);
        Require(boss.ArmPose is 15 or 16 && boss.BodyPose == 0, $"Horizontal pose {boss.ArmPose}.");
        player.Origin = (4300, 1424);
        for (int i = 0; i < 40; i++)
        {
            Advance();
            Require(engine.Camera.Left == 4096, $"Camera escaped the active room at {engine.Camera.Left}.");
        }
        player.Origin = (4200, 1424);
        Until(() => boss.Action == XSharp.Enemies.X3.HellCrusher.Phase.Idle, 270);
        verticalCycle = true;
        startCycle = engine.FrameCounter;
        player.Origin = (4200, 1344);
        Until(() => engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherDrill>().Any(d => d.Alive && d.Vertical), 40);
        Require(boss.BodyPose is 9 or 10, $"Vertical pose {boss.BodyPose}.");
        player.NoClip = false;
        engine.PlayerGodMode = false;
        player.Origin = (4130, 1368);
        player.Velocity = (0, 1);
        input(XSharp.Engine.Keys.LEFT);
        void CheckImpact(int i)
        {
            Require(boss.ControlsPlayer(player) && engine.X3HorizontalImpactActive == (i < 60) &&
                engine.Camera.Left == 4096 && engine.WorldCameraLeftTop.X == 4096 + (i < 60 && i % 2 == 0 ? 3 : 0),
                $"Shake tick {i}: held {boss.ControlsPlayer(player)}, camera {engine.Camera.Left}, display {engine.WorldCameraLeftTop.X}.");
        }
        Until(() => engine.X3HorizontalImpactActive, 55);
        CheckImpact(1);
        Require(player.WallSliding,
            $"No restraint on the impact update at {player.Origin}, state {player.State}, blocked {player.BlockedLeft}.");
        var wall = player.Origin;
        Advance();
        CheckImpact(2);
        Require(player.State == PlayerState.FALL && player.Origin == wall && player.Velocity == Vector.NULL_VECTOR,
            $"Wait entry moved X at {player.Origin}, state {player.State}, speed {player.Velocity}.");
        Advance();
        CheckImpact(3);
        Require(player.Origin == wall + (0, 0.25) && player.Velocity == new Vector(0, 0.25),
            $"Wait gravity {player.Origin - wall}, speed {player.Velocity}.");
        input(XSharp.Engine.Keys.NONE);
        // After three updates (impact, initialization, first fall) there
        // are 57 ticks left. $3C:A884 sees the last one before $00:E317.
        for (int i = 4; i <= 60; i++)
        {
            Advance();
            CheckImpact(i);
        }
        Advance();
        Require(boss.ControlsPlayer(player), "Missing queued wait release.");
        Advance();
        Require(!boss.ControlsPlayer(player) && player.Velocity == Vector.NULL_VECTOR, "Missing neutral release update.");
        Require(!engine.X3HorizontalImpactActive && player.Landed && player.Standing, $"Wait release at {player.Origin} in {player.State}.");
        engine.PlayerGodMode = true;
        player.NoClip = true;
        player.Origin = (4200, 1344);
        Until(() => boss.BasePosition.X < 4200, 300);
        player.NoClip = false;
        player.Origin = chassis.Origin + (0.25, -28.75);
        player.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 6; i++)
        {
            var before = chassis.Origin;
            Advance();
            Require(chassis.Origin == before - (3, 0) && player.Origin.X == chassis.Origin.X + 0.25 &&
                chassis.GetPlayerSolidContact(player).BlockingSides == Direction.DOWN && (i == 0 || player.Landed),
                $"Lost rider on track update {i}: player {player.Origin}, tracks {before} to {chassis.Origin}, contact {chassis.GetPlayerSolidContact(player)}, landed {player.Landed}.");
        }
        player.NoClip = true;
        player.Origin = (4200, 1344);
        Until(() => boss.BasePosition.X < 4160, 30);
        Require(chassis.Origin == boss.BasePosition && chassis.Origin.Y == 1456 && boss.PixelOrigin.Y == 1360,
            $"Treads {chassis.Origin} should separate from the raised body {boss.Origin}.");
        Until(() => boss.Action == XSharp.Enemies.X3.HellCrusher.Phase.Idle, 510);
        startCycle = -1;
        player.Hurt(boss, 32);
        Require(boss.Action == XSharp.Enemies.X3.HellCrusher.Phase.Defeat && boss.IgnoreShots, "Missing defeat phase.");
        Until(() => !boss.Alive, 690);
        Require(!arm.Alive && !chassis.Alive && !chassis.ControlsBackground && !player.InputLocked &&
            !engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherDrill>().Any(d => d.Alive) &&
            !engine.Entities.OfType<XSharp.Enemies.X3.HellCrusherLink>().Any(d => d.Alive),
            "Encounter left input locked, drills active or orphaned links.");
        player.Origin = (4300, 1424);
        Until(() => engine.Camera.Left > 4096, 100);
        Console.WriteLine("Hell Crusher passed the room door, six wall impacts, both drill cycles, wall release, camera shake, rider transport and defeat.");
        return 0;
    }

    internal static int RunRollingRocks(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.NoClip = player.GodMode = true;
        var layout = engine.World.ForegroundLayout;
        foreach (var (x, y) in new[] { (3480, 1160), (3480, 1320), (3752, 1128), (4056, 1000) })
        {
            int Cell(int dx, int dy) => layout.GetMapFrom(new Vector(x + dx, y + dy) + Consts.WORLD_OFFSET)?.ID ?? -1;
            // Cross the entering camera strip. The two rocks at X=3480 are only 160 pixels apart.
            int cy = y + (y == 1160 ? -40 : y == 1320 ? 40 : 0);
            int release = x == 3752 ? 8 : 6;
            int sign = y == 1160 ? 1 : x == 4056 ? -1 : 0;
            var rock = engine.Entities.OfType<XSharp.Enemies.X3.RollingRock>().Single(r =>
                r.Origin.X.Floor() == x && r.Origin.Y.Floor() == y);
            var start = new Vector(x, y);
            if (engine.UseOriginalObjectSlots && x == 3752) start += (0.046875, 0.375);
            for (int i = -24; i <= 155; i++)
            {
                int cx = x + System.Math.Min(i, 0) * 8;
                engine.Camera.SetOrigin((cx, cy), false);
                player.Origin = (cx - 54, cy);
                BaseEngine.RunSingleFrame();
                for (int k = 0; k < 9; k++)
                {
                    int expected = i < release ? 0x0D + k : k < 3 ? 0x2C : 0x2D;
                    Require(Cell(16 * (k % 3 - 1), 16 * (k / 3 - 1)) == expected, $"Rock {x},{y}, tile {k} at {i}.");
                }
                int age = i - release;
                if (age is >= -21 and <= 0)
                {
                    Require(rock.Alive && !rock.Visible && rock.Origin == start, $"Embedded rock at {x},{y}, tick {i}.");
                    if (age == 0)
                    {
                        var chips = engine.Entities.OfType<XSharp.Enemies.X3.RockChip>().Where(p => p.Alive).ToArray();
                        Require(chips.Length == 6 && chips.All(p => p.Velocity.X != 0 &&
                            p.UpsideDown == (p.CurrentAnimation.CurrentFrame < 2)), $"Warning chips at {x},{y}.");
                    }
                }
                if (age is >= 0 and <= 24)
                {
                    int speed = 16 + 5 * age;
                    int dx = sign * (16 * age + 5 * age * (age + 1) / 2);
                    int dy = sign == 0 ? 16 * age * (age + 1) : 0;
                    Require(rock.Origin == start + (FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)) &&
                        rock.Velocity == new Vector(FixedSingle.FromSubpixels(sign * speed),
                            FixedSingle.FromSubpixels(sign == 0 ? 32 * age : 0)), $"Release {x},{y}, tick {i}.");
                    Require(rock.Visible == (age > 0) && rock.RockFrame == 1 + ((sign * (age / 12)) & 7),
                        $"Rock pose at {x},{y}, tick {i}.");
                }
                if (sign != 0 && i == 112)
                    Require(rock.Velocity == new Vector(0, 0.875) && !rock.Landed, $"Ledge at {x},{y}.");
                if (x == 3752 && i == 112)
                    Require(rock.Velocity == new Vector(-0.78125, 0) && rock.Landed, "Slope landing.");
                if (y == 1320 && i is >= 52 and <= 115)
                {
                    int count = 116 - i;
                    int period = count >= 32 ? 2 : count >= 16 ? 4 : 8;
                    Require(rock.Alive && rock.Visible == (count % period == 0) && rock.ContactDamage == 0 &&
                        rock.Origin == new Vector(x, 1448.375), $"Hazard blink at {i}.");
                }
                if (y == 1320 && i == 116) Require(!rock.Alive, "Rock survived hazard expiration.");
            }
        }
        Console.WriteLine("Tunnel Rhino rolling rocks passed.");
        return 0;
    }

    internal static int RunRhinoRocks(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = true;
        var layout = engine.World.ForegroundLayout;
        engine.TryUnlockWeapon(BaseEngine.TriadThunderWeaponId);
        Require(engine.TrySelectWeapon(BaseEngine.TriadThunderWeaponId), "Triad Thunder unavailable.");
        foreach (var (x, y, floor) in new[] { (1912, 1864, 1968), (3464, 888, 928) })
        {
            int Cell(int dx, int dy) => layout.GetMapFrom(new Vector(x + dx, y + dy) + Consts.WORLD_OFFSET)?.ID ?? -1;
            player.NoClip = true;
            for (int i = 0; i <= 24; i++)
            {
                int cx = x - 192 + i * 8;
                engine.Camera.SetOrigin((cx, y + 40), false);
                player.Origin = (cx - 64, floor - 24);
                BaseEngine.RunSingleFrame();
            }
            player.NoClip = false;
            for (int i = 0; i < 30; i++) BaseEngine.RunSingleFrame();
            var receiver = engine.Entities.OfType<XSharp.Enemies.X3.HangingRock>().SingleOrDefault(a => a.Alive);
            Require(receiver != null && !receiver.Visible && receiver.Health == 5, $"Missing rock at {x}, {player.Origin}.");
            Require(player.Landed, $"Not grounded at {player.Origin}");
            input(XSharp.Engine.Keys.SHOT);
            for (int i = 0; i < 190; i++) BaseEngine.RunSingleFrame();
            Require(receiver!.Health == 5 && Cell(0, 0) == 0x11, "Normal attack released a rock.");
            input(XSharp.Engine.Keys.NONE);
            bool cavern = x == 3464;
            int[] ceiling = cavern ? [0x95, 0x2A, 0x96, 0x32, 0x0E, 0x33, 0x1B, 0x11, 0x34, 0x35, 0x14, 0x36]
                                   : [0x16, 0, 0x17, 0x18, 0x19, 0x1A, 0x1B, 0x11, 0x1C, 0x1D, 0x1E, 0x1F];
            int[] landing = cavern ? [0x37, 0x0E, 0x38, 0x10, 0x11, 0x12, 0x39, 0x14, 0x3A]
                                   : [0x26, 0x19, 0x27, 0x10, 0x11, 0x12, 0x28, 0x1E, 0x29];
            // The second projectile reuses Y fraction $C0 in original-slot mode.
            int impact = cavern ? 56 : engine.UseOriginalObjectSlots ? 62 : 61;
            for (int i = 0; i <= 220; i++)
            {
                BaseEngine.RunSingleFrame();
                var shot = engine.Entities.OfType<XSharp.Enemies.X3.FallingRock>().SingleOrDefault(a => a.Alive || a.Spawning);
                Require(receiver.Alive == (i < 90), $"Receiver lifetime at {x}, tick {i}.");
                if (receiver.Alive)
                    Require(receiver.Health == (i < 25 ? 5 : 4), $"Field contact at {x}, tick {i}.");
                for (int k = 0; k < ceiling.Length; k++)
                {
                    int row = k / 3;
                    int expected = i < 74 - 16 * row ? ceiling[k] : !cavern ? 0 : row == 0 ? 0x2C : 0x2D;
                    Require(Cell(16 * (k % 3 - 1), 16 * (row - 2)) == expected, $"Support {x}, tick {i}, tile {k}.");
                }
                if (i < 32) Require(shot == null, "Early falling body.");
                if (i >= 32 && i < impact)
                {
                    int age = System.Math.Max(0, i - (engine.UseOriginalObjectSlots ? 33 : 32));
                    int fraction = cavern && engine.UseOriginalObjectSlots ? 192 : 0;
                    int offset = fraction + 32 * age * (age + 1);
                    if (i == impact - 1) offset = (cavern ? 67 : 99) * 256 + (offset & 255);
                    Require(shot != null && shot.Origin == new Vector(x, y + FixedSingle.FromSubpixels(offset)) &&
                        shot.Velocity == new Vector(0, FixedSingle.FromSubpixels(64 * age)), $"Rock trajectory {x}, tick {i}.");
                }
                int dy = cavern ? 48 : 80;
                if (i < impact) Require(Cell(0, dy) != landing[1], "Premature landing patch.");
                else
                    for (int k = 0; k < landing.Length; k++)
                        Require(Cell(16 * (k % 3 - 1), dy + 16 * (k / 3)) == landing[k], $"Landing {x}, tick {i}, tile {k}.");
                if (i == impact + 1)
                {
                    var pieces = engine.Entities.OfType<XSharp.Enemies.X3.RockFragment>().Where(p => p.Alive).ToArray();
                    Require(pieces.Length == 8 && pieces.All(p => p.UpsideDown == (p.CurrentAnimation.CurrentFrame < 2)) &&
                        pieces.Select(p => p.CurrentAnimation.CurrentFrame).Order().SequenceEqual(new[] { 0, 0, 1, 1, 2, 2, 3, 3 }),
                        $"Fragment poses at {x}.");
                }
            }
        }
        Console.WriteLine("Tunnel Rhino hanging rocks: normal and charged Triad Thunder, both supports, falls and landings passed.");
        return 0;
    }

    internal static int RunGansekiCarrier(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.NoClip = player.GodMode = true;
        // Checkpoint 2 avoids the intro's scripted camera. Cross the
        // placement at (5760,584), then stay put through one complete dive.
        for (int i = 0; i <= 185; i++)
        {
            int cx = System.Math.Min(5760, 5456 + 8 * i);
            engine.Camera.SetOrigin((cx, 536), false);
            player.Origin = (cx - 48, 536);
            BaseEngine.RunSingleFrame();
            var body = engine.Entities.OfType<XSharp.Enemies.X3.GansekiCarrier>().SingleOrDefault(e => e.Alive);
            if (i < 23 || i == 184)
            {
                Require(body is null, $"Unexpected active carrier on tick {i}.");
                continue;
            }
            if (i == 185)
            {
                // A reused slot can retain fractional coordinates.
                Require(body is { ControllerAge: 1 } && body.Origin.RoundToFloor() == new Vector(5810, 440),
                    "Missing second pass at the original anchor.");
                continue;
            }
            int age = i - 22;
            Require(body?.ControllerAge == age, $"Missing carrier update {age}.");
            var jet = engine.Entities.OfType<XSharp.Enemies.X3.GansekiCarrierExhaust>().Single(e => e.Alive);
            int frame = System.Math.Clamp((age - 50) / 6, 0, 4);
            Require(body!.CurrentAnimation.CurrentFrame == frame &&
                jet.CurrentAnimation.CurrentFrame == 16 + (age - 1) % 12 / 2 &&
                jet.Origin == body.Origin.RoundToFloor(), $"Unexpected carrier or exhaust pose on update {age}.");
            int descent = System.Math.Min(48, age - 1);
            int ascent = System.Math.Max(0, age - 75);
            var expected = new Vector(5810 - (descent + ascent) * 0.5, 440 + descent * 3 - ascent * (767.0 / 256));
            Require(body.Origin == expected && body.Velocity == new Vector(-0.5, age < 50 ? 3 : -767.0 / 256),
                $"Carrier update {age} at {body.Origin} with {body.Velocity}, expected {expected}.");
            if (age is < 2 or > 74) continue;
            var mine = engine.Entities.OfType<XSharp.Enemies.X3.GansekiMine>().Single(e =>
                e.Alive && e.Deployment == XSharp.Enemies.X3.GansekiMineDeployment.CarriedLeft);
            int flight = System.Math.Max(0, age - 50);
            Require(mine.CurrentAnimation.CurrentFrame == (age < 50 ? 0 : ((flight + 1) / 4) % 4),
                $"Unexpected mine spin on carrier update {age}.");
            if (age <= 50)
                Require(mine.Origin == expected.RoundToFloor() + (0, 16) &&
                    mine.Velocity == (age < 50 ? Vector.NULL_VECTOR : new Vector(-2.5, -0.5)),
                    $"Incorrect attachment or release at update {age}, mine {mine.Origin} with {mine.Velocity}.");
            else if (age == 51)
                Require(mine.Origin == new Vector(5783.5, 599.75) && mine.Velocity == new Vector(-2.5, -0.25),
                    $"Unexpected first free flight at {mine.Origin} with {mine.Velocity}.");
        }
        Console.WriteLine("Ganseki Carrier: dive, payload, exhaust, release, ascent and replacement verified.");
        return 0;
    }

    internal static int RunGansekiMine(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.NoClip = player.GodMode = true;
        // Approach the first placed drop in X3/10 without forcing its activation.
        for (int i = 0; i < 130; i++)
        {
            int cx = System.Math.Min(4096, 3792 + 8 * i);
            engine.Camera.SetOrigin((cx, 1352), false);
            player.Origin = (cx, 1352);
            BaseEngine.RunSingleFrame();
            var mine = engine.Entities.OfType<XSharp.Enemies.X3.GansekiMine>().SingleOrDefault(m => m.Alive);
            if (i < 23)
            {
                Require(mine == null, $"Early mine at tick {i}.");
                continue;
            }

            int age = i - 22;
            Require(mine != null && mine.ControllerAge == age && mine.Visible
                && mine.Deployment == XSharp.Enemies.X3.GansekiMineDeployment.Drop,
                $"Expected a visible mine of age {age} at tick {i}.");
            var shake = engine.WorldCameraLeftTop - engine.Camera.LeftTop;
            int offset = age is >= 28 and <= 56 && age % 2 == 0 ? 3 : 0;
            Require(shake == new Vector(0, offset), $"Unexpected mine shake {shake} at age {age}.");
            if (age is 26 or 27 or 107)
            {
                int pieces = engine.Entities.OfType<XSharp.Enemies.X3.GansekiMineFragment>().Count(p => p.Alive);
                Require(pieces == (age == 27 ? 3 : 0), $"Unexpected {pieces} pieces at age {age}.");
            }

            bool matches = age switch
            {
                <= 26 => mine!.Origin == new Vector(4096, 1296 + age * 4) && mine.Velocity == new Vector(0, 4),
                27 => mine!.Origin == new Vector(4096, 1406) && mine.Velocity == new Vector(0, -1.99609375),
                41 => mine!.Origin == new Vector(4096, 1406.3046875) && mine.Velocity == new Vector(0, 0),
                43 => mine!.Origin == new Vector(4095.75, 1406.3046875) && mine.Velocity == new Vector(-0.25, 0),
                53 => mine!.Origin == new Vector(4079.5, 1410.3046875) && mine.Velocity == new Vector(-2.5, 0)
                    && mine.CurrentAnimation.CurrentFrame == 3,
                107 => mine!.Origin == new Vector(3944.5, 1440.0546875) && mine.Velocity == new Vector(-2.5, 1)
                    && mine.CurrentAnimation.CurrentFrame == 0,
                _ => true
            };
            Require(matches, $"Unexpected drop at {mine!.Origin}, speed {mine.Velocity}, age {age}.");
        }
        Console.WriteLine("Ganseki Mine: fall, impact, fragments, shake, roll and ledge verified.");
        return 0;
    }

    internal static int RunDrimoleW(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.NoClip = player.GodMode = true;
        for (int cx = 2624; cx <= 2928; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 1712), false);
            player.Origin = (2988, 1652);
            BaseEngine.RunSingleFrame();
        }

        var body = engine.Entities.OfType<XSharp.Enemies.X3.DrimoleW>().Single(e => e.Alive);
        Require(body.CurrentAction == XSharp.Enemies.X3.DrimoleW.Action.Patrol && body.Visible,
            $"Expected an active patrol at {body.Origin}.");
        player.Origin = body.PixelOrigin + (64, 0);
        // Seeds 1 and 2 retain their low bit across intervening engine draws.
        // Exercise the first lob on a fresh record, then the first drill.
        engine.RNG.UpdateSeed(1);
        bool drill = false, lob = false;
        for (int tick = 0; tick < 90 && !drill; tick++)
        {
            BaseEngine.RunSingleFrame();
            foreach (var shot in engine.Entities.OfType<XSharp.Enemies.X3.DrimoleWShot>().Where(s => s.Alive))
            {
                if (!shot.Lobbed && shot.ControllerAge == 16)
                {
                    Require(shot.Velocity == new Vector(2, 0) && shot.CurrentAnimation.CurrentFrame == 14,
                        $"Unexpected drill acceleration at {shot.Origin} with {shot.Velocity}.");
                    drill = true;
                }
                if (shot.Lobbed && shot.ContactDamage == 0)
                {
                    Require(shot.ControllerAge == 38 && shot.Origin == new Vector(3019.9375, 1691.25)
                        && shot.Velocity == new Vector(2.15625, 4.5) && shot.CurrentAnimation.CurrentFrame == 17,
                        $"Unexpected lob impact at {shot.Origin}, age {shot.ControllerAge}, speed {shot.Velocity}.");
                    lob = true;
                    engine.RNG.UpdateSeed(2);
                }
            }
        }
        Require(drill && lob, $"Drill {drill}, lob {lob}, body {body.Origin}, player {player.Origin}.");
        var upper = engine.Entities.OfType<XSharp.Enemies.X3.DrimoleWShot>().Single(s => s.Alive && !s.Lobbed);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        // The drill reuses the lob record in original-slot mode. The impact
        // uses a fresh small-effect record and starts at an integer position.
        var expected = engine.UseOriginalObjectSlots ? new Vector(2966.9375, 1701.25) : new Vector(2966, 1701);
        Require(upper.Origin == expected && upper.Velocity == new Vector(0.3125, 0),
            $"Unexpected drill impact at {upper.Origin} with {upper.Velocity}.");
        var wall = engine.Entities.OfType<XSharp.Enemies.X3.DrimoleWDrillingEffect>().Single(e => e.Alive);
        Require(!wall.Visible && wall.CurrentAnimation.CurrentFrame == 23, "Unexpected impact initialization.");
        for (int i = 1; i <= 48; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(wall.Origin == new Vector(2988, 1701) && (i == 48 ? !wall.Alive || wall.MarkedToRemove : wall.Visible),
                $"Incorrect wall effect on drilling tick {i}.");
            var chips = engine.Entities.OfType<XSharp.Enemies.X3.DrimoleWDrillingEffect>()
                .Where(e => e.Alive && e != wall).OrderBy(e => e.Index).ToArray();
            Require(chips.Length == System.Math.Min(5, i / 8) && chips.All(e => e.CurrentAnimation.CurrentFrame == 18),
                $"Unexpected chips on drilling tick {i}.");
            if (i == 8)
                Require(chips[0].Origin == upper.PixelOrigin && !chips[0].Visible, "Unexpected first chip origin.");
            if (i == 9)
            {
                var first = new Vector(engine.UseOriginalObjectSlots ? 2967.5 : 2966.5, 1699.1796875);
                Require(chips[0].Origin == first && chips[0].Visible == ((engine.FrameCounter & 1) == 0),
                    $"First chip at {chips[0].Origin} on frame {engine.FrameCounter}.");
            }
        }
        Console.WriteLine($"Drimole-W patrol and both attacks verified at {body.Origin}.");
        return 0;
    }

    internal static int RunWildTank(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        for (int cx = 1536; cx <= 1904; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 928), false);
            player.Origin = (1880, 928);
            BaseEngine.RunSingleFrame();
        }
        var tank = engine.Entities.OfType<XSharp.Enemies.X3.WildTank>().Single(e => e.Alive && e.PixelOrigin.X == 1840);
        Require(!tank.StartsBuried, $"Unexpected ambush at {tank.Origin}.");
        XSharp.Enemies.X3.WildTankShell WaitForShell()
        {
            for (int i = 0; i < 125; i++)
            {
                BaseEngine.RunSingleFrame();
                var shot = engine.Entities.OfType<XSharp.Enemies.X3.WildTankShell>()
                    .SingleOrDefault(s => s.Alive && s.Tank.Target == tank && s.ControllerAge == 1);
                if (shot != null) return shot;
            }
            throw new InvalidOperationException($"Missing shot from tank at {tank.Origin}, age {tank.ControllerAge}.");
        }

        var first = WaitForShell();
        Require(first.Origin == new Vector(1838.625, 890.25) && first.Velocity == new Vector(2.625, -4.75),
            $"Unexpected first launch at {first.Origin} with velocity {first.Velocity}.");
        for (int i = 1; i < 48; i++) BaseEngine.RunSingleFrame();
        Require(first.Origin == new Vector(1962, 949) && first.CurrentAnimation.CurrentFrame == 14,
            $"Wrong approach to the pit wall at {first.Origin}.");
        BaseEngine.RunSingleFrame();
        if (engine.UseOriginalObjectSlots)
        {
            Require(!first.Visible && first.Origin == new Vector(1962.625, 956.25),
                $"Wrong wall correction at {first.Origin}.");
            BaseEngine.RunSingleFrame();
        }
        Require(!first.Alive || first.MarkedToRemove, "First shell survived the wall.");

        var second = WaitForShell();
        Vector expected = engine.UseOriginalObjectSlots ? new Vector(1946.5625, 978.75) : new Vector(1946.9375, 978.5);
        Require(second.Velocity == new Vector(2.3125, -4.75), $"Wrong second launch speed {second.Velocity}.");
        for (int i = 1; i < 50; i++) BaseEngine.RunSingleFrame();
        Require(second.CurrentAnimation.CurrentFrame == 14 && second.Velocity.Y == 7.5,
            $"Second shell stopped early at {second.Origin}.");
        BaseEngine.RunSingleFrame();
        Require(second.ControllerAge == 51 && second.Origin == expected && second.Velocity == Vector.NULL_VECTOR &&
            second.CurrentAnimation.CurrentFrame == 23 && second.Hitbox.Width == 12, $"Wrong landing at {second.Origin}.");
        BaseEngine.RunSingleFrame();
        Require(second.Alive && second.Origin == expected && second.Hitbox.Width == 10, "Wrong planted shell state.");
        Console.WriteLine($"Wild Tank first shell hit the wall at 49. Second planted at {expected} on update 51.");
        return 0;
    }

    internal static int RunMudPourer(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        for (int cx = 1360; cx <= 1664; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 1400), false);
            player.Origin = (1540, 1400);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.MudPourer>().Single(e => e.Alive && e.PixelOrigin.X == 1664);
        var start = body.Origin;
        Require(body.DripLifetime == 28, $"Unexpected drip lifetime {body.DripLifetime} at {start}.");
        for (int i = 0; i < 200; i++)
        {
            engine.Camera.SetOrigin(body.PixelOrigin, false);
            BaseEngine.RunSingleFrame();
            Require(body.Alive && !body.MarkedToRemove, $"Mud Pourer retired at {body.Origin}.");
            if (body.ControllerAge == 94) Require(body.Origin == start, $"Moved during growth at {body.Origin}.");
            if (body.ControllerAge < 95) continue;
            // The +34 contact edge and four-pixel lookahead reach the belt on
            // the first fall. $04:C92A pushes the resolved body half a pixel.
            Require(body.ControllerAge == 95 && body.CurrentAnimation.CurrentFrame == 14 &&
                body.Origin == start + (0.5, 5) && body.Velocity == Vector.NULL_VECTOR,
                $"Unexpected mud impact at {body.Origin}, velocity {body.Velocity}, age {body.ControllerAge}.");
            Console.WriteLine($"Mud Pourer from {start} reached {body.Origin} on update {body.ControllerAge}.");
            for (int k = 0; k < 42; k++) BaseEngine.RunSingleFrame();
            Require(body.Origin == start + (0.5, 0) && body.CurrentAnimation.CurrentFrame == 0,
                $"Failed to reset at {body.Origin}.");
            return 0;
        }
        throw new InvalidOperationException($"No mud impact at {body.Origin}.");
    }

    internal static int RunMineTortoise(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var (x, y, surface) = engine.CurrentLevel switch
        {
            4 => (2768, 1264, 0x3C0),
            11 => (1872, 2368, 0x830),
            _ => throw new ArgumentException("Use X3 level 04 or 11.")
        };
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        VisitX3WaterMarker(engine, surface);
        for (int cx = x - 304; cx <= x - 64; cx += 8)
        {
            engine.Camera.SetOrigin((cx, y), false);
            player.Origin = (x - 132, y);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.MineTortoise>().Single(e => e.Alive && e.PixelOrigin.X == x);
        Require(body.Health == 9 && body.Mode == XSharp.Enemies.X3.MineTortoiseMode.Drift,
            $"Mine Tortoise at {body.Origin} in {body.Mode} with HP {body.Health}.");
        body.Health = 0;
        Require(body.Health == 16 && body.Mode == XSharp.Enemies.X3.MineTortoiseMode.Release,
            $"Mine Tortoise could not release at {body.Origin}.");
        int splashRequests = 0, splashY = 0;
        engine.NativeSoundRequested += cue =>
        {
            if (cue.Command != 0x14 || cue.Source != body.GetType().FullName) return;
            splashRequests++;
            splashY = body.Origin.Y.Floor();
        };
        for (int i = 0; i < 400; i++)
        {
            engine.Camera.SetOrigin(body.PixelOrigin, false);
            player.Origin = body.PixelOrigin - (100, 0);
            BaseEngine.RunSingleFrame();
            // The first placement in 04 is below a solid roof. In 11 the
            // shaft is open all the way to the first water line.
            if (engine.CurrentLevel == 4 && !body.CheckTouchingEntities)
            {
                Require(i == 206 && body.Alive && body.Visible && body.Origin.Y == (FixedSingle)1055.875,
                    $"Unexpected mine impact at {body.Origin} after {i + 1} updates.");
                BaseEngine.RunSingleFrame();
                var frames = engine.Entities.OfType<XSharp.Enemies.X3.MineTortoiseFragment>()
                    .Where(p => p.Alive).Select(p => p.CurrentAnimation.CurrentFrame).Order().ToArray();
                Require(body.Alive && !body.Visible && frames.SequenceEqual(new[] { 23, 23, 24, 24 }),
                    $"Unexpected fragments [{string.Join(",", frames)}].");
                BaseEngine.RunSingleFrame();
                Require(!body.Alive, "Mine survived its release tick.");
                Require(splashRequests == 0, "A roof collision emitted a water splash.");
                Console.WriteLine("Mine Tortoise reached the roof, emitted four fragments and retired.");
                return 0;
            }
            Require(body.Alive && !body.MarkedToRemove, $"Mine retired at {body.Origin} after {i + 1} updates.");
            if (body.Mode != XSharp.Enemies.X3.MineTortoiseMode.Float) continue;
            Require(engine.CurrentLevel == 11 && i == 269 && body.Origin.Y.Floor() == surface - 5 && body.CurrentAnimation.CurrentFrame == 17 && !body.Invincible,
                $"Unexpected mine surface transition at {body.Origin}, pose {body.CurrentAnimation.CurrentFrame}.");
            Require(splashRequests == 1 && splashY == surface + 3,
                $"Expected one splash at Y={surface + 3}, got {splashRequests} at {splashY}.");
            Console.WriteLine($"Mine Tortoise splashed at Y={splashY} and floated at {body.Origin} after {i + 1} updates.");
            return 0;
        }
        throw new InvalidOperationException($"Mine did not float at {body.Origin}.");
    }

    internal static int RunHelit(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 2,
            "Use X3/02 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        // Enter event 3 from the left without creating the enemy from the test.
        for (int cx = 416; cx <= 656; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 880), false);
            player.Origin = (605, 920);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.Helit>().Single(e => e.Alive && e.PixelOrigin.X == 720);
        Require(body.Health == 5 && ((IX3WeaponTarget)body).ActiveForTargeting, "Helit is not ready at event 3.");
        return CheckTwoLemonDefeat<XSharp.Enemies.X3.HelitFragment>(engine, body, [10, 11, 12]);
    }

    // Visit the native type 2 $08 marker before relocating a probe into a
    // pool. Teleporting directly to the destination bypasses its admission.
    internal static void VisitX3WaterMarker(BaseEngine engine, int surface)
    {
        Vector origin = surface switch
        {
            960 => (2560, 640),   // row 0 at (2688,640)
            2096 => (1536, 1920), // row 1 at (1664,1920)
            512 => (4224, 384),   // row 2 at (4256,384)
            _ => throw new ArgumentOutOfRangeException(nameof(surface))
        };
        bool noClip = engine.Player.NoClip;
        engine.Player.NoClip = true;
        engine.Player.Origin = origin;
        engine.Camera.SetOrigin(origin, false);
        BaseEngine.RunSingleFrame();
        engine.Player.NoClip = noClip;
        Require(engine.CurrentX3WaterReference == surface && engine.CurrentWaterSurface == surface,
            $"Missing water marker at {origin} for X3/{engine.CurrentStage:D2}.");
    }

    internal static int RunPlayerWater(BaseEngine engine)
    {
        // Pick an exposed surface in each of the packaged foreground layouts.
        var (x, y) = (engine.CurrentGame, engine.CurrentStage) switch
        {
            (XSharp.Engine.Content.OriginalGame.X1, 1) => (920, 416),
            (XSharp.Engine.Content.OriginalGame.X1, 2) => (344, 1360),
            (XSharp.Engine.Content.OriginalGame.X1, 11) => (2712, 768),
            (XSharp.Engine.Content.OriginalGame.X2, 3) => (488, 624),
            (XSharp.Engine.Content.OriginalGame.X2, 10) => (184, 736),
            (XSharp.Engine.Content.OriginalGame.X3, 4) => (2616, 960),
            (XSharp.Engine.Content.OriginalGame.X3, 11) => (4392, 512),
            _ => throw new ArgumentException("Use a stage with water.")
        };
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = true;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
        if (engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3) VisitX3WaterMarker(engine, y);
        engine.Camera.SetOrigin((x, y), false);
        player.Origin = (x, y - 24);
        player.Velocity = (0, 2);
        bool splash = false, spray = false;
        for (int tick = 0; tick < 32; tick++)
        {
            BaseEngine.RunSingleFrame();
            foreach (var effect in engine.Entities.OfType<SpriteEffect>().Where(e =>
                e.Alive && e.Visible && e.SpriteSheetName == "X3 Water Splash"))
            {
                splash |= effect.CurrentAnimationName == "Original" && effect.Origin.Y.Floor() == y &&
                    effect.CurrentAnimation.CurrentFrame == 2;
                spray |= effect.CurrentAnimationName == "Bubble" && effect.Velocity.Y == -2;
            }
        }
        if (engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3)
            Require(engine.CurrentWaterSurfaceAt(x) == y && engine.CurrentX3WaterReference == y, "Lost water marker.");
        Require(splash && spray, $"Water at {x},{y} splash={splash} spray={spray} player={player.Origin}");
        Console.WriteLine($"PASS {engine.CurrentGame}/{engine.CurrentStage} player splash and entry bubbles");
        return 0;
    }

    internal static int RunMineCart(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        Require(engine.CurrentStage == 3, "Use X1/03 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = true;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
        foreach (var (x, y, end) in new[] { (282, 366, 1800), (1774, 2394, 4288), (5847, 1104, 7800) })
        {
            player.NoClip = true;
            for (int cx = x - 240; cx <= x; cx += 8)
            {
                engine.Camera.SetOrigin((cx, y), false);
                player.Origin = (cx, y - 38);
                BaseEngine.RunSingleFrame();
            }
            var cart = engine.Entities.OfType<XSharp.Objects.X1.MineCart>().SingleOrDefault(c => c.Alive && c.Origin.X == x);
            Require(cart != null, $"Missing mine cart at {x},{y}.");
            player.NoClip = false;
            player.Velocity = Vector.NULL_VECTOR;
            player.Origin = (x, cart!.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
            var kills = new HashSet<Sprite>();
            void OnCartHit(Sprite source, Sprite victim, FixedSingle damage)
            {
                if (damage > 0 && victim.Health == 0 && victim.Origin.X > source.Origin.X && source.Velocity.X > 0)
                    kills.Add(victim);
            }
            cart.HurtEvent += OnCartHit;
            bool reachedSpeedCap = false;
            for (int i = 0; i < 800 && cart.Origin.X < end; i++)
            {
                var prev = cart.Origin;
                engine.Camera.SetOrigin(prev, false);
                BaseEngine.RunSingleFrame();
                reachedSpeedCap |= cart.Velocity.X == 5;
                // The third route has real walls on both sides of its drop.
                bool shaft = prev.X >= 6175 && prev.X <= 6288 && prev.Y < 1450;
                Require(cart.Alive && (i < 6 || cart.Origin.X > prev.X || shaft),
                    $"Cart stopped or reversed at {prev} -> {cart.Origin}.");
                Require((player.Origin.X - cart.Origin.X).Abs <= 1 && (cart.Hitbox.Top - player.Hitbox.Bottom).Abs <= 1,
                    $"Cart lost rider at {cart.Origin}, player {player.Origin}.");
                Require(cart.CurrentAnimation.CurrentFrame is 0 or 1 && cart.Velocity.X.Abs <= 5,
                    $"Invalid rolling pose or speed at {cart.Origin}.");
            }
            cart.HurtEvent -= OnCartHit;
            var defeated = kills.Select(e => e.GetType().Name).GroupBy(name => name)
                .ToDictionary(group => group.Key, group => group.Count());
            Console.WriteLine($"Cart {x} frontal kills: {string.Join(", ", defeated.Select(k => $"{k.Key}={k.Value}"))}.");
            string[] expected = x switch
            {
                282 => ["Flammingle"],
                1774 => ["DigLabour", "MetalWing"],
                _ => ["BattonBone", "DigLabour"]
            };
            foreach (string target in expected)
                Require(defeated.ContainsKey(target), $"Cart {x} did not defeat {target} on frontal contact.");
            Require(reachedSpeedCap, $"Cart from {x} never reached full speed.");
            Require(cart.Origin.X >= end, $"Cart did not reach {end}.");
            Console.WriteLine($"Cart from {x} reached {cart.Origin} with rider {player.Origin}.");
            if (x == 282)
            {
                input(XSharp.Engine.Keys.JUMP);
                for (int frame = 0; frame < 3; frame++)
                    BaseEngine.RunSingleFrame();
                var launch = player.Origin;
                var speed = cart.Velocity.X;
                Require(player.GoingUp || player.NormalJumping, $"Missing jump pose at {launch}.");
                for (int frame = 0; frame < 4; frame++)
                    BaseEngine.RunSingleFrame();
                input(XSharp.Engine.Keys.NONE);
                Require(speed > 0 && player.Origin.X == launch.X + 4 * speed && player.Origin.Y < launch.Y &&
                    player.Velocity.X == 0, $"Cart jump from {launch} at {speed} reached {player.Origin}, velocity {player.Velocity}.");
                Console.WriteLine($"Cart jump from {launch} at {speed} reached {player.Origin}.");
            }
            if (x == 5847)
            {
                // Follow the last cart past the ordinary wall into the $34 strip.
                for (int tick = 0; tick < 100 && cart.Alive && cart.CollisionData != XSharp.Engine.Collision.CollisionData.NONE; tick++)
                {
                    engine.Camera.SetOrigin(cart.Origin, false);
                    BaseEngine.RunSingleFrame();
                }
                var impact = cart.Origin;
                Require(cart.Alive && cart.CollisionData == XSharp.Engine.Collision.CollisionData.NONE &&
                    engine.Entities.OfType<XSharp.Objects.X1.MineCartDust>().Count() == 8,
                    $"Missing cart crash and dust at {impact}.");
                int[] poses = [0, 0, 7, 7, 7, 7, 7, 8, 8];
                foreach (int pose in poses)
                {
                    BaseEngine.RunSingleFrame();
                    Require(cart.Alive && cart.Origin == impact && cart.CurrentAnimation.CurrentFrame == pose,
                        $"Expected crash image {pose} at {impact}, got {cart.CurrentAnimation.CurrentFrame} at {cart.Origin}.");
                }
                var pieces = engine.Entities.OfType<XSharp.Objects.X1.MineCartFragment>().OrderBy(f => f.NativeSlot).ToArray();
                Require(pieces.Length == 8, $"Expected eight fragments, got {pieces.Length}.");
                BaseEngine.RunSingleFrame();
                Require(cart.Origin == impact + new Vector(1, -3.75), $"Wreck stayed at {cart.Origin}.");
                Require(pieces.All(f => f.Alive && f.CurrentAnimation.CurrentFrame == f.Control.Image) &&
                    pieces.Any(f => f.Visible), "Missing cart fragment presentation.");
                Console.WriteLine($"Cart crash at {impact}, eight fragments, wreck at {cart.Origin}.");
            }
        }
        Console.WriteLine("PASS X1/03 mine cart tracks and rider transport");
        return 0;
    }

    internal static int RunEscanail(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage is 11 or 14,
            "Use Doppler II at checkpoint 0, optionally with --vile-alive.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        // The downward support probe is 26 pixels below the origin.
        // The opposite wall in directory 16 ends at Y=1024 (map $9D to $6F).
        bool shaft = engine.CurrentStage == 11;
        var (x, y0, bottom) = shaft ? (3888, 736, 806) : (4048, 864, 998);
        for (int cx = x - 272; cx <= x - 48; cx += 8)
        {
            engine.Camera.SetOrigin((cx, y0 + 32), false);
            player.Origin = (cx, y0 - 6);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.Escanail>()
            .Single(e => e.Alive && e.PixelOrigin == new Vector(x, y0));
        Require(body.Direction == (shaft ? Direction.RIGHT : Direction.LEFT) && body.Health == 63, $"Unexpected wall at {body.Origin}.");
        foreach (int hp in new[] { 60, 57, 54 })
        {
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = XSharp.Engine.Players.BusterProfile.X3,
                InitialDirection = Direction.RIGHT, Origin = body.Hitbox.Center
            });
            shot.Spawn();
            for (int i = 0; i < 12 && body.Health != hp; i++) BaseEngine.RunSingleFrame();
            Require(body.Health == hp, $"Expected {hp} HP, got {body.Health} at {body.Origin}.");
        }
        Require(engine.Entities.OfType<XSharp.Enemies.X3.EscanailShellPiece>().Where(e => e.Alive)
            .Select(e => e.CurrentAnimation.CurrentFrame).Order().SequenceEqual(new[] { 16, 17 }),
            "Expected both shell pieces.");
        player.NoClip = false;
        player.Velocity = Vector.NULL_VECTOR;
        player.Origin = (body.Hitbox.Center.X, body.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
        void CheckRider()
        {
            Require(body.GetPlayerSolidContact(player).BlockingSides == Direction.DOWN &&
                player.Hitbox.Bottom.Floor() == body.Hitbox.Top.Floor(),
                $"Rider at {player.Origin}, bottom {player.Hitbox.Bottom}, platform {body.Origin} top {body.Hitbox.Top}, contact {body.GetPlayerSolidContact(player)}.");
        }
        for (int i = 0; i < 130 && body.PixelOrigin.Y == y0; i++) BaseEngine.RunSingleFrame();
        Require(body.PixelOrigin.Y == y0 + 1, $"No descent at {body.Origin}.");
        CheckRider();
        for (int y = y0 + 2; y <= bottom; y++)
        {
            BaseEngine.RunSingleFrame();
            Require(body.PixelOrigin.Y == y, $"Expected descent to {y}, got {body.Origin}.");
            CheckRider();
        }
        var low = body.Origin;
        for (int i = 0; i < 120; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(body.Origin == low, $"Moved during lower wait at {i}, {low} -> {body.Origin}.");
            CheckRider();
        }
        for (int i = 1; i <= 8; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(body.Origin == low - (0, FixedSingle.FromSubpixels(64 * i)), $"Incorrect ascent on tick {i} at {body.Origin}.");
            CheckRider();
        }
        Console.WriteLine($"PASS X3/{engine.CurrentStage} Escanail shell, rider, {bottom - y0}-pixel descent, lower wait and ascent, slots={engine.UseOriginalObjectSlots}");
        return 0;
    }

    internal static int RunAtareeter(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 8,
            "Use X3/08 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var layout = engine.World.ForegroundLayout;
        var original = engine.ResolveLevelMap("ForegroundTilemap", 0x15);
        var replacement = engine.ResolveLevelMap("ForegroundTilemap", 0x17);
        int cx = 5600;
        foreach (var (x, y) in new[] { (5904, 1184), (6096, 1184), (6192, 1200), (6416, 1152), (6576, 1200) })
        {
            Vector cell = new Vector(x - 1, y + 8) + Consts.WORLD_OFFSET;
            Require(layout.GetMapFrom(cell) == original, $"Unexpected starting floor at {cell}.");
            for (; cx <= x - 80; cx += 8)
            {
                engine.Camera.SetOrigin((cx, y), false);
                player.Origin = (cx - 40, y - 48);
                BaseEngine.RunSingleFrame();
            }
            var bodies = engine.Entities.OfType<XSharp.Enemies.X3.Atareeter>().Where(e => e.Alive).ToArray();
            var body = bodies.SingleOrDefault(e => e.PixelOrigin == new Vector(x, y))
                ?? throw new InvalidOperationException($"Expected Atareeter at {x},{y} with camera {engine.Camera.Origin}, found {string.Join(", ", bodies.Select(e => e.Origin))}.");
            // A reused slot retains its fractions. The first leftward step can
            // eat the starting cell before reaching the adjacent column.
            var start = body.Origin;
            var next = start - (FixedSingle.FromSubpixels(32), 0);
            var firstCell = next.RoundToFloor() + (0, 8) + Consts.WORLD_OFFSET;
            var firstMap = layout.GetMapFrom(firstCell);
            var neighbor = firstCell - (16, 0);
            var neighborMap = layout.GetMapFrom(neighbor);
            Require(firstMap != replacement && neighborMap != replacement, $"Unexpected floor at {start}.");
            for (int i = 0; i < 40 && body.Origin == start; i++)
            {
                Require(layout.GetMapFrom(firstCell) == firstMap, $"Premature terrain edit at {firstCell}.");
                BaseEngine.RunSingleFrame();
            }
            Require(body.Direction == Direction.LEFT && body.Origin == next &&
                layout.GetMapFrom(firstCell) == replacement && layout.GetMapFrom(neighbor) == neighborMap,
                $"Unexpected first bite at {body.Origin} from {start} facing {body.Direction}, map {layout.GetMapFrom(firstCell)?.ID}.");
            var chips = engine.Entities.OfType<XSharp.Enemies.X3.AtareeterFragment>()
                .Where(e => e.Alive && e.PixelOrigin == body.PixelOrigin).ToArray();
            Require(chips.Length == 3 && chips.All(e => e.CurrentAnimation.CurrentFrame is >= 4 and <= 7),
                $"Expected three floor pieces at {body.Origin}, got {chips.Length}.");
            Console.WriteLine($"Atareeter {start} -> {body.Origin}, floor {firstMap?.ID} -> {replacement.ID}.");
        }
        Console.WriteLine("PASS X3/08 Atareeter five placements, first bite, adjacent terrain and fragment poses");
        return 0;
    }

    internal static int RunCaterkiller(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 5,
            "Use X3/05 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        for (int cx = 512; cx <= 752; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 1632), false);
            player.Origin = (890, 1632);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.Caterkiller>().Single(e => e.Alive && e.PixelOrigin.X == 816);
        for (int i = 0; i < 60 && body.RemainingTicks < 200; i++) BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        var shots = engine.Entities.OfType<XSharp.Enemies.X3.CaterkillerShot>()
            .Where(e => e.Alive && e.Owner.Target == body).ToArray();
        Require(body.Health == 5 && shots.Length == 2 && shots.Count(e => e.Lower) == 1 &&
            shots.All(e => e.RemainingTicks == 0), $"Expected two charges at {body.Origin}, got {shots.Length}.");
        for (int i = 0; i < 80 && shots.Any(e => e.RemainingTicks == 0); i++) BaseEngine.RunSingleFrame();
        Require(shots.All(e => e.Alive && e.RemainingTicks == 67 && e.CurrentAnimation.CurrentFrame == 17 &&
            (e.Velocity.Y > 0) == e.Lower), $"Expected two opposite launches at {body.Origin}.");
        return CheckTwoLemonDefeat<XSharp.Enemies.X3.CaterkillerFragment>(engine, body, [22, 23, 24, 26]);
    }

    internal static int RunBlady(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 3,
            "Use X3/03 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        // Enter placement 49 from the left. Retain both the native fall and the landing.
        for (int cx = 2880; cx <= 3120; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 2384), false);
            player.Origin = (3050, 2390);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.Blady>().Single(e => e.Alive);
        Require(body.Health == 16 && ((IX3WeaponTarget)body).ActiveForTargeting,
            $"Blady is not ready at event 49, position {body.Origin}.");
        NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = XSharp.Engine.Players.BusterProfile.X3,
            InitialDirection = Direction.RIGHT, Origin = body.Hitbox.Center
        });
        shot.Spawn();
        for (int i = 0; i < 12 && body.Health == 16; i++) BaseEngine.RunSingleFrame();
        Require(body.Health == 13 && !body.NativeState.Deploying, $"Unexpected Blady impact at {body.Origin}: {body.Health} HP.");
        for (int i = 0; i < 60 && body.Alive && !body.NativeState.Deploying; i++) BaseEngine.RunSingleFrame();
        Require(body.NativeState.Deploying && body.Landed, $"Blady did not start opening on the floor at {body.Origin}.");
        var start = body.Origin;
        var timer = body.NativeState.RemainingWalkTicks;
        for (int i = 0; i < 60 && !body.NativeState.Deployed; i++) BaseEngine.RunSingleFrame();
        Require(body.NativeState.Deployed && body.Origin == start - (0, 10) &&
            body.NativeState.RemainingWalkTicks == timer && body.Hitbox.Width == 42 && body.Hitbox.Height == 44,
            $"Unexpected blade deployment at {body.Origin}, started at {start}.");
        Console.WriteLine("PASS X3/03 event 49, Blady HP 16/13, grounded deployment and extended hitbox");
        return 0;
    }

    internal static int RunEarthCommander(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && engine.CurrentStage == 4,
            "Use X3/04 at checkpoint 0.");
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        // Enter event 18 (1664,1237) through the placement window.
        for (int cx = 1360; cx <= 1600; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 1232), false);
            player.Origin = (1549, 1272);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.EarthCommander>().Single(e => e.Alive && e.PixelOrigin.X == 1664);
        Require(body.Health == 5 && ((IX3WeaponTarget)body).ActiveForTargeting, "Earth Commander is not ready at event 18.");
        var rotor = engine.Entities.OfType<XSharp.Enemies.X3.EarthCommanderRotor>().Single(r => r.Alive && r.Owner.Target == body);
        Require(rotor.Health == 12 && rotor.Visible, "Missing rotor at event 18.");
        return CheckTwoLemonDefeat<XSharp.Enemies.X3.EarthCommanderFragment>(engine, body, [25, 25, 26, 26]);
    }

    private static int CheckTwoLemonDefeat<T>(BaseEngine engine, Enemy body, int[] frames)
        where T : XSharp.Enemies.X3.X3ShatterPiece
    {
        var player = engine.Player;
        var name = body.GetType().Name;
        var fragments = engine.Entities.OfType<T>().Count();
        foreach (int hp in new[] { 2, 0 })
        {
            int before = body.Health.Floor();
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = XSharp.Engine.Players.BusterProfile.X3,
                InitialDirection = Direction.RIGHT, Origin = body.Hitbox.Center
            });
            shot.Spawn();
            for (int tick = 0; tick < 12 && body.Health == before; tick++) BaseEngine.RunSingleFrame();
            Require(body.Health == hp && body.Alive && !body.MarkedToRemove,
                $"Expected {name} at {hp} HP after a lemon, got {body.Health} at {body.Origin}.");
        }
        Require(engine.Entities.OfType<T>().Count() == fragments,
            "Fragments were spawned on the lethal frame.");
        BaseEngine.RunSingleFrame();
        Require(body.Alive && !body.Visible &&
            engine.Entities.OfType<T>().Count() == fragments + frames.Length,
            $"Expected {frames.Length} fragments on the first defeat update.");
        Require(engine.Entities.OfType<T>().Skip(fragments).Select(e => e.CurrentAnimation.CurrentFrame).Order().SequenceEqual(frames),
            $"Unexpected {name} fragment poses.");
        BaseEngine.RunSingleFrame();
        Require(!body.Alive || body.MarkedToRemove, $"{name} did not release after its explosion.");
        Console.WriteLine($"PASS X3/{engine.CurrentStage:D2} {name} HP 5/2/0, {frames.Length} fragments, delayed release");
        return 0;
    }

    internal static int RunDeVoux(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var (x, y, landingY, actorType) = engine.CurrentLevel switch
        {
            2 => (3424, 1596, 1679.25, typeof(XSharp.Enemies.X3.IceDeVoux)),
            7 => (1760, 1344, 1423.25, typeof(XSharp.Enemies.X3.IwanDeVoux)),
            _ => throw new ArgumentException("Use X3 level 02 or 07.")
        };
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        for (int cx = x - 304; cx <= x - 64; cx += 8)
        {
            engine.Camera.SetOrigin((cx, y + 64), false);
            player.Origin = (x - 140, y + 48);
            BaseEngine.RunSingleFrame();
        }
        var body = engine.Entities.OfType<XSharp.Enemies.X3.DeVoux>().Single(e => e.Alive && e.PixelOrigin == new Vector(x, y));
        Require(body.GetType() == actorType && body.State == XSharp.Enemies.X3.DeVouxState.Hanging,
            $"Unexpected event 29 at {body.Origin}, {body.State}.");
        var pieces = engine.Entities.OfType<XSharp.Enemies.X3.DeVouxEffect>()
            .Where(p => p.Alive && p.Visible && (p.Origin.X - x).Abs <= 10).ToArray();
        Require(pieces.Length == 4 && pieces.All(p => p.SpriteSheetName == body.SpriteSheetName) &&
            pieces.Select(p => p.CurrentAnimation.CurrentFrame).Order().SequenceEqual(new[] { 5, 5, 6, 6 }),
            $"Expected four attached pieces on {actorType.Name}, found {pieces.Length}.");

        player.Origin = (x - 48, y + 48);
        bool shook = false, fell = false, landed = false;
        for (int i = 0; i < 100 && body.Alive; i++)
        {
            BaseEngine.RunSingleFrame();
            shook |= body.State == XSharp.Enemies.X3.DeVouxState.Shaking;
            fell |= body.State == XSharp.Enemies.X3.DeVouxState.Falling;
            if (body.State != XSharp.Enemies.X3.DeVouxState.ChoosingDirection) continue;
            landed = true;
            break;
        }
        Require(shook && fell && landed && body.Origin == new Vector(x, landingY),
            $"Expected shake, fall and landing at ({x}, {landingY}), got {body.State} at {body.Origin}.");
        var debris = engine.Entities.OfType<XSharp.Enemies.X3.DeVouxEffect>()
            .Where(p => p.Alive && p.CurrentAnimation.CurrentFrame == 7 && p.PixelOrigin.X == x).ToArray();
        Require(debris.Length == 2 && debris.All(p => p.SpriteSheetName == body.SpriteSheetName),
            $"Expected two impact pieces at {body.Origin}, found {debris.Length}.");
        Console.WriteLine($"PASS {actorType.Name} at ({x},{y}), four ceiling pieces, contact at {body.Origin}, two impact pieces");
        return 0;
    }

    internal static int RunChimera(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.GodMode = player.NoClip = true;
        void Approach()
        {
            for (int x = 3328; x <= 3680; x += 16)
            {
                player.Origin = (x - 16, 1908);
                engine.Camera.SetOrigin((x, 1908), false);
                BaseEngine.RunSingleFrame();
            }
            for (int i = 0; i < 30; i++) BaseEngine.RunSingleFrame();
        }
        Approach();
        var inventory = engine.GameManager.Context;
        var beforeRetreat = inventory.RideArmors;
        var hanger = engine.Entities.OfType<XSharp.Enemies.X3.Hangerter>().Single(s => s.Alive);
        var suspended = engine.Entities.OfType<ChimeraRideArmor>().Single(v => v.Alive);
        for (int x = 3664; x >= 3328; x -= 16)
        {
            player.Origin = (x - 16, 1908);
            engine.Camera.SetOrigin((x, 1908), false);
            BaseEngine.RunSingleFrame();
        }
        Require(!hanger.Alive && !suspended.Alive && inventory.RideArmors == beforeRetreat,
            "Retreating left an occupied hanger slot or granted the suspended armor.");
        Approach();
        var actor = engine.Entities.OfType<XSharp.Enemies.X3.Hangerter>().Single(s => s.Alive);
        var vehicle = engine.Entities.OfType<ChimeraRideArmor>().Single(v => v.Alive);
        inventory.RideArmors = XSharp.Engine.Games.RideArmorModels.Hawk | XSharp.Engine.Games.RideArmorModels.Frog;
        var previous = inventory.RideArmors;
        Require(vehicle.Phase == ChimeraState.Suspended && vehicle.Origin == new Vector(3744, 1908)
            && vehicle.Origin == actor.Origin + (0, 32), $"Unexpected cargo at {vehicle.Origin}.");
        Require(vehicle.CurrentAnimationName == "Chimera" && vehicle.CurrentAnimation.CurrentFrame == 0x12 &&
            vehicle.CurrentAnimation.CurrentFrameBoundingBox.Width == 57 && vehicle.CurrentAnimation.CurrentFrameBoundingBox.Height == 60,
            $"Suspended pose was {vehicle.CurrentAnimationName}/{vehicle.CurrentAnimation.CurrentFrame}.");
        actor.Hurt(actor, 5);
        Require(inventory.RideArmors == previous, "Damage granted Chimera before release.");
        for (int i = 0; i < 4 && vehicle.Phase == ChimeraState.Suspended; i++) BaseEngine.RunSingleFrame();
        Require(vehicle.Phase == ChimeraState.Falling && vehicle.Origin == new Vector(3744, 1908) &&
            inventory.RideArmors == (previous | XSharp.Engine.Games.RideArmorModels.Chimera), "Missing release.");
        for (int i = 0; i < 60 && vehicle.Phase == ChimeraState.Falling; i++) BaseEngine.RunSingleFrame();
        Require(vehicle.Phase == ChimeraState.Opening, "Suspended vehicle did not reach the ground.");
        var floorPosition = vehicle.Origin;
        for (int tick = 1; tick <= 11; tick++)
        {
            var expected = tick < 10 && (tick & 1) == 0 ? new Vector(0, 2) : Vector.NULL_VECTOR;
            var shake = vehicle.CameraShakeOffset;
            Require(shake == expected && vehicle.Origin == floorPosition, $"Landing shake {shake} on tick {tick} at {vehicle.Origin}.");
            BaseEngine.RunSingleFrame();
        }
        for (int i = 0; i < 100 && vehicle.Phase != ChimeraState.Empty; i++) BaseEngine.RunSingleFrame();
        Require(vehicle.Alive && vehicle.Landed && vehicle.Phase == ChimeraState.Empty,
            $"Vehicle {vehicle.Phase} at {vehicle.Origin}, alive={vehicle.Alive}.");
        var landed = vehicle.Origin;
        player.NoClip = false;
        player.Origin = landed + (10, 0);
        for (int i = 0; i < 30; i++) BaseEngine.RunSingleFrame();
        Require(vehicle.Rider == player && vehicle.Phase == ChimeraState.Idle &&
            player.Origin.RoundToFloor() == landed.RoundToFloor(), $"Boarding failed at {player.Origin}, {vehicle.Phase}.");
        void Drive(XSharp.Engine.Keys keys, int frames)
        {
            input(keys);
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
        }
        SpinWheelSmoke.Target target = engine.Entities.Create<SpinWheelSmoke.Target>(new
        {
            Origin = vehicle.Origin + (-69, 4)
        });
        target.Spawn();
        Drive(XSharp.Engine.Keys.NONE, 1);
        Drive(XSharp.Engine.Keys.SHOT, 1);
        Drive(XSharp.Engine.Keys.NONE, 5);
        Require(target.Health == 32 && vehicle.PunchActive, $"Early impact at {target.Origin}.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(target.Health == 16, $"Extended punch missed inclusive boundary at {target.Origin}, HP {target.Health}.");
        target.Origin -= (1, 0);
        Drive(XSharp.Engine.Keys.NONE, 5);
        Require(target.Health == 16 && vehicle.PunchActive, "Punch exceeded its horizontal limit.");
        target.Origin += (1, 0);
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(target.Health == 16 && !vehicle.PunchActive, "Retracting fist still caused damage.");
        target.Kill();
        Drive(XSharp.Engine.Keys.NONE, 16);
        Drive(XSharp.Engine.Keys.LEFT, 6);
        Require(vehicle.Phase == ChimeraState.Walking && vehicle.Origin.X < landed.X &&
            player.Origin.RoundToFloor() == vehicle.Origin.RoundToFloor(), $"Walk failed at {vehicle.Origin}, {vehicle.Phase}.");
        var jumpStart = vehicle.Origin;
        Drive(XSharp.Engine.Keys.JUMP, 9);
        Require(vehicle.Phase == ChimeraState.Jumping && vehicle.Origin == jumpStart &&
            vehicle.Velocity.Y == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-0x553),
            $"Moved before jump pose marker at {vehicle.Origin}, {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.JUMP, 1);
        Require(vehicle.Origin.Y == jumpStart.Y - XSharp.Math.Fixed.FixedSingle.FromSubpixels(0x513) &&
            vehicle.Rider == player, $"Wrong first ascent at {vehicle.Origin}, {vehicle.Velocity}.");
        Drive(XSharp.Engine.Keys.JUMP, 1);
        Drive(XSharp.Engine.Keys.JUMP | XSharp.Engine.Keys.SHOT, 1);
        Drive(XSharp.Engine.Keys.JUMP, 1);
        Require(vehicle.Phase == ChimeraState.AirPunch && vehicle.PunchActive, $"Air strike failed in {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Velocity.Y > 0, "Air strike failed to cut ascent on jump release.");
        Drive(XSharp.Engine.Keys.NONE, 50);
        Require(vehicle.Phase == ChimeraState.Idle && vehicle.Landed, $"Failed to land after air strike at {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.LEFT, 1);
        Drive(XSharp.Engine.Keys.NONE, 11);
        Drive(XSharp.Engine.Keys.LEFT, 1);
        Require(vehicle.Phase == ChimeraState.Dashing, $"Double tap on tick 12 failed in {vehicle.Phase}.");
        Drive(XSharp.Engine.Keys.NONE, 24);
        Drive(XSharp.Engine.Keys.LEFT, 1);
        Drive(XSharp.Engine.Keys.NONE, 12);
        Drive(XSharp.Engine.Keys.LEFT, 1);
        Require(vehicle.Phase == ChimeraState.Walking, "Double tap was accepted on tick 13.");
        Drive(XSharp.Engine.Keys.NONE, 2);
        Drive(XSharp.Engine.Keys.DASH, 2);
        Drive(XSharp.Engine.Keys.DASH | XSharp.Engine.Keys.SHOT, 1);
        var dashOrigin = vehicle.Origin;
        Drive(XSharp.Engine.Keys.DASH, 2);
        Require(vehicle.Phase == ChimeraState.DashPunch && vehicle.PunchActive && vehicle.Origin.X == dashOrigin.X - 8,
            $"Dash strike failed in {vehicle.Phase} at {vehicle.Origin} from {dashOrigin}.");
        Drive(XSharp.Engine.Keys.NONE, 7);
        Require(!vehicle.PunchActive, "Dash punch remained active beyond its third pose.");
        Drive(XSharp.Engine.Keys.NONE, 12);
        Drive(XSharp.Engine.Keys.JUMP, 10);
        Drive(XSharp.Engine.Keys.NONE, 3);
        Drive(XSharp.Engine.Keys.UP | XSharp.Engine.Keys.JUMP, 3);
        Require(vehicle.Rider == null && player.MountedVehicle == null && player.Visible && !player.InputLocked &&
            player.Velocity.Y < 0, $"Exit failed at {player.Origin}, {vehicle.Phase}.");
        input(XSharp.Engine.Keys.NONE);
        player.NoClip = true;
        Drive(XSharp.Engine.Keys.NONE, 65);
        player.Origin = vehicle.Origin + (10, 0);
        player.Velocity = Vector.NULL_VECTOR;
        player.NoClip = false;
        Drive(XSharp.Engine.Keys.NONE, 26);
        Require(vehicle.Rider == player, $"Failed to reboard at {vehicle.Origin} ({vehicle.Phase}).");
        SpinWheelSmoke.Target hazard = engine.Entities.Create<SpinWheelSmoke.Target>(new { Origin = vehicle.Origin + (-5, 0) });
        hazard.Spawn();
        Drive(XSharp.Engine.Keys.NONE, 1);
        hazard.ContactDamage = 1;
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Health == 31 && vehicle.DamageCooldown == 121, $"Unexpected vehicle HP {vehicle.Health}.");
        hazard.ContactDamage = 0;
        hazard.Hurt(vehicle, 31);
        var impact = vehicle.Origin;
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Origin == impact, "Immediate displacement on recoil entry.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Origin.X == impact.X + XSharp.Math.Fixed.FixedSingle.FromSubpixels(192),
            $"Wrong recoil from {impact} to {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.NONE, 118);
        Require(vehicle.Health == 31 && vehicle.DamageCooldown == 1, "Contact immunity ended early.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.DamageCooldown == 0, "Contact immunity persisted.");
        vehicle.Health = 1;
        hazard.Hurt(vehicle, 1);
        Require(engine.Entities.OfType<RideArmorStation>().Single().Disabled,
            "Vehicle failure must disable the station even when the activation column is offscreen.");
        hazard.Kill();
        Drive(XSharp.Engine.Keys.NONE, 493);
        Require(vehicle.Overheating && vehicle.Health == 0 && vehicle.Rider == player, $"Premature ejection at {vehicle.Origin}.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Phase == ChimeraState.Exploding && player.Visible && player.MountedVehicle == null,
            "The failing vehicle did not release its rider.");
        player.NoClip = true;
        Drive(XSharp.Engine.Keys.NONE, 29);
        Require(vehicle.Alive && !vehicle.MarkedToRemove, "Vehicle disappeared before the last explosion.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(vehicle.Alive && !vehicle.MarkedToRemove, "The final explosion must precede retirement.");
        Drive(XSharp.Engine.Keys.NONE, 1);
        Require(!vehicle.Alive || vehicle.MarkedToRemove, "Vehicle survived its retirement update.");
        Approach();
        Require(!vehicle.Alive && !actor.Alive && !engine.Entities.OfType<ChimeraRideArmor>().Any(v => v.Alive || v.Spawning),
            "Acquired vehicle or hanger returned.");
        Console.WriteLine($"PASS Chimera released at (3744,1908), landed at {landed}, boarded, punched on ground/in air/dash, tested dash edges, recoil, ejection, destruction and reentry");
        return 0;
    }

    internal static int RunRideArmorModule(BaseEngine engine, Action<Action?> beforePresent)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var module = engine.Entities.OfType<XSharp.Engine.Entities.Items.RideArmorModule>().Single();
        var start = module.Origin;
        var player = engine.Player;
        player.GodMode = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.NoClip = true;
        void Approach(int from, int to)
        {
            for (int offset = from; offset <= to; offset += 16)
            {
                player.Origin = start + (offset - 16, 0);
                engine.Camera.SetOrigin(start + (offset, 0), false);
                BaseEngine.RunSingleFrame();
            }
        }
        Approach(-416, -64);
        for (int i = 0; i < 60; i++) BaseEngine.RunSingleFrame();
        Require(module.Alive && module.Landed && !module.Collected, $"Module missing at {start}, now {module.Origin}, active={module.Alive}.");
        Require(module.CurrentAnimationName == "StationSelector" &&
            module.CurrentAnimation.CurrentFrame / 4 == (module.Model switch
            {
                XSharp.Engine.Entities.Items.RideArmorModuleType.Kangaroo => 1,
                XSharp.Engine.Entities.Items.RideArmorModuleType.Hawk => 2,
                _ => 3
            }), $"Unexpected cartridge graphics for {module.Model}.");
        // Hash the opaque 14 x 13 center of all four source images in
        // assembly order. The surrounding pixels depend on the level.
        const int bytesPerFrame = 14 * 13 * 3;
        byte[] rgb = new byte[4 * bytesPerFrame];
        int seen = 0;
        for (int tick = 0; tick < 12; tick++)
        {
            CheckPresentedFrame(beforePresent, () => BaseEngine.RunSingleFrame(), () =>
            {
                int index = module.CurrentAnimation.CurrentFrame & 3;
                if ((seen & (1 << index)) != 0) return;
                using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                using var stream = SharpDX.Direct3D9.Surface.ToStream(surface, SharpDX.Direct3D9.ImageFileFormat.Png);
                using var image = new System.Drawing.Bitmap(stream);
                var position = module.PixelOrigin - engine.Camera.LeftTop.RoundToFloor();
                int offset = index * bytesPerFrame;
                for (int y = position.Y.Floor() - 6; y <= position.Y.Floor() + 6; y++)
                for (int x = position.X.Floor() - 7; x <= position.X.Floor() + 6; x++)
                {
                    var color = image.GetPixel((2 * x + 1) * image.Width / 512, (2 * y + 1) * image.Height / 448);
                    rgb[offset++] = color.R;
                    rgb[offset++] = color.G;
                    rgb[offset++] = color.B;
                }
                seen |= 1 << index;
            });
        }
        string expected = module.Model switch
        {
            XSharp.Engine.Entities.Items.RideArmorModuleType.Kangaroo => "ddd3eaaef1a552bc0fc22b128d4b359a915cca59e119c4bc590f2eba34f91a34",
            XSharp.Engine.Entities.Items.RideArmorModuleType.Hawk => "cd413159e84f91c08088eca0ce6506c8e659d76341db8a0a2c5e6a63a3f00a0b",
            _ => "7a9f3aecc459046578cd1f5db51b2b4acd91f39adbd8837c7e31e752385b2e02"
        };
        string actual = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(rgb));
        Require(seen == 15 && actual == expected, $"{module.Model} module poses {seen:X}, RGB hash {actual}.");
        var landed = module.Origin;
        var inventory = engine.GameManager.Context;
        var previous = inventory.RideArmors;
        player.NoClip = false;
        player.Origin = landed;
        for (int i = 0; i < 4 && !module.Collected; i++) BaseEngine.RunSingleFrame();
        Require(module.Collected && engine.Freezing && inventory.RideArmors ==
            (previous | (XSharp.Engine.Games.RideArmorModels)module.Model), "Pickup failed.");
        for (int i = 0; i < 16; i++) BaseEngine.RunSingleFrame();
        Require(engine.Freezing, "Pickup released early.");
        BaseEngine.RunSingleFrame();
        Require(!engine.Freezing, "Pickup failed to release.");
        player.NoClip = true;
        Approach(-416, -64);
        Require(!module.Alive && !module.Spawning && !module.CanSpawnFromProximity(), "Collected module returned.");
        Console.WriteLine($"PASS {module.Model} at {start}, settled at {landed}, pickup, hold and reentry");
        return 0;
    }

    internal static int RunTerrainBlocks(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var blocks = engine.Entities.OfType<Breakable>().ToArray();
        Require(blocks.Length == 8, "Duplicate or missing terrain group.");
        var block = blocks.Single(b => b.TargetName == "terrain_8");
        Require(block.TryResolveWeaponDamage(new("ride_armor", "punch"), 1, out var fist) && fist == 16 &&
            block.TryResolveWeaponDamage(new("ride_armor", "drill"), 1, out var drill) && drill == 48 &&
            !block.TryResolveWeaponDamage(new("ride_armor", "hawk"), 1, out _) &&
            !block.TryResolveWeaponDamage(new("ride_armor", "frog"), 1, out _) &&
            block.RejectedWeapons == RejectedWeaponBehavior.Reflect, "Wrong Ride Armor policy for drill rocks.");
        engine.Player.GodMode = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.Player.NoClip = true;
        void Move(int left, int y, int frames)
        {
            engine.Player.Origin = (left + 128, y);
            engine.Camera.SetOrigin((left + 128, y), false);
            for (int i = 0; i < frames; i++)
            {
                BaseEngine.RunSingleFrame();
                Require(engine.Camera.Left == left, $"Expected camera left {left}, got {engine.Camera.Left}.");
            }
        }
        Move(1151, 896, 2);
        Require(blocks.All(b => !b.Alive && !b.Spawning), "Terrain active before its entrance.");
        Move(1152, 896, 1);
        var order = new List<string>();
        for (int i = 0; i < 14; i++)
        {
            BaseEngine.RunSingleFrame();
            var added = blocks.Where(b => b.Alive && !order.Contains(b.TargetName)).ToArray();
            Require(added.Length <= 1, "Terrain group spawned in a single burst.");
            if (added.Length == 1) order.Add(added[0].TargetName);
        }
        Require(order.SequenceEqual(Enumerable.Range(8, 8).Reverse().Select(i => $"terrain_{i}")),
            $"Unexpected terrain order: {string.Join(",", order)} at {engine.Camera.Left}.");
        Move(1728, 640, 4);
        Require(engine.Entities.OfType<CameraGroup>().Count(e => e.Alive) == 1, "Duplicate camera group.");
        Move(1496, 728, 2);
        Require(block.Alive && block.Health == 10 && block.TryResolveWeaponDamage(new("tornado_fang", "normal"), 1, out var normal)
            && normal == 2 && block.TryResolveWeaponDamage(new("tornado_fang", "charged"), 1, out var charged)
            && charged == 4 && !block.TryResolveWeaponDamage(new("buster", "charged"), 8, out _), "Wrong terrain resistance.");
        var layout = engine.World.ForegroundLayout;
        var point = block.Origin + (-24, 8);
        var before = layout.GetMapFrom(point);
        var after = engine.ResolveLevelMap("ForegroundTilemap", 27);
        Require(before != after, "Missing intact terrain.");
        var shake = engine.Entities.OfType<ScreenShake>().Single(e => e.TargetName == "terrain_shake");
        int breaks = 0, restorations = 0, effects = 0;
        block.BreakEffects += _ => effects++;
        block.Broken += _ => breaks++;
        block.RestoredBroken += _ => restorations++;
        block.BreakInput();
        engine.EntityOutputs.Drain();
        for (int frame = 1; frame <= 4; frame++)
        {
            BaseEngine.RunSingleFrame();
            Require(layout.GetMapFrom(point) == (frame < 4 ? before : after), $"Terrain patch mismatch at frame {frame}.");
            Require(shake.CameraShakeOffset == new Vector(0, frame % 2 == 0 ? 1 : 0),
                $"Wrong terrain shake on update {frame}: {shake.CameraShakeOffset}.");
            if (engine.UseOriginalObjectSlots)
                Require(block.SlotUpdates == 4 - frame, $"Terrain slot released at the wrong time at frame {frame}.");
        }
        for (int frame = 5; frame <= 32; frame++)
        {
            BaseEngine.RunSingleFrame();
            Require(shake.CameraShakeOffset == new Vector(0, frame < 30 && frame % 2 == 0 ? 1 : 0),
                $"Wrong terrain shake on update {frame}: {shake.CameraShakeOffset}.");
        }
        Move(1983, 640, 4);
        Require(blocks.Count(b => b.Alive) == 7, "Terrain retired before the exclusive right limit.");
        Require(breaks == 1 && restorations == 0, "A fresh break also ran restoration.");
        Move(1984, 640, 4);
        layout.SetMapLocal(point, before);
        Require(layout.GetMapFrom(point) == before, "Could not reset the test cell before re-entry.");
        Require(!blocks.Any(b => b.Alive || b.Spawning), "Terrain remained outside its camera range.");
        Move(1151, 896, 2);
        Move(1152, 896, 14);
        Require(blocks.Count(b => b.Alive) == 7 && !block.Alive && layout.GetMapFrom(point) == after,
            "Re-entry restored broken terrain or lost intact receivers.");
        Require(breaks == 1 && restorations == 1 && effects == 1, "Re-entry replayed break effects or missed restoration.");
        if (engine.UseOriginalObjectSlots)
            Require(block.SlotUpdates > 0, "Re-entry did not retain the noncolliding terrain slot.");
        Move(1151, 896, 4);
        Require(!blocks.Any(b => b.Alive || b.Spawning || b.SlotUpdates != 0),
            "Terrain remained below its inclusive left limit.");
        Move(1728, 640, 14);
        Require(blocks.Count(b => b.Alive) == 7 && !block.Alive, "Second entrance did not rearm intact terrain.");
        Require(breaks == 1 && restorations == 2, "Second entrance lost the shared destruction flag.");
        Console.WriteLine("PASS X3/02 terrain group, resistance, delayed replacement and immediate re-entry restoration");
        return 0;
    }

    private static void RequireCameraLimits(X3CameraBoundsController controller, ReadOnlySpan<byte> ram, int frame)
    {
        var effective = XSharp.Engine.Parity.X2SceneMemory.DecodeCameraLimits(ram);
        var requested = XSharp.Engine.Parity.X2SceneMemory.DecodeRequestedCameraLimits(ram);
        Require(controller.EffectiveBounds == effective && controller.RequestedBounds == requested,
            $"Camera bounds at {frame}: {controller.EffectiveBounds}/{controller.RequestedBounds}, expected {effective}/{requested}.");
    }

    // Check the gun table against the captured player, independently of replay timing.
    private static void CheckCatfishRecovery(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        var pool = SnesObjectPoolController.X3StageObjects(engine).Pool;
        var items = engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>()
            .Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove).ToList();
        for (int slot = 0x1518; slot < 0x1818; slot += 48)
        {
            var data = ram.Slice(slot, 48);
            if (data[0] == 0)
            {
                int index = (slot - 0x1518) / 48;
                Require(pool.IsVacant(index), $"Recovery slot {slot:X} still occupied at {sample}.");
                var record = pool.VacantRecord(index);
                Require(record[4] == data[4] && record[7] == data[7] &&
                    record.Slice(26, 4).SequenceEqual(data.Slice(26, 4)),
                    $"Recovery slot {slot:X} lost residual movement at {sample}.");
                continue;
            }
            Require(data[10] == 2 && data[11] == 0x80, $"Unexpected item in {slot:X} at {sample}.");
            var origin = new Vector(Coordinate(data[4..]), Coordinate(data[7..]));
            var item = items.SingleOrDefault(e => e.Origin == origin && e is XSharp.Engine.Entities.Items.BigHealthRecover)
                ?? throw new InvalidDataException($"Missing large recovery at {origin} on sample {sample}.");
            items.Remove(item);
            Require(pool.TryGetOwnedSlot(item.Index, out var owner) &&
                owner.Address == slot, $"Wrong recovery slot at {sample}, expected {slot:X}.");
            Require(item.Spawning == (data[1] == 0), $"Unexpected recovery spawn phase at {sample}.");
            if (item.Spawning) continue;

            var velocity = new Vector(FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(data[26..])),
                FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(data[28..])));
            bool idle = data[2] == 4 && data[3] != 0;
            int script = BinaryPrimitives.ReadUInt16LittleEndian(data[20..]);
            int frame = idle ? (9 + 2 * ((script - 0x9AB1) / 3) - data[19]) % 8 : 0;
            ReadOnlySpan<byte> images = [3, 4, 4, 5, 5, 4, 4, 3];
            Require(item.Velocity == velocity && item.Visible == ((data[14] & 0x80) != 0) &&
                item.CurrentAnimationIndex == (idle ? 1 : 0) && item.CurrentAnimation?.CurrentFrame == frame &&
                (data[23] & 127) == (idle ? images[frame] : 2),
                $"Recovery {slot:X} at {sample} has velocity {item.Velocity}, visible {item.Visible}, pose {item.CurrentAnimationIndex}/{item.CurrentAnimation?.CurrentFrame}, expected {velocity}, {(data[14] & 0x80) != 0}, {idle}/{frame}.");
        }
        Require(items.Count == 0, $"Unexpected active recovery at {sample}.");

        static FixedSingle Coordinate(ReadOnlySpan<byte> field) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(field[1..]), field[0]);
    }

    private static int CatfishDustFrame(byte image) => (image & 127) switch
    {
        3 => 0, 4 => 4, 5 => 9, 6 => 14, 7 => 17, 31 => 20, _ => -1
    };

    internal static void CheckCatfishDashDust(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        // Other users of this shared pool are only partially mapped. Match
        // each particle by its integer launch position and integrated speed.
        var particles = engine.Entities.OfType<X3DashDust>()
            .Where(e => e.Alive && !e.MarkedToRemove).ToList();
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var data = ram.Slice(slot, 32);
            if (data[0] == 0 || data[10] != 0x31 || data[11] != 0) continue;
            int speed = BinaryPrimitives.ReadInt16LittleEndian(data[28..]);
            Require(speed is >= 0 and <= 384 && speed % 16 == 0,
                $"Dash dust speed {speed} at {sample} in {slot:X4}.");
            int age = speed / 16;
            var rise = FixedSingle.FromSubpixels(8 * age * (age + 1));
            int x = BinaryPrimitives.ReadUInt16LittleEndian(data[5..]);
            int y = (FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(data[8..]), data[7]) + rise).Floor();
            var particle = particles.SingleOrDefault(e => e.Origin.X.Floor() == x && (e.Origin.Y + rise).Floor() == y &&
                e.Velocity == new Vector(0, FixedSingle.FromSubpixels(-speed)))
                ?? throw new InvalidDataException($"Missing dash dust at {sample}, launch {x},{y}, speed {speed}.");
            particles.Remove(particle);
            int frame = CatfishDustFrame(data[23]);
            Require(particle.Visible == ((data[14] & 0x80) != 0) && particle.CurrentAnimation?.CurrentFrame == frame &&
                particle.Direction == ((data[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT),
                $"Dash dust at {sample} has visible={particle.Visible}, pose {particle.CurrentAnimation?.CurrentFrame}, direction {particle.Direction}.");
        }
        Require(particles.Count == 0, $"Unexpected active dash dust at {sample}.");
    }

    internal static void CheckCatfishGroundSpark(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        var spark = engine.Entities.OfType<X3GroundDashSpark>().SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var data = ram.Slice(slot, 32);
            if (data[0] == 0 || data[10] != 0x0B || data[11] != 1) continue;
            if (spark == null) throw new InvalidDataException($"Missing ground dash spark at {sample} in {slot:X4}.");
            int x = BinaryPrimitives.ReadUInt16LittleEndian(data[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(data[8..]);
            int image = data[23] & 127;
            int age = (image == 5 ? 4 : (image - 3) * 2) - data[19];
            Require(spark.PixelOrigin == new Vector(x, y) && spark.Direction == ((data[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT) &&
                spark.Visible == ((data[14] & 128) != 0) && spark.Image == image && spark.Remaining == data[19] &&
                spark.Cursor == BinaryPrimitives.ReadUInt16LittleEndian(data[20..]) &&
                spark.CurrentAnimation?.CurrentFrame == (age == 0 ? 0 : age - 1),
                $"Ground dash spark at {sample} in {slot:X4} has origin={spark.PixelOrigin}, facing={spark.Direction}, " +
                $"visible={spark.Visible}, cursor={spark.Cursor:X4}/{spark.Remaining}, frame={spark.CurrentAnimation?.CurrentFrame}.");
            spark = null;
        }
        Require(spark == null, $"Unexpected active ground dash spark at {sample}.");
    }

    internal static void CheckCatfishWallKickFlash(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        // Emission overwrites integer words only. Earlier users of the same
        // slot may still differ between the managed and captured effect pools.
        var flashes = engine.Entities.OfType<X3WallKickFlash>()
            .Where(e => e.Alive && !e.MarkedToRemove).ToList();
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var data = ram.Slice(slot, 32);
            if (data[0] == 0 || data[10] != 0x10 || data[11] != 0 || data[22] != 0x17) continue;
            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(data[20..]);
            if (cursor is not (0xAA1B or 0xAA1E)) continue;
            int x = BinaryPrimitives.ReadUInt16LittleEndian(data[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(data[8..]);
            var flash = flashes.SingleOrDefault(e => e.Origin.X.Floor() == x && e.Origin.Y.Floor() == y)
                ?? throw new InvalidDataException($"Missing wall kick flash at {sample}, slot {slot:X4}, origin {x},{y}.");
            flashes.Remove(flash);
            Require(flash.Visible == ((data[14] & 128) != 0) && flash.Cursor == cursor &&
                flash.Remaining == data[19] && flash.CurrentAnimation?.CurrentFrame == (data[23] & 127) &&
                flash.Direction == ((data[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT),
                $"Wall kick flash at {sample} has visible={flash.Visible}, cursor={flash.Cursor:X4}/{flash.Remaining}, " +
                $"image={flash.CurrentAnimation?.CurrentFrame}, direction={flash.Direction}.");
        }
        Require(flashes.Count == 0, $"Unexpected active wall kick flash at {sample}.");
    }

    internal static void CheckCatfishMovementDust(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        // Group $17 uses the same images for stationary player dust and
        // rising projectile exhaust. The latter moves on the birth visit.
        var particles = engine.Entities.OfType<SpriteEffect>()
            .Where(e => e.Alive && !e.MarkedToRemove && (e is X3WallSlideDust or XSharp.Enemies.X3.X3MovementTrail))
            .ToList();
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var data = ram.Slice(slot, 32);
            if (data[0] == 0 || data[10] != 0x10 || data[22] != 0x17) continue;
            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(data[20..]);
            if (cursor is < 0xA98E or > 0xA9A0) continue;
            int age = (cursor switch
            {
                0xA98E => 6, 0xA991 => 11, 0xA994 => 16, 0xA997 => 19,
                0xA99A => 22, 0xA99D => 24, 0xA9A0 => 26, _ => -1
            }) - data[19];
            bool rising = data[2] == 0x10;
            int speed = rising ? BinaryPrimitives.ReadInt16LittleEndian(data[28..]) : 0;
            Require(age is >= 0 and <= 24 && (rising ? speed == 80 : data[2] == 0),
                $"Movement dust at {sample} in {slot:X4} has age {age} and speed {speed}.");
            var rise = FixedSingle.FromSubpixels(speed * age);
            int x = BinaryPrimitives.ReadUInt16LittleEndian(data[5..]);
            int y = (FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(data[8..]), data[7]) + rise).Floor();
            var dust = particles.SingleOrDefault(e => e.Origin.X.Floor() == x && (e.Origin.Y + rise).Floor() == y &&
                e.Velocity == new Vector(0, FixedSingle.FromSubpixels(-speed)))
                ?? throw new InvalidDataException($"Missing movement dust at {sample}, launch {x},{y}, speed {speed}, age {age}.");
            particles.Remove(dust);
            int frame = CatfishDustFrame(data[23]);
            Require(dust.Visible == ((data[14] & 128) != 0) && dust.CurrentAnimation?.CurrentFrame == frame &&
                (rising || dust.Direction == ((data[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT)),
                $"Movement dust at {sample} in {slot:X4} has visible={dust.Visible}, image={dust.CurrentAnimation?.CurrentFrame}.");
        }
        Require(particles.Count == 0, $"Unexpected active movement dust at {sample}.");
    }

    internal static void CheckCatfishLifts(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        var lifts = engine.Entities.OfType<VerticalLift>()
            .Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove).ToList();
        for (int slot = 0xD18; slot < 0x10D8; slot += 64)
        {
            var data = ram.Slice(slot, 64);
            if (data[0] == 0 || data[10] != 0x26) continue;
            var origin = new Vector(Coordinate(data[4..]), Coordinate(data[7..]));
            var lift = lifts.SingleOrDefault(e => e.Origin == origin)
                ?? throw new InvalidDataException($"Missing lift at {origin} on sample {sample}.");
            lifts.Remove(lift);
            if (engine.UseOriginalObjectSlots)
                Require(engine.Entities.OfType<SnesObjectPoolController>().Any(e =>
                    e.StartAddress == 0xD18 && e.Pool.TryGetOwnedSlot(lift.Index, out var owner) && owner.Address == slot),
                    $"Wrong lift slot at {sample}, expected {slot:X4}.");
            Require(lift.Spawning == (data[1] == 0) && lift.Visible == ((data[14] & 0x80) != 0),
                $"Lift at {sample} is spawning={lift.Spawning}, visible={lift.Visible}, expected routine {data[1]:X2}, draw {data[14]:X2}.");
            if (lift.Spawning) continue;
            Require(lift.CurrentAnimation?.CurrentFrame == (data[23] & 127) &&
                lift.InTransit == (data[1] == 2 && data[2] is 0 or 2) && lift.Delay == data[0x36],
                $"Lift at {sample} has pose {lift.CurrentAnimation?.CurrentFrame}, moving={lift.InTransit}, delay={lift.Delay}.");
        }
        Require(lifts.Count == 0, $"Unexpected active lift at {sample}.");

        static FixedSingle Coordinate(ReadOnlySpan<byte> field) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(field[1..]), field[0]);
    }

    private static void CheckCatfishSensors(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        var sensors = engine.Entities.OfType<XSharp.Enemies.X3.Trapper>()
            .Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove).ToList();
        for (int slot = 0xD18; slot < 0x10D8; slot += 64)
        {
            var data = ram[slot..];
            if (data[0] == 0 || data[10] != 0x3D) continue;
            var origin = new Vector(BinaryPrimitives.ReadUInt16LittleEndian(data[5..]),
                BinaryPrimitives.ReadUInt16LittleEndian(data[8..]));
            var sensor = sensors.SingleOrDefault(e => e.Origin == origin)
                ?? throw new InvalidDataException($"Missing Trapper at {origin} on sample {sample}.");
            sensors.Remove(sensor);
            if (data[1] == 0)
            {
                Require(sensor.Spawning, $"Trapper initialized early at {sample}.");
                continue;
            }
            Require(sensor.Visible == ((data[14] & 0x80) != 0) && sensor.Health == (data[39] & 127) &&
                sensor.Velocity == Vector.NULL_VECTOR && sensor.AnimationTicks == data[19] && sensor.AnimationAddress == BinaryPrimitives.ReadUInt16LittleEndian(data[20..]) &&
                sensor.ScanAngle == data[53] && sensor.CurrentAnimation?.CurrentFrame == (data[23] & 127),
                $"Trapper at {sample} has angle {sensor.ScanAngle}, image {sensor.CurrentAnimation?.CurrentFrame}, expected {data[53]}/{data[23] & 127}.");
            if (data[1] == 4)
                Require(sensor.Retiring && !sensor.Visible && !sensor.CheckTouchingEntities, $"Trapper still active at {sample}.");
            else
                Require(!sensor.Retiring && sensor.ActionCode == data[2] && sensor.ScanTicks == data[52] &&
                    (!sensor.AlarmTriggered || sensor.AlarmSteps == data[54]),
                    $"Trapper at {sample} has action {sensor.ActionCode}, timer {sensor.ScanTicks} and {sensor.AlarmSteps} segments.");
        }
        Require(sensors.Count == 0, $"Unexpected Trapper at {sample}.");

        // $1818 is shared with effects not simulated here. Compare these
        // companions by kind and integer position, including invisible ones.
        var lights = engine.Entities.OfType<XSharp.Enemies.X3.TrapperLight>()
            .Where(e => e.Alive && !e.MarkedToRemove).ToList();
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var data = ram[slot..];
            if (data[0] == 0 || data[10] != 0x2D) continue;
            int x = BinaryPrimitives.ReadUInt16LittleEndian(data[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(data[8..]);
            int kind = data[3];
            var light = lights.SingleOrDefault(e => 2 * (int)e.Part == kind &&
                e.Origin.X.Floor() == x && e.Origin.Y.Floor() == y)
                ?? throw new InvalidDataException($"Missing Trapper light {kind} at {x},{y} on sample {sample}.");
            lights.Remove(light);
            Require(light.Visible == ((data[14] & 0x80) != 0 && data[18] != 12) &&
                light.Retiring == (data[1] == 4) && light.Lifetime == data[26] &&
                light.AnimationTicks == data[19] && light.AnimationAddress == BinaryPrimitives.ReadUInt16LittleEndian(data[20..]) &&
                light.CurrentAnimation?.CurrentFrame == (data[23] & 127),
                $"Trapper light {kind} differs at {sample}: {light.Lifetime}/{light.AnimationTicks}/{light.AnimationAddress:X4}/{light.CurrentAnimation?.CurrentFrame}.");
        }
        Require(lights.Count == 0, $"Unexpected Trapper light at {sample}.");
    }

    internal static void CheckCatfishNeonEnemies(BaseEngine engine, ReadOnlySpan<byte> ram, int sample)
    {
        // An unwanted Head Gunner shot also changes the fractions inherited
        // by the next left spark. Check the empty interval and both releases.
        CheckCatfishProjectiles(engine, ram, sample, checkSparkClock: true);

        var bodies = engine.Entities.OfType<XSharp.Enemies.X3.Crablaster>()
            .Where(c => (c.Alive || c.Spawning) && !c.MarkedToRemove).ToList();
        var pool = engine.Entities.OfType<SnesObjectPoolController>().SingleOrDefault(p => p.StartAddress == 0x0D18)?.Pool;
        for (int slot = 0x0D18; slot < 0x10D8; slot += 64)
        {
            var data = ram[slot..];
            if (data[0] == 0 || data[10] != 0x11) continue;
            var body = bodies.SingleOrDefault(c => pool != null && pool.TryGetOwnedSlot(c.Index, out var owned) && owned.Address == slot)
                ?? throw new InvalidDataException($"Missing Crablaster at {sample} in slot {slot:X4}.");
            bodies.Remove(body);
            var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(data[5..]), data[4]),
                FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(data[8..]), data[7]));
            Require(body.Origin == origin && body.Spawning == (data[1] == 0) && body.CeilingMounted == ((data[11] & 128) != 0),
                $"Crablaster at {sample} in slot {slot:X4} has origin {body.Origin} and pending={body.Spawning}.");
            if (body.Spawning) continue;
            var target = (IX3WeaponTarget)body;
            Require(body.Health == (data[39] & 127) && body.AttackTicks == data[0x37] &&
                target.Submitted == ((data[14] & 128) != 0) &&
                (data[1] == 4 ? !target.ActiveForTargeting : body.ActionCode == data[2]) &&
                body.AnimationTicks == data[19] && body.CurrentAnimation?.CurrentFrame == (data[23] & 127),
                $"Crablaster at {sample} has HP={body.Health}, action={body.ActionCode}, timer={body.AttackTicks}, " +
                $"pose={body.CurrentAnimation?.CurrentFrame}/{body.AnimationTicks}, submitted={target.Submitted}.");
        }
        Require(bodies.Count == 0, $"Unexpected Crablaster at {sample}.");
    }

    private static void CheckCatfishProjectiles(BaseEngine engine, ReadOnlySpan<byte> ram, int sample, bool checkSparkClock = false)
    {
        var rounds = engine.Entities.OfType<Sprite>()
            .Where(e => e is XSharp.Enemies.X3.CrablasterShot or XSharp.Enemies.X3.HeadGunnerShot)
            .Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove).ToList();
        for (int slot = 0x1318; slot < 0x1518; slot += 64)
        {
            if (ram[slot] == 0) continue;

            var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
            var shot = rounds.SingleOrDefault(e => pool.TryGetOwnedSlot(e.Index, out var record) && record.Address == slot)
                ?? throw new InvalidDataException($"Missing enemy projectile at {sample} in slot {slot:X4}.");
            rounds.Remove(shot);
            var data = ram[slot..];
            bool pending = data[1] == 0;
            Require(data[10] == (shot is XSharp.Enemies.X3.CrablasterShot ? 9 : 11) &&
                pending == shot.Spawning && shot.Origin == new Vector(Position(data[4..]), Position(data[7..])),
                $"Projectile at {sample} in slot {slot:X4} has wrong type, spawn phase or origin ({shot.Origin}).");
            if (pending) continue;

            var velocity = new Vector(FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(data[26..])),
                FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(data[28..])));
            Require(shot.Velocity == velocity && shot.CurrentAnimation?.CurrentFrame == (data[23] & 127),
                $"Projectile at {sample} in slot {slot:X4} has velocity {shot.Velocity} and image {shot.CurrentAnimation?.CurrentFrame}.");
            if (checkSparkClock && shot is XSharp.Enemies.X3.CrablasterShot spark)
                Require(spark.AnimationTicks == data[19] && spark.Visible == ((data[14] & 128) != 0),
                    $"Spark at {sample} in slot {slot:X4} has timer={spark.AnimationTicks}, visible={spark.Visible}.");
            if (data[1] == 4)
                Require(!shot.Visible && !shot.CheckTouchingEntities, $"Projectile still active at {sample} in slot {slot:X4}.");
        }
        Require(rounds.Count == 0, $"Unexpected enemy projectiles at {sample}.");

        static FixedSingle Position(ReadOnlySpan<byte> field) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(field[1..]), field[0]);
    }

    private static void CheckCatfishDrillLaunches(byte[] scene)
    {
        const int stride = 8192;
        var launches = new List<int>();
        for (int i = 1; i < scene.Length / stride; i++)
        {
            var ram = scene.AsSpan(i * stride, stride);
            var previous = scene.AsSpan((i - 1) * stride, stride);
            for (int slot = 0x10D8; slot < 0x1318; slot += 64)
            {
                if (previous[slot] != 0 || ram[slot] == 0 || ram[slot + 10] != 0x0E) continue;
                launches.Add(i);
                var position = new Vector(Word(ram, 0x9DD), Word(ram, 0x9E0));
                var actual = new Vector(Word(ram, slot + 5), Word(ram, slot + 8));
                Require(XSharp.Engine.Players.X3BusterControl.TryGunOrigin(position, ram[0x9EF],
                    (ram[0x9E9] & 64) != 0, out var gun) && gun == actual, $"Captured drill pose at {i}.");
                Require(ram[slot + 4] == previous[slot + 4] && ram[slot + 7] == previous[slot + 7],
                    $"Captured drill slot fractions at {i}.");
            }
        }
        Require(launches.SequenceEqual(new[] { 553, 634, 1014, 1095 }), "Unexpected Catfish drill launches.");

        static int Word(ReadOnlySpan<byte> ram, int address) =>
            System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]);
    }

    internal static int RunCatfishOpening(BaseEngine engine, string folder, bool compareControllers)
    {
        for (int i = 0; i < 1200; i++)
        {
            BaseEngine.RunSingleFrame();
            if (engine.Player is { Alive: true, Dying: false, State: PlayerState.STAND }) break;
        }
        var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        var scene = File.ReadAllBytes(Path.Combine(folder, "scene-memory.bin"));
        Require(scene.AsSpan(0, 8192).SequenceEqual(movie.BizHawk!.LowRam.Span), "The captured start differs from the movie.");
        CheckCatfishDrillLaunches(scene);
        if (compareControllers)
        {
            string source = Path.Combine(folder, "source.bk2");
            string clock = Path.Combine(folder, "scene-memory.bin");
            engine.Console.Enqueue($"playdemo \"{source}\" partial --clock \"{clock}\"");
            engine.Console.AdvanceFrame();
        }
        else
            engine.Demo.StartPartialPlayback(movie);
        Require(engine.Demo.CapturedHolds == (compareControllers ? 7 : 0), "Incorrect number of post-READY holds.");
        int word(int i, int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(8192 * i + address));
        var programs = engine.Entities.OfType<PaletteAnimation>().Where(p => p.Alive).ToDictionary(p => p.Program);
        var chargeProperty = typeof(Player).GetProperty("NativeBusterChargeState",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        var bounds = engine.Entities.OfType<X3CameraBoundsController>().Single();
        Require(!compareControllers || engine.UseOriginalObjectSlots,
            "Catfish controller comparison requires --original-object-slots for retained positions.");
        int last = compareControllers ? movie.FrameCount : 537;
        Require(scene.Length >= (last + 1) * 8192 && movie.FrameCount >= last, "Incomplete Catfish reference.");
        for (int i = 0; i <= last; i++)
        {
            long before = engine.FrameCounter;
            if (i != 0) BaseEngine.RunSingleFrame();
            Require(engine.Player.X3TaskCounter == scene[i * 8192 + 0x9CB] &&
                engine.Player.X3LogicCounter == scene[i * 8192 + 0x9CC],
                $"Catfish clocks at {i} are {engine.Player.X3TaskCounter:X2}/{engine.Player.X3LogicCounter:X2}, " +
                $"expected {scene[i * 8192 + 0x9CB]:X2}/{scene[i * 8192 + 0x9CC]:X2}.");
            // Initial teleport setup consumes two dispatches before the first world frame.
            if (compareControllers && i >= 242)
            {
                bool held = scene[i * 8192 + 0x9CB] == scene[(i - 1) * 8192 + 0x9CB];
                Require(engine.Demo.TaskHeld == held && engine.FrameCounter == before + (held ? 0 : 1),
                    $"Catfish task clock differs at {i}.");
            }
            Require(engine.Demo.Position == i, $"Input count mismatch at {i}.");
            var ram = scene.AsSpan(i * 8192, 8192);
            string? expectedWeapon = ram[0xA0B] switch
            {
                0 => null,
                14 => BaseEngine.FrostShieldWeaponId,
                16 => BaseEngine.TornadoFangWeaponId,
                _ => throw new InvalidDataException($"Unexpected selected weapon at {i}.")
            };
            Require(engine.SelectedSpecialWeapon?.Id == expectedWeapon, $"Selected weapon at {i}: expected {expectedWeapon ?? "buster"}.");
            Require(engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId) == (word(i, 0x1FC7) & 0x3FFF) &&
                engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId) == (word(i, 0x1FC9) & 0x3FFF), $"Catfish weapon energy at {i}: {engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId)}/{engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId)}.");
            // Event 18 occupies more than one slot during the climb. A
            // reservation with routine 00 starts its controller next update.
            if (i >= 519)
            {
                var guns = engine.Entities.OfType<XSharp.Enemies.X3.HeadGunner>()
                    .Where(e => e.Alive && !e.MarkedToRemove).ToArray();
                int expectedGuns = 0;
                for (int slot = 0xD18; slot < 0x10D8; slot += 64)
                {
                    if (ram[slot] == 0 || ram[slot + 10] != 0x18 || ram[slot + 1] == 0) continue;
                    expectedGuns++;
                    var origin = new Vector(word(i, slot + 5), word(i, slot + 8));
                    var actor = guns.SingleOrDefault(e => e.Origin == origin);
                    Require(actor != null, $"Missing Head Gunner at {origin} on {i}.");
                    if (ram[slot + 1] == 4)
                    {
                        Require(!actor!.Visible && !actor.CheckTouchingEntities, $"Gunner still active while retiring at {i}.");
                        continue;
                    }
                    Require(actor!.AttackTicks == ram[slot + 0x35] && actor.Health == (ram[slot + 0x27] & 127) &&
                        actor.ContactDamage == ram[slot + 0x26] && actor.DrillTicks == ram[slot + 0x30] &&
                        actor.ActionCode == ram[slot + 2] && actor.RemainingRounds == ram[slot + 0x37] &&
                        actor.AnimationFrame == (ram[slot + 0x17] & 127),
                        $"Head Gunner at {i}: {origin} attack {actor.AttackTicks} hp {actor.Health} image {actor.AnimationFrame}/{ram[slot + 0x17] & 127}.");
                }
                Require(guns.Length == expectedGuns, $"Head Gunner count at {i} is {guns.Length}, expected {expectedGuns}.");
            }
            if (i is >= 538 and <= 603)
            {
                var platform = engine.Entities.OfType<VerticalLift>().Single(e => e.RequiresProgress);
                Require((platform.Alive && !platform.MarkedToRemove) == (ram[0xD58] != 0), $"Lift lifetime differs at {i}.");
                if (ram[0xD58] != 0)
                    Require(platform.Origin == new Vector(word(i, 0xD5D),
                        XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, 0xD60), ram[0xD5F])),
                        $"Lift at {i} has {platform.Origin}, expected Y={word(i, 0xD60)}+{ram[0xD5F]}/256.");
            }
            if (i >= 609)
            {
                var crab = engine.Entities.OfType<XSharp.Enemies.X3.Crablaster>()
                    .SingleOrDefault(e => e.Alive && !e.MarkedToRemove && e.Origin.X == word(i, 0xD5D));
                Require((crab != null) == (ram[0xD58] != 0 && ram[0xD59] != 0), $"Crablaster lifetime differs at {i}.");
                if (crab != null && ram[0xD59] == 4)
                    Require(!crab.Visible && !crab.CheckTouchingEntities, $"Crablaster still active while retiring at {i}.");
                else if (crab != null)
                    Require(crab.Origin.Y == XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, 0xD60), ram[0xD5F]) &&
                        crab.DrillTicks == ram[0xD88] && crab.Health == (ram[0xD7F] & 127) &&
                        crab.AttackTicks == ram[0xD8F] && crab.ActionCode == ram[0xD5A],
                        $"Crablaster at {i} has {crab.Origin} {crab.Health}/{crab.DrillTicks}/{crab.AttackTicks}/{crab.ActionCode}.");
            }
            if (compareControllers)
            {
                CheckCatfishDashDust(engine, ram, i);
                CheckCatfishGroundSpark(engine, ram, i);
                CheckCatfishWallKickFlash(engine, ram, i);
                CheckCatfishMovementDust(engine, ram, i);
                CheckCatfishLifts(engine, ram, i);
                CheckCatfishSensors(engine, ram, i);
                CheckCatfishRecovery(engine, ram, i);
                CheckCatfishProjectiles(engine, ram, i);
            }
            if (i >= 553)
            {
                var shot = engine.Entities.OfType<XSharp.Engine.Entities.Weapons.X3TornadoFangWeapon>()
                    .SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
                // The firing pass reserves the next slot before the old drill
                // can retire in the weapon pass. Follow the occupied record.
                int slot = ram[0x10D8] != 0 ? 0x10D8 : 0x1118;
                Require((shot != null) == (ram[slot] != 0), $"Catfish drill lifetime differs at {i}.");
                if (shot != null)
                {
                    var pool = engine.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x10D8);
                    Require(ram[slot + 10] == 14 && pool.Pool.TryGetOwnedSlot(shot.Index, out var owned) &&
                        owned.Address == slot, $"Wrong Tornado Fang slot at {i}, expected {slot:X4}.");
                    var drill = shot.OrdinaryState;
                    Require(drill.Animation == word(i, slot + 20) && drill.Remaining == ram[slot + 19] &&
                        drill.Image == (ram[slot + 23] & 127),
                        $"Drill animation at {i} is {drill.Animation:X4}/{drill.Remaining}/{drill.Image}, expected {word(i, slot + 20):X4}/{ram[slot + 19]}/{ram[slot + 23] & 127}.");
                    var expected = new Vector(
                        XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, slot + 5), ram[slot + 4]),
                        XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, slot + 8), ram[slot + 7]));
                    Require(drill.Alive == (ram[slot + 1] != 10) && drill.Contacts == ram[slot + 39] &&
                        drill.MotionRow == ram[slot + 3] && drill.MotionTimer == ram[slot + 59] &&
                        drill.Vx == (short)word(i, slot + 26) && drill.NativeVy == (short)word(i, slot + 28),
                        $"Drill at {i} has live={drill.Alive}, contacts={drill.Contacts}, row/timer={drill.MotionRow}/{drill.MotionTimer}, velocity={drill.Vx}/{drill.NativeVy}.");
                    Require(shot.Origin == expected && drill.Phase == ram[slot + 2] && drill.Disabled == ram[slot + 48] &&
                        drill.Timer == ram[slot + 55] && drill.Admission == ram[slot + 58],
                        $"Drill at {i} has {shot.Origin} {drill.Phase}/{drill.Disabled}/{drill.Timer}/{drill.Admission}, expected {expected} {ram[slot + 2]}/{ram[slot + 48]}/{ram[slot + 55]}/{ram[slot + 58]}.");
                }
                Require(engine.Player.Health == ram[0x9FF], $"Catfish HP differs at {i}.");
            }
            RequireCameraLimits(bounds, ram, i);
            var camera = new Vector(word(i, 0x1E5D), word(i, 0x1E60));
            if (i >= 313 && i <= 360)
            {
                foreach (int address in new[] { 0x10D8, 0x1118 })
                {
                    int id = address == 0x10D8 ? 1 : 6;
                    var shot = engine.Entities.OfType<XSharp.Engine.Entities.Weapons.NativeX3Buster>()
                        .SingleOrDefault(s => s.WeaponId == id && s.Alive && !s.MarkedToRemove);
                    Require((shot != null) == (ram[address] != 0), $"Shot {id} lifetime at {i}.");
                    if (shot == null) continue;
                    var s = shot.OriginalState;
                    Require(shot.Origin == new Vector(word(i, address + 5), word(i, address + 8)) &&
                        s.Routine == ram[address + 1] && s.State == ram[address + 2] && s.Substate == ram[address + 3],
                        $"Shot {id} at {i} is {shot.Origin} {s.Routine}/{s.State}/{s.Substate}.");
                }
                var crab = engine.Entities.OfType<XSharp.Enemies.X3.Crablaster>().SingleOrDefault(c => c.Alive);
                // Routine 00 reserves the slot. The actor starts running on the next update.
                Require((crab != null) == (ram[0xD58] != 0 && ram[0xD59] == 2), $"Crablaster dispatch at {i}.");
                if (crab != null)
                    Require(crab.Origin == new Vector(word(i, 0xD5D), word(i, 0xD60))
                        && crab.Health == (ram[0xD7F] & 127) && crab.ActionCode == ram[0xD5A] && crab.AttackTicks == ram[0xD8F],
                        $"Crablaster at {i} is {crab.Origin} {crab.Health} {crab.ActionCode}/{crab.AttackTicks} age {crab.ControllerAge} column {crab.SpawnOnCameraColumn}.");
            }
            Require(engine.Camera.LeftTop == camera, $"Camera at {i} is {engine.Camera.LeftTop}, expected {camera}.");
            bool dispatched = ram[0x9D9] == 2;
            Require(engine.Demo.PlayerDispatched == dispatched, $"Player dispatch differs at {i}.");
            Require(engine.RNG.Value == word(i, 0x9D6), $"RNG at {i} is {engine.RNG.Value:X4}, expected {word(i, 0x9D6):X4}.");
            if (dispatched)
            {
                var pos = new Vector(
                    XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, 0x9DD), ram[0x9DC]),
                    XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(word(i, 0x9E0), ram[0x9DF]));
                var state = (ram[0x9DA], ram[0x9DB]) switch
                {
                    (0x22, 0 or 2) => PlayerState.SPAWN,
                    (0x22, 4) => PlayerState.SPAWN_END,
                    (0, _) => PlayerState.STAND,
                    // X3 keeps 14/01 throughout the dash. The $3F:D03E sequence marks active frames.
                    (0x14, 1) => (ram[0x9E7] & 0xC0) == 0 ? PlayerState.PRE_DASH : PlayerState.DASH,
                    (4, 0 or 2) => PlayerState.WALK,
                    (0x20, 0 or 1) => PlayerState.POST_DASH,
                    (8, 0 or 2) => PlayerState.FALL,
                    (6, 0) => PlayerState.JUMP,
                    (6, 2) => (ram[0x9EF] & 127) is 0x19 or 0x22 ? PlayerState.GOING_UP : PlayerState.JUMP,
                    (0x10, 0 or 2 or 4) => PlayerState.WALL_JUMP,
                    (0x12, 0 or 2) => PlayerState.WALL_SLIDE,
                    _ => throw new InvalidDataException($"Unexpected player state in reference at {i}.")
                };
                var velocity = new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels((short)word(i, 0x9F2)),
                    XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)word(i, 0x9F4)));
                var x = engine.Player;
                var charge = (XSharp.Engine.Players.SnesBusterChargeControl.State)chargeProperty.GetValue(x)!;
                Require(charge.Counter == ram[0xA2F] && charge.Phase == ram[0xA30],
                    $"Charge at {i} is {charge.Counter}/{charge.Phase}, expected {ram[0xA2F]}/{ram[0xA30]}.");
                // WallJumping selects the controller before its first visual pose.
                // $04:887E prepares motion and $04:8896 loads eight into +4E.
                bool matches = state == PlayerState.WALL_JUMP
                    ? x.WallJumping && x.WallJumpAge == (ram[0x9DB] switch
                    {
                        0 => 1,
                        2 => 5 - ram[0xA26],
                        4 => 14 - ram[0xA26],
                        _ => -1
                    })
                    : x.State == state;
                Require(x.Origin == pos && x.Velocity == velocity && matches,
                    $"X at {i} is {x.Origin} {x.Velocity} {x.State} age={x.WallJumpAge}, expected {pos} {velocity} {state}.");
            }
            foreach (int slot in new[] { 0x1818, 0x1838 })
            {
                if (ram[slot] == 0 || ram[slot + 1] != 4) continue;
                int selector = ram[slot + 11];
                var actor = programs[$"animations/palette-{selector:X2}.json"];
                int frame = (word(i, slot + 20) - (selector == 0x35 ? 0x8466 : 0x8497)) / 3;
                Require(actor.Alive && actor.AnimationFrame == frame && actor.Remaining == ram[slot + 19],
                    $"Palette {selector:X2} at {i} is {actor.AnimationFrame}/{actor.Remaining}, expected {frame}/{ram[slot + 19]}.");
            }
        }
        if (compareControllers)
        {
            engine.Demo.StopPlayback();
            Require(!engine.Demo.TaskHeld && engine.Demo.CapturedHolds == 0, "Stopping retained the captured clock.");
            Console.WriteLine($"PASS Catfish through {last} with seven captured task holds (partial comparison).");
            return 0;
        }
        // Independent gameplay regression. The native video hold at 538 is not
        // simulated. Do not advance the full-parity frontier with these checks.
        var lift = engine.Entities.OfType<VerticalLift>().Single(s => s.RequiresProgress);
        Require(lift.Alive && lift.Travel == 280 && !lift.InTransit && lift.Origin == new Vector(1224, 2736),
            "Missing Catfish lift before landing.");
        var player = engine.Player;
        for (int i = 538; i <= 550; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(engine.Demo.Position == i, $"Lift input count mismatch at {i}.");
            Require(lift.InTransit == (i >= 540), $"Unexpected departure at {i}.");
            Require(lift.CurrentAnimation.CurrentFrame == (scene[(i + 1) * 8192 + 0xD6F] & 127),
                $"Unexpected deck pose at {i}.");
            Require(lift.GetPlayerSolidContact(player).BlockingSides ==
                (i is >= 540 and <= 545 ? Direction.DOWN : Direction.NONE), $"Lift contact at {i}.");
            if (i >= 540)
            {
                var sample = scene.AsSpan((i + 1) * 8192, 8192);
                var motor = engine.Entities.OfType<VerticalLiftMotor>().SingleOrDefault(s => s.Alive);
                Require(motor != null, $"Missing lift motor at {i}.");
                Require(motor!.PixelOrigin == lift.PixelOrigin && motor.Visible == (sample[0x1866] != 0) &&
                    motor.Remaining == sample[0x186B] &&
                    motor.CurrentAnimation.CurrentFrame == (sample[0x186F] & 127) - 4,
                    $"Lift motor at {i}: {motor.Origin}, visible {motor.Visible}, image {motor.CurrentAnimation.CurrentFrame + 4}.");
                Require(lift.Origin.Y == XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(
                    word(i + 1, 0xD60), sample[0xD5F]), $"Lift motion at {i}.");
                if (i <= 545)
                    Require(player.Origin.Y == lift.Origin.Y.Floor() - 21 + XSharp.Math.Fixed.FixedSingle.FromSubpixels(221),
                        $"Lift lost the rider's foot offset at {i}.");
            }
            if (i == 541) Require(player.State == PlayerState.WALK, "Missing landing transition.");
            if (i == 545) Require(player.State == PlayerState.JUMP && player.Velocity.Y == -player.Physics.JumpSpeed,
                "The lift rejected the dash jump.");
            if (i >= 546) Require(!player.Landed && player.Velocity.X == player.Physics.DashSpeed &&
                player.Velocity.Y < 0, "Player failed to leave the descending lift.");
        }
        Console.WriteLine("PASS independent Catfish lift contact, descent and dash jump with all inputs consumed");
        // The native hold changes launch position, but both paths reach
        // the same receiver on the first shot and again as the drill resumes.
        var gunner = engine.Entities.OfType<XSharp.Enemies.X3.HeadGunner>().Single(e => e.Alive && e.Origin == new Vector(1288, 2680));
        for (int i = 551; i <= 585; i++)
        {
            BaseEngine.RunSingleFrame();
            var ram = scene.AsSpan(i * 8192, 8192);
            Require(engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId &&
                engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId) == (word(i, 0x1FC9) & 0x3FFF), $"Drill selection or energy at {i}.");
            Require(player.Health == ram[0x9FF] && !player.TakingDamage, $"Player hit by drilling gunner at {i}.");
            Require(gunner.Health == (ram[0xDBF] & 127), $"Head Gunner HP at {i}: {gunner.Health}.");
            if (i == 553)
            {
                var drill = engine.Entities.OfType<XSharp.Engine.Entities.Weapons.X3TornadoFangWeapon>().Single(s => s.Alive);
                var offset = new Vector(word(i, 0x10DD) - word(i, 0x9DD), word(i, 0x10E0) - word(i, 0x9E0));
                var actual = drill.Origin.RoundToFloor() - player.Origin.RoundToFloor();
                Require(actual == offset, $"Catfish drill muzzle from X at {i}: {actual}, expected {offset}.");
            }
            Require(gunner.DrillTicks == ram[0xDC8], $"Head Gunner drill timer at {i}: {gunner.DrillTicks}.");
            if (i >= 553 && i <= 566)
                Require(player.State == PlayerState.GOING_UP && player.Velocity.X == player.Physics.DashSpeed,
                    $"Lost dash jump at {i}.");
        }
        Console.WriteLine("PASS Catfish weapon switches, drill hits and uninterrupted player jump");
        // Move the camera independently after the input test. At the left
        // margin the native dispatcher keeps x=-64 and retires x=-65.
        engine.Demo.StopPlayback();
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.NoClip = true;
        void CenterView(int left, int ticks)
        {
            player.Origin = (left + 128, 2700);
            engine.Camera.SetOrigin(player.Origin, false);
            for (int tick = 0; tick < ticks; tick++)
                BaseEngine.RunSingleFrame();
        }
        CenterView(1288, 2);
        Require(lift.Alive && lift.InTransit, "Lift retired at the inclusive left margin.");
        CenterView(1289, 3);
        Require(!lift.Alive, "Lift survived beyond the camera margin.");
        // Enter every 32-pixel column on the return journey. A teleport
        // across the placement is not a camera-band admission.
        for (int left = 1280; left >= 1088; left -= 32)
            CenterView(left, 1);
        CenterView(1096, 5);
        Require(lift.Alive && !lift.InTransit && !lift.Returning && lift.Delay == 0 &&
            lift.Origin.RoundToFloor() == new Vector(1224, 2736), $"Lift failed to rearm at placement: {lift.Alive} {lift.Origin}.");
        Console.WriteLine("PASS Catfish lift retirement and camera-column re-entry");
        Console.WriteLine("PASS Catfish opening, camera, two palette clocks, RNG, charge and player motion and Crablaster impacts through update 537");
        CheckCatfishLiftImport(engine, folder, scene);
        return 0;
    }

    private static void CheckCatfishLiftImport(BaseEngine engine, string folder, byte[] scene)
    {
        // Construct an importer fixture in memory. Only low WRAM and the
        // remaining inputs are coherent. This is not an emulator savestate.
        const int sample = 542;
        using var stream = new MemoryStream();
        using (var source = File.OpenRead(Path.Combine(folder, "source.bk2"))) source.CopyTo(stream);
        stream.Position = 0;
        using (var zip = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Update, true))
        {
            var core = zip.GetEntry("Core.bin.zst")!;
            using var decoder = new ZstdSharp.Decompressor();
            using var encoder = new ZstdSharp.Compressor();
            var buffer = new byte[2 * 1024 * 1024];
            using var compressed = new MemoryStream();
            using (var input = core.Open()) input.CopyTo(compressed);
            int length = decoder.Unwrap(compressed.ToArray().AsSpan(), buffer.AsSpan());
            var ram = buffer.AsSpan(0x33048, 8192);
            Require(ram.SequenceEqual(scene.AsSpan(0, 8192)), "Unexpected Catfish core layout.");
            scene.AsSpan(sample * 8192, 8192).CopyTo(ram);
            core.Delete();
            using (var output = zip.CreateEntry("Core.bin.zst").Open()) output.Write(encoder.Wrap(buffer.AsSpan(0, length)));

            var log = zip.GetEntry("Input Log.txt")!;
            string text;
            using (var reader = new StreamReader(log.Open())) text = reader.ReadToEnd();
            log.Delete();
            int skipped = 0;
            using var writer = new StreamWriter(zip.CreateEntry("Input Log.txt").Open());
            foreach (string line in text.Split('\n'))
            {
                if (line.StartsWith('|') && skipped < sample) { skipped++; continue; }
                writer.WriteLine(line.TrimEnd('\r'));
            }
        }
        stream.Position = 0;
        var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(stream);
        engine.LoadLevel(engine.CurrentLevelDefinition, 0);
        for (int i = 0; i < 1200; i++)
        {
            BaseEngine.RunSingleFrame();
            if (engine.Player is { Alive: true, Dying: false, State: PlayerState.STAND }) break;
        }
        engine.Demo.StartPartialPlayback(movie);
        var lift = engine.Entities.OfType<VerticalLift>().Single(s => s.Alive);
        Require(lift.InTransit && lift.Origin == new Vector(1224, 2736.9375), $"Lift at import: {lift.Origin}.");
        var motor = engine.Entities.OfType<VerticalLiftMotor>().SingleOrDefault(s => s.Alive);
        Require(lift.CurrentAnimation.CurrentFrame == 3 && motor?.CurrentAnimation.CurrentFrame == 3,
            "Unexpected deck or exhaust pose after import.");
        Require(motor is { Visible: true, Image: 7, Remaining: 2 } && motor.PixelOrigin == lift.PixelOrigin,
            "Missing or restarted motor after import.");
        Require(lift.GetPlayerSolidContact(engine.Player).BlockingSides == Direction.DOWN, "No support at import.");
        BaseEngine.RunSingleFrame();
        Require(motor!.Remaining == 1 && motor.PixelOrigin == lift.PixelOrigin, "Motor did not follow the lift after import.");
        Require(lift.Origin == new Vector(1224, 2737.875) && engine.Player.Origin.Y == 2716.86328125,
            $"First lift step after import: {lift.Origin}, player {engine.Player.Origin}.");
        engine.Demo.StopPlayback();
        Console.WriteLine("PASS Catfish mid-trip partial BK2 import and first supported step");
    }

    internal static int RunX2Opening(BaseEngine engine, string path, string? capture)
    {
        for (int i = 0; i < 1200 && engine.Player is not { Alive: true, State: PlayerState.STAND }; i++)
            BaseEngine.RunSingleFrame();
        var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(path);
        var start = movie.BizHawk!;
        var scene = capture == null ? null : File.ReadAllBytes(Path.Combine(capture, "scene-memory.bin"));
        if (scene != null)
            Require(scene.AsSpan(0, 8192).SequenceEqual(start.LowRam.Span), "The captured start differs from the movie.");
        engine.Demo.StartPartialPlayback(movie);
        Require(start.ReadyFrames > 0 && !engine.Demo.PlayerDispatched, "Expected a pre-teleport movie.");
        X2BusterArtSmoke.Verify(engine);
        var chargeProperty = typeof(Player).GetProperty("NativeBusterChargeState",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        var armProperty = typeof(Player).GetProperty("NativeArmFiringState",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        bool burner = Path.GetFileNameWithoutExtension(path) == "Moth Stage (begin with burner)";
        var initialScrapY = new Dictionary<int, byte>();
        // Compare reviewed windows only. This is a partial scene check.
        int last = scene == null ? start.ReadyFrames + 69 : Path.GetFileNameWithoutExtension(path) switch
        {
            "Moth Stage (begin with burner)" => 797,
            "Moth Stage (begin with neons)" => 483,
            _ => throw new InvalidDataException("Unknown X2 opening capture.")
        };
        byte? retainedReploidY = null;
        int controllerEnd = scene != null && !burner ? 917 : last;
        int holds = 0;
        Require(controllerEnd <= movie.FrameCount && (scene == null || scene.Length >= (controllerEnd + 1) * 8192),
            "The Moth comparison requires a complete input and memory window.");
        for (int i = 0; i <= controllerEnd; i++)
        {
            // Beyond the video prefix this is an isolated controller comparison.
            // Consume repeated inputs only if the native task did no relevant work.
            if (i > last && scene[8192 * i + 0x9CB] == scene[8192 * (i - 1) + 0x9CB])
            {
                holds++;
                var previous = scene.AsSpan(8192 * (i - 1), 8192);
                var next = scene.AsSpan(8192 * i, 8192);
                Require(previous[0x9CC] == next[0x9CC] && previous[0x9D6..0x1D18].SequenceEqual(next[0x9D6..0x1D18]) &&
                    previous[0x1E5D..0x1E62].SequenceEqual(next[0x1E5D..0x1E62]) && movie[i - 1] == movie[i - 2],
                    $"Task boundary at {i} altered the controls, player, actors or camera.");
                Require(engine.Demo.TryResolveInput(XSharp.Engine.Keys.NONE, out var held) && held == movie[i - 1],
                    $"Could not consume unchanged input at {i}.");
            }
            else if (i != 0) BaseEngine.RunSingleFrame();
            Require(engine.Demo.Position == i, $"Input position differs at {i}.");
            var x = engine.Player;
            if (scene == null || !engine.Demo.PlayerDispatched)
                Require(x.Health == start.HealthCapacity, $"Health at {i} is {x.Health}.");
            Require(engine.Demo.PlayerDispatched == (i > start.ReadyFrames), $"Unexpected dispatch at {i}.");
            if (!engine.Demo.PlayerDispatched)
                Require(engine.Camera.LeftTop == new Vector(start.CameraX, start.CameraY),
                    $"Camera moved during READY at {i}.");
            else if (i == start.ReadyFrames + 1)
                Require(x.State == PlayerState.SPAWN && x.Velocity == Vector.NULL_VECTOR,
                    $"Expected a stationary teleport on first player dispatch, got {x.State}/{x.Velocity}.");
            if (scene == null) continue;
            var ram = scene.AsSpan(i * 8192, 8192);
            int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(8192 * i + address));
            Require(engine.Demo.PlayerDispatched == (ram[0x9D9] == 2), $"Player dispatch differs at {i}.");
            if (ram[0x1F53] == 1 && ram[0x1882] == 0x1B)
            {
                var field = engine.Entities.OfType<MagneticField>().Single(e => e.Alive && !e.MarkedToRemove);
                Require(field.Polarity == XSharp.Engine.Levels.MagneticPolarity.Up &&
                    field.EmissionDelay == ram[0x1889] && field.ColorTime == ram[0x18AB] &&
                    0x80F0 + 3 * field.ColorFrame == Word(0x18AC),
                    $"Field at {i} has polarity {field.Polarity}, delay {field.EmissionDelay}, palette {field.ColorFrame}/{field.ColorTime}.");
            }
            if (burner && engine.UseOriginalObjectSlots && i is >= 261 and <= 282)
            {
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
                var dust = engine.Entities.OfType<NativeDashDust>().Where(e => e.Alive && !e.MarkedToRemove).ToArray();
                int count = 0;
                for (int slot = 0x1818; slot < 0x1D18; slot += 32)
                {
                    if (ram[slot] == 0 || ram[slot + 10] != 0x31) continue;
                    count++;
                    var puff = dust.Single(e => pool.TryGetOwnedSlot(e.Index, out var record) && record.Address == slot);
                    Require(puff.Origin == new Vector(Word(slot + 5),
                        XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 8), ram[slot + 7])) &&
                        puff.Velocity.Y == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)Word(slot + 28)),
                        $"Dash smoke at {slot:X} differs at {i}, got {puff.Origin}/{puff.Velocity}.");
                }
                Require(count == dust.Length, $"Unexpected smoke count at {i}.");
            }
            if (burner && i >= 456)
            {
                var pieces = engine.Entities.OfType<MagneticScrap>().Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
                    .OrderByDescending(e => e.Origin.X.RawValue).ToArray();
                int count = 0;
                for (int slot = 0x1818; slot < 0x1D18; slot += 32)
                {
                    if (ram[slot] == 0 || ram[slot + 10] != 0x1A) continue;
                    Require(count < pieces.Length, $"Missing magnetic scrap at {i}.");
                    var piece = pieces[count++];
                    // Without original slots only displacement from the initial Y is comparable.
                    initialScrapY.TryAdd(slot, ram[slot + 7]);
                    Require((!engine.UseOriginalObjectSlots || engine.Entities.OfType<SnesObjectPoolController>()
                            .Any(p => p.StartAddress == 0x1818 && p.Pool.TryGetOwnedSlot(piece.Index, out var record) && record.Address == slot)) &&
                        (int)piece.Kind == (ram[slot + 11] & 1) + 1 && piece.Origin.X.Floor() == Word(slot + 5) &&
                        piece.TargetSpeed == (short)Word(slot + 30) &&
                        piece.Velocity.Y == XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)Word(slot + 28)) &&
                        piece.Origin.Y == XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 8), ram[slot + 7]) -
                            XSharp.Math.Fixed.FixedSingle.FromSubpixels(engine.UseOriginalObjectSlots ? 0 : initialScrapY[slot]),
                        $"Magnetic scrap {count} at {i} is {piece.Origin}/{piece.Velocity}/{piece.TargetSpeed}.");
                }
                Require(pieces.Length == count, $"Unexpected magnetic scrap count at {i}.");
                if (ram[0x1878] == 0)
                    Require(x.FieldGravity == 0 && !engine.Entities.OfType<MagneticField>().Any(e => e.Alive && !e.MarkedToRemove),
                        $"Magnetic field was not released at {i}.");
                if (ram[0x10D8] == 0)
                    Require(!engine.Entities.OfType<X2CrystalHunterWeapon>().Any(e => e.Alive && !e.MarkedToRemove) &&
                        !engine.Entities.OfType<DiskBoy08>().Any(e => e.Alive && !e.MarkedToRemove && e.Origin.X == 720),
                        $"Off-screen crystal or captive remained active at {i}.");
            }
            if (!burner && i >= 398)
            {
                var disk = engine.Entities.OfType<DiskBoy08>().SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
                Require(x.AirborneForEnemyReaction == (ram[0xA07] != 0), $"Airborne reaction differs at {i}, state {x.State}.");
                Require((disk != null) == (ram[0xD18] != 0 && ram[0xD22] == 0x49), $"Disk Boy presence differs at {i}.");
                if (disk != null)
                {
                    var body = disk.OriginalState;
                    Require(body.State == ram[0xD1A] && body.Step == ram[0xD1B] && body.Timer == ram[0xD4D] &&
                        body.ShieldCondition == ram[0xD4E] && body.ShieldVisible == (ram[0xD4F] != 0) &&
                        disk.Origin.Y == XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0xD20), ram[0xD1F]),
                        $"Disk Boy at {i} has {body} at {disk.Origin}, expected {ram[0xD1A]}/{ram[0xD1B]}/{ram[0xD4D]} at {Word(0xD20)}.");
                }
            }
            if (!burner && i >= 483)
            {
                var parts = engine.Entities.OfType<X2PurpleBuster>().Where(e => e.Alive && !e.MarkedToRemove)
                    .ToDictionary(e => e.Variant);
                for (int slot = 0x10D8; slot <= 0x1158; slot += 64)
                {
                    if (ram[slot] == 0 || ram[slot + 10] != 0x1D) continue;
                    Require(parts.Remove(ram[slot + 11], out var part), $"Missing purple shot at {i} in {slot:X}.");
                    var state = part!.OriginalState;
                    Require(state.Routine == ram[slot + 1] && state.State == ram[slot + 2] &&
                        state.TrailIndex == ram[slot + 61] && state.PatternTimer == ram[slot + 56] &&
                        state.DamageFlags == ram[slot + 48] && part.Origin == new Vector(
                            XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 5), ram[slot + 4]),
                            XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 8), ram[slot + 7])),
                        $"Purple shot {part.Variant} at {i} has {part.Origin}/{state.Routine}/{state.State}, expected {Word(slot + 5)}/{Word(slot + 8)}/{ram[slot + 1]}/{ram[slot + 2]}.");
                }
                Require(parts.Count == 0, $"Unexpected purple shot at {i}.");
                if (ram[0xD58] != 0 && ram[0xD59] == 2 && ram[0xD62] == 0x11)
                {
                    var target = engine.Entities.OfType<HangedReploid>().Single(e => e.Alive && e.Origin.X > 900);
                    retainedReploidY ??= ram[0xD5F];
                    var targetY = XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0xD60), ram[0xD5F]);
                    if (!engine.UseOriginalObjectSlots)
                        targetY -= XSharp.Math.Fixed.FixedSingle.FromSubpixels(retainedReploidY.Value);
                    Require(target.Released == (ram[0xD5A] == 4) && target.Origin == new Vector(Word(0xD5D), targetY),
                        $"Reploid at {i} has {target.Origin}/{target.Released}, expected {Word(0xD5D)}/{targetY}/{ram[0xD5A]}.");
                }
            }
            Require(engine.RNG.Value == Word(0x9D6), $"RNG at {i} is {engine.RNG.Value:X4}, expected {Word(0x9D6):X4}.");
            var camera = new Vector(Word(0x1E5D), Word(0x1E60));
            Require(engine.Camera.LeftTop == camera, $"Camera at {i} is {engine.Camera.LeftTop}, expected {camera}.");
            string? selected = ram[0xA0B] switch
            {
                0 => null,
                2 => BaseEngine.CrystalHunterWeaponId,
                4 => BaseEngine.BubbleSplashWeaponId,
                12 => BaseEngine.StrikeChainWeaponId,
                20 => BaseEngine.ItemTracerWeaponId,
                16 => BaseEngine.SpeedBurnerWeaponId,
                _ => throw new InvalidDataException($"Unexpected selected weapon at {i}.")
            };
            Require(engine.SelectedSpecialWeapon?.Id == selected,
                $"Selected weapon at {i} is {engine.SelectedSpecialWeapon?.Id}, expected {selected}.");
            var charge = (XSharp.Engine.Players.SnesBusterChargeControl.State)chargeProperty.GetValue(x)!;
            Require(charge.Counter == ram[0xA2F] && charge.Phase == ram[0xA30],
                $"Charge at {i} is {charge.Counter}/{charge.Phase}, expected {ram[0xA2F]}/{ram[0xA30]}.");
            if (ram[0x1818] != 0 && ram[0x1822] == 0x33 && ram[0x1819] == 4)
            {
                var palette = engine.Entities.OfType<PaletteAnimation>().Single(a => a.Alive && a.Program == "animations/palette-20.json");
                Require(0x8128 + 3 * palette.AnimationFrame == Word(0x182C) && palette.Remaining == ram[0x182B],
                    $"Moth palette at {i} is {palette.AnimationFrame}/{palette.Remaining}, expected {(Word(0x182C) - 0x8128) / 3}/{ram[0x182B]}.");
            }
            if (!engine.Demo.PlayerDispatched) continue;
            Require(x.Health == ram[0x9FF] && engine.HealthCapacity == ram[0x1FD1],
                $"Player HP at {i} is {x.Health}/{engine.HealthCapacity}, expected {ram[0x9FF]}/{ram[0x1FD1]}.");
            Require(engine.Freezing == (ram[0x1F25] != 0), $"Actor suspension differs at {i}.");
            if (ram[0x10D8] != 0 && ram[0x10E2] == 3)
            {
                var shot = engine.Entities.OfType<X2StoredBuster>().Single(w => w.Alive && !w.MarkedToRemove);
                var state = shot.OriginalState;
                Require((state.Routine, state.State, state.Substate) == (ram[0x10D9], ram[0x10DA], ram[0x10DB]),
                    $"Stored shot at {i} is {state.Routine}/{state.State}/{state.Substate}, expected {ram[0x10D9]}/{ram[0x10DA]}/{ram[0x10DB]}.");
                if (state.AnimationScript != 0 && shot.Visible)
                    Require(shot.CurrentAnimation.CurrentFrame == (ram[0x10EF] & 127),
                        $"Stored shot image at {i} is {shot.CurrentAnimation.CurrentFrame}, expected {ram[0x10EF] & 127}.");
                Require(shot.Origin == new Vector(Word(0x10DD), Word(0x10E0)),
                    $"Stored shot at {i} is {shot.Origin}, expected {Word(0x10DD)}/{Word(0x10E0)}.");
                if (ram[0xD58] != 0 && ram[0xD62] == 0x11)
                {
                    var body = engine.Entities.OfType<HangedReploid>().Single(e => e.Alive && e.Origin.X == Word(0xD5D));
                    Require(body.Origin.Y == XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0xD60), ram[0xD5F]) &&
                        body.Released == (ram[0xD5A] == 4 || ram[0xD59] == 4), $"Reploid contact differs at {i}.");
                }
            }
            if (!burner && i >= 444)
            {
                var fragments = engine.Entities.OfType<X2EnemyDebris>()
                    .Where(e => e.Alive && !e.MarkedToRemove && e.FragmentSubtype is >= 0x94 and <= 0x99)
                    .ToDictionary(e => e.FragmentSubtype);
                for (int part = 0; part < 6; part++)
                {
                    int slot = 0x1858 + part * 32;
                    bool present = fragments.TryGetValue((byte)(0x99 - part), out var fragment);
                    Require(present == (ram[slot] != 0 && ram[slot + 10] == 0x2B),
                        $"Reploid fragment {part} presence differs at {i}.");
                    if (fragment == null) continue;
                    Require(fragment.OriginalState.AnimationFrame == (ram[slot + 23] & 0x7F) &&
                        fragment.OriginalState.Counter == ram[slot + 16] &&
                        fragment.Velocity == new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels((short)Word(slot + 26)),
                            XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)Word(slot + 28))) &&
                        (!engine.UseOriginalObjectSlots || fragment.NativeSlotAddress == slot &&
                            fragment.Origin == new Vector(
                                XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 5), ram[slot + 4]),
                                XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(slot + 8), ram[slot + 7]))),
                        $"Reploid fragment {part} at {i} has {fragment.Origin}/{fragment.Velocity}/{fragment.OriginalState}.");
                }
            }
            if (ram[0xD18] != 0 && ram[0xD22] == 0x49 && ram[0x10E2] == 7)
            {
                if (ram[0x10D8] != 0 && (ram[0x10D9] is 2 or 6 || ram[0x10D9] == 8 && ram[0x10DA] == 0))
                {
                    var crystal = engine.Entities.OfType<X2CrystalHunterWeapon>().Single(w => w.Alive && !w.MarkedToRemove);
                    Require(crystal.PixelOrigin == new Vector(Word(0x10DD), Word(0x10E0)),
                        $"Crystal shot at {i} is {crystal.Origin}, expected {Word(0x10DD)}/{Word(0x10E0)}.");
                }
                if (ram[0x10D8] != 0 && ram[0x10D9] == 8 && ram[0x10DA] != 0)
                {
                    var crystal = engine.Entities.OfType<X2CrystalHunterWeapon>().Single(w => w.Alive && !w.MarkedToRemove);
                    var frozen = crystal.OriginalState;
                    if (engine.UseOriginalObjectSlots)
                        Require(crystal.Origin == new Vector(
                            XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0x10DD), ram[0x10DC]),
                            XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0x10E0), ram[0x10DF])),
                            $"Crystal slot at {i} lost its subpixels, got {crystal.Origin}.");
                    Require(crystal.PixelOrigin == new Vector(Word(0x10DD), Word(0x10E0)) &&
                        frozen.Contact == ram[0x1103] && frozen.Image == (ram[0x10EF] & 127) &&
                        frozen.Phase == (ram[0x10DA] == 8 ? CrystalHunterPhase.Settled : CrystalHunterPhase.Capture),
                        $"Crystal at {i} is {crystal.Origin}/{frozen.Phase}/{frozen.Contact}/{frozen.Image}, expected {Word(0x10DD)}/{Word(0x10E0)}/{ram[0x10DA]}/{ram[0x1103]}/{ram[0x10EF]}.");
                }
                var disk = engine.Entities.OfType<DiskBoy08>().Single(e => e.Alive && e.Origin.X == Word(0xD1D));
                Require(disk.Origin == new Vector(
                    XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0xD1D), ram[0xD1C]),
                    XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0xD20), ram[0xD1F])),
                    $"Disk Boy position differs at {i}, got {disk.Origin}.");
                Require(disk.Health == (ram[0xD3F] & 0x7F) && disk.IsCrystallized == ((ram[0xD3F] & 0x80) != 0) &&
                    disk.OriginalState.ShieldCondition == ram[0xD4E], $"Disk Boy shield or capture differs at {i}, hp={disk.Health}, captured={disk.IsCrystallized}, shield={disk.OriginalState.ShieldCondition}, removing={disk.MarkedToRemove}.");
            }
            var position = new Vector(
                XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0x9DD), ram[0x9DC]),
                XSharp.Math.Fixed.FixedSingle.FromPixelsAndSubPixels(Word(0x9E0), ram[0x9DF]));
            var velocity = new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels((short)Word(0x9F2)),
                XSharp.Math.Fixed.FixedSingle.FromSubpixels(-(short)Word(0x9F4)));
            var arm = (XSharp.Engine.Players.SnesArmFiringControl.State)armProperty.GetValue(x)!;
            if (!burner)
                X2MothCommandSmoke.Compare(i, x, movie[i - 1], scene.AsSpan((i - 1) * 8192 + 0x9D8, 0xC0),
                    ram.Slice(0x9D8, 0xC0), charge, arm);
            // The heart temporarily replaces the action dispatch, preserving
            // the underlying dash and its countdown through the release tick.
            bool burning = false;
            if (burner && ram[0x10E2] == 0x17)
            {
                var aura = engine.Entities.OfType<X2SpeedBurnerWeapon>()
                    .SingleOrDefault(w => w.Charged && w.Alive && !w.MarkedToRemove);
                Require((aura != null) == (ram[0x10D8] != 0) &&
                    (aura != null) == (ram[0xA55] != 0), $"Speed Burner ownership differs at {i}.");
                if (ram[0x10D9] == 0x0A)
                    Require(aura is { Visible: false, Burning: false } && aura.Damage == 0,
                        $"Speed Burner still active during disposal at {i}.");
            }
            if (ram[0x9DA] is 0x18 or 0x5E)
            {
                // +2B is the completed sweep. +5E is the preceding contact read by the controller.
                Require(x.Landed == ((ram[0xA03] & 4) != 0), $"Burning floor contact differs at {i}.");
                var dash = engine.Entities.OfType<X2SpeedBurnerWeapon>().SingleOrDefault(w => w.Alive && w.ControlsPlayer(x));
                burning = x.State == PlayerState.DASH && dash != null && dash.BurningTimer == ram[0xA2A];
            }
            bool pose = (ram[0x9DA], ram[0x9DB]) switch
            {
                (0x22, 0 or 2) => x.State == PlayerState.SPAWN,
                (0x22, 4) => x.State == PlayerState.SPAWN_END,
                (0, 0 or 2) => x.Standing,
                (0x0A, 2) => x.Landing,
                (0x20, 0) => x.PostDashing,
                (2, 0 or 2) => x.PreWalking && x.CurrentAnimation.CurrentFrame == ram[0x9DB] / 2,
                (4, 0 or 2) => x.WalkingOnly,
                (6, 0) => x.State == PlayerState.JUMP,
                (6, 2) => x.State is PlayerState.JUMP or PlayerState.GOING_UP,
                (8, 0 or 2) => x.Falling && !x.AirDashing && !x.RecoveringAirDash && !arm.Active,
                (0x12, 0 or 2) => x.WallSliding,
                (0x10, 0 or 2 or 4) => x.WallJumping,
                (0x14, 1) => x.Dashing,
                (0x4E, 0 or 2) => arm is { Active: true, Air: true, Second: false },
                (0x50, 0 or 2) => arm is { Active: true, Air: true, Second: true },
                (0x54, 1) => x.AirDashing,
                (0x56, 0) => x.RecoveringAirDash,
                // $08:DC64 saves the interrupted action and step at $0A42/$0A7E.
                (0x18, 0) when ram[0x1522] == 0x0B && ram[0x1523] == 1 => (ram[0xA42], ram[0xA7E]) switch
                {
                    (0x5E, 1) => burning,
                    (8, 2) => x.Falling && !x.AirDashing && !arm.Active,
                    _ => throw new InvalidDataException($"Unexpected interrupted action at {i}.")
                },
                (0x5E, 1) => burning,
                _ => throw new InvalidDataException($"Unexpected reference pose at {i}.")
            };
            Require(x.Origin == position && x.Velocity == velocity && pose,
                $"X at {i} is {x.Origin}/{x.Velocity}/{x.State}, expected {position}/{velocity}/{ram[0x9DA]:X2}.{ram[0x9DB]:X2}.");
        }
        Console.WriteLine($"PASS {Path.GetFileName(path)} through {last}, READY {start.ReadyFrames}.");
        if (controllerEnd > last)
        {
            Require(holds == 2, $"Expected two captured task boundaries, got {holds}.");
            Console.WriteLine($"PASS additional controller comparison through {controllerEnd} with {holds} captured task boundaries (not video parity).");
        }
        return 0;
    }

    internal static int RunX2PaletteMovie(BaseEngine engine, string path)
    {
        for (int i = 0; i < 1200 && engine.Player is not { Alive: true, State: PlayerState.STAND }; i++)
            BaseEngine.RunSingleFrame();
        var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(path);
        engine.Demo.StartPartialPlayback(movie);
        var ram = movie.BizHawk!.LowRam.Span;
        var actors = engine.Entities.OfType<PaletteAnimation>().Where(a => a.Alive && !a.MarkedToRemove).ToArray();
        int matched = 0, colors = 0;
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var row = ram.Slice(slot, 32);
            if (row[0] == 0 || row[10] != 0x33) continue;
            int x = row[5] | row[6] << 8, y = row[8] | row[9] << 8;
            string program = $"animations/palette-{row[11]:X2}.json";
            var actor = actors.SingleOrDefault(a => a.Program == program);
            Require(actor != null && actor.Origin.X.RawValue == (x << 16 | row[4] << 8) &&
                actor.Origin.Y.RawValue == (y << 16 | row[7] << 8),
                $"Missing {program} at ({x},{y}) in slot {slot:X4}.");
            int remaining = row[1] switch { 0 => -1, 2 => 0, 4 => row[19], _ => throw new InvalidDataException() };
            Require(actor!.Remaining == remaining, $"Remaining ticks for {program}: {actor.Remaining} instead of {remaining}.");
            matched++;
            if (row[1] != 4) continue;
            int start = row[11] switch
            {
                5 or 6 => 0x813F, 7 => 0x8150, 8 => 0x8161, 0x0E => 0x81CE,
                0x20 => 0x8128, 0x26 => 0x81DF, 0x27 => 0x81F0, 0x29 => 0x8212,
                _ => throw new InvalidDataException($"Missing reference for {program}.")
            };
            Require(start + 3 * actor.AnimationFrame == (row[20] | row[21] << 8),
                $"Incorrect instruction for {program}.");
            for (int i = 0; i < row[24]; i++)
            {
                int index = row[15] / 2 + i;
                int expected = (ram[0x300 + index * 2] | ram[0x301 + index * 2] << 8) & 0x7FFF;
                var pixel = engine.ForegroundPalette.GetColor(index);
                int actual = pixel.R >> 3 | pixel.G >> 3 << 5 | pixel.B >> 3 << 10;
                Require(actual == expected, $"Palette {index}: {actual:X4} instead of {expected:X4} in {program}.");
                colors++;
            }
        }
        Require(matched > 0 && colors > 0, "No running palette effects in this starting state.");
        if (actors.Any(a => a.ImportedColors != null))
        {
            engine.Demo.StopPlayback();
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
            var expected = Trace().ToArray();
            saved.Position = 0;
            using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
            Require(expected.SequenceEqual(Trace()), "Shared palette diverged after reloading a movie start.");
        }
        else
        {
            for (int i = 0; i < 5; i++) BaseEngine.RunSingleFrame();
        }
        Console.WriteLine($"PASS {Path.GetFileName(path)}: {matched} palette actors, {colors} color checks.");
        return 0;

        IEnumerable<int> Trace()
        {
            for (int tick = 0; tick < 8; tick++)
            {
                BaseEngine.RunSingleFrame();
                foreach (var actor in engine.Entities.OfType<PaletteAnimation>().Where(a => a.Alive))
                {
                    yield return actor.AnimationFrame;
                    yield return actor.Remaining;
                }
                for (int i = 0; i < 128; i++)
                {
                    var color = engine.ForegroundPalette.GetColor(i);
                    yield return color.R | color.G << 8 | color.B << 16 | color.A << 24;
                }
            }
        }
    }

    internal static int RunCatfishPaletteMovie(BaseEngine engine, string level, string path)
    {
        for (int i = 0; i < 1200; i++)
        {
            BaseEngine.RunSingleFrame();
            if (engine.Player is { Alive: true, Dying: false, State: PlayerState.STAND }) break;
        }
        Require(engine.Player is { Alive: true, State: PlayerState.STAND },
            $"Catfish startup ended in {engine.Player.State} at {engine.Player.Origin}.");
        using var package = System.IO.Compression.ZipFile.OpenRead(level);
        var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(path);
        engine.Demo.StartPartialPlayback(movie);
        var ram = movie.BizHawk!.LowRam.Span;
        RequireCameraLimits(engine.Entities.OfType<X3CameraBoundsController>().Single(), ram, 0);
        var actors = engine.Entities.OfType<PaletteAnimation>().ToArray();
        int matched = 0;
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
        {
            var row = ram.Slice(slot, 32);
            if (row[0] == 0 || row[1] != 4 || row[10] != 0x33 || row[11] is not (0x35 or 0x36)) continue;
            string program = $"animations/palette-{row[11]:X2}.json";
            var actor = actors.Single(a => a.Program == program && a.Alive && !a.MarkedToRemove);
            int start = row[11] == 0x35 ? 0x8466 : 0x8497;
            int frame = (System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - start) / 3;
            Require(actor.AnimationFrame == frame && actor.Remaining == row[19], $"Incorrect initial clock for {program}.");
            using var input = package.GetEntry(program)!.Open();
            var data = JsonSerializer.Deserialize<XSharp.Engine.Levels.PaletteAnimationData>(input)!;
            var colors = data.Frames[frame].Colors;
            for (int j = 0; j < colors.Length; j++)
            {
                var pixel = engine.ForegroundPalette.GetColor(data.FirstColor + j);
                int word = pixel.R >> 3 | (pixel.G >> 3) << 5 | (pixel.B >> 3) << 10;
                Require(word == (colors[j] & 0x7FFF), $"Color {j} not restored for {program}.");
            }
            matched++;
        }
        Require(matched == 2, "Expected two running Catfish palette programs.");
        for (int i = 0; i < 5; i++) BaseEngine.RunSingleFrame();
        Console.WriteLine("PASS Catfish palette clocks and foreground colors at movie start");
        return 0;
    }

    internal static int RunCurrentField(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var spray = engine.GetSpriteSheetByName("Current spray").GetFrameSequence("Original");
        var bubbles = engine.GetSpriteSheetByName("X3 Frost Bubble").GetFrameSequence("Original");
        Require(spray.Count == 6 && bubbles.Count == 40, "Expected both views of the six native water poses.");
        int[] bubbleTicks = [20, 25, 30, 0, 5, 10];
        for (int i = 0; i < spray.Count; i++)
            Require(ReferenceEquals(spray[i], bubbles[bubbleTicks[i]]), $"Current image {i + 7} differs from group $1A.");
        var emitter = engine.Entities.OfType<CurrentParticles>().Single();
        Require(emitter.Alive && emitter.Enabled && emitter.UpdateAfterCamera, "Inactive current particle source.");
        var fields = engine.Entities.OfType<TriggerPush>().ToArray();
        const PushExclusions excluded = PushExclusions.WallJump | PushExclusions.WallSlide | PushExclusions.GroundArmFiring;
        Require(fields.All(field => field.OnlyMoving && field.UpdateAfterCamera && field.ExcludedStates == excluded), "Unexpected current filters.");
        Require(fields.Length == 12 && fields.All(field => field.Alive), "Missing current volumes.");
        var player = engine.Player;
        player.GodMode = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        player.Origin = (2592, 640);
        engine.Camera.SetOrigin((2592, 640), false);
        BaseEngine.RunSingleFrame();
        engine.Camera.SetOrigin((2560, 640), false);
        for (int i = 0; i < 6; i++) BaseEngine.RunSingleFrame();
        engine.Camera.SetOrigin((3750, 1152), false);
        void Step(int y, int shift)
        {
            long before = fields.Sum(field => (long)field.Triggers);
            player.Origin = (3750, y);
            player.Velocity = (0, 1);
            BaseEngine.RunSingleFrame();
            Require(fields.Sum(field => (long)field.Triggers) == before + (shift == 0 ? 0 : 1),
                $"Wrong number of current activations at {y}.");
            Require(player.Origin.X == 3750 + shift && player.Velocity.X == 0 && player.ExternalVelocity == Vector.NULL_VECTOR,
                $"Current at {y} expected {shift}, got {player.Origin}, velocity {player.Velocity}.");
        }
        // Force only the emitter's admission roll. The next draw selects row 78 (14 in a single half).
        void Emit(Entity _) => engine.RNG.UpdateSeed(0x08E6);
        void Suppress(Entity _) => engine.RNG.UpdateSeed(1);
        emitter.ThinkEvent += Emit;
        Step(1087, -2);
        emitter.ThinkEvent -= Emit;
        emitter.ThinkEvent += Suppress;
        var bubble = engine.Entities.OfType<CurrentParticle>().Single(p => p.Spawning);
        var start = bubble.Origin;
        Require(start.X.Floor() == System.Math.Min(4026, engine.Camera.Right.Floor() + 16) &&
            start.Y.Floor() == 1166 && bubble.Drift == -2, $"Unexpected particle at {start}, speed {bubble.Drift}.");
        Require(player.Origin.Y >= 1088, "The entry probe did not reach the current.");
        Step(1136, -2);
        Require(bubble.Alive && bubble.Origin == start && !bubble.Visible && bubble.FrameCounter == 1,
            $"Unexpected particle initialization at {bubble.Origin}, age {bubble.FrameCounter}.");
        Step(1152, -2);
        Require(bubble.Visible && bubble.Origin == start + (-2, 0) && bubble.CurrentAnimation.CurrentFrame == 3,
            $"Unexpected first visible particle at {bubble.Origin}, age {bubble.FrameCounter}.");
        emitter.ThinkEvent -= Suppress;
        var motor = engine.Entities.OfType<Breakable>().Single(e => e.TargetName == "lower_current_motor");
        Require(motor.Alive && motor.TryResolveWeaponDamage(new("ride_armor", "punch"), 1, out var damage)
            && damage == 16 && !motor.TryResolveWeaponDamage(new("buster"), 1, out _), "Wrong current motor damage policy.");
        var layout = engine.World.ForegroundLayout;
        var cells = (from x in new[] { -32, -16, 0 }
                     from y in new[] { -32, -16, 0, 16 }
                     where x != -32 || y is -16 or 0
                     let point = motor.Origin + (x, y)
                     select (point, before: layout.GetMapFrom(point),
                         after: engine.ResolveLevelMap("ForegroundTilemap", x == 0 ? 15 + y / 16 : 0))).ToArray();
        Require(cells.Any(c => c.before != c.after), "No motor graphics to replace.");
        Vector motorOrigin = motor.Origin.RoundToFloor();
        motor.BreakInput();
        engine.EntityOutputs.Drain();
        var bursts = engine.Entities.OfType<SpriteEffect>().Where(e => e.Spawning && e.SpriteSheetName == "Explosion")
            .Select(e => e.Origin.RoundToFloor() - motorOrigin).ToArray();
        Require(bursts.SequenceEqual(new Vector[] { (-16, -16), (16, -4), (-20, 8), (24, 16) }),
            $"Wrong motor explosion offsets: {string.Join(", ", bursts)}.");
        Require(fields.Where(f => f.TargetName == "lower_current").All(f => !f.Enabled), "Motor did not disable its current.");
        for (int frame = 1; frame <= 4; frame++)
        {
            if (frame == 1)
            {
                emitter.ThinkEvent += Emit;
                Step(1151, 0);
                emitter.ThinkEvent -= Emit;
                Require(engine.Entities.OfType<CurrentParticle>().Single(p => p.Spawning).Origin.Y.Floor() == 1102,
                    "A stopped lower motor still supplied particles.");
                Require(player.Origin.Y >= 1152, "The exit probe did not cross into the disabled half.");
            }
            else if ((frame & 1) != 0) Step(1152, 0);
            else Step(1136, -2);
            foreach (var cell in cells)
                Require(layout.GetMapFrom(cell.point) == (frame < 4 ? cell.before : cell.after),
                    $"Wrong motor tile at {cell.point} after {frame} updates.");
        }
        // A movie can start between the flag write and the foreground edit.
        // Test that path and a settled import from the same intact scene.
        using var intactScene = SaveScene();
        var upper = engine.Entities.OfType<Breakable>().Single(e => e.TargetName == "upper_current_motor");
        var upperPoint = upper.Origin;
        var replacement = engine.ResolveLevelMap("ForegroundTilemap", 15);
        Require(upper.Alive && layout.GetMapFrom(upperPoint) != replacement, "Missing intact upper motor.");
        var intactTile = layout.GetMapFrom(upperPoint);
        var ram = new byte[8192];
        ram[0x1FE0] = 3;
        var restore = typeof(BaseEngine).GetMethod("RestoreX3Terrain",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .CreateDelegate<Action<ReadOnlySpan<byte>>>(engine);
        var record = ram.AsSpan(0x0D18, 64);
        record[0] = 1;
        record[1] = 4;
        record[2] = 1;
        record[5] = 0xD0;
        record[6] = 0x0F;
        record[8] = 0x60;
        record[9] = 0x04;
        record[10] = 0x1A;
        record[11] = 17;
        record[0x34] = 0x61;
        record[0x35] = 0xBF;
        record[0x36] = 3;
        restore(ram);
        Require(fields.All(f => !f.Enabled) && layout.GetMapFrom(upperPoint) == intactTile,
            "The flag must stop the upper current before its foreground changes.");
        emitter.ThinkEvent += Emit;
        Step(1136, 0);
        emitter.ThinkEvent -= Emit;
        Require(!engine.Entities.OfType<CurrentParticle>().Any(p => p.Spawning),
            "A particle spawned with both motors stopped.");
        Require(!upper.Alive && upper.RestorationUpdates == 2, "Motor countdown did not advance.");
        using var pendingScene = SaveScene();
        var bubbleIndex = bubble.Index;
        var bubbleStart = bubble.Origin;
        void FinishMotor()
        {
            for (int frame = 1; frame <= 2; frame++)
            {
                BaseEngine.RunSingleFrame();
                Require(engine.Entities[bubbleIndex] is CurrentParticle { Alive: true } particle &&
                    particle.Origin == bubbleStart + (-2 * frame, 0) && particle.CurrentAnimation.CurrentFrame == 4,
                    "A particle diverged during shutdown or save continuation.");
                var tile = engine.World.ForegroundLayout.GetMapFrom(upperPoint);
                var expected = frame == 2 ? replacement : intactTile;
                Require(tile?.ID == expected?.ID && upper.RestorationUpdates == 2 - frame,
                    $"After {frame} updates expected tile {expected?.ID}, got {tile?.ID}, remaining {upper.RestorationUpdates}.");
            }
        }
        FinishMotor();
        LoadScene(pendingScene);
        FinishMotor();
        LoadScene(intactScene);
        record.Clear();
        int hits = 0;
        upper.Broken += _ => hits++;
        restore(ram);
        Require(upper.GroupBroken && upper.MarkedToRemove && hits == 0 &&
            fields.All(f => !f.Enabled) && layout.GetMapFrom(upperPoint) == replacement,
            "The imported current motor did not immediately restore its foreground and switch off.");
        Step(1136, 0);
        Step(1152, 0);
        Require(!upper.Alive && !upper.Spawning, "Restored motor is still accepting damage.");
        // Start with just the lower motor broken. Going through death with
        // lives left must keep this flag, a new stage entry must clear it.
        LoadScene(intactScene);
        int deathCheckpoint = engine.CurrentCheckpoint.Point;
        var originalPlayer = player;
        player.GodMode = false;
        player.Lives = 2;
        player.Die();
        for (int i = 0; i < 500 && ReferenceEquals(engine.Player, originalPlayer); i++)
            BaseEngine.RunSingleFrame();
        Require(engine.Player != null && !ReferenceEquals(engine.Player, originalPlayer),
            "Player did not return through the death transition.");
        void CheckAfterLoad(bool preserve)
        {
            for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
            Require(engine.CurrentCheckpoint.Point == (preserve ? deathCheckpoint : 0),
                $"Wrong checkpoint after stage load (preserve={preserve}).");
            var motors = engine.Entities.OfType<Breakable>().Where(e => e.SpawnWithGroup).ToArray();
            Require(motors.Single(e => e.TargetName == "lower_current_motor").GroupBroken == preserve &&
                !motors.Single(e => e.TargetName == "upper_current_motor").GroupBroken,
                $"Wrong motor flags after stage load (preserve={preserve}).");
            var currents = engine.Entities.OfType<TriggerPush>().ToArray();
            Require(currents.Length == 12 && currents.All(f => f.Enabled == (!preserve || f.TargetName == "upper_current")),
                $"Wrong current activation after stage load (preserve={preserve}).");
            var foreground = engine.World.ForegroundLayout;
            Require(foreground.GetMapFrom(upperPoint)?.ID == intactTile?.ID, "Upper motor tiles changed after load.");
            foreach (var cell in cells)
                Require(foreground.GetMapFrom(cell.point)?.ID == (preserve ? cell.after : cell.before)?.ID,
                    $"Unexpected motor tile at {cell.point} after load (preserve={preserve}).");
        }
        CheckAfterLoad(true);
        engine.LoadLevel(engine.CurrentLevelDefinition, 0);
        CheckAfterLoad(false);
        // Start between the two motor allocations, well beyond the entrance.
        // The lower motor is awaiting initialization. The cursor must
        // admit only the upper one and must survive a native XSharp snapshot.
        engine.Player.GodMode = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.Player.Origin = (3750, 1152);
        engine.Camera.SetOrigin((3750, 1152), false);
        Array.Clear(ram);
        var controller = ram.AsSpan(0x1E08, 16);
        controller[0] = 1;
        controller[2] = 2;
        controller[5] = controller[8] = 0x80;
        controller[6] = 9;
        controller[9] = 2;
        controller[10] = 12;
        controller[11] = 3;
        controller[14] = 1;
        record[0] = 1;
        record[4] = 128;
        record[10] = 0x1A;
        record[11] = 18;
        restore(ram);
        using var partialGroup = SaveScene();
        void FinishGroup()
        {
            var lower = engine.Entities.OfType<Breakable>().Single(b => b.TargetName == "lower_current_motor");
            var next = engine.Entities.OfType<Breakable>().Single(b => b.TargetName == "upper_current_motor");
            Require(lower.Spawning && !lower.Alive &&
                !next.Alive && !next.Spawning, "Incorrect motor state before the second admission.");
            BaseEngine.RunSingleFrame();
            Require(next.Spawning && lower.Alive && lower.Health == 15, "The imported entrance lost its next row.");
            BaseEngine.RunSingleFrame();
            Require(next.Alive && next.Health == 15 && lower.Health == 15, "The imported motor group did not finish.");
        }
        FinishGroup();
        LoadScene(partialGroup);
        FinishGroup();
        Console.WriteLine("PASS X3 currents, group cursor, motor import, save continuation, death and fresh stage entry");
        return 0;

        MemoryStream SaveScene()
        {
            var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream, Encoding.UTF8, true);
            engine.Serialize(writer);
            return stream;
        }

        void LoadScene(MemoryStream stream)
        {
            stream.Position = 0;
            using var reader = new BinaryReader(stream, Encoding.UTF8, true);
            engine.Deserialize(reader);
            player = engine.Player;
            fields = engine.Entities.OfType<TriggerPush>().ToArray();
            upper = engine.Entities.OfType<Breakable>().Single(e => e.TargetName == "upper_current_motor");
            layout = engine.World.ForegroundLayout;
            replacement = engine.ResolveLevelMap("ForegroundTilemap", 15);
            Require(layout.GetMapFrom(upperPoint)?.ID == intactTile?.ID, "Loading a state did not restore the intact motor.");
        }
    }

    internal static int RunDebrisMaterial(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var debris = engine.Entities.OfType<DebrisMaterial>().Single();
        Require(debris.Material == 4, "Unexpected X2/06 checkpoint material.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        void Step(int y, int expected)
        {
            engine.Camera.SetOrigin((4230, y), false);
            engine.Player.Origin = (4230, y);
            BaseEngine.RunSingleFrame();
            Require(debris.Material == expected, $"Expected material {expected} at Y={y}, got {debris.Material}.");
        }
        // Enter through the streamed camera columns before crossing the line.
        for (int x = 3968; x < 4230; x += 8)
        {
            engine.Camera.SetOrigin((x, 960), false);
            engine.Player.Origin = (x, 960);
            BaseEngine.RunSingleFrame();
        }
        Require(engine.Entities.OfType<XSharp.Engine.Entities.Triggers.PlayerCrossingTrigger>()
            .Any(t => t.Alive && t.Origin == new Vector(4230, 944)), "Debris boundary was not streamed.");
        Step(960, 4);
        Step(944, 4);
        Step(943, 6);
        Step(944, 4);
        Console.WriteLine("PASS checkpoint material and two-way X2/06 debris crossing");
        return 0;
    }

    internal static int RunCheckpointBackground(BaseEngine engine)
    {
        for (int i = 0; i < 10; i++) BaseEngine.RunSingleFrame();
        var follow = engine.Entities.OfType<BackgroundFollow>().Single();
        var point = engine.CurrentCheckpoint;
        var expected = point.Scroll switch
        {
            0 => BackgroundFollowMode.Half,
            12 => BackgroundFollowMode.HalfX,
            14 => BackgroundFollowMode.Full,
            16 => BackgroundFollowMode.Hold,
            _ => throw new InvalidDataException($"Unexpected scroll program {point.Scroll}.")
        };
        Require(follow.Alive && follow.Mode == expected && follow.Offset == point.ForceBackground,
            $"Unexpected follow mode {follow.Mode} or offset {follow.Offset} for checkpoint {point.Point}.");
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var start = point.CameraPos;
        for (int step = 0; step <= 12; step++)
        {
            Vector pos = start + new Vector(step, step);
            engine.Camera.SetOrigin(pos + new Vector(128, 128), false);
            BaseEngine.RunSingleFrame();
            Vector target = expected == BackgroundFollowMode.Hold ? point.BackgroundPos :
                point.ForceBackground + new Vector(expected == BackgroundFollowMode.Full ? pos.X.Floor() : pos.X.Floor() >> 1,
                    expected == BackgroundFollowMode.Half ? pos.Y.Floor() >> 1 : pos.Y.Floor());
            Require(follow.BackgroundCameraPosition == target,
                $"At {engine.Camera.LeftTop} expected {target}, got {follow.BackgroundCameraPosition}.");
        }
        Console.WriteLine($"PASS: checkpoint {point.Point} tracks {expected} with {follow.Offset}");
        return 0;
    }

    internal static void PrepareSceneryPlayer(BaseEngine engine)
    {
        for (int i = 0; i < 600 && (!engine.Player.Alive || engine.Player.PlayerSpawning); i++) BaseEngine.RunSingleFrame();
        Require(engine.Player.Alive && !engine.Player.PlayerSpawning, "Player did not finish entering the stage.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Velocity = default;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
    }

    internal static int RunX1SceneryBackground(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && engine.CurrentStage is 5 or 6,
            "Expected Storm Eagle or Spark Mandrill.");
        PrepareSceneryPlayer(engine);
        bool airport = engine.CurrentStage == 5;
        bool upper = airport && engine.CurrentCheckpoint.Point == 1;
        (int x, int y) = airport ? upper ? (3440, 128) : (576, 1280) : (3008, 640);
        var follow = engine.Entities.OfType<BackgroundFollow>().Single();
        var marker = engine.Entities.OfType<BackgroundTransition>().Single(m => m.Origin == new Vector(x, y));
        var expected = airport ? upper ? BackgroundFollowMode.Hold : BackgroundFollowMode.HalfX : BackgroundFollowMode.Half;
        Require(follow.Mode == expected && follow.BackgroundVisible, $"Wrong initial background mode {follow.Mode}.");
        // The upper entrance shares the starting column with a separate palette event.
        if (upper)
        {
            Require(marker.Alive && follow.BackgroundCameraPosition == new Vector(768, 0),
                "Upper entrance restarted the page rise on spawn.");
            engine.Player.Origin = (x, 1280);
            BaseEngine.RunSingleFrame();
            Require(follow.Mode == BackgroundFollowMode.HalfX, "The return crossing did not restore half-X tracking.");
        }
        else
        {
            engine.Camera.SetOrigin((x - 129, y), false);
            engine.Player.Origin = (x - 129, y);
            BaseEngine.RunSingleFrame();
            engine.Camera.SetOrigin((x - 128, y), false);
            engine.Player.Origin = (x, y);
            for (int tick = 0; tick < 4; tick++) BaseEngine.RunSingleFrame();
            Require(marker.Alive && follow.Mode == expected && follow.BackgroundVisible,
                $"Wrong initial crossing at {marker.Origin}, active {marker.Alive}, mode {follow.Mode}.");
        }
        engine.Player.Origin = (x, airport ? 1279 : 768);
        BaseEngine.RunSingleFrame();
        return CheckPageRises(engine, marker.Origin, BackgroundBandMode.Vertical, airport ? 1280 : 768,
            airport ? 1024 : 0, airport ? 0 : 1024, airport);
    }

    internal static int RunDesertBackground(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2 && engine.CurrentStage == 7,
            "Expected Overdrive Ostrich.");
        PrepareSceneryPlayer(engine);
        BackgroundFollow Follow() => engine.Entities.OfType<BackgroundFollow>().Single();
        var point = engine.CurrentCheckpoint;
        var mode = point.Point == 2 ? BackgroundFollowMode.Hold : BackgroundFollowMode.Half;
        Require(Follow().Alive && Follow().Mode == mode && Follow().BackgroundVisible,
            $"Background at checkpoint {point.Point} started in {Follow().Mode}.");
        if (mode == BackgroundFollowMode.Hold)
            Require(Follow().BackgroundCameraPosition == new Vector(256, 256), "The held page drifted on spawn.");

        // Admit the actual row at the camera's right edge, then stay in its rise band.
        (int x, int y) = point.Point switch { 0 => (1536, 4784), 1 => (1696, 5312), _ => (6112, 384) };
        engine.Camera.SetOrigin((x - 129, y), false);
        engine.Player.Origin = (x - 129, y);
        BaseEngine.RunSingleFrame();
        engine.Camera.SetOrigin((x - 128, y), false);
        engine.Player.Origin = (System.Math.Max(x, 1600), y);
        for (int i = 0; i < 8 && Follow().BackgroundVisible; i++) BaseEngine.RunSingleFrame();
        return CheckPageRises(engine, (x, y), x == 6112 ? BackgroundBandMode.Vertical : BackgroundBandMode.Horizontal,
            x == 6112 ? 256 : 1152, 0, 256, false);
    }

    private static int CheckPageRises(BaseEngine engine, Vector origin, BackgroundBandMode axis,
        int minimumY, int pageX, int pageY, bool visibleDuringRise)
    {
        BackgroundFollow Follow() => engine.Entities.OfType<BackgroundFollow>().Single();
        BackgroundTransition Marker() => engine.Entities.OfType<BackgroundTransition>().Single(m => m.Origin == origin);
        Require(Marker().Alive && Follow().BackgroundVisible == visibleDuringRise &&
            Follow().BackgroundCameraPosition == new Vector(pageX, pageY),
            $"Missing first page from {origin}, camera {engine.Camera.LeftTop}, player {engine.Player.Origin}, " +
            $"marker active {Marker().Alive}, background {Follow().BackgroundCameraPosition}.");
        void Advance(int first, int last)
        {
            for (int tick = first; tick <= last; tick++)
            {
                BaseEngine.RunSingleFrame();
                int step = tick % 17;
                var expected = new Vector(pageX + (tick < 17 ? 0 : 256), pageY + (step == 0 ? 0 : 256 - 16 * (step - 1)));
                Require(Follow().BackgroundVisible == (visibleDuringRise || tick == 34) && Follow().BackgroundCameraPosition == expected,
                    $"Background at {tick} was {Follow().BackgroundCameraPosition}, expected {expected}.");
            }
        }
        Advance(1, 9);
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        Advance(10, 34);
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(Marker().BandMode == axis && Marker().MinimumY == minimumY && Marker().HideDuringRise != visibleDuringRise,
            "Lost transition settings on restore.");
        Advance(10, 34);
        Console.WriteLine($"PASS: entrance {origin}, both rises, 25 restored updates.");
        return 0;
    }

    internal static int RunFortressPlatforms(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var script = engine.Entities.OfType<LogicScript>().Single(s => s.TargetName == "$level.crossings");
        int count = engine.Entities.OfType<PathPlatformPoint>().Count();
        Require(count is 7 or 3, $"Unexpected fortress point count {count}.");
        int left = count == 7 ? 1024 : 208, right = count == 7 ? 1920 : 1024;
        void Step(int x)
        {
            int y = count == 7 ? Math.Clamp(3456 - x, 1920, 2432) : 1664;
            engine.Camera.SetOrigin((x, y), false);
            engine.Player.Origin = (x, y);
            BaseEngine.RunSingleFrame();
            Require(script.LastError == null, $"Fortress script error at {x}: {script.LastError}");
            if (Math.Abs(x - left) < 12 || Math.Abs(x - right) < 12) return;
            var platforms = engine.Entities.OfType<PathPlatform>().Where(p => p.Alive && !p.MarkedToRemove).ToArray();
            int expected = x >= left && x < right ? count : 0;
            Require(platforms.Length == expected, $"At {x},{y} expected {expected} platforms, found {platforms.Length}.");
            Require(platforms.All(p => p.CurrentAnimation != null && p.CollisionData == XSharp.Engine.Collision.CollisionData.SOLID),
                "Fortress platform is missing animation or collision.");
            Require(platforms.All(p => p.CurrentAnimation.DrawBox.Top == p.Hitbox.Top),
                "Platform deck and collision surface are misaligned.");
        }
        for (int x = 128; x <= right + 224; x += 4) Step(x);
        for (int x = right + 224; x >= 128; x -= 4) Step(x);
        Console.WriteLine($"PASS {count} fortress platforms on both crossing directions.");
        return 0;
    }

    internal static int RunAirportPlatforms(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var script = engine.Entities.OfType<LogicScript>().Single(s => s.TargetName == "$level.crossings");
        Require(engine.Entities.OfType<PathPlatformPoint>().Count() == 22, "Missing airport platform points.");
        void Step(int x, int y)
        {
            engine.Camera.SetOrigin((x, y), false);
            engine.Player.Origin = (x, y);
            BaseEngine.RunSingleFrame();
            Require(script.LastError == null, $"Airport script error at {x}: {script.LastError}");
            if (x % 16 != 8) return;
            int expected = x >= 256 && x < 944 ? 10 : x >= 1600 && x < 3424 ? 12 : 0;
            var active = engine.Entities.OfType<PathPlatform>().Where(p => p.Alive && !p.MarkedToRemove).ToArray();
            if (active.Length != expected)
            {
                foreach (var l in engine.Console.Lines.TakeLast(10)) Console.WriteLine(l.Text);
                foreach (var e in engine.Entities.Where(e => e.TargetName?.StartsWith("crossing") == true))
                    Console.WriteLine($"{e.TargetName} {e.Origin} alive={e.Alive} spawning={e.Spawning}");
                Console.WriteLine($"pending={engine.EntityOutputs.PendingCount} script={script.Alive} camera={engine.Camera.LeftTop} player={engine.Player.Origin}");
            }
            Require(active.Length == expected, $"At {x},{y} expected {expected} platforms, found {active.Length}.");
            Require(active.All(p => p.CurrentAnimation != null), "Missing platform animation.");
        }
        // Follow the climb from checkpoint zero so the camera scans each entering band.
        static int Height(int x) => x <= 512 ? 1664 : x <= 896 ? 1664 - 2 * (x - 512)
            : x <= 1152 ? 896 : Math.Max(640, 896 - (x - 1152));
        for (int x = 128; x <= 3616; x += 4) Step(x, Height(x));
        for (int x = 3616; x >= 128; x -= 4) Step(x, Height(x));
        for (int x = 128; x <= 560; x += 4) Step(x, 1664);
        var carrier = engine.Entities.OfType<PathPlatform>().Single(p => p.Parent.Origin == new Vector(560, 1504));
        var player = engine.Player;
        player.NoClip = false;
        player.Velocity = default;
        player.Origin = new Vector(carrier.Origin.X, carrier.Hitbox.Top - (player.CollisionBox.Bottom - player.Origin.Y));
        engine.Camera.SetOrigin(carrier.Origin, false);
        for (int i = 0; i < 8; i++) BaseEngine.RunSingleFrame();
        var start = player.Origin;
        for (int i = 0; i < 16; i++) BaseEngine.RunSingleFrame();
        Require(player.Landed && player.Origin == start + new Vector(0, -16),
            $"Rider at {player.Origin}, start {start}, deck {carrier.Hitbox.Top}, landed {player.Landed}.");
        Console.WriteLine("PASS airport platform groups, reverse crossings and rider transport.");
        return 0;
    }

    internal static int RunFortressBlend(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var blend = engine.Entities.OfType<ForegroundBlend>().Single();
        Require(blend.BlendUpperBackground && !blend.Active, "Unexpected fortress blend at entry.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        void Step(int x, int y)
        {
            engine.Camera.SetOrigin((x, y), false);
            engine.Player.Origin = (x, y);
            BaseEngine.RunSingleFrame();
        }
        for (int i = 0; i < 4; i++) Step(1680, 672);
        Require(blend.Active, "Camera lock failed to enable background composition.");
        blend.Active = false;
        Step(1680, 672);
        Require(blend.Active, "The lock must reapply the effect on continued contact.");
        for (int x = 1680; x <= 3040; x += 8)
        {
            Step(x, 624);
            Require(blend.Active == (x < 2816), $"Wrong blend state on forward crossing at {x}.");
        }
        for (int x = 3040; x >= 2600; x -= 8)
        {
            Step(x, 624);
            Require(blend.Active == (x < 2816), $"Wrong blend state on backward crossing at {x}.");
        }
        Console.WriteLine("PASS fortress camera lock, repeated contact and both blend crossings.");
        return 0;
    }

    internal static int RunForegroundBlend(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var blend = engine.Entities.OfType<ForegroundBlend>().Single();
        Require(blend.Alive && !blend.Active, "Unexpected initial foreground blend.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        void Step(int x)
        {
            engine.Camera.SetOrigin((x, 384), false);
            engine.Player.Origin = (x, 384);
            BaseEngine.RunSingleFrame();
            Require(blend.Active == (x >= 5184 && x < 6976),
                $"Wrong foreground blend at {x}, player {engine.Player.Origin}, camera {engine.Camera.LeftTop}.");
        }
        for (int x = 4800; x <= 7296; x += 8) Step(x);
        for (int x = 7296; x >= 4800; x -= 8) Step(x);
        Console.WriteLine("PASS: X1 stage 02 foreground transitions in both directions");
        return 0;
    }

    internal static int RunSceneTransfer(BaseEngine engine)
    {
        var line = engine.Entities.OfType<XSharp.Engine.Entities.Triggers.SceneTransferTrigger>().Single();
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.CameraConstraintsBox = new Box(7936, 1280, 256, 6880);
        for (int top = 1280; top <= 1600; top += 4)
        {
            engine.Camera.SetOrigin((8064, top + 128), false);
            player.Origin = (8064, top + 110);
            BaseEngine.RunSingleFrame();
        }
        Require(line.Alive, $"Missing shaft crossing at {line.Origin}, camera {engine.Camera.LeftTop}.");
        player.Origin = (8064, 1712);
        BaseEngine.RunSingleFrame();
        Require(engine.Camera.LeftTop == new Vector(256, 2048) && player.Origin == new Vector(384, 2160),
            $"Unexpected shaft transfer to {player.Origin}, camera {engine.Camera.LeftTop}.");
        Require(engine.CurrentCheckpoint.Point == 1 && line.KilledOnOffscreen,
            $"Unexpected checkpoint {engine.CurrentCheckpoint.Point} or stale crossing.");
        Console.WriteLine("PASS: scene transfer from X1 stage 03 checkpoint 1");
        return 0;
    }

    internal static int RunBackgroundCrossing(BaseEngine engine, bool skip, Action<XSharp.Engine.Keys> input)
    {
        Require(engine.CurrentStage == 0 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3,
            "Expected X3 intro from checkpoint 0.");
        var intro = engine.Entities.OfType<CameraIntro>().Single();
        int startup = 0, steps = 0;
        while (!intro.Playing && startup++ < 300)
            BaseEngine.RunSingleFrame();
        Require(intro.Playing && engine.Camera.LeftTop == new Vector(258, 256), "Missing first pre-READY camera step.");
        steps = 1;
        while (intro.Playing && steps < 1153)
        {
            Require(!engine.Player.Alive && engine.CurrentCheckpoint.Point == 0, "Premature player spawn or checkpoint change.");
            if (skip && steps == 10) input(XSharp.Engine.Keys.START);
            BaseEngine.RunSingleFrame();
            input(XSharp.Engine.Keys.NONE);
            steps++;
            if (intro.Playing)
                Require(engine.Camera.LeftTop == new Vector(256 + 2 * steps, 256),
                    $"Unexpected camera at step {steps}: {engine.Camera.LeftTop}.");
        }
        Require(steps == (skip ? 11 : 1152) && engine.CurrentCheckpoint.Point == 1 &&
            engine.Camera.LeftTop == new Vector(2560, 1024), $"Intro handoff at {steps}, camera {engine.Camera.LeftTop}.");
        for (int i = 0; i < 250; i++) BaseEngine.RunSingleFrame();
        Require(engine.Player.Alive && engine.Player.Landed && engine.Player.CollisionBox.Bottom == 1215,
            $"Landing failed at {engine.Player.Origin}, foot {engine.Player.CollisionBox.Bottom}, HP {engine.Player.Health}.");
        BackgroundFollow Driver() => engine.Entities.OfType<BackgroundFollow>().Single();
        var line = engine.Entities.OfType<XSharp.Engine.Entities.Triggers.BackgroundScrollTrigger>()
            .Single(t => t.Origin == new Vector(3392, 1376));
        Require(Driver().Mode == BackgroundFollowMode.HalfX && Driver().Offset == new Vector(-512, 0),
            $"Wrong initial follow state {Driver().Mode} {Driver().Offset}.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.Player.Velocity = default;
        // Enter the event column with the camera's leading edge before centering it.
        engine.Camera.SetOrigin((3264, 1376), false);
        void Move(int y)
        {
            engine.Player.Origin = (3392, y);
            BaseEngine.RunSingleFrame();
        }
        for (int i = 0; i < 6; i++) Move(1375);
        Require(line.Alive, $"Missing crossing at {line.Origin}, camera {engine.Camera.LeftTop}, player {engine.Player.Origin}.");
        engine.Camera.SetOrigin((3392, 1376), false);
        Move(1376);
        Require(Driver().Offset == new Vector(-256, -768) && Driver().Mode == BackgroundFollowMode.HalfX,
            $"Wrong forward offset {Driver().Offset} at {engine.Player.Origin}.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        Vector[] Return()
        {
            var positions = new Vector[32];
            for (int i = 0; i < positions.Length; i++)
            {
                Move(1375);
                Require(Driver().Offset == new Vector(-512, 0), "Reverse crossing was lost.");
                positions[i] = Driver().BackgroundCameraPosition;
            }
            return positions;
        }
        var expected = Return();
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(expected.SequenceEqual(Return()), "Background diverged after restoring a crossing.");
        Console.WriteLine(JsonSerializer.Serialize(new { backgroundCrossing = true, steps, skip, snapshotFrames = expected.Length, muted = true }));
        return 0;
    }

    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentStage == 8 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2, "Expected the regenerated Gator map.");
        var scroll = engine.Entities.OfType<BackgroundScroll>().Single();
        var shake = engine.Entities.OfType<ScreenShake>().Single();
        foreach (var enemy in engine.Entities.OfType<Enemy>().ToArray()) { enemy.SpawnOnNear = enemy.Respawnable = false; enemy.Kill(); }
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Origin = new(128, 650); engine.Player.Velocity = Vector.NULL_VECTOR;
        engine.Camera.FocusOn = null!; engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin(new(128, 624), false);
        var animation = engine.Entities.OfType<PaletteAnimation>().First(a => a.Program.EndsWith("22.json"));
        if (!animation.Alive && !animation.Spawning) animation.Spawn();
        for (int i = 0; i < 4; i++) Tick();
        var colors = new HashSet<string>(); int pulses = 0;
        for (int i = 0; i < 160; i++)
        {
            var before = scroll.BackgroundCameraPosition; var camera = engine.Camera.Origin;
            Tick();
            Require(scroll.BackgroundCameraPosition.X == (before.X + 1) % 8192, "Background lost its own horizontal clock.");
            Require(engine.Camera.Origin == camera, "Presentation shake moved the tracking camera.");
            Require(scroll.BackgroundCameraPosition.Y == engine.Camera.Top.Floor() / 2,
                $"Wrong vertical background parallax: scroll={scroll.BackgroundCameraPosition}, cameraTop={engine.Camera.Top}, scale={scroll.CameraScale}, speed={scroll.Speed}, initial={scroll.InitialScroll}.");
            Require(shake.CameraShakeOffset.X is var x && (x == 0 || x == 2) && shake.CameraShakeOffset.Y == 0, "Wrong native shake offset.");
            if (shake.CameraShakeOffset.X == 2) pulses++;
            colors.Add(Palette());
        }
        Require(pulses > 0 && colors.Count > 1, "Native shake or palette animation never ran.");
        var active = ActiveAnimation();
        var savedClock = (active.AnimationFrame, active.Remaining);
        string savedPalette = Palette();
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var first = Observe(80); snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        // A paused presentation can draw this state before another controller update.
        var restored = ActiveAnimation();
        Require((restored.AnimationFrame, restored.Remaining) == savedClock, "Snapshot restore advanced the palette clock.");
        Require(Palette() == savedPalette, "Snapshot restore lost the visible palette before the first update.");
        Require(first.SequenceEqual(Observe(80)), "Scroll/palette/shake/RNG failed full snapshot continuation.");
        Console.WriteLine(JsonSerializer.Serialize(new { levelAnimation = true, palette = true, backgroundScroll = true,
            foregroundOnlyShake = !shake.AffectBackground, snapshotFrames = 80, noRom = engine.ROMPath == null, muted = true }));
        return 0;

        void Tick() => BaseEngine.RunSingleFrame();
        PaletteAnimation ActiveAnimation() => engine.Entities.OfType<PaletteAnimation>()
            .First(a => a.Alive && !a.MarkedToRemove && a.Program.EndsWith("22.json"));
        string Palette() => string.Join(',', Enumerable.Range(48, 16).Select(i => engine.ForegroundPalette.GetColor(i).ToBgra()));
        string[] Observe(int count)
        {
            var result = new string[count];
            for (int i = 0; i < count; i++)
            {
                Tick(); var currentScroll = engine.Entities.OfType<BackgroundScroll>().Single();
                var currentShake = engine.Entities.OfType<ScreenShake>().Single();
                var currentAnimation = ActiveAnimation();
                result[i] = $"{currentScroll.BackgroundCameraPosition}:{currentShake.CameraShakeOffset}:{currentAnimation.AnimationFrame}:{currentAnimation.Remaining}:{engine.RNG.Value}:{Palette()}";
            }
            return result;
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
