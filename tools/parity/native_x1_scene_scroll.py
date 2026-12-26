"""Measure X1 scene $60 scrolling against the existing .NET 9 capsule controller."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
import native_dialogue_programs as text
from native_stream_comparison import run_managed
from test_x1_intro_successors import scene_scroll


DEST = asm.ROOT / "docs/parity/native-x1-scene-scroll"
FILES = ("XSharpShared/Serialization/SerializableAttribute.cs",
         "XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs")
PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using Kind = XSharp.Engine.Players.X1CapsuleDialogueTextControl.CommandKind;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
var d = doc.RootElement[0];
var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
if (Convert.ToHexString(SHA1.HashData(image)).ToLowerInvariant() != d.GetProperty("romSha1").GetString())
    throw new InvalidDataException("Unexpected X1 revision");
var program = image.AsSpan(Convert.ToInt32(d.GetProperty("fileOffset").GetString(), 16),
                           d.GetProperty("length").GetInt32());
foreach (var input in d.GetProperty("cases").EnumerateArray()) {
    int firstClock = input.GetProperty("initial").GetInt32();
    bool slow = input.GetProperty("throttle").GetBoolean();
    var task = new X1CapsuleDialogueTextControl(program);
    List<int[]> movement = [], rows = [];
    int t = 0;
    while (task.Active) {
        if (t >= 10000) throw new InvalidDataException("Text task did not retire");
        var u = task.Advance(new(SlowScroll: slow, Frame: unchecked((byte)(firstClock + t))));
        foreach (var command in u.Commands) {
            if (command.Kind == Kind.Scroll && command.Value != 0)
                movement.Add([t, command.Value]);
            if (command.Kind == Kind.ClearRow)
                rows.Add([t, task.Snapshot.LastRenderedScroll, command.Address]);
        }
        t++;
    }
    var s = task.Snapshot;
    if (s.Position != program.Length || s.Visible != 0 || s.Mouth != 1)
        throw new InvalidDataException("Unexpected final dialogue state");
    Console.WriteLine(JsonSerializer.Serialize(new {
        id = input.GetProperty("id").GetString(), movement, rows, waits = t-1
    }));
}
"""


def scenarios():
    return [dict(id=f"scene-{i}", initial=i, throttle=True, step=1) for i in range(8)] + [
        dict(id="two-pixel", initial=0, throttle=True, step=2),
        dict(id="default", initial=0, throttle=False, step=2),
    ]


def request(image):
    report = text.catalogue("X1", image)
    target = report["slots"][0x60 & text.PROFILES["X1"].mask]
    d = report["programs"][target]
    if not d["capsuleSubset"] or d["controls"].get("81", 0):
        raise ValueError("Expected an accepted program with no player confirmation")
    return dict(romSha1=report["romSha1"], address=target, fileOffset=d["fileOffset"],
                length=d["length"], cases=scenarios())


