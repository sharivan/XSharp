using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class SlidameEncounterSmoke
{
    internal static int Run(BaseEngine engine)
    {
        if (engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 9)
            return RunStage09(engine);
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 0 && engine.LevelAssetsPrecached,
            "The Slidame check requires the imported X2 Intro package.");
        Require(engine.HasNativeSoundAssets(OriginalGame.X2, "Song-19"), "The Intro sound context was not precached.");
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        ApproachEncounter(engine, SlidameLayout.Intro, (6528, 688), (6327, 512));

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action.StartsWith("Slidame ", StringComparison.Ordinal))
                requests.Add(request);
        };
        for (int tick = 0; tick < 240 && requests.Count == 0; tick++)
            RunFrame();
        Require(requests.Count == 2 && requests.All(request => request.Command == 0x71 && request.Context == "Song-19"),
            "The first pulse must come from both side devices.");
        Require(new[] { 4, 6, 7 }.Select(engine.GetSoundChannelByIndex)
            .Any(channel => channel?.Stream.Source?.Names.Contains("Native/X2/Song-19/71") == true),
            "The prepared field movement clip did not reach a device channel.");
        CheckTerrain(6440, 359, 1);
        CheckTerrain(6456, 487, 5);
        CheckTerrain(6616, 359, 1);

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var expected = Capture(48);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        CheckTerrain(6440, 359, 1);
        Require(expected.SequenceEqual(Capture(48)), "The moving field diverged after restoring the save state.");
        for (int tick = 0; tick < 160 && !requests.Any(request => request.Command == 0x5D); tick++)
            RunFrame();
        Require(requests.Any(request => request.Command == 0x5D && request.Context == "Common"),
            "The fields never reached their closure signal.");
        var closed = engine.Entities.OfType<Slidame>().Single(actor => actor.Alive);
        for (int tick = 0; tick < 180 && closed.Visible; tick++)
            RunFrame();
        Require(closed.Alive && !closed.Visible, "The withdrawn body should wait for the wider exit gate.");
        CheckExit(engine, closed, RunFrame);

        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        for (int tick = 0; tick < 4; tick++)
            RunFrame();
        // Keep the fragments in the native vertical draw window for the replay.
        engine.Camera.LeftTop = (6327, 352);
        var body = engine.Entities.OfType<Slidame>().Single(actor => actor.Alive);
        var explosions = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(X2EnemyExplosion).FullName)
                explosions.Add(request);
        };
        body.Health = 0;
        Require(body.Alive && !body.Visible, "The wreck must retain its side devices while hidden.");
        Capture(12, includeEffects: true);
        Require(requests.Any(request => request.Command == 0x23), "The imported encounter did not request the native trail cue.");
        Require(engine.Entities.OfType<X2EnemyDebris>().Count(fragment => fragment.FragmentSubtype == 6) == 3,
            "Three body fragments should remain in the camera window.");
        using var teardownState = new MemoryStream();
        using (var writer = new BinaryWriter(teardownState, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var teardown = Capture(44, includeEffects: true);
        Require(explosions.Count == 3 && explosions.All(request => request.Command == 0x23),
            "The body and both devices must each request an explosion.");
        teardownState.Position = 0;
        using (var reader = new BinaryReader(teardownState, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(teardown.SequenceEqual(Capture(44, includeEffects: true)),
            "The destruction sequence diverged after restoring the save state.");
        CheckExit(engine, engine.Entities.OfType<Slidame>().Single(actor => actor.Alive), RunFrame);
        CheckInterruptedExit(16, 3, 26, 27, (6467, 6587));
        CheckInterruptedExit(94, 1, 4, 5, (6506, 6548));
        Require(sounds.Count == soundCount, "The encounter loaded sounds during gameplay.");

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            slidameEncounter = true,
            introFieldCue = true,
            closureCue = true,
            placedMapWrites = true,
            restoredFrames = 48,
            restoredDestructionFrames = 44,
            resetPaths = 2,
            resetGroups = 16,
            resetWrites = 288,
            restoredReset = true,
            interruptedExitProbes = 2,
            restoredDetachedDevices = true,
            runtimeSoundCacheGrowth = false
        }));
        return 0;

        void RunFrame()
        {
            engine.Player.Origin = (6455, 688);
            engine.Player.Velocity = default;
            BaseEngine.RunSingleFrame();
        }

        string[] Capture(int count, bool includeEffects = false)
        {
            var result = new string[count];
            requests.Clear();
            for (int i = 0; i < count; i++)
            {
                int firstRequest = requests.Count;
                RunFrame();
                result[i] = string.Join("|", engine.Entities
                    .Where(entity => entity.Alive && (entity.GetType().Name.StartsWith(nameof(Slidame), StringComparison.Ordinal)
                        || includeEffects && entity is X2EnemyDebris or X2EnemyExplosion))
                    .OrderBy(entity => entity.Index)
                    .Select(entity => $"{entity.Index}/{entity.GetType().Name}/{entity.Origin}/{(entity as Sprite)?.Velocity}"))
                    + ":" + string.Join(",", requests.Skip(firstRequest).Select(request => request.Command));
            }
            return result;
        }

        void CheckTerrain(int x, int y, int id) => Require(ReferenceEquals(engine.World.ForegroundLayout.GetMapFrom((x, y)),
            engine.ResolveLevelMap("ForegroundTilemap", id)), $"Wrong Slidame map at {x},{y}.");

        void CheckInterruptedExit(int logicTick, int firstTrail, int lastTrail, int burst, (int Left, int Right) devices)
        {
            state.Position = 0;
            using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
                engine.Deserialize(reader);
            var sides = engine.Entities.OfType<Sprite>().Where(actor => actor.Alive && actor.GetType().Name == "SlidameSideDevice")
                .OrderBy(actor => (double) actor.Origin.X).ToArray();
            Require(sides.Length == 2, "The saved encounter must contain two side devices.");
            for (int offset = 0; offset < 150 && sides[0].Origin.X < devices.Left - 0.5; offset++)
                RunFrame();
            Require(sides[0].Origin.X == devices.Left - 0.5 && sides[1].Origin.X == devices.Right + 0.5,
                $"The smoke did not reach the native pre-exit device coordinates: {(double) sides[0].Origin.X}, {(double) sides[1].Origin.X}.");

            // The smoke enters the encounter from a different startup frame. Pair
            // its pulse clock with the native sample after reaching the same geometry.
            var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
            const BindingFlags members = BindingFlags.Instance | BindingFlags.NonPublic;
            var counter = (byte) typeof(X2ActorDispatcher).GetProperty("CurrentLogicCounter", members)!.GetValue(dispatcher)!;
            var baseFrame = typeof(X2ActorDispatcher).GetField("initialLogicFrame", members)!;
            baseFrame.SetValue(dispatcher, (long) baseFrame.GetValue(dispatcher)! + counter + 1 - logicTick);
            var exiting = engine.Entities.OfType<Slidame>().Single(actor => actor.Alive);
            engine.Camera.LeftTop = (6144, 512);
            requests.Clear();
            explosions.Clear();
            RunFrame();
            long gate = engine.FrameCounter;
            Require(exiting.Alive && exiting.Health == 1 && !exiting.Visible && Count("SlidameField") == 6,
                "The field effects must remain on the uninjured body's exit update.");
            Require(engine.Entities.OfType<Sprite>().Where(actor => actor.Alive && actor.GetType().Name == "SlidameSideDevice")
                .Select(actor => actor.PixelOrigin.X.Floor()).Order().SequenceEqual(new[] { devices.Left, devices.Right }),
                "The devices skipped their last inward step on the exit update.");
            Require(requests.Count(request => request.Command == 0x71) == (logicTick % 16 == 0 ? 2 : 0),
                "Only the synchronized far-field gate should make the final movement pulse.");

            using var detached = new MemoryStream();
            for (int offset = 1; offset <= System.Math.Max(18, burst + 1); offset++)
            {
                RunFrame();
                if (offset == 1)
                    Require(Count("SlidameField") == 0, "The first reset command must remove all six field effects.");
                if (offset == 18)
                {
                    Require(!exiting.Alive, "The body must be removed after the last reset command and the terminator.");
                    if (burst > 18)
                    {
                        Require(Count("SlidameSideDevice") == 2, "The devices should keep dismantling after the body is removed.");
                        using var writer = new BinaryWriter(detached, Encoding.UTF8, leaveOpen: true);
                        engine.Serialize(writer);
                    }
                }
            }

            Require(requests.Where(request => request.Action == "Slidame trail destruction").Select(request => request.Frame)
                .SequenceEqual(Enumerable.Range(firstTrail, lastTrail - firstTrail + 1)
                    .SelectMany(offset => Enumerable.Repeat(gate + offset, 2))),
                "The interrupted trail did not follow the native request cadence.");
            Require(explosions.Select(request => request.Frame).SequenceEqual(Enumerable.Repeat(gate + burst, 2)) &&
                explosions.All(request => request.Command == 0x23) && Count("SlidameSideDevice") == 0,
                "The interrupted exit must burst both emitters and release them on the following update.");
            CheckTerrain(6432, 352, 6);
            CheckTerrain(6592, 736, 21);

            if (detached.Length == 0)
                return;
            detached.Position = 0;
            using (var reader = new BinaryReader(detached, Encoding.UTF8, leaveOpen: true))
                engine.Deserialize(reader);
            explosions.Clear();
            for (int offset = 19; offset <= burst + 1; offset++)
                RunFrame();
            Require(explosions.Select(request => request.Frame).SequenceEqual(Enumerable.Repeat(gate + burst, 2)) &&
                Count("SlidameSideDevice") == 0, "A mid-exit save lost the detached device teardown.");

            int Count(string name) => engine.Entities.Count(actor => actor.Alive && actor.GetType().Name == name);
        }
    }


    private static void ApproachEncounter(BaseEngine engine, SlidameLayout layout, Vector placement, Vector view)
    {
        // Enter the placement column before centering the camera. A teleport
        // to the final view would scan the next column instead.
        var actor = engine.Entities.OfType<Slidame>().Single(body => body.EncounterLayout == layout);
        Require(actor.Origin == placement, $"Unexpected Slidame placement for {layout}.");
        int edge = (placement.X.Floor() & ~31) - 256;
        engine.Player.NoClip = true;
        engine.Player.Origin = placement + (-73, 0);
        engine.Player.Velocity = default;
        engine.Camera.LeftTop = (edge - 1, view.Y);
        BaseEngine.RunSingleFrame();
        Require(!actor.Alive && !actor.Spawning, $"Early Slidame activation for {layout}.");
        engine.Camera.LeftTop = (edge, view.Y);
        BaseEngine.RunSingleFrame();
        Require(actor.Alive || actor.Spawning, $"Missing Slidame at the entering column for {layout}.");
        engine.Camera.LeftTop = view;
    }

    private static int RunStage09(BaseEngine engine)
    {
        Require(engine.HasNativeSoundAssets(OriginalGame.X2, "Song-29"), "The stage 09 sound context was not precached.");
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        ApproachEncounter(engine, SlidameLayout.StageNineLower, (896, 2928), (695, 2831));

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action.StartsWith("Slidame ", StringComparison.Ordinal))
                requests.Add(request);
        };
        Slidame? body = null;
        for (int tick = 0; tick < 620; tick++)
        {
            RunFrame();
            body = engine.Entities.OfType<Slidame>().SingleOrDefault(actor =>
                actor.EncounterLayout == SlidameLayout.StageNineLower && actor.Alive);
            if (body is { Visible: false } && requests.Any(request => request.Command == 0x5D))
                break;
        }
        Require(body is { Visible: false } && body.Origin == new Vector(896, 2466),
            "The stage 09 variant did not park at its completed encounter anchor.");
        var moves = requests.Where(request => request.Command is 0x71 or 0x72).ToArray();
        Require(moves.Length == 16 && moves.All(request => request.Command == 0x72 && request.Context == "Song-29"),
            $"Wrong stage 09 movement requests: {string.Join(", ", moves.Select(request => request.Command))}.");
        Require(moves.Select(request => request.Frame).SequenceEqual(
            Enumerable.Range(0, 8).SelectMany(pair => Enumerable.Repeat(moves[0].Frame + pair * 16, 2))),
            "The stage 09 movement requests did not occur in eight pairs, 16 updates apart.");
        var closure = requests.Where(request => request.Command == 0x5D).ToArray();
        Require(closure.Length == 8 && closure.All(request => request.Context == "Common") &&
            closure.Select(request => request.Frame).SequenceEqual(Enumerable.Range(0, 8).Select(offset => closure[0].Frame + offset)),
            "The stage 09 variant did not make eight consecutive closure requests.");
        CheckExit(engine, body!, RunFrame);
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            slidameEncounter = true,
            stage = 9,
            variant = 2,
            movementRequests = 16,
            closureRequests = 8,
            resetGroups = 40,
            resetWrites = 512,
            restoredReset = true
        }));
        return 0;

        void RunFrame()
        {
            engine.Player.Origin = (823, 2928);
            engine.Player.Velocity = default;
            BaseEngine.RunSingleFrame();
        }
    }
    private static void CheckExit(BaseEngine engine, Slidame wreck, Action runFrame)
    {
        using var resource = typeof(Slidame).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies.Slidame.exit.json")!;
        using var data = JsonDocument.Parse(resource);
        var encounter = wreck.EncounterLayout;
        bool intro = encounter == SlidameLayout.Intro;
        var groups = data.RootElement[(int) encounter].GetProperty("Groups").EnumerateArray().Select(group =>
            group.EnumerateArray().Select(cell => (X: cell.GetProperty("X").GetInt32(),
                Y: cell.GetProperty("Y").GetInt32(), Map: cell.GetProperty("Map").GetInt32())).ToArray()).ToArray();
        var pending = groups.SelectMany(group => group).Select(cell => (cell.X, cell.Y)).ToHashSet();
        var layout = engine.World.ForegroundLayout;
        int markerId = intro ? 1 : 99;
        var marker = engine.ResolveLevelMap("ForegroundTilemap", markerId);
        Vector untouched = intro ? (6288, 480) : (480, 2464);
        int outsideX = wreck.PixelOrigin.X.Floor() - 384;
        int cameraY = intro ? 512 : 2831;
        foreach (var (x, y) in pending)
            layout.SetMapLocal((x, y), marker);
        layout.SetMapLocal(untouched, marker);

        Vector start = wreck.Origin;
        engine.Camera.LeftTop = (outsideX + 1, cameraY);
        runFrame();
        Require(wreck.Alive && wreck.Origin == start, "The last inside coordinate triggered the reset early.");
        engine.Camera.LeftTop = (outsideX, cameraY);
        runFrame();
        Require(wreck.Alive && wreck.Origin == start, "The exit gate update moved the retained body.");
        CheckTerrain(groups[0][0].X, groups[0][0].Y, markerId);
        Vector drift = wreck.Velocity;

        int index = 0;
        using var resetState = new MemoryStream();
        for (; index < 8; index++)
            CheckNextGroup();
        using (var writer = new BinaryWriter(resetState, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var remaining = pending.ToArray();
        for (; index < groups.Length; index++)
            CheckNextGroup();
        CheckRemoval();
        resetState.Position = 0;
        using (var reader = new BinaryReader(resetState, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        wreck = engine.Entities.OfType<Slidame>().Single(actor => actor.Alive);
        Require(wreck.EncounterLayout == encounter, "A mid-exit save lost the Slidame encounter layout.");
        pending = remaining.ToHashSet();
        for (index = 8; index < groups.Length; index++)
            CheckNextGroup();
        CheckRemoval();
        CheckTerrain(untouched.X.Floor(), untouched.Y.Floor(), markerId);

        void CheckNextGroup()
        {
            runFrame();
            foreach (var cell in groups[index].GroupBy(cell => (cell.X, cell.Y)).Select(cells => cells.Last()))
            {
                CheckTerrain(cell.X, cell.Y, cell.Map);
                pending.Remove((cell.X, cell.Y));
            }
            foreach (var (x, y) in pending)
                CheckTerrain(x, y, markerId);
            Require(wreck.Origin == start + drift * (index + 1), $"The body moved incorrectly at reset group {index}.");
        }

        void CheckRemoval()
        {
            Vector last = wreck.Origin;
            runFrame();
            Require(wreck.Alive && wreck.Origin == last, "The reset terminator should consume its own update.");
            runFrame();
            Require(!wreck.Alive, "The retained body did not leave on the first outside-window update.");
        }
        void CheckTerrain(int x, int y, int id) => Require(ReferenceEquals(layout.GetMapFrom((x, y)),
            engine.ResolveLevelMap("ForegroundTilemap", id)), $"Wrong Slidame map at {x},{y}.");

    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
