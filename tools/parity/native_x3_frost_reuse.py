"""ENG-20261231-01. Record the writes which reach the two Frost fragment batches at 3166 and 3191."""
import argparse
from dataclasses import dataclass
import os
from pathlib import Path
from unittest.mock import patch

import native_x3_frost_shoulders as first
from native_x3_frost_carry import fp, require, origin
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_effect_dispatch import SLOTS

DEST = first.DEST.with_name("p02-frost-reuse")
DROPS = {3166: (0x10D8, (0x1938, 0x1958, 0x1978, 0x1998)),
         3191: (0x1118, (0x18D8, 0x1918, 0x19D8, 0x19F8))}
COUNT = 0x0A82
FIRST, LAST = 2100, 3258
WRITES = frozenset((COUNT, 0x10D9, 0x1119, *(m+n for m in SLOTS for n in (0, 1, 4, 5, 7, 8, 10, 11))))
WINDOWS = ((2129, 2135), (2835, LAST))


def word(r, k):
    return r[k] | r[k+1] << 8


def coordinates(r, m):
    return [word(r, m+5), r[m+4], word(r, m+8), r[m+7]]


@dataclass(frozen=True)
class Store:
    pc: int
    page: int
    db: int
    m: int
    ix: int
    x: int
    addr: int
    value: int
    bits: int
    before: int

    def covers(self, address):
        return self.addr <= address < self.addr + self.bits//8


def observe(p, records):
    old = p._write

    def write(addr, value, bits):
        at = addr & 65535
        if at < 0x2000 and (at in WRITES or bits == 16 and at+1 in WRITES) and addr >> 16 != 0x7F:
            require(p._address(addr) == 0x7E0000+at, "Unrecognized WRAM mirror")
            before = p.word(addr) if bits == 16 else p.byte(addr)
            records.append(Store(p.trace[-1], p.d, p.db, p.m, p.ix, p.x, at,
                                 value & ((1 << bits)-1), bits, before))
        return old(addr, value, bits)
    return write


def path(image, root, scene):
    """Run once from pause. Independently compare every low-WRAM observation."""
    archive = root/FROST/"source.bk2"
    p, phase, offset = origin.restore(image, origin.rx.read_state(archive, "P02"))
    pads = origin.inputs(archive)
    require(p.low() == scene.sample(0), "Wrong starting state")
    pc, pending = fp.WAIT, []
    writes = []
    with patch.object(p, "_write", observe(p, writes)):
        for i in range(1, LAST+1):
            writes.clear()
            step, pending = first.carry.advance(p, phase.at(i), pc, offset, pads[i-1], pending)
            d = step.display
            require(d.low == scene.sample(i), f"Different low WRAM at observation {i}")
            if i >= FIRST:
                yield i, tuple(writes)
            pc, offset = d.following


def windows(image, scene):
    """Replay the scheduler from two earlier waits as an independent control."""
    writes = []

    def prepare(rom, prior):
        p = TaskProbe(rom, prior)
        p._write = observe(p, writes)
        return p

    for start, end in WINDOWS:
        writes.clear()
        for i, p in replay_tasks(image, scene, start, end, vectors(FROST), prepare=prepare):
            yield i, tuple(writes)
            writes.clear()


# Observation, physical record, latest motion, ID there, old and new Y word,
# release before Frost, ID there, X and Y integers left on release, X fraction, Frost release.
REUSE = (
    (3166, 0x1938, 3073, 0x2B, 0x1880, 0x2020, 3074, 0x2B, 0x086B, 0x0520, 0x00, 3229),
    (3166, 0x1958, 2981, 0x2B, 0x1DD0, 0x26B0, 3041, 0x02, 0x0850, 0x0490, 0x90, 3229),
    (3166, 0x1978, 2985, 0x2B, 0x1C00, 0x2520, 3041, 0x0B, 0x0838, 0x048F, 0x60, 3241),
    (3166, 0x1998, 3060, 0x31, 0x8D30, 0x8BB0, 3061, 0x31, 0x083B, 0x048B, 0x00, 3232),
    (3191, 0x18D8, 3188, 0x31, 0x8D00, 0x8B80, 3189, 0x31, 0x07B4, 0x048B, 0x40, 0),
    (3191, 0x1918, 3045, 0x2B, 0xDB50, 0xE320, 3170, 0x0B, 0x07B7, 0x048F, 0x00, 3258),
    (3191, 0x19D8, 2932, 0x31, 0x8D50, 0x8BD0, 2933, 0x31, 0x07DE, 0x048B, 0x80, 3246),
    (3191, 0x19F8, 2133, 0x37, 0x1910, 0x21F0, 2134, 0x37, 0x0747, 0x0521, 0x00, 3252),
)

