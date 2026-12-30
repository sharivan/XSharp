"""P02. Verify the 22 Frost Shield post decisions, register owners and controller delays."""
import argparse
import json
from pathlib import Path

import native_x3_catfish_interrupts as cat
from native_x3_poll_clock import DEST as CLOCK
from linux_movie_audit import require

live = cat.live
DEST = live.DEST / "p02-frost-list-interrupts"
CASE = "CF"


def verify(receipt, image=None):
    require(receipt["schema"] == 1 and receipt["rom"] == live.audit.REVISIONS["X3"],
            "Expected the headerless USA revision")
    data = receipt["frost"]
    cat.verify(CASE, data, image)
    clock = json.loads(CLOCK.with_suffix(".json").read_bytes())
    rows = data["decisions"]
    require(sum(r["post"] == 255 for r in rows) == 21 and
            sum("live" in r for r in rows) == 11 and sum(r.get("live", False) for r in rows) == 10 and
            sum(r["pc"] == 0x038DF0 for r in rows) == 8, "Unexpected coverage by return type")
    seen = []
    for row in rows:
        i, pc = row["display"], row["pc"]
        if str(i) in clock["vectors"]:
            require([row["cycles"], pc, row["post"]] == clock["vectors"][str(i)],
                    "Earlier clock observation changed")
            seen.append(i)
        if pc in cat.DIRECTORY:
            require((i, row["group"], row["old"]) in ((757, 9, 0xD98), (4337, 32, 0x18F8)),
                    "Different directory owner")
        if pc == cat.NEXT_INDEX:
            require(i == 778 and row["sp"] == 0x12F, "Different test between two submissions")
    require(seen == [734, 784, 788, 790, 828, 2911, 4012], "Incorrect overlap with the timed spans")
    return rows


def position(row):
    pc = row["pc"]
    if pc == 0x817F:
        return "Task already saved"
    if pc == 0x8131:
        return "Post already cleared"
    if pc == 0x038DF0:
        return "Command returned"
    if pc == cat.NEXT_INDEX:
        return "Test index 1 before $1358"
    if pc in cat.DIRECTORY:
        return f"Group {row['group']}, saved X ${row['old']:04X}"
    return f"Live slot ${row['x']:04X}"


