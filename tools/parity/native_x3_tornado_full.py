"""P04. Predict both charged-drill spans and all scheduler polls in X3 USA Tornado Fang."""
import argparse
from collections import Counter
import json
from pathlib import Path

from linux_movie_audit import require
from native_x2_moth_gameplay import elapsed
import native_x3_catfish_cpu as cpu

DEST = cpu.live.DEST / "p04-tornado-full"
SITES = (0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042, 0x8108, 0x8159, 0x9987, 0x9C54, 0xDD59, 0x038DAE,
         0x038DEC, 0x7E26C8, 0x7E26F4, 0x038DF0, 0x998C, 0x817F, 0x812E, 0x8131)


def timing(phase, at):
    """Return time from the completed STZ at $812E to the next V225 H0, less refresh."""
    require(at[0x8131]-at[0x812E] == 32, "Post store width or cost changed")
    left = cpu.fp.FIELD - 4*phase.odd - at[0x8131]
    # The task scan takes 184 clocks from $8131 back to $8103.
    pc, delay = cpu.clk.wait(184-left)
    return left, (pc, delay+94)


def describe(low, start, steps):
    data = cpu.describe(low, start, steps, "TF")
    totals = Counter()
    windows, margins, spans = [], [], []
    word = cpu.scenes.word
    previous = low
    for step in steps:
        d = step.display
        t, row = d.phase.display, d.low
        require(not (step.posted or step.acceptance or d.hdma or d.stops) and
                [r[0] for r in d.rows] == list(SITES), f"Changed task path at {t}")
        require(word(row, 0x02FD) == d.vector and row[0xD22] == 0x37 and not row[0xD26] & 128,
                f"Different idle return or deck submission at {t}")
        require(not row[0x90] and not row[0x9CE] and
                all((row[n]-previous[n]) & 255 == 1 for n in (0x9CB, 0x9CC)),
                f"Final descriptor or task counters changed at {t}")
        previous = row
        (cost, pages, commands), = d.tasks
        totals.update(device=cost, pageReads=pages, commandReads=commands, dmaClocks=d.dma)
        at = {r[0]: elapsed(d.phase, r[1]) for r in d.rows}
        left, predicted = timing(d.phase, at)
        require(predicted == d.following, f"Task tail changed at {t}")
        charged = bool(row[0x10D8] and row[0x10E2] == 0x17)
        if charged:
            if not spans or spans[-1][1]+1 != t:
                spans.append([t, t])
            spans[-1][1] = t
        margins.append((left, t))
        windows.append([t, cpu.carry.point(d.vector), sum(d.sizes), at[0x9C54], at[0xDD59]-at[0x9C54],
                        cost, pages, commands, left, word(row, 0x09DA), row[0x09EF] & 127, row[0x09EB]])
    left, closest = min(margins)
    selected = {closest, *range(868, 876)}
    for a, b in spans:
        selected.update((a-1, a, b, b+1))
    data.update(totals=dict(totals), spans=spans, minimum=[closest, left],
                windows=[row for row in windows if row[0] in selected])
    return data


def evidence(pair, root):
    source = root/cpu.scenes.TORNADO/"source.bk2"
    prediction = cpu.replay(cpu.fp.asm.load_game("X3"), source, "TF")
    count = cpu.compare(*prediction, pair, root, "TF")
    data = describe(*prediction)
    require(count == 3*data["transfers"]+2*data["inputs"], "Wrong port callback count")
    return data


