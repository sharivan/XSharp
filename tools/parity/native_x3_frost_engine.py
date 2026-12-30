"""P02. Test XSharp's list-to-next-task clock against independent X3 USA callbacks."""
import argparse
from base64 import b64encode
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path

from linux_movie_audit import require
from managed_clock_control import run_control
from native_x3_catfish_scenes import FROST, load_scene, word
import native_x3_frost_interrupts as decisions
from native_x3_frost_post import FrostPost, POLL

cat, live, CASE = decisions.cat, decisions.live, decisions.CASE
DEST = live.DEST / "p02-frost-engine"
LIST, RETURN = 0x038DAE, 0x038DF0
PAGE = 0x7E26D8
MODES = ("warm", "reads", "cold")
FIELDS = {"logic": 0x9CC, "passes": 0x9CB, **{f"a{i}": 0xA0+i for i in range(1, 6)}}


def by_display(rows, pc):
    hits = [r for r in rows if r["pc"] == pc]
    result = {r["frame"]: r for r in hits}
    require(len(hits) == len(result), f"Repeated callback ${pc:06X}")
    return result


def submissions(rows):
    """Follow one command at a time, even when a held vector splits a list across displays."""
    result, active = {}, None
    for r in rows:
        pc = r["pc"]
        if pc == LIST:
            require(active is None, "Nested sprite commands")
            active, counts = r["frame"], Counter()
        if pc in (PAGE, POLL, RETURN, 0x038FDF, 0x038FA7):
            require(active is not None, "Unexpected command callback")
            counts[pc] += 1
        if pc == RETURN:
            require(active not in result and counts[PAGE] and counts[POLL]
                    and counts[0x038FDF] == counts[0x038FA7] > 0, "Truncated command observation")
            result[active] = (counts[PAGE], counts[POLL], counts[0x038FDF])
            active = None
    require(active is None, "Missing sprite return")
    return result


def windows(rows):
    vectors, heads = (by_display(rows, pc) for pc in (cat.VECTOR, cat.MAIN))
    lists = by_display(rows, LIST)
    counts = submissions(rows)
    require(heads.keys() == lists.keys() == counts.keys(), "Unexpected list entries")
    eligible, censored = {}, []
    for i, entry in lists.items():
        require(i in vectors and not vectors[i]["post"] and vectors[i]["cycles"] < heads[i]["cycles"]
                < entry["cycles"], "List does not follow an admitted task")
        if i+1 not in vectors:
            censored.append(i)
            continue
        first = vectors[i+1]
        j = i+1+bool(first["post"])
        require(j in vectors and not vectors[j]["post"] and j in heads, "Missing the next accepted task")
        eligible[i] = (entry, first, vectors[j], heads[j], counts[i])
    return vectors, eligible, censored


def beam(anchor, event):
    require(anchor.matches(event), "Invalid beam at control boundary")
    h, odd = anchor.clock(event)
    # Phase labels each interval by its field at V225. The CPU clock toggles at V0.
    return h, event["v"], odd if event["v"] >= 225 else not odd


def lengths(probe):
    cursor, sizes = 0, []
    end = probe.word(0xA6)
    require(end < 0x800, "Tile request reached the native guard")
    while cursor < end:
        length = probe.byte(0x7EF003+cursor)
        require(length > 0, "Empty tile entry")
        sizes.append(length)
        cursor += length+4
    require(cursor == end, "Payload does not fit the tile list")
    return bytes(sizes)


def seed(image, scene, vectors, entry):
    i = entry["frame"]
    pc = vectors[i]["stacked"]
    if pc == 0x8131:
        # The preceding observation is before STZ. Recreate its scheduler continuation.
        p = FrostPost(image, scene.sample(i-2))
        p.normal(scene.pad(i-1), vectors[i-1]["stacked"])
        p.run(POLL, stop=(0x817F,))
        scene.check(p, i-1)
        p.run(0x817F, stop=(pc,))
    else:
        p = FrostPost(image, scene.sample(i-1))
    p.resume(scene.pad(i), pc)
    p.run(cat.MAIN, stop=(LIST,), limit=65000)
    require(p.s == entry["sp"] == 0x135 and p.word(0xA6) == entry["a6"]
            and all(p.byte(a) == entry[k] for k, a in FIELDS.items()), f"List state differs at {i}")
    return p.low(), lengths(p)


