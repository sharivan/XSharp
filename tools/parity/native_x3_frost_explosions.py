"""P02 / P04. Separate X3 explosion clock visits from controller holds and restricted pool passes."""
import argparse
from collections import Counter
import json
import os
from pathlib import Path

from native_probe import Probe
from native_x3_frost_reuse import (FROST, SLOTS, TaskProbe, coordinates, first, fp,
                                   load_scene, replay_tasks, require, vectors, word)

DEST = first.DEST.with_name("p02-frost-explosions")
NAMES = {0x11: "Crablaster", 6: "Earth Commander", 3: "Rotor"}
# Observation, direct page, producer ID, same-owner $2B writes, record, X/Y fractions, free.
CASES = (
    (291, 0x0D58, 0x11, 4, 0x1958, 0x90, 0x80, 313),
    (721, 0x0D58, 0x11, 4, 0x1958, 0x90, 0xC0, 744),
    (787, 0x0DD8, 0x11, 4, 0x1AD8, 0x00, 0x00, 816),
    (1415, 0x0D58, 0x11, 4, 0x1958, 0x90, 0x00, 1437),
    (1570, 0x0DD8, 0x11, 4, 0x1958, 0x90, 0x00, 1592),
    (2034, 0x0D98, 0x06, 4, 0x1958, 0x90, 0x00, 2056),
    (2044, 0x1358, 0x03, 2, 0x19B8, 0x00, 0x70, 2066),
    (2059, 0x0D58, 0x06, 4, 0x1AB8, 0x00, 0xD0, 2081),
    (2254, 0x0DD8, 0x11, 4, 0x1958, 0x90, 0xF0, 2276),
    (2838, 0x0D58, 0x11, 4, 0x1978, 0x60, 0x70, 2860),
    (2904, 0x0DD8, 0x11, 4, 0x19B8, 0x00, 0x70, 2929),
    (2974, 0x0D98, 0x06, 4, 0x1938, 0x00, 0xB0, 2996),
    (3019, 0x0D98, 0x11, 4, 0x1958, 0x90, 0xB0, 3041),
    (3140, 0x0D98, 0x11, 4, 0x18D8, 0x40, 0x40, 3162),
    (3192, 0x0D58, 0x06, 4, 0x1A98, 0x80, 0x20, 3214),
    (3936, 0x0D58, 0x11, 4, 0x18D8, 0x40, 0x50, 3958),
    (4013, 0x0DD8, 0x11, 4, 0x19B8, 0x00, 0x30, 4044),
    (4322, 0x0DD8, 0x11, 4, 0x1958, 0x90, 0x60, 4345),
    (4376, 0x1358, 0x03, 2, 0x1998, 0x00, 0x80, 4398),
    (4466, 0x0D58, 0x06, 0, 0x1858, 0x00, 0x08, 4488),
)
SUSPENDED = (734, 788, 790, 792, 794, 796, 801, 805, 2905, 2911, 2917, 4337)
RESTRICTED = tuple(range(4035, 4044))
DURATIONS = (1, 2, 3, 3, 3, 3, 3, 2, 2, 2)
IMAGES = (5, 6, 5, 7, 8, 9, 10, 11, 13, 13)
SETUP = (0x01F31C, 0x01F320, 0x01F33A, 0x04B998, 0x04B9A4, 0x01F33E)
TICK = (0x01F31C, 0x01F342, 0x01F346)
LOAD = (0x04B998, 0x04B9A4)
LIVE = (0x01F34A, 0x01F34E)
RETIRE = (0x01F34A, 0x01F352, 0x02D92A)
PRODUCTION = (0x04D6B3, 0x04D6B9, 0x04D6BE, 0x04D6CA, 0x04D6D5, 0x04D6DB, 0x02D9EB)
WATCH = frozenset(SETUP+TICK+LOAD+LIVE+RETIRE)


