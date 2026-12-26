"""Compare the Kangaroo drill marker under damage with the real managed OnThink path."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture


DEST = asm.ROOT / "docs/parity/native-kangaroo-release"
DAMAGE = (0, *range(69, 76))
ENTITY = "XSharp/Engine/Entities/Objects/ChimeraRideArmor"
FILES = [ENTITY + part + ".cs" for part in ("", ".Combat", ".Kangaroo")] + [
    "XSharp/Engine/Entities/Weapons/X3KangarooDrill.cs", "XSharp/Engine/NativeRideArmor.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/X3RideArmorSlotTests.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", "tools/parity/test_x3_bank01_03_hud.py",
    "tools/parity/native_managed_fixture.py", "tools/parity/native_kangaroo_release.py",
]
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(69)]
    [InlineData(70)]
    [InlineData(71)]
    [InlineData(72)]
    [InlineData(73)]
    [InlineData(74)]
    [InlineData(75)]
    public void ResearchKangarooRecoil(int damageAt)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pose = new byte[256];
        pose[0] = 255;
        typeof(BaseEngine).GetProperty("RideArmorScripts",flags)!.SetValue(engine,pose);
        var pool = engine.X3WeaponPool().Pool;
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (128,159);
        armor.Direction = Direction.RIGHT;
        armor.Health = 32;
        var type = typeof(ChimeraRideArmor);
        type.GetField("rider", flags)!.SetValue(armor,engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor,RideArmorModels.Kangaroo);
        armor.CreateResources();
        void Enter(ChimeraState phase) => type.GetMethod("Enter",flags)!.Invoke(armor,[phase]);
        Enter(ChimeraState.Drilling);
        Enter(ChimeraState.DrillRelease);
        var think = type.GetMethod("OnThink",flags)!;
        var field = type.GetField("ticks",flags)!;
        var recoil = type.GetField("recoil",flags)!;
        var events = new List<int[]>();
        for(int t=68;t<=140;t++)
        {
            think.Invoke(armor,null);
            events.Add([t,(int)field.GetValue(armor)!,(int)recoil.GetValue(armor)!,armor.DamageCooldown,
                        engine.Entities.OfType<X3KangarooDrill>().Count(),armor.PunchActive?1:0,
                        armor.Phase==ChimeraState.DrillRelease?0:armor.Phase==ChimeraState.DrillRecovery?1:2]);
            if (t==damageAt){
                pilot.Origin=(123,160);
                armor.Health=31;
                type.GetMethod("OnTakeDamagePost",flags)!.Invoke(armor,[pilot,(FixedSingle)1]);
            }
            if (armor.Phase==ChimeraState.Idle) break;
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        System.IO.File.WriteAllText(System.IO.Path.Combine(root,$"kangaroo-{damageAt}.json"),JsonSerializer.Serialize(events));
    }
}
"""


def collect(root):
    return {n: json.loads((root/f"kangaroo-{n}.json").read_text(encoding="utf-8")) for n in DAMAGE}


def managed():
    selection = ("FullyQualifiedName~ResearchKangarooRecoil|"
                 "FullyQualifiedName~KangarooFistSamplesCapacityOnceAndLeavesItsLastBoxForTheHead|"
                 "FullyQualifiedName~KangarooDrillRetiresShaftOneUpdateBeforeTheHead")
    return run_fixture({"KangarooResearch.cs": FIXTURE}, selection, collect, enemy_definitions=True)


def native(image):
    from test_x3_bank01_03_hud import kangaroo_schedule
    return kangaroo_schedule(image)


def measure(rows):
    """Return launch, recovery and idle. Do not require a launch."""
    if not rows or len(rows) > 73:
        raise ValueError("Missing or oversized drill release schedule")
    for visit, row in enumerate(rows, 68):
        if (len(row) != 7 or any(type(value) is not int for value in row)
                or row[0] != visit or row[1] < 0 or row[4] < 0 or row[5] not in (0, 1)
                or row[6] not in (0, 1, 2)):
            raise ValueError("Unexpected release observation")
    first = lambda column, value: next((r[0] for r in rows if r[column] == value), None)
    recovery, idle = first(6, 1), first(6, 2)
    if recovery is None or idle != rows[-1][0] or recovery >= idle:
        raise ValueError("Expected a recovery and idle transition in that order")
    return first(4, 1), recovery, idle


