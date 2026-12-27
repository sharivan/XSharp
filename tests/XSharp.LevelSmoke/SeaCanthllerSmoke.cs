using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class SeaCanthllerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 3 &&
            engine.HasNativeSoundAssets(OriginalGame.X2, "Song-15"), "Use the imported X2 stage 03 and installed Song-15 assets.");
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(SeaCanthller).FullName)
                requests.Add(request);
        };
        SeaCanthller? body = null;
        for (int i = 0; i < 600 && Parts(engine).Length < 8; i++)
        {
            BaseEngine.RunSingleFrame();
            body = engine.Entities.OfType<SeaCanthller>().SingleOrDefault(e => e.Alive);
        }
        if (engine.UseOriginalObjectSlots && body is { ControllerAge: 1 })
        {
            // Later slots run $03:90D0 in the allocation pass, without a draw.
            var initialized = Parts(engine);
            Require(initialized.Length == 8 && initialized.All(part => !part.Visible && part.PixelOrigin == body.PixelOrigin),
                "Native Sea Canthller initialization submitted a part before its active update.");
            BaseEngine.RunSingleFrame();
        }
        Require(body is { ControllerAge: 2 } && (body.Origin.X.RawValue >> 8) == 33279 &&
            body.Origin.Y == 1200 && body.Health == 6,
            $"The imported startup did not establish the encounter's origin and part count. Age {body?.ControllerAge}, " +
            $"X {body?.Origin.X.Floor()}, Y {body?.Origin.Y.Floor()}, parts {Parts(engine).Length}.");
        var parts = Parts(engine);
        Require(parts.Length == 8 && parts.All(part => part.Visible && part.Origin == body!.PixelOrigin) &&
            parts.Select(part => part.CurrentAnimation.CurrentFrame).Distinct().Count() == 8,
            "The assembly did not spawn eight independent native poses.");

        // Body speed depends on X's horizontal distance. Stop on the final
        // gate request so a later voice cannot replace it before inspection.
        int gates = 0;
        for (int i = 0; i < 900 && gates < 8; i++)
        {
            BaseEngine.RunSingleFrame();
            gates = requests.Count(request => request.Command == 0x5D);
        }
        Require(requests.Any(request => request.Command == 0x70) && gates == 8 &&
            requests.All(request => request.Game == OriginalGame.X2 && request.Context == "Song-15"),
            $"The runtime did not route the waypoint and gate cues to the stage bank. " +
            $"Age {body!.ControllerAge}, position {body.Origin}, player {engine.Player.Origin}, " +
            $"requests {string.Join(", ", requests.GroupBy(request => (request.Command, request.Context)).Select(group => $"{group.Key}: {group.Count()}"))}.");
        Require(engine.World.ForegroundLayout.GetMapFrom((296, 1272)).ID ==
            engine.ResolveLevelMap("ForegroundTilemap", 4).ID, "The original entrance strip was not written to the level.");
        Require(new[] { 4, 6, 7 }.Any(index => engine.GetSoundChannelByIndex(index).Stream.Source?.Names
            .Contains("Native/X2/Song-15/5D") == true), "The gate cue did not start a cached voice.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        for (int i = 0; i < 24; i++)
            BaseEngine.RunSingleFrame();
        var expected = Snapshot(engine);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        for (int i = 0; i < 24; i++)
            BaseEngine.RunSingleFrame();
        Require(Snapshot(engine).SequenceEqual(expected), "The body or linked parts diverged after restoring the moving encounter.");
        CheckVolley(engine);
        CheckEarlyExit(engine, requests);
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            seaCanthller = true,
            parts = parts.Length,
            nativeGate = true,
            cachedAudio = true,
            saveRoundTrip = true,
            cachedVolley = true,
            projectileSaveRoundTrip = true,
            earlyExit = true,
            cachedSinkingAudio = true,
            exitSaveRoundTrip = true
        }));
        return 0;
    }

    private static void CheckEarlyExit(BaseEngine engine, List<NativeSoundRequest> requests)
    {
        var body = engine.Entities.OfType<SeaCanthller>().Single(entity => entity.Alive);
        engine.Player.MakeInvincible();
        int start = requests.Count;
        foreach (var part in Parts(engine).Take(6))
            part.Health = 0;
        Require(body.Health == 0 && body.Alive && !body.MarkedToRemove,
            "The final part bypassed the encounter's destruction controller.");
        int frames = 0;
        bool heardAlternate = false;
        while (!requests.Skip(start).Any(request => request.Command == 0x5D) && frames++ < 320)
        {
            int before = requests.Count;
            BaseEngine.RunSingleFrame();
            if (!heardAlternate && requests.Skip(before).Any(request => request.Command == 0x26))
                heardAlternate = new[] { 4, 6, 7 }.Any(index => engine.GetSoundChannelByIndex(index).Stream.Source?.Names
                    .Contains("Native/X2/Common/26") == true);
        }

        var sinking = requests.Skip(start).Where(request => request.Command is 0x23 or 0x26).ToArray();
        Require(sinking.Length is 14 or 15 && sinking.All(request => request.Context == "Common") &&
            sinking.Zip(sinking.Skip(1)).All(pair => pair.Second.Frame - pair.First.Frame == 16),
            $"Unexpected sinking cues after {frames} frames: " +
            string.Join(", ", requests.Skip(start).Select(request => $"{request.Frame}/{request.Context}/{request.Command:X2}")));
        Require(heardAlternate, "The alternate sinking cue did not start a cached voice.");
        Require(requests.Skip(start).Count(request => request.Command == 0x5D) == 1,
            "The early exit did not reach the first gate restoration.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        int checkpoint = requests.Count;

        (long[] Frames, int[] Maps) Finish()
        {
            for (int frame = 0; frame < 55; frame++)
                BaseEngine.RunSingleFrame();
            Require(!engine.Entities.OfType<SeaCanthller>().Any(candidate => candidate.Alive) && Parts(engine).Length == 0,
                "The body and linked parts did not retire after the final gate update.");
            var maps = Enumerable.Range(0, 14).Select(index =>
                engine.World.ForegroundLayout.GetMapFrom((904 + index * 16, 1352)).ID).ToArray();
            Require(maps.All(map => map == engine.ResolveLevelMap("ForegroundTilemap", 6).ID),
                "The early exit did not complete the second gate strip.");
            return (requests.Skip(checkpoint).Where(request => request.Command == 0x5D).Select(request => request.Frame).ToArray(), maps);
        }

        var expected = Finish();
        Require(expected.Frames.Length == 13 &&
            expected.Frames.Zip(expected.Frames.Skip(1)).All(pair => pair.Second - pair.First == 4),
            "The second gate did not complete its thirteen remaining sounded updates.");
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        checkpoint = requests.Count;
        var restored = Finish();
        Require(expected.Frames.SequenceEqual(restored.Frames) && expected.Maps.SequenceEqual(restored.Maps),
            "The remaining exit requests or gate maps diverged after a save-state restore.");
    }

    private static void CheckVolley(BaseEngine engine)
    {
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var encounter = engine.Entities.Single(entity => entity.GetType().Name == "SeaCanthllerEncounter");
        var route = encounter.GetType().GetProperty("Route", fields)!.GetValue(encounter)!;
        var cursor = route.GetType().GetProperty("Cursor", fields)!;
        for (int frame = 0; frame < 660 && (int) cursor.GetValue(route)! != 0x0D; frame++)
            BaseEngine.RunSingleFrame();
        Require((int) cursor.GetValue(route)! == 0x0D && Projectiles(engine).Length == 0,
            "The route did not reach its first open-water waypoint with the projectile pool clear.");

        var shots = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source?.EndsWith(".SeaCanthllerPart", StringComparison.Ordinal) == true)
                shots.Add(request);
        };
        // Supply the single parent command used in the controlled native capture.
        route.GetType().GetProperty("Attack", fields)!.SetValue(route, (byte) 2);
        for (int frame = 0; frame < 8 && Projectiles(engine).Length < 3; frame++)
            BaseEngine.RunSingleFrame();
        Require(shots.Count == 3 && shots.All(request => request.Command == 0x13 && request.Context == "Song-15"),
            "The turret did not issue one native launch cue per projectile.");
        Require(Projectiles(engine) is { Length: 3 } projectiles &&
            projectiles.All(shot => shot.CurrentAnimation.CurrentFrame == 29),
            "The turret did not emit three instances of the dedicated projectile pose.");
        Require(new[] { 4, 6, 7 }.Any(index => engine.GetSoundChannelByIndex(index).Stream.Source?.Names
            .Contains("Native/X2/Song-15/13") == true), "The volley was not played from the precached stage bank.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        var expected = RecordProjectiles(engine);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        Require(expected.Length > 0 && RecordProjectiles(engine).SequenceEqual(expected),
            "The moving volley diverged after a save-state restore.");
    }

    private static Sprite[] Projectiles(BaseEngine engine)
    {
        return engine.Entities.OfType<Sprite>()
        .Where(sprite => sprite.Alive && sprite.GetType().Name == "SeaCanthllerProjectile").OrderBy(sprite => sprite.Index).ToArray();
    }

    private static (Vector Origin, Vector Velocity, int Frame)[] RecordProjectiles(BaseEngine engine)
    {
        return Projectiles(engine)
        .Select(shot => (shot.Origin, shot.Velocity, (int) shot.CurrentAnimation.CurrentFrame)).ToArray();
    }

    private static Sprite[] Parts(BaseEngine engine)
    {
        return engine.Entities.OfType<Sprite>()
        .Where(sprite => sprite.Alive && sprite.GetType().Name == "SeaCanthllerPart").OrderBy(sprite => sprite.Index).ToArray();
    }

    private static (Vector Origin, Vector Velocity, int Frame)[] Snapshot(BaseEngine engine)
    {
        var body = engine.Entities.OfType<SeaCanthller>().Single();
        return Parts(engine).Select(part => (part.Origin, part.Velocity, (int) part.CurrentAnimation.CurrentFrame))
            .Prepend((body.Origin, body.Velocity, body.ControllerAge)).ToArray();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
