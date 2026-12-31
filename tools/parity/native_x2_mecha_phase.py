"""X2 USA. Follow Mecha Arm's five delay counters across the two object passes."""
import argparse
from functools import lru_cache
from hashlib import sha256
import json
from pathlib import Path
from typing import NamedTuple

import annotated_routines as asm
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
import test_x2_bank07_mecha as m

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b39-mecha-phase.md"
DATA = PAGE.with_suffix(".json")
CURRENT = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
LINKS = tuple(range(0x1818, 0x18B8, 32))
TARGETS = tuple((x, left) for x in (0, 38, -38, 47, -47) for left in (0, 1))
LAST = 190
NAMES = ("tip", "angle", "hold", "owner", "player", "links", "angles", "timers")


def require(value, message):
    if not value:
        raise ValueError(message)


class State(NamedTuple):
    tip: tuple
    angle: int
    hold: int
    owner: bool
    player: tuple
    links: tuple
    angles: tuple
    timers: tuple


def vector(image, table, angle):
    return tuple((v ^ 128) - 128 for v in asm.read(image, table + ((angle * 2) & 126), 2))


def original(image, dx, left):
    stage, index = (9, 41) if left else (0, 44)
    event = m.placements.decode_directory(image, m.placements.DIRECTORIES["X2"])[stage][2][index]
    require((event.kind, event.selector, event.parameter) == (3, 5, left), "Wrong anchor")
    p = m.foreground(image, stage)
    m.place(p, m.ANCHOR, event)
    x, y = event.x, event.y
    for address, value in ((0x1E5D, x - 128), (0x1E60, y - 60), (0x09DD, x + dx),
                           (0x09E0, y + 90), (0x09F8, 0xA153)):
        p.put(address, value, 2)
    p.put(0x09FF, 16)
    p.put(0x1F2B, 1)  # Skip level events and camera, keep both object passes enabled.

    def at(slot):
        return p.word(slot + 5) - x, p.word(slot + 8) - y

    out, events = [], []
    for t in range(LAST + 2):
        age = t - 1
        points = tuple(at(slot) for slot in LINKS)
        angles = tuple(p.byte(slot + 30) for slot in LINKS)
        timers = tuple(p.byte(slot + 31) for slot in LINKS)
        p.put(0x09CC, t)
        for addr in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F38):
            p.put(addr, 0)
        p.run(0x00CEAB, stop={0x00CF3C}, limit=15000)
        require(p.trace.index(0x00D1C1) < p.trace.index(0x00D008), "Unexpected actor order")
        if age == 0:
            require(tuple(p.byte(slot + 31) for slot in LINKS) == (4, 5, 6, 7, 8), "Link start")
            require(tuple(p.word(slot + 26) for slot in LINKS) == (m.ANCHOR, *LINKS[:-1]), "Link chain")
            require(p.word(m.CLAW + 51) == LINKS[-1], "Tail address")
        if age == 1:
            require(at(m.CLAW) == (0, 20) and at(LINKS[-1]) == (0, 70), "First partial pose")
        if age < 2:
            continue
        angle = p.byte(m.CLAW + 53)
        ax, ay = vector(image, 0x06C069, angle)
        px, py = points[-1]
        require(at(m.CLAW) == (px + ax, py + ay + 12), f"Wrong predecessor for claw at {age}")
        require(p.trace.index(0x078F01) < p.trace.index(0x00D008), "Pose follows the small slots")
        previous = (0, 0)
        for position, a in zip(points, angles, strict=True):
            lx, ly = vector(image, 0x06E755, a)
            require(position == (previous[0] + lx, previous[1] + ly), f"Wrong link angle at {age}")
            previous = position
        latch, phase, target = p.byte(0x7FCD6C), p.byte(m.CLAW + 2), p.word(0x7FCD6A)
        owner = bool(latch or phase == 6)
        if owner:
            require(target == 0x09D8, "Missing player pointer during carry")
        for pc, label in ((0x078F70, "latch"), (0x078D9B, "hold"),
                          (0x078DD8, "clear"), (0x08DC3C, "fall")):
            if pc in p.trace:
                events.append([label, age])
                if label == "clear":
                    require((phase, latch, target) == (6, 0, 0x09D8), "Unexpected early release")
                if label == "fall":
                    require((phase, latch, target) == (0, 0, 0), "Player remained attached")
        out.append(State(at(m.CLAW), angle, p.byte(0x7FCD69), owner, at(0x09D8), points, angles, timers))
    return out, events


@lru_cache(maxsize=1)
def native_cases(image):
    return {target: original(image, *target) for target in TARGETS}


