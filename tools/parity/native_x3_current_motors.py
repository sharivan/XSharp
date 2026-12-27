"""Compare X3 Frog shot contact and current motor destruction in stage 04."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_current_motors import COLUMNS, current_motor_windows, ROUTES, WINDOWS


DEST = asm.ROOT / "docs/parity/native-x3-current-motors"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X3Water.cs", "XSharp/Engine/Partition.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Objects/Breakable.cs",
    "XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs", "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X3RideArmorShot.cs", "XSharp/Engine/Entities/Weapons/X3RideArmorShotControl.cs",
    "XSharp/Engine/Entities/Weapons/X3WeaponArea.cs", "XSharp/Engine/Players/X3BusterDamageData.g.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs", "XSharpShared/Math/Fixed/Interval.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/X3RideArmorSlotTests.cs",
    "tools/parity/native_probe.py", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/test_x3_vehicle_controls.py", "tools/parity/test_x3_frog_motion.py",
    "tools/parity/test_x3_current_motors.py", "tools/parity/native_x3_current_motors.py",
)
MANAGED = ("visit", "xQ8", "yQ8", "shotVisit", "canHitBefore", "intersectsAfter",
           "hpAfterShot", "hpAfterMotor", "broken", "marked")
INPUTS = {"motor_" + name + suffix: (x, 1120 if name == "upper" else 1184, first, last)
          for name, first, last, *_ in WINDOWS for suffix, x in ROUTES}
CASES = tuple(INPUTS)
CS_NAME = "X3CurrentMotor.cs"
FILTER = "FullyQualifiedName~ResearchX3CurrentMotor"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using System.Linq;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3CurrentMotor
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData("motor_upper_left", 14, 3906, 1152, 1120)]
    [InlineData("motor_upper", 14, 3907, 1152, 1120)]
    [InlineData("motor_upper_right", 14, 3908, 1152, 1120)]
    [InlineData("motor_lower_left", 46, 3951, 1163, 1184)]
    [InlineData("motor_lower", 46, 3952, 1163, 1184)]
    [InlineData("motor_lower_right", 46, 3953, 1163, 1184)]
    public void Record(string key, int first, int x, int y, int targetY)
    {
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var api = typeof(BaseEngine);
        var owner = typeof(LadderGapPhysicsTests);
        var player = (Player)owner.GetMethod("PrepareFrostShield", Hidden)!.Invoke(host, null)!;
        owner.GetMethod("PrepareRideArmorSprites", Hidden)!.Invoke(host, null);
        var level = new Mock<IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        api.GetField("mmx", Hidden)!.SetValue(engine, level.Object);
        api.GetProperty("CurrentStage")!.SetValue(engine, (ushort)4);
        var space = api.GetField("partition", Hidden)!;
        space.SetValue(engine, Activator.CreateInstance(space.FieldType,
            Hidden | BindingFlags.Public, null, [new Box(0, 0, 4608, 1792), 7, 18], null));
        engine.Camera.Width = 256;
        engine.Camera.Height = 224;
        engine.Camera.SetOrigin((3904, 1152), false);
        Assert.Equal((3776, 1024), (engine.Camera.Left.Floor(), engine.Camera.Top.Floor()));
        Assert.Equal(OriginalGame.X3, engine.CurrentGame);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        api.GetField("soundChannels", Hidden)!.SetValue(engine, Enumerable.Repeat(channel.Object, 8).ToList());
        api.GetField("precachedSounds", Hidden)!.SetValue(engine, new List<PrecachedSound> { new("Small Hit", "fixture") });
        api.GetField("precachedSoundsByName", Hidden)!.SetValue(engine, new Dictionary<string,int> { ["Small Hit"] = 0 });
        var type = typeof(Breakable);
        var actions = (Dictionary<string, PrecacheAction>)api.GetField("precacheActions", Hidden)!.GetValue(engine)!;
        var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Hidden, null, [type], null)!;
        typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
        actions[type.AssemblyQualifiedName!] = action;
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        typeof(ChimeraRideArmor).GetField("rider", Hidden)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(player));
        typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Frog);
        armor.Origin = (x, y);
        armor.Direction = Direction.RIGHT;
        var motor = engine.Entities.Create<Breakable>(new
        {
            Origin = new Vector(4048, targetY), Bounds = new Box(default, (-16, -32), (16, 32)),
            StartingHealth = (FixedSingle)15, SpawnWithGroup = true, DestructionMask = targetY == 1120 ? 1 : 2,
            AcceptedWeapons = "ride_armor:frog", WeaponDamage = "ride_armor:frog=16",
            ReplaceMapOnBreak = false, KillOnOffscreen = false
        }).Target;
        static void Finish(Entity e)
        {
            foreach (var method in new[] { "NotifySpawn", "PostSpawn" })
                typeof(Entity).GetMethod(method, Hidden)!.Invoke(e, null);
        }
        static void Visit(Entity e)
        {
            foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
                typeof(Entity).GetMethod(method, Hidden)!.Invoke(e, null);
        }
        motor.Spawn();
        Finish(motor);
        int breaks = 0;
        motor.Broken += _ => breaks++;
        var frame = api.GetProperty("FrameCounter")!;
        frame.SetValue(engine, (long)first);
        var shot = engine.Entities.Create<X3RideArmorShot>().Target;
        typeof(X3RideArmorShot).GetMethod("Launch", Hidden)!.Invoke(shot, [armor, 0, null]);
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(shot, null);
        Finish(shot);
        Assert.True(motor.Alive && shot.Alive);
        Assert.True(motor.CheckTouchingEntities && shot.CheckTouchingEntities);
        Assert.Equal((x+28, y-2), (shot.Origin.X.Floor(), shot.Origin.Y.Floor()));
        var rows = new List<int[]>();
        int last = first + (targetY == 1120 ? 31 : 15);
        for (int t = first; t <= last; t++)
        {
            frame.SetValue(engine, (long)t);
            // Observe through the first damaging contact. Keep the last
            // projectile position while the motor processes any deferred break.
            bool dispatch = motor.Health > 0 && !shot.MarkedToRemove;
            bool before = dispatch && shot.CanHit(motor);
            if (dispatch) Visit(shot);
            int afterShot = motor.Health.Floor();
            if (!motor.MarkedToRemove) Visit(motor);
            rows.Add([t, shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8, dispatch ? 1 : 0,
                      before ? 1 : 0, shot.IntersectsHitboxes(motor) ? 1 : 0,
                      afterShot, motor.Health.Floor(), breaks, motor.MarkedToRemove ? 1 : 0]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {"motor_" + key: rows for key, rows in current_motor_windows(asm.load_game("X3")).items()}


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected all six motor and launch position pairs")
    outcomes = {}
    for key, (x, y, first, last) in INPUTS.items():
        count = last - first + 1
        n = visits.require_visits(samples[key], count, len(COLUMNS), first)
        m = visits.require_visits(observations[key], count, len(MANAGED), first)
        for rows, bits, hp in ((n, (7, 9), (4,)), (m, (3, 4, 5, 9), (6, 7))):
            for row in rows:
                if (any(row[i] not in (0, 1) for i in bits)
                        or any(not 0 <= row[i] <= 15 for i in hp)
                        or any(not 0 <= row[i] < 1 << 24 for i in (1, 2))
                        or any(not 0 <= value < 256 for value in row[3:])):
                    raise ValueError(f"Invalid motor record for {key} t{row[0]}")
        damage = next((r[0] for r in n if r[4] == 0), None)
        received = next((r[0] for r in m if r[7] == 0), None)
        compare_until = min(t for t in (damage, received, last) if t is not None)
        hit = n[damage - first] if damage is not None else None
        different = {}
        for a, b in zip(n, m):
            fields = []
            # Either shot can have been retired after first damage. An inactive
            # slot's coordinates and the retained managed object are not a path.
            if a[0] <= compare_until:
                fields.extend(COLUMNS[i] for i in (1, 2) if a[i] != b[i])
            if a[4] != b[7]:
                fields.append("hp")
            if a[7] != b[8]:
                fields.append("signal")
            if fields:
                different[a[0]] = fields

        outcomes[key] = dict(
            initialX=x, targetY=y, visits=count, positionVisits=compare_until - first + 1,
            firstMismatch=next(iter(different), None),
            firstPositionMismatch=next((t for t, fields in different.items()
                                        if "xQ8" in fields or "yQ8" in fields), None),
            native=dict(startQ8=n[0][1:3],
                        firstBox=next((r[0] for r in n if (damage is None or r[0] <= damage)
                                       and abs(4048 - r[1] // 256) <= 25 and abs(y - r[2] // 256) <= 37), None),
                        damage=damage, signal=next((r[0] for r in n if r[7]), None),
                        dx=4048 - hit[1] // 256 if hit else None, dy=y - hit[2] // 256 if hit else None),
            managed=dict(startQ8=m[0][1:3], firstBox=next((r[0] for r in m if r[3] and r[5]), None),
                         canHit=next((r[0] for r in m if r[4]), None),
                         afterShot=next((r[0] for r in m if r[6] == 0), None), damage=received,
                         signal=next((r[0] for r in m if r[8]), None),
                         marked=next((r[0] for r in m if r[9]), None)),
            different=different)
    return outcomes


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    rows = []
    for result in outcomes.values():
        n, m = result["native"], result["managed"]
        row = (result["targetY"], result["initialX"], n["dx"], n["firstBox"], n["damage"], n["signal"],
               m["firstBox"], m["canHit"], m["damage"], m["signal"], result["firstMismatch"])
        rows.append("| " + " | ".join("—" if x is None else str(x) for x in row) + " |")
    matched = sum(x["firstPositionMismatch"] is None for x in outcomes.values())
    changed = sum(bool(x["different"]) for x in outcomes.values())
    total = sum(x["visits"] for x in outcomes.values())
    common = sum(x["positionVisits"] for x in outcomes.values())
    message = f"""# X3 stage 04 current motor contacts