def verify(data):
    require((data["schema"], data["case"], data["game"], data["route"], data["inputs"]) ==
            (1, "P04", "X3 USA", "TF", 2035), "Wrong movie")
    require(data["initial"] == ["008105", "008104", 2] and data["first"] == ["008106", 116] and
            data["origin"] == 5638112916 and data["next"] == ["008103", 128], "Changed initial or final poll")
    require(data["vectors"] == {"008103": 899, "008106": 1136} and data["pending"] == 0 and
            data["loader"] == {"00B1FC": [], "00B730": [], "00B816": []} and
            not data["meter"] and not data["workers"], "Different post policy")
    require(data["callbacks"] == 36630 and data["sites"] == {cpu.carry.point(pc): 2035 for pc in SITES}
            and data["lowBytes"] == 2036*cpu.scenes.SIZE and data["images"] == len(cpu.capture.screens("TF")) == 23,
            "Incomplete CPU, memory or image comparison")
    require(data["transfers"] == 4987 and data["payload"] == 1931520 and
            data["strobeSites"] == {"7E2076": 2035, "7E2096": 512, "7E20B9": 122,
                                    "7E2270": 1620, "7E249A": 698} and
            data["totals"] == dict(device=10508127, pageReads=19855, commandReads=156770, dmaClocks=15579468),
            "Changed DMA or CX4 command stream")
    require(data["spans"] == [[784, 1202], [1820, 1884]] and data["minimum"] == [1417, 11884],
            "Unexpected charged spans or smallest margin")
    base = cpu.boot.moth.vblank_phase(1, data["origin"])
    windows = data["windows"]
    require([r[0] for r in windows] == [783, 784, *range(868, 876), 1202, 1203, 1417, 1819, 1820, 1884, 1885],
            "Missing control input")
    previous = None
    for i, pc, size, player, gap, cost, pages, commands, left, action, cell, ticks in windows:
        phase = base.at(i)
        limit = cpu.fp.FIELD - 4*phase.odd
        require(pc in data["vectors"] and left >= 11884 and 0 < size <= data["payload"] and
                0 < player < player+gap < limit-left and min(cost, pages, commands) > 0, "Invalid timing")
        if previous and previous[0]+1 == i:
            require(cpu.carry.point(previous[1]) == pc, f"Different next poll at {i}")
        previous = (i, cpu.clk.wait(184-left)[0])
    require(windows[3] == [869, "008103", 1056, 120390, 1134, 3579, 4, 50, 190658, 16, 41, 3] and
            windows[12] == [1417, "008106", 1056, 265250, 2282, 13407, 7, 186, 11884, 276, 56, 2],
            "Changed request or longest pass")
    require([w[-3:] for w in windows[2:10]] == [[530, 41, 4], [16, 41, 3], [528, 47, 3], [528, 47, 2],
                                               [528, 47, 1], [528, 48, 255], [1040, 48, 255], [1040, 48, 254]],
            "Different wall response")


def table(data):
    lines = ["| Input | RTI to | DMA bytes | Player | Gap | Device | Page | Command | Left | Action | Cell | Timer |",
             "|---:|---|---:|---:|---:|---:|---:|---:|---:|---|---|---|"]
    for i, pc, size, player, gap, cost, pages, commands, left, action, cell, ticks in data["windows"]:
        lines.append(f"| {i} | ${pc[2:]} | {size:,} | {player:,} | {gap:,} | {cost:,} | {pages} | "
                     f"{commands} | {left:,} | ${action:04X} | ${cell:02X} | ${ticks:02X} |")
    return "\n".join(lines)


