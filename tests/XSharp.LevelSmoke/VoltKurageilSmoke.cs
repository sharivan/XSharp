using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;
using Keys = XSharp.Engine.Keys;

internal static class VoltKurageilSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, Func<int[]> readPixels, Action<Action?> beforePresent)
    {
        int frame = 0, ticks = 0;
        var player = engine.Player;
        var boss = engine.Entities.OfType<VoltKurageil>().Single();
        engine.NativeSoundRequested += cue => { if (cue.Command == 0x15 && boss.Alive) ticks++; };
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        Require(!boss.Alive && !boss.Spawning, "early spawn");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 800, "opening"); }
        finally { input(Keys.NONE); }
        Until(() => boss.Alive && engine.BossBattle, 600, "admission");
        int admission = frame;
        Require(engine.Boss == boss && engine.BossIntroducing && player.InputLocked &&
            boss.Room == new Vector(4352, 256), "wrong room or boss");
        Until(() => boss.Control.Phase == KurageilPhase.Fill, 480, "walk");
        Require(player.Origin.X == 4600 && !player.ScriptedWalking, "walk end");
        Until(() => !engine.BossIntroducing, 80, "introduction");
        Require(boss.Health == 32 && ticks == 32 && !player.InputLocked && boss.Visible &&
            boss.Palette != null, "HP fill and indexed BG2 page");
        // The effective edge follows the camera as X rises. The boss writes the destination.
        var limits = engine.Entities.OfType<X3CameraBoundsController>().Single();
        Require(limits.RequestedBounds.MinY == 456 && limits.RequestedBounds.MaxY == 512 &&
            engine.CameraConstraintsBox.Top >= 456 && engine.CameraConstraintsBox.Bottom == 736 &&
            engine.CameraConstraintsBox.Right == 4864 && engine.Camera.Top >= 456, "room limits");
        Require(engine.CurrentX3WaterReference == 512 && engine.CurrentWaterSurfaceAt(4600) == 512 &&
            player.Underwater, "water");
        Require(engine.Entities.OfType<KurageilAttachment>().Count(p => p.Alive) == 5, "attachments");
        engine.PlayerGodMode = player.NoClip = true;
        foreach (var (offset, port, kind, pose) in new[]
        {
            (new Vector(0, 120), KurageilPort.Bottom, KurageilShot.Homing, 5),
            (new Vector(-108, -80), KurageilPort.UpperLeft, KurageilShot.Spiral, 1),
            (new Vector(120, 80), KurageilPort.LowerRight, KurageilShot.Returning, 4)
        })
        {
            Until(() => boss.Control.Phase == KurageilPhase.Tracking && boss.Control.Timer == 1, 140, "tracking");
            player.Origin = boss.Origin + offset;
            Until(() => boss.Control.Phase == KurageilPhase.Opening, 2, "opening port");
            Require(boss.Control.Port == port && boss.CurrentAnimation.CurrentFrame == pose, "port");
            Until(() => engine.Entities.OfType<VoltKurageilShot>().Any(p => p.Alive && p.Control.Kind == kind), 150, "launch");
            Require(engine.Entities.OfType<KurageilAttachment>().Any(p => p.Visible && p.Port == port &&
                p.Origin == boss.Room + boss.Control.Position(port)), "attachment");
            Until(() => boss.Control.Phase == KurageilPhase.Tracking, 480, "recovery");
            Require(boss.CurrentAnimation.CurrentFrame == 0, "BG2 restore");
            Require(limits.RequestedBounds.MinY == 456 && limits.RequestedBounds.MaxY == 512 &&
                engine.Camera.Top >= 456 && engine.Camera.Top <= 512, "tracking bounds");
            if (port == KurageilPort.UpperLeft)
                Require(limits.EffectiveBounds.MinY == 456 && engine.Camera.Top == 456, "upper camera follow");
        }
        player.Hurt(boss, 32);
        Require(boss.Exploding && boss.Health == 0, "defeat");
        int defeat = frame;
        int pixels = MeasureDefeat();
        Until(() => !boss.Alive, 700 - (frame - defeat), "explosions");
        Require(!engine.Entities.OfType<KurageilAttachment>().Any(p => p.Alive) &&
            !engine.Entities.OfType<VoltKurageilShot>().Any(p => p.Alive), "orphaned parts");
        Console.WriteLine($"Volt Kurageil OK. Admission {admission}, {ticks} HP ticks, three attacks, defeat {defeat}, {pixels} BG2 pixel samples, cleanup {frame}.");
        return 0;

        int MeasureDefeat()
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic;
            var present = typeof(BaseEngine).GetField("presentationOnly", flags)!;
            var planes = new[] { "drawBackground", "drawDownLayer", "drawUpLayer" }
                .Select(name => typeof(BaseEngine).GetField(name, flags)!).ToArray();
            Until(() => boss.ExplodingFrameCounter >= 92, 700, "worker hold");
            var source = Enumerable.Range(1, 15).Select(i => boss.Palette.GetColor(i)).ToArray();
            Color fill = default;
            int measured = 0;

            // $3C:BBE7 alternates the closed BG2 page. $3C:BC04 enters
            // $3F:E1C9 on visit 32. Task $00:96F6 starts on 93.
            Check(92, 0, 0, 0);
            Check(93, 0, 0, 0);
            Check(94, 0, 0, 0);
            Check(96, 0, 0, 1);
            Check(156, 0, 0, 31);
            Check(164, 31, 31, 31); // first white flash
            Check(166, 0, 0, 31);
            Check(248, 0, 31, 31);
            Check(340, 31, 31, 31); // BG2 is white while upper OBJ is black
            Check(580, 31, 31, 31);
            Check(582, 31, 31, 31); // $3C:BC17 clears BG2 even on an even visit
            return measured;

            int[] Draw()
            {
                int[]? pixels = null;
                beforePresent(() => pixels = readPixels());
                BaseEngine.RunSingleFrame();
                return pixels ?? throw new InvalidOperationException("Missing Kurageil DX9 readback.");
            }

            void Check(int visit, int red, int green, int blue)
            {
                Until(() => boss.ExplodingFrameCounter >= visit, 700 - (frame - defeat), "BG2 sampling point");
                bool shown = visit < 582 && (visit & 1) == 0;
                Require(boss.ExplodingFrameCounter == visit && boss.CurrentAnimation.CurrentFrame == 0 &&
                    boss.Visible == shown && engine.CurrentWaterSurface == 512, $"closed BG2 page at visit {visit}");
                if (visit <= 93) fill = engine.ForegroundPalette.GetColor(14);

                // Kurageil's moving BG2 page is an indexed world sprite. Isolate
                // it against black so a white scene cannot conceal a white page.
                // The two presentations retain water, HUD, smoke and live shots.
                var background = engine.BackgroundColor;
                var enabled = planes.Select(p => (bool)p.GetValue(engine)!).ToArray();
                long clock = engine.FrameCounter;
                var seed = engine.RNG.Value;
                bool wasPresenting = (bool)present.GetValue(engine)!;
                int[] normal, flipped;
                try
                {
                    present.SetValue(engine, true);
                    foreach (var plane in planes) plane.SetValue(engine, false);
                    engine.BackgroundColor = Color.Black;
                    normal = Draw();
                    boss.Visible = !shown;
                    flipped = Draw();
                }
                finally
                {
                    beforePresent(null);
                    boss.Visible = shown;
                    engine.BackgroundColor = background;
                    for (int i = 0; i < planes.Length; i++) planes[i].SetValue(engine, enabled[i]);
                    present.SetValue(engine, wasPresenting);
                }
                Require(engine.FrameCounter == clock && engine.RNG.Value == seed &&
                    boss.ExplodingFrameCounter == visit, "BG2 readback changed simulation");
                if (visit == 582)
                {
                    Require(normal.AsSpan().SequenceEqual(flipped), "BG2 resubmitted after the hide latch");
                    return;
                }

                // Below the eight-line surface strip the X3 BG3 fill is
                // foreground slot 14. Compare the DX9 shader to the CPU half-add.
                static int Add(int c, int step) => System.Math.Min(31, (c >> 3) + step) << 3;
                Color Tint(Color c) => new(Add(c.R, red), Add(c.G, green), Add(c.B, blue), 255);
                var water = new XSharp.Graphics.Snes.SnesWaterColor(Tint(fill));
                var expected = source.Select(c => water.Apply(Tint(c)).ToBgra() & 0xFFFFFF).ToHashSet();
                int scale = (int)System.Math.Sqrt(normal.Length / (256 * 224));
                Require(scale > 0 && normal.Length == 256 * 224 * scale * scale &&
                    normal.Length == flipped.Length, "unexpected stage surface");
                int firstRow = System.Math.Max(0, 512 + 8 - engine.Camera.Top.Floor());
                int count = 0;
                for (int i = firstRow * 256 * scale * scale; i < normal.Length; i++)
                {
                    if (((normal[i] ^ flipped[i]) & 0xFFFFFF) == 0) continue;
                    int rgb = (shown ? normal[i] : flipped[i]) & 0xFFFFFF;
                    if (!expected.Contains(rgb))
                        throw new InvalidOperationException($"Kurageil BG2 at visit {visit}, sample {i} drew #{rgb:X6} outside the submerged page palette.");
                    count++;
                }
                Require(count > 0, $"no exposed BG2 pixels at visit {visit}");
                measured += count;
            }
        }

        void Until(Func<bool> condition, int limit, string name)
        {
            while (!condition() && limit-- > 0)
            {
                BaseEngine.RunSingleFrame();
                frame++;
            }
            Require(condition(), name);
        }
        void Require(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException($"{name} at {frame}, X={player.Origin} walk={player.ScriptedWalking} camera={engine.Camera.LeftTop} bounds={engine.CameraConstraintsBox} " +
                $"boss={boss.Origin} room={boss.Room} HP={boss.Health} phase={boss.Control.Phase} timer={boss.Control.Timer} port={boss.Control.Port}.");
        }
    }
}
