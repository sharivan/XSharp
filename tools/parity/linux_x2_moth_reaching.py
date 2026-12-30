"""P04. Capture or check two private BSNESv115+ replays of the approach to the Moth capsule."""
import argparse
import csv
from collections import Counter
import json
from pathlib import Path

import linux_x2_moth_entry as moth
import linux_x2_moth_full as full
from linux_movie_audit import require

live = moth.live
CASE = "RC"
END = 967
NAME = "Moth Stage (reaching the capsule).bk2"
RECEIPT = live.DEST / "p04-moth-replays.json"
SCREENS = (0, 629, 636, 637, 646, 647, END)
FIRST, LAST = 630, 647
SITES = full.SITES + (0x7E26B8, 0x7E26C5, 0x00E6C5, 0x08C9DF)

# Expand the interior of the actor work, idle loop and return only around
# the disputed pointer fetch. All basic callbacks keep running throughout.
EXTRA = (
    0x008100, 0x008103, 0x00810E, 0x008118, 0x008119, 0x00811A, 0x00815F, 0x0096B0,
    0x009902, 0x009905, 0x00B3AE, 0x00B3C3, 0x00B3DA, 0x00B3E8, 0x00B7EA, 0x00B815,
    0x00CEA2, 0x00CEB0, 0x00CF26, 0x00CF90, 0x00CF9C, 0x00CFA7, 0x00CFA9, 0x00CFAB,
    0x00CFB0, 0x00CFB3, 0x00CFB5, 0x00CFB7, 0x00CFB8, 0x00CFBB, 0x00D00A, 0x00D01C,
    0x00D064, 0x00D066, 0x00D06E, 0x00D073, 0x00D074, 0x00D077, 0x00D07A, 0x00D0A6,
    0x00D0B6, 0x00D0B7, 0x00D0BA, 0x00D0BD, 0x00D10C, 0x00D10D, 0x00D116, 0x00D118,
    0x00D119, 0x00D169, 0x00D16C, 0x00D16E, 0x00D170, 0x00D179, 0x00D1C9, 0x00D1CB,
    0x00D1D0, 0x00D1D3, 0x00D1D5, 0x00D1D7, 0x00D1D8, 0x00D1DB, 0x00D221, 0x00D268,
    0x00D306, 0x00D371, 0x00D3C0, 0x00D3E8, 0x00D411, 0x00D42D, 0x00D430, 0x00D438,
    0x00D439, 0x00D43F, 0x00D452, 0x00D45B, 0x00D45E, 0x00D45F, 0x00D466, 0x00D467,
    0x00D481, 0x00D482, 0x00D487, 0x00D489, 0x00D48A, 0x00D48F, 0x00D491, 0x00D4CF,
    0x00D4E2, 0x00D4E4, 0x00D4E7, 0x00D4EC, 0x00D4EE, 0x00D4F1, 0x00D4F3, 0x00D4F4,
    0x00D4F5, 0x00D4F8, 0x00D4FC, 0x00D533, 0x00D539, 0x00D53D, 0x00D547, 0x00D55D,
    0x00D563, 0x00D5A5, 0x00D5FC, 0x00D5FF, 0x00D606, 0x00D609, 0x00D610, 0x00D611,
    0x00D640, 0x00D64A, 0x00D668, 0x00D693, 0x00D6E5, 0x00D815, 0x00D81B, 0x00D822,
    0x00D833, 0x00D87E, 0x00D88C, 0x00DDE9, 0x00DDF5, 0x00DE09, 0x00DE12, 0x00DE65,
    0x00DE67, 0x00DEB2, 0x00DEC8, 0x00DECC, 0x00DEEE, 0x00DF34, 0x00DF6F, 0x00E0B9,
    0x00E54A, 0x00E59C, 0x00E5E1, 0x01830C, 0x01830E, 0x018318, 0x01F22F, 0x02E511,
    0x02EB1C, 0x02EB26, 0x02EB57, 0x02EB5A, 0x02EB96, 0x02EBAC, 0x02EBAF, 0x02EBCB,
    0x02EBD0, 0x08944B, 0x08949C, 0x0895E1, 0x08BBD4, 0x08BED8, 0x08BFBB, 0x08C01F,
    0x08C314, 0x08C52D, 0x08C67D, 0x08C681, 0x08C688, 0x08C6D2, 0x08C6D8, 0x08C6D9,
    0x08C931, 0x08C9BB, 0x08C9EA, 0x08CB5A, 0x08CB66, 0x08CB6F, 0x08CB9C, 0x08CC53,
    0x08CC5E, 0x08CC79, 0x08CC82, 0x08CD75, 0x08CDF6, 0x08CE4E, 0x08CEA8, 0x08D15A,
    0x08D167, 0x08D176, 0x08D19B, 0x08D246, 0x08D671, 0x08D672, 0x08D714, 0x08D76B,
    0x08D865, 0x08D870, 0x08D878, 0x08D87E, 0x08D886, 0x08D889, 0x08D88E, 0x08D890,
    0x08D89E, 0x08D8A9, 0x08D8B0, 0x08D8BD, 0x08D8C6, 0x08D8D3, 0x08D8E5, 0x08D8ED,
    0x08D8EF, 0x08D8F3, 0x08D8F5, 0x08D8FF, 0x08D902, 0x08D904, 0x08D90E, 0x08D937,
    0x08D95A, 0x08D95C, 0x2997BC, 0x29B3C6, 0x29B416, 0x29B41B, 0x29B41D, 0x7E26A4,
)
live.MOVIES[CASE] = "X2", NAME, ((1, END),)
live.SITES[CASE] = SITES + EXTRA


