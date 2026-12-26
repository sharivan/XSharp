using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class SubTankSmoke
{
    private static readonly string[] Tanks = ["z-first", "a-second", "m-third", "b-fourth"];

    public static int Run(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        var game = engine.GameManager;
        var source = engine.CurrentGame;
        bool x1 = source == OriginalGame.X1;
        byte fill = x1 ? (byte) 0x0D : (byte) 0x16;
        byte full = x1 ? (byte) 0x2B : (byte) 0x17;
        byte heal = x1 ? (byte) 0x0C : (byte) 0x15;
        int cadence = x1 ? 4 : 2;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action is "Sub-tank reserve fill" or "Sub-tank fully charged" or "Health recovery tick")
                requests.Add(request);
        };
        Require(engine.HasNativeSoundAssets(source), "The installed Common bank is required for this audio smoke.");
        foreach (string id in Tanks)
            Require(game.TryCollect(PersistentItemKind.SubTank, id), "Failed to grant a session tank.");

        engine.Player.Invincible = true;
        engine.Player.Health = engine.HealthCapacity;
        var small = engine.DropSmallHealthRecover(engine.Player.Origin, 0);
        Collect(small);
        Require(Energy(1, 0, 0, 0) && Requests(fill), "Small pickup did not fill the first acquired tank.");

        requests.Clear();
        var large = engine.DropBigHealthRecover(engine.Player.Origin, 0);
        Collect(large);
        Require(large.Alive && !large.Visible && Energy(3, 0, 0, 0) && Requests(fill),
            "Large pickup did not store both units on contact or retained a visible sprite.");
        long contact = requests[0].Frame;
        using var pickupState = Save(engine);
        Tick(3);
        Require(large.Alive && Requests(fill), "The second fill cue played early.");
        Tick(1);
        Require(Requests(fill, fill) && requests[1].Frame == contact + 4 && Energy(3, 0, 0, 0),
            "The second fill cue must play four updates later without adding energy.");
        Restore(engine, pickupState);
        requests.Clear();
        Tick(4);
        Require(Requests(fill) && requests[0].Frame == contact + 4 && Energy(3, 0, 0, 0),
            "Restoring the pickup lost the delayed cue or changed reserve energy.");

        game.Context.SubTankEnergy[Tanks[0]] = 13;
        requests.Clear();
        Collect(engine.DropBigHealthRecover(engine.Player.Origin, 0));
        Require(Energy(14, 0, 0, 0) && Requests(fill, full) &&
            requests[0].Frame == requests[1].Frame && Voice(fill) && Voice(full),
            "Filling a tank did not play both cached cues or spilled into the next tank.");
        Tick(5);
        Require(Requests(fill, full), "The fill-complete path emitted another cue.");

        requests.Clear();
        engine.Player.Health = engine.HealthCapacity - 1;
        Collect(engine.DropBigHealthRecover(engine.Player.Origin, 0));
        Tick(8);
        Require(engine.Player.Health == engine.HealthCapacity && Energy(14, 0, 0, 0) && Requests(heal),
            "A pickup that started at low HP was not consumed exclusively by ordinary healing.");
        requests.Clear();
        Collect(engine.DropSmallHealthRecover(engine.Player.Origin, 0));
        Require(Energy(14, 1, 0, 0) && Requests(fill), "A full first slot prevented filling the next owned slot.");

        SetEnergy(14, 14, 14, 14);
        requests.Clear();
        Collect(engine.DropBigHealthRecover(engine.Player.Origin, 0));
        Require(Energy(14, 14, 14, 14) && Requests(), "An already full reserve replayed its fill or completion sounds.");

        Require(!engine.TryUseSubTank(Tanks[0]), "Accepted a reserve outside pause.");
        Press(XSharp.Engine.Keys.START);
        Require(engine.Paused && !engine.TryUseSubTank(Tanks[0]), "A reserve was available at full HP.");
        engine.HealthCapacity = 28;
        engine.Player.Health = 27;
        SetEnergy(2, 3, 0, 4);
        Require(!engine.TryUseSubTank(Tanks[2]) && !engine.TryUseSubTank("unowned"), "Accepted an empty or unknown reserve.");
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        Press(XSharp.Engine.Keys.RIGHT);
        Press(XSharp.Engine.Keys.DOWN);
        requests.Clear();
        Press(XSharp.Engine.Keys.SHOT);
        Require(game.Context.ActiveSubTank?.TankId == Tanks[1] && Requests(), "The menu did not use the selected reserve.");
        for (int i = 0; i < 3; i++)
        {
            Tick(cadence - 1, i == 0 ? XSharp.Engine.Keys.START : XSharp.Engine.Keys.NONE);
            Require(requests.Count == i && engine.Paused, "A partial reserve stepped early or allowed resume.");
            Tick(1);
            Require(requests.Count == i + 1 && engine.Player.Health == 28, "A partial reserve stopped at maximum HP or stepped late.");
        }
        Require(game.Context.ActiveSubTank == null && (x1 ? Energy(2, 0, 0, 4) : Energy(6, 0, 0, 0)) &&
            Requests(heal, heal, heal), "Partial drain or gap-sensitive reserve compaction diverged.");

        SetEnergy(0, 14, 5, 7);
        engine.Player.Health = 1;
        requests.Clear();
        Press(XSharp.Engine.Keys.SHOT);
        Require(game.Context.ActiveSubTank is { Full: true } && Requests(), "The menu did not start a full reserve.");
        Tick(cadence - 1);
        Require(engine.Player.Health == 1 && Energy(0, 14, 5, 7), "Full reserve stepped before its cadence.");
        Tick(1);
        Require(engine.Player.Health == (x1 ? 3 : 2) && Energy(0, 13, 5, 7) && Requests(heal),
            "Full reserve used the wrong HP increment or first-tick drain.");
        using var transferState = Save(engine);
        int steps = x1 ? 14 : 28;
        for (int i = 1; i < steps; i++)
        {
            Tick(cadence);
            int expectedHealth = System.Math.Min(28, 1 + (i + 1) * (x1 ? 2 : 1));
            int expectedUnits = 14 - (x1 ? i + 1 : (i + 2) / 2);
            Require(engine.Player.Health == expectedHealth && requests.Count == i + 1 &&
                (i == steps - 1 || Energy(0, expectedUnits, 5, 7)), "Full reserve did not follow the per-game drain cadence.");
        }
        Require(game.Context.ActiveSubTank == null && (x1 ? Energy(0, 5, 7, 0) : Energy(12, 0, 0, 0)) &&
            requests.All(request => request.Game == source && request.Command == heal),
            "Full consumption did not compact the reserve tail or route its cues.");
        Restore(engine, transferState);
        Require(engine.Paused && game.Context.ActiveSubTank?.Remaining == steps - 1 && Energy(0, 13, 5, 7),
            "Save state lost the active pause-menu transfer.");
        Tick((steps - 1) * cadence);
        Require(game.Context.ActiveSubTank == null && engine.Player.Health == 28 &&
            (x1 ? Energy(0, 5, 7, 0) : Energy(12, 0, 0, 0)),
            "The restored reserve transfer did not finish consistently.");
        Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position,
            "Using the equipment menu advanced simulation, RNG or the player.");
        Press(XSharp.Engine.Keys.START);
        Require(!engine.Paused, "Could not resume after the transfer finished.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            game = source.ToString(),
            pickupDelay = 4,
            cadence,
            energyStorage = true,
            fullAndPartial = true,
            cachedCues = true,
            stateRoundTrips = true,
            simulationFrozen = true
        }));
        return 0;

        bool Energy(params int[] expected) => Tanks.Select(game.Context.GetSubTankEnergy).SequenceEqual(expected);
        bool Requests(params byte[] expected) => requests.All(request => request.Game == source && request.Context == "Common") &&
            requests.Select(request => request.Command).SequenceEqual(expected);
        bool Voice(byte command) => new[] { 4, 6, 7 }.Any(channel =>
            engine.GetSoundChannelByIndex(channel).Stream.Source?.Names.Contains($"Native/{source}/Common/{command:X2}") == true);
        void SetEnergy(params int[] values)
        {
            for (int i = 0; i < Tanks.Length; i++)
                game.Context.SubTankEnergy[Tanks[i]] = values[i];
        }
        void Collect(Item item)
        {
            for (int i = 0; i < 4 && !item.Collected; i++)
                Tick(1);
            Require(item.Collected, "The health drop did not touch the player.");
        }
        void Tick(int count, XSharp.Engine.Keys keys = XSharp.Engine.Keys.NONE)
        {
            input(keys);
            for (int i = 0; i < count; i++)
                BaseEngine.RunSingleFrame();
        }
        void Press(XSharp.Engine.Keys keys)
        {
            Tick(1);
            Tick(1, keys);
        }
    }

    public static int RunX1Placement(BaseEngine engine)
    {
        void Tick(int count = 1)
        {
            for (int i = 0; i < count; i++) BaseEngine.RunSingleFrame();
        }

        Require(engine.CurrentGame == OriginalGame.X1 && engine.CurrentStage == 3 &&
            engine.PlayerProfile.UseOriginalX1SubTankTiming, "Use strict X1/03 at checkpoint zero.");
        Tick(300);
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
        var tank = engine.Entities.OfType<SubTankItem>().Single();
        for (int cx = 2320; cx <= 2536; cx += 8)
        {
            engine.Camera.SetOrigin((cx, 880), false);
            engine.Player.Origin = (cx - 32, 856);
            Tick();
        }
        Tick(15);
        var expected = new Vector(2580, 887) + (0, FixedSingle.FromSubpixels(8));
        Require(tank.Alive && tank.Visible && tank.Origin == expected,
            $"X1/03 sub-tank at {tank.Origin}, expected {expected}, alive={tank.Alive}, visible={tank.Visible}.");
        engine.Player.Origin = tank.Origin;
        Tick();
        Require(tank.Visible && !engine.Freezing && !tank.Collected && engine.GameManager.Context.SubTanks.Count == 0,
            "The touch visit committed the sub-tank too early.");
        using var pending = Save(engine);
        for (int replay = 0; replay < 2; replay++)
        {
            if (replay > 0)
            {
                Restore(engine, pending);
                tank = engine.Entities.OfType<SubTankItem>().Single();
            }
            engine.Player.Origin = (2496, 856);
            Tick();
            Require(engine.Freezing && tank.Alive && tank.Collected && !tank.Visible &&
                engine.GameManager.Context.SubTanks.Count == 1, $"Sub-tank credit after leaving contact, pass {replay}.");
            Tick(80);
            Require(engine.Freezing && tank.Alive, "Sub-tank released before all 80 decrements.");
            Tick();
            Require(!engine.Freezing && tank.Alive, "The restore pass must precede removal.");
            Tick(2);
            Require(!tank.Alive && !tank.CanSpawnFromProximity() && engine.GameManager.Context.SubTanks.Count == 1,
                "Spent X1/03 sub-tank remained available.");
        }
        Console.WriteLine($"X1/03 sub-tank OK at {expected}. Deferred credit, 80 decrements, restore and retirement repeated from pending save.");
        return 0;
    }

    private static MemoryStream Save(BaseEngine engine)
    {
        var state = new MemoryStream();
        using var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, leaveOpen: true);
        engine.Serialize(writer);
        return state;
    }

    private static void Restore(BaseEngine engine, MemoryStream state)
    {
        state.Position = 0;
        using var reader = new BinaryReader(state, System.Text.Encoding.UTF8, leaveOpen: true);
        engine.Deserialize(reader);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
