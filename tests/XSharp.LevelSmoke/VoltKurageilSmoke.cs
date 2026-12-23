using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class VoltKurageilSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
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
        Require(boss.Health == 32 && ticks == 32 && !player.InputLocked && boss.Visible, "HP fill");
        // The effective edge follows the camera as X rises. The boss writes the destination.
        var limits = engine.Entities.OfType<X3CameraBoundsController>().Single();
        Require(limits.RequestedBounds.MinY == 456 && limits.RequestedBounds.MaxY == 512 &&
            engine.CameraConstraintsBox.Top >= 456 && engine.CameraConstraintsBox.Bottom == 736 &&
            engine.CameraConstraintsBox.Right == 4864 && engine.Camera.Top >= 456, "room limits");
        Require(X3Water.Surface(11, engine.Camera.Left.Floor(), true) == 512 && player.Underwater, "water");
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
        Until(() => !boss.Alive, 700, "explosions");
        Require(!engine.Entities.OfType<KurageilAttachment>().Any(p => p.Alive) &&
            !engine.Entities.OfType<VoltKurageilShot>().Any(p => p.Alive), "orphaned parts");
        Console.WriteLine($"Volt Kurageil OK. Admission {admission}, {ticks} HP ticks, three attacks, defeat {defeat}, cleanup {frame}.");
        return 0;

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
