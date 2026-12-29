using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class HornetCheckpointSmoke
{
    internal static void Run(BaseEngine engine, Action<Keys> input)
    {
        // The regular door checks reposition X between doors. Keep the entrance
        // programs alive here and let the camera admit each subsequent event.
        input(Keys.NONE);
        engine.LoadLevel(engine.CurrentLevelDefinition, 0);
        for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        var camera = engine.Camera;
        var follow = engine.Entities.OfType<BackgroundFollow>().Single();
        var doors = engine.Entities.OfType<BossDoor>().Where(d => d.Style == BossDoorStyle.Room)
            .OrderBy(d => d.Origin.X.Floor()).Take(2).ToArray();
        var entrance = engine.Entities.OfType<PaletteAnimation>().Where(p => p.Alive && p.Origin.X == 384).ToArray();
        Check(entrance.Length == 3 && entrance.All(p => p.Remaining > 0), "Missing entrance programs");
        Check(engine.CurrentCheckpoint.Point == 0 && follow.Offset == new Vector(-640, 0), "Wrong starting point");
        engine.PlayerGodMode = true;
        // Start one camera band before the first door approach marker at X=2512.
        player.Origin = (2400, 1425);
        player.Velocity = default;
        engine.SetCameraConstraints(player.Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(2240, 2560, 1280, 1504, CameraConstraintEdges.Left |
                CameraConstraintEdges.Right | CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
        camera.FocusOn = player;
        camera.SetOrigin((2368, 1408), false);
        Walk(2656);
        Check(!doors[0].Enabled && doors[1].Enabled && camera.Left == 2560 &&
            engine.ObjectTile == 4 && engine.Palette == 0, "First door failed to hand off");
        RoomDoorSmoke.ClearEncounter(engine, requireProjection: true);
        Walk(2752);
        Check(engine.Palette == 1 && follow.Offset == new Vector(-640, 0), "Wrong interior palette or offset");
        Walk(2864);
        Check(!doors[1].Enabled && !player.CrossingBossDoor && !player.InputLocked && camera.Left == 2816 &&
            follow.Offset == new Vector(-512, -32), "Wrong exit scroll or background");
        Walk(2920);
        Check(engine.ObjectTile == 5 && engine.Palette == 1 && engine.CurrentCheckpoint.Point == 0,
            "Object, palette and checkpoint events were conflated");
        Walk(3000);
        CheckExit();
        var colors = Colors();

        // The palette is bidirectional. The recorded respawn is monotone.
        Walk(2912);
        Check(engine.Palette == 1 && engine.CurrentCheckpoint.Point == 1, "Reverse crossing lost the respawn point");
        Walk(3000);
        CheckExit();
        Check(colors.SequenceEqual(Colors()), "Repeat crossing changed the exit colors");

        engine.PlayerGodMode = player.GodMode = false;
        player.Die();
        for (int i = 0; i < 500 && ReferenceEquals(engine.Player, player); i++) BaseEngine.RunSingleFrame();
        Check(engine.Player != null && !ReferenceEquals(engine.Player, player), "Death failed to reload checkpoint");
        for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
        Check(engine.CurrentCheckpoint.Point == 1 && engine.Player.Origin.X == 2880 && engine.Player.Landed &&
            engine.Camera.Left == 2816 && engine.Entities.OfType<BackgroundFollow>().Single().Offset == new Vector(-512, -32) &&
            (engine.ObjectTile, engine.BackgroundTile, engine.Palette) == (5, 0, 2), "Incorrect checkpoint restart");
        Check(colors.SequenceEqual(Colors()), "The live exit and direct checkpoint load use different colors");
        // Compare the last three positions of the CP1 control with a real
        // right press. Count from the first input, independently of the time
        // spent waiting for the checkpoint to load and the beam to settle.
        bool restartWalk = engine.Player.Physics is MegaManX3PhysicsProfile;
        if (restartWalk)
        {
            var marker = engine.Entities.OfType<ChangeDynamicPropertyTrigger>().Single(p =>
                p.Alive && p.Property == DynamicProperty.PALETTE && p.Origin.X == 2944);
            int requests = 0;
            marker.OnForward += (_, _) => requests++;
            Check(engine.Player.Standing && engine.Player.Origin.Y.Floor() == 1439, "CP1 did not settle before walking");
            input(Keys.RIGHT);
            try
            {
                // The CPU route starts holding Right at t40 and crosses at t86.
                for (int t = 40; t <= 87; t++)
                {
                    BaseEngine.RunSingleFrame();
                    if (t < 85) continue;
                    double expected = t switch { 85 => 2942 + 192 / 256d, 86 => 2944 + 56 / 256d, _ => 2945 + 176 / 256d };
                    Check(engine.Player.Origin.X == new Vector(expected, 0).X && engine.Player.Origin.Y.Floor() == 1439,
                        $"Unexpected restart walking position at t{t}");
                    Check(requests == (t < 86 ? 0 : 1) && engine.Palette == 2 && engine.CurrentCheckpoint.Point == 1 &&
                        colors.SequenceEqual(Colors()), $"Unexpected repeat palette request at t{t}");
                }
            }
            finally { input(Keys.NONE); }
        }
        Console.WriteLine(JsonSerializer.Serialize(new { hornetCheckpoint = 1, doubleCrossing = true, respawn = true, restartWalk }));

        void Walk(int x)
        {
            bool right = player.Origin.X < x;
            input(right ? Keys.RIGHT : Keys.LEFT);
            try
            {
                for (int i = 0; i < 720; i++)
                {
                    BaseEngine.RunSingleFrame();
                    if (right ? player.Origin.X >= x : player.Origin.X <= x) return;
                }
                Check(false, $"Cannot walk to {x}");
            }
            finally { input(Keys.NONE); }
        }

        void CheckExit()
        {
            var limits = engine.Entities.OfType<NativeCameraBoundsController>().Single().RequestedBounds;
            Check(engine.CurrentCheckpoint.Point == 1 && (engine.ObjectTile, engine.BackgroundTile, engine.Palette) == (5, 0, 2) &&
                camera.Left >= 2816 && limits.MinX == 2816 && limits.MaxX == 5632, $"Wrong first checkpoint or limits {limits}");
            Check(follow.Mode == BackgroundFollowMode.Half && follow.Offset == new Vector(-512, -32) &&
                follow.BackgroundCameraPosition == new Vector(camera.Left.Floor() >> 1, camera.Top.Floor() >> 1) + follow.Offset,
                $"Incorrect parallax {follow.BackgroundCameraPosition}");
        }

        // $06:A27B replaces seven whole rows. Skip each transparent bank entry.
        int[] Colors() => new[] { engine.ForegroundPalette, engine.BackgroundPalette }
            .SelectMany(palette => Enumerable.Range(16, 112).Where(i => (i & 15) != 0)
                .Select(i => unchecked((int)palette.GetColor(i).ToBgra()))).ToArray();

        void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException($"{message}. X={engine.Player?.Origin} camera={engine.Camera?.LeftTop} " +
                    $"point={engine.CurrentCheckpoint?.Point} resources={engine.CurrentResourceState}.");
        }
    }
}