def descriptor(age):
    """Age counts eligible calls after initialization. Only the first nine rows consume time."""
    require(0 <= age <= 22, "Outside the observed lifetime")
    for k, n in enumerate(DURATIONS):
        if age < n:
            return 0x8598+3*k, n-age, IMAGES[k], 128 if k == 9 else 0
        age -= n
    raise AssertionError("No row for age")


def owner_history(i, end):
    return sorted(t for t in SUSPENDED+RESTRICTED if i < t < end)


def verify():
    require(Counter(r[2] for r in CASES) == {17: 13, 6: 5, 3: 2}, "Producer counts")
    require(sum(r[3] for r in CASES) == 72 and all(r[3] == 4 for r in CASES if r[2] == 17),
            "Unexpected preceding children")
    require(len(set(r[0] for r in CASES)) == len(CASES) and sorted(CASES) == list(CASES), "Claim order")
    require(sum(DURATIONS[:-1]) == 22 and len(DURATIONS) == len(IMAGES) == 10, "Unexpected lifetime")
    delays = []
    for i, d, kind, pieces, m, fx, fy, end in CASES:
        held = owner_history(i, end)
        require(m in SLOTS and end-i-len(held) == 22 and 0 <= min(fx, fy) <= max(fx, fy) <= 255,
                f"Invalid release on {end}")
        delays.extend(held)
    require(sorted(delays) == sorted(SUSPENDED+RESTRICTED), "Delay counted twice")


class Trace(list):
    def __init__(self, p, slot, log):
        self.p, self.slot, self.log = p, slot, log

    def append(self, pc):
        p = self.p
        if pc in PRODUCTION or p.d == self.slot and pc in WATCH:
            self.log.append((pc, p.d, p.x, p.a, p.db, p.m, p.ix, p.p, p.byte(p.d+10), p.byte(p.d+14),
                             p.byte(p.d+15), p.byte(p.d+19), p.word(p.d+20), p.byte(0x1F29)))
        super().append(pc)


def events(image, scene, start, slot, end):
    calls = []

    def prepare(image, prior):
        p = TaskProbe(image, prior)
        p.trace = Trace(p, slot, calls)
        return p

    first_visit = start
    interrupts = vectors(FROST)
    while first_visit in interrupts:
        first_visit -= 1
    for i, p in replay_tasks(image, scene, first_visit, end, interrupts, prepare=prepare):
        if i >= start:
            yield i, tuple(calls)
        calls.clear()


def check(scene, case, records, held):
    i, source, kind, pieces, m, fx, fy, end = case
    incoming = scene.sample(i-1)
    require(not word(incoming, m) and coordinates(incoming, m)[1::2] == [fx, fy], "Wrong free record")
    age, previous = 0, None
    require(list(records) == list(range(i, end+1)), "Incomplete interval")
    for t, entries in records.items():
        r = scene.sample(t)
        local = [s for s in entries if s[1] == m]
        if t == i:
            allocations = [s for s in entries if s[1] == source and s[0] in (0x02D9EB, 0x04D6BE)]
            require([(s[0], s[3] & 255) for s in allocations] ==
                    [(0x02D9EB, 43)]*pieces+[(0x04D6BE, 2)], "Owner sequence")
            writes = [s for s in entries if s[1] == source and s[2] == m and s[0] in PRODUCTION[1:6]]
            require([s[0] for s in writes] == list(PRODUCTION[1:6]) and
                    all(s[4:7] == (6, 8 if n < 3 else 16, 16) and s[8] == kind
                        for n, s in enumerate(writes)), "Changed producer or operand widths")
            require((writes[2][3] & 255, writes[3][3], writes[4][3]) == (5, word(r, m+5), word(r, m+8)),
                    "Wrong selector or initial integer coordinate")
            route = SETUP
        elif t in held or r[0x1F29]:
            require((t in held, bool(r[0x1F29])) == (t in SUSPENDED, t in RESTRICTED), "Wrong delay")
            route = ()
        else:
            age += 1
            route = TICK+(LOAD if descriptor(age)[0] != previous else ())+(LIVE if age < 22 else RETIRE)
        require(tuple(s[0] for s in local) == route, f"Effect pass differs at {t}")
        pc, n, image, marker = descriptor(age)
        require((word(r, m+20), r[m+19], r[m+23] & 127, r[m+15], word(r, m)) ==
                (pc, n, image, 0, 0x101 if age < 22 else 0), f"Wrong clock on {t}")
        require((r[m+4], r[m+7], r[m+10], r[m+11], r[m+22]) == (fx, fy, 2, 5, 8), "Wrong effect fields")
        for s in local:
            if s[0] == 0x04B998:
                require(s[4:7] == (0x3F, 16, 16 if t == i else 8) and s[3] == pc, "Row pointer load")
            elif s[0] == 0x04B9A4:
                require(s[4:7] == (0x3F, 8, 8) and s[3] & 255 == marker, "Marker load")
            elif s[0] != 0x02D92A:
                require(s[4:7] == (6, 8, 8), "Unexpected handler entry widths")
            if s[0] == 0x01F346:
                require(s[9] and s[11] == descriptor(age-1)[1], "Expected visible prior row")
            elif s[0] == 0x01F34A:
                require(s[10:13] == (marker, n, pc), "Resulting marker gate")
            elif s[0] == 0x02D92A:
                require(s[5:7] == (16, 8) and s[7] & 128 and s[10] == 128, "Release on negative flag")
        previous = pc
    require(age == 22, "Missing admitted updates")


