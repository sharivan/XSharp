"""X2. Follow the two fragment directories through their indexed reads in reviewed tests."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from pathlib import Path
import unittest
from unittest.mock import patch

import annotated_routines as asm
from native_probe import Probe

CASES = (
    "test_x2_bank02_actors.X2Bank02Actors.test_opening_middle_item_hands_a_wounded_body_to_mecha_arm",
    "test_x2_bank08_ostrich_hop.X2Bank08OstrichHop.test_recoil_keeps_the_flight_gate_and_ordinary_children_shift_the_choice",
    "test_x2_bank29_reunion.X2Bank29Reunion.test_full_parts_reunion_and_release",
    "test_x2_bank29_weapon.X2Bank29Weapon.test_fortress_linear_and_arc_throws_from_room_entry",
    "test_x2_beetron_defeat.BeetronDefeat.test_119_uninterrupted_sweeps_between_the_upper_walls",
    "test_x2_intro_effects.X2IntroEffects.test_opening_trail_links_and_release_through_last_captured_body",
)
SITES = (0x01F090, 0x01F0AE, 0x01F0B4, 0x01F0EB)
OFFSETS = (0, 3, 1, 2)
BASES = {0x2B: 0xEB38, 0x37: 0xED34}
SLOTS = range(0x1818, 0x1D18, 32)
ENTRY, ANIMATION = 0x01F068, 0x08C690


def require(ok, message):
    if not ok:
        raise ValueError(message)


REFLECZER = "refleczer_six_children"
ROUTES = CASES + (REFLECZER,)


def refleczer(image):
    """Extend the six-success control from test_x2_banks01_03 through the real child entry."""
    p = Probe(image, d=0xD18, db=6)
    p.put(0x09D6, 0x1234, 2)
    p.put(0x0D29, 0x4A)
    p.put(0x0D1D, 0xFE12, 2)
    p.put(0x0D20, 0x789A, 2)
    for i, slot in enumerate(SLOTS):
        p.put(slot, 0 if i < 6 else 0x100, 2)
    p.run(0x2FF6C1, stop={0x2FF6CF}, limit=3000)
    require([p.trace.count(pc) for pc in (0x02C11B, 0xDA97, 0x08CB42)] == [6, 6, 6],
            "Refleczer did not assign six fragments")
    for i, param in enumerate((0xC0, 0xC0, 0xBF, 0xBF, 0x84, 0x83)):
        p.d = d = SLOTS[i]
        require((p.word(d), p.word(d+10), p.word(d+12)) == (1, param << 8 | 0x37, 0),
                "Bad Refleczer request")
        p._status(0x30)
        p.run(ENTRY, stop={ANIMATION})
        require((p.pc, p.trace.count(0x08CB42), p.a & 255) ==
                (ANIMATION, 2, asm.read(image, 0x06ED36 + 4*(param & 127), 1)[0]),
                "Refleczer child did not reach animation selection")


def capture(image, name):
    """Observe each actual ROM byte. Fixture reads outside Probe.run cannot certify a descriptor."""
    require(sha1(image).hexdigest() == asm.REVISIONS["X2"] and name in ROUTES, "Wrong revision or case")
    recorded = Counter()
    original_byte, original_run = Probe.byte, Probe.run

    def run(p, *args, **kwargs):
        p._effects = [] if p.image == image and isinstance(p.image, bytes) else None
        try:
            result = original_run(p, *args, **kwargs)
            require(not p._effects, "The test stops within a record")
            return result
        finally:
            p._effects = None

    def byte(p, address):
        value = original_byte(p, address)
        if not 0x06EB38 <= address < 0x06EE38 or getattr(p, "_effects", None) is None:
            return value
        if not p.trace or p.trace[-1] not in SITES:
            return value
        step = len(p._effects)
        pc = p.trace[-1]
        require(pc == SITES[step] and p.d in SLOTS and (p.db, p.m, p.ix) == (6, 8, 16),
                "Unexpected fragment fetch or widths")
        kind = original_byte(p, p.d+10)
        base = BASES[kind]
        param = original_byte(p, p.d+11) if step == 0 else p._effects[0][2]
        sub = param & 127
        require(p.word(p.d+14) == base and p.y == sub*4+OFFSETS[step] and
                address == 0x60000+base+p.y and value == asm.read(image, address, 1)[0],
                "Wrong indexed read")
        if step == 0:
            require(list(p.trace[-3:]) == [0x01F08D, 0x01F08F, 0x01F090], "Unproven zero extension")
        p._effects.append((kind, p.d, param, address-OFFSETS[step]))
        if step == 3:
            require(len(set(p._effects)) == 1 and original_byte(p, p.d+11) == ((p.d-0x1818) & 32),
                    "Slot or parameter changed")
            recorded[p._effects[0]] += 1
            p._effects.clear()
        return value

    result = unittest.TestResult()
    suite = (unittest.FunctionTestCase(lambda: refleczer(image)) if name == REFLECZER
             else unittest.defaultTestLoader.loadTestsFromName(name))
    with patch.object(Probe, "run", run), patch.object(Probe, "byte", byte):
        suite.run(result)
    require(result.testsRun == 1 and result.wasSuccessful() and not result.skipped and not result.expectedFailures,
            f"Incomplete fragment run {result.errors} {result.failures}")
    require(recorded, "No fragment records")
    return [[kind, page, param, at, count] for (kind, page, param, at), count in sorted(recorded.items())]


DEST = asm.ROOT / "docs/parity/native-x2-fragment-reads"


def source_digests():
    modules = {"native_probe", "annotated_routines", "native_x3_frost_post", *(n.split(".")[0] for n in CASES)}
    files = [asm.ROOT/"tools/parity"/(m+".py") for m in sorted(modules)]
    files.append(Path(__file__))
    return {p.name: asm.source_sha256(p) for p in files}


def draw(seed):
    high = ((3*seed) >> 8) & 255
    return (high << 8) | ((high+seed) & 255)


def control(image, kind, index, page, high, attr, seed):
    from native_x3_frost_post import Trace
    base = BASES[kind]
    at = 0x060000 + base + 4*index
    key, group, pose, layer = asm.read(image, at, 4)
    p = Probe(image, db=6, d=page, a=0xFFFF, x=255, y=255)
    p.trace = Trace(p)
    p.put(0x09D6, seed, 2)
    p.put(0x7F8200+key, key ^ 0xA5)
    p.put(0x7F8300+key, 0xB3)
    p.put(page, 1, 2)
    p.put(page+10, kind | ((index | high) << 8), 2)
    p.put(page+12, 0xFFFF, 2)
    p.put(page+16, attr << 8 | 255, 2)
    for j in (26, 28, 30):
        p.put(page+j, 0xAA55, 2)
    p.run(ENTRY, stop={ANIMATION})
    require((p.pc, p.d, p.db, p.m, p.ix, p.s) == (ANIMATION, page, 6, 8, 16, 0x1FF),
            "Wrong fragment exit")
    require([v for v in p.trace if v in SITES] == list(SITES)
            and p.trace.count(0x08CB42) == (2 if high else 0)
            and (0x01F0A3 in p.trace) == (attr & 14 == 0),
            "Unexpected access order or branch")
    actual = [p.byte(page+j) for j in (1, 10, 11, 16, 17, 18, 22, 24)]
    flags = attr if attr & 14 else (attr & 0x70) | 3
    require(actual == [1, kind, (page-0x1818) & 32, 0, flags, layer, group, key ^ 0xA5]
            and p.word(page+14) == base and p.a & 255 == pose and p.y == 4*index+2,
            "Lost fragment field or parity")
    first = draw(seed)
    final = draw(first) if high else seed
    if high:
        def speed(table, state):
            return int.from_bytes(asm.read(image, table+(state & 14), 2), "little")
        motion = [speed(0x06EE38, first), speed(0x06EE48, final), 0x30]
    else:
        motion = [0xAA55]*3
    require(p.word(0x09D6) == final and [p.word(page+j) for j in (26, 28, 30)] == motion,
            "Unexpected seed or velocity")
    return p.trace.elapsed


def validate(rows):
    """Each visit is a complete group of four reads. Keep the entry slot separate from its index."""
    require(list(rows) == list(ROUTES), "Missing, reordered or duplicate route")
    counts = Counter()
    for route, expected in zip(ROUTES, (10, 15, 8, 155, 7, 28, 6), strict=True):
        previous = None
        total = 0
        for record in rows[route]:
            require(len(record) == 5 and all(type(n) is int for n in record), "Expected five integer fields")
            kind, page, param, address, visits = record
            require(kind in BASES and page in SLOTS and 0 <= param < 256 and visits > 0, "Invalid producer")
            key = (kind, page, param, address)
            require(previous is None or previous < key, "Duplicate or unordered observations")
            previous = key
            require(address == 0x060000+BASES[kind]+4*(param & 127) and address <= 0x06EE34,
                    "Wrong descriptor base or masked index")
            counts[kind, param & 127, address] += visits
            total += visits
        require(total == expected, "Unexpected visit count")
    require(len(counts) == len({at for k, ix, at in counts}) == 39, "Unexpected physical descriptors")
    return counts


def report(image, rows):
    require(sha1(image).hexdigest() == asm.REVISIONS["X2"], "Unexpected X2 revision")
    counts = validate(rows)
    n = 0
    ranges, descriptors = [], []
    for (kind, index, address), count in sorted(counts.items()):
        key, group, pose, layer = asm.read(image, address, 4)
        ranges.append(asm.receipt(image, address, 4))
        descriptors.append(dict(kind=kind, index=index, address=asm.label(address),
                                file=f"{asm.offset(address):06X}", resource=key, group=group,
                                pose=pose, attribute=layer, visits=count))
        for page in SLOTS[:2]:
            for high in (0, 128):
                for attr in (0xF1, 0xFA):
                    for seed in (0x1234, 0xFEFE):
                        elapsed = control(image, kind, index, page, high, attr, seed)
                        require(elapsed == 1200+18*(kind == 0x37)+140*(attr == 0xF1)+1176*bool(high),
                                "Unexpected setup cost")
                        n += 1
    return dict(game="X2", romSha1=asm.REVISIONS["X2"], sources=source_digests(),
                visits=sum(counts.values()), controls=n, intro=preloaded_cases(image), ranges=ranges, descriptors=descriptors, routes=rows)


def replay(image):
    return report(image, {name: capture(image, name) for name in ROUTES})


def recorded(image, data):
    require(data["sources"] == source_digests(), "Input files changed. Replay every route.")
    return report(image, data["routes"])


def prepared(image, subtype, high):
    """Replay the intro launch helper with incoming X equal to a new small slot."""
    from native_x3_frost_post import Trace
    page = 0x18D8
    p = Probe(image, d=0x1858, db=6, x=page, y=0x4567, ix=16)
    p.trace = Trace(p)
    p.put(0x09D6, 0xF268, 2)
    p.put(page, 1, 2)
    p.put(page+10, 0x2B | ((subtype | high) << 8), 2)
    p.put(page+17, 0x20)
    p.run(0x2AFA12)
    def state():
        return [p.word(0x09D6), p.word(page+26), p.word(page+28), p.word(page+30)]
    before = state()
    require(before == [0x85C4, 0x700, 0x580, 0x30] and p.y == 0x4567 and
            p.trace.count(0x08CB42) == 2, "Intro launch data")
    p.d = page
    p._status(0x30)
    p.run(ENTRY, stop={ANIMATION})
    after = state()
    require((p.trace.count(0x08CB42), int(before != after)) == (2 if high else 0, int(bool(high))),
            "Unexpected second pair of draws")
    return after


def preloaded_cases(image):
    observed = [prepared(image, ix, 0) for ix in (26, 32, 33, 34, 35, 36)]
    extra = [prepared(image, ix, 128) for ix in (26, 32, 33, 34, 35, 36)]
    require(observed == [observed[0]]*6 and extra == [extra[0]]*6, "Inconsistent prepared launch")
    return dict(ordinary=observed[0], forced=extra[0])


def render(data):
    table = []
    for r in data["descriptors"]:
        parts = [f"`{r[k]:02X}`" for k in ("kind", "index", "resource", "group", "pose", "attribute")]
        table.append(f"| {parts[0]} | {parts[1]} | `{r['address']}` | `{r['file']}` | "
                     f"{' | '.join(parts[2:])} | {r['visits']} |")
    return f"""# X2 USA · Fragment identity at the first small-slot visit

