"""ENG-20261229-05. First player call, control mapping and selector costs on X2 USA."""
import argparse
from hashlib import sha1
import json
from pathlib import Path

import linux_x2_moth_full as full
from linux_movie_audit import require
import native_x2_moth_gameplay as game

DEST = game.DEST.parent/"p01-moth-switch"
BEGIN, END, SELECT, AFTER = 0xCEA4, 0xCEA8, 0x08946D, 0x089470
HOOKS = (BEGIN, *full.WEAPON, END)
CALLS = (0x08BF5E, 0x08BF70, 0x08BF8E, 0x08BF9D)
MASK = 0x30
SCENARIOS = ("mapped", "raw", "clear", "single", "both", "timer", "stock", "unavailable")


class Player(game.TraceGame):
    """Retain the call tree across probe clears only until the matching player return."""
    def __init__(self, p):
        self.records = []
        self.active = False
        super().__init__(p, None)

    def append(self, pc):
        p = self.p
        if pc == BEGIN:
            require(not self.active and not self.records, "Unexpected second player")
            self.active = True
        if self.active:
            self.records.append((pc, self.elapsed, len(p.calls), game.boot.state(p), p.byte(0xA4), p.byte(0xA0B)))
        if pc == END:
            require(self.active, "Orphaned player exit")
            self.active = False
        super().append(pc)


def unique(records, pc):
    index, = [i for i, item in enumerate(records) if item[0] == pc]
    return index


def interval(records, pc):
    """Include JSR/JSL, nested calls and RTS/RTL, stopping before the caller resumes."""
    i = unique(records, pc)
    start, depth = records[i][1:3]
    require(records[i+1][2] == depth+1, "Expected nested call")
    j = next(j for j in range(i+1, len(records)) if records[j][2] <= depth)
    require(records[j][2] == depth and records[j][0]-pc in (3, 4), "Unexpected caller")
    return [pc, records[i+1][0], start-records[0][1], records[j][1]-start, j-i]


def summary(seq):
    require(seq[0][0] == BEGIN and seq[-1][0] == END and seq[0][2] == seq[-1][2], "Partial call")
    outer = interval(seq, SELECT)
    inner = [interval(seq, site) for site in CALLS if any(r[0] == site for r in seq)]
    queue = [seq[unique(seq, pc)][4] for pc in (BEGIN, SELECT, AFTER, END)]
    return dict(clocks=seq[-1][1]-seq[0][1], opcodes=len(seq)-1, selector=outer, calls=inner,
                cursor=queue, weapon=seq[-1][5], checks=sum(r[0] == 0x08BF2B for r in seq))


def first_difference(a, b, field):
    for i, (left, right) in enumerate(zip(a, b)):
        if left[field] != right[field]:
            return [i, left[0], right[0]]
    raise ValueError("No difference in the common prefix")


def simulate(image, seed, variant=None):
    low, phase, pc, offset, pads = seed
    require(phase.display == 189 and len(pads) >= 2, "Lost first player")
    p = game.Game(image, low)
    p.trace = trace = Player(p)
    inputs = pads[:2]
    if variant is not None:
        require(variant in SCENARIOS, "Unexpected perturbation")
        inputs = inputs[:1]
        if variant in ("clear", "single", "both"):
            inputs = [dict(clear=inputs[0] & ~32, single=inputs[0] & ~256, both=inputs[0] | MASK)[variant]]
        else:
            addr, value = dict(mapped=(0xA0E, 32), raw=(0xA8, 0), timer=(0xA83, 1),
                               stock=(0xA66, 2), unavailable=(0x1FCD, low[0x1FCD] & ~64))[variant]
            require(p.byte(addr) != value, "Ineffective perturbation")
            p.put(addr, value)
    for field in game.advance(p, phase, pc, offset, inputs):
        require(not trace.active and trace.records, "Missing player")
        yield field, trace.records
        trace.records = []


def inspect(field, records, block):
    """Compare every hooked player register and clock, plus the observed descriptor cursor."""
    phase = field.phase
    observed = [r for r in block if r["pc"] in HOOKS]
    calculated = [r for r in records if r[0] in HOOKS]
    start, = [game.elapsed(phase, t) for pc, t, *_ in field.schedule if pc == BEGIN]
    require(len(calculated) == len(observed) > 1, "Player observation count")
    for (pc, t, _, regs, cursor, _), event in zip(calculated, observed, strict=True):
        stamp = game.cx.stamp(phase, start+t-records[0][1])
        require((pc, stamp, *regs, cursor) == tuple(event[k] for k in ("pc", "cycles", *game.ready.REGS, "a4"))
                and phase.matches(event), f"Player mismatch at {phase.display} ${pc:06X}")
    return dict(start=start, wall=observed[-1]["cycles"]-observed[0]["cycles"], hooks=len(observed),
                masks=[field.low[a] & MASK for a in (0xA8, 0xAA, 0xAC, 0xA0E, 0xA10, 0xA12)], **summary(records))