def script(folder, mode):
    require(mode in live.MODES and len(set(SITES+EXTRA)) == len(SITES)+len(EXTRA),
            "Invalid capture mode or duplicate callback")
    text = moth.script(folder, CASE, mode, screens=SCREENS)
    additional = ",".join("["+str(pc)+"]=true" for pc in EXTRA)
    for old, new in (
        ("local ids={}", "local extra={"+additional+"}\nlocal ids={}"),
        ("if not wanted(i) then return end",
         f"if not wanted(i) or (extra[site] and (i<{FIRST} or i>{LAST})) then return end"),
    ):
        require(text.count(old) == 1, "Review the common Lua script")
        text = text.replace(old, new)
    return live.audit.through_last_input(text)


def collect(base, mode, emulator, movies, image, firmware, timeout):
    movie = movies / NAME
    require(live.digest(movie).upper() == live.reference(CASE)["movie_sha256"].upper() and
            live.audit.inspect(movie, image, firmware) == ("X2", END), "Different game, firmware or movie")
    folder = (base / mode).resolve()
    require(not any((p/".git").exists() for p in (folder, *folder.parents)), "Keep captures outside Git")
    require(not folder.exists(), "Use a new capture directory")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    live.audit.capture(folder, emulator, movie, image, firmware, "X2", mode, timeout,
                       script_text=script(folder, mode), x11_shm=False)
    print(mode, live.audit.playback_checks(folder, mode, "X2"))


# Callback PC is the instruction following the strobe. Only request
# metadata is retained. No transfer payload is accessed here.
WRITERS = {**moth.DMA, 0x7E21F5: "wide", 0x7E22BF: "pair"}
SETTINGS = {"oam": (0, 4), "full": (0, 0x22), "partial": (0, 0x22), "wide": (9, 0x18),
            "tiles": (1, 0x18), "general": (1, 0x18), "pair": (1, 0x18)}


def writes(folder, end=END):
    with (folder/"ports.csv").open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == moth.WRITTEN, "Unexpected Moth port header")
        rows = []
        for r in reader:
            require(None not in r and all(r.values()), "Incomplete write record")
            rows.append({k: int(v) for k, v in r.items()})
    require(rows and rows[0]["frame"] == rows[0]["bus"] == 0 and rows[-1]["frame"] == end and
            all(1 <= b["frame"] <= end and a["frame"] <= b["frame"] and
                a["cycles"] < b["cycles"] and 0 <= b["value"] < 256 and b["bus"]
                for a, b in zip(rows, rows[1:])), "Truncated or reordered port stream")
    return rows


def requests(rows, end=END):
    regs = {}
    result = {i: [] for i in range(1, end+1)}
    for row in rows:
        bus = row["bus"] & 0xFFFF
        if 0x4300 <= bus <= 0x4306:
            regs[bus-0x4300] = row["value"]
        if bus != 0x420B:
            continue
        require(row["value"] == 1 and row["pc"] in WRITERS and len(regs) == 7,
                "Unexpected channel, writer or incomplete setup")
        kind = WRITERS[row["pc"]]
        size = regs[5] + 256*regs[6]
        require(size > 0 and (regs[0], regs[1]) == SETTINGS[kind], "Unexpected transfer setup")
        result[row["frame"]].append((kind, size, row["cycles"]))
        regs[5] = regs[6] = 0
    return result


