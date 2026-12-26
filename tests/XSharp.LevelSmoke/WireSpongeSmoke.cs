using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Kind = XSharp.Bosses.X2.WireSpongeControl.Child;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class WireSpongeSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 2 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X2/02.xlevel at checkpoint 2 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<WireSponge>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/02 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(6016, 143) && camera.LeftTop == new Vector(5888, 0), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(6136, 135) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(6272, 135) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $23.");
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
        Require(camera.LeftTop.X == 6144 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 0 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Body.Phase.Dropping, 10, "No descent.");
        int descent = frame;
        capture = null;
        Require(boss.Origin == new Vector(6352, 0) && boss.Velocity == new Vector(0, 2), "Incorrect drop.");
        Tick();
        Require(Active(Kind.EntryHook) && Shots().Count(p => p.Hook?.Role == Kind.EntryLinks) == 11, "Entry chain absent.");
        Until(() => boss.Control.State == Body.Phase.LandingMarker, 90, "No floor contact.");
        int landing = frame;
        Require(landing - descent == 82 && boss.Origin == new Vector(6352, 166), "Incorrect landing.");
        Until(() => Shots().Any(p => p.Hook?.LandingEnd == true), 45, "Entry hook did not snap.");
        int snap = frame;
        Require(snap - landing == 22 && boss.Control.State == Body.Phase.LandingEnd, "Unexpected landing acknowledgement.");
        Tick();
        Require(boss.Control.State == Body.Phase.Pause && boss.Control.Timer == 20, "Landing acknowledgement lost.");
        Until(() => boss.Control.State == Body.Phase.Fill, 120, "No HP fill.");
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
            boss.Control.State == Body.Phase.Choose && boss.Health == 32 &&
            sounds.Count(c => c == 0x15) == 32, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        Until(() => Active(Kind.CeilingHook) || Active(Kind.GuardHook) || Active(Kind.PullHook), 1700, "No combat hook.");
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
        boss = engine.Entities.OfType<WireSponge>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        Until(() => Active(Kind.Seed), 5500, "Missing seed.");
        Tick();
        Require(sounds.Contains(0x72) && sounds.Contains(0x73), "Missing hook or seed cue.");
        int seed = frame;
        ShootDownTo(9);
        Until(() => boss.Control.ChargingShield, 750, "No charging phase.");
        Require(boss.CurrentAnimation.Name == "Charge", "Missing charge wipe.");
        Until(() => boss.Control.State == Body.Phase.Flash, 270, "Charge wipe did not finish.");
        Require(boss.CurrentAnimation.Name == "Body", "Charge wipe persisted into the flash.");
        Until(() => Active(Kind.Lightning), 600, "Lightning did not fire.");
        Until(() => boss.Control.BoostTime == 600, 120, "No powered phase.");
        int powered = frame;
        Require(Active(Kind.Aura) && boss.ContactDamage == 7 && sounds.Contains(0x74) &&
            sounds.Count(c => c == 0x29) >= 2 && sounds.Contains(0x2B), "Missing aura or charge cues.");
        ShootDownTo(2);
        Until(() => boss.Control.WeaponDamageRow == 9, 90, "Still flashing.");
        int branch = frame;
        using var finalHit = new MemoryStream();
        using (var writer = new BinaryWriter(finalHit, Encoding.UTF8, true)) engine.Serialize(writer);

        // Inject only the weapon column. The receiver, lethal hit and split run in the live encounter.
        var slicer = new SlicerProbe();
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(slicer, true);
        slicer.Hurt(boss, 1);
        Require(boss.Health == 0, "Column $0B did not remove the last two HP.");
        Tick(); // The injected hit is consumed by the next contact pass.
        CheckFirstPose(Body.Phase.Split);
        Until(() => Shots().Count(s => s.Hook == null && s.Projectile == null) == 3, 250, "Split did not allocate its three effects.");
        Require(!boss.Exploding, "Explosion started before the split drift.");
        Until(() => boss.Exploding, 90, "Split did not hand off.");
        int splitDelay = frame - branch;
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 0);
        Until(() => !boss.Alive, 620, "Split encounter did not finish.");
        Require(!Shots().Any(), "Orphaned split fragment.");

        finalHit.Position = 0;
        using (var reader = new BinaryReader(finalHit, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = branch;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<WireSponge>().Single(b => b.Alive);
        Require(boss.Health == 2 && !boss.Exploding && !player.InputLocked, "Could not restore the pre-split state.");
        ShootDownTo(0);
        Require(boss.Control.State == Body.Phase.Defeat && player.InputLocked, "X was not locked on defeat.");
        int lethal = frame;
        CheckFirstPose(Body.Phase.Explosion);
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 61);
        Require(frame == lethal + 64 && boss.Control.State == Body.Phase.Explosion, "Incorrect standard defeat hold.");
        Until(() => !boss.Alive, 620, "Boss did not clear.");
        Require(!engine.Entities.OfType<WireSpongeShot>().Any(s => s.Alive), "Stray child after defeat.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            wireSponge = true, admitted, descent, landing, snap, filling, battle, volley, seed, powered,
            splitDelay, cleared = frame, noRom = engine.ROMPath == null
        }));
        replay.Verify(engine);
        return 0;

        string Observe() => $"{boss.Control.State}/{boss.Control.Animation}/{boss.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<WireSpongeShot>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Hook?.Role}/{e.Hook?.State}/{e.Hook?.ScriptAge}/{e.Projectile?.Role}/{e.Projectile?.AnimationAge}/{e.Origin}/{e.Velocity}/{e.Visible}"));

        void CheckFirstPose(Body.Phase route)
        {
            Require(boss.Control.State == Body.Phase.Defeat && boss.Visible, "Missing lethal contact pose.");
            Tick();
            Require(boss.Control.State == route && !boss.Visible, "The route selector must skip body submission.");
            Tick();
            Require(boss.Visible && boss.CurrentAnimation.CurrentFrame == 40, "Missing first defeat pose at t2.");
        }

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.WeaponDamageRow == 9 && boss.Control.State != Body.Phase.Charge, 850, "Boss never became vulnerable.");
                BusterLemon shot = engine.Entities.Create<BusterLemon>(new
                {
                    Shooter = player, Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, "Placed buster missed the body.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.HitTime == 59), "Unexpected damage or recovery.");
            }
        }

        IEnumerable<WireSpongeShot> Shots() => engine.Entities.OfType<WireSpongeShot>().Where(p =>
            p.Owner == boss && (p.Alive || p.Spawning) && !p.MarkedToRemove);

        bool Active(Kind kind) => Shots().Any(p => p.Projectile?.Role == kind ||
            p.Hook is { IsDebris: false, IsSpark: false } hook && hook.Role == kind);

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
                    $"WireSponge={boss.Control.State}/{boss.Control.Animation}/{boss.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.WeaponDamageRow}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class SlicerProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => 0x0B;
    }
}
