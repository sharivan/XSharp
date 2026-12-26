using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class MorphMothSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 1 || engine.CurrentCheckpoint?.Point != 4)
            throw new InvalidOperationException("Use X2/01.xlevel at checkpoint 4 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<MorphMoth>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/01 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(4992, 1967) && camera.LeftTop == new Vector(4864, 1792), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(5112, 1959) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(5248, 1808) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $3B.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 5120 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 1792 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Lower, 10, "No cocoon descent.");
        int descent = frame;
        Until(() => boss.Control.State == Phase.Fill, 110, "No fill.");
        Require(frame - descent == 97 && boss.Origin == new Vector(5248, 1904) &&
            engine.Entities.OfType<MorphMothLink>().Count(s => s.Alive) == 12, "Incorrect hanging cocoon.");
        int filling = frame;
        Require(boss.Control.Timer == 2 && boss.Health == 0, "Missing fill delay.");
        Tick();
        for (int i = 0; i < 64; i++)
        {
            Tick();
            Require(boss.Control.Health == 1 + i / 2 && boss.Health == boss.Control.Health &&
                player.InputLocked && engine.BossIntroducing, "Unexpected HP cadence or early unlock.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle && boss.HealthHUD.Visible &&
            boss.Control.State == Phase.StartSwing && boss.Health == 32 &&
            sounds.Count(c => c == 0x15) == 32, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        Until(() => Shots().Any(), 800, "Cocoon did not shed scrap.");
        int volley = frame;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 114)
        {
            Tick();
            trace.Add(Observe());
        }
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<MorphMoth>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        Until(() => boss.Control.State == Phase.Roll, 1400, "No roll.");
        Until(() => boss.Control.State == Phase.Spin, 2600, "No spin.");
        int spin = frame;
        ShootDownTo(11);
        Until(() => boss.Control.State == Phase.Lift, 260, "No lift.");
        int lift = frame;
        var layout = engine.World.ForegroundLayout;
        int Material(int x, int y) => (int)layout.GetMapFrom(new Vector(x, y))!.CollisionData;
        int neighbor = Material(5104, 1792);
        Require(boss.Health == 12 && Material(5248, 1792) == 0x3B, "Missing transformation floor or roof.");
        Until(() => boss.Control.State == Phase.Split, 170, "Cocoon did not split.");
        int split = frame;
        Require(split - lift == 157 && Material(5248, 1792) == 0 && Material(5136, 1792) == 0 && Material(5104, 1792) == neighbor,
            $"Roof replacement escaped the room or left a collider. {Material(5248, 1792)}/{Material(5136, 1792)}/{Material(5104, 1792)}");
        Until(() => boss.Control.State == Phase.Flight, 140, "No flight.");
        int flight = frame;
        Require(flight - split == 123 && boss.Health == 12 && ReferenceEquals(boss, engine.Boss) &&
            ReferenceEquals(boss.HealthHUD.Boss, boss) && engine.MinCameraPos.Y == 1568, "Incorrect adult handoff.");
        Require(!boss.Animations[0].Visible && boss.Animations[1].Visible && boss.Animations[2].Visible &&
            !engine.Entities.OfType<MorphMothLink>().Any(e => e.Alive) && defeats == 0, "Incorrect wing or thread handoff.");
        Until(() => boss.Control.State == Phase.Sweep, 700, "No sweep.");
        Require(!boss.Animations[1].Visible && boss.Animations[2].Visible, "Wings still open during sweep.");
        ShootDownTo(0);
        Require(boss.Control.State == Phase.StartDeath && !boss.Animations[2].Visible,
            "The adult lethal tail should skip body submission.");
        Tick();
        Require(boss.Control.State == Phase.DeathFall && boss.Control.Script == 9 &&
            boss.Animations[1].Visible && boss.Animations[2].Visible && boss.Animations[2].CurrentFrame == 13,
            "Missing wings or first body pose on the defeat dispatch.");
        Tick();
        Require(boss.Animations[2].Visible && boss.Animations[2].CurrentFrame == 13,
            "The first shared visit lost the body pose.");
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 61);
        Until(() => !boss.Alive, 620, "Boss did not clear.");
        Require(defeats == 1 && !Shots().Any(), "Missing or duplicate defeat, or stray projectile.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            morphMoth = true, admitted, descent, filling, battle, volley, spin, lift, split, flight,
            cleared = frame, noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.State}/{boss.Control.Script}/{boss.AnimationAge}/{boss.Control.Angle}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", Shots().Select(e => $"{e.Origin}/{e.Velocity}/{e.Visible}")) + "/" +
            string.Join(",", engine.Entities.OfType<MorphMothLink>().Where(e => e.Alive).Select(e => $"{e.Origin}/{e.Visible}"));

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.WeaponDamageRow == 0x16, 850, "Boss never became vulnerable.");
                BusterLemon shot = engine.Entities.Create<BusterLemon>(new
                {
                    Shooter = player, Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, "Placed buster missed the body.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Recovery == 60), "Unexpected damage or recovery.");
            }
        }

        IEnumerable<MorphMothShot> Shots() => engine.Entities.OfType<MorphMothShot>().Where(p =>
            p.Owner == boss && (p.Alive || p.Spawning) && !p.MarkedToRemove);

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            BaseEngine.RunSingleFrame();
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"MorphMoth={boss.Control.State}/{boss.Control.Script}/{boss.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.WeaponDamageRow}, seed={engine.RNG.Value}.");
        }
    }
}