def transfers(folder, end=END):
    return requests(writes(folder, end), end)


def measure(events, ports):
    counts, lengths, blocked = Counter(), Counter(), []
    extra = set(EXTRA)
    require(all(e["pc"] not in extra or FIRST <= e["frame"] <= LAST for e in events),
            "Detailed hook outside the selected interval")
    groups = moth.grouping(events, END)
    commands = requests(ports)
    for i, rows in groups.items():
        vector, rti = (live.single(rows, i, pc) for pc in (moth.VECTOR, moth.RTI))
        require(vector["cycles"] < rti["cycles"], "RTI preceded entry")
        if vector["post"]:
            require(not commands[i], "Blocked NMI issued a transfer")
            blocked.append(i)
        else:
            require(commands[i] and commands[i][0][:2] == ("oam", 544), "Unexpected sprite transfer")
        for kind, size, when in commands[i]:
            require(vector["cycles"] < when < rti["cycles"], "Strobe outside NMI")
            counts[kind] += 1
            lengths[kind] += size
    fetch = live.single(groups[636], 636, 0x08C9DF)
    resume = live.single(groups[637], 637, moth.VECTOR)
    return dict(callbacks=len(events), sites=len(set(e["pc"] for e in events)),
                detailed=sum(e["pc"] in extra for e in events), blocked=blocked, ports=len(ports)-1,
                fetch=[fetch[k] for k in ("cycles", "v", "h", "d", "p")],
                vector=[resume[k] for k in ("cycles", "v", "h", "stacked", "status")],
                transfers={k: [counts[k], lengths[k]] for k in sorted(counts)})


def paired(folder, previous):
    folders = [folder/mode for mode in live.MODES]
    for path, mode in zip(folders, live.MODES, strict=True):
        require((path/"read.lua").read_text(encoding="utf-8") == script(path.resolve(), mode),
                "Changed mode, callbacks, pause gate or final input")
    prior = previous/Path(NAME).stem/"scene-memory.bin"
    events, proof = live.paired(CASE, *folders, prior, checkpoints=SCREENS)
    a, b = [writes(f) for f in folders]
    require(a == b, "Port callbacks differ between playback modes")
    return dict(proof=proof, measurements=measure(events, a))



