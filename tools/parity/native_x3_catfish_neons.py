"""P04. X3 USA Catfish Neons from the first opcode fetch to the last input."""
import argparse
import json
from pathlib import Path

from linux_movie_audit import require
from native_probe import Probe
import native_x3_catfish_cpu as cpu

DEST = cpu.live.DEST / "p04-catfish-neons"
STOPS = {
    0xB7D8: (0, 0x2BE, 0x7F),
    0xB7DB: (40, 0x2BC, 0x7F),
    0x8187: (136, 0x2BA, 6),
    0x8189: (158, 0x2BA, 6),
    0x818C: (190, 0x2BA, 6),
}
POSTS = (0, 1, 0x7F, 0x80, 0xFF)


def poll(image, stop, old, new):
    """Synthetic prepared decoder, one change of $09CE. Execute both sides in the original ROM."""
    require(stop in STOPS and 0 <= old <= 255 and 0 <= new <= 255, "Invalid poll fixture")
    p = Probe(image, db=0x7F, s=0x2BE, m=8, ix=16, a=0x543, x=0x432, y=0x9234, p=0x25)
    p.trace = cpu.fp.Trace(p)
    p.put(0xA0, 0x60)
    p.put(0x90, 3)
    p.put(0x9CE, old)
    p.run(0xB7D8, stop=(stop,), limit=12)
    require((p.trace.elapsed, p.s, p.db) == STOPS[stop] and (p.m, p.ix) == (8, 16),
            "Unexpected pre-interrupt state")
    if stop != 0xB7D8:
        require(p.byte(0x2BE) == 127, "Missing DBR backup")
    if stop == 0xB7DB:
        require(p.byte(0x2BD) == 6, "Incomplete PEA")
    p.put(0x9CE, new)
    p.run(stop, stop=(0x818E, 0x81A0), limit=22)
    saved = p.pc == 0x81A0
    require(p.db == 6 and p.word(0x2BB) == 0xB7DF and p.byte(0x2BD) == 0x25 and p.byte(0x2BE) == 127,
            "Missing decoder continuation")
    if saved:
        require((p.a, p.x, p.s, p.m, p.ix, p.word(0x90), p.word(0x94)) ==
                (0x2B5, 96, 0x2B5, 16, 8, 0x102, 0x2B5) and
                (p.word(0x2B7), p.word(0x2B9)) == (0x9234, 0x432) and p.byte(0x2B6) & 0xB1 == 0xA1,
                "Unexpected saved task")
    else:
        require((p.s, p.m, p.ix, p.x, p.y, p.word(0x90), p.word(0x94), p.p & 0x81) ==
                (0x2BA, 8, 16, 0x432, 0x9234, 3, 0, 1), "Rejected test wrote the descriptor")
    return saved, p.trace.elapsed


def controls(image):
    result = []
    for pc, (start, _, _) in STOPS.items():
        tested = 0
        counts = [0, 0]
        for old in POSTS:
            for new in POSTS:
                save, clocks = poll(image, pc, old, new)
                expected = bool((old if pc == 0x818C else new) & 128)
                require((save, clocks) == (expected, (476 if expected else 206)-start), "Stale branch changed")
                counts[save] += 1
                tested += 1
        result.append([cpu.carry.point(pc), start, tested, *counts])
    return result


def evidence(pair, root):
    result = cpu.evidence(pair, root, "NC")
    result["controls"] = controls(cpu.fp.asm.load_game("X3"))
    return result


def verify(data):
    require((data["schema"], data["case"], data["game"], data["route"], data["inputs"]) ==
            (1, "P04", "X3 USA", "NC", 701), "Wrong clip")
    require(data["initial"] == ["008104", "008103", 4] and data["first"] == ["008106", 122] and
            data["origin"] == 4512410016 and data["next"] == ["008106", 124], "Wrong suspended fetch")
    require(data["lowBytes"] == 702*cpu.scenes.SIZE and data["images"] == len(cpu.capture.screens("NC")) == 35
            and data["pending"] == 0 and data["vectors"].get("008103") == 285
            and data["vectors"].get("008106") == 401, "Different entry or coverage")
    sites = dict.fromkeys(("7E2000", "7E2027", "7E2034", "7E2042", "008108", "009987", "009C54", "00DD59",
                          "038DAE", "038DEC", "7E26C8", "7E26F4", "038DF0", "00998C", "00812E", "008131"), 701)
    sites.update({"008148": 6, "008159": 741, "00817F": 726, "008189": 1078, "00819E": 15, "0081A0": 15,
                  "00B1FC": 2, "00B730": 4, "00B816": 4})
    require(data["sites"] == sites and sum(sites.values()) == data["callbacks"] == 13807,
            "Changed callback totals")
    require(data["strobeSites"] == {"7E2076": 701, "7E2096": 207, "7E20B9": 145, "7E2270": 400, "7E249A": 912}
            and data["transfers"] == 2365 and data["payload"] == 690912, "Different DMA")
    require(data["loader"] == {"00B1FC": [433, 620], "00B730": [433, 447, 451, 620],
                               "00B816": [443, 449, 453, 621]} and not data["meter"], "Different loader or meter")
    cpu.verify_workers(data)
    edges = {w["display"]: w for w in data["workers"]}
    require([e["resumeToBit"] for e in edges.values()] ==
            [1618, 1386, 2340, 598, 2550, 118, 4164, 1108, 22, 2124, 1152, 1386, 1436, 364, 1238],
            "Different residual")
    require(edges[439]["interrupt"] == ["00B7D8", -8, 24, 32] and
            edges[442]["interrupt"] == ["00B762", -20, 18, 26] and
            edges[443]["sample"] == ["008187", -12, 10] and
            edges[443]["interrupt"] == ["008189", 10, 34, 42] and
            edges[436]["interrupt"] == ["00818E", -12, 24, 30], "Different acceptance")
    require(data["controls"] == [[cpu.carry.point(pc), start, 25, 15, 10] for pc, (start, _, _) in STOPS.items()],
            "Changed post controls")