# Player and enemy producers which change the free list before each quartet.
PRODUCERS = (
    (2838, 0x1978, 0x02, 2860), (2841, 0x1998, 0x31, 2866),
    (3019, 0x1958, 0x02, 3041), (3034, 0x1978, 0x0B, 3041),
    (3036, 0x1998, 0x31, 3061), (3040, 0x19B8, 0x31, 3065),
    (3140, 0x18D8, 0x02, 3162), (3160, 0x18F8, 0x31, 3185),
    (3162, 0x1918, 0x0B, 3170), (3164, 0x18D8, 0x31, 3189),
    (3168, 0x19B8, 0x31, 3193), (3187, 0x18F8, 0x0B, 3204),
)
SOURCE = {2: (0x0D98, 0x04D6B9, 0x04D6BE), 11: (0x09D8, 0x04B4A4, 0x04B4A9),
          49: (0x09D8, 0x04B45C, 0x04B461)}


def one(events, pc, addr):
    rows = [s for s in events if s.pc == pc and s.addr == addr]
    require(len(rows) == 1, f"Expected a single store at {pc:06X} to {addr:04X}")
    return rows[0]


def check_reuse(scene, logs, row):
    i, m, t, kind, old, new, free, prior, x, y, frac, end = row
    parent, _ = DROPS[i]
    before, after = scene.sample(i-1), scene.sample(i)
    target = [0x078C, 0x0490] if i == 3166 else [0x0770, 0x046D]
    require(coordinates(before, m) == [x, frac, y, new & 255] and not word(before, m)
            and coordinates(after, m) == [target[0], frac, target[1], new & 255]
            and coordinates(after, parent)[::2] == target, f"Unexpected coordinates at {i}/{m:04X}")
    require(scene.sample(t-1)[m+10] == kind and scene.sample(free-1)[m+10] == prior,
            "Different owner before reuse")
    for field, pc, low in ((4, 0x02D795, frac), (7, 0x02D7AB, new & 255)):
        j, s = next((j, s) for j in sorted(logs, reverse=True) if j <= i
                    for s in reversed(logs[j]) if s.covers(m+field))
        require((j, s.pc, s.page, s.db, s.m, s.ix, s.addr, s.bits, s.value & 255)
                == (t, pc, m, 6, 16, 8, m+field, 16, low), "Unexpected last fraction writer")
        if field == 7:
            require((s.before, s.value) == (old, new), "Unexpected Y word")
        require(all(scene.sample(j)[m+field] == low for j in range(t, i+1)), "Fraction did not persist")
    release = one(logs[free], 0x02D92A, m)
    require((release.page, release.bits, release.value) == (m, 16, 0) and
            all(not word(scene.sample(j), m) for j in range(free, i)), "Unexpected release or reuse")
    batch = logs[i]
    allocations = [(0x02D9D5, 0, 8, 0, 1), (0x02D9EB, 10, 8, prior, 0x37),
                   (0x02D9F1, 11, 8, before[m+11], 14), (0x02DA05, 5, 16, x, target[0]),
                   (0x02DA0A, 8, 16, y, target[1])]
    selected = []
    for pc, off, bits, was, value in allocations:
        s = one(batch, pc, m+off)
        require((s.page, s.db, s.x, s.m, s.ix, s.bits, s.before, s.value)
                == (parent, 6, m, bits, 16, bits, was, value), "Wrong child store")
        selected.append(batch.index(s))
    activation = one(batch, 0x02FD3C, m)
    require(selected == sorted(selected) and selected[-1] < batch.index(activation) and
            (activation.page, activation.before, activation.value, after[m+11], after[m+16])
            == (m, 1, 0x88, (m-0x1818) & 32, 0), "Unexpected activation or flight")
    require(one(logs[i+1], 0x02D7AB, m+7).page == m, "First motion missing")
    removed = [j for j in sorted(logs) if i < j <= (end or LAST)
               if any(s.addr == m and s.pc == 0x02D92A for s in logs[j])]
    require(removed == ([end] if end else []), "Unexpected retirement")


