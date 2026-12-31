"""ENG-20261231-01. Read the managed X3 effect pool before and after Frost Shield allocation."""

import ast
from dataclasses import dataclass
from hashlib import sha256
from pathlib import Path

from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
import native_x3_frost_fragment_probe as probe
from test_x3_catfish_managed_frost_freeze import active, observed, pixels

TARGET = "2be5ebaed041f79c030de4468007b8c237e3418b"
INPUT = "d9615dcef2de0bc4ca5d18af453db6be3f33c1e75957fa3889e5b9e443acd05e"
SOURCES = (
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/NativeFrostShield.cs",
    "XSharp/Engine/NativeX3WeaponEffects.cs",
    "XSharp/Engine/Entities/Effects/X3FrostFragment.cs",
    "XSharp/Engine/Entities/Effects/X3DashDust.cs",
    "XSharp/Engine/Entities/Effects/X3GroundDashSpark.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerGunOrigin.cs",
    "XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharpShared/Engine/Players/X2/X2CrystalHunterFragmentControl.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Enemies.X3/Enemies/Functional/Crablaster.cs",
    "XSharp.Enemies.X3/Enemies/Functional/CrablasterShellPiece.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3ShatterPiece.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs",
    "XSharp.Tests/TornadoFangIntegrationTests.cs",
)

TRACE = r"""
    int now = -1;
    var fxProxy = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
    var fxPool = fxProxy.GetType().GetField("native", instance)!.GetValue(fxProxy)!;
    var fxMem = (byte[])fxPool.GetType().GetField("memory", instance)!.GetValue(fxPool)!;
    var fxOwners = (int[])fxPool.GetType().GetField("owners", instance)!.GetValue(fxPool)!;
    var past = new string[40];
    void TraceSlots(string stage)
    {
        for (int k = 0; k < fxOwners.Length; k++)
        {
            int slot = 0x1818+32*k;
            int m = 32*k, owner = fxOwners[k];
            int flag = fxMem[m]+256*fxMem[m+1], x = fxMem[m+4], y = fxMem[m+7];
            string sig = owner+" "+flag+" "+x+" "+y;
            if (past[k] == sig) continue;
            past[k] = sig;
            var entity = owner<0 ? null : engine.Entities.OfType<Entity>().FirstOrDefault(e=>e.Index==owner);
            var typeName = entity?.GetType().Name ?? "-";
            Console.WriteLine("@ "+now+" "+stage+" "+slot+" "+sig+" "+typeName);
        }
    }
"""


def program():
    """Read the requested control as a literal. Preserve its private reflection flags."""
    raw = source_bytes("tools/parity/native_x3_catfish_enemy_control.py", revision=TARGET)
    assignment, = [node for node in ast.parse(raw).body if isinstance(node, ast.Assign)
                   and isinstance(node.targets[0], ast.Name) and node.targets[0].id == "PROGRAM"]
    code = ast.literal_eval(assignment.value)
    intro = code[:code.index("string directory =")].replace("using System.Reflection;", "").replace(
        "using System.Runtime.Loader;", "")
    checks = SYMBOL_CHECK.replace(
        "const BindingFlags instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;", "")
    body = code[code.index("var type = tests.GetType"):]
    code = intro + "\n#nullable disable\n" + checks + "\n_ = hidden;\n#nullable restore\n" + body
    for anchor, replacement in (
        ("    for (int i = j; i < v.Length; ++i)", TRACE + "    for (int i = j; i < v.Length; ++i)"),
        ("        int t = v[0] + i - j;", '        int t = v[0] + i - j;\n        now = t; TraceSlots("begin");'),
        ("        string afterPose =", '        TraceSlots("player");\n        string afterPose ='),
        ("                foreach (var chip in chips.ToArray())",
         '                TraceSlots("effects");\n                foreach (var chip in chips.ToArray())'),
        ("        if (inspectDash) previous", '        TraceSlots("end");\n        if (inspectDash) previous'),
    ):
        require(code.count(anchor) == 1, f"Unexpected instrumented anchor {anchor}")
        code = code.replace(anchor, replacement)
    return code


def inputs(image, scene):
    for _, cpu in probe.replay_tasks(image, scene, 1, probe.BEGIN-1, probe.vectors(probe.FROST),
                                     prepare=probe.from_pause):
        prior = cpu.low()
    packet, = (line for label, limit, line in probe.variants(image, scene, prior)
               if label == probe.BOTH and limit == probe.LAST)
    packet = probe.FROZEN + " " + packet.partition(" ")[2]
    require(sha256((packet+"\n").encode()).hexdigest() == INPUT, "Different route from pause")
    return packet


@dataclass(frozen=True)
class Change:
    t: int
    stage: str
    slot: int
    index: int
    header: int
    x: int
    y: int
    kind: str


