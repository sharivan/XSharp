"""Compare X1 checkpoint admission with two call patterns for CameraEventScanner."""
import argparse
from copy import deepcopy
from hashlib import sha1, sha256
import json
from pathlib import Path
import os
import subprocess
from tempfile import TemporaryDirectory

import annotated_routines as asm
import native_checkpoints as checkpoints
import native_placements as placements
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-camera-preload"
SOURCE = ("XSharp/Engine/Levels/CameraEventScanner.cs", "XSharpShared/Serialization/SerializableAttribute.cs")
CONTEXT = ("XSharp/Engine/Entities/CameraEventSpawner.cs", "XSharp.Tests/NativeEventActivationTests.cs")
OCCUPANCY = 0x7EFA02
POOLS = ((0x1628, 48, 16), (0x1928, 32, 31), (0x1D08, 16, 16), (0x0E68, 64, 15))
CS = r"""
using System.Text.Json;
using XSharp.Engine.Levels;

var cases = JsonSerializer.Deserialize<Dictionary<string,int[][]>>(Console.In.ReadToEnd())!;
var result = new Dictionary<string,int[][]>();
foreach (var (key, rows) in cases)
{
    ushort x = (ushort)rows[0][0], y = (ushort)rows[0][1];
    var events = rows.Skip(1).ToArray();
    int[] Apply(CameraEventBand[] bands) => CameraEventScanner.InScanOrder(
        bands, events, a => ((ushort)a[1], (ushort)a[2])).Select(a => a[0]).ToArray();
    var scanner = new CameraEventScanner();
    var views = new List<int[]> { Apply(scanner.Step(x, y)) };
    scanner.Reset(x, unchecked((ushort)(y - 288)));
    for (int step = 1; step <= 8; step++)
        views.Add(Apply(scanner.Step(x, unchecked((ushort)(y - 256 + 32 * step)))));
    result.Add(key, views.ToArray());
}
Console.Write(JsonSerializer.Serialize(result));
"""
PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <NuGetAudit>false</NuGetAudit>
    <UseSharedCompilation>false</UseSharedCompilation>