def check(scene, visits):
    for row in REUSE:
        check_reuse(scene, visits, row)
    for i, (parent, kids) in DROPS.items():
        prior = scene.sample(i-1)
        require(tuple(m for m in SLOTS if not word(prior, m))[:4] == kids, "Different first free words")
        start = 0 if i == 3166 else 4
        require([(s.x, s.page, s.before, s.value) for s in visits[i] if s.pc == 0x02D9BB]
                == [(m, parent, start+j, start+j+1) for j, m in enumerate(kids)], "Burst accounting")
        phase = one(visits[i], 0x01BC17 if i == 3166 else 0x01BD25, parent+1)
        require((phase.before, phase.value) == (6, 10), "Unexpected parent transition")
    for i, m, kind, free in PRODUCERS:
        d, pc, select = SOURCE[kind]
        if i == 2838:
            d = 0x0D58
        header, identification = one(visits[i], pc, m), one(visits[i], select, m+10)
        require((header.page, header.x, header.db, header.m, header.ix, header.before, header.value,
                 identification.page, identification.value) == (d, m, 6, 8, 16, 0, 1, d, kind),
                f"Different precursor at {i}")
        require(all(scene.sample(j)[m] and scene.sample(j)[m+10] == kind
                    for j in range(i, free)), f"Changed lifetime at {i}")
        require(not one(visits[free], 0x02D92A, m).value, f"Failed to retire at {free}")
    motion = one(visits[3251], 0x02D7AB, 0x19FF)
    dec, release = one(visits[3252], 0x02FDD2, COUNT), one(visits[3252], 0x02D92A, 0x19F8)
    require((motion.before, motion.value, dec.page, dec.before, dec.value, release.before, release.value)
            == (0xB050, 0xB710, 0x19F8, 3, 2, 0x188, 0), "Late culling boundary")
    require([one(visits[i], 0x04B4B6, m+11).value for i, m, kind, _ in PRODUCERS if kind == 11]
            == [1, 1, 0], "Wrong spark subtype")
    require(visits[3162].index(one(visits[3162], 0x04B4A4, 0x1918)) <
            visits[3162].index(one(visits[3162], 0x02D92A, 0x18D8)), "Spark precedes release")
    for i in (2838, 2904, 3019, 3140):
        descriptors = [s for s in visits[i] if s.pc == 0x04D6CA]
        require(len(descriptors) == 1 and descriptors[0].value == 5, "Explosion subtype")
    for t, m, fx, fy in ((2838, 0x1978, 0x60, 0x70), (2841, 0x1998, 0, 0xE0),
                         (2904, 0x1978, 0x60, 0x70), (2904, 0x1998, 0, 0x20)):
        require(coordinates(scene.sample(t), m)[1::2] == [fx, fy], f"Earlier pair at {t}")
    dust = one(visits[2865], 0x02D7AB, 0x199F)
    require((dust.before, dust.value) == (0x8DA0, 0x8C20), "Earlier dust motion")
    for i, bases in ((2838, [0x18F8, 0x1918, 0x1938, 0x1958, 0x1978]),
                     (2904, [0x1878, 0x1958, 0x1978, 0x1998, 0x19B8]),
                     (3019, [0x1858, 0x1878, 0x1898, 0x1938, 0x1958]),
                     (3140, [0x1858, 0x1878, 0x1898, 0x18B8, 0x18D8])):
        require([(s.x, s.value) for s in visits[i] if s.pc in (0x02D9EB, 0x04D6BE)]
                == list(zip(bases, [43, 43, 43, 43, 2])), "Expected four shell pieces then one explosion")


class Trial:
    """Change one fraction at the scheduler wait and measure all low WRAM thereafter."""

    def __init__(self, scene, m, y):
        self.scene, self.m, self.y = scene, m, y

    def __len__(self):
        return len(self.scene)

    def sample(self, i):
        if i != 3165:
            return self.scene.sample(i)
        copy = bytearray(self.scene.sample(i))
        copy[self.m+7] = self.y
        return bytes(copy)

    def pad(self, i):
        return self.scene.pad(i)

    def check(self, p, t):
        low, original = p.low(), self.scene.sample(t)
        changed = [j for j, (a, b) in enumerate(zip(low, original, strict=True)) if a != b]
        expected = [self.m+7]
        if self.m == 0x1978 and t == 3168:
            expected.append(self.m+8)
        require(changed == expected, f"Unexpected effect of Y change at {t}")
        delta = 0x80 if self.m == 0x1978 else -0x40
        u24 = lambda r: word(r, self.m+8)*256 + r[self.m+7]
        require(u24(low) == u24(original)+delta, "Changed displacement")


