using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;

internal static class PararoidS38Smoke
{
    internal static int Run(BaseEngine engine, string? capturePath = null)
    {
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 1 &&
            engine.HasNativeSoundAssets(OriginalGame.X2, "Song-12"),
            "Use the imported X2 stage 01 and installed Song-12 assets.");
        Require(engine.CurrentCheckpoint?.Point == 1,
            "Use checkpoint 1 for --pararoid-s38. Checkpoint 0 ends west of the first arena.");
        var previousBounds = engine.CameraConstraintsBox;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        Approach(PararoidS38Entrance.Assembly, 2806, 256);
        engine.Player.NoClip = true;
        engine.Player.Origin = (2890, 351);

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(PararoidS38).FullName || request.Source?.EndsWith(".PararoidS38Armor") == true)
                requests.Add(request);
        };
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        Require(Body().Entrance == PararoidS38Entrance.Assembly && requests.Count == 0 &&
            engine.Player.InputLocked && engine.CameraConstraintsBox.LeftTop == (2816, 256) &&
            engine.CameraConstraintsBox.Width == engine.Camera.Width && engine.CameraConstraintsBox.Height == engine.Camera.Height,
            "The activation gate did not reserve the arena while waiting for the camera.");
        engine.NoCameraConstraints = false;
        engine.Camera.NoConstraints = false;
        engine.Camera.FocusOn = engine.Player;
        for (int i = 0; i < 50 && requests.Count == 0; i++)
            BaseEngine.RunSingleFrame();
        Require(requests is [{ Command: 0x75, Context: "Song-12" }] && IsCachedVoicePlaying(0x75),
            "The first pulse did not start a cached Song-12 voice.");
        Require(engine.Camera.LeftTop == (2816, 256), "Normal camera following did not reach the arena anchor.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var expected = Finish();
        Require(expected.Select(r => r.Command).SequenceEqual(new byte[] { 0x75, 0x75, 0x2C }) &&
            expected.Select(r => r.Frame - requests[0].Frame).SequenceEqual(new long[] { 72, 145, 218 }) &&
            expected.All(r => r.Context == "Song-12"), "The three remaining cues did not follow the opening timeline.");

        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(Finish().SequenceEqual(expected), "The opening cues diverged after restoring the assembly.");

        for (int i = 0; i < 60; i++)
            BaseEngine.RunSingleFrame();
        Require(!engine.Player.InputLocked && engine.CameraConstraintsBox.LeftTop == (2816, 256),
            "The handoff must release the player while retaining the arena.");
        var attached = Body();
        BaseEngine.RunSingleFrame();
        Require(attached.Invincible && attached.Origin == (3022.75, 444.25) &&
            attached.CurrentAnimation.CurrentFrame == 71, "The body did not attach at the linked actor's coordinates.");
        for (int i = 0; i < 11; i++)
            BaseEngine.RunSingleFrame();
        Require(attached.Invincible && attached.CurrentAnimation.CurrentFrame == 72,
            "The assembly pose finished before its script's last marker.");
        BaseEngine.RunSingleFrame();
        Require(attached.Invincible && attached.CurrentAnimation.CurrentFrame == 73,
            "The assembly end marker did not expose the damageable body.");

        int firstCombatCue = requests.Count;
        bool takeoffVoice = false, landingVoice = false;
        for (int i = 0; i < 850 && !landingVoice; i++)
        {
            BaseEngine.RunSingleFrame();
            takeoffVoice |= IsCachedVoicePlaying(0x31);
            landingVoice |= IsCachedVoicePlaying(0x32);
        }
        var combatCues = requests.Skip(firstCombatCue).ToArray();
        Require(takeoffVoice && landingVoice &&
            combatCues.Any(r => r is { Command: 0x31, Context: "Song-12" }) &&
            combatCues.Any(r => r is { Command: 0x32, Context: "Song-12" }),
            "The linked chassis did not play cached native takeoff and landing voices.");

        // Cover the first assembly separately from the underground encounter.
        // Return to the same attached state for the existing defeat trace.
        using var attachedState = new MemoryStream();
        using (var writer = new BinaryWriter(attachedState, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var firstReceiver = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Enemy>()
            .Single(actor => actor.Alive && actor.GetType().Name == "PararoidS38Armor");
        engine.Player.Hurt(firstReceiver, firstReceiver.Health);
        CheckDetachment();
        BaseEngine.RunSingleFrame();
        Require(Body().Alive && !Body().Invincible, "The first free body did not survive chassis cleanup.");
        attachedState.Position = 0;
        using (var reader = new BinaryReader(attachedState, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Body().Health = 0;
        int firstBlast = requests.Count;
        for (int i = 0; i < 100; i++)
            BaseEngine.RunSingleFrame();
        using var defeatState = new MemoryStream();
        using (var writer = new BinaryWriter(defeatState, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var expectedEnding = EndDefeat();
        var blasts = requests.Skip(firstBlast).ToArray();
        Require(blasts.Length is 11 or 12 && blasts.All(r => r.Context == "Common" && r.Command is 0x23 or 0x26) &&
            blasts.Zip(blasts.Skip(1)).All(pair => pair.Second.Frame - pair.First.Frame == 16),
            "The defeat cues did not follow the native 16-update gate.");
        defeatState.Position = 0;
        using (var reader = new BinaryReader(defeatState, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(EndDefeat().SequenceEqual(expectedEnding), "The remaining defeat cues diverged after restoration.");
        CheckSecondEncounter();
        Console.WriteLine("Pararoid S-38 opening, arena, armor damage, audio, native jumps, reassembly and replay passed.");
        return 0;

        void Approach(PararoidS38Entrance entrance, int left, int top)
        {
            // Startup already populated the camera. Subsequent scans only admit
            // entering bands, so a direct jump past the marker leaves it dormant.
            var placements = engine.Entities.OfType<PararoidS38>().Where(actor => actor.Entrance == entrance).ToArray();
            Require(placements.Length == 1 && placements[0].SpawnOnCameraColumn,
                $"Expected one camera placement for {entrance}, found {placements.Length}.");
            var body = placements[0];
            var scanner = engine.Entities.OfType<CameraEventSpawner>().Single();
            int crossing = (body.PixelOrigin.X.Floor() & ~31) - engine.Camera.Width.Floor();
            engine.Camera.LeftTop = (crossing - 1, top);
            scanner.OnCameraUpdated();
            engine.Camera.LeftTop = (crossing, top);
            scanner.OnCameraUpdated();
            Require(body.Spawning, $"The camera did not admit {entrance} at {body.Origin} from {engine.Camera.LeftTop}.");
            engine.Camera.LeftTop = (left, top);
        }

        PararoidS38 Body() => engine.Entities.OfType<PararoidS38>().Single(actor => actor.Alive);

        void CheckSecondEncounter()
        {
            engine.Camera.FocusOn = null!;
            engine.Camera.NoConstraints = true;
            engine.Camera.StopMoving();
            Approach(PararoidS38Entrance.Underground, 3830, 1792);
            engine.Player.Origin = (3873, 1967);
            int previousRequests = requests.Count;
            for (int i = 0; i < 20; i++)
                BaseEngine.RunSingleFrame();
            Require(Body().Entrance == PararoidS38Entrance.Underground && Body().Health == 36 && engine.Player.InputLocked,
                "The second placement did not reserve its arena while waiting for the camera.");
            // $01:C440 adds 32 and 144 to the integer words at +05/+08.
            // A reused record retains both fractional bytes at +04/+07.
            Require(Body().PixelOrigin == (4000, 1888), "Unexpected underground placement.");
            var attachment = Body().Origin + (32, 144);
            engine.Camera.NoConstraints = false;
            engine.Camera.FocusOn = engine.Player;
            for (int i = 0; i < 100 && engine.Player.InputLocked; i++)
                BaseEngine.RunSingleFrame();
            Require(!engine.Player.InputLocked && Body().Origin == attachment && Body().Invincible,
                $"The second opening did not release X at its native underground attachment position {attachment}. " +
                $"Locked={engine.Player.InputLocked}, player={engine.Player.Origin}, camera={engine.Camera.LeftTop}, " +
                $"body={Body().Origin}, invincible={Body().Invincible}.");
            Require(requests.Count == previousRequests, "The second opening reused the assembly transformation sounds.");

            using var secondState = new MemoryStream();
            using (var writer = new BinaryWriter(secondState, Encoding.UTF8, leaveOpen: true))
                engine.Serialize(writer);
            var positions = ObserveSecondEncounter();
            Require(positions.Positions.Any(p => p != attachment) && Body().Invincible,
                "The second linked chassis did not emerge and expose the body.");
            secondState.Position = 0;
            using (var reader = new BinaryReader(secondState, Encoding.UTF8, leaveOpen: true))
                engine.Deserialize(reader);
            var replay = ObserveSecondEncounter();
            Require(replay.Positions.SequenceEqual(positions.Positions) && replay.Components.SequenceEqual(positions.Components),
                "The second encounter motion diverged after restoring its sidecar.");
            // Reproduce an older save's live chassis with no independent receiver.
            var oldReceiver = engine.Entities.Single(actor => actor.Alive && actor.GetType().Name == "PararoidS38Armor");
            oldReceiver.Kill();
            typeof(PararoidS38).GetField("armor", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .SetValue(Body(), null);
            for (int i = 0; i < 2; i++)
                BaseEngine.RunSingleFrame(); // Finish the deferred spawn.
            Require(engine.Entities.Any(actor => actor.Alive && !actor.MarkedToRemove &&
                actor.GetType().Name == "PararoidS38Armor"), "A legacy fighting chassis did not acquire its missing damage receiver.");
            CheckArmorDamage();
        }

        void CheckArmorDamage()
        {
            var body = Body();
            var receiver = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Enemy>()
                .Single(actor => actor.Alive && actor.GetType().Name == "PararoidS38Armor");
            Require(receiver.Health == 30 && body.Health == 36 && receiver.Hitbox.Width == 28 && receiver.Hitbox.Height == 44,
                "The chassis did not retain its separate native HP and hitbox.");
            int firstCue = requests.Count;
            engine.Player.ShootLemon();
            BaseEngine.RunSingleFrame();
            var shot = engine.Entities.OfType<XSharp.Engine.Entities.Weapons.BusterLemon>().Single(actor => actor.Alive);
            shot.Origin = receiver.Origin + (0, -13);
            shot.Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
            BaseEngine.RunSingleFrame();
            Require(receiver.Health < 30 && receiver.Health > 0 && body.Health == 36,
                "A live buster shot did not damage the independent armor receiver.");
            shot.Kill();
            engine.Player.Hurt(receiver, receiver.Health);
            Require(receiver.Health == 0 && receiver.ContactDamage == 0 && receiver.Hitbox.Width == 0 &&
                body.Health == 36 && body.Invincible,
                "Destroying the armor changed the saved body HP.");
            Require(requests.Skip(firstCue).Any(r => r is { Command: 0x24, Context: "Common" }),
                "Armor destruction did not queue its native 24 sound.");
            Require(requests.Skip(firstCue).Where(r => r.Context == "Common").Select(r => r.Command)
                .SequenceEqual(new byte[] { 0x20, 0x23, 0x24 }),
                "Damage and destruction did not use the native 20,23,24 sound ordering.");
            using var armorState = new MemoryStream();
            using (var writer = new BinaryWriter(armorState, Encoding.UTF8, leaveOpen: true))
                engine.Serialize(writer);
            CheckDetachment();
            armorState.Position = 0;
            using (var reader = new BinaryReader(armorState, Encoding.UTF8, leaveOpen: true))
                engine.Deserialize(reader);
            CheckDetachment();
            CheckReassembly();
        }

        void CheckReassembly()
        {
            bool sawJump = false, sawDebris = false;
            for (int i = 0; i < 4000 && !Body().Invincible; i++)
            {
                BaseEngine.RunSingleFrame();
                sawJump |= Body().Velocity.Y < 0;
                var fragments = engine.Entities.OfType<XSharp.Engine.Entities.Sprite>()
                    .Where(actor => actor.Alive && actor.GetType().Name == "PararoidS38Debris").ToArray();
                if (fragments.Length == 3 && !sawDebris)
                {
                    sawDebris = true;
                    using var debrisState = new MemoryStream();
                    using (var writer = new BinaryWriter(debrisState, Encoding.UTF8, leaveOpen: true))
                        engine.Serialize(writer);
                    var expectedDebris = ObserveDebris();
                    debrisState.Position = 0;
                    using (var reader = new BinaryReader(debrisState, Encoding.UTF8, leaveOpen: true))
                        engine.Deserialize(reader);
                    Require(ObserveDebris().SequenceEqual(expectedDebris), "Exit debris diverged after state restoration.");
                }
            }
            Require(sawJump && sawDebris && Body().Invincible && Body().PixelOrigin.Y > engine.Camera.Top + 256,
                "The free body did not jump and descend into its native reassembly path.");
            using var rebuildState = new MemoryStream();
            using (var writer = new BinaryWriter(rebuildState, Encoding.UTF8, leaveOpen: true))
                engine.Serialize(writer);
            var expected = FinishReassembly();
            rebuildState.Position = 0;
            using (var reader = new BinaryReader(rebuildState, Encoding.UTF8, leaveOpen: true))
                engine.Deserialize(reader);
            Require(FinishReassembly().SequenceEqual(expected), "The new linked chassis diverged after restoring reassembly.");
        }

        string[] ObserveDebris()
        {
            var trace = new List<string>();
            bool captured = false;
            for (int i = 0; i < 20; i++)
            {
                BaseEngine.RunSingleFrame();
                foreach (var fragment in engine.Entities.OfType<XSharp.Engine.Entities.Sprite>()
                    .Where(actor => actor.Alive && actor.GetType().Name == "PararoidS38Debris").OrderBy(actor => actor.Index))
                {
                    Require(fragment.CurrentAnimation.CurrentFrame is >= 0 and <= 2,
                        "Exit debris selected a whole-enemy frame.");
                    trace.Add($"{i}:{fragment.Index}:{fragment.Origin}:{fragment.Velocity}:{fragment.Visible}:{fragment.CurrentAnimation.CurrentFrame}");
                    if (capturePath != null && fragment.Visible && !captured)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
                        using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
                        captured = true;
                    }
                }
            }
            Require(trace.Count > 0, "Exit debris was not observed in flight.");
            return trace.ToArray();
        }

        XSharp.Math.Fixed.Geometry.Vector[] FinishReassembly()
        {
            var positions = new List<XSharp.Math.Fixed.Geometry.Vector>();
            for (int i = 0; i < 60; i++)
            {
                BaseEngine.RunSingleFrame();
                positions.Add(Body().Origin);
            }
            Require(engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Enemy>().Any(actor => actor.Alive &&
                actor.GetType().Name == "PararoidS38Armor" && actor.Health == 30),
                "Reassembly did not create a new native 30-HP armor receiver.");
            return positions.ToArray();
        }

        void CheckDetachment()
        {
            int wait = 0;
            while (Body().Invincible && wait < 512)
            {
                BaseEngine.RunSingleFrame();
                wait++;
                Require(engine.Entities.OfType<XSharp.Engine.Entities.Sprite>().Any(actor =>
                    actor.Alive && actor.Visible && actor.GetType().Name == "PararoidS38CenterVisual"),
                    "The armor center vanished before body release.");
            }
            Require(wait >= 132 && !Body().Invincible && Body().Health == 36,
                "The chassis did not finish the active action before releasing the saved body.");
            Require(engine.Entities.Count(actor => actor.Alive && actor.GetType().Name is
                "PararoidS38CenterVisual" or "PararoidS38Limb") == 2 &&
                !engine.Entities.Any(actor => actor.Alive && actor.GetType().Name == "PararoidS38Part"),
                "The descending center and feet must outlive the upper guard and both arm pairs.");
            using var releasedState = new MemoryStream();
            using (var writer = new BinaryWriter(releasedState, Encoding.UTF8, leaveOpen: true))
                engine.Serialize(writer);
            for (int visit = 0; visit < 128; visit++)
                BaseEngine.RunSingleFrame();
            Require(engine.Entities.Any(actor => actor.Alive && actor.GetType().Name == "PararoidS38CenterVisual"),
                "The center's final display visit was skipped.");
            BaseEngine.RunSingleFrame();
            Require(!engine.Entities.Any(actor => (actor.Alive || actor.Spawning) && actor.GetType().Name is
                "PararoidS38Junk" or "PararoidS38Components" or "PararoidS38Part" or
                "PararoidS38CenterVisual" or "PararoidS38Limb"),
                "The final armor submission left an active component.");
            releasedState.Position = 0;
            using var reader = new BinaryReader(releasedState, Encoding.UTF8, leaveOpen: true);
            engine.Deserialize(reader);
        }

        (XSharp.Math.Fixed.Geometry.Vector[] Positions, string[] Components) ObserveSecondEncounter()
        {
            var positions = new List<XSharp.Math.Fixed.Geometry.Vector>();
            var components = new List<string>();
            for (int i = 0; i < 850; i++)
            {
                BaseEngine.RunSingleFrame();
                positions.Add(Body().Origin);
                var pieces = engine.Entities.OfType<XSharp.Engine.Entities.Sprite>()
                    .Where(actor => actor.Alive && !actor.MarkedToRemove &&
                        actor.GetType().Name is "PararoidS38Part" or "PararoidS38CenterVisual" or "PararoidS38Limb")
                    .OrderBy(actor => actor.Index).ToArray();
                if (i > 2)
                {
                    Require(pieces.Length == 7, "The chassis should retain two guards, two arms, two ornaments and the center.");
                    var contacts = pieces.OfType<XSharp.Engine.Entities.Enemies.Enemy>().ToArray();
                    Require(contacts.Count(part => part.ReflectShots) == 2 && contacts.Count(part => part.IgnoreShots) == 2,
                        "Only the upper guard and feet should receive weapons.");
                }
                foreach (var piece in pieces)
                {
                    bool limb = piece.GetType().Name == "PararoidS38Limb";
                    Require(piece.CurrentAnimation.CurrentFrame < 41 && (limb ?
                        piece is XSharp.Engine.Entities.Enemies.Enemy enemy && enemy.ContactDamage == 2 :
                        !piece.CheckTouchingEntities), "A component used the wrong contact policy or an unresolved native pose.");
                    components.Add($"{i}:{piece.GetType().Name}:{piece.Origin}:{piece.Direction}:{piece.CurrentAnimation.CurrentFrame}:{piece.Visible}");
                }
                if (capturePath != null && i == 500)
                {
                    using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, capturePath + ".components.png", SharpDX.Direct3D9.ImageFileFormat.Png);
                }
            }
            return (positions.ToArray(), components.ToArray());
        }

        NativeSoundRequest[] EndDefeat()
        {
            int first = requests.Count;
            for (int i = 0; i < 79; i++)
                BaseEngine.RunSingleFrame();
            Require(Body().Health == 0 && engine.CameraConstraintsBox.Width == engine.Camera.Width,
                "The arena opened before the 180th defeat update.");
            BaseEngine.RunSingleFrame();
            var bounds = engine.CameraConstraintsBox;
            Require(!engine.Entities.OfType<PararoidS38>().Any(actor => actor.Alive) &&
                bounds.Left == 2816 && bounds.Right == previousBounds.Right &&
                bounds.Top == previousBounds.Top && bounds.Bottom == previousBounds.Bottom,
                $"Defeat did not restore camera edges. Before {previousBounds.LeftTop}..{previousBounds.RightBottom}, " +
                $"after {bounds.LeftTop}..{bounds.RightBottom}, live bodies {engine.Entities.OfType<PararoidS38>().Count(actor => actor.Alive)}.");
            return requests.Skip(first).ToArray();
        }

        NativeSoundRequest[] Finish()
        {
            int first = requests.Count;
            for (int i = 0; i < 218; i++)
                BaseEngine.RunSingleFrame();
            Require(IsCachedVoicePlaying(0x2C), "The transformation burst did not use its cached voice.");
            for (int i = 0; i < 59; i++)
                BaseEngine.RunSingleFrame();
            var body = Body();
            Require(body.Origin == (3017.75, 443.25),
                $"The imported solid map did not stop the body at the recorded position: {body.Origin}.");
            return requests.Skip(first).ToArray();
        }

        bool IsCachedVoicePlaying(int command) => new[] { 4, 6, 7 }.Any(index =>
            engine.GetSoundChannelByIndex(index).Stream.Source?.Names.Contains($"Native/X2/Song-12/{command:X2}") == true);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
