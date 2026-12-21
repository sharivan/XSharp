using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Body = XSharp.Bosses.X2.FlameStagControl;
using Kind = XSharp.Bosses.X2.FlameStagControl.Child;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class FlameStagSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 4 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X2/04.xlevel at checkpoint 2 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<FlameStag>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/04 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(3200, 415) && camera.LeftTop == new Vector(3072, 287), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(3320, 407) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(3456, 408) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $38.");
        DoorReplay? capture = null;
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        for (int i = 0; i < 24; i++) Tick();
        Require(door.State == BossDoorState.OPEN, "Expected a scroll in progress.");
        var replay = capture = new DoorReplay(engine, door);
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 3328 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y > 287 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.Phase == Body.Step.Enter, 10, "No descent.");
        int descent = frame;
        capture = null;
        Require(descent == admitted + 1 && boss.Control.X == player.Origin.X.Floor() &&
            boss.Control.Y == player.Origin.Y.Floor() - 128 && boss.Velocity == new Vector(7, 0),
            "Incorrect entry pose or velocity.");
        Until(() => boss.Control.Phase == Body.Step.Wall, 40, "No wall turn.");
        int wall = frame;
        Require(wall - descent == 29 && boss.Origin == new Vector(3557, FixedSingle.FromSubpixels(617 * 256 + 64)) && boss.Control.FacingRight, "Missed the right wall.");
        Require(engine.Entities.OfType<FlameStagShot>().Any(e => e.Alive && e.Owner == boss &&
            e.Control.Kind == Kind.HeadFlame && e.Visible), "Head flame absent.");
        Until(() => boss.Control.Phase == Body.Step.Land, 70, "No floor contact.");
        int landing = frame;
        Require(landing - wall == 33 && boss.Origin == new Vector(3476, 663) && !boss.Control.FacingRight, "Incorrect landing.");
        Until(() => boss.Control.Phase == Body.Step.Fill, 100, "No HP fill.");
        int filling = frame;
        Require(boss.Control.Timer == 60 && boss.Health == 0, "Missing fill delay.");
        Advance(59);
        for (int i = 0; i < 64; i++)
        {
            Tick();
            Require(boss.Control.Health == 1 + i / 2 && boss.Health == boss.Control.Health &&
                player.InputLocked && engine.BossIntroducing, "Unexpected HP cadence or early unlock.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle && boss.HealthHUD.Visible &&
            boss.Control.Mode == Body.Behavior.WallJump && boss.Health == 32 &&
            sounds.Count(c => c == 0x15) == 32, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        Until(() => boss.Control.Mode == Body.Behavior.Decide, 550, "First wall jump never ended.");
        Until(() => Active(Kind.FirstShot), 2800, "Missing first projectile.");
        int volley = frame;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 114)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(sounds.Count(c => c == 0x73) >= 2, "Missing volley cues.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<FlameStag>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        Until(() => Active(Kind.DashFlame), 2800, "No dash flame.");
        Until(() => Active(Kind.Trail), 60, "No damaging trail.");
        Require(sounds.Contains(0x74), "Missing dash cue.");
        int dash = frame;
        ShootDownTo(15);
        Until(() => boss.Control.Powered, 650, "No powered phase.");
        int powered = frame;
        // Let the unarmored player receive the rush and the independent slam.
        Until(() => boss.Control.Mode == Body.Behavior.Grab && boss.Control.Phase == Body.Step.Windup,
            3000, "No grab windup.");
        int grab = frame;
        player.Origin = new Vector(boss.Origin.X < 3456 ? 3504 : 3408, 671);
        engine.PlayerGodMode = false;
        int health = player.Health.Floor();
        Until(() => player.CaptureOwner == boss, 110, "No capture.");
        Require(health - player.Health == 2, "Grab failed to apply the initial rush damage.");
        Until(() => boss.Control.Phase == Body.Step.Carry, 30, "No carry.");
        Require(sounds.Contains(0x75) && player.CaptureOwner == boss, "Lost actor or carry cue.");
        Until(() => boss.Control.Phase == Body.Step.Slam, 90, "No slam.");
        Until(() => boss.Control.Phase == Body.Step.Land, 90, "No slam landing.");
        Require(!player.IsCaptured && sounds.Contains(0x22) && health - player.Health == 7, "Incorrect slam damage or release.");
        Require(boss.CameraShakeOffset == Vector.NULL_VECTOR, "The camera pulse must begin at zero.");
        Tick();
        Require(boss.CameraShakeOffset == new Vector(0, 2), "Missing second impact tick.");
        engine.PlayerGodMode = true;
        Until(() => boss.Control.Mode == Body.Behavior.Decide, 120, "Did not recover after slam.");
        ShootDownTo(0);
        Require(boss.Control.Mode == Body.Behavior.Defeat && player.InputLocked, "X was not locked on defeat.");
        Until(() => boss.Exploding, 250, "Explosion never began.");
        Advance(488);
        Require(!sounds.Contains(0x29), "Early effect cue.");
        Tick();
        Require(sounds.Contains(0x29) && boss.Control.Phase == Body.Step.WaitForEnd, "Missing effect cue.");
        Advance(32);
        Require(boss.Control.Phase == Body.Step.Fade && boss.Control.Timer == 60, "Incorrect fade gate.");
        Until(() => !boss.Alive, 70, "Boss did not clear.");
        Require(!engine.Entities.OfType<FlameStagShot>().Any(s => s.Alive), "Stray child after defeat.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            flameStag = true, admitted, descent, wall, landing, filling, battle, volley, dash, powered, grab,
            cleared = frame, noRom = engine.ROMPath == null
        }));
        replay.Verify(engine);
        return 0;

        string Observe() => $"{boss.Control.Mode}/{boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<FlameStagShot>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Control.Kind}/{e.Control.Script}/{e.Origin}/{e.Velocity}/{e.Control.Pose}/{e.Visible}"));

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.Flash == 0, 850, "Boss never became vulnerable.");
                BusterLemon shot = engine.Entities.Create<BusterLemon>(new
                {
                    Shooter = player, Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, "Placed buster missed the body.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Flash == 59), "Unexpected damage or recovery.");
            }
        }

        bool Active(Kind kind) => engine.Entities.OfType<FlameStagShot>().Any(p =>
            p.Owner == boss && p.Alive && !p.MarkedToRemove && p.Control.Kind == kind && p.Control.Contact);

        void Advance(int count)
        {
            for (int i = 0; i < count; i++) Tick();
        }

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            BaseEngine.RunSingleFrame();
            frame++;
            capture?.Record(engine);
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Stag={boss.Control.Mode}/{boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.WeaponDamageRow}, seed={engine.RNG.Value}.");
        }
    }
}