def controls(image, scene):
    for m, y in ((0x1978, 0xA0), (0x1998, 0x70)):
        trial = Trial(scene, m, y)
        for i, p in replay_tasks(image, trial, 3166, 3170, vectors(FROST)):
            if i == 3166:
                require([p.trace[k-1] for k, pc in enumerate(p.trace) if pc == 0x02D9A8]
                        == list(range(0x01BDB0, 0x01BDC0, 4)), "Different producer calls")
            if m == 0x1978 and i == 3168:
                require(coordinates(p.low(), m)[2:] == [0x0487, 0x30]
                        and coordinates(scene.sample(i), m)[2:] == [0x0486, 0xB0], "Integer carry")


def replay(image, root, *, full):
    scene = load_scene(root, FROST)
    partial = dict(windows(image, scene))
    check(scene, partial)
    controls(image, scene)
    if full:
        live = dict(path(image, root, scene))
        require(all(live[i] == events for i, events in partial.items()), "Alternate wait differs")
        check(scene, live)


# Widths are bits on entry. Each label is a bus address in the headerless USA revision.
OPS = (
    (0x02D795, 16, 8, "STA $04", "X fraction and low integer byte"),
    (0x02D7AB, 16, 8, "STA $07", "Y fraction and low integer byte"),
    (0x02D92A, 16, 8, "STZ $00", "release the leading word only at this store"),
    (0x04D6B9, 8, 16, "INC $0000,X", "claim after four shell pieces"),
    (0x04D6BE, 8, 16, "STA $000A,X", "ID 02, selector 05 follows"),
    (0x04B4A9, 8, 16, "STA $000A,X", "player spark 0B"),
    (0x04B461, 8, 16, "STA $000A,X", "player dust 31"),
    (0x01BC17, 8, 8, "STA $01", "first parent changes from 06 to 0A"),
    (0x01BDB8, 8, 8, "JSL $02D9A8", "third spawn after BDB0 and BDB4, before BDBC"),
    (0x02D9B5, 8, 16, "JSL $02D859", "first zero word in the stride-32 pool"),
    (0x02D9BB, 8, 16, "INC $0A82", "count a successful claim"),
    (0x02D9D5, 8, 16, "STA $0000,X", "occupy with 01"),
    (0x02D9EB, 8, 16, "STA $000A,X", "ID 37"),
    (0x02D9F1, 8, 16, "STA $000B,X", "selector 0E"),
    (0x02DA05, 16, 16, "STA $0005,X", "parent integer X"),
    (0x02DA0A, 16, 16, "STA $0008,X", "parent integer Y"),
    (0x02FD3C, 8, 8, "STA $00", "initialize with 88"),
    (0x02FD92, 8, 16, "STA $0B", "slot parity mask 00 or 20"),
    (0x02FDC6, 8, 8, "JSL $02D58A", "test position before motion, C clear continues"),
    (0x02FDD2, 8, 8, "DEC $0A82", "ordinary out-of-range ID 37"),
)


def verify_rom(image):
    for pc, m, ix, op, _ in OPS:
        ins = fp.asm.decode(image, pc, m, ix)
        require(ins.mnemonic+" "+ins.operand == op, f"Unexpected instruction {pc:06X}")