def decode(lines):
    original, changes = [], []
    for line in lines:
        if not line.startswith("@ "):
            original.append(line)
            continue
        _, t, stage, slot, index, header, x, y, name = line.split()
        changes.append(Change(int(t), stage, *map(int, (slot, index, header, x, y)), name))
    return probe.decode_camera(original), changes


def run(directory):
    image = probe.asm.load_game("X3")
    scene = probe.load_scene(probe.ROOT, probe.FROST)
    path = Path(directory).resolve(strict=True)
    records = [*documents(path, SOURCES, revision=TARGET), inputs(image, scene)]
    visits, rows = decode(run_control(path, program(), records, x3_enemies=True))
    return scene, visits, rows


DEST = probe.asm.ROOT/"docs/parity/cloud-reviews/p02-frost-piece-host.md"
FIRST = (0x1938, 0x1958, 0x1978, 0x1998)
NEXT = (0x18D8, 0x18F8, 0x1918, 0x19D8)


def world(x, y):
    return x+(1280 << 8), y+(896 << 8)


def short(value):
    return f"{value >> 8:04X}.{value & 255:02X}"


def compare(scene, visits, changes):
    require(tuple(visits) == tuple(range(13, 5516)), "Incomplete Frost route")
    host = observed(visits, run_held=True)
    native = {t: active(scene.sample(t)) for t in visits}
    wrong = [t for t in visits if host[t] != native[t]]
    integer = [t for t in visits if pixels(host[t]) != pixels(native[t])]
    slots = [t for t in visits if host[t].keys() != native[t].keys()]
    counts = [t for t in visits if len(host[t]) != len(native[t])]
    require(wrong == list(range(3166, 3258)) and integer[0] == 3168 and len(integer) == 83 and
            slots == list(range(3191, 3258)) and counts == [3251], "Unexpected route differences")
    require(not visits[3165].fragments and not visits[3166].late.frozen and
            sum(v.late.frozen for v in visits.values()) == 37, "Different recovery conditions")
    births = [r for r in changes if r.t == 3166 and r.kind == "X3FrostFragment"]
    require(tuple(r.slot for r in births) == FIRST and len(visits[3166].fragments) == 4, "First batch")
    for r, sample in zip(births, visits[3166].fragments, strict=True):
        m, camx, camy, existed, x, y, remains, xx, yy = sample
        require((r.stage, r.header, m, camx, camy, existed, remains, world(x, y), xx-x, yy-y) ==
                ("effects", 1, r.slot, 553, 128, 0, 1, (0x078C00, 0x049000), r.x, r.y), "Activation")
        vacancy = [c for c in changes if c.slot == m and c.t < 3166][-1]
        require((vacancy.header, vacancy.x, vacancy.y) == (0, r.x, r.y), "Different retained fractions")
    for t in range(3166, 3191):
        for m, delta in zip(FIRST, (0, 0, 128, -64), strict=True):
            require(host[t][m][0] == native[t][m][0] and host[t][m][1]-native[t][m][1] == delta,
                    f"Different relative velocity at {t} slot {m:04X}")
    require(tuple(r.slot for r in changes if r.t == 3191 and r.kind == "X3FrostFragment") == NEXT and
            sorted(set(native[3191])-set(native[3190])) == [0x18D8, 0x1918, 0x19D8, 0x19F8],
            "Later first-free choice")
    require((len(host[3251]), len(native[3251])) == (2, 3), "Count at 3251")
    return host, native


def history(changes, m, first, last):
    return [(r.t, r.kind, r.x, r.y) for r in changes if first <= r.t <= last and r.slot == m]