def render(data):
    verify(data)
    return f"""# P04 · X3 USA · Tornado Fang interrupt timing

**All 2,035 inputs admit the player.** The shortest margin after
clearing the post is 11,884 CPU clocks on 1417, between the two
charged drills. The [previous task check](../native-x3-tornado-route/README.md)
used the interrupted PC from $02FD at each step. This prediction starts
with the suspended CPU and device state, the accepted ROM and the
P1 inputs. It computes the DMA, CX4 waits and interrupt positions
before opening either verification stream.

## Resume one operand, then predict the polls

At V225 H0 the saved PC is $00:8105. MAR $008104 and the saved slow
read show two clocks already consumed on the low address byte.
Finish six there, eight on the high byte and eight on $09CE.
The interrupt test at +14 sees the edge, stacks $8106 and reaches
$7E:2000 at +116 after the 94-clock entry. At the first vector
A=$0100, X=$FF, Y=0, P=$36, D=0, DBR=$06 and S=$02FB. The old Z
survives RTI. Take the first branch back to load the newly posted
byte. The [scheduler](../native-code/x3/x3-boot-scheduler.md)
reaches $8108 at +16,410 excluding refresh.

```asm
; Bank $00, file $000103. Byte A and byte indexes, D=0.
8103  LDA $09CE     ; 32 clocks, set N and Z
8106  BEQ $8103     ; 22 when empty, 16 on the way into a pass
8108  INC $09CB     ; count the dispatch
; ... task, player, sprite submission and CX4 service ...
812E  STZ $09CE     ; X=$60, clear the post in 32 clocks
8131  LDA $30,X     ; $90 is zero throughout this route
8133  CMP #$01      ; clear C and Z
8135  BEQ $813C     ; skip fresh task
8137  BCS $814B     ; skip saved stack
8139  JMP $80FB     ; restore scheduler stack before the next poll
```

From $8131 to $8103 allow 184 clocks. Each empty loop then takes
54 clocks. The last-cycle tests occur 24 and 48 clocks into the
loop. Take the first test at or after H6. All 899 returns to $8103
and 1,136 returns to $8106 agree with the stack and trace.
No last-slot worker runs here. A held player pass would already
contradict the counters and the $00:9C54 entry count.

## Where a timing error shows up

Player is the start of $00:9C54 (file $001C54) relative to V225 H0.
Gap ends at $00:DD59 (file $005D59). Left counts from $8131 to the
next V225 H0. All three exclude refresh. Device counts CX4 clocks.
Page and Command count status reads, including the successful read.
The final columns are the resulting $09DA word, low seven bits of
$09EF and $09EB byte.

{table(data)}

* **Wall request.** $10D8 holds selector $17 over 784–1202 and
  1820–1884. At 869 the player reaches $0010 with three ticks left
  in cell $29. The [wall impulse](../native-x3-wall-posts/README.md)
  uses $2F for three visits, then $30. The return PC changes at 870
  without losing a player update. Preserve these controls when
  changing charged shots or wall input.
* **Smallest margin.** On 1417 the store finishes at +335,004
  (+345,124 with refresh). The display has 346,888 usable clocks.
  After the final descriptor there are 11,700 clocks until H0.
  The next return is $8103 with vector entry +112. An extra 16
  CPU clocks keeps that PC and shifts entry to +128. An extra 18
  changes it to $8106 with entry at +108. Neither perturbation
  holds the player. A changed return address alone is insufficient
  evidence for dropping a task.

## Reproduce and interpret

[Aggregate checks](p04-tornado-full.json) cover {data["callbacks"]:,}
CPU callbacks with registers and beam position, {data["transfers"]:,}
DMA starts carrying {data["payload"]:,} bytes in {data["totals"]["dmaClocks"]:,}
clocks, 4,070 disabled HDMA writes, and {data["lowBytes"]:,} low-WRAM
byte comparisons including the origin. Each pass issues one CX4 command.
The {data["totals"]["pageReads"]:,} page reads and {data["totals"]["commandReads"]:,}
command reads include completion. Both muted BizHawk 2.11 BSNESv115+
runs agree at {data["images"]} image checkpoints. Each logged one Waterbox
hash warning and two X11 BadMatch warnings. The independent earlier
low-memory capture also matches. See the [retained deck](../native-x3-gravity-deck/README.md)
for a separate managed discrepancy. Rendering, unobserved memory and
whole-scene parity with XSharp remain open.

Follow the [Heart Tank prerequisites](p04-catfish-heart.md#evidence-and-reproduction)
with the private Tornado Fang folder. Keep all inputs and emulator
outputs outside Git.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key TF --mode "$mode" \\
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$TORNADO_MOVIE" \\
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_tornado_full.py --write \\
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_tornado_full.py
```

With no arguments the generator verifies both public files offline.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pair", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.pair or args.reference_dir or args.write:
        require(args.pair and args.reference_dir, "Expected both private roots")
        data = evidence(args.pair, args.reference_dir)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified P04 Tornado Fang from the saved operand through input 2035.")


if __name__ == "__main__":
    main()