def records(image, scene, vectors, cases, anchor):
    for i, (entry, first, accepted, end, measured) in cases.items():
        low, sizes = seed(image, scene, vectors, entry)
        h, v, odd = beam(anchor, entry)
        base = dict(I=i, Cycles=entry["cycles"], H=h, V=v, Odd=odd, Low=b64encode(low).decode("ascii"),
                    Sizes=b64encode(sizes).decode("ascii"), Admit=scene.pad(i+1),
                    Discard=scene.pad(i+1), Ready=True)
        for mode in MODES:
            yield json.dumps(dict(base, Mode=mode, Cache=mode != "cold",
                                  Reads=measured[:2] if mode == "reads" else None))


def requests(vector, before):
    """Read the previous observed descriptors only in the comparison, never when building clock inputs."""

    require(not vector["post"] and not vector["a3"] and not vector["a5"]
            and vector["a4"] % 8 == 0, "Expected a normal NMI without fills or inline records")
    work = Counter(oam=544)
    if vector["a1"]:
        work.update(palette=512)
    elif vector["a2"]:
        work.update(palette=96)
    cursor = vector["a4"]
    digest = sha256(before[0x500:0x500+cursor]).hexdigest().upper() if cursor else "-"
    require(digest == vector["descriptors"].upper(), "Unexpected live descriptors")
    for k in range(0, cursor, 8):
        size = word(before, 0x503+k)
        require(size, "Zero general payload")
        work[f"general{k}"] = size
    sizes = [] if vector["lengths"] == "-" else list(map(int, vector["lengths"].split("/")))
    require(all(0 < size < 256 for size in sizes) and vector["a6"] == sum(sizes)+4*len(sizes),
            "Incorrect tile cursor")
    for n, size in enumerate(sizes):
        work[f"tiles{n}"] = size
    return len(work), sum(work.values())


def matches(interrupt, vector):
    # Native interrupt entry and the long jump precede the execution hook.
    return (interrupt["ResumePc"] == vector["stacked"], interrupt["StackPointer"] == vector["sp"]+4,
            interrupt["AcceptedAt"]+94 == vector["cycles"])


def compare(control, first, accepted, end, counts, observed_dma, anchor):
    task = control["Task"]
    ack, normal = task["Acknowledgement"]["Interrupt"], task["NormalInterrupt"]
    address, stack, arrival = matches(ack or normal, first)
    command = control["cmd"]
    work = task["NormalHandler"]
    pad = work["First"]
    checks = dict(firstPc=address, stack=stack, vector=arrival, nextTask=control["MasterCycles"] == end["cycles"],
                  taken=all(matches(normal, accepted)), post=bool(task["DiscardedPost"]) == bool(first["post"]),
                  beam=(control["HorizontalMasterCycles"], control["Scanline"], control["OddField"]) == beam(anchor, end),
                  task=task["StackPointer"] == end["sp"] and task["TaskCounter"] == end["passes"],
                  pad=(pad["Current"], pad["Previous"], pad["Pressed"]) == (end["held"], end["old"], end["edge"]),
                  dma=(work["DmaTransfers"], work["PayloadBytes"]) == observed_dma,
                  records=control["Count"] == counts[2])
    if control["Mode"] == "reads":
        require(command is None, "Expected explicit poll counts")
    else:
        checks["reads"] = (command["PageReads"], command["CommandReads"]) == counts[:2]
    checks["three"] = address and arrival and checks["nextTask"]
    return checks


def results(output, scene, cases, anchor):
    records = iter(output)
    scores = {mode: Counter() for mode in MODES}
    totals, examples = Counter(), {}
    for i, (_, first, accepted, end, measured) in cases.items():
        dma = requests(accepted, scene.sample(accepted["frame"]-1))
        controls = {}
        for name in MODES:
            raw = next(records, None)
            require(raw is not None, "Missing clock result")
            control = json.loads(raw)
            require((control["I"], control["Mode"]) == (i, name) and "error" not in control,
                    f"Unexpected clock result at {i} in {name}")
            controls[name] = control
            checks = compare(control, first, accepted, end, measured, dma, anchor)
            scores[name].update(checks)
            if name != "cold":
                require(all(checks.values()), f"{name} at {i} failed {', '.join(k for k, v in checks.items() if not v)}")
        warm, reads, cold = (controls[m] for m in MODES)
        require(all(warm[k] == reads[k] for k in ("Task", "MasterCycles", "InterruptedRecord", "Count")),
                "Direct counts change return behavior")
        totals.update(pageReads=measured[0], commandReads=measured[1], submissions=measured[2],
                      transfers=dma[0], payloadBytes=dma[1], held=int(bool(first["post"])),
                      saved=int(first["stacked"] == 0x8131), interruptedRecords=int(warm["InterruptedRecord"] is not None))
        if i in (733, 787, 827, 828):
            task = cold["Task"]
            vector = task["Acknowledgement"]["Interrupt"] or task["NormalInterrupt"]
            examples[str(i)] = dict(pc=first["stacked"], coldPc=vector["ResumePc"],
                                    coldDelay=cold["MasterCycles"]-end["cycles"], held=bool(first["post"]),
                                    index=warm["InterruptedRecord"], reads=list(measured[:2]),
                                    submissions=measured[2], transfers=dma[0], payloadBytes=dma[1])
    require(next(records, None) is None, "Extra clock results")
    return dict(totals=dict(totals), matches={m: dict(t) for m, t in scores.items()}, examples=examples)