def replay(image, root):
    scene = load_scene(root, FROST)
    held = set(json.loads(DEST.with_name("p02-frost-complete.json").read_bytes())["held"])
    births = []
    before = scene.sample(0)
    for t in range(1, len(scene)):
        r = scene.sample(t)
        births.extend((t, m) for m in SLOTS if r[m] and not before[m] and r[m+10] == 2 and r[m+11] == 5)
        before = r
    require(births == [(r[0], r[4]) for r in CASES], "Unexpected effect births")
    for case in CASES:
        i, _, _, _, m, _, _, end = case
        check(scene, case, dict(events(image, scene, i, m, end)), held)


OPS = (
    (0x04D6B3, 8, 16, "JSL $02D859", "find first free word, X returns its address"),
    (0x04D6B7, 8, 16, "BNE $04:D6DE", "Z clear skips all stores"),
    (0x04D6B9, 8, 16, "INC $0000,X", "mark occupied"),
    (0x04D6BE, 8, 16, "STA $000A,X", "type $02"),
    (0x04D6C4, 8, 16, "STA $0016,X", "group from $04"),
    (0x04D6CA, 8, 16, "STA $000B,X", "selector from $05"),
    (0x04D6CD, 8, 16, "STZ $0018,X", "reset auxiliary byte"),
    (0x04D6D0, 8, 16, "REP #$20", "widen A"),
    (0x04D6D5, 16, 16, "STA $0005,X", "integer X from $00"),
    (0x04D6DB, 16, 16, "STA $0008,X", "integer Y from $02"),
    (0x01F31C, 8, 8, "LDA $01", "D now addresses the effect"),
    (0x01F31E, 8, 8, "BNE $01:F342", "skip setup on later calls"),
    (0x01F320, 8, 8, "INC $01", "enter running state"),
    (0x01F33A, 8, 8, "JSL $04B967", "load first row, no decrement"),
    (0x01F33E, 8, 8, "JML $02D636", "submit through common path"),
    (0x01F342, 8, 8, "LDA $0E", "remaining display flags"),
    (0x01F344, 8, 8, "BEQ $01:F352", "zero retires before the tick"),
    (0x01F346, 8, 8, "JSL $04B94A", "decrement and reload on expiry"),
    (0x04B998, 16, 8, "STA $14", "row cursor, X is 16 on setup"),
    (0x04B99E, 8, 8, "STA $13", "new duration"),
    (0x04B9A4, 8, 8, "STA $0F", "new event bits"),
    (0x01F34A, 8, 8, "LDA $0F", "inspect the resulting marker"),
    (0x01F34C, 8, 8, "BMI $01:F352", "N set retires immediately"),
    (0x01F34E, 8, 8, "JML $02D636", "ordinary submission"),
    (0x01F352, 8, 8, "JML $02D928", "release without submission"),
    (0x02D928, 8, 8, "REP #$20", "widen clears"),
    (0x02D92A, 16, 8, "STZ $00", "free leading word"),
    (0x02D92C, 16, 8, "STZ $02", "clear next word"),
    (0x02D92E, 16, 8, "STZ $0E", "clear display and event"),
)
# duration, visibility, marker, initialized, row cursor -> destination, cursor, remaining, marker, tick
CONTROLS = (
    ((1, 1, 0, 1, 0x85B0), (0x02D928, 0x85B3, 2, 128, True)),
    ((2, 1, 0, 1, 0x85B0), (0x02D636, 0x85B0, 1, 0, True)),
    ((1, 0, 0, 1, 0x85B0), (0x02D928, 0x85B0, 1, 0, False)),
    ((1, 1, 0, 0, 0x85B0), (0x02D636, 0x8598, 1, 0, False)),
    ((2, 1, 128, 1, 0x85B0), (0x02D928, 0x85B0, 1, 128, True)),
    ((2, 1, 0, 1, 0x859B), (0x02D636, 0x859B, 1, 0, True)),
)


