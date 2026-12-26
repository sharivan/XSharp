"""Compare X2 support and head selection on the same semi-charge shot."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture

DEST = asm.ROOT / "docs/parity/native-hanged-reploid"
STEPS = (0, 6, 8)
CENTERS = range(810, 891)
ZONES = ("None", "Support", "Head")
FILES = ("XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs",
         "XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs",
         "XSharp.Tests/HangedReploidDamageTests.cs", "tools/parity/test_x2_bank01_reploid.py",
         "tools/parity/native_managed_fixture.py", "tools/parity/native_hanged_reploid.py")
FIXTURE = r"""
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class HangedReploidPriorityResearch
{
    [Fact]
    public void ResearchHangedOverlap()
    {
        var rows = new List<int[]>();
        Vector origin = (374, 872);
        foreach (byte step in new byte[]{0, 6, 8})
            for (int y = 810; y <= 890; ++y)
            {
                var box = new Box(349, y - 9, 38, 18);
                int zone = (int)HangedReploid.SelectHitZone(box, origin, 8, step);
                rows.Add([step, y, zone]);
            }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, "hanged.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def collect(root):
    return json.loads((root/"hanged.json").read_text(encoding="utf-8"))


def managed():
    return run_fixture({"HangedOverlap.cs": FIXTURE},
                       "FullyQualifiedName~ResearchHangedOverlap|"
                       "FullyQualifiedName~NativeDamageRegionsSelectSupportHeadAndBody|"
                       "FullyQualifiedName~TheThreeDamageRegionsHaveDifferentReactionsAndHeadFacesBothSides",
                       collect, enemy_definitions=True)


def native(image):
    from test_x2_bank01_reploid import head_overlap_samples
    return head_overlap_samples(image, CENTERS)


def recorded():
    data = json.loads((DEST/"comparison.json").read_text(encoding="utf-8"))
    rows = [[r["step"], y, r["managed"]] for r in data["runs"] for y in range(r["first"], r["last"]+1)]
    return rows, data["inputs"]


def report(samples, measured, hashes=None):
    keys = [(step, y) for step in STEPS for y in CENTERS]
    if ([(r["step"], r["shotY"]) for r in samples] != keys
            or any(len(r) != 3 or any(type(n) is not int for n in r) or not 0 <= r[2] <= 2 for r in measured)
            or [(step, y) for step, y, _ in measured] != keys):
        raise ValueError("Require one zone per visit in step and Y order")
    if hashes is None:
        hashes = {path: sha256((asm.ROOT/path).read_bytes()).hexdigest() for path in FILES}
    runs, differences = [], 0
    previous = None
    fields = ("zone", "nextRoutine", "nextState", "nextStep", "burst", "drop", "item",
              "seed", "support", "hp", "command")
    setup = ("actorX", "actorY", "facing", "state", "playerX", "shotX", "shotFacing",
             "boxX", "boxY", "width", "height")
    for row, (step, y, zone) in zip(samples, measured, strict=True):
        if tuple(row[k] for k in setup) != (374, 872, 43, 8, 341 if step == 8 else 324,
                                            374, 0, 349, y-9, 38, 18):
            raise ValueError("Native and managed bounding boxes must be identical")
        outcomes = {k: row[k] for k in fields}
        if outcomes["zone"] not in range(len(ZONES)):
            raise ValueError("Unexpected native zone")
        differences += outcomes["zone"] != zone
        key = step, zone, outcomes
        if key == previous:
            runs[-1]["last"] = y
        else:
            runs.append(dict(step=step, first=y, last=y, native=outcomes, managed=zone))
        previous = key
    return dict(game="X2", romSha1=asm.REVISIONS["X2"], inputs=hashes,
                count=len(keys), differences=differences, zones=ZONES, runs=runs)


def documents(samples, measured, hashes=None):
    data = report(samples, measured, hashes)
    lines = [
        "# Hanged Reploid support and head priority in X2", "",
        f"Zone selection differs in {data['differences']} of {data['count']} trials. Each row combines "
        "consecutive integer Y positions with the same native outcome and managed selection. "
        "Both endpoints are included. The [complete intervals](comparison.json) retain every trial.", "",
        "| Step | Shot Y | Native | Managed | Count | Native routine/state/step | Item selector called |",
        "| ---: | ---: | --- | --- | ---: | --- | ---: |"]
    for row in data["runs"]:
        a, b = row["first"], row["last"]
        bounds = str(a) if a == b else f"{a}–{b}"
        n, zone = row["native"], row["managed"]
        result = ZONES[zone]
        if n["zone"] != zone:
            result = "**" + result + "**"
        entry = "/".join(str(n[k]) for k in ("nextRoutine", "nextState", "nextStep"))
        lines.append(f"| {row['step']} | {bounds} | {ZONES[n['zone']]} | {result} | "
                     f"{b-a+1} | {entry} | {n['drop']} |")
    lines += [
        "", "## Controlled shot", "",
        "Reach state 8 from the original hanging actor by applying a body hit and running `$00:D211` "
        "to step 0, 6 or 8. The actor stands at (374,872) with facing byte `$2B`. Hold player X "
        "at 324 for steps 0 and 6, or 341 for step 8. Clone each state before every trial. "
        "The ID 2 projectile in slot `$1118` uses descriptor `$06:B5EA`, shot X=374, facing 0 "
        "and integer Y from 810 through 890. Its offset (−6,0) and half extents (19,9) "
        "give an absolute box at (349,Y−9) of size 38 by 18.", "",
        "The [native response](../native-code/x2/x2-shared-01c192.md) is identified by the "
        "actual branch taken. The .NET fixture calls `HangedReploid.SelectHitZone` with the same "
        "box and state using the existing collision library. Positions are supplied independently. "
        "There is no managed weapon movement, attack resolution, item draw or enemy update in this comparison.", "",
        "## Two effects to test independently", "",
        "- **Order.** At step 0, the support owns 814–862 and the head owns 863–873. At steps 6 and 8 "
        "the support owns 814–844 and the head owns 845–873. The shared interval 845–862 changes "
        "winner. Use Y=859 to distinguish the two orders away from the edges.",
        "- **Edges.** Test 813/814/815, 844/845, 861/862/863 and 872/873/874 separately. At 862, "
        "an exclusive support edge can hide the order mismatch at steps 6 and 8. Do not add the "
        "number of order changes and boundary changes as independent differences.", "",
        "At step 0 the support routes to step 10 and the head to step 12. The effect request "
        "also occurs on the step 0 miss. At steps 6 and 8 a head hit reaches routine/state 4/4, "
        "issues command `$23` and calls the item selector. Initial word `$00D0` becomes `$02D2` "
        "and the first item word is `$0202`. These are native requests. The JSON records the "
        "post-dispatch values of the routine, state, step, burst and item calls, item word, RNG "
        "word, support link, HP byte and command number. The zone codes are 0 none, 1 support and 2 head.", "",
        "## Verification", "",
        "Run `python -B tools/parity/native_hanged_reploid.py` with the pinned X2 image. Use "
        "`--compare-managed` to recompile the original selector in a temporary .NET 9 project "
        "and check the existing small-box controls. Use `--compare-managed --write` to publish "
        "a reviewed measurement.", ""]
    return {"README.md": "\n".join(lines), "comparison.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires .NET")
    samples = native(asm.load_game("X2"))
    measured, hashes = (managed(), None) if args.compare_managed else recorded()
    docs = documents(samples, measured, hashes)
    asm.verify(docs, DEST, args.write)
    data = json.loads(docs["comparison.json"])
    print(data["differences"], "different selections in", data["count"], "trials")


if __name__ == "__main__":
    main()