def render(scene, visits, changes):
    host, native = compare(scene, visits, changes)
    rows = []
    for t in (3166, 3167, 3168):
        for m in FIRST if t == 3166 else FIRST[2:]:
            x, y = world(*host[t][m])
            u, v = world(*native[t][m])
            require(x == u, "Different X")
            rows.append(f"| {t} | ${m:04X} | {short(x)} | {short(y)} | {short(v)} | {y-v:+d} |")
    owners = []
    for m in FIRST:
        records = history(changes, m, 2904, 3165)
        require(records[-1][1] == "-", "No free snapshot")
        for t, kind, x, y in records:
            if kind == "-":
                continue
            released = next(c for c in records if c[0] > t and c[1] == "-")
            owners.append(f"| ${m:04X} | {kind} | {t} | {x:02X}/{y:02X} | {released[0]} | "
                          f"{released[2]:02X}/{released[3]:02X} |")
    return f"""# P02 / P04, X3 Frost Shield in the managed Catfish control

ENG-20261231-01, engine `{TARGET}`.
The first unequal field at 3166 is the Y fraction of `$1978`.
`X3WeaponFragment.OnSpawn` imports `$A0` where the recording has `$20`.
The first two pieces are controls. The fourth also has an unequal Y fraction.

## Boundary of the first write

All four `X3FrostFragment` instances enter `ObserveFragment` with
`Alive=false` and the same integer origin, X `$078C` and Y `$0490`.
The camera passed to this call is (553, 128) in host coordinates.
Add (1280, 896) to recover the game coordinates. On this update,
`NativeFrostShield.cs` lines 64–86 rounds the origin down.
`SnesObjectSlotPool.TryAllocate` reads the two fractions from the free
record at offsets +4 and +7. `X3FrostFragment.cs` lines 66–93 applies them
in `X3WeaponFragment.OnSpawn` before `motion.Begin`. The same-frame
guard then returns without `motion.Step`. The owner survives the visit.
No fragment was active at 3165.

The following coordinates are hexadecimal integer and fractional bytes.
The last column gives host minus recorded Y in signed 1/256 pixels.

| Observation | Slot | Both X | Host Y | Recorded Y | Difference |
| ---: | --- | --- | --- | --- | ---: |
{chr(10).join(rows)}

All four Y offsets stay constant through 3190. The first
integer discrepancy is at 3168. Look at the previous owners before
changing the gravity, visibility boundary or release test.

## Previous owners in the host

Each row starts with a new allocation and ends at the first observed
vacancy. Fractions are hexadecimal X/Y. The last pair survives until
the next owner. The change observer samples after the player, before
small effects, at the end of the pass and at the next loop entry.

| Slot | Owner | Allocated | Initial | Vacant | Retained |
| --- | --- | ---: | --- | ---: | --- |
{chr(10).join(owners)}

In `X3DashDust.AdvanceDust` the 24 increments subtract
`16 × (1 + … + 24) = 4800` subpixels, or `+$40` modulo 256.
Visit 25 kills the dust before adding velocity. The pool writes the
released position in `SnesObjectSlotPool.Release`. The host gives
`$1978` to dust at 3036. The recorded last selector there is `$0B`.
The host gives `$1998` to dust at 3040. Their Y residues are already
different before the next Frost activation.

For the four `CrablasterShellPiece` reservations at each of 3019 and
3140, the host has no fifth reservation in this pool.
`Crablaster.OnExplode` calls `Enemy.OnExplode` after the four pieces.
`Enemy.cs` lines 375–389 calls `BaseEngine.CreateExplosionEffect`.
At `BaseEngine.cs` lines 5651–5685 only the X1 path reserves a small
slot. X3 creates a generic `ExplosionEffect`. The nearby 2974 event
demonstrates a reserved `X3SmallExplosionEffect` at `$1938`.
The [native allocation trace](p02-frost-reuse.md) distinguishes this
earlier occupancy difference from the activation at 3166.
The original allocates `$02/05` at `$1958` on 3019 and at
`$18D8` on 3140 through `$04:D6B9–D6DB`. Other causes of different
occupancy require independent controls.

## Later first-free choice

At 3191 four more pieces appear. The host selects
`$18D8, $18F8, $1918, $19D8`. The recording selects
`$18D8, $1918, $19D8, $19F8`. In the host, `X3GroundDashSpark`
occupies `$18F8` from 3162 until it releases the slot at 3170.
The recording reuses this slot for `$0B/00` on 3187. The two
sets differ on all 67 observations from 3191 through 3257.
The number differs only at 3251, with two in the host and three
in the recording. No retirement in this later set explains 3166.

## Reproduction and limits

The recorded controls originate at pause. The hold profile uses
`fragment-held`, including 37 frozen observations and the last camera
during recovery. The original input line has SHA-256 `{INPUT}`
including its final LF. Across 5,503 observations, the slot or full
position comparison differs on 92 consecutive rows, 3166–3257, and the
integer comparison differs on 83. These are counts against the private
X3 USA recording. The controlled .NET fixture omits the full level
renderer. The results cover neither X1 nor X2.

To verify privately, use the [recovery setup](../native-x3-frost-freeze/README.md)
with a trusted .NET 9 output for the revision above, its portable
symbols and the Crablaster and Earth Commander logical metadata.
The control reads the C# literal from that Git revision and checks
{len(SOURCES)} source documents against the assemblies before invoking
the test host. Here `XSharp` and `XSharp.Enemies.X3` were compiled
from the named revision. The support binaries came from `ce0f310a6`
with matching source documents for the tested paths.

From `tools/parity` run `python -B -m unittest test_x3_frost_piece_managed`.
Set `XSHARP_TEST_X3_FROST_PIECES` to the build directory and supply
`XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_FROST_INITIAL_WRAM`. To regenerate, run
`python -B managed_x3_frost_piece.py --write`. No capture data or
build artifacts belong in Git.
"""


def main():
    import argparse
    import os

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, default=os.getenv("XSHARP_TEST_X3_FROST_PIECES"))
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if not args.directory:
        parser.error("Provide --directory or XSHARP_TEST_X3_FROST_PIECES")
    output = render(*run(args.directory))
    if args.write:
        DEST.write_text(output, encoding="utf-8", newline="\n")
    elif output != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Different first Frost piece or previous owner")


if __name__ == "__main__":
    main()