def control(image, duration, flags, marker, initialized, cursor):
    p = Probe(image, d=0x19B8, db=6, p=0x34, x=4)
    for i, value in ((0, 1), (1, initialized), (10, 2), (11, 5), (14, flags), (15, marker),
                     (19, duration), (22, 8), (23, 0x8D)):
        p.put(p.d+i, value)
    p.put(p.d+20, cursor, 2)
    p.run(0x01F31C, stop=(0x02D636, 0x02D928))
    return p.pc, p.word(p.d+20), p.byte(p.d+19), p.byte(p.d+15), 0x04B94A in p.trace


def verify_rom(image):
    def read(pc, length):
        return int.from_bytes(fp.asm.read(image, pc, length), "little")
    group = read(0x3F8018, 3)
    require(group == 0x3F8570 and read(group+10, 2) == 0x28, "Wrong group or selector")
    for k, (n, picture) in enumerate(zip(DURATIONS, IMAGES, strict=True)):
        require(tuple(fp.asm.read(image, group+0x28+3*k, 3)) == (n, 128 if k == 9 else 0, picture),
                "Descriptor mismatch")
    for pc, m, ix, text, _ in OPS:
        op = fp.asm.decode(image, pc, m, ix)
        require((op.mnemonic+" "+op.operand).strip() == text, f"Changed instruction {pc:06X}")
    for seed, result in CONTROLS:
        require(control(image, *seed) == result, f"Control mismatch {seed}")


