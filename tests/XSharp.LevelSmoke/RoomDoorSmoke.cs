using System.Reflection;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class RoomDoorSmoke
{
    internal static void CheckStandardClosing(BaseEngine engine)
    {
        var sheet = engine.GetSpriteSheetByName("BoosDoor");
        var closing = sheet.GetFrameSequence("Closing");
        int expected = engine.CurrentGame == OriginalGame.X1 ? 85 : 52;
        if (closing.Count != expected)
            throw new InvalidOperationException($"{engine.CurrentGame}/{engine.CurrentStage:D2} expected {expected} closing ticks, got {closing.Count}.");

        var opening = sheet.GetFrameSequence("Opening");
        if (engine.CurrentGame == OriginalGame.X1)
        {
            var crossing = sheet.GetFrameSequence("PlayerCrossing")[0];
            for (int i = 0; i < 17; i++)
                if (closing[i] != crossing)
                    throw new InvalidOperationException($"X1 crossing pose ended early at tick {i}.");

            // First tick of each pose after the initial hold, in the original X1 sheet.
            (int Tick, int Left)[] changes = [
                (17, 288), (21, 256), (25, 192), (27, 224), (31, 192), (33, 64),
                (49, 96), (53, 128), (57, 160), (61, 64), (65, 96), (69, 128),
                (73, 160), (77, 192), (79, 224), (83, 192)
            ];
            for (int i = 17, pose = 0; i < closing.Count; i++)
            {
                if (pose + 1 < changes.Length && changes[pose + 1].Tick == i)
                    pose++;
                if (closing[i].SourceBox.Left != changes[pose].Left)
                    throw new InvalidOperationException($"X1 incorrect closing pose at tick {i}.");
            }
        }
        else
        {
            for (int i = 0; i < closing.Count; i++)
                if (closing[i].SourceBox.Left != opening[opening.Count - 1 - i].SourceBox.Left)
                    throw new InvalidOperationException($"{engine.CurrentGame} incorrect closing pose at tick {i}.");
        }
    }

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool floor = engine.CurrentGame == OriginalGame.X2;
        var player = engine.Player;
        var camera = engine.Camera;
        engine.PlayerGodMode = true;
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => { if (cue.Game == engine.CurrentGame) sounds.Add(cue.Command); };
        var doors = engine.Entities.OfType<BossDoor>().Where(d => floor
            ? d.Orientation == BossDoorOrientation.HORIZONTAL : d.Style == BossDoorStyle.Room).OrderBy(d => (int)d.Origin.X).ToArray();
        int[] counts = [1, 4, 2, 3, 4, 2, 3, 3, 4];
        if (doors.Length != counts[engine.CurrentStage])
            throw new InvalidOperationException($"Unexpected number of room doors {doors.Length}.");

        foreach (var door in doors)
        {
            int frame = 0;
            bool arrived = false;
            DoorReplay? replay = null;
            var origin = door.Origin;
            Require(!door.StartBossBattle && door.State == BossDoorState.READY && door.Enabled, "Missing dormant door");
            CheckPanels(door.ClosingMaps);
            var start = floor ? origin - (0, 64) : origin - (40, 6);
            player.Origin = start;
            player.Velocity = Vector.NULL_VECTOR;
            // Approaching from checkpoint zero by teleport skips the preceding
            // lock triggers. Establish the source room before handing back control.
            int left = floor ? 7176 : (int)origin.X + 8 - (int)camera.Width;
            int top = floor ? 544 : ((int)origin.Y / 256) * 256;
            var area = new Box(left, top, camera.Width, camera.Height);
            engine.SetCameraConstraints(origin, Array.Empty<Vector>(),
                new XSharp.Engine.Entities.CameraConstraintRequest(area.Left, area.Right, area.Top, area.Bottom,
                    XSharp.Engine.Entities.CameraConstraintEdges.Left | XSharp.Engine.Entities.CameraConstraintEdges.Right |
                    XSharp.Engine.Entities.CameraConstraintEdges.Top | XSharp.Engine.Entities.CameraConstraintEdges.Bottom));
            camera.FocusOn = player;
            camera.SetOrigin((left + 128, top + 128), false);
            // Leave earlier doors as the no-barrier control. The last X3 door
            // also restores a save made while all ordinary sprites are frozen.
            bool withBarrier = engine.CurrentGame == OriginalGame.X3 && door == doors[^1];
            if (withBarrier)
            {
                engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3, engine.CurrentStage % 2 == 0));
                const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
                typeof(Player).GetMethod("ApplyArmorDamage", flags)!.Invoke(player, [(FixedSingle)8]);
                typeof(Player).GetMethod("RecoverBodyBarrier", flags)!.Invoke(player, null);
            }
            sounds.Clear();
            input(floor ? Keys.NONE : Keys.RIGHT);
            try { Until(() => door.State == BossDoorState.OPENING, 90); }
            finally { input(Keys.NONE); }
            int activation = frame;
            var entrySpeed = player.Velocity.X;
            Require(player.CrossingBossDoor && player.InputLocked && sounds.Contains(0x36), "Missing lock or opening cue");
            CheckPanels(door.OpeningMaps);
            var entry = player.Origin;
            Until(() => door.State == BossDoorState.OPEN, 120);
            int opened = frame;
            Require(player.Origin == entry, "Player moved during opening");
            var speed = FixedSingle.FromSubpixels(floor ? 192 : 116);
            var motion = floor ? new Vector(0, speed) : new Vector(speed, 0);
            do
            {
                if (door == doors[^1] && frame == opened + 24)
                    replay = new DoorReplay(engine, door);
                var before = player.Origin;
                bool finalStep = (floor ? camera.Top : camera.Left) == (floor ? origin.Y : origin.X) + 8;
                Require((floor ? player.Velocity.Y : player.Velocity.X) == speed, "Incorrect crossing speed");
                Tick();
                if (withBarrier)
                {
                    var shield = engine.Entities.OfType<X3BodyBarrierEffect>().Single(e => e.Alive);
                    Require(shield.PixelOrigin == player.PixelOrigin && shield.Parent == player,
                        $"Barrier left at {shield.Origin} during crossing");
                }
                Require(player.Origin == before + motion, $"Incorrect crossing displacement from {before}, expected {motion}");
                Require((door.State == BossDoorState.CLOSING) == finalStep, "Incorrect scroll equality handoff");
            } while (door.State == BossDoorState.OPEN && frame - opened < 330);
            Require(door.State == BossDoorState.CLOSING, "Timed out during crossing");
            int closing = frame;
            arrived = true;
            var closingX = player.Origin.X;
            Require((floor ? camera.Top : camera.Left) == (floor ? origin.Y : origin.X) + 8, "Wrong scroll target");
            CheckPanels(door.OpeningMaps);
            Until(() => door.State == BossDoorState.READY, 120);
            int closed = frame;
            CheckPanels(door.ClosingMaps);
            Require(player.Origin.X == closingX, "Restoring speed added a horizontal step while closing");
            if (!floor && door.PostCloseHoldFrames > 0)
            {
                var heldAt = player.Origin;
                for (int i = 0; i < door.PostCloseHoldFrames; i++)
                {
                    Require(player.InputLocked && player.CrossingBossDoor && player.Velocity.X == entrySpeed,
                        "The room exit must restore speed while holding input");
                    Tick();
                    Require(player.Origin == heldAt, "Stored speed displaced the held player");
                }
                Require(!player.CrossingBossDoor, "Post-close control was not released");
            }
            else
                Until(() => !player.CrossingBossDoor, 260);
            Require(player.Origin.X > origin.X || floor, "Player stayed outside");
            Require(engine.CameraConstraintsBox.Width >= camera.Width, "Collapsed camera bounds");
            Console.WriteLine(JsonSerializer.Serialize(new { origin = origin.ToString(), activation, opening = opened - activation,
                travel = closing - opened, close = closed - closing, hold = frame - closed, sounds }));
            Require(opened - activation == (floor ? 52 : 92) && closed - closing == (floor ? 82 : 93), "Incorrect animation length");
            Require(frame - closed == door.PostCloseHoldFrames && !player.InputLocked && !engine.BossBattle, "Unexpected handoff");
            Require(floor ? sounds.Contains(0x37) : sounds.Count(c => c == 0x36) == 2, "Missing closing cue");
            Require(!door.Enabled && !camera.NoConstraints && camera.FocusOn == player, "Door or camera still active");

            // Some doors release focus after the last player update of the frame.
            // Keep observing through the next limit publication as well.
            for (int i = 0; i < 12; i++) Tick();
            if (door == doors[^1])
            {
                Require(replay != null, "Missing mid-scroll snapshot");
                replay!.Verify(engine);
            }

            void CheckPanels(ushort[] ids)
            {
                Require(ids?.Length == 6, "Missing panel IDs");
                for (int i = 0; i < 6; i++)
                {
                    var point = origin + (floor ? new Vector((i % 3 - 1) * 16, i / 3 * 16) : new Vector(i / 3 * 16, (i % 3 - 1) * 16));
                    Require(engine.World.ForegroundLayout.GetMapFrom(point)?.ID == engine.ResolveLevelMap("ForegroundTilemap", ids![i]).ID,
                        $"Wrong foreground map in panel {i}");
                }
            }

            void Tick()
            {
                BaseEngine.RunSingleFrame();
                frame++;
                replay?.Record(engine);
                if (arrived)
                    Require((floor ? camera.Top : camera.Left) >= (floor ? origin.Y : origin.X) + 8,
                        "Camera returned to the previous room after crossing");
                if (Environment.GetEnvironmentVariable("XSHARP_TRACE_DOORS") == "1" &&
                    (frame <= 5 || frame % 20 == 0 || door.State == BossDoorState.READY))
                    Console.WriteLine($"{frame}: {door.State} {player.Origin} {player.Velocity} cam={camera.LeftTop} bounds={engine.CameraConstraintsBox}");
            }

            void Until(Func<bool> condition, int budget)
            {
                while (!condition() && budget-- > 0) Tick();
                Require(condition(), "Timed out");
            }

            void Require(bool ok, string message)
            {
                if (!ok)
                    throw new InvalidOperationException($"{message}. Door={origin}/{door.State}, frame={frame}, player={player.Origin}, " +
                        $"velocity={player.Velocity}, camera={camera.LeftTop}, sounds={string.Join(',', sounds)}.");
            }
        }
        Console.WriteLine(JsonSerializer.Serialize(new { roomDoors = true, count = doors.Length }));
        return 0;
    }
}