Two records with the same subtype can choose different animations.
For `$8E`, a `$2B` record reads group `$0B` and selector `$0A`.
A `$37` record reads group `$49` and selector `$18`. Both examples
occur in the selected paths. Preserve the type until the reads
complete, and save the original parameter before +$0B changes.

[Machine-readable evidence](x2.json) ·
[Generator](../../../tools/parity/native_x2_fragment_reads.py) ·
[Tests](../../../tools/parity/test_x2_fragment_reads.py) ·
[Full decoded consumer](../native-code/x2/x2-actor-hanged-reploid.md#01f068)

## Scope of the evidence

The [approved X2 revision](../native-code/README.md) has SHA-1
`{data['romSha1']}`. Six existing test methods exercise the opening
wounded actor, Ostrich, the reunion, Violen, Beetron and the intro
sequence. The seventh path extends the [Refleczer slot test](../../../tools/parity/test_x2_banks01_03.py)
at `2F:F6C1` / file `17F6C1` through all six fresh children.
It uses the real request sequence `C0 C0 BF BF 84 83`, six available
slots and a controlled seed. Only the requested children advance
to animation selection. The normal stage scheduler is outside this
last control.

Across those routes, **{data['visits']} complete sets of four reads**
reach {len(table)} distinct descriptors covering {4*len(table)} bytes.
The bank-$06 ranges are individual four-byte receipts. The project
union can already contain some of those bytes. No intervening ranges,
maximum table sizes or gameplay frequencies follow from the sample.
In particular the last observed `$37` read at `06:EE37` precedes the
horizontal velocity words at `06:EE38`.

| ID | Index | SNES | ROM | Resource | Group | Selector | +$12 | Visits |
| --- | --- | --- | --- | --- | --- | --- | --- | ---: |
{chr(10).join(table)}

IDs, masked indices, addresses and fields are hexadecimal. Visits
are decimal. Each row of `routes` is [ID, slot, original parameter,
descriptor bus address, complete visits], in decimal. Visits are
counted only after matching the four ROM operands in CPU order.

## Consumer and ownership

On entry to `01:F068` / file `00F068`, D is one of the 40 small
slots at `$1818 + 32n`. DBR is $06, M8 and X8. Only the first
visit with +$01 zero is counted. The initializer increments it.
A nonzero phase jumps to flight at `01:F0F1`. The following lines
summarize the [disassembly](../native-code/x2/x2-actor-hanged-reploid.md#01f06f).
Each line shows its own instruction boundary.

```asm
01:F073  16/8   LDA #$EB38       ; $2B uses 06:EB38 / 036B38.
01:F07C  16/8   LDA #$ED34       ; Only $37 overrides it, file 036D34.
01:F07F  16/8   STA $0E          ; Slot-local pointer. DBR supplies the bank.
01:F085  16/16  AND #$007F       ; ASL twice and TAY. Ignore the next byte.
01:F090   8/16  LDA ($0E),Y      ; Offset 0 after clearing B. TAX indexes WRAM.
01:F0AE   8/16  LDA ($0E),Y      ; Offset 3 to +$12.
01:F0B4   8/16  LDA ($0E),Y      ; Offset 1 to +$16. Clear +$10.
01:F0BC  16/16  BIT $0A          ; N comes from the high bit of +$0B.
01:F0E8   8/16  STA $0B          ; Replace subtype with (D - $1818) & $20.
01:F0EB   8/16  LDA ($0E),Y      ; Offset 2 in A low for the animation service.
01:F0ED   8/16  JML $08C690      ; No new return address. Target file 044690.
```

The first byte indexes `$7F8200` for +$18. When `+$11 & $0E`
is zero, +$11 keeps bits 4–6 and merges the low nibble read from
`$7F8300` with the same index. Otherwise the original attribute
survives. Operand reads use X16 even when the index is small.
At the animation boundary D, DBR and S still match entry, Y equals
four times the masked index plus two and the CPU is in M8/X16.

## Prepared motion versus a fresh draw

A set high bit triggers two calls to `08:CB42` / file `044B42`.
Each new state at $09D6 supplies its own even offset `state & 14`.
Horizontal and upward words come from `06:EE38` and `06:EE48`.
The word at +$1E becomes $0030. A clear bit preserves all three
incoming words, including the high byte of the acceleration word.

The [opening producer](../native-code/x2/x2-pool-f653-14.md#2afa12)
at `2A:FA12` / file `157A12` already draws twice. Its horizontal
word includes $0500. For an initial $F268, the helper leaves
[seed, VX, upward VY, acceleration] at `85C4 0700 0580 0030`.
Each of $1A and $20–24 preserves these values. Setting bit 7 in
a copy selects the same descriptor and replaces the words with
`B308 0080 0380 0030` including two additional draws. This high-bit
case is a controlled change. It does not establish a recorded event.

The {data['controls']} isolated comparisons use two consecutive
slots, both high-bit states, attribute $F1 or $FA and two seeds
for every observed descriptor. The budget in intrinsic master
clocks through the JML, excluding the animation service, is
1,200 for $2B plus 18 for the alternative $37 directory, 140 for
attribute fallback and 1,176 for the two draws and velocity setup.
The clock uses the low program banks with no refresh, DMA or IRQ.
The twelve separate prepared-motion checks are excluded from that count.

## XSharp boundaries and reproduction

In [X2DebrisMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/X2DebrisMotion.cs)
`InitializeIntro` includes the producer's two draws and bias.
Counting two more at the first actor call changes the shared state.
The generic `Initialize` treats $8B–92 as Cannon Driver and reads
the first directory. A path passing $37/$8E to that method by
subtype alone would select $0A instead of $18. This is a limit
of that entry point. The study does not establish that a live
Ostrich caller uses it. See [Violen](../native-violen-particles/README.md)
and [Beetron](../native-beetron/README.md) for separate actor checks.

Set `XSHARP_TEST_ROM_X2` to the approved private file. Run in
`tools/parity`. The first command rechecks source digests, ROM
receipts and controls from the saved visit counts. Replay also
runs all seven paths. Use `--write` to regenerate after a replay.

```sh
python -B native_x2_fragment_reads.py
python -B -m unittest test_x2_fragment_reads
python -B native_x2_fragment_reads.py --replay
python -B native_x2_fragment_reads.py --write
```
"""


def documents(data):
    return {"README.md": render(data), "x2.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="Repeat every route in addition to isolated checks")
    parser.add_argument("--write", action="store_true", help="Replay the tests and regenerate both files")
    args = parser.parse_args()
    image = asm.load_game("X2")
    data = replay(image) if args.replay or args.write else recorded(image, asm.read_note(DEST/"x2.json"))
    asm.verify(documents(data), DEST, args.write)
    print(f"X2 verified {data['visits']} complete fragment reads and {data['controls']} isolated controls.")


if __name__ == "__main__":
    main()
