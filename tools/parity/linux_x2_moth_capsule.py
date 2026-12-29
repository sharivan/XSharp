"""P04. Compare the stage and Giga Crush windows in the independent capsule recording."""
import argparse
from collections import Counter
import json
from pathlib import Path

import linux_x2_moth_entry as entry
import linux_x2_moth_reaching as reach
import native_x2_moth_capsule as capsule
from linux_movie_audit import require

live = entry.live
CASE = "MCG"
NAME = "Moth Stage (capsule).bk2"
END = capsule.LAST
SCREENS = (0, 81, 82, 544, 545, 603, 604, 735, 737, *range(822, 835), 847, 848, 849, 939, 940, 1125, 1126, END)
SITES = (*entry.SITES, *sorted(capsule.SITES))
live.MOVIES[CASE] = "X2", NAME, ((1, END),)
live.SITES[CASE] = SITES


def script(folder, mode):
    require(mode in live.MODES and len(set(SITES)) == len(SITES), "Invalid mode or repeated site")
    ports = entry.TRANSFERS.replace("0x080000,0x030000", "0x080000,0x030000,0x010000,0x020000,0x7E0000")
    ports = ports.replace("0x09CE,0x09CC", "0x0902,0x09CE,0x09CC")
    require("0x0902" in ports and "0x7E0000" in ports, "Missing HDMA table write")
    return live.audit.through_last_input(entry.script(folder, CASE, mode, screens=SCREENS, changes=ports))


def collect(base, mode, emulator, movies, image, firmware, timeout):
    movie = movies / NAME
    ref = live.reference(CASE)
    require(ref["inputs"] == END and live.digest(movie).upper() == ref["movie_sha256"].upper() and
            live.audit.inspect(movie, image, firmware) == ("X2", END), "Unexpected firmware, game or capsule recording")
    folder = (base / mode).resolve()
    require(not any((p/".git").exists() for p in (folder, *folder.parents)) and not folder.exists(),
            "Select a new private folder outside Git")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    live.audit.capture(folder, emulator, movie, image, firmware, "X2", mode, timeout,
                       script_text=script(folder, mode), x11_shm=False)
    print(mode, live.audit.playback_checks(folder, mode, "X2"))


def transfers(folder):
    return reach.transfers(folder, END)


RECEIPT = live.DEST / "p04-moth-capsule-replays.json"


def boundary(groups, ports):
    phase = entry.vblank_phase(1, ports[0]["cycles"])
    require(phase.origin == 2892112572 and ports[0]["pc"] == 0x8103, "Wrong capsule origin")
    # The first writer is MVN into bank 00. The game then increments the
    # low-WRAM mirror in bank 06. The callbacks report PC after the opcode.
    changes = [r for r in ports if r["frame"] == 848 and (r["bus"] & 65535) == 0x0902]
    writes = [[r[k] for k in ("bus", "pc", "value", "cycles", "v", "h")] for r in changes]
    require(writes == [[0x000902, 0x7E2329, 112, 3194812642, 233, 38],
                       [0x060902, 0x08A5D4, 113, 3194832196, 247, 154]], "Recheck both $0902 mirrors")
    op = live.single(groups[848], 848, 0x08A5D1)
    vec = live.single(groups[849], 849, entry.VECTOR)
    fetch = [op[k] for k in ("cycles", "v", "h", "d", "x", "p")]
    require(fetch == [3194832112, 247, 133, 0x09D8, 0x31, 0x37] and changes[1]["p"] == 0x35 and
            op["cycles"] + 52 + 40 - 8 == changes[1]["cycles"], "INC and refresh window changed")
    timing = [vec[k] for k in ("cycles", "v", "h", "stacked", "status")]
    delay = vec["cycles"] - phase.at(849).origin
    require(delay == 122 and timing == [3195159062, 225, 30, 0x8103, 0x36], "Wrong next vector")
    return dict(writes=writes, fetch=fetch, vector=timing, delay=delay)