def render(data):
    """Check the two independent receipts before formatting public counters."""
    p, m = data["proof"], data["measurements"]
    cpu = json.loads(RECEIPT.with_name("p04-moth-reaching.json").read_bytes())
    require(p["samples"] == END+1 == cpu["lowBytes"]//8192 and p["images"] == len(SCREENS) and
            p["domains"] == ["WRAM", "VRAM", "CGRAM", "OAM", "APURAM"], "Incomplete paired observations")
    require(p["callbacks"] == m["callbacks"] == 288844 and (m["sites"], m["detailed"], m["ports"]) ==
            (267, 147028, 25555), "Review the hook set or missing I/O")
    require(m["fetch"] == [2740310848, 20, 270, 0x0D18, 4] and
            m["vector"] == [2740589496, 225, 27, 0x8100, 54] and
            cpu["orderControl"][0][-2:] == [m["vector"][3], 108] and
            cpu["orderControl"][1][-2:] == [0x8103, 132], "Different pointer fetch or interrupt")
    require(m["transfers"] == cpu["transfers"] and m["blocked"] == [i for i in cpu["holds"] if i != 115]
            and len(m["blocked"]) == cpu["kinds"]["blocked"], "CPU and live transfer gate disagree")
    require(p["warnings"] == [{"waterboxHashMismatch": 1, "x11BadMatch": 2}]*2,
            "Review fresh diagnostics before updating the receipt")
    transfers = m["transfers"]
    table = "\n".join(f"| ${pc >> 16:02X}:{pc & 65535:04X} | {kind} | {transfers[kind][0]:,} | "
                      f"{transfers[kind][1]:,} |" for pc, kind in sorted(WRITERS.items()))
    counts, sizes = map(sum, zip(*transfers.values()))
    return f"""# P04 · Paired BSNES observations on the route to the Moth capsule

On display 637 the original interrupts **$00:8100**. Reordering
the two internal cycles of a word fetch on the preceding display
predicts $00:8103 instead. See the [CPU calculation](p04-moth-reaching.md)
for how the two orders affect the HDMA halt, command polls and
next instruction. The two playbacks agree on the observed order.

## Evidence

Both runs start from the embedded state of the same X2 USA
recording. BizHawk 2.11, Lua 5.4, BSNESv115+, CX4 firmware, sound
off, speed 100%, clock throttle enabled, no frame skip. Separate
portable directories and Xvfb servers isolate the sessions.
One run stays unpaused between observations. The other pauses
after every advance. The final observation admits the automatic
end-of-movie pause only at input {END}.

- {p['samples']:,} samples per run, including the loaded state.
  Every 8 KiB low-WRAM digest agrees with the independent series.
- The {p['images']} checkpoints at {', '.join(map(str, SCREENS))}
  agree on WRAM, VRAM, CGRAM, OAM, APURAM, PNG digests and decoded
  RGBA. These checks cover only the selected screens.
- All {m['callbacks']:,} execution callbacks per mode agree on
  {m['sites']} distinct sites. Of these, {m['detailed']:,} observations
  come from extra hooks enabled only on inputs {FIRST}–{LAST}.
  The {m['ports']:,} monitored writes exclude a synchronization row.
- Each run logged one Waterbox hash warning and two X11 BadMatch
  diagnostics. The [receipt](p04-moth-replays.json) records the
  emulator and module digests. The warnings remain visible even
  though both runs reached the final sample and the data agree.

## Engine checks

At input 105 and again at 284, the interrupt sees an outstanding
post. At 105 the delayed sprite command is already finishing. At
284 an actor still has work and the camera moves three pixels.
At 115 the player also misses a visit, yet three DMA requests
proceed. Test the NMI and player decisions independently.

On 636 the hook for $08:C9DF (file $0449DF) fires at absolute
clock {m['fetch'][0]:,}, V20 H270, D=$0D18 and P=$04. On 637
the vector at $7E:2000 fires at {m['vector'][0]:,}, V225 H27.
Its stacked status is $36. The low word of the stacked PC is
$8100. The competing order predicts vector delay 132 instead of
108 clocks. The two runs observe the shorter delay.

The following PCs are the return addresses reported on the
$420B write callback. Compare the transfer mode, channel, length
and timestamp. Count the 39 blocked interrupts separately.

| PC after strobe | Kind | Requests | Bytes |
|---|---|---:|---:|
{table}
| Total | | {counts:,} | {sizes:,} |

## Reproduce without storing captures in Git

Run from `tools/parity`. Use a private location outside any
checkout and the same local movie directory, game and firmware.

```sh
for mode in normal paused-a
do
  python linux_x2_moth_reaching.py capture --base "$XSHARP_TEST_X2_REACH_PAIR" \\
    --mode "$mode" --emulator "$EMUHAWK" --movies "$MOVIES" \\
    --image "$XSHARP_TEST_ROM_X2" --firmware "$CX4"
done
python linux_x2_moth_reaching.py check --base "$XSHARP_TEST_X2_REACH_PAIR" \\
  --scenes "$XSHARP_TEST_SCENE_DIR"
python -m unittest test_linux_x2_moth_reaching test_x2_moth_reaching
```

The `check` command prints the aggregate JSON. The `report`
command verifies the public files, or rewrites this page with
`--write`. The [callback comparator](../../../tools/parity/native_x2_moth_reaching_sites.py)
uses a fresh CPU run from the archive to check each register
set, beam coordinate, clock, stacked PC, flags, pad and DMA
request in order. It never reads a saved prediction as input.
This is original-game evidence. A continuous managed replay
and a Windows rendering comparison remain open.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    actions = parser.add_subparsers(dest="action", required=True)
    new = actions.add_parser("capture", help="Run one private playback under Xvfb")
    for name in ("base", "emulator", "movies", "image", "firmware"):
        new.add_argument("--"+name, type=Path, required=True)
    new.add_argument("--mode", choices=live.MODES, required=True)
    new.add_argument("--timeout", type=int, default=4200)
    check = actions.add_parser("check", help="Compare both modes and the independent low-WRAM series")
    check.add_argument("--base", type=Path, required=True)
    check.add_argument("--scenes", type=Path, required=True)
    report = actions.add_parser("report", help="Check the aggregate counters and the generated report")
    report.add_argument("--write", action="store_true")
    args = vars(parser.parse_args())
    action = args.pop("action")
    if action == "report":
        page = render(json.loads(RECEIPT.read_bytes()))
        path = RECEIPT.with_suffix(".md")
        if args["write"]:
            path.write_text(page, encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8") == page, "Stale capsule approach report")
    elif action == "capture":
        collect(**args)
    else:
        print(json.dumps(paired(args["base"], args["scenes"]), indent=2))


if __name__ == "__main__":
    main()
