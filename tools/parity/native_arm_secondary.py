"""Measure the second X3 arm shot under a ceiling and in open air."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_arm_secondary import secondary_runs


DEST = asm.ROOT / "docs/parity/native-arm-secondary"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerArmFiring.cs",
         "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/PlayerArmBuster.cs",
         "XSharp/Engine/Players/SnesBusterChargeControl.cs", "XSharp/Engine/Players/SnesArmFiringControl.cs",
         "XSharp/Engine/Players/X3ArmFiringControl.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
         "XSharp.Tests/BusterProfileTests.cs", "XSharp/Engine/Entities/Weapons/Weapon.cs",
         "XSharp/Engine/Players/X3BusterControl.cs", "XSharp/Engine/Entities/Weapons/NativeX3Buster.cs", "XSharp/Engine/Entities/Weapons/X3ArmOrbWeapon.cs",
         "XSharp/Engine/Entities/Weapons/BusterWeapon.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs", "XSharpShared/Engine/MegaManX3PhysicsProfile.cs",
         "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/PlayerBusterChargeTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp.Tests/ArmorAirDashTests.cs", "tools/parity/test_x3_bank01_pickups.py",
         "tools/parity/test_x3_stage01_checkpoint.py", "tools/parity/test_x3_foreground_band.py",
         "tools/parity/test_x3_arm_secondary.py", "tools/parity/native_arm_secondary.py")
CASES = ("tunnel", "open")
CS_NAME = "SecondaryAirArmResearch.cs"
FILTER = "FullyQualifiedName~ResearchAirArm"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SecondaryAirArmResearch
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ResearchAirArm(bool tunnel)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x3"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        var sheetType = typeof(LadderGapPhysicsTests).GetNestedType("Sheet", BindingFlags.NonPublic)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(sheetType, true)!;
        typeof(Weapon).GetMethod("AddSequences", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [sheet]);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", hidden)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", hidden)!.GetValue(engine)!;
        names["X Weapons"] = sheets.Count;
        sheets.Add(sheet);
        for (int x = 48; x <= 208; x += 16)
        {
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
            if (tunnel) engine.World.ForegroundLayout.AddMap((x, 256), CollisionData.SOLID);
        }
        player.Origin = tunnel ? new Vector(128, 303) : new Vector(128.25, 303);
        player.Direction = Direction.RIGHT;
        player.GetType().GetMethod("ConfirmFloorContact", hidden)!.Invoke(player, null);
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var arm = typeof(Player).GetProperty("NativeArmFiringState", hidden)!;
        int Unit(FixedSingle value) => value.RawValue >> 8;
        int dx = (tunnel ? 2880 : 3154) - 128, dy = 1136;
        var rows = new List<int[]>();
        bool previouslyPresent = false;
        for (int t = -180; t <= 46; t++)
        {
            Keys input = t <= -40 || t == (tunnel ? 5 : 13) ? Keys.SHOT : Keys.NONE;
            if (t > 0) input |= Keys.JUMP;
            tick.Invoke(player, [input, true]);
            var current = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            if (t == 0)
            {
                Assert.Equal(0, current.FirstStored);
                Assert.Equal(1, current.SecondStored);
                Assert.True(player.Landed);
            }
            if (t <= 0) continue;
            var active = (SnesArmFiringControl.State)arm.GetValue(player)!;
            var weapon = engine.Entities.OfType<NativeX3Buster>().SingleOrDefault(w => w.IsStoredArmShot);
            bool emitted = !previouslyPresent && weapon != null;
            if (weapon != null) previouslyPresent = true;
            int reservedX = 0, reservedY = 0;
            if (emitted)
            {
                reservedX = weapon!.Origin.X.Floor() + dx;
                reservedY = weapon.Origin.Y.Floor() + dy;
                typeof(Sprite).GetMethod("CreateResources", hidden)!.Invoke(weapon, null);
                typeof(Entity).GetMethod("NotifySpawn", hidden)!.Invoke(weapon, null);
                typeof(Entity).GetMethod("PostSpawn", hidden)!.Invoke(weapon, null);
                Assert.True(weapon.Alive);
            }
            rows.Add([t, Unit(player.Origin.X) + dx * 256, Unit(player.Origin.Y) + dy * 256,
                Unit(player.Velocity.Y), current.FirstStored, current.SecondStored,
                active.Active ? (active.Air ? 80 : 76) : 0, active.Script, active.Remaining,
                emitted ? 1 : 0, weapon?.WeaponId ?? 0,
                weapon == null ? 0 : weapon.Origin.X.Floor() + dx,
                weapon == null ? 0 : weapon.Origin.Y.Floor() + dy, (int)player.State,
                active.PendingSelector, active.Emitted ? 1 : 0, reservedX, reservedY]);
        }
        string key = tunnel ? "tunnel" : "open";
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""

NATIVE = ("t visit raw x y vy first second action step mode flags script remaining commit resume lock next "
          "contact prior count request live emitted slot pose shotX shotY finish land").split()
MANAGED = ("t x y vy first second mode script remaining emitted weapon shotX shotY playerState "
           "pendingSelector committed reservedX reservedY").split()


def native():
    runs, _ = secondary_runs(asm.load_game("X3"))
    return runs


def _launch(rows, key):
    hits = [row for row in rows if row["emitted"]]
    if len(hits) > 1:
        raise ValueError(f"Multiple secondary emissions in {key}")
    if not hits:
        return None
    r = hits[0]
    return dict(t=r["t"], x=r["shotX"], y=r["shotY"])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected both tunnel and open cases")
    results = {}
    for k in CASES:
        source = samples[k]
        cpu = [[r[col] for col in NATIVE] for r in source]
        visits.require_visits(cpu, 46, len(NATIVE))
        managed = [dict(zip(MANAGED, row))
                   for row in visits.require_visits(observations[k], 46, len(MANAGED))]
        press = 5 if k == "tunnel" else 13
        origin = 220 if k == "tunnel" else 420
        for a, b in zip(source, managed):
            if a["visit"] != a["t"] + origin or a["raw"] != 32768 + 16384 * int(a["t"] == press):
                raise ValueError(f"Unexpected playback at {k} visit {a['t']}")
            if any(r["mode"] not in (0, 76, 80) or r["emitted"] not in (0, 1) for r in (a, b)):
                raise ValueError(f"Invalid arms state for {k}")
            if b["emitted"] and not b["weapon"]:
                raise ValueError("Managed emission without a weapon")
        a, b = _launch(source, k), _launch(managed, k)
        if not a:
            raise ValueError(f"No CPU fire visit for {k}")
        record = dict(press=press, cpuLaunch=a, managedLaunch=b, firstDelta={})
        if b:
            spawn = managed[b["t"] - 1]
            record["reserved"] = [spawn["reservedX"], spawn["reservedY"]]
            record["launchDelta"] = {f: b[f] - a[f] for f in ("t", "x", "y")}
        for field in ("x", "y", "vy", "first", "second", "mode", "script", "remaining", "emitted"):
            pairs = [(x, y) for x, y in zip(source, managed)
                     if field not in ("script", "remaining") or x["mode"] and y["mode"]]
            differences = [(x, y) for x, y in pairs if x[field] != y[field]]
            first = None
            if differences:
                x, y = differences[0]
                first = dict(t=x["t"], cpu=x[field], managed=y[field])
            record["firstDelta"][field] = dict(compared=len(pairs), different=len(differences), first=first)
        results[k] = record
    return results


def _launch_text(shot):
    return f"t{shot['t']} ({shot['x']}, {shot['y']})" if shot else "absent"


def documents(samples, observations, hashes=None):
    results = analyze(samples, observations)
    rows = []
    timing = []
    for k in CASES:
        case = results[k]
        launch = case["cpuLaunch"]
        m = case["managedLaunch"]
        reservation = "(" + ", ".join(map(str, case["reserved"])) + ")" if m else "absent"
        rows.append(f"| {k} | {case['press']} | {_launch_text(launch)} | {reservation} | {_launch_text(m)} |")
        for field, changes in case["firstDelta"].items():
            first = changes["first"]
            label = f"t{first['t']} ({first['cpu']}, {first['managed']})" if first else "none"
            timing.append(f"| {k} | {field} | {changes['compared']} | {changes['different']} | {label} |")
    message = f"""# X3 airborne second shot