SOURCES = ("XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2MechaArmReviewTests.cs",
           "XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs", "XSharp.Enemies.Common/ContentEnemy.cs",
           "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Player.cs",
           "XSharp/Engine/Entities/Sprite.cs")
PROGRAM = r"""
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
while (Console.ReadLine() is string line)
{
    int[] row = line.Split(' ').Select(int.Parse).ToArray();
    int dx = row[0], dy = row[1], flip = row[2], count = row[3];
    using var suite = (IDisposable)Activator.CreateInstance(fixture)!;
    object Call(string name, params object[] args) => fixture.GetMethod(name, instance)!.Invoke(suite, args);
    Call("Prepare", typeof(MechaArm));
    var player = (Player)Call("Target");
    player.Origin = (100 + dx, 100 + dy);
    var arm = (MechaArm)Call("Spawn", typeof(MechaArm));
    arm.KillOnOffscreen = false;
    arm.CarriesLeft = flip != 0;
    T Field<T>(string name) => (T)typeof(MechaArm).GetField(name, instance)!.GetValue(arm)!;
    // Only the isolated test instance changes, once immediately after Spawn.
    var timers = Field<int[]>("timers");
    if (!timers.SequenceEqual(new[] {6,7,8,9,10})) throw new InvalidDataException("Initial counters");
    for(int i=0; i<5; i++) timers[i] -= row[4];
    for(int age = 0; age <= count; age++)
    {
        if (age > 0)
        {
            arm.PreThink();
            arm.DoFrame();
            arm.PostThink();
        }
        if (age < 2) continue;
        if (arm.ControllerAge != age || arm.Origin != new Vector(100,100))
            throw new InvalidDataException("Changed clock");
        string XY(Vector v) => $"{v.X.Floor()-100} {v.Y.Floor()-100}";
        var tip = arm.CurrentAnimation;
        Console.Write($"{dx} {row[4]} {flip} {age} {arm.HoldRemaining} {(player.IsCaptured ? 1 : 0)} " +
            $"{XY(player.Origin)} {XY(tip.DrawOrigin)} {Field<int>("clawAngle")} {tip.CurrentFrame}");
        for (int i = 1; i <= 5; ++i)
        {
            var link = arm.GetAnimation(i);
            Console.Write($" {XY(link.DrawOrigin)} {Field<int[]>("angles")[i-1]} {Field<int[]>("timers")[i-1]}");
        }
        Console.WriteLine();
    }
}
"""


def compiled(directory):
    folder = Path(directory).resolve(strict=True)
    inputs = list(documents(folder, SOURCES, revision=DEC29))
    keys = [(dx, left, adj) for dx, left in TARGETS for adj in (0, 1, 2)]
    out = {key: [] for key in keys}
    inputs.extend(f"{dx} 90 {left} {LAST} {adj}" for dx, left, adj in keys)
    for line in run_control(folder, PROGRAM, inputs, x2_enemies=True):
        row = tuple(map(int, line.split()))
        dx, adj, left, age = row[:4]
        group = out[dx, left, adj]
        require(len(row) == 32 and len(group) + 2 == age, "Managed sample misalignment")
        group.append(State(row[8:10], row[10], row[4], bool(row[5]), row[6:8],
                           tuple(row[j:j + 2] for j in range(12, 32, 4)), row[14::4], row[15::4]))
    require(all(len(v) == LAST - 1 for v in out.values()), "Missing managed update")
    return out


def digest(rows):
    return sha256(json.dumps(rows, separators=(",", ":")).encode()).hexdigest()


def changes(rows):
    held = False
    transitions = []
    for age, state in enumerate(rows, 2):
        if state.owner != held:
            transitions.append(age)
            held = state.owner
    return transitions


def compare(native, host):
    counts = [0] * len(NAMES)
    first = [None] * len(NAMES)
    for age, (expected, actual) in enumerate(zip(native, host, strict=True), 2):
        for i, (a, b) in enumerate(zip(expected, actual, strict=True)):
            if a != b:
                counts[i] += 1
                first[i] = first[i] or age
    return dict(transitions=changes(host), first=first, mismatches=counts, digest=digest(host))


def receipt(cases, controls):
    rows = []
    for dx, left in TARGETS:
        states, events = cases[dx, left]
        rows.append(dict(dx=dx, left=left, digest=digest(states), events=events,
                         transitions=changes(states),
                         controls=[compare(states, controls[dx, left, n]) for n in (0, 1, 2)]))
    return dict(schema=1, image=asm.REVISIONS["X2"], build=DEC29, source=CURRENT,
                fields=list(NAMES), ages=[2, LAST], rows=rows)


def counts(data, n):
    values = [r["controls"][n]["mismatches"] for r in data["rows"]]
    return [sum(column) for column in zip(*values, strict=True)]