def render():
    rows = []
    for i, base, t, kind, was, now, freed, old, x, y, fx, end in REUSE:
        rows.append(f"| {i} | {base:04X} | {t} / {kind:02X} | {was:04X} → {now:04X} | "
                    f"{freed} / {old:02X} | {x:04X}.{fx:02X}, {y:04X}.{now&255:02X} | {end or '>3258'} |")
    code = [f"{fp.asm.label(pc)}  {fp.asm.offset(pc):06X}  {m:2} {ix:2}  {op:13}  ; {note}"
            for pc, m, ix, op, note in OPS]
    return f"""# P02 / P04 · X3 USA · first different Frost Shield fraction

For ENG-20261231-01. At observation **3166**, compare slot **$1978**
in the [compiled recovery control](p02-frost-piece-host.md). Its Y
fraction is $20 on SNES and $A0 in that control. The first two
records agree. The fourth, $1998, also differs ($B0 versus $70).
These are two different histories of the effect pool.

At 2985 the shell piece with ID $2B, D=$1978, DBR=$06, M16/X8,
writes $1C00 → $2520 to $197F at 02:D7AB. This is the last writer
of that fraction before Frost. At 2986 the leading word becomes
zero. A player spark reuses it at **3034**. At 01:F5D9 and 01:F5DE
the spark replaces the integer coordinates $083C,$0525 with
$0838,$048F and keeps $60,$20. Its $0181 header clears in 3041.
The slot stays free through 3165. At **3166** the third child
of D=$10D8 changes the integers to $078C,$0490. It retains both
fractions. The parent's own $18,$A0 fractions cannot explain
the four different pairs. Motion starts one visit later.

## Which entries were available

* At 2838, after four $2B records at $18F8 through $1958,
  D=$0D58 reserves $1978 for $02/$05. X,Y fractions stay $60,$70.
  Dust takes $1998 in 2841 with $00,$E0, writing $8DA0 → $8C20
  to $199F on 2865. The explosion releases on 2860, dust on 2866.
  At 2904 shell pieces use $1878, $1958, $1978 and $1998, followed
  by an explosion at $19B8. The last two pieces start with
  $60,$70 and $00,$20 respectively. Check these before 3019.
* At 3019, four ID $2B writes use $1858, $1878, $1898 and $1938.
  D=$0D98 reserves $1958 for $02/$05 until 3041. The spark
  ($0B/$01) takes $1978 on 3034. Dust ($31) takes $1998 on
  3036 and $19B8 on 3040. The $1998 dust writes $8D30 → $8BB0
  on 3060. Its release is one visit later.
* At 3140 the four pieces use $1858 through $18B8. The same
  explosion producer occupies $18D8 through the start of 3162.
  Dust has already taken $18F8 on 3160. The spark at 3162
  claims $1918 **before** $18D8 is released. Dust then takes
  $18D8 on 3164 and $19B8 on 3168.
* The first dust releases $18F8 in 3185. The player claims it
  for $0B/$00 in 3187, with subtype zero at 04:B4B6. It stays
  occupied until 3204. $19B8 remains dust until 3193. These two
  occupied words explain the skips on 3191. $18D8 became free
  on 3189. The second parent, D=$1118, supplies $0770,$046D.

## Last writes before the two bursts

Here `integer.fraction` denotes two hexadecimal fields. The Y
store column covers +$07 and +$08. A later owner may change
the integer without touching the fractional byte. Release names
the observation in which the leading word clears. The final
column stops at the last observation of this check.

| Spawn | Slot | Motion / ID | Y store | Last release / ID | Free X,Y | Frost release |
|---:|---:|---:|---|---|---|---:|
{chr(10).join(rows)}

Both bursts use the first four free words of $1818..$1CF8.
$0A82 advances 0 → 4 and 4 → 8. At 3251 $19F8 still moves,
writing $B050 → $B710 at $19FF. Only at 3252 does 02:FDD2
decrement 3 → 2 before 02:D92A clears $0188. Visibility,
the count and the first different coordinate need separate tests.
The [shared handler](../native-code/x3/x3-pool-f527-36.md)
details the branches, including the parity-dependent display gate.

## Nearby controls

At the 3165 scheduler wait, change only $197F to $A0 in a private
memory copy. Across all 8,192 low WRAM bytes, only $197F differs on
3166 and 3167. On 3168 Y changes from $0486.B0 to $0487.30,
also changing $1980. Only $197F differs again on 3169 and 3170.
Separately replacing $199F by $70 changes only that byte over
the same five observations. These tests reproduce the first
integer carry. They do not identify every earlier host allocation
or prove agreement on the rest of the recording.

## Selected instructions

```text
Bus      File    M  X   Instruction
{chr(10).join(code)}
```

## Verification

From `tools/parity`, use `python -B native_x3_frost_reuse.py`
to check this page and `--write` to regenerate it. Set
`XSHARP_TEST_ROM_X3` for `--rom`. For `--windows` set
`XSHARP_TEST_X3_CAPTURES` to the private scene root as well.
This starts at two earlier waits, checks the recorded low WRAM,
and runs both one-byte controls. Use `--replay` to add an
uninterrupted run from pause through 3258 with all intervening
observations compared, including the long free interval for $19F8.
Run `python -B -m unittest test_x3_frost_reuse` for the regression
checks. No recording, register dump or state is part of this page.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--windows", action="store_true")
    parser.add_argument("--replay", action="store_true")
    parser.add_argument("--rom", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.rom or args.windows or args.replay:
        image = fp.asm.load_game("X3")
        verify_rom(image)
        if args.windows or args.replay:
            replay(image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"]), full=args.replay)
    fp.asm.verify({DEST.name+".md": render()}, DEST.parent, args.write)
    print("Checked the two Frost Shield allocations and their preceding owners.")


if __name__ == "__main__":
    main()