Each case starts with one second stock and a fresh jump on local t1.
Compare the first slot visit in the ROM with the reservation and
completed spawn of the managed projectile. Each coordinate pair is in
world pixels.

| Space | Shot edge | Native launch | .NET reservation | .NET launch |
|---|---:|---|---|---|
{chr(10).join(rows)}

## First differences

Player positions and velocities use 256 units per pixel, positive Y
downward. Mode is the arm action in decimal, or zero outside it. Compare
script and remaining time only while both arm actions are active.
The emission pulse lasts one visit. A one-visit difference therefore
affects two rows.

| Space | Field | Visits compared | Different | First difference (CPU, .NET) |
|---|---|---:|---:|---|
{chr(10).join(timing)}

## Reproduction

- [Native control](../native-code/x3/x3-shared-049b0b.md). Run X3 stage
  $01 checkpoint 1 through READY. Give X the arm upgrade, hold Shot
  for 141 visits, then release on the floor and let the first shot
  leave one stock. The tunnel case jumps from X=2880. The other
  walks right for 190 visits and waits ten before jumping at X=3154.25.
  Local t1 is visit 221 or 421 from the first gameplay pass. Hold Jump
  through t46. Press Shot for t5 or t13 only.
- The historical .NET 9 measurement used matching prebuilt test
  assemblies with blank resources. Start the equipped player in
  LadderGapPhysicsTests on solid floor Y=320, with a solid overhead
  row Y=256..271 in the tunnel. Place the player at (128,303) or
  (128.25,303). Supply 141 Shot inputs followed by 40 neutral visits.
  This prepares both contacts independently of stage traversal.
  Repeat the jump and shot inputs with Tick, which runs OnThink,
  OnPostRender and DoPhysics. Translate the coordinates by (2752,1136)
  or (3026,1136) for comparison.
- On the first stored shot capture the reservation, then invoke
  CreateResources, NotifySpawn and PostSpawn. The managed rows after
  spawn retain the entity without stepping its flight. Compare only
  the launch positions. No capacity edits, wall kicks, earlier shots'
  trajectories, screen output or whole-stage parity are inferred.
- Inspect PlayerBusterCharge.UpdateNativeBusterInput where BeginNativeArmShot
  can be followed by AdvanceNativeArmFiring on the same visit.
  Compare SnesArmFiringControl.Begin and its deferred entry condition
  with $04:99FF..9A29, which selects the pose and returns. The native
  continuation $04:9B19 advances motion only on a later visit.
  Check this separately from the switch from ground to air via a
  pending selector, and from [X2 wall cases](../native-arm-shaft/README.md).

Use `python -B tools/parity/native_arm_secondary.py` with `XSHARP_TEST_ROM_X3`
to replay the recorded comparison. Use `--compare-managed` to measure
the engine and add `--write` to replace the recording. The managed CSV
has no header. Its columns are `case {" ".join(MANAGED)}`.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, results, message, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE],
        ([k, *(r[c] for c in NATIVE)] for k in CASES for r in samples[k]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