In {changed} of {len(outcomes)} cases the recorded implementations differ.
The shot centers agree through the first defeat in {matched} of {len(outcomes)}
cases. The two clocks to compare are the visit that reduces motor HP to zero
and the visit that publishes destruction. Each column after ΔX is a visit
number. A dash means no observation in the window.

| Motor Y | Frog start X | ΔX at SNES hit | SNES box | SNES zero HP | SNES bit | XSharp box | CanHit | XSharp zero HP | Broken | First difference |
|---|---|---|---|---|---|---|---|---|---|---|
{chr(10).join(rows)}

## Native route

The [group controller](../native-code/x3/x3-event-0c.md) installs two
15 HP motors at X=4048. The test supplies an underwater Frog and pilot at
Y=1183, loads marker 42 on a leftward column crossing and marker 72 on a
rightward crossing, then holds the camera at (3776,1024). These are separate
admission steps. A checkpoint test also exercises the group in the first
three scene visits at camera X=2304. The comparison starts after boarding
is requested. It maps Dash on visit 1 and Shot on 14 and 46 and runs
`$00:D96E` up to `$00:DA30` with drained queues between passes.

Both [volleys](../native-code/x3/x3-pool-f7a8-24.md) include near and far
shots. The two observed hits come from the far slots `$1118` and `$1158`.
The native box column projects center separations |ΔX|≤25 and |ΔY|≤37
on integer coordinates from the original descriptors. The actual damage
path reaches `$04:CEDC` and `$04:CF0E`. Response row 12 column 36 yields
16 against 15 HP. The receiver takes phase 4 on this pass, then writes
its bit at `$07:BA80` on the next pass before `$39:BB61`. Once both bits
are set, the current controller releases its link. Each receiver requests
104 bytes of foreground work four visits after its own bit. Omitting either
pulse leaves that half active. The comparison counts only the bit for
the selected motor, independently of the lifetime of the other half.