def case(image, seed, root, folder, key, mode="normal"):
    runs = list(simulate(image, seed))
    forks = {}
    if key == "MB":
        for name in SCENARIOS:
            field, records = next(simulate(image, seed, name))
            values = summary(records)
            forks[name] = [values["clocks"], values["selector"][3], values["weapon"], values["cursor"][-1],
                           values["checks"], *[int(any(c[0] == site for c in values["calls"])) for site in CALLS]]
    # All model results precede reading the observation logs.
    require((folder/"read.lua").read_text(encoding="utf-8") == full.script(folder.resolve(), key, mode),
            "Unexpected observer")
    memory = (root/Path(full.live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
    playback = full.live.validate(folder, key+"ALL", mode, memory, checkpoints=full.screens(key))
    blocks = full.entry.grouping(playback["events"], full.END[key])
    transfers = full.entry.transfer_rows(full.writes(folder, key)[1:], full.END[key])
    require(seed[0] == memory[188*8192:189*8192], "Different READY state")
    result = []
    for field, records in runs:
        i = field.phase.display
        block = blocks[i]
        game.compare(field, [r for r in block if r["pc"] in full.entry.SITES], transfers[i], memory)
        result.append(inspect(field, records, block))
    return result, runs[0][1], forks


def evidence(base, root):
    image = (base/"MN/normal/source.sfc").read_bytes()
    require(sha1(image).hexdigest() == game.moth.asm.REVISIONS["X2"], "Unexpected ROM")
    def replay(key):
        folder = base/key/"normal"
        seed = game.begin(image, folder/"recording.bk2", key)
        return case(image, seed, root, folder, key)
    return combine(replay("MN"), replay("MB"))


def combine(neons, burner):
    mn, a, _ = neons
    mb, b, forks = burner
    return dict(schema=1, game="X2", revision=game.moth.asm.REVISIONS["X2"], MN=mn, MB=mb,
                firstRegister=first_difference(a, b, 3), firstPC=first_difference(a, b, 0), controls=forks)


def verify(data):
    require((data["schema"], data["game"], data["revision"]) == (1, "X2", game.moth.asm.REVISIONS["X2"]),
            "Wrong X2 revision")
    require(data["firstRegister"] == [158, 0x089452, 0x089452] and
            data["firstPC"] == [194, 0x08BF17, 0x08BF0F], "Wrong first difference")
    mn, mn2 = data["MN"]
    mb, mb2 = data["MB"]
    require(mn["masks"] == mn2["masks"] == [0]*6 and mb["masks"] == [32, 32, 0, 32, 0, 32]
            and mb2["masks"] == [32, 32, 0, 32, 32, 0], "Mapped edge changed")
    for row, values in zip((mn, mb, mn2, mb2), (
            (16102, 17168, 8, 16648, 594, 0, 0, 4744, 740, 32, 0, 16),
            (16102, 37810, 13, 36690, 1300, 20, 1, 4744, 20782, 738, 16, 32),
            (19668, 12974, 8, 12614, 441, 0, 0, 4734, 740, 32, 0, 0),
            (25828, 13060, 8, 12700, 445, 20, 0, 4734, 740, 32, 0, 0)), strict=True):
        require(tuple(row[k] for k in ("start", "wall", "hooks", "clocks", "opcodes", "weapon", "checks")) ==
                values[:7] and row["selector"] == [SELECT, 0x08BECC, *values[7:10]] and
                row["cursor"] == [0, 0, *values[10:]], "Unexpected player cost or queue")
    require(not mn["calls"] and not mn2["calls"] and not mb2["calls"] and
            mb["calls"] == [[0x08BF5E, 0x08BD44, 5766, 5964, 209], [0x08BF70, 0x008707, 11926, 2872, 100],
                            [0x08BF8E, 0x018000, 15102, 5102, 177], [0x08BF9D, 0x018011, 20326, 5026, 175]],
            "Changed nested work")
    require(mb["clocks"]-mn["clocks"] == mb["selector"][3]-mn["selector"][3] ==
            sum(c[3] for c in mb["calls"])+1078 and mb["wall"]-mn["wall"] == 20642, "Clock decomposition")
    controls = data["controls"]
    require(set(controls) == set(SCENARIOS) and
            controls["clear"] == controls["mapped"] == [16648, 740, 0, 16, 0, 0, 0, 0, 0] and
            controls["raw"] == controls["single"] == [36690, 20782, 20, 32, 1, 1, 1, 1, 1] and
            controls["both"] == [27312, 11404, 0, 16, 0, 0, 0, 1, 1] and
            controls["timer"] == [16086, 178, 0, 16, 0, 0, 0, 0, 0] and
            controls["stock"] == [30642, 14734, 20, 32, 1, 0, 1, 1, 1] and
            controls["unavailable"] == [38350, 22442, 16, 40, 3, 1, 1, 1, 1], "Changed input controls")


def addr(bus):
    return f"${game.moth.asm.label(bus)}"


def render(data):
    verify(data)
    output = []
    for i in range(2):
        for key, name in (("MN", "Neons"), ("MB", "Burner")):
            row = data[key][i]
            _, _, lead, work, _ = row["selector"]
            tail = row["clocks"]-lead-work
            output.append(f'| {name} {189+i} | {row["start"]:,} | {lead:,} | {work:,} | {tail:,} | '
                          f'{row["clocks"]:,} | {row["wall"]:,} | {row["opcodes"]:,} | {row["hooks"]} |')
    nested = [f"| {addr(site)} | {addr(target)} | {at:,} | {span:,} | {ops} |"
              for site, target, at, span, ops in data["MB"][0]["calls"]]
    labels = ("Set mapped held +$36 low to $20 before mapping", "Clear raw held $A8 low before NMI",
              "Remove $20 from the current input", "Remove $0100 only", "Hold both switch bits",
              "Set +$AB to 1", "Set +$8E to 2", "Clear bit 6 of $1FCD")
    changes = []
    for name, label in zip(SCENARIOS, labels, strict=True):
        total, cost, weapon, cursor, checks, *calls = data["controls"][name]
        invoked = ", ".join(f"${c & 65535:04X}" for c, active in zip(CALLS, calls, strict=True) if active)
        changes.append(f"| {label} | {cost:,} | {total:,} | ${weapon:02X} | {cursor} | {checks} | {invoked or 'none'} |")
    return f"""# P01 • Why the first Burner player call takes 20,042 more clocks

On display 189, use the last **mapped** button state when switching
weapons. Burner has $20 held on both raw samples, so the raw edge is
zero. The mapper still remembers zero for this button. It generates
one edge on 189 and none on 190. Replacing just that remembered byte
reproduces the short Neons path. See [the READY handoff](p01-moth-ready.md)
and [the pause return mapper](../native-code/x2/x2-pause-return.md).

## Player cost on X2 USA

Entry is the usable master clock of $00:CEA4 from V225 H0. Lead ends
before $08:946D. Selection includes its JSR $BECC through the RTS.
The tail begins at $08:9470 and stops before $00:CEA8. Wall includes
refresh. Ops count executed instructions. Hooks count observations
of the player path in a normal-speed BSNESv115+ run.

| Route and display | Entry | Lead | Selection | Tail | Usable | Wall | Ops | Hooks |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(output)}

On 189 the surrounding player code is identical in cost. Four calls
inside the selector add 18,964 clocks. The remaining work inside
selection costs 1,818 versus 740. The 20,042 usable clocks plus 15
additional refresh periods give the observed 20,642 wall clocks.
On 190 both selectors take 740. The remaining player difference
is 86 usable clocks, all after the selector.

| Call site | Target | Offset from $CEA4 | Inclusive clocks | Ops |
|---|---|---:|---:|---:|
{chr(10).join(nested)}

## Instruction and memory checks

Offsets below use headerless LoROM. The mapper starts with D=0,
DB=$06. Player code uses D=$09D8 and DB=$06. The first differing
pre-instruction register is A on instruction 159 of the player
path. The first different fetch is instruction 195.

| Bus | File | M/X | Instruction | Effect |
|---|---|---|---|---|
| $00:E530 | $006530 | 16/8 | LDA $0A0E | Read prior mapped held, player +$36. |
| $00:E533 | $006533 | 16/8 | STA $0A10 | Remember in +$38 before remapping. |
| $00:E55C | $00655C | 16/8 | LDA $0A10 | Read that remembered word. |
| $00:E55F | $00655F | 16/8 | EOR #$FFFF | Invert previous held. |
| $00:E562 | $006562 | 16/8 | AND $0A0E | Retain newly mapped presses. |
| $00:E565 | $006565 | 16/8 | STA $0A12 | Publish player +$3A independently of raw $AC. |
| $00:CEA4 | $004EA4 | 8/8 | JSL $089428 | Both call stacks enter with S=$0136. |
| $08:9450 | $041450 | 16/8 | LDA $3A | A differs at $9452, before STA $A0. |
| $08:946D | $04146D | 8/8 | JSR $BECC | Selector starts at file $043ECC. |
| $08:BECC | $043ECC | 8/8 | LDA $AB | Nonzero decrements once and returns. |
| $08:BF0B | $043F0B | 8/8 | BIT #$30 | Test mapped presses loaded at $BF09. |
| $08:BF0D | $043F0D | 8/8 | BEQ $BF17 | Z=1 on Neons. Burner falls through to $BF0F. |
| $08:BF0F | $043F0F | 8/8 | LDA $36 | Both held bits set together route to $BF38. |
| $08:BF19 | $043F19 | 8/8 | BIT #$20 | The $20 edge takes the backward search. |
| $08:BF32 | $043F32 | 8/8 | LDA #$14 | Wrap from zero and store in +$33. |
| $08:BF2B | $043F2B | 8/8 | BIT $1FB9,X | X=$14 reads $1FCD. BVS accepts bit 6. |
| $08:BF5A | $043F5A | 8/8 | LDA $8E | Nonzero skips $BD44 and the three clears. |
| $08:BF81 | $043F81 | 8/8 | LDA $AF56,X | X=selector/2. Write the table byte to +$67. |
| $08:BF92 | $043F92 | 8/8 | REP #$31 | Clear M, X and carry for the word argument. |
| $08:BF9D | $043F9D | 16/16 | JSL $018011 | Y=$0114. $BFA1 restores 8/8. |

At selector return the $A4 descriptor cursor is 0 for Neons and
16 for Burner. The ordinary tail adds 16 to each. The cursor counts
bytes in the descriptor list. Keep it separate from DMA byte totals.
The selector stays at $14 on 190 even though no second switch fires.

## Independent probes from the Burner state before 189

Each row changes one field or one input condition in a fresh CPU
copy. The counts below come from the instruction probe. Only the
original inputs have emulator observations. The last column lists
sites inside the selector. Checks count visits to $08:BF2B.

| Change | Selector | Player | +$33 | Exit $A4 | Checks | Nested calls |
|---|---:|---:|---:|---:|---:|---|
{chr(10).join(changes)}

## Reproduction and limits

[The probe](../../../tools/parity/native_x2_moth_switch.py) restores
each pinned movie, runs [the boot tasks](p01-moth-boot.md) and READY,
then predicts both displays before consulting the matching observation
files. It checks the low 8 KiB at 188, 189 and 190, each ordinary
callback and transfer on the last two, plus A/X/Y/P/D/DB/S, the beam
clock and cursor at the player hooks. The controls use the original
USA revision `{data["revision"]}`. These costs belong to this
equipment, slot population and mapping in X2. They do not establish
X1 or X3 costs, XSharp parity, or a whole-scene match.

Use [the private collector](../../../tools/parity/linux_x2_moth_full.py)
with `--key MN` or `--key MB` and `--mode normal`, outside Git.
The optional full comparison also requires `--mode paused-a` for
both movies. Keep all recordings, state files and screenshots private.

```sh
python tools/parity/native_x2_moth_switch.py
python tools/parity/native_x2_moth_switch.py --base "$XSHARP_TEST_MOTH_FULL" --root "$XSHARP_TEST_SCENE_DIR" --write
python -m unittest discover -s tools/parity -p 'test_x2_moth_switch.py'
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path)
    parser.add_argument("--root", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    require(bool(args.base) == bool(args.root) and (not args.write or args.base), "Need both private paths")
    receipt = DEST.with_suffix(".json")
    report = DEST.with_suffix(".md")
    data = evidence(args.base, args.root) if args.base else json.loads(receipt.read_bytes())
    text = render(data)
    if args.write:
        receipt.write_text(json.dumps(data, indent=2)+"\n", encoding="utf-8")
        report.write_text(text, encoding="utf-8")
    require(data == json.loads(receipt.read_bytes()) and text == report.read_text(encoding="utf-8"),
            "Different selector report")
    print("Verified both X2 first switches, adjacent calls and eight isolated controls.")


if __name__ == "__main__":
    main()
