"""B306. Run the compiled non-upgraded shot factories through the shared X1 Armadillo fixture."""
from pathlib import Path

import managed_x1_armadillo_order as arm
from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes

BUILD, REVISION = arm.BUILD, arm.REVISION
SOURCES = tuple(path for path in arm.SOURCES if "ArmBuster" not in path and "ArmMuzzle" not in path) + (
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/BusterSemiCharged.cs",
    "XSharp/Engine/Entities/Weapons/BusterCharged.cs",
    "XSharp/Engine/Entities/Weapons/X1FullCharge.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX1GunPose.cs",
    "XSharp/Engine/Entities/PlayerGunOrigin.cs",
    "XSharp/Engine/Entities/PlayerX1BusterCharge.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharp.Bosses.X1/ArmadilloShot.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs",
)

PROGRAM = "#define BASIC\n" + arm.FIXTURE + r"""
    boss.TakeDamageEvent += (_, attacker, _) => damage.Add(attacker.GetType().Name);
    var claimed = (EntityReference<Weapon>[])typeof(Armadillo).GetField("claimed", instance).GetValue(boss);
    int request = c[2], intervention = c[3];
    if (player.X1ArmGunPose != 0) throw new InvalidDataException("Wrong gun pose");
    // PlayerX1BusterCharge sets this flag before calling either charged factory.
    player.shootingCharged = request != 0;
    switch (request)
    {
        case 0: player.ShootLemon(); break;
        case 2: player.ShootSemiCharged(); break;
        case 8: player.ShootCharged(); break;
        default: throw new InvalidDataException("Unexpected request");
    }
    var s = engine.Entities.OfType<BusterWeapon>().Single();
    s.CreateResources();
    s.NotifySpawn();
    s.PostSpawn();
    s.CheckTouchingEntities = false;
    if (s.X1ShotPool?.Pool is not { UsesNativeSlots: true } pool ||
        !pool.TryGetOwnedSlot(s.Index, out var slot) || slot.Address != 0x1228)
        throw new InvalidDataException("Missing first native slot");
    if (s.GetType() != (request == 0 ? typeof(BusterLemon) :
                        request == 2 ? typeof(BusterSemiCharged) : typeof(X1FullCharge)))
        throw new InvalidDataException("Wrong factory");
    int Push() => (int)typeof(ArmoredArmadilloControl).GetField("pushTicks", instance).GetValue(control);
    int Gate() => pool.TryGetOwnedSlot(s.Index, out _) ? pool.ReadRetainedByte(s.Index, 0x30) : -1;
    int Retained(int offset) => pool.TryGetOwnedSlot(s.Index, out _) ? pool.ReadRetainedWord(s.Index, offset) : -1;
    bool Live() => s.Alive && !s.MarkedToRemove;
    int reflections = 0;
    for (int t = 0; t < 130; t++)
    {
        typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)t);
        if (Live())
        {
            s.PreThink();
            s.DoFrame();
            if (Live()) s.PostThink();
        }
        var phase = control.State;
        var candidate = phase is Phase.Wait or Phase.Volley ?
            (Weapon)typeof(Armadillo).GetMethod("Threat", instance).Invoke(boss, null) : null;
        int start = draws, before = Push();
        bool moved = before != 0 && phase is Phase.Counter or Phase.WaitGuard or Phase.VolleyGuard;
        int spent = moved ? 1 : 0;
        int live = Live() ? 1 : 0;
        int x = s.Origin.X.Floor() - 128, y = s.Origin.Y.Floor() - 112;
        int center = s.Hitbox.Center.X.Floor() - 128;
        int potency = s.Damage.Floor(), gate = Gate();
        bool overlap = Live() && s.CanHit(boss);
        typeof(Armadillo).GetMethod("OnThink", instance).Invoke(boss, null);
        if (draws - start != (candidate == null ? 0 : 1) ||
            candidate != null && (candidate != s || !claimed.Any(r => r?.Target == candidate)))
            throw new InvalidDataException("Unexpected guard candidate");
        // The real contact test follows Push, so the leading overlap alone cannot count a reflection.
        int gained = Push() - before + spent;
        if (gained is not (0 or 2)) throw new InvalidDataException("Unexpected push delta");
        if (gained == 2 && ++reflections == 1)
        {
            if (intervention == 1) s.Damage = 0;
            if (intervention == 2) ((X1FullCharge)s).ReflectFrom(boss);
        }
        var fan = engine.Entities.OfType<ArmadilloShot>().ToArray();
        if (fan.Length != 0 && (fan.Length != 8 || fan.Any(shot => shot.Origin != boss.Origin)))
            throw new InvalidDataException("Unexpected radial allocations");
        int px = boss.Origin.X.Floor() - 128;
        if (boss.Origin.Y.Floor() != 112 || boss.Health.Floor() != control.Health)
            throw new InvalidDataException("Unexpected body motion or HP");
        Console.WriteLine($"{line} {t} {s.NativeWeaponIndex} {live} {x} {y} {center} {potency} {gate} " +
            $"{draws-start} {(overlap ? 1 : 0)} {gained} {damage.Count} {s.Damage.Floor()} {Gate()} " +
            $"{Retained(0x33)} {Retained(0x35)} {control.State} {control.Health} {control.GuardTicks} " +
            $"{px} {Push()} {fan.Length}");
#if CHECK_RECOVERY
        if (fan.Length != 0)
        {
            var animation = typeof(Armadillo).GetField("animation", instance);
            for (int wait = 1; wait <= 31; wait++)
            {
                typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)t + wait);
                typeof(Armadillo).GetMethod("OnThink", instance).Invoke(boss, null);
                if (wait < 30) continue;
                var script = (XSharp.Enemies.Common.Native.NativeSpriteAnimation)animation.GetValue(boss);
                if (control.State != (wait == 30 ? Phase.WaitStart : Phase.Wait) ||
                    script.Frame != 11 || script.Remaining != 20)
                    throw new InvalidDataException("Idle pose was not reloaded after the fan");
            }
        }
#endif
        if (control.State == Phase.HurtStart || fan.Length != 0 || request == 0 && t >= 12) break;
    }
}
"""


def fragments(path, revision):
    data = source_bytes(path, revision=revision)
    if path.endswith("/Player.cs"):
        first = data.index(b"    public void NotifyShotEnded(")
        last = data.index(b"\n    }\n", data.index(b"    public void ShootCharged()", first))
        anchor = data.index(b"    internal Vector X1GunAnchor =>")
        return data[first:last + 7], data[anchor:data.index(b"    protected override void DoPhysics()", anchor)]
    if path.endswith("/PlayerGunOrigin.cs"):
        return data[data.index(b"    internal Vector FiringGunOrigin"):]
    return data


def verify_sources():
    arm.verify_sources()
    for path in SOURCES:
        if path not in arm.SOURCES and fragments(path, BUILD) != fragments(path, REVISION):
            raise ValueError("Review source changes in " + path)


def commands(build, cases):
    verify_sources()
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=BUILD))
    rows.extend(" ".join(map(str, case)) for case in cases)
    return run_control(directory, PROGRAM, rows, moq=True, x1_bosses=True)
