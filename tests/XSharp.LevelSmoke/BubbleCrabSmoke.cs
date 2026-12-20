using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.BubbleCrabControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BubbleCrabSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 3 || engine.CurrentCheckpoint?.Point != 3)
            throw new InvalidOperationException("Use X2/03.xlevel at checkpoint 3 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<BubbleCrab>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var wheel = new WheelProbe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/03 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(3712, 671) && camera.LeftTop == new Vector(3584, 512), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(3832, 663) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(3968, 663) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $1E.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 3840 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 512 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Drop, 10, "No descent.");
        int descent = frame;
        Require(boss.Origin == new Vector(4048, 512) && boss.Waterline == 752 && !player.Underwater, "Entry height mismatch.");
        Until(() => boss.Control.State == Phase.Landing, 60, "No landing.");
        int landing = frame;
        Require(boss.Origin == new Vector(4048, 687 + (FixedSingle)3 / 8) && landing - descent == 30, "Wrong landing.");
        Until(() => boss.Control.State == Phase.Delay, 150, "No challenge.");
        Require(frame - landing == 141 && boss.Waterline == 624 && player.Underwater &&
            !boss.IsSubmerged(new Vector(3900, 624)) && boss.IsSubmerged(new Vector(3900, 625)) &&
            engine.Entities.OfType<BubbleCrabEffect>().Any(e => e.Alive || e.Spawning) && sounds.Contains(0x75), "Incorrect challenge timing, water or cue.");
        Until(() => boss.Control.State == Phase.Fill, 80, "No fill.");
        int filling = frame;
        Require(boss.Control.Timer == 2 && boss.Health == 0 && !engine.Entities.OfType<BubbleCrabEffect>().Any(e => e.Alive), "Missing fill delay.");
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
            boss.Control.State == Phase.Battle && boss.Health == 32 &&
            sounds.Count(c => c == 0x15) == 32, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        Until(() => boss.Control.BarrierActive && boss.Control.BarrierHealth == 35, 1600, "Barrier did not form.");
        int barrier = frame;
        Require(boss.Shield is { Alive: true, Visible: true } && boss.Control.BodyProtected && sounds.Contains(0x71),
            "No linked barrier.");
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(wheel, true);
        wheel.Hurt(boss, 1);
        Require(boss.Health == 32, "Body took damage through the barrier.");
        BusterLemon lemon = engine.Entities.Create<BusterLemon>(new { Shooter = player, Origin = boss.Shield!.Origin });
        lemon.Spawn();
        Until(() => boss.Control.BarrierHealth < 35, 10, "Lemon missed barrier.");
        Require(boss.Control.BarrierHealth == 32 && boss.Health == 32, "Wrong barrier resistance.");
        wheel.Hurt(boss.Shield, 1);
        Tick();
        Require(boss.Control.Barrier == BubbleCrabControl.BarrierMode.Burst && boss.Control.BarrierHealth == 0,
            "Wheel did not burst barrier.");
        int volley = frame;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 12)
        {
            Tick();
            Require(boss.Control.BodyProtected == (trace.Count < 10), "Wrong protection window.");
            trace.Add(Observe());
        }
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<BubbleCrab>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        Until(() => Shots().Any(), 2600, "No linked shot or summon.");
        int firstShot = frame;
        for (int i = 0; i < 160; i++) Tick();
        while (boss.Health > 0)
        {
            Until(() => !boss.Control.BodyProtected && boss.Control.HitTimer == 0, 1900, "Never vulnerable.", true);
            int hp = boss.Health.Floor();
            wheel.Hurt(boss, 1);
            Tick();
            Require(boss.Control.Health == System.Math.Max(0, hp - 3) && boss.Control.Health == boss.Health,
                "Wrong wheel damage.");
        }
        Until(() => !boss.Alive, 700, "No clear.");
        Require(defeats == 1 && !Shots().Any() && !engine.Entities.OfType<BubbleCrabBarrier>().Any(e => e.Alive),
            "Incorrect defeat cleanup.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            bubbleCrab = true, admitted, descent, landing, filling, battle, barrier, firstShot, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.State}/{boss.Control.Current}/{boss.Control.Animation}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/{boss.Waterline}/" +
            $"{boss.Shield?.Origin}/{boss.Shield?.Visible}/{boss.Control.Barrier}/{boss.Control.BarrierHealth}/" +
            string.Join(",", Shots().Select(e => $"{e.Projectile.Role}/{e.Projectile.State}/{e.Origin}/{e.Velocity}/{e.Visible}"));

        IEnumerable<BubbleCrabShot> Shots() => engine.Entities.OfType<BubbleCrabShot>().Where(p =>
            p.Owner == boss && (p.Alive || p.Spawning) && !p.MarkedToRemove);

        void Until(Func<bool> condition, int budget, string message, bool breakShield = false)
        {
            while (!condition() && budget-- > 0)
            {
                if (breakShield && boss.Control.BarrierActive && boss.Control.BarrierHealth > 0) wheel.Hurt(boss.Shield!, 1);
                Tick();
            }
            Require(condition(), message);
        }

        void Tick()
        {
            var before = (boss.Control.State, boss.Control.Current, boss.Control.Barrier);
            BaseEngine.RunSingleFrame();
            if (before != (boss.Control.State, boss.Control.Current, boss.Control.Barrier))
                Console.WriteLine($"{frame}: {boss.Control.State}/{boss.Control.Current}/{boss.Control.Barrier} {boss.Origin} {boss.Health} {boss.Waterline}");
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"BubbleCrab={boss.Control.State}/{boss.Control.Current}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, shield={boss.Control.Barrier}/{boss.Control.BarrierHealth}, water={boss.Waterline}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class WheelProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => 10;
    }
}