def report(schedules, measurements, hashes=None):
    if set(schedules) != set(DAMAGE) or set(measurements) != set(DAMAGE):
        raise ValueError("Compare all seven contact positions and one control")
    if hashes is None:
        hashes = {path: sha256((asm.ROOT/path).read_bytes()).hexdigest() for path in FILES}
    cases = []
    for hit in DAMAGE:
        ticks = measurements[hit]
        result = measure(ticks)
        expected = schedules[hit]
        changed = [field for field, a, b in zip(("launch", "recovery", "idle"), expected, result, strict=True)
                   if a != b]
        cases.append(dict(after=hit, native=list(expected), managed=list(result), changed=changed,
                          traceSha256=sha256(json.dumps(ticks, separators=(",", ":")).encode()).hexdigest()))
    return dict(game="X3", romSha1=asm.REVISIONS["X3"], inputs=hashes, cases=cases)


def rows_csv(results):
    lines = ["after,visit,age,recoil,cooldown,heads,punch,phase"]
    for hit in DAMAGE:
        for row in results[hit]:
            lines.append(",".join(map(str, (hit, *row))))
    return "\n".join(lines)+"\n"


def recorded():
    rows = {hit: [] for hit in DAMAGE}
    for line in (DEST/"managed.csv").read_text(encoding="utf-8").splitlines()[1:]:
        hit, *sample = map(int, line.split(","))
        rows[hit].append(sample)
    return rows, json.loads((DEST/"comparison.json").read_text(encoding="utf-8"))["inputs"]



def documents(schedules, measurements, hashes=None):
    report_data = report(schedules, measurements, hashes)
    lines = [
        "# Damage during the X3 Kangaroo drill release", "",
        "Compare the [event summary](comparison.json) and [managed visits](managed.csv). All visit "
        "numbers count from the first native fixed-slot update. A dash means no drill request or "
        "head was observed before returning to idle.", "",
        "| Contact after visit | Native request | Managed head | Native recovery | Managed recovery | Native idle | Managed idle |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for case in report_data["cases"]:
        row = [case["after"] or "None"]
        for pair in zip(case["native"], case["managed"], strict=True):
            row.extend(pair)
        lines.append("| " + " | ".join("–" if v is None else str(v) for v in row) + " |")
    lines += [
        "", "## Native boundary", "",
        "Use the stage 07 foreground and camera (4096,1280). The mounted Kangaroo begins at "
        "(4224,1440) facing right with 32 HP. Hold fire through visit 66 and release. "
        "Run `$00:D96E` through the fixed-slot and weapon passes up to `$00:D9D5`. "
        "After the specified visit, supply a one-point attacker at (4219,1440) to `$04:CB31`. "
        "The original overlap and damage calls reach `$04:CC5C` and `$04:CE8F`. "
        "This is an inserted contact. No naturally occurring attacker at that location has been proved.", "",
        "The [release handler](../native-code/x3/x3-shared-039f1d.md) can suppress the request "
        "while still advancing the pose script. The contact after 74 holds the counter at 41 on "
        "visit 75 while the marker advances. The next opportunity never arrives on that release. "
        "The controls at 69 and 75 bracket the five missed requests.", "",
        "## Managed boundary", "",
        "The .NET fixture uses the original `ChimeraRideArmor.OnThink`, `OnTakeDamagePost` and "
        "`X3KangarooDrill.TryLaunch` in the device-free `LadderGapPhysicsTests` setup. Start at "
        "local (128,159) in DrillRelease with age zero after entering Drilling. Visit 68 is its "
        "first update. A one-point damage case assigns 31 HP and invokes the actual post-damage "
        "method with a left-side attacker. It bypasses contact detection, physics and camera scroll. "
        "The fixture uses a constant synthetic pose and no original textures. It counts creation of "
        "the drill head with slots available. It does not update the head or simulate its collision.", "",
        "The CSV gives contact visit (0 for none), visit, internal age, signed recoil, cooldown, "
        "head count, punch flag and phase (0 release, 1 recovery, 2 idle). Age advances in "
        "`UpdateVehicle`. The recoil branch runs `UpdateRecoil` instead. `UpdateDrill` tests "
        "age 8 to start the projectile. The native marker and this age are separate clocks. "
        "Keep recovery and idle transitions as controls when changing the launch test.", "",
        "## Verification", "",
        "Run `python -B tools/parity/native_kangaroo_release.py` with the pinned X3 image. "
        "Use `--compare-managed` to run all eight cases and the existing head, shaft and slot "
        "controls in a clean temporary .NET 9 test project. Use `--compare-managed --write` to "
        "publish a reviewed update. No game scene, art extraction or audio playback is required.", ""]
    return {"README.md": "\n".join(lines), "comparison.json": json.dumps(report_data, indent=2)+"\n",
            "managed.csv": rows_csv(measurements)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires .NET")
    schedules = native(asm.load_game("X3"))
    measured, hashes = (managed(), None) if args.compare_managed else recorded()
    docs = documents(schedules, measured, hashes)
    for row in json.loads(docs["comparison.json"])["cases"]:
        print(row["after"], row["native"], row["managed"])
    asm.verify(docs, DEST, args.write)


if __name__ == "__main__":
    main()