PROGRAM = r"""using XSharp.Engine.Parity;
using System.Text.Json;
using System.Security.Cryptography;

byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
if (Convert.ToHexString(SHA1.HashData(rom)) != "B226F7EC59283B05C1E276E2F433893F45027CAC")
    throw new InvalidDataException("X3 USA");
string? raw;
while ((raw = Console.ReadLine()) is not null)
{
    var r = JsonSerializer.Deserialize<Seed>(raw)!;
    var clock = new SnesNtscCpuClock(r.Cycles, r.H, r.V, r.Odd);
    X3Cx4Program? program = r.Reads is null ? new X3Cx4Program(rom, r.Cache, r.Cache) : null;
    var waits = r.Reads is null ? default : new X3Cx4BusyReads(0, r.Reads[0] - 1, r.Reads[1] - 1);
    var result = X3TaskReturnClock.ResumeFromSpriteLists(clock, r.Low, r.Sizes,
        new X3PadSample(r.Admit), new X3PadSample(r.Discard), waits, r.Ready, program);
    var cmd = result.Command;
    Console.WriteLine(JsonSerializer.Serialize(new { r.I, r.Mode,
        result.InterruptedRecord, result.Records.Count, cmd, result.Task,
        clock.MasterCycles, clock.HorizontalMasterCycles, clock.Scanline, clock.OddField }));
}
record Seed(int I, string Mode, long Cycles, int H, int V, bool Odd, byte[] Low, byte[] Sizes,
    ushort Admit, ushort Discard, bool Cache, bool? Ready, int[]? Reads);
"""

def evidence(base, reference, assemblies):
    normal, stepped = (base/m for m in live.MODES)
    scene = load_scene(reference, FROST)
    image = (normal/"source.sfc").read_bytes()
    rows, proof = live.paired(CASE, normal, stepped, reference/FROST/"scene-memory.bin")
    data = cat.analyze(CASE, rows, proof, scene.memory, image)
    original = json.loads(decisions.DEST.with_suffix(".json").read_bytes())
    decisions.verify(original, image)
    require(original["frost"] == data, "The replay differs from the verified boundary controls")
    anchor = cat.calibration(rows[:4])
    vectors, cases, cut = windows(rows)
    require(all(word(scene.sample(i), 0xA8) == scene.pad(i) for i in vectors),
            "The raw movie and sampled pad disagree")
    # Give both paths only input i+1. It is unchanged across every held vector in this sample.
    require(all(scene.pad(i+1) == scene.pad(t[2]["frame"]) for i, t in cases.items()),
            "This recording requires separate discarded and admitted controller inputs")
    output = run_control(assemblies, PROGRAM, records(image, scene, vectors, cases, anchor))
    return dict(schema=1, rom=original["rom"], movie=data["movie"], memory=data["memory"],
                windows=len(live.MOVIES[CASE][2]), pads=len(vectors), cases=len(cases), censored=cut,
                **results(output, scene, cases, anchor))


