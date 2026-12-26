"""Trace X1 item placements to support and compare sub-tank persistence on first touch."""
import argparse
from copy import deepcopy
from hashlib import sha256
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture
import test_x1_bank81_effects as slots


DEST = asm.ROOT/"docs/parity/native-x1-pickups"
FILES = ("XSharp/Engine/Entities/Items/Item.cs", "XSharp/Engine/Entities/Items/SubTankItem.cs",
         "XSharp/Engine/Games/GameManager.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
         "tools/parity/native_managed_fixture.py", "tools/parity/native_x1_pickups.py",
         "tools/parity/test_x1_bank81_effects.py")
FIXTURE = r"""
using System.IO;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class TankResearchProbe : SubTankItem
    {
        public int Requests;
        public void Touch(Player player) => base.OnStartTouch(player);
        protected override void OnCollecting(Player player) => Requests++;
        protected override bool RemoveAfterCollection => false;
    }

    [Fact]
    public void ResearchX1TankPersistence()
    {
        var level = new LevelDefinition("stage", () => new MemoryStream());
        var manager = new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, level);
        var player = Target();
        player.Health = 16;
        player.Origin = (128,119);
        var tank = new TankResearchProbe();
        var location = new Vector(128,FixedSingle.FromSubpixels(119 * 256 + 8));
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var key = (string)typeof(Item).GetMethod("SessionItemId",flags)!.Invoke(tank,[location])!;
        typeof(Item).GetField("sessionItemId",flags)!.SetValue(tank,key);
        int[] Sample() => [tank.Collected ? 1 : 0, manager.WasCollected(key) ? 1 : 0,
                           manager.Context.SubTanks.Count, tank.Requests];
        var before = Sample();
        tank.Touch(player);
        var contact = Sample();
        tank.Touch(player);
        var repeated = Sample();
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root,"tank.json"), JsonSerializer.Serialize(new {before,contact,repeated}));
    }
}
"""


def managed():
    def collect(root):
        return json.loads((root/"tank.json").read_text(encoding="utf-8"))
    return run_fixture({"ItemResearch.cs": FIXTURE}, "FullyQualifiedName~ResearchX1TankPersistence", collect,
                       enemy_definitions=True)


def claim(image):
    def sample(cpu):
        return dict(state=list(slots.state(cpu)), mask=cpu.byte(0x1F99), link=cpu.byte(0x1F3B),
                    subTanks=[cpu.byte(0x1F83+i) for i in range(4)], locks=list(slots.locks(cpu)))
    p = slots.settled(image, 5, 32)
    slots.contact(p)
    before = sample(p)
    slots.step(p)
    cases = {}
    for change in ("same", "move", "zeroHp", "full", "outside"):
        q = deepcopy(p)
        if change == "move":
            q.put(slots.PLAYER+5, 5, 2)
        if change == "zeroHp":
            q.put(slots.PLAYER+39, 128)
        if change == "full":
            for i in range(4):
                q.put(0x1F83+i, 0x81+i)
        if change == "outside":
            q.put(0x1E4D, 193, 2)
        slots.step(q)
        cases[change] = sample(q)
    return dict(before=before, contact=sample(p), following=cases)


def compare(native, observed):
    for k in ("before", "contact", "repeated"):
        row = observed[k]
        if len(row) != 4 or any(type(v) is not int or v < 0 for v in row) or max(row[:2]) > 1:
            raise ValueError(f"Invalid managed observation {k}")
    return dict(nativeMaskAtContact=bool(native["contact"]["mask"] & 32),
                nativeMaskNextVisit=bool(native["following"]["same"]["mask"] & 32),
                managedOwnedAtContact=bool(observed["contact"][1]))


def report(image, observed, hashes=None):
    if hashes is None:
        hashes = {k: sha256((asm.ROOT/k).read_bytes()).hexdigest() for k in FILES}
    native = claim(image)
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], inputs=hashes,
                placements=slots.pickup_traces(image), claim=native, managed=observed,
                comparison=compare(native, observed))