def render(receipt):
    rows = verify(receipt)
    instructions, times = [], []
    for r in rows:
        pc, i = r["pc"], r["display"]
        a, x = cat.widths(r["status"])
        instructions.append(
            f"| {i} | ${r['offset']:06X} | ${pc >> 16:02X}:{pc & 65535:04X} | `{r['op']}` | "
            f"${r['status']:02X} | {a}/{x} | ${r['sp']:04X} | ${r['x']:04X} | {position(r)} |")
        if r["post"]:
            times.append(f"| {i} | {r['v']}/{r['h']} | {r['accepted']:,} | {r['retries']} | "
                         f"{r['cost']:,} | {r['rti']-r['cycles']:,} |")
    return f"""# P02 · Frost Shield list interruptions on X3 USA

The [earlier survey](../x23-movies/task-boundaries.csv) names the sample
before an interrupt. The following display identifies the interrupt here.
Of the 22 pending observations after player dispatch, **21 lose a new
task pass**. Eleven interrupt the sprite builder, eight return from the
masked command and two have already saved the task. One control at
display 828 has completed the acknowledgement.

## Decide the slot before decoding the return

1. At 778 the saved PC is `$03:8F19`. The comparison just tested index
   one against count four. Carry and zero are clear, negative is set.
   The branch falls through. X still contains the previous `$1318`
   and the next word at `$0802` is `$1358`. The old `$8F22` at
   `$0132` is outside the live task stack. Its former slot is already
   part of the interrupt frame. The value in the survey is the upcoming
   slot, which has yet to be loaded by `$03:8F1D`.
2. At 757 and 4337, `PHX` at `$03:8FA4` has saved the slot at `$0130`.
   The emitter's return at `$0132` is live. X currently indexes the
   directory at `$0D:8000` in units of three bytes. Group 9 gives
   `$001B`, group 32 gives `$0060`. Read the saved word before looking
   up an actor. The private check compares A with the applicable directory
   word. No pointed-to graphics are needed.
3. At 788 execution returns to `$03:8FDF` in the first queue with
   X = `$10D8`. That is a list interruption between the two spans in the
   [earlier clock study](p02-frost-clock.md). Its return to the emitter
   is 52 clocks after the RTI callback. A command-only calculation starts
   too late to select this instruction.

See the [six lists and fixed slots](../native-code/x3/x3-shared-00dd55.md)
and [other Catfish controls](p04-catfish-interrupts.md). The snapshot
precedes the interrupt callback. It may still lack the writes of the
instruction in flight. Use the observed PC and registers for that boundary.

## State at the native interrupt vector

S is sampled at `$7E:2000`. Add four to obtain the interrupted task S.
The widths are A and index bits derived from stacked P. DBR is `$06`
and direct page is zero. File positions are headerless LoROM offsets.
The instruction at the saved PC runs after RTI.

| Display | File | PC | Next instruction | P | Widths | S | X | Meaning |
| ---: | --- | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(instructions)}

At 2911 and 4012, the saved task has `$30=02` and `$31=01` but `$09CE`
is still FF. The stack at `$00:817F` has S = `$0138`. From the RTI
callback to `$00:812E` there are 1,372 elapsed clocks including a refresh.
At 828 the same STZ has already cleared the post. The first `$00:8131`
after RTI sees FF and the second sees zero after the newly admitted task.

## Controller and return timing

The measured acceptance phase is the usable CPU time from V225 H0 to
native interrupt acceptance. The vector callback is 94 usable clocks
later. The [controller loop](p02-frost-clock.md) predicts the RTI clock
in all 21 held cases. Handler cost includes entry and RTI and excludes
refresh. The last column measures elapsed time between the callbacks at
`$7E:2000` and `$7E:2042` and includes intervening refreshes.

| Display | Vector V/H | Acceptance | Busy retries | Handler | Vector to RTI |
| ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(times)}

## Reproduction and limits

Two muted Linux BizHawk 2.11 sessions on Xvfb used the BSNESv115+
recording and CX4. Normal and individually stepped playback agree on
4,363 consecutive 8 KiB samples, 31,377 callbacks, 196 image pairs and
the selected WRAM, VRAM, CGRAM, OAM and APURAM digests. All samples
agree with the independent scene capture. All seven common observations
agree with the earlier clock study. Both sessions reported one Waterbox
hash warning and two X11 BadMatch messages each. This comparison uses
measured acceptance times. Predicting the complete scene from controller
input and checking the Windows renderer remain separate tasks.

Run `python3 -B tools/parity/native_x3_frost_interrupts.py` to verify
the [public receipt](p02-frost-list-interrupts.json) and tables. For
private checks add `--private DIR --wram FILE` with `normal` and
`paused-a` runs under DIR and the independent `scene-memory.bin`.
For a fresh private DIR add `--capture --emulator EXE --movie BK2
--rom SFC --cx4 FIRMWARE`. Use `--write` with a verified pair to
regenerate the two public files.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("private", "wram", "emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--timeout", type=int, default=2400)
    args = parser.parse_args()
    source, doc = (DEST.with_suffix(s) for s in (".json", ".md"))
    if args.private is None:
        require(not (args.wram or args.capture or args.write), "Supply the private pair")
        data = json.loads(source.read_bytes())
    else:
        base = args.private.resolve()
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Use a private location")
        require(args.wram and args.wram.is_file(), "Supply the independent scene trace")
        if args.capture:
            require(all(p and p.is_file() for p in (args.emulator, args.movie, args.rom, args.cx4)),
                    "Missing private files")
            base.mkdir(mode=0o700, parents=True, exist_ok=False)
            for mode in live.MODES:
                live.collect(base/mode, CASE, mode, args.emulator, args.movie, args.rom, args.cx4, args.timeout)
        normal, stepped = (base/m for m in live.MODES)
        rows, proof = live.paired(CASE, normal, stepped, args.wram)
        image = (normal/"source.sfc").read_bytes()
        result = cat.analyze(CASE, rows, proof, args.wram.read_bytes(), image)
        data = dict(schema=1, rom=live.audit.REVISIONS["X3"], frost=result)
        verify(data, image)
    for path, text in ((source, json.dumps(data, indent=2)+"\n"), (doc, render(data))):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified 21 Frost holds, one acknowledged control and seven overlapping observations.")


if __name__ == "__main__":
    main()