def compact(movement, rows, waits):
    """Store exact arithmetic runs only after verifying every visit and row."""
    if len(movement) < 2 or len(rows) != 98:
        raise ValueError("Unexpected movement or row count")
    first_tick, step = movement[0]
    stride = min(right[0] - left[0] for left, right in zip(movement, movement[1:]))
    if stride < 1 or step not in (1, 2):
        raise ValueError("Unrecognized scroll increment or stride")
    # An unthrottled program has an extra suspension at the end of
    # each scroll command. In the throttled profile that suspension
    # consumes one of the seven idle clock positions between moves.
    idle_after = []
    for left, right in zip(movement, movement[1:]):
        delay = right[0] - left[0] - stride
        if delay:
            if delay != 1 or stride != 1 or left[1] % 8:
                raise ValueError("Unrecognized gap in the movement timeline")
            idle_after.append(left[1])
    if len(idle_after) != (31 if stride == 1 else 0):
        raise ValueError("Unexpected number of visible tail waits")
    expected = []
    tick = first_tick
    for offset in range(step, 785, step):
        expected.append((tick, offset))
        tick += stride + int(offset in idle_after)
    if expected != [tuple(m) for m in movement]:
        raise ValueError("Movement times or offsets do not follow the recorded progression")
    clears = [(tick, y, 0x0800 + 32 * ((y // 8 + 28) % 64)) for tick, y in expected if y % 8 == 0]
    if clears != [tuple(r) for r in rows]:
        raise ValueError("Row time, scroll offset or clear address differs")
    if waits != clears[-1][0] + 2:
        raise ValueError("Missing final row or tail suspension")
    return dict(firstMove=first_tick, movementStride=stride, step=step, moves=len(expected),
                firstClear=clears[0][0], clearStride=8 * stride // step, extraWaitAfterOffsets=idle_after,
                clears=len(clears), finalOffset=clears[-1][1], lastClear=clears[-1][0], waits=waits)


def original(image, config):
    controls = {} if config["step"] == 1 else dict(step=2, gate=int(config["throttle"]))
    p, rows, cues, waits = scene_scroll(image, 0x60, config["initial"], **controls)
    if (p.pc, p.byte(0x60), p.byte(0x1F7F), p.byte(0x1F34), bool(p.byte(0x1F37)), cues) != (
            0x8080B9, 0, 0, config["step"], config["throttle"], []):
        raise ValueError("Unexpected caller configuration or termination")
    # The selector has no multi-unit delay. Confirm every suspension site
    # before reconstructing time from execution order and the observed rows.
    t = 0
    movement = []
    for pc in p.trace:
        if pc in (0x80E6CC, 0x80E8E6, 0x80E92C, 0x80E93C):
            t += 1
        elif pc == 0x80E8D5:
            movement.append((t, p.byte(0x1F34) * (len(movement) + 1)))
    if t != waits or p.word(0xBE) != movement[-1][1] or p.trace.count(0x80E93C) != 32:
        raise ValueError("Inconsistent suspension, final offset or tail count")
    return compact(movement, rows, waits)


def measure_managed(data):
    observations = run_managed({"X1": data}, FILES, PROGRAM)
    if [row["id"] for row in observations] != [case["id"] for case in data["cases"]]:
        raise ValueError("Missing or reordered managed test")
    return {row["id"]: compact(row["movement"], row["rows"], row["waits"]) for row in observations}


def sources():
    return {name: sha256((asm.ROOT / name).read_text(encoding="utf-8-sig").encode()).hexdigest()
            for name in FILES}


def compare(image, data, managed):
    if set(managed) != {case["id"] for case in data["cases"]}:
        raise ValueError("Unexpected managed case list")
    cases = []
    for config in data["cases"]:
        native = original(image, config)
        current = managed[config["id"]]
        cases.append(dict(**config, native=native, managed=current,
                          nativeMinusManaged=native["waits"] - current["waits"], same=native == current))
    return dict(**{k: v for k, v in data.items() if k != "cases"}, sourceSha256=sources(), cases=cases)


def recorded(path):
    saved = json.loads((path / "timing.json").read_text(encoding="utf-8"))
    if saved["sourceSha256"] != sources():
        raise ValueError("Managed sources changed. Rerun --compare-managed before regenerating.")
    return {row["id"]: row["managed"] for row in saved["cases"]}


def documents(data):
    cases = data["cases"]
    base = cases[0]
    n, c = base["native"], base["managed"]
    lines = [
        "# X1 post-Sigma scene scroll", "",
        f"X1 USA 1.0 `{data['romSha1']}`. Selector `$60` reads the {data['length']}-byte program "
        f"at `${data['address']}` (file `${data['fileOffset']}`). "
        "The [scene](../native-code/x1/x1-shared-80a1ca.md) sets both the pixel increment "
        "`$1F34` and the throttle `$1F37` to one after registering the "
        "[text worker](../native-code/x1/x1-shared-80e8b5.md). "
        "The [program census](../native-dialogue-programs/x1.md) uses the worker defaults.", "",
        f"With clock zero the ROM consumes **{n['waits']:,}** suspension units and "
        f"`X1CapsuleDialogueTextControl` with `SlowScroll` consumes **{c['waits']:,}**. "
        f"The first accepted increment at unit {n['firstMove']} is {n['step']} pixel in the ROM "
        f"and {c['step']} pixels in the controller. Both clear {n['clears']} rows in the same order "
        f"and end at offset {n['finalOffset']}. The first row clears at units {n['firstClear']} and "
        f"{c['firstClear']}, respectively.", "",
        "| Profile | Initial clock | Native increment | Throttle | Native waits | Managed waits | Difference |",
        "| --- | ---: | ---: | --- | ---: | ---: | ---: |",
    ]
    for case in cases:
        throttle = "Every eighth clock" if case["throttle"] else "Every clock"
        profile = "Scene" if case["step"] == 1 else "Step override" if case["throttle"] else "Worker defaults"
        lines.append(f"| {profile} | {case['initial']} | {case['step']} | {throttle} | "
                     f"{case['native']['waits']} | {case['managed']['waits']} | {case['nativeMinusManaged']} |")
    lines.extend([
        "", "## Interpretation", "",
        "Unit zero starts at worker entry. Buttons are idle. The inline queue drains at every yield. "
        "Model one increment of `$0B9C` per suspension, as in the active scene hold at `$80:A1B7`. "
        "With the throttle enabled, only clocks divisible by eight advance. The last row suspension "
        "and the extra wait under `$1F7F=0` both precede termination. The counts exclude display "
        "latency, fade, other actors and the surrounding scene.", "",
        "The final two rows change WRAM only between registration and worker entry. Restoring the "
        "two-pixel default while retaining the throttle tests the increment independently. Clearing "
        "the throttle as well reproduces the census profile. A scene implementation using this "
        "controller needs to represent the caller's increment separately from the clock gate. "
        "The test uses this controller in isolation. It does not establish that the current game "
        "routes the post-Sigma scene through it.", "",
        "The [measurements](timing.json) record exact progressions after verifying every movement "
        "time and every row. Native movements use the executed store times and the step byte, checked "
        "against the scroll word and request address at every crossing. Managed measurements use the "
        "actual scroll and clear commands. The stored strides are the regular intervals. "
        "Without throttling, add one unit after each listed extra-wait offset. With throttling, "
        "the 31 intermediate tail waits fall inside the seven skipped clocks. For row `i` from 1 to 98 the word address is "
        "`$0800 + 32 × ((i + 28) mod 64)`. Only aggregate timing and source identities are stored.", "",
        "## Reproduce", "",
        "Set `XSHARP_TEST_ROM_X1` to the pinned image. Run "
        "`python -B tools/parity/native_x1_scene_scroll.py` to check the cartridge results and the recorded "
        "managed measurements. Add `--compare-managed` to compile the existing controller and its "
        "serialization attribute in a temporary .NET 9 project. Use `--compare-managed --write` to "
        "refresh both files after reviewing changes.", "",
    ])
    return {"README.md": "\n".join(lines), "timing.json": json.dumps(data, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh .NET measurement")
    image = asm.load_game("X1")
    data = request(image)
    traces = measure_managed(data) if args.compare_managed else recorded(DEST)
    results = compare(image, data, traces)
    asm.verify(documents(results), DEST, args.write)
    print(f"Verified {len(results['cases'])} X1 scene profiles and 98 clear requests per profile.")


if __name__ == "__main__":
    main()