def measure(events, ports):
    groups = entry.grouping(events, END)
    commands = reach.requests(ports, END)
    counts, lengths, blocked = Counter(), Counter(), []
    for i, rows in groups.items():
        vector, rti = (live.single(rows, i, pc) for pc in (entry.VECTOR, entry.RTI))
        require(vector["cycles"] < rti["cycles"], "RTI preceded entry")
        if vector["post"]:
            require(not commands[i], f"Transfer during blocked NMI {i}")
            blocked.append(i)
        else:
            require(commands[i] and commands[i][0][:2] == ("oam", 544), f"Missing sprite transfer at {i}")
        for kind, size, when in commands[i]:
            require(vector["cycles"] < when < rti["cycles"], "Strobe outside NMI")
            counts[kind] += 1
            lengths[kind] += size
    by_pc = Counter(e["pc"] for e in events)
    return dict(callbacks=len(events), sites=len(by_pc), extra=sum(by_pc[pc] for pc in capsule.SITES),
                blocked=blocked, ports=len(ports)-1, boundary=boundary(groups, ports),
                transfers={k: [counts[k], lengths[k]] for k in sorted(counts)})


def paired(folder, previous):
    folders = [folder/mode for mode in live.MODES]
    for path, mode in zip(folders, live.MODES, strict=True):
        require((path/"read.lua").read_text(encoding="utf-8") == script(path.resolve(), mode),
                "Changed mode, callbacks, pause gate or final input")
    prior = previous/Path(NAME).stem/"scene-memory.bin"
    events, proof = live.paired(CASE, *folders, prior, checkpoints=SCREENS)
    a, b = [reach.writes(f, END) for f in folders]
    require(a == b, "Port or low-WRAM writes differ between playback modes")
    return dict(proof=proof, measurements=measure(events, a))


def verify(data):
    proof, observed = data["proof"], data["measurements"]
    require(proof["samples"] == END + 1 and proof["images"] == len(SCREENS) and
            proof["domains"] == ["WRAM", "VRAM", "CGRAM", "OAM", "APURAM"], "Incomplete paired replay")
    require(proof["callbacks"] == observed["callbacks"] == 113269 and observed["sites"] == 60 and
            observed["extra"] == 72627 and observed["ports"] == 34006, "Incomplete callback coverage")
    require(len(proof["warnings"]) == 2 and
            all(set(w) == {"waterboxHashMismatch", "x11BadMatch"} and
                all(type(n) is int and n >= 0 for n in w.values()) for w in proof["warnings"]),
            "Missing per-mode diagnostics")
    require(all(len(proof[key]) == 64 and int(proof[key], 16) > 0 for key in ("emulator", "module")),
            "Incomplete build identifiers")
    require(observed["blocked"] == [737, 739, 824, 826, 828, 830, 832, 1269, 1274, 1277,
                                    1280, 1284, 1290, 1294, 1303, 1307, 1318], "Changed NMI gates")
    require(observed["transfers"] == {"oam": [1451, 789344], "full": [342, 175104], "partial": [148, 14208],
                                     "general": [537, 237056], "tiles": [500, 25632]}, "Changed transfer totals")
    edge = observed["boundary"]
    require(edge["fetch"] == [3194832112, 247, 133, 2520, 49, 55] and edge["delay"] == 122 and
            edge["vector"] == [3195159062, 225, 30, 33027, 54] and
            edge["writes"] == [[2306, 8266537, 112, 3194812642, 233, 38],
                               [395522, 566740, 113, 3194832196, 247, 154]], "Changed HDMA handoff")