def verify(data):
    prior = json.loads(decisions.DEST.with_suffix(".json").read_bytes())
    observed = {r["display"]-1: r for r in decisions.verify(prior)}
    require(set(data) == {"schema", "rom", "movie", "memory", "windows", "pads",
                          "cases", "censored", "matches", "totals", "examples"}, "Unexpected receipt fields")
    require(data["schema"] == 1 and data["rom"] == prior["rom"]
            and all(data[k] == prior["frost"][k] for k in ("movie", "memory")), "Wrong replay")
    cuts = [b for a, b in live.MOVIES[CASE][2]]
    n = data["cases"]
    require(data["windows"] == len(cuts) == 5 and data["censored"] == cuts and data["pads"] == 196
            and n+len(cuts)+21 == data["pads"], "Incomplete windows")
    require(data["totals"] == dict(pageReads=1540, commandReads=21038, submissions=2816, transfers=505,
                                   payloadBytes=180096, held=21, saved=1, interruptedRecords=10),
            "Incorrect list, poll or upload totals")
    cold = dict(firstPc=130, stack=163, vector=11, nextTask=13, taken=2, post=167, beam=13,
                task=170, pad=170, dma=170, records=170, reads=0, three=1)
    warm = dict.fromkeys(cold, n)
    direct = {k: v for k, v in warm.items() if k != "reads"}
    require(data["matches"] == dict(warm=warm, reads=direct, cold=cold), "Unexpected engine comparison")
    cases = data["examples"]
    require(set(cases) == {"733", "787", "827", "828"}, "Missing boundary controls")
    for i, values in ((733, (0x038DF0, 38, None, 6, 135, 14, 8, 1920)),
                      (787, (0x038FDF, -2, 0, 7, 152, 24, 4, 768)),
                      (827, (0x038DF0, 357184, None, 7, 101, 14, 9, 2144)),
                      (828, (0x8106, 8, None, 5, 118, 14, 4, 1792))):
        pc, delay, index, page, command, count, transfers, payload = values
        seen = observed.get(i, {"pc": 0x8106, "post": 0})
        require(cases[str(i)] == dict(pc=seen["pc"], coldPc=pc, coldDelay=delay, held=bool(seen["post"]),
                                      index=index, reads=[page, command], submissions=count,
                                      transfers=transfers, payloadBytes=payload), f"Changed example {i}")