def verify(data, cases=None):
    require((data["schema"], data["image"], data["build"], data["source"]) ==
            (1, asm.REVISIONS["X2"], DEC29, CURRENT), "Wrong build")
    require(data["fields"] == list(NAMES) and data["ages"] == [2, LAST], "Changed fields")
    require([(r["dx"], r["left"]) for r in data["rows"]] == list(TARGETS), "Missing placement")
    for row in data["rows"]:
        key = row["dx"], row["left"]
        if cases is not None:
            states, events = cases[key]
            require((row["digest"], row["transitions"], row["events"]) ==
                    (digest(states), changes(states), events), "Different native states")
        if row["transitions"]:
            grab, drop = row["transitions"]
            require(row["events"] == [["latch", grab], ["hold", grab + 1],
                                      ["clear", drop - 1], ["fall", drop]], "Unexpected release")
        else:
            require(not row["events"], "No target should be latched")
        require(len(row["controls"]) == 3, "Missing comparison")
        for n, control in enumerate(row["controls"]):
            require(len(control["first"]) == len(control["mismatches"]) == len(NAMES), "Column count")
            for v, f in zip(control["mismatches"], control["first"], strict=True):
                require(isinstance(v, int) and 0 <= v < LAST and (f is None if not v else 2 <= f <= LAST),
                        "Changed update count")
            if n == 1:
                require(control["digest"] == row["digest"] and control["transitions"] == row["transitions"]
                        and not any(control["mismatches"]), "One-step diagnostic no longer agrees")
    require(counts(data, 0) == [550, 150, 204, 10, 189, 578, 578, 1690], "Different stock clock")
    require(counts(data, 2) == [511, 150, 204, 10, 174, 550, 550, 1690], "Different two-step control")


def same_source():
    require(source_bytes(SOURCES[2], revision=DEC29) == source_bytes(SOURCES[2], revision=CURRENT),
            "Controller source changed")