def render(data):
    verify(data)
    return f"""# P04 · X3 USA · Catfish Neons

The CPU predicts **701 player admissions in 701 inputs** and 15
interruptions of staging work. Two adjacent returns differ by 2,102
clocks from RTI to the next negative BIT. The deciding flag is the
one sampled by the interrupted CPU. A fresh read at RTI would incorrectly
save the task immediately at 443.

## The boundaries to compare in XSharp

The state contains PC $008104, MAR $008103 and four clocks of the
opcode fetch already spent. Finish `LDA $09CE` in 28 clocks. NMI saves
$8106 and reaches $7E:2000 at H122. The [shorter Heart Tank route](p04-catfish-heart.md)
is in the high operand of the same instruction at its origin. An idle
return on either route may still have $A0=$60 after the last worker
retires. Four do here. The remaining 15 with that owner actually
interrupt the worker.

At the H0 boundary of 442 and 443 the interrupt will see an open
$09CE. Both visits stack S=$02B6 after entry, D=0 and DBR=$06.
They must not use the same saved PC. Both have byte A and word
indexes. All listed PCs are in bank $00 with file offset PC minus
$8000.

| Input | Operation | Last-cycle test | Resume and first negative poll |
|---:|---|---:|---|
| 436 | $818E RTS | +24 | $B765 restores P from the caller. The next poll is 2,340 clocks later. |
| 439 | $B7D8 PEA | +24 | $B7DB pulls DBR=$06, saves P and calls the poll. Allow 118 clocks. |
| 442 | $B762 JSR | +18 | $8187 runs SEP. The new post is visible to BIT in 22 clocks. |
| 443 | $8189 BIT | +34 | $818C uses the old N=0. The next negative BIT is 2,124 clocks away. |

```asm
; Every nonfinal copy in this path polls with M8/X16.
B7D8  PEA $7F06      ; push $7F then $06, 40 clocks total
B7DB  PLB            ; 28, leave $7F under the temporary bank
B7DC  PHP            ; 22, keep the caller's flags including C
B7DD  JSR $8187      ; 46, push $B7DF
8187  SEP #$20       ; 22, keep both 16-bit indexes
8189  BIT $09CE      ; 32, N takes bit 7 of memory
818C  BMI $818F      ; 16 if clear, use the existing flags
818E  RTS            ; return to the decoder if the old test was clear
```

On 439 PEA starts eight clocks before H0. It pushes the low byte
last. Sample before that write and take the vector at +126.
On 443 SEP starts at −12 and ends at +10. Its test at +4 misses
the +6 threshold. BIT begins at +10 and completes at +42. The
NMI posts $FF before the BMI executes, but RTI restores P=$26.
After the next negative test the [same five-byte save](p04-catfish-heart.md#pass-the-post-between-stacks)
takes 318 clocks to $81A0 and another 154 to $8108.

## Conditional controls

At each of $B7D8, $B7DB, $8187, $8189 and $818C the
[ROM test](../../../tools/parity/test_x3_catfish_neons.py) replaces
the pending byte in scratch WRAM. Both the prior and incoming value
range over $00, $01, $7F, $80 and $FF. This yields 125 cases.
Before BIT the new value controls the branch. At BMI only the old
value matters, including all 12 cases where the sign changes.
The 50 negative tests write $0102 to $90 and $02B5 to $94.
The other 75 reach RTS with status three and S=$02BA.
The test checks the stacked bank, return, status and full indexes.
It isolates the pending byte without running an interrupt.

The [worker](../native-code/x3/x3-resource-worker.md) enters at
$B730 on 433, 447, 451 and 620 and retires at $B816 on 443, 449,
453 and 621. Of 1,078 polls, 1,063 have a clear post. The
[previous checks](../native-x3-catfish-workers/README.md) provide
an independent register and stack comparison after prediction.
The two last columns below exclude the 52-clock RTI and refresh.
H0, test and entry positions use the same units as the Heart Tank
table. The origin of each input is V225 H0.

{cpu.table(data)}

## Repeat

Use the [Heart Tank procedure](p04-catfish-heart.md#evidence-and-reproduction)
with `--key NC` and the Neons movie in both modes. The pair directory
can contain both HC and NC. Run the following commands from XSharp.

```sh
python -B tools/parity/native_x3_catfish_neons.py --write \\
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_catfish_neons.py
```

The [summary](p04-catfish-neons.json) checks {data["callbacks"]:,} visits and
{data["transfers"]:,} DMA starts ({data["payload"]:,} bytes). All {data["lowBytes"]:,}
low-WRAM byte comparisons include the initial observation. Inputs,
the authorized revision and initial state suffice to compute this
before opening the observations. Muted BizHawk 2.11 BSNESv115+
runs agree at {data["images"]} image checkpoints. Both reported one
Waterbox hash warning and two X11 BadMatch warnings. The two native
image streams do not measure managed rendering. Free engine behavior
remains open. Keep all recordings, memory, states and images private.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pair", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.pair or args.reference_dir or args.write:
        require(args.pair and args.reference_dir, "Both private roots are needed")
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
    print("Verified P04 Neons through input 701 and 125 worker controls.")


if __name__ == "__main__":
    main()