def render(data):
    verify(data)
    matches = data["matches"]
    keys = ("firstPc", "stack", "vector", "post", "taken", "nextTask", "three", "task", "pad", "dma", "records", "reads")
    labels = ("First stacked PC", "First stack pointer", "First vector clock", "Whether a post was discarded",
              "Accepted vector PC, stack and time", "Next task clock", "First PC and both clocks",
              "Next task counter and stack", "Current, previous and pressed pad",
              "Transfer count and payload size", "Submission count", "Both CX4 read counts")
    scores = []
    for k, label in zip(keys, labels, strict=True):
        fields = [str(matches[m].get(k, "supplied")) for m in MODES]
        scores.append(f"| {label} | " + " | ".join(fields) + " |")
    examples = []
    for i, e in data["examples"].items():
        def address(pc):
            return f"`${pc >> 16:02X}:{pc & 65535:04X}`"
        page, command = e["reads"]
        examples.append(f"| {i} | {address(e['pc'])} | {page}, {command} | {e['submissions']} | "
                        f"{e['transfers']}, {e['payloadBytes']:,} | {address(e['coldPc'])} | {e['coldDelay']:+,} |")
    return f"""# P02 · X3 Frost Shield from sprite lists to the next task

For the first disputed transition, start at `$03:8DAE` (file
`$018DAE`) in task 733. With the observed beam position and both
CX4 pages resident, the XSharp clock predicts the held post at 734.
The first return PC is `$03:8DF0` (file `$018DF0`). To isolate an early
return in the larger replay, compare the arrival at the lists, the
requests that are already pending there and the page state on entry.
The [clock leading into the lists](p02-frost-clock.md) and the
[interrupted slots](p02-frost-list-interrupts.md) give earlier and
later checkpoints.

## What was compared

For this [receipt](p02-frost-engine.json) I used the clock code from
XSharp `999a448e642383ac27becbd99b747a622864db12` under .NET 9. The
control runs `X3TaskReturnClock.ResumeFromSpriteLists` in a temporary
test assembly. All three runs use the same native starting conditions.
Only the CX4 treatment changes.

| Matches among {data['cases']} tasks | Both pages resident | Supplied poll counts | Both pages absent |
| --- | ---: | ---: | ---: |
{chr(10).join(scores)}

The resident and direct controls agree on the entire returned task,
interrupted record index and next clock for every case. The 1,540 page
reads and 21,038 command reads include the final successful test in
each loop. Subtract one per loop for the busy count. The direct control
uses these counts as inputs, so its agreement on the resulting task
does not independently check the CX4 timing. The absent-page control
starts cold **on every call**. Its list sizes still agree, yet it gets
all three primary checks right only once.

## Timing controls

The cold delta is the predicted next-task clock minus the observed
clock, in SNES master clocks. Transfers and bytes refer to the next
admitted NMI. The first vector can interrupt the task before that NMI.

| Task | First stacked PC | Page, command reads | Submissions | Transfers, bytes | Cold PC | Cold delta |
| ---: | --- | ---: | ---: | ---: | --- | ---: |
{chr(10).join(examples)}

- At 787 the vector interrupts record zero. Ten cases interrupt a
  live submission. A count alone cannot identify that record.
- Task 827 reaches the clear at `$00:812E`. Its vector stacks
  `$00:8131` with a clear post and admits task 828 immediately. To
  reconstruct the latter, begin at observation 826, execute task
  827 through the saved context at `$00:817F`, compare all 8,192
  bytes and then continue through the clear. Starting directly from
  observation 827 with an idle scheduler would discard that context.
- Across 170 controls the accepted handlers consume 505 transfers
  and 180,096 payload bytes. For each one, check the general
  descriptors against the preceding independent WRAM block and its
  live hash. Count the OAM transfer, the selected palette request,
  general lengths and tile payloads. Exclude four header bytes per
  tile record. These windows have no fill or inline requests.

## Inputs, observations and limits

The two BSNESv115+ modes agree on 4,363 low-WRAM samples, 196 image
pairs and 31,377 CPU callbacks. Among the 196 vectors, 21 hold an
existing post. Each of the 175 admitted tasks reaches the lists.
The last task of each of five windows has no next vector in the
recording interval. Those five are excluded from both numerator
and denominator. The other 170 submit 2,816 sprite records.

A separate 65C816 run reads the previous low-WRAM block and the
recorded controller, executes the handler and continues from
`$00:9987` to the list entry. It checks the stack, upload cursors and
task counters there. The managed clock gets the resulting low WRAM,
tile lengths, measured beam and CPU clock. Its two input arguments
both receive the next movie input. This works here because the input
is unchanged over every held post. All 196 raw inputs independently
match the sampled controller. Future task states are comparison data.

The vector callback at `$7E:2000` comes 94 master clocks after
acceptance, including hardware entry and the long jump. Its stack
pointer is four bytes below the interrupted S. Field parity changes
at V0. The measured clock at entry, a ready port and the initial
cache state are explicit assumptions. This diagnostic does not
establish continuous phase from power-on, actual page residency,
whole-scene rendering or managed gameplay parity.

## Reproduction

Run `python3 -B tools/parity/native_x3_frost_engine.py` for the
public consistency check. For an independent comparison, set
`XSHARP_TEST_ROM_X3` to the headerless USA image and provide all
three paths with the same command.

- `--private DIR` points to the two private runs described in
  [the interrupt check](p02-frost-list-interrupts.md). Both modes
  are revalidated.
- `--reference-dir ROOT` contains the independent `Frost Shield`
  directory with `scene-memory.bin` and `source.bk2`.
- `--assembly-dir BUILD` points at a trusted compatible .NET 9
  build containing `XSharpShared.dll` and `XSharp.dll`. The temporary
  project uses the test assembly name to access internal helpers.
  It needs an installed .NET 9 SDK, no package sources and a
  temporary directory outside Git.

Add `--write` only with a full comparison to refresh the Markdown
and aggregate JSON. No movie, state, WRAM block, image, assembly or
per-frame trace belongs in the repository.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for flag in ("private", "reference-dir", "assembly-dir"):
        parser.add_argument("--"+flag, type=Path)
    parser.add_argument("--write", action="store_true")
    opts = parser.parse_args()
    path = DEST.with_suffix(".json")
    locations = (opts.private, opts.reference_dir, opts.assembly_dir)
    if any(locations) or opts.write:
        require(all(locations), "Supply the private pair, independent references and existing build")
        base = opts.private.resolve(strict=True)
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Keep the replay outside Git")
        data = evidence(base, opts.reference_dir, opts.assembly_dir)
    else:
        data = json.loads(path.read_bytes())
    doc = render(data)
    for target, text in ((path, json.dumps(data, indent=2)+"\n"), (DEST.with_suffix(".md"), doc)):
        if opts.write:
            target.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(target.read_text(encoding="utf-8") == text, f"Stale {target.name}")
    print("Verified 170 list entries in three clock controls with five excluded boundaries.")


if __name__ == "__main__":
    main()
