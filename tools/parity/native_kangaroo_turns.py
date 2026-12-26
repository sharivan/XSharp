"""Compare the X3 Kangaroo idle decision under simultaneous movement and action edges."""
import argparse
from hashlib import sha256
from itertools import product
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture

DEST = asm.ROOT / "docs/parity/native-kangaroo-turns"
CASES = tuple(product((0, 64), (1, 2, 3), (0, 64, 128)))
FILES = ("XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs",
         "XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs",
         "XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs",
         "XSharp/Engine/Keys.cs", "XSharp.Tests/X3RideArmorSlotTests.cs",
         "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "tools/parity/test_x3_bank01_03_hud.py", "tools/parity/native_managed_fixture.py",
         "tools/parity/native_kangaroo_turns.py")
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
    [InlineData(0, 1, 0)]
    [InlineData(0, 1, 64)]
    [InlineData(0, 1, 128)]
    [InlineData(0, 2, 0)]
    [InlineData(0, 2, 64)]
    [InlineData(0, 2, 128)]
    [InlineData(0, 3, 0)]
    [InlineData(0, 3, 64)]
    [InlineData(0, 3, 128)]
    [InlineData(64, 1, 0)]
    [InlineData(64, 1, 64)]
    [InlineData(64, 1, 128)]
    [InlineData(64, 2, 0)]
    [InlineData(64, 2, 64)]
    [InlineData(64, 2, 128)]
    [InlineData(64, 3, 0)]
    [InlineData(64, 3, 64)]
    [InlineData(64, 3, 128)]
    public void ResearchGroundEdges(int facing, int horizontal, int extra)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pose = new byte[256];
        pose[0] = 255;
        typeof(BaseEngine).GetProperty("RideArmorScripts",flags)!.SetValue(engine,pose);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (128,159);
        armor.Health = 32;
        var type = typeof(ChimeraRideArmor);
        type.GetField("rider", flags)!.SetValue(armor,engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor,RideArmorModels.Kangaroo);
        armor.CreateResources();
        void Enter(ChimeraState phase) => type.GetMethod("Enter",flags)!.Invoke(armor,[phase]);
        Enter(ChimeraState.Idle);
        armor.Direction = facing == 0 ? Direction.LEFT : Direction.RIGHT;
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        Assert.True(armor.Landed);
        var think = type.GetMethod("OnThink", flags)!;
        var moveFlag = type.GetField("move", flags)!;
        var held = (horizontal == 1 ? Keys.RIGHT : horizontal == 2 ? Keys.LEFT : Keys.LEFT | Keys.RIGHT)
                 | (extra == 0 ? Keys.NONE : extra == 64 ? Keys.SHOT : Keys.JUMP);
        var events = new List<int[]>();
        for (int visit = 1; visit <= 3; visit++)
        {
            armor.ReadRiderInput(pilot, held, visit == 1 ? held : Keys.NONE);
            think.Invoke(armor, null);
            int action = armor.Phase switch
            {
                ChimeraState.Idle => 2,
                ChimeraState.Walking => 4,
                ChimeraState.Punch => 6,
                ChimeraState.Jumping => 8,
                _ => throw new InvalidOperationException(armor.Phase.ToString())
            };
            events.Add([action, armor.Direction == Direction.RIGHT ? 64 : 0,
                        (bool)moveFlag.GetValue(armor)! ? 1 : 0, armor.Velocity.X.RawValue, armor.Velocity.Y.RawValue]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        var file = $"edges-{facing}-{horizontal}-{extra}.json";
        System.IO.File.WriteAllText(System.IO.Path.Combine(root, file), JsonSerializer.Serialize(events));
    }
}
"""


def key_name(key):
    return "-".join(map(str, key))


def collect(root):
    return {key: json.loads((root/f"edges-{key_name(key)}.json").read_text(encoding="utf-8")) for key in CASES}


def managed():
    return run_fixture({"TurnResearch.cs": FIXTURE}, "FullyQualifiedName~ResearchGroundEdges",
                       collect, enemy_definitions=True)


def native(image):
    from test_x3_bank01_03_hud import kangaroo_turns
    return kangaroo_turns(image)


ACTIONS = {2: "idle", 4: "walk", 6: "punch", 8: "jump"}
FACING = {0: "Left", 64: "Right"}
DIRECTION = {1: "Right", 2: "Left", 3: "Both"}
EXTRA = {0: "None", 64: "Shot", 128: "Jump"}


def validate(rows, managed_side):
    if set(rows) != set(CASES):
        raise ValueError("Require two facings, three directions and three action edges")
    for key, samples in rows.items():
        if len(samples) != 3:
            raise ValueError(f"Missing visit for {key}")
        for sample in samples:
            if (len(sample) != (5 if managed_side else 4) or any(type(n) is not int for n in sample)
                    or sample[0] not in ACTIONS or sample[1 if managed_side else 2] not in FACING
                    or (managed_side and sample[2] not in (0, 1))):
                raise ValueError(f"Invalid visit for {key}")


def report(observed, measured, hashes=None):
    validate(observed, False)
    validate(measured, True)
    if hashes is None:
        hashes = {path: sha256((asm.ROOT/path).read_bytes()).hexdigest() for path in FILES}
    cases = []
    for key in CASES:
        visits = []
        for i, (a, b) in enumerate(zip(observed[key], measured[key], strict=True), 1):
            different = [name for name, left, right in (("action", a[0], b[0]), ("facing", a[2], b[1]))
                         if left != right]
            visits.append(dict(visit=i, native=list(a), managed=list(b), different=different))
        cases.append(dict(facing=key[0], direction=key[1], extra=key[2], visits=visits,
                          firstDifference=next((v["visit"] for v in visits if v["different"]), None)))
    return dict(game="X3", romSha1=asm.REVISIONS["X3"], inputs=hashes, cases=cases)


def recorded():
    data = json.loads((DEST/"comparison.json").read_text(encoding="utf-8"))
    rows = {(row["facing"], row["direction"], row["extra"]): [v["managed"] for v in row["visits"]]
            for row in data["cases"]}
    validate(rows, True)
    return rows, data["inputs"]


def actions(rows):
    names = [ACTIONS[row[0]] for row in rows]
    return names[0] + " ×3" if len(set(names)) == 1 else " → ".join(names)


def documents(observed, measured, hashes=None):
    data = report(observed, measured, hashes)
    count = sum(row["firstDifference"] is not None for row in data["cases"])
    lines = [
        "# X3 Kangaroo turns from idle", "",
        f"Action or facing differs in {count} of 18 input combinations during the first three visits. "
        "The [observations](comparison.json) include the native X coordinate and managed velocity. "
        "The comparison only uses action and facing.", "",
        "| Initial facing | Held | Extra | Native actions | Managed actions | First difference |",
        "| --- | --- | --- | --- | --- | ---: |"]
    for key, case in zip(CASES, data["cases"], strict=True):
        lines.append(f"| {FACING[key[0]]} | {DIRECTION[key[1]]} | {EXTRA[key[2]]} | "
                     f"{actions(observed[key])} | {actions(measured[key])} | {case['firstDifference'] or '–'} |")
    lines += [
        "", "## Reproduce the decision", "",
        "Use the mounted stage 07 fixture at (4224,1440) after boarding. Supply an initial facing of "
        "0 (left) or 64 (right). Hold a horizontal mask of 1 (right), 2 (left) or 3 (both), plus "
        "0, 64 (shot) or 128 (jump). Supply the corresponding edge only on the first visit. "
        "Run the native fixed-slot code from `$00:D96E` to `$00:D9D5` on each visit. "
        "The both-directions case checks the bit priority and makes no claim about a physical D-pad.", "",
        "The [idle routine](../native-code/x3/x3-shared-039683.md) uses the Z flag left by "
        "`$03:A389`. Left clears bit 6, then increments A from $40 to $41 to clear Z. Right sets bit 6 "
        "and retains the zero test of its previous value. A turn from left to right can therefore "
        "reach the shot or jump test in idle. Right alone leaves the armor idle for that first "
        "visit. X first changes by 304/256 pixels on visit 3. Facing right and pressing left "
        "starts walking on visit 1 and moves the armor on visit 2.", "",
        "The .NET test calls `ReadRiderInput` and `OnThink` on the actual Kangaroo in Idle at local "
        "(128,159). A zero-depth contact supplies ground support. The player, synthetic pose "
        "and device-free entity setup come from the managed tests. The fixture omits physics, "
        "terrain sweeps, rendering and movement of the pilot. Check the order of the jump, shot "
        "and horizontal tests in `ChimeraRideArmor.UpdateVehicle` when revisiting this decision.", "",
        "Native rows contain action, substep, facing and absolute X in 1/256 pixels. "
        "Managed rows contain normalized action, facing, movement request, raw VX and raw VY "
        "in 1/65536 pixels per update. Actions 2, 4, 6 and 8 mean idle, walk, punch and jump. "
        "The two sides have different coordinate origins and only the native fixture integrates X.", "",
        "## Verification", "",
        "Run `python -B tools/parity/native_kangaroo_turns.py` to check the pinned image against "
        "the recorded managed visits. Use `--compare-managed` to run the 18 cases in a temporary "
        ".NET 9 project, and `--compare-managed --write` to record a reviewed result.", ""]
    return {"README.md": "\n".join(lines), "comparison.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires .NET")
    observed = native(asm.load_game("X3"))
    measured, hashes = (managed(), None) if args.compare_managed else recorded()
    docs = documents(observed, measured, hashes)
    asm.verify(docs, DEST, args.write)
    for case in json.loads(docs["comparison.json"])["cases"]:
        print(case["facing"], case["direction"], case["extra"], case["firstDifference"])


if __name__ == "__main__":
    main()