def render():
    verify()
    rows = []
    for start, d, kind, n, m, fx, fy, end in CASES:
        holds = owner_history(start, end)
        rows.append(f"| {start} | {NAMES[kind]} ${kind:02X} | ${d:04X} | {n} | ${m:04X} | "
                    f"${fx:02X}, ${fy:02X} | {len(holds)} | {end} |")
    code = [f"{fp.asm.label(pc)}  {fp.asm.offset(pc):06X}  {m:2} {ix:2}  {text:15}  ; {note}"
            for pc, m, ix, text, note in OPS]
    clocks = [f"| {sum(DURATIONS[:k])} | $3F:{0x8598+3*k:04X} | "
              f"{fp.asm.offset(0x3F8598+3*k):06X} | {n} | ${128 if k == 9 else 0:02X} | ${IMAGES[k]:02X} |"
              for k, n in enumerate(DURATIONS)]
    return f"""# P02 / P04 · X3 USA · When to release the $02/$05 explosion

**Count 22 eligible animation updates after setup.** In this recording
the slot is freed on the update that loads the negative marker. The
last row retains a duration of two. Neither count is spent. An earlier
loss of visibility can instead remove the effect before a tick.

For ENG-20261231-01, this explains the 13 Crablaster reservations in
the [piece allocation control](p02-frost-piece-reservations.md).
The same clock covers five [Earth Commander](../native-code/x3/x3-actor-earth-commander.md)
and two [rotor](../native-code/x3/x3-pool-f8d8-03.md) requests.
The [$0B/$00 recoil spark](p02-frost-spark.md) checks the old event
before advancing. Sharing that rule would keep this explosion too long.

## Producer order and release

For each transition from a free record to $02/$05 in the P02 sample
series, replay the scheduler from the preceding wait. D identifies
the requester. Count stores of type $2B at $02:D9EB by that same D
in this pass before $04:D6BE. There are 72 such stores. At 4466
the trace shows the effect without a preceding same-owner $2B.
The trace alone does not explain that difference.

| Claim | Producer and ID | D | Earlier $2B | Slot | Retained X,Y fractions | Missed updates | Freed |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: |
{chr(10).join(rows)}

The 481 observations across these intervals include 20 setups,
440 ticks, 12 holds ({", ".join(map(str, SUSPENDED))}) and nine
restricted passes. At 4034, $19B8 has cursor $85B0 and one count
left. During 4035–4043, $1F29 is set and this owner receives no call.
On 4044 the next admitted pass loads $85B3 and frees the slot. A
fixed display deadline after 4013 would have expired nine visits early.

## Clock and fields

With DBR $06, the allocator searches the $20-byte records beginning
at $1818. The integer stores leave +$04 and +$07 untouched. On the
[effect pass](../native-code/x3/x3-pool-f527-02.md), D is the allocated
record. +$01 distinguishes setup from subsequent visits. Group $08
at +$16 indexes $3F:8018 (file {fp.asm.offset(0x3F8018):06X}) for $3F:8570.
Selector $05 at +$0B indexes $3F:857A (file {fp.asm.offset(0x3F857A):06X}).
Add its word $0028 to the group base. DBR becomes $3F for the row reads
and returns to $06. The image column excludes the high bit at +$17.

| Age on entry to row | Bus | File | +$13 | +$0F | Image |
| ---: | --- | --- | ---: | --- | --- |
{chr(10).join(clocks)}

At retirement the observer at $01:F34A sees +$0F = $80. After the
three word clears the next sample has zero at +$0F. Use +$14 and
+$13 or inspect the branch to distinguish terminal retirement from
the visibility exit. Six isolated trials vary initialization, visibility,
marker, countdown and cursor in private WRAM. Zero visibility jumps
directly to release. A pre-existing negative marker with two counts
still spends one tick before the branch.

## Instruction anchors

M and X give operand widths in bits. The listing selects the relevant
instructions and omits intervening operations. Only this X3 revision
and this captured cohort are covered. Rendering, damage and the
managed schedule remain separate checks.

```text
Bus      File    M  X   Instruction
{chr(10).join(code)}
```

## Reproduce

From `tools/parity`, run `python -B native_x3_frost_explosions.py`
to verify the page or add `--write` to regenerate it. Use `--rom`
with `XSHARP_TEST_ROM_X3` for decoding, directory checks and the
six isolated controls. Use `--replay` with that ROM and the private
`XSHARP_TEST_X3_CAPTURES` root for the full census and all 20 CPU
windows. Run `python -B -m unittest test_x3_frost_explosions`
for regression tests.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("rom", "replay", "write"):
        parser.add_argument("--"+name, action="store_true")
    args = parser.parse_args()
    if args.rom or args.replay:
        image = fp.asm.load_game("X3")
        verify_rom(image)
        if args.replay:
            replay(image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"]))
    fp.asm.verify({DEST.name+".md": render()}, DEST.parent, args.write)
    print("Checked 20 explosion intervals and 440 admitted updates.")


if __name__ == "__main__":
    main()