def documents(d):
    lines = [
        "# X1 placed pickups and sub-tank acquisition", "",
        f"X1 USA 1.0 `{d['romSha1']}`. [Per-visit traces](traces.json) cover all 29 type-zero "
        "placements with selectors 02, 05 and 0B, including entries with the same subtype in one "
        "stage. The CPU fixture uses each [native foreground](../native-placements/README.md) "
        "and keeps the camera at placement minus (128,112). There is no player in the placement "
        "sweep. Each visit is one slot dispatch. Two further visits follow the first transition to "
        "phase 4.", "",
        "The initial coordinates are pixels. Final Y and stored downward speed are signed-axis "
        "measurements in 1/256 pixel units. Support records the first set floor bit. Phase 4 "
        "records the later transition. The stored speed can remain nonzero after displacement stops. "
        "The traces also retain both rates, visibility, phase and substate.", "",
        "| Stage | ID | Parameter | X | Y | Support | Phase 4 | Final Y × 256 | Stored rate |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for item in d["placements"]:
        visits = item["visits"]
        floor = next(t for t, r in enumerate(visits, 1) if r["floor"])
        phase = next(t for t, r in enumerate(visits, 1) if r["phase"] == 4)
        lines.append(f"| {item['stage']:02X} | {item['selector']:02X} | {item['parameter']:02X} | "
                     f"{item['x']} | {item['y']} | {floor} | {phase} | {visits[-1]['y']} | {visits[-1]['vy']} |")
    lines += [
        "", "## From overlap to persistent ownership", "",
        "[Sub-tank assembly](../native-code/x1/x1-shared-81e4cd.md) and [heart tank](../native-code/x1/x1-shared-81e998.md). Use a separate flat platform (material 34 hex) starting at Y=128 and a sub-tank at "
        "(128,112) with parameter 20 hex. Put the standing player at the settled integer center "
        "(128,119) with 16 HP. Visit 14 has contact. Clone that state and vary only the condition "
        "for the next visit. A zero effective HP uses 80 hex. The outside case sets camera X to 193. "
        "The four full slots hold 81 through 84 hex.", "",
        "| Point | Primary / phase / step | Mask $1F99 | $1F3B | Slots $1F83…86 | Locks $1F13…18 |",
        "| --- | --- | --- | --- | --- | --- |"]
    def hexes(row):
        return " ".join(f"{n:02X}" for n in row)
    claim_data = d["claim"]
    cases = [("Before", claim_data["before"]), ("Contact", claim_data["contact"])]
    cases.extend(("Next · "+change, row) for change, row in claim_data["following"].items())
    for label, r in cases:
        lines.append(f"| {label} | {hexes(r['state'])} | {r['mask']:02X} | {r['link']:02X} | "
                     f"{hexes(r['subTanks'])} | {hexes(r['locks'])} |")
    lines += ["", "## Managed contact", "",
              "Invoke `Item.OnStartTouch` directly on a `SubTankItem` subclass. The test preloads a "
              "session key from the item helper, uses `LevelTestGameManager` and counts the callback "
              "without running sound, freeze or entity removal. Repeated means a second direct call, "
              "independent of any next simulation tick.", "",
              "| Point | Collected | Session key owned | Sub-tanks | Callback count |",
              "| --- | ---: | ---: | ---: | ---: |"]
    for name in ("before", "contact", "repeated"):
        lines.append(f"| {name} | "+" | ".join(map(str, d["managed"][name]))+" |")
    lines += ["", "The native mask changes on the visit after contact when conditions still allow "
              "acquisition. Moving away does not repeat the overlap test. Check the timing of the "
              "persistent key, native slot allocation, lock bytes and eligibility separately. "
              "Keep heart tanks distinct because their reward starts during the contact visit.", "",
              "## Verification", "",
              "Run `python -B tools/parity/native_x1_pickups.py` with `XSHARP_TEST_ROM_X1` set. "
              "Add `--compare-managed` to rebuild the temporary .NET 9 fixture with the tracked enemy "
              "definition JSON files, without graphics, ROMs or other assets. Inspect the two sides "
              "before using `--compare-managed --write` to refresh the historical measurement.", ""]
    return {"README.md": "\n".join(lines), "traces.json": json.dumps(d, indent=2)+"\n"}


def recorded(image):
    d = json.loads((DEST/"traces.json").read_text(encoding="utf-8"))
    return report(image, d["managed"], d["inputs"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    d = report(image, managed()) if args.compare_managed else recorded(image)
    print(len(d["placements"]), d["comparison"])
    asm.verify(documents(d), DEST, args.write)


if __name__ == "__main__":
    main()
