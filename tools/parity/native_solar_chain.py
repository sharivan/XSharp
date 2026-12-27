"""Compare charged Strike Chain contacts, receiver order and recovery against X2 USA."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_solar_chain as cpu


DEST = asm.ROOT / "docs/parity/native-solar-chain"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs", "XSharp.Enemies.X2/Assets/Enemies/SoleSolar.json",
         "XSharp.Enemies.Common/EnemyDefinition.cs", "XSharp.Enemies.Common/ContentEnemy.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
         "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/World/Layout.cs", "XSharpShared/Engine/Consts.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "tools/parity/test_x2_bank08_charge_switch.py",
         "XSharp.Tests/X2SoleSolarReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_solar_light.py",
         "tools/parity/test_x2_solar_flight.py", "tools/parity/test_x2_bank01_special.py",
         "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
         "XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs", "XSharp/Engine/NativeStrikeChain.cs",
         "XSharpShared/Engine/Players/X2/X2BusterControl.cs", "XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs",
         "XSharpShared/Engine/Players/X2/X2StrikeChainData.g.cs", "XSharpShared/Engine/Players/X2/NativeAnimation.cs",
         "XSharp.Tests/X2StrikeChainTests.cs", "tools/parity/test_x2_solar_chain.py", "tools/parity/native_solar_chain.py")
TRIALS = {"solar-chain-" + "-".join(map(str, case)): case for case in cpu.TRIALS}
REFLECTIONS = {f"solar-chain-reflect-{flag}": flag for flag in (0, 1)}
CASES = (*TRIALS, *REFLECTIONS)
EXTRA = ["baseDamage", "inputDamage"]
CS_NAME = "X2SolarChainResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SolarChain"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SolarChainResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class Field : IX2StrikeChainWorld
    {
        public X2StrikeChainPlayer Player { get; set; } = new(new(968,872), 968, new(0,6), false, true);
        public int Drops;
        public void DropItem(Vector origin) => Drops++;
        public X2StrikeChainContact Probe(Vector origin, Vector velocity)
            => new(origin, 0, 0, origin.X.Floor(), origin.Y.Floor());
        public bool TryGrab(Vector origin) => false;
        public void Carry(Vector origin) => throw new InvalidOperationException();
        public void Release() { }
        public void PullPlayer(Vector origin) => throw new InvalidOperationException();
        public void StopPlayerFall() => throw new InvalidOperationException();
    }

    public static IEnumerable<object[]> Trials()
    {
        foreach (bool unit in new[] { false, true })
        {
            yield return [18, 2, 8, unit];
            yield return [19, 1, 8, unit];
            yield return [24, 0, 8, unit];
            yield return [24, 2, 8, unit];
            yield return [24, 1, 8, unit];
            yield return [24, 1, 1, unit];
        }
    }

    [Theory]
    [MemberData(nameof(Trials))]
    public void ResearchX2SolarChain(int age, int hp, int bodyHP, bool unit)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        Call("Floor");
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [8, 8], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        var partition = typeof(BaseEngine).GetField("partition", Hidden)!;
        partition.SetValue(engine, Activator.CreateInstance(partition.FieldType, [new Box(0,0,2048,2048), 8,8]));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((904,952), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(SoleSolar))!;
        var player = (Player)Call("Target")!;
        player.Origin = (968,872);
        player.Direction = Direction.LEFT;
        typeof(Player).GetMethod("CapturePhysics", Hidden)!.Invoke(player, [engine.PlayerPhysics]);
        Call("PrepareSlidameDestruction");
        Call("PrepareEnemyExplosion");
        ((Dictionary<string,int>)typeof(BaseEngine).GetField("precachedSoundsByName", Hidden)!
            .GetValue(engine)!)["Small Hit"] = 0;
        var body = (SoleSolar)ContentEnemyRegistration.Create(engine, data, 2, new Vector(904,952));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        var tick = type.GetMethod("StepSoleSolar", BindingFlags.Static | BindingFlags.NonPublic)!;
        body.Light = SoleSolarLight.Bright;
        tick.Invoke(null, [body, 212]);
        var seeker = engine.Entities.OfType<Enemy>().Single(e => e.GetType().Name == "SoleSolarSeeker");
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(seeker, null);
        Call("CompleteSpawns");
        Assert.Equal(new Vector(904,888), body.Origin);
        Assert.Equal(8, body.Health.Floor());
        Assert.Equal(2, seeker.Health.Floor());
        // Replay receiver centers at the measured contact instructions, independent of prior damage.
        seeker.Origin = age == 18
            ? new Vector(FixedSingle.FromSubpixels(240928), FixedSingle.FromSubpixels(225304))
            : age == 19 ? new Vector(FixedSingle.FromSubpixels(241312), FixedSingle.FromSubpixels(225304))
            : new Vector(FixedSingle.FromSubpixels(235796), FixedSingle.FromSubpixels(225979));
        if (hp == 1) seeker.Health = 1;
        if (bodyHP == 1) body.Health = 1;
        var field = new Field();
        var hook = new X2StrikeChainWeapon { Charged = true, Direction = Direction.LEFT };
        typeof(Entity).GetProperty("Alive")!.SetValue(hook, true);
        hook.Control.Begin((968,878), false, true);
        for (int k = 3; k < age; k++) hook.Control.Step(field);
        hook.Origin = hook.Control.Origin;
        hook.Damage = unit ? 1 : hook.BaseDamage;
        int preX = hook.Origin.X.Floor(), preY = hook.Origin.Y.Floor();
        int first = hp != 0 && hook.CanHit(seeker) ? 1 : 0;
        int alone = hook.CanHit(body) ? 1 : 0;
        if (first != 0) hook.Hit(seeker);
        int firstRoutine = hook.Control.Snapshot.Routine;
        int allow = hook.Control.CanDamage ? 1 : 0;
        int second = hook.CanHit(body) ? 1 : 0;
        if (second != 0) hook.Hit(body);
        var response = hook.Control.Snapshot;
        hook.Control.Step(field);
        var after = hook.Control.Snapshot;
        Save($"{age}-{hp}-{bodyHP}-{(unit ? 1 : 0)}",
            [age, preX, preY, first, hp == 0 ? 0 : seeker.Health.Floor(), firstRoutine, allow, second,
             body.Health.Floor(), response.Routine, response.Phase, response.SavedPhase, hook.Control.EnergyDebit,
             field.Drops, after.Routine, after.Phase, after.X >> 8, after.Timer, alone,
             hook.BaseDamage.Floor(), unit ? 1 : hook.BaseDamage.Floor()]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResearchX2SolarChainReflection(bool charged)
    {
        var field = new Field { Player = new(new(100,100), 100, new(25,-6), true, true) };
        var chain = new X2StrikeChainControl();
        chain.Begin((125,94), true, charged);
        for (int i = 0; i < (charged ? 12 : 3); i++) chain.Step(field);
        var launch = chain.Snapshot;
        chain.Hit(true);
        var touched = chain.Snapshot;
        chain.Step(field);
        var after = chain.Snapshot;
        Save($"reflect-{(charged ? 1 : 0)}", [launch.Phase, launch.SavedPhase, touched.Routine, touched.Phase,
             after.Routine, after.Phase, after.X >> 8, after.Y >> 8, after.Timer, chain.EnergyDebit,
             field.Drops, chain.SoundRequested ?? 0]);
    }

    private static void Save(string key, int[] row)
    {
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"solar-chain-{key}.json"), JsonSerializer.Serialize(new[] { row }));
    }
}
"""


