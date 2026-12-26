using System.Text;
using Keys = XSharp.Engine.Keys;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using BossState = XSharp.Bosses.X2.OverdriveOstrichControl.State;
using RocketState = XSharp.Bosses.X2.OverdriveRocketControl.State;

internal static class OverdriveRocketSmoke
{
    internal static int Run(BaseEngine engine, Action<XSharp.Engine.Keys> input,
        Func<int[]> readStagePixels, Func<Sprite, int[]> readSpritePixels)
    {
        bool rematch = engine.CurrentStage == 12;
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage is not (7 or 12) ||
            engine.CurrentCheckpoint?.Point != (rematch ? 0 : 2))
            throw new InvalidOperationException("Use X2/07 at checkpoint 2 or X2/12 at checkpoint 0.");

        var rocket = engine.Entities.OfType<OverdriveRocket>().SingleOrDefault();
        var boss = engine.Entities.OfType<OverdriveOstrich>().Single();
        var player = engine.Player;
        var camera = engine.Camera;
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += sounds.Add;
        Require(player.Alive && !player.PlayerSpawning && !player.NoClip && !player.InputLocked,
            "Expected control of the live player after teleporting.");
        int boarded = 0, transferred = 0;
        int pulse = 0, renewals = 0;
        Require(!boss.Alive && !boss.Spawning && boss.SpawnOnCameraColumn && boss.Rematch == rematch,
            "Expected the dormant stage-specific encounter.");
        if (rematch)
        {
            Require(rocket == null && boss.Origin == new Vector(1576, 1932), "Incorrect fortress placement.");
            engine.SetCameraConstraints((1536, 1920), Array.Empty<Vector>(),
                new CameraConstraintRequest(1280, 2048, 1792, 2016, CameraConstraintEdges.All));
            camera.FocusOn = null!;
            camera.StopMoving();
            player.Origin = (1456, 1864);
            player.Velocity = Vector.NULL_VECTOR;
            camera.SetOrigin((1439, 1920), false);
            BaseEngine.RunSingleFrame();
            camera.SetOrigin((1440, 1920), false);
            camera.FocusOn = player;
            Until(() => boss.Alive, 30, "The fortress camera did not admit Ostrich.");
        }
        else
        {
            if (rocket == null) throw new InvalidOperationException("Missing stage 07 rocket.");
            Require(rocket.Origin == new Vector(7424, 5040) && rocket.SpawnOnCameraColumn && !rocket.Alive && !rocket.Spawning,
                "Missing dormant rocket placement at event 122.");
            Require(boss.Origin == new Vector(6184, 908) && boss.SpawnOnCameraColumn && !boss.Alive && !boss.Spawning,
                "Missing dormant Ostrich placement at event 99.");

            // Expose the rocket column and cross the original standard door on foot.
            engine.SetCameraConstraints((7296, 4992), Array.Empty<Vector>(),
                new CameraConstraintRequest(7168, 7424, 4864, 5088, CameraConstraintEdges.All));
            Position(7376, 5040, 7168);
            Until(() => rocket.Alive, 12, "Rocket did not stream in at the right edge.");
            var control = rocket.Control;
            Require(control.Mode == RocketState.WaitingForPlayer, "Rocket activated west of the gate.");

            input(XSharp.Engine.Keys.RIGHT);
            Until(() => player.CrossingBossDoor, 120, "The stage 07 door did not admit X.");
            Until(() => !player.CrossingBossDoor && !player.InputLocked, 300, "The standard door blocked the rocket room.");
            Until(() => player.Origin.X >= 7664, 260, "Could not reach the launch shaft.");
            input(XSharp.Engine.Keys.NONE);
            Require(!engine.BossBattle && control.Mode != RocketState.WaitingForPlayer,
                "The standard door must lead to the rocket without starting the boss.");
            Require(rocket.Origin == new Vector(7808, 4992), "The rocket did not move to the launch shaft.");
            Until(() => control.Mode == RocketState.WaitingForBoarding, 64, "Launch pad did not become available.");

            // The shoulder is 85 pixels above the corridor. Jump from the
            // wall of the shaft to land on the left pad without teleporting.
            input(Keys.RIGHT);
            Until(() => player.Origin.X >= 7718 && player.Landed, 80, "The shaft floor is unreachable.");
            input(Keys.LEFT | Keys.JUMP);
            Until(() => player.BlockedLeft && player.Origin.Y <= 5006, 40, "Could not reach the left shaft wall.");
            input(Keys.LEFT);
            int pushOff = frame + 2;
            Until(() => frame == pushOff, 2, "Wall jump setup did not finish.");
            input(Keys.LEFT | Keys.JUMP | Keys.DASH);
            Until(() => player.Velocity.X > 0, 20, "The wall jump did not leave the shaft wall.");
            input(Keys.RIGHT | Keys.JUMP);
            Until(() => player.Origin.X >= 7780, 60, "Could not clear the launch pad.");
            input(Keys.NONE);
            Until(() => control.Mode == RocketState.Countdown, 90, "Shoulder contact did not start the countdown.");
            boarded = frame;
            for (int tick = 1; tick <= 120; tick++)
            {
                var offset = new Vector(0, tick < 120 && (tick & 1) == 0 ? 3 : 0);
                Require(rocket.CameraShakeActive == (tick < 120) && rocket.CameraShakeOffset == offset &&
                    engine.WorldCameraLeftTop == camera.LeftTop + offset,
                    $"Boarding pulse {tick}: expected {offset}, received {rocket.CameraShakeOffset}.");
                int next = frame + 1;
                Until(() => frame == next, 1, "Countdown stopped.");
            }
            Until(() => control.Mode == RocketState.Accelerating, 180, "Countdown did not ignite the rocket.");
            Until(() => control.Mode == RocketState.Braking, 210, "Ascent never reached braking.");
            Require(player.Origin.Y < 4400 && camera.Top < 4608, "Player or camera stayed in the launch room.");
            Until(() => control.Mode == RocketState.Whitening, 450, "Ascent did not reach the transfer effect.");
            Require(player.Origin.Y < 2752 && !boss.Alive && !boss.Spawning, "Player lost the rocket or boss spawned before transfer.");
            Until(() => control.Mode == RocketState.Falling, 96, "Rocket never released the player.");
            Require(renewals is 15 or 16 && pulse == 0, "Wrong ascent renewal count or pulse still active on transfer.");
            transferred = frame;
            Require(transferred - boarded == 695 && !player.Static && !player.InputLocked, "Transfer did not release the player on schedule.");
            Require(engine.Palette == 2, "The transfer did not switch to the arena palette.");
            Require(player.Origin.X >= 5984 && player.Origin.X < 6240 && player.Origin.Y < 128 &&
                camera.Top < 128 && !boss.Alive && !boss.Spawning, "Unexpected arena transfer or premature boss admission.");

            Until(() => boss.Alive, 360, "The falling camera did not admit Ostrich.");
        }
        int admitted = frame;
        Require(boss.Control.Mode == BossState.AwaitPlayer && !player.Landed && !engine.BossBattle,
            "Ostrich did not wait for the airborne player.");
        Until(() => player.Landed && player.InputLocked &&
            boss.Control.Mode is BossState.AwaitRoom or BossState.Approach, 180,
            "Ostrich did not take control on landing.");
        Require(boss.Alive && player.Origin.Y >= (rematch ? 1900 : 900) && player.Origin.Y < (rematch ? 2016 : 1024),
            "The player did not land in the expected arena.");
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossBattle && engine.BossIntroducing,
            "The stage did not acquire the camera-admitted boss on landing.");

        int landed = frame;
        Until(() => boss.Control.Mode == BossState.Fill, 1200, "Ostrich did not begin filling HP.");
        int filling = frame;
        Until(() => !engine.BossIntroducing, 80, "The player was not released at battle start.");
        int battle = frame;
        Require(engine.BossBattle && boss.Health == 32 && boss.Control.Health == 32 && boss.HealthHUD.Visible &&
            !player.InputLocked && !player.Static && battle - filling == 66, "HP or battle admission mismatch.");
        Require(rocket?.Alive != true && !engine.Entities.OfType<OverdriveRocketNose>().Any(n => n.Alive),
            "The launch solids remained in the arena.");
        Require(sounds.Count(r => r.Command == 0x15 && r.Action == "Overdrive Ostrich") == 32, "Incorrect HP fill cues.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing intro or combat music request.");
        var bar = boss.HealthHUD;
        engine.PlayerGodMode = true;
        // Inject live projectiles at the receiver, keeping the actual weapon, damage,
        // immunity and defeat paths independent of player navigation and RNG.
        int hit = 0;
        for (int shots = 1; shots <= 11; shots++)
        {
            Until(() => boss.Visible && boss.Control.ReceiverRow == 13 && !boss.Runner.Active, 1200, "No vulnerable combat pose.");
            X2CrystalHunterWeapon crystal = engine.Entities.Create<X2CrystalHunterWeapon>(new
            {
                Origin = boss.Hitbox.Center, PlayerOwner = player, InitialDirection = Direction.RIGHT
            });
            int before = boss.Health.Floor();
            crystal.Spawn();
            Until(() => boss.Health < before, 20, "Crystal Hunter did not reach the receiver.");
            if (shots == 1)
            {
                hit = frame;
                VerifyRecoilRestore();
            }
            int expected = Math.Max(0, 32 - shots * 3);
            Require(boss.Health == expected && boss.Control.Health == expected &&
                boss.Control.Mode == (expected == 0 ? BossState.Dying : BossState.Recoil),
                "Crystal Hunter damage or recoil mismatch.");
        }
        int defeated = frame;
        int poseChanges = 0, burstPixels = 0, blackPixels = 0, whitePixels = 0, restoredTiles = 0;
        VerifyRenderedDefeat();
        Until(() => !boss.Alive, 4, "The defeated boss remained in the arena.");
        Require(boss.Control.Mode == BossState.Finished && !bar.Alive,
            "The defeated encounter did not retire its HUD.");
        if (rematch)
            Require(!engine.BossBattle && engine.Boss == null && !player.InputLocked && music.LastOrDefault() == 0x2C,
                "The rematch did not restore fortress control and music.");
        else
            Require(player.InputLocked, "The stage victory sequence did not take control.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            overdriveRocket = !rematch, rematch, boarded, transferred, admitted, landed, filling, battle, hit, defeated, retired = frame,
            poseChanges, burstPixels, blackPixels, whitePixels, restoredTiles,
            playerX = player.Origin.X.Floor(), playerY = player.Origin.Y.Floor(),
            cameraLeft = camera.Left.Floor(), cameraTop = camera.Top.Floor(),
            admission = boss.Control.Mode.ToString(), player.InputLocked, engine.BossIntroducing, noRom = engine.ROMPath == null
        }));
        return 0;

        void VerifyRenderedDefeat()
        {
            // $08:EA29 selects group $49, script $15. The script at $2F:CDD9
            // shows image 49 for five visits, then image 50 through the hold.
            // All deadlines below use the lethal contact as the external clock.
            int firstSound = sounds.Count;
            Require(player.InputLocked && !boss.Exploding && boss.Control.Script == 0x15 &&
                boss.Control.Frame == 49 && boss.CurrentAnimation.CurrentFrame == 49,
                "Lethal damage did not enter the first hurt pose.");
            At(4);
            Require(!boss.Exploding && boss.CurrentAnimation.CurrentFrame == 49, "First hurt pose ended early.");
            var first = BodyPixels();
            At(5);
            Require(!boss.Exploding && boss.CurrentAnimation.CurrentFrame == 50, "Second hurt pose missed its deadline.");
            var second = BodyPixels();
            poseChanges = Enumerable.Range(0, first.Length).Count(i => first[i] != second[i]);
            Require(first.Count(Visible) > 64 && second.Count(Visible) > 64 && poseChanges > 8,
                $"DX9 hurt poses were absent or identical ({poseChanges} changed pixels).");

            // $2A:BFE7 initializes +$34. $2A:BFFC decrements on the next
            // 60 visits and $2A:C016 requests the task on a separate visit.
            At(61);
            Require(player.InputLocked && !boss.Exploding && boss.CurrentAnimation.CurrentFrame == 50,
                "The shared opening did not preserve the second pose.");
            At(62);
            Require(boss.Exploding && boss.ExplodingFrameCounter == 0 && !Commands().Any(),
                "The task was not requested exactly 62 updates after lethal contact.");
            var normal = StageAt(0);
            Require(Commands().SingleOrDefault() is { Command: 0x23 or 0x26 },
                "The first native burst was not requested at count zero.");
            var blast = engine.Entities.OfType<Sprite>().SingleOrDefault(s =>
                s.Alive && !s.MarkedToRemove && s.Visible && s.SpriteSheetName == "Explosion");
            Require(blast != null, "No live first burst.");
            var blastImage = NativePixels(readSpritePixels(blast!));
            burstPixels = Enumerable.Range(0, normal.Length).Count(i => Visible(blastImage[i]) && normal[i] == blastImage[i]);
            Require(burstPixels > 8, $"The first burst was missing from the composited frame ({burstPixels} pixels).");

            // The upper OBJ banks darken while scenery saturates. Isolate the
            // body only to locate opaque pixels, then read their real colors
            // from the full stage, including any overlapped smoke and bursts.
            var blue = StageAt(62);
            var flash = StageAt(70);
            var afterFlash = StageAt(72);
            var dark = StageAt(246);
            var silhouette = BodyPixels();
            blackPixels = Enumerable.Range(0, dark.Length).Count(i => Visible(silhouette[i]) && dark[i] == 0);
            Require(blackPixels > 16, $"No black body on the white stage ({blackPixels} pixels).");
            var bright = StageAt(368);
            silhouette = BodyPixels();
            whitePixels = Enumerable.Range(0, bright.Length).Count(i => Visible(silhouette[i]) && White(bright[i]));
            Require(whitePixels > 64, $"The body did not rise to white ({whitePixels} pixels).");

            // At 487 both the boss and the tiles can already be white. Drawing
            // the actual actor alone distinguishes a late hide from a whiteout.
            StageAt(487);
            Require(BodyPixels().Count(Visible) > 64 && Commands().Count() == 63 &&
                Commands().All(c => c.Command is 0x23 or 0x26), "Early body removal or incorrect burst count.");
            StageAt(488);
            Require(!BodyPixels().Any(Visible) && Commands().Count() == 64 && Commands().Last().Command == 0x29,
                "The last body submission or the $29 cue missed count 488.");
            var restored = StageAt(520);
            for (int i = 0; i < normal.Length; i++)
            {
                // $00:93A8 raises blue, briefly flashes all channels and
                // restores the saved scenery. Ignore moving and occluded tiles.
                if ((normal[i] & 255) < 224 && (normal[i] & 0xFFFF00) == (blue[i] & 0xFFFF00) &&
                    (blue[i] & 255) >= 247 && White(flash[i]) && afterFlash[i] == blue[i] &&
                    White(dark[i]) && White(bright[i]) && restored[i] == normal[i])
                    restoredTiles++;
            }
            Require(restoredTiles > 512, $"Too few scenery pixels followed the X2 palette sequence ({restoredTiles}).");
            At(63 + 580);
            Require(boss.Exploding && boss.Control.Mode == BossState.Dying && player.InputLocked,
                "The final hold ended before $2A:C07F wrote the completion byte.");
            At(63 + 581);
            Require(!boss.Exploding && boss.Control.Mode == BossState.Finished && Commands().Count() == 64,
                "Ostrich missed the first completion poll or replayed a cue.");

            void At(int delay)
            {
                int target = defeated + delay;
                Until(() => frame == target, target - frame, $"Missed lethal + {delay}.");
            }

            int[] StageAt(int count)
            {
                At(63 + count);
                Require(boss.Exploding && boss.ExplodingFrameCounter == count + 1,
                    $"Incorrect explosion clock at count {count}.");
                return NativePixels(readStagePixels());
            }

            IEnumerable<NativeSoundRequest> Commands() => sounds.Skip(firstSound).Where(c =>
                c.Game == OriginalGame.X2 && c.Source == typeof(OverdriveOstrich).FullName &&
                c.Command is 0x23 or 0x26 or 0x29);
            int[] BodyPixels() => NativePixels(readSpritePixels(boss));
            static bool Visible(int rgb) => rgb != 0x010203;
            static bool White(int rgb) => (rgb >> 16) >= 247 && ((rgb >> 8) & 255) >= 247 && (rgb & 255) >= 247;

            int[] NativePixels(int[] source)
            {
                int scale = (int)Math.Sqrt(source.Length / (256 * 224));
                Require(scale > 0 && source.Length == 256 * 224 * scale * scale, "Unexpected stage dimensions.");
                var result = new int[256 * 224];
                for (int y = 0; y < 224; y++)
                for (int x = 0; x < 256; x++)
                    result[y * 256 + x] = source[(y * scale + scale / 2) * 256 * scale + x * scale + scale / 2] & 0xFFFFFF;
                return result;
            }
        }

        void VerifyRecoilRestore()
        {
            using var save = new MemoryStream();
            using (var writer = new BinaryWriter(save, Encoding.UTF8, true))
                engine.Serialize(writer);
            var expected = Observe();
            save.Position = 0;
            using (var reader = new BinaryReader(save, Encoding.UTF8, true))
                engine.Deserialize(reader);
            player = engine.Player;
            camera = engine.Camera;
            boss = engine.Entities.OfType<OverdriveOstrich>().Single(e => e.Alive);
            bar = boss.HealthHUD;
            Require(ReferenceEquals(engine.Boss, boss) && engine.BossBattle && !engine.BossIntroducing,
                "The room lost its boss after loading the snapshot.");
            Require(expected.SequenceEqual(Observe()), "Resuming during recoil changed the subsequent fight.");
            frame += expected.Length;

            string[] Observe()
            {
                var trace = new string[20];
                for (int i = 0; i < trace.Length; i++)
                {
                    BaseEngine.RunSingleFrame();
                    trace[i] = JsonSerializer.Serialize(new
                    {
                        engine.RNG.Value, boss.Control.Mode, boss.Control.Step, boss.Control.Timer, boss.Control.HitTimer,
                        boss.Control.Frame, x = boss.Origin.X.RawValue, y = boss.Origin.Y.RawValue,
                        hp = boss.Health.RawValue, gauge = bar.Value.RawValue, bar.Visible,
                        playerX = player.Origin.X.RawValue, playerY = player.Origin.Y.RawValue,
                        cx = camera.Left.RawValue, cy = camera.Top.RawValue
                    });
                }
                return trace;
            }
        }

        void Position(int x, int y, int left)
        {
            camera.FocusOn = null!;
            camera.StopMoving();
            player.Origin = (x, y);
            player.Velocity = Vector.NULL_VECTOR;
            camera.SetOrigin((left + 128, 4992), false);
            camera.FocusOn = player;
        }

        void Until(Func<bool> condition, int budget, string failure)
        {
            while (!condition() && budget-- > 0)
            {
                var phase = rocket?.Control.Mode;
                BaseEngine.RunSingleFrame();
                frame++;
                if (rocket != null && phase is RocketState.Accelerating or RocketState.Braking or RocketState.Whitening)
                {
                    // $09CC is an eight-bit source clock. Only the two moving phases can refresh it.
                    var clock = engine.Entities.OfType<ILogicClockSource>().FirstOrDefault(c =>
                        c is Entity { Alive: true, MarkedToRemove: false });
                    long tick = clock?.LogicCounter ?? engine.FrameCounter;
                    if (phase != RocketState.Whitening && (tick & 31) == 0)
                    {
                        pulse = 32;
                        renewals++;
                    }
                    if (pulse > 0) pulse--;
                    var offset = new Vector(0, pulse > 0 && (pulse & 1) == 0 ? 3 : 0);
                    Require(rocket.CameraShakeActive == (pulse > 0) && rocket.CameraShakeOffset == offset &&
                        engine.WorldCameraLeftTop == camera.LeftTop + offset, $"Unexpected ascent shake at tick {tick}.");
                }
                Require(player.Alive && !player.Dying && ReferenceEquals(player, engine.Player),
                    "Player died or restarted during the rocket transition.");
            }
            Require(condition(), failure);
        }

        void Require(bool ok, string failure)
        {
            if (ok) return;
            string ride = rocket?.Alive == true ? rocket.Control.Mode.ToString() : "inactive";
            string encounter = boss.Alive ? boss.Control.Mode.ToString() : "inactive";
            throw new InvalidOperationException($"{failure} Frame={frame}, rocket={ride}@{rocket?.Origin}, " +
                $"player={player.Origin}, landed={player.Landed}, locked={player.InputLocked}, " +
                $"camera={camera.LeftTop}, boss={encounter}@{boss.Origin} hp={boss.Health} music={string.Join(",", music)}.");
        }
    }
}