## Managed controls

The historical fixture used code assemblies from `62966228` with a test
host and blank poses. It launches the far `X3RideArmorShot` from the
corresponding Frog pose at X=start+19 and Y=1152 for the upper motor, or
X=start+64 and Y=1163 for the lower. Each replay has one `Breakable` in
the partition. The native test checks exported stage 04 properties including
the bounds, 15 HP, bit, Frog damage rule and delayed patch output. In the
fixture the target has just that weapon rule. The game and stage selectors
are supplied, with an inert level and audio host. Touch checks execute via
`PreThink`, `DoFrame` and `PostThink` for the shot then the motor. No hit
callback or damage result is supplied. Shot visits stop after damage.
The motor can still receive visits until marked for removal.

The historical `Box.IsOverlaping` check excluded exact edge contact after
flooring. A displacement of 25 therefore still missed at the upper motor.
The box column samples `IntersectsHitboxes` after movement. `CanHit` is
read before each shot visit. The historical touch pass ran before the
displacement and `Broken` was emitted during damage. Recheck all three
events independently on newer builds. The motor's general behavior,
deferred output processing, other actors, level traversal, frame scheduling,
audio and video are outside the managed comparison.

## Reproduction

The {total} paired rows compare HP and the destruction bit against
`Broken` count. The first difference also includes X and Y in 1/256 pixel
units for {common} rows through the earlier zero HP visit in each pair.
Released slots and retained projectile coordinates are excluded afterward.
The two box columns describe geometry and are diagnostics only.

* [Native rows](native.csv) use `case, {', '.join(COLUMNS)}`.
* [Managed rows](managed.csv) use `case, {', '.join(MANAGED)}`.
* [Outcomes](comparison.json) include the revision, recorded source hashes,
  first differences and the individual fields that differ.

Run `python -B tools/parity/native_x3_current_motors.py` with the private
X3 image configured to replay the CPU side against the historical managed
capture. Add `--compare-managed` for a fresh isolated .NET run. Use
`--compare-managed --write` only for an intentional new baseline.
`test_native_x3_current_motors.py` rebuilds the report from numeric rows
alone. `test_x3_current_motors.py` verifies original actor order, linked
slots, button controls and both patch requests with the image.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(",".join(map(str, (key, *row))) + "\n"
                                   for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