def native():
    image = asm.load_game("X2")
    cases, _ = cpu.cases(image)
    samples = {key: [cases[trial[:3]]] for key, trial in TRIALS.items()}
    samples.update({key: [cpu.reflection(image, charged)] for key, charged in REFLECTIONS.items()})
    return samples


def _record(key, rows, host):
    trial = TRIALS.get(key)
    fields = cpu.REFLECT if trial is None else cpu.FIELDS + (EXTRA if host else [])
    if len(rows) != 1 or len(rows[0]) != len(fields) or any(type(v) is not int for v in rows[0]):
        raise ValueError(f"Expected one complete integer observation for {key}")
    row = dict(zip(fields, rows[0], strict=True))
    if trial is not None:
        age, hp, body, unit = trial
        if (row["age"] != age or not 0 <= row["seekerLeft"] <= hp or not 0 <= row["bodyLeft"] <= body
                or row["firstRoutine"] not in (2, 4, 6, 8) or row["lastRoutine"] not in (2, 4, 6, 8)
                or any(row[k] not in (0, 1) for k in ("firstHit", "secondHit", "bodyAlone", "openAfterFirst"))
                or any(row[k] not in range(2048) for k in ("tipX", "tipY"))
                or hp == 0 and row["firstHit"] or row["secondHit"] and not row["openAfterFirst"]
                or host and (row["baseDamage"] not in range(1, 128)
                             or row["inputDamage"] != (1 if unit else row["baseDamage"]))):
            raise ValueError(f"Inconsistent contact fields for {key}")
    elif (row["launchPhase"] != 2 or row["launchSaved"] not in (0, 2) or row["impactRoutine"] not in (4, 6, 8)
          or row["movedY"] not in range(2048) or row["recoveryCommand"] not in range(256)):
        raise ValueError(f"Invalid reflection for {key}")
    if (row["drops"] not in (0, 1) or row["debit"] not in (0, 16, 128)
            or row["routine"] not in (2, 10) or row["phase"] not in (0, 2, 4)
            or row["impactPhase"] not in (0, 2) or row["timer"] not in range(19)
            or row["movedX"] not in range(2048) or row.get("savedPhase", 0) not in (0, 2)):
        raise ValueError(f"Invalid recovery fields for {key}")
    return row


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Unexpected Strike Chain cases")
    outcomes = {}
    for key in CASES:
        native = _record(key, samples[key], False)
        managed = _record(key, measured[key], True)
        different = [k for k, value in native.items() if managed[k] != value]
        outcomes[key] = dict(cpu=native, managed=managed, differingFields=different)
    return outcomes


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)

    def values(item, keys):
        return " / ".join(str(item[k]) for k in keys)

    table = []
    for key, (age, hp, body, _) in TRIALS.items():
        a, b = report[key]["cpu"], report[key]["managed"]
        table.append(f"| {age} | {hp} / {body} | {b['inputDamage']} | "
                     f"{values(a, ('seekerLeft', 'bodyLeft'))} | {values(b, ('seekerLeft', 'bodyLeft'))} | "
                     f"{a['lastRoutine']} / {b['lastRoutine']} | {a['drops']} / {b['drops']} |")
    mirrors = []
    for key, charged in REFLECTIONS.items():
        for side in ("cpu", "managed"):
            item = report[key][side]
            mirrors.append(f"| {'Charged' if charged else 'Ordinary'} | {'CPU' if side == 'cpu' else 'XSharp'} | "
                           f"{item['launchSaved']} | {item['impactRoutine']} | {item['routine']} | "
                           f"{item['phase']} | {item['movedX']} | {item['timer']} | {item['recoveryCommand']} |")
    text = f"""# X2 Strike Chain and Sole Solar

**A lethal first hit can leave the tip available to another receiver.**
At age 24 the seeker dies, the plant loses one HP and the last receiver
changes the weapon selector from 6 to 8. The late pass debits 16 once
and skips item row seven. Setting both receivers to one HP produces
two deaths and one item request. One surviving seeker blocks the plant.

The original host recording uses revision `62966228`. The
[recovery study](../native-code/x2/x2-shared-01a874.md) also distinguishes
the changed controller behavior in `4a500724`. The input hashes in
[comparison.json](comparison.json) identify the sources behind the table.

## Damage and eligibility

Ages count from the [first bright seeker reservation](../native-solar-flight/README.md)
at tick 212. HP pairs always list seeker / plant. Zero starting seeker HP
disables its hit test. The last two columns list CPU / XSharp. A drop counts
the weapon's row-seven request, independent of available item slots and the
enemy's own death code.

| Age | Initial HP | Host damage | CPU HP left | XSharp HP left | Last selector | Drop requests |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

The row-three, column $15 byte at $06:F4DD is 1 for both receivers.
The fixture first uses X2StrikeChainWeapon.BaseDamage. Then it supplies
one point to the same weapon in independent repeats. Compare these controls
separately.

* At age 18 the tip is (950,878) and the seeker has two HP. This isolates
  the initial amount. At age 19 a one-HP seeker is in reach and the body
  is too far away. Only the initial receiver can affect the selector.
* At age 24 the tip is (914,878). Both shapes overlap it. Compare the
  one-HP seeker with the disabled-seeker run at the same tip and damage.
  The body-only test isolates its geometry. A surviving first hit is the
  negative control for hitting twice in one pass.
* In the unmodified CPU path the shot uses $08:DB31 to set selector 6,
  leaving weapon +$30 clear. The plant's $08:D7B6 reads zero and accepts
  that same weapon. $08:DB13 selects 8 and $08:DB23 increments +$30.
  The late update restores +$02 from +$3F, clears +$30 and moves left
  six pixels. There are 12 successful receiver reads across 11 charged
  debits. The two row-seven requests occur at ages 19 and 37.

## First reflection after launch

The separate control starts at (125,94), facing right. The CPU receiver
is ID $64 at X=139 or 142 and Y=94. The host calls Hit(true) immediately
after the corresponding marker on step 3 or 12. Saved is the phase at
launch. Impact is the selector before payment. The last five fields are
measured after one recovery step. Command covers only hook recovery.
It excludes the receiver's spatial command $2A.

| Hook | Side | Saved | Impact | Routine | Phase | X | Timer | Command |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(mirrors)}

## Scope and replay

The CPU trial uses X2 USA, stage 02 and the marker at (904,952). X stays
at (968,872), camera fixed. A left-facing request on age 3 reaches $08:B711.
The early update sets $1F35 and the same visit includes the first late
update. The weapon, projectile, field and body scans continue through
age 37. The 18, 19 and 24 samples with starting HP 2/8, 1/8 and 1/8 use
that path. Other samples fork the full CPU state before the chosen scan
and change one receiver's HP. No player physics or small-object scan runs.

The fixture advances a real Sole Solar to its first launch and uses the
emitted seeker at the sampled center and HP. The zero-HP control omits
its contact. The plant remains at (904,888). An independent charged hook
advances to each sample with a stationary gun offset (0,6), empty terrain
and no pickups. The fixture checks CanHit and calls Weapon.Hit in receiver
order, then steps the control once. This isolates receiver geometry and actual HP changes. It excludes
the host's automatic contact order, continuous projectile flight, item
creation, movement of X and rendering.

Run `python -B tools/parity/native_solar_chain.py` with the pinned X2 image.
Use `--compare-managed` on the matching controller revision for a fresh
measurement. The [comparison](comparison.json) lists all common fields.
[Managed rows](managed.csv) use the keys solar-chain-age-HP-bodyHP-unit,
where unit 1 supplies one point, followed by {", ".join(cpu.FIELDS + EXTRA)}.
The reflect suffix identifies the charged flag and uses {", ".join(cpu.REFLECT)}.
openAfterFirst compares an active tip with a clear +$30 on the CPU to
CanDamage in XSharp. bodyAlone checks the plant in isolation, before
the first contact in XSharp or with the seeker excluded on the CPU.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