def render(data):
    verify(data)
    lines = []
    for row in data["rows"]:
        def span(values):
            return " / ".join(map(str, values)) if values else "—"

        base = row["controls"][0]
        stage = "09 / 41" if row["left"] else "00 / 44"
        lines.append(f"| {stage} | {row['dx']:+d} | {span(row['transitions'])} | "
                     f"{span(base['transitions'])} | {base['first'][0]} | {base['mismatches'][0]} |")
    summary = "\n".join(lines)
    totals = "\n".join("| " + name + " | " + " | ".join(map(str, counts(data, i))) + " |"
                       for i, name in enumerate(("6…10, stock", "5…9", "4…8")))
    url = "https://github.com/sharivan/XSharp/blob/"
    return f"""# B39 and B45 · Mecha Arm from first link delay to player release

**A one-update change to the five starting timers aligns all 1,890
measured poses in this control.** With the stock controller, a player
38 pixels to either side is caught one update late. Release into fall
is one update late in all six captures, including both centered starts.

The original is X2 USA `{asm.REVISIONS['X2']}`.
The managed run uses [the integration fixture]({url}{DEC29}/{SOURCES[0]}#L20-L35)
at `{DEC29}`. The [actor source]({url}{CURRENT}/{SOURCES[2]}#L96-L139)
is byte-identical at `{CURRENT}`. Only the first revision was executed.
These tests concern the timing of the poses in B39 and of the grip
event in B45. They make no statement about sound output or the
rendered player image. No equivalent X1 or X3 controller was tested.

## Align the clocks at the claw

1. Place the original type 3, ID $05 anchor from the specified event.
   Start at enemy visit 0. Camera left/top is (x−128,y−60).
   Give X 16 HP, descriptor $A153 and integer position (x+dx,y+90).
   There is no player physics pass. Keep $1F2B at 1 to skip stage
   events and camera updates. Run $00:CEAB through the boundary
   before $00:CF3C. The enemy pass at $00:CEEE precedes the small
   slots at $00:CF39. Leave ordinary slot scheduling enabled.
2. **Age 0 is visit 1.** Links $1818, $1838, $1858, $1878 and
   $1898 initialize with delays 4…8. Each +$1A word points back
   one record in the chain, the first to anchor $0D18. The claw
   at $0D58 points to $1898 via +$33. Age 1 still has the partial
   claw offset (0,20) while the links reach (0,70) later in that
   same update. The managed actor starts fully extended.
3. Compare ages 2…190 inclusive. At entry to each enemy pass take
   the five link positions, +$1E angles and +$1F countdowns. Compare
   them with the managed links at the end of that age. The native
   claw uses those positions **before** the small slots move again.
   Read the updated claw, player and hold counter after the pass.
   All coordinates below are relative to the anchor.
4. The managed fixture starts at (100,100). Use Spawn, then one
   PreThink, DoFrame and PostThink per age with no other entities
   stepping. Keep the actor's one-update delay on the bend command.
   Change only the initial timer values in independent test instances.
   Neither diagnostic changes the assembly on disk.

| Stage / event | dx | Native grip / fall | Stock capture / release | First tip difference | Different tip positions |
|---|---:|---|---|---:|---:|
{summary}

At +38 in event 41, age 6 selects link angles (32,31,32,32,32)
for the claw. Stock has (31,32,32,32,32). Their tips still coincide.
At age 8 both claw angles are 28, but the original tip is (7,85)
and stock is (6,86). At 19 the original reaches (30,78) and sets
the latch. Stock reaches (29,78) and waits until 20.

## Changes measured across the ten starts

Each count is the number of differing ages for that group. A change
on one or all five links counts once. Groups can differ simultaneously.

| Initial timers | Tip XY | Tip angle | Hold | Capture | Player XY | Link XY | Link angles | Link timers |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
{totals}

With the one-update bend delay still present, the managed links need
4…8 at the **first** update to supply the next claw pose. Starting
at 5…9 and decrementing once gives this result. Starting directly at
4…8 advances them too soon. Check a packaged spawn against the first
two visits before applying that change. The partial pose and native
end-of-pass drawing order remain separate checks.

## Instruction and state boundaries

The [full annotated routines](../native-code/x2/x2-shared-078e68.md)
include the parent steering and the link command table. These sites
use DBR $06 for the signed pairs. Direct page D selects the current
link or claw. Y is twice the low six bits of its angle. The link adds
each signed pair to its predecessor. The claw adds another 12 to Y.

| Bus | Headerless file | A / index | Instruction | Meaning |
|---|---|---|---|---|
| `01:E742` | `00E742` | 8/8 | `ADC $0B` | Carry clear. Add ordinal 1…5 to 3. |
| `01:E744` | `00E744` | 8/8 | `STA $1F` | Save the initial link timer. |
| `01:E75D` | `00E75D` | 8/8 | `DEC $1F` | Only Z set admits a turn and reload to 3. |
| `01:E7DF` | `00E7DF` | 8/8 | `LDA $E755,Y` | Link X. The next byte is Y, read at $01:E7F9. |
| `07:8F01` | `038F01` | 8/8 | `LDA $C069,Y` | Claw X. Read Y at $07:8F1B. |
| `07:8F70` | `038F70` | 8/16 | `STA $7FCD6C` | Latch a valid overlap after the carry test and player guard. |
| `07:8D9B` | `038D9B` | 8/16 | `STA $7FCD69` | Enter the 50-count hold one age after the latch. |
| `07:8DD8` | `038DD8` | 8/16 | `STA $7FCD6C` | Clear the latch at distance under 24, select local phase 6. |
| `07:8E06` | `038E06` | 8/16 | `JSL $08DC3C` | Request fall after the last placement and speed reset. |
| `07:8E1A` | `038E1A` | 16/16 | `STA $7FCD6A` | Clear the target word and resume the waiting path. |

At phase 6 the latch is already clear but $7F:CD6A still points
to $09D8. Use the fall call on the following update to compare
release with IsCaptured. This also explains why comparing just the
latch leaves one apparent difference per capture at 5…9.

## Reproduction

The [numeric record](b39-mecha-phase.json) keeps event times, counts
and digests of the eight fields. It contains no state or graphics.
Run in `tools/parity`. The offline check needs the record and report.
For the full run supply the pinned X2 image, Git objects, .NET 9 and
a directory with the integration build, its dependencies and portable
symbols. The control checks the assembly IDs and seven source files.

```sh
python -B native_x2_mecha_phase.py
python -B native_x2_mecha_phase.py --rom
python -B native_x2_mecha_phase.py --assemblies "$XSHARP_TEST_MECHA_ASSEMBLIES" --write
python -B -m unittest test_x2_mecha_phase
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--assemblies", type=Path)
    args = parser.parse_args()
    if args.write and not args.assemblies:
        parser.error("A fresh managed build and the private image are required to rewrite the evidence")
    cases = native_cases(asm.load_game("X2")) if args.rom or args.assemblies else None
    if args.assemblies:
        same_source()
        data = receipt(cases, compiled(args.assemblies))
    else:
        data = json.loads(DATA.read_bytes())
    verify(data, cases)
    for path, content in ((DATA, json.dumps(data, indent=2) + "\n"), (PAGE, render(data))):
        if args.write:
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == content, f"Stale {path.name}")
    print("10 placements and directions, 1,890 native poses and 5,670 managed poses checked.")


if __name__ == "__main__":
    main()