</PropertyGroup>
</Project>
"""


def _check(condition, message):
    if not condition:
        raise ValueError(message)


def _at(bus):
    return dict(address=asm.label(bus), fileOffset=f"{asm.offset(bus):06X}")


def _column_index(p, events):
    """Verify the actual RAM table and sentinel built by $80:DB87."""
    i = 0
    for column in range(257):
        _check(p.word(0x7EF800 + 2 * column) == (OCCUPANCY & 65535) + 5 * i,
               f"Unexpected directory entry at column {column}")
        while i < len(events) and events[i].column == column:
            address = OCCUPANCY + 5 * i
            _check((p.byte(address), p.word(address + 1), p.word(address + 3))
                   == (0, events[i].y, events[i].address & 65535), f"Bad row {i}")
            i += 1
    _check(i == len(events), "Incomplete column traversal")


def build(image, stage, events):
    p = Probe(image, db=0x86)
    p.put(0x1F7A, stage)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    _column_index(p, events)
    return p


def claims(p, events):
    """Match chronological writes to the allocated slot and the original placement."""
    result = []
    for address, value in p.writes:
        if not OCCUPANCY <= address < OCCUPANCY + len(events) * 5:
            continue
        event, offset = divmod(address - OCCUPANCY, 5)
        _check(offset == 0 and value == 1, "Unexpected event workspace write")
        row = events[event]
        base, stride, count = POOLS[row.kind]
        slots = [s for s in range(base, base + stride * count, stride)
                 if p.byte(s) and p.word(s + 12) == address & 65535]
        _check(len(slots) == 1, f"Unexpected owners for row {event}")
        s = slots[0]
        _check((p.word(s + 5), p.word(s + 8), p.byte(s + 10), p.byte(s + 11))
               == (row.x, row.y, row.selector, row.parameter), f"Bad slot payload {s:04X}")
        result.append((event, s))
    return result


def preload(p, record, events):
    """Use a stage index with no claims and submit eight camera increments."""
    p = deepcopy(p)
    x, y = record["camera"]
    p.put(0x1F81, record["index"])
    p.run(0x80E60D, limit=2000)
    _check((p.word(0x1E4D), p.word(0x1E50), p.word(0x1E6A), p.word(0x1E6C)) == (x, y, x, y),
           "Checkpoint camera mismatch")
    p.run(0x8099BA)
    _check((p.word(0xD7), p.word(0x1E50), p.word(0x1E6C)) == (y, y - 256 & 65535, y - 288 & 65535),
           "Unexpected starting camera")
    seen = []
    steps = []
    for step in range(1, 9):
        p.run(0x8099D7, limit=5000)
        _check((p.pc, p.word(0x1E50), p.trace.count(0x80DCF1), p.byte(0x1FFE))
               == (0x80DCF0, y - 256 + 32 * step & 65535, 10, 0), "Wrong camera sweep")
        _check((p.m, p.ix, p.db, p.d, p.s) == (8, 8, 0x86, 0, 0x1FF), "Unbalanced scan")
        _check({(i.m, i.x) for i in p.executed.values() if i.bus == 0x80DCF1} == {(16, 16)}, "Column width")
        rows = claims(p, events)
        step_indices = [i for i, _ in rows]
        seen.extend(step_indices)
        _check(len(rows) == p.trace.count(0x80DD75) == p.trace.count(0x80DD66), "Rejected allocation")
        steps.append(rows)
    _check(len(seen) == len(set(seen)), "Multiple admissions of a placement")
    _check(set(seen) == {i for i in range(len(events)) if p.byte(OCCUPANCY + 5 * i)}, "Claim mismatch")
    return steps, p


def native(image):
    _check(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Wrong X1 revision")
    records, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    packaged = checkpoints.packaged("X1", image, records, placements.LEVELS / "X1")
    streams = placements.decode_directory(image, placements.DIRECTORIES["X1"])
    inputs, probes = {}, {}
    for stage in range(13):
        events = streams[stage][2]
        placements.verify_events("X1", stage, events, placements.read_events(placements.LEVELS, "X1", stage))
        p = build(image, stage, events)
        for rec in records:
            if rec["stage"] != stage:
                continue
            point = rec["index"]
            key = f"{stage:02X}/{point}"
            inputs[key] = [rec["camera"], *([r.index, r.x, r.y] for r in events)]
            steps, _ = preload(p, rec, events)
            probes[key] = dict(checkpoint=_at(rec["address"]), camera=rec["camera"],
                               packaged=(stage, point) in packaged, rows=[
                                   dict(step=step, event=i, slot=f"{s:04X}", lane=events[i].kind,
                                        selector=f"{events[i].selector:02X}", **_at(events[i].address))
                                   for step, rows in enumerate(steps, 1) for i, s in rows])
    return inputs, probes


def hashes():
    files = {file: sha256((asm.ROOT / file).read_bytes()).hexdigest() for file in SOURCE + CONTEXT}
    files["tools/parity/native_camera_preload.py"] = sha256(Path(__file__).read_bytes()).hexdigest()
    return files


def compare_managed(inputs):
    """Compile only the scanner and its serialization attribute. Input is geometry over stdin."""
    with TemporaryDirectory(prefix="xsharp-camera-") as folder:
        root = Path(folder)
        files = {file: (asm.ROOT / file).read_bytes() for file in SOURCE}
        for file, data in files.items():
            (root / Path(file).name).write_bytes(data)
        (root / "Preload.csproj").write_text(PROJECT, encoding="utf-8")
        (root / "Program.cs").write_text(CS, encoding="utf-8")
        (root / "NuGet.Config").write_text("<configuration><packageSources><clear /></packageSources></configuration>")
        env = dict(os.environ, DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_PROCESSOR_COUNT="2")
        subprocess.run(["dotnet", "build", "Preload.csproj", "-c", "Release", "-m:1", "--nologo"],
                       cwd=root, check=True, env=env, timeout=180)
        result = subprocess.run(["dotnet", "bin/Release/net9.0/Preload.dll"], cwd=root,
                                text=True, input=json.dumps(inputs), stdout=subprocess.PIPE,
                                check=True, env=env, timeout=60)
        _check(all((asm.ROOT / file).read_bytes() == data for file, data in files.items()), "Managed sources changed during run")
        return json.loads(result.stdout)


def read_managed(path=DEST):
    return json.loads((path / "managed.json").read_text(encoding="utf-8"))


def _lane_order(events, indices, lane):
    return [i for i in indices if events[i].kind == lane]


def compare(image, probes, measured):
    """Keep set changes, order and same-pool changes separate."""
    readers = placements.decode_directory(image, placements.DIRECTORIES["X1"])
    _check(isinstance(measured, dict) and probes.keys() == measured.keys(), "Mismatched checkpoints")
    results = {}
    for key, probe in probes.items():
        events = readers[int(key[:2], 16)][2]
        scans = measured[key]
        _check(isinstance(scans, list) and len(scans) == 9 and all(isinstance(view, list) for view in scans),
               f"Expected fresh and eight incremental scans at {key}")
        fresh, *steps = scans
        replay = [i for step in steps for i in step]
        for seq in (fresh, replay):
            _check(all(type(i) is int and 0 <= i < len(events) for i in seq)
                   and len(set(seq)) == len(seq), f"Invalid event order at {key}")
        original = [r["event"] for r in probe["rows"]]
        steps_equal = all(seq == [r["event"] for r in probe["rows"] if r["step"] == step]
                          for step, seq in enumerate(steps, 1))
        different_set = sorted(set(fresh) ^ set(original))
        same_pool = [lane for lane in range(4) if _lane_order(events, original, lane) != _lane_order(events, fresh, lane)]
        diff = []
        for i in different_set:
            e = events[i]
            diff.append(dict(event=i, side="native" if i in original else "fresh", x=e.x, y=e.y,
                             relativeY=e.y - probe["camera"][1], lane=e.kind, selector=f"{e.selector:02X}",
                             **_at(e.address)))
        results[key] = dict(**probe, fresh=fresh, samePoolDifferences=same_pool, setDifferences=diff,
                            initialResult="membership" if diff else ("order" if original != fresh else "same"),
                            eightIncrementalStepsMatch=steps_equal)
    return results


def crossing(image, stage):
    """Isolate the two controllers after real column admission. X1 01 uses a synthetic camera nudge."""
    point, n, register, axis, service = {1: (2, 62, 0x1F0A, 0xBAD, 0x80B4FD),
                                         4: (1, 48, 0x1F08, 0xBB0, 0x80B087)}[stage]
    records, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    rec = next(r for r in records if r["stage"] == stage and r["index"] == point)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    steps, p = preload(build(image, stage, events), rec, events)
    owner = dict(pair for step in steps for pair in step)
    y = rec["camera"][1]
    p.put(0x1E6C, y, 2)
    p.put(0x1E50, y + (1 if stage == 4 else -1), 2)
    p.run(0x80DC4C, limit=5000)
    extra = claims(p, events)
    if stage == 1:
        _check(n not in owner and extra == [(n, 0x1D28)], "Controlled upper strip missed event 62")
        owner.update(extra)
    else:
        _check(n in owner and not extra, "Already claimed lower row duplicated")
    p.d = owner[n]
    p.put(0xBAD, rec["player"][0], 2)
    p.put(0xBB0, rec["player"][1], 2)
    p.put(register, rec["selectors"][2 if stage == 1 else 0])
    border = events[n].x if stage == 1 else events[n].y
    result = []
    for coordinate in (p.word(axis), border - 1, border, border - 1):
        p.put(axis, coordinate, 2)
        p.run(0x83FD7B, limit=10000)
        _check((p.byte(owner[n]), p.byte(owner[n] + 1)) == (1, 2), "Unexpected splitter retirement")
        result.append([coordinate, p.byte(owner[n] + 2), p.byte(register), p.trace.count(service)])
    return result


def render(data):
    rows = data["checkpoints"]
    def text(sequence):
        return ", ".join(map(str, sequence)) or "—"

    same = sum(row["initialResult"] == "same" for row in rows.values())
    order = sum(row["initialResult"] == "order" for row in rows.values())
    membership = len(rows) - same - order
    per_pool = sum(bool(row["samePoolDifferences"]) for row in rows.values())
    replay = sum(row["eightIncrementalStepsMatch"] for row in rows.values())
    total = sum(len(row["rows"]) for row in rows.values())
    lines = [
        "# X1 camera admission before READY", "",
        f"Across {len(rows)} checkpoint records the CPU allocates {total} slots. With the same placement "
        f"candidates in stream order, a new C# scanner returns exactly the same sequence at **{same}** "
        f"records. At **{order}** only the order changes. At **{membership}** the sets differ. "
        f"Filtering each sequence by pool leaves {per_pool} differences. "
        f"Calling the scanner with the eight native camera positions instead reproduces all eight steps at "
        f"**{replay} of {len(rows)}** checkpoints.", "",
        "The comparison isolates [CameraEventScanner.Step and InScanOrder]"
        "(../../../XSharp/Engine/Levels/CameraEventScanner.cs). The [spawner]"
        "(../../../XSharp/Engine/Entities/CameraEventSpawner.cs) can prefilter entities, present another "
        "enumeration order and reclaim or reserve slots during gameplay. A mismatch in an isolated scanner "
        "does not establish a visible discrepancy. The [receipts](comparison.json) retain each original "
        "slot, source address, ROM offset, stage, checkpoint, step, family and selector. "
        "All stage and selector labels are hexadecimal. Event numbers and coordinates are decimal.", "",
        "## Two splitters at the vertical boundaries", "",
        "| Stage / point | Event | Source | X, Y | Y relative to camera | Present in |",
        "| --- | ---: | --- | ---: | ---: | --- |",
    ]
    for key, row in rows.items():
        for event in row["setDifferences"]:
            lines.append(f"| {key} | {event['event']} | `{event['address']}` | {event['x']}, {event['y']} "
                         f"| {event['relativeY']} | {event['side']} |")
    lines += [
        "", "The [splitter controller](../native-code/x1/x1-camera-lock.md) at $83:FD7B acts when a previously "
        "observed side changes. The following controlled probes isolate the selected event in its real slot.",
        "",
        "- **01/2** starts with the camera at (7168,512), fixed by both checkpoint limits. The first eight "
        "strips never reach ID 17 at Y=496. A separate forced move to Y=511 outside that limit admits event "
        "62 into $1D28. Starting at player X=7296 leaves palette group 4 unchanged. X=7199 requests group 3 "
        "through $80:B4FD and X=7200 requests 4 again. This measures the effect of an admission, with no "
        "claim that the normal route allows the forced camera movement.",
        "- **04/1** starts at (4144,256). Step eight admits ID 18 into $1D38. A subsequent one-pixel "
        "downward scan covers the row again, but the occupancy byte prevents duplication. The initial "
        "player Y=256 sets side 2. After Y=522, equality at 523 requests object group 5 through $80:B087. "
        "Going back to 522 requests 2. The camera move fits the [checkpoint limits]"
        "(../native-checkpoints/README.md). The player positions are controlled inputs.", "",
        "## Comparing the same inputs", "",
        "1. On the USA 1.0 image, use $80:DB70 to clear the event workspace and $80:DB87 to rebuild "
        "the 257 offsets and five-byte WRAM rows. Validate each pointer, Y coordinate and empty occupancy "
        "against the [source stream](../native-placements/x1.md). Each start has empty pools, $1F20=0 "
        "and no retained claims. No controller runs during the eight scans.",
        "2. [$80:E60D](../native-code/x1/x1-checkpoint-loader.md) applies the checkpoint camera. "
        "$80:99BA sets current Y to target minus 256 and previous Y to target minus 288. Each call at "
        "$80:99D7 adds 32 before [$80:DC4C](../native-code/x1/x1-event-dispatch.md) scans. "
        "The first lower strip starts at target plus 16 and the last ends at target plus 272 exclusive. "
        "Each strip checks ten ascending columns starting at floor((X−32)/32). Out-of-range columns are "
        "rejected. All 80 requests use M16/X16 at $80:DCF1. The caller returns in M8/X8, DBR $86, D zero.",
        "3. A fresh scanner uses ten 288-pixel bands from Y−32 through Y+255. Requests follow column order, "
        "then candidate order. In the second trial the same scanner calls `Reset(X, Y−288)` followed by "
        "eight `Step` calls at Y−224, Y−192, …, Y. This preserves the native strip order. The comparison "
        "uses the camera coordinates from the physical records. The package omits 00/2, 00/3 and 05/2.",
        "", "## Different initial sequences", "",
        "| Stage / point | CPU events | Fresh scanner events | Different pools |",
        "| --- | --- | --- | --- |",
    ]
    for key, row in rows.items():
        if row["initialResult"] != "same":
            lines.append(f"| {key} | {text(r['event'] for r in row['rows'])} | {text(row['fresh'])} "
                         f"| {text(row['samePoolDifferences'])} |")
    lines += [
        "", "The [managed recording](managed.json) stores one array per checkpoint. Its first element is "
        "the fresh scanner result and the remaining eight are incremental results. "
        "Pool 0 is the large object pool, 1 the small effects, 2 the logical controllers and 3 the regular enemies.",
        "", "## Reproduce", "",
        "Run `python -B tools/parity/native_camera_preload.py` with the [pinned X1 image]"
        "(../native-code/README.md). Add `--compare-managed` for a fresh .NET 9 run and `--write` with "
        "that flag to replace the reports. Only the scanner and its serialization attribute are compiled "
        "in a temporary project. The project receives integer coordinates and event indices through standard input. "
        "The existing [scanner tests](../../../XSharp.Tests/NativeEventActivationTests.cs) exercise the "
        "fresh viewport boundary. Compare the real startup call site and spawner inventory before changing it.",
    ]
    return "\n".join(lines) + "\n"


def documents(image, *, managed=False, destination=DEST):
    inputs, probes = native(image)
    if managed:
        rows = compare_managed(inputs)
        sources = hashes()
    else:
        rows = read_managed(destination)
        sources = json.loads((destination / "comparison.json").read_text(encoding="utf-8"))["sources"]
        _check(sources.keys() == hashes().keys(), "Recording uses different scanner inputs")
    data = dict(romSha1=asm.REVISIONS["X1"], sources=sources, checkpoints=compare(image, probes, rows),
                crossings=dict(columns=["coordinate", "side", "selector", "requests"],
                               palette=crossing(image, 1), objects=crossing(image, 4)))
    return {"README.md": render(data), "comparison.json": json.dumps(data, indent=2) + "\n",
            "managed.json": json.dumps(rows, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("A new recording requires --compare-managed")
    asm.verify(documents(asm.load_game("X1"), managed=args.compare_managed), DEST, args.write)
    print("X1 checkpoint camera admission checked.")


if __name__ == "__main__":
    main()