def render(data):
    verify(data)
    proof, m = data["proof"], data["measurements"]
    modes = "\n".join(f"| {mode} | {w['waterboxHashMismatch']} | {w['x11BadMatch']} |"
                      for mode, w in zip(live.MODES, proof["warnings"], strict=True))
    totals = sorted(m["transfers"].items())
    summary = "\n".join(f"| {kind} | {n:,} | {size:,} |" for kind, (n, size) in totals)
    callbacks = m["callbacks"]
    interrupts = ", ".join(map(str, m["blocked"]))
    return f"""# P04 · X2 Moth capsule in two Linux playbacks

Both independent runs of the X2 USA capsule recording reproduced
the [CPU prediction](p04-moth-capsule.md) at the last HDMA table
change. Input 848 writes two different lengths through mirrors of
one WRAM byte. Use the value at initialization. The low-WRAM
sample at 848 alone cannot distinguish the two schedules.

| Observation | Absolute clock | V, H | Detail |
|---|---:|---|---|
| Copy write to $00:0902 | 3,194,812,642 | 233, 38 | 112, reported PC $7E:2329 |
| Fetch $08:A5D1 | 3,194,832,112 | 247, 133 | D=$09D8, X=$31, P=$37 |
| Final write to $06:0902 | 3,194,832,196 | 247, 154 | 113, reported PC $08:A5D4, P=$35 |
| Next vector at $7E:2000 | 3,195,159,062 | 225, 30 | delay +122, stacked $8103 and P=$36 |

The INC spends 52 clocks and crosses 40 clocks of refresh.
The write callback precedes completion by eight clocks.
Using the first length would predict +108 and $8100 on 849.

## Checks per mode

- {proof["samples"]:,} low-WRAM samples, including the loaded state.
  All 8 KiB digests match the independent series.
- {proof["images"]} checkpoints compare {", ".join(proof["domains"])},
  PNG digests and decoded RGBA. The checkpoint inputs are
  {", ".join(map(str, SCREENS))}.
- {callbacks:,} execution callbacks on {m["sites"]} distinct PCs.
  {callbacks-m["extra"]:,} come from the common hooks and
  {m["extra"]:,} from stage, capsule, player and return sites.
  Both modes agree on the {m["ports"]:,} monitored writes.
- The {len(m["blocked"])} outstanding posts block all transfers at
  {interrupts}. The remaining interrupts start with a 544-byte
  OAM transfer. All strobes occur between entry and RTI.

| Transfer | Requests | Bytes |
|---|---:|---:|
{summary}
| Total | {sum(n for _, (n, _) in totals):,} | {sum(b for _, (_, b) in totals):,} |

The runs used BizHawk 2.11, BSNESv115+, CX4, Lua 5.4 and
separate portable directories under Xvfb with sound off,
100% speed and frame skipping disabled. The [receipt](p04-moth-capsule-replays.json)
keeps the emulator and core digests.

| Mode | Waterbox hash warnings | X11 BadMatch diagnostics |
|---|---:|---:|
{modes}

## Repeat outside Git

In `tools/parity` use a new private directory, the local emulator
and the original inputs. Run the commands below only in the
private environment.

```sh
for mode in normal paused-a
do
  python linux_x2_moth_capsule.py capture --base "$XSHARP_TEST_X2_CAPSULE_PAIR" \
    --mode "$mode" --emulator "$EMUHAWK" --movies "$MOVIES" \
    --image "$XSHARP_TEST_ROM_X2" --firmware "$CX4"
done
python linux_x2_moth_capsule.py check --base "$XSHARP_TEST_X2_CAPSULE_PAIR" \
  --scenes "$XSHARP_TEST_SCENE_DIR"
python -m unittest test_linux_x2_moth_capsule test_x2_moth_capsule
```

`check` prints the paired aggregate. The CPU test independently
replays all inputs and compares the callbacks and transfer timing.
`report` checks the published receipt or regenerates this page
with `--write`. Remaining screens, a continuous managed run and
the Windows renderer remain open.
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
            require(path.read_text(encoding="utf-8") == page, "Stale capsule replay report")
    elif action == "capture":
        collect(**args)
    else:
        print(json.dumps(paired(args["base"], args["scenes"]), indent=2))


if __name__ == "__main__":
    main()
