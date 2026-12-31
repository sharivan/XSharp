"""B355. Resolve every opaque debris point against OAM fetch and the three stage planes."""
from collections import Counter, defaultdict
import csv
from dataclasses import dataclass, field
from hashlib import sha256
from itertools import chain
from pathlib import Path

import linux_x3_carrier_map as extra
from linux_movie_audit import require
from linux_x2_water import rgb5, tile_pixel, u16
from native_obj_order import ink, mode1_winner, unpack
import native_x3_carrier_debris as crash
from native_x3_object_order import NMI, timeline


FIRST, LAST = 2359, 2430
DISPLAYS = range(FIRST, LAST+1)
REGS = (0x2100, 0x2102, 0x2103, 0x2105, 0x2109, 0x210C, 0x212C, 0x212D, 0x2130, 0x2131, 0x420C)
EVENTS = {
    "normal": "7ced4e37db3a995696d61c728475763650cbfda4e0e8f490a8fee873f111b67a",
    "held": "f5b95fcb26287fd5c8fe9f54d7b599dd25a27e06f536aeeaf8efd2906ebce385",
}
LOW = "783d4938a9443f1118a42e73301068a42381488307c697052eb85b5df9f1331a"
RGB = "7297bf9f8390310096a649bba5f5ff87dffbe3ee35a0ca5a7192bd4b972e6056"


def rows(path, start):
    with path.open(encoding="utf-8", newline="") as fd:
        head = next(fd)
        window = (line for line in fd if start <= int(line.partition(",")[0]) <= LAST)
        yield from csv.DictReader(chain([head], window))


def stream(root):
    """Pair actual packets with the next upload in each private run."""
    path = root/"events.csv"
    require(sha256(path.read_bytes()).hexdigest() == EVENTS[root.name], "Different callback stream")
    events = [{k: int(v) for k, v in r.items()} for r in rows(path, FIRST-1)]
    commands, uploads, ports = timeline(events)
    times = tuple(range(FIRST-1, LAST+1))
    require(tuple(c.start for c in commands) == tuple(c.returned for c in commands) ==
            tuple(e["frame"] for e in events if e["at"] == NMI) == uploads == times, "Different DMA linkage")
    shown = dict(zip(uploads[1:], commands[:-1], strict=True))
    require(crash.fingerprint({t-1: crash.observed(c) for t, c in shown.items()}) == crash.COMMAND_SHA,
            "Different command table")
    for t in DISPLAYS:
        suffix = (0x17, 0, 0x80, 0xA0, 0xC0) if t >= 2418 else (0x13, 0, 0, 0, 0)
        require(tuple(ports[t][a] for a in REGS) == (15, 0, 0, 1 if t == 2417 else 9, 10, 0, *suffix),
                f"Unexpected display setup at {t}")
    if root.name == "held":
        scroll = defaultdict(list)
        for e in events:
            if (a := e["at"] & 65535) in (0x2111, 0x2112):
                scroll[e["frame"], a].append(e["value"])
        require(all(scroll[t, a] == [0, 0] for t in DISPLAYS for a in (0x2111, 0x2112)), "Different BG3 scroll")
    return shown


def cutoffs(entries, y):
    """Evaluate an 8/16 OBJ line, preserving both object and tile order."""
    line = []
    for e in entries:
        if ((y-e.y) & 255) >= e.side:
            continue
        xs = tuple(x for x in range(e.x, e.x+e.side, 8) if e.x == -256 or -8 < x < 256)
        if xs:
            line.append((e.slot, xs))
    # None of the measured lines trips the 32-object limit.
    require(len(line) <= 32, f"Object range limit at {y}")
    available, dropped = 34, {}
    for slot, xs in reversed(line):
        if len(xs) > available:
            dropped[slot] = xs[available]
        available = max(0, available-len(xs))
    return len(line), sum(len(xs) for _, xs in line), dropped


def cell(vram, plane, x, y):
    """Return the high-priority bit and opaque CGRAM index, or zero for a hole."""
    if plane == 3:
        offset, base, bpp = 0x1000 + (y & 256)*8, 0, 2
    else:
        offset, base, bpp = (0x9000 + plane*4096) + (x & 256)*8, 0x2000, 4
    attr = u16(vram, offset + (y & 248)*8 + (x & 248)//4)
    dx, dy = (x & 7) ^ (7 if attr & 0x4000 else 0), (y & 7) ^ (7 if attr & 0x8000 else 0)
    pixel = tile_pixel(vram, base, attr & 1023, dx, dy, bpp)
    return bool(attr & 0x2000), ((attr >> 10 & 7) << bpp) + pixel if pixel else 0


def foreground(vram, t, x, y, top, obj):
    """On this interval $2131 selects only the backdrop or no math at all."""
    planes = {1: cell(vram, 1, x+2560, y+1025), 2: cell(vram, 2, x+768, y+1025)}
    if t >= 2418:
        planes[3] = cell(vram, 3, x, y+1)
    source = mode1_winner(1 if t == 2417 else 9, top, {n: p for n, (p, i) in planes.items() if i})
    return source, obj if source.startswith("OBJ") else planes[int(source[2])][1]


@dataclass
class Proof:
    counts: dict = field(default_factory=lambda: defaultdict(Counter))
    displayed: dict = field(default_factory=lambda: defaultdict(list))
    dropped: list = field(default_factory=list)
    uncovered: list = field(default_factory=list)
    sources: Counter = field(default_factory=Counter)
    blockers: Counter = field(default_factory=Counter)
    examples: dict = field(default_factory=dict)
    high: int = 0
    digest: str = ""

    def totals(self):
        return sum(self.counts.values(), Counter())


def frame(t, command, pieces, entries, colors, vram, screen, proof, digest):
    """A single display may have several masked attempts at the same coordinate."""
    owners = {p.entry.slot: p.owner for p in pieces}
    debris = {a.owner for a, _ in crash.observed(command)}
    slots = {slot: owner for slot, owner in owners.items() if owner in debris}
    require(all((entries[j].priority, entries[j].attr >> 1 & 7) == (2, 4) for j in slots),
            f"Debris attributes at {t}")
    proof.high = max(proof.high, command.reserve+len(pieces))
    for owner in debris:
        proof.counts[owner]["submitted"] += 1
    for owner in slots.values():
        proof.counts[owner]["parts"] += 1
    for owner in debris-set(slots.values()):
        proof.counts[owner]["clipped"] += 1
    seen, opaque = set(), set()
    for y in range(224):
        row = [e for e in entries if ((y-e.y) & 255) < e.side and (e.x+e.side > 0 or e.x == -256)]
        n, tiles, limits = cutoffs(row, y)
        if limits:
            require(all(owners.get(j) == 0x0CC8 for j in limits), "Different overflow owner")
            proof.dropped.append((t, y, n, tiles, tuple(limits.items())))
        if not any(e.slot in slots for e in row):
            continue
        shown = {}
        raw = {}
        for e in row:
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                i = ink(e, vram, x, y)
                if not i:
                    continue
                raw.setdefault(x, e.slot)
                if x >= limits.get(e.slot, 256):
                    require(e.slot not in slots, "Debris lost in fetch")
                    continue
                top, obj = shown.setdefault(x, (e, i))
                if e.slot not in slots:
                    continue
                owner = slots[e.slot]
                opaque.add(owner)
                c = proof.counts[owner]
                c["opaque"] += 1
                source, index = foreground(vram, t, x, y, top, obj)
                actual = rgb5(screen.getpixel((x, y)))
                expected = u16(colors, 2*index) & 32767
                require(actual == expected, f"Different {source} at {t}, {x},{y} for {owner:04X}")
                proof.sources[source] += 1
                if top.slot != e.slot:
                    blocker = owners.get(top.slot)
                    label = "self" if owner == blocker else "other" if blocker in debris else "older"
                    proof.blockers[blocker] += 1
                elif not source.startswith("OBJ"):
                    label = "covered"
                else:
                    label = "visible"
                    seen.add(owner)
                    if raw[x] != e.slot:
                        proof.uncovered.append((t, x, y, raw[x], e.slot, owner))
                c[label] += 1
                proof.examples.setdefault(label, (t, x, y, e.slot, owner, top.slot, i, source, index))
                digest.update(f"{t},{y},{x},{e.slot},{owner},{i},{top.slot},{source},{index},{label}\n".encode())
    for owner in set(slots.values())-seen:
        proof.counts[owner]["masked" if owner in opaque else "blank"] += 1
    for owner in seen:
        proof.displayed[owner].append(t)


def collect(directory, late, image):
    from PIL import Image

    root, supplement = Path(directory), Path(late)
    held, neutral = root/"held", root/"normal"
    shown = stream(held)
    require(shown == stream(neutral), "Different commands on held and neutral inputs")
    sets = [{int(r["frame"]): r for r in rows(p/"domains.csv", FIRST)} for p in (held, neutral)]
    proof = Proof()
    low_hash, rgb_hash, digest = sha256(), sha256(), sha256()
    extra_frames = []
    for t in DISPLAYS:
        low = (held/f"{t-1}-LOW.bin").read_bytes()
        low_hash.update(low)
        require(tuple(u16(low, k) for k in range(0xB5, 0xBD, 2)) == (2560, 1024, 768, 1024), "Different scroll")
        for domain in ("VRAM", "OAM", "CGRAM"):
            require(sets[0][t][domain] == sets[1][t][domain], f"Different {domain} at {t}")
        page = sets[0][t]["VRAM"]
        location = root/"trails"
        if page == extra.PAGE:
            location = supplement
            extra_frames.append(t)
        vram = (location / f"map-{page}.bin").read_bytes()
        require(len(vram) == 65536 and sha256(vram).hexdigest().upper() == page, f"Different VRAM at {t}")

        def same(domain):
            a, b = [(p/f"{t}-{domain}.bin").read_bytes() for p in (held, neutral)]
            require(a == b and sha256(a).hexdigest().upper() == sets[0][t][domain], f"Display {t} {domain}")
            return a

        oam, colors = same("OAM"), same("CGRAM")
        entries = unpack(oam)
        cmd = shown[t]
        parts = cmd.project(image)
        require(all(p.entry == entries[p.entry.slot] for p in parts) and
                all(e.y == 240 for e in entries[cmd.reserve+len(parts):]), f"Different transfer {t}")
        with Image.open(held/f"native-{t}.png") as a, Image.open(neutral/f"native-{t}.png") as b:
            screen = a.convert("RGB")
            data = screen.tobytes()
            require(screen.size == b.size == (256, 224) and b.convert("RGB").tobytes() == data, f"Different RGB {t}")
            rgb_hash.update(data)
        frame(t, cmd, parts, entries, colors, vram, screen, proof, digest)
    require((extra_frames, low_hash.hexdigest(), rgb_hash.hexdigest()) == ([2422, 2423, 2430], LOW, RGB),
            "Different supplemental page, WRAM or displayed frame")
    proof.digest = digest.hexdigest()
    return proof


DOC = crash.asm.ROOT/"docs/parity/cloud-reviews/b355-carrier-visibility.md"


def render(proof):
    total = proof.totals()
    exposures = sum(map(len, proof.displayed.values()))
    require(set(proof.displayed) == set(crash.CHILDREN) and
            (total["submitted"], total["parts"], total["opaque"], total["visible"], exposures) ==
            (468, 1905, 200278, 175782, 429), "Different totals")
    lines = []
    for owner in crash.CHILDREN:
        row, frames = proof.counts[owner], proof.displayed[owner]
        lines.append(f"| ${owner:04X} | {row['submitted']} | {row['parts']} | {row['clipped']} | "
                     f"{frames[0]}–{frames[-1]} | {len(frames)} | {row['opaque']} | "
                     f"{row['self']} | {row['other']} | {row['older']} | {row['covered']} | {row['visible']} |")
    return f"""# B355 · X3 carrier debris on the original display

All **15** debris owners become visible. The first appears at display
**2359**, the last disappears after **2428**. Two final requests reach
projection on 2430 without a visible pixel. The [CPU study](b355-carrier-debris.md)
tracks the last release through update 2435. Both private cold starts
match on all 72 RGB frames. This comparison resolves every opaque
debris candidate against the observed picture.

## Count from the command forward

At $03:8F70, the 468 submissions use queue 4, group $27 and the
retained actor attributes. Their first accepted output follows the
impact at 2357 by two displays. Each packet completes on the same
update and reaches OAM on the next one. The highest count including
the reserved prefix is **{proof.high}**, below the limit of 128.
None of these parts vanishes from a full packet.

Of the submissions, {total["clipped"]} leave no projected part. The
rest produce {total["parts"]:,} physical OAM entries. Of the 443
owner/display pairs with parts, {exposures} show at least one winning
point. Of the remaining 14 pairs, {total["blank"]} have no opaque point on
screen and {total["masked"]} lose all their opaque samples to coverage.
The span below runs from the first to the last visible display.
Internal gaps include the alternating visibility phase.

Requests counts submissions, Parts gives projected entries and Empty
counts submissions with zero projected entries. Seen counts distinct
visible displays.
Opaque counts nontransparent in-bounds samples, including coincident
parts. Self and Peer identify earlier opaque entries from the same
fragment or another fragment. Other includes earlier actors outside
the fifteen. BG1 counts remaining samples lost to the foreground.
Visible counts winning samples after these tests.

| Slot | Requests | Parts | Empty | Span | Seen | Opaque | Self | Peer | Other | BG1 | Visible |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}
| **All** | 468 | 1905 | 25 | 2359–2428 | 429 | 200278 | 1391 | 13461 | 7778 | 1866 | 175782 |

## Two boundaries for the renderer

The PPU evaluates nonrotated 8/16 objects in forward order and
fetches their tile columns in reverse object order. Use left to right
within each object. The three overflow lines in the [earlier flight
check](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/b355-aircraft-trails.md)
contain 21 evaluated objects each. On 2360 they request 36, 35 and
35 tile columns. Slots 22 and 17 belong to $0CC8. Losing their tiles
**exposes seven points of $1978** that the ordinary index comparison
would mask. No debris slot itself loses a fetched column.

| Display | Line | Dropped slot | First excluded X | Winning debris slot | Newly visible X |
| ---: | ---: | ---: | ---: | ---: | --- |
| 2360 | 150 | 22 | 126 | 62 | 137–140 |
| 2360 | 151 | 17 | 142 | 63 | 143 |
| 2360 | 152 | 17 | 142 | 63 | 142–143 |

The next independent check is at **2396 (240,184)**. Slot 48 from
$19B8 wins among objects with CGRAM index 193. High BG1 selects
index 119 over that priority-two OBJ. The 1,866 samples where BG1
wins belong to $1978, $1998 and $19B8. No other background wins a
debris comparison here.

## Conditions and limits

The source camera is (2560,1024). Low WRAM $B5–$BC gives matching
BG1 and BG2 scrolls of (2560,1024) and (768,1024). Use the preceding
update and add one to the visible row for background sampling.
OBJ priority is 2 and the palette is 4 for every debris part.
The display has $2105=09 through 2416 and 01 on 2417. Starting at
2418 it returns to 09, $212C changes from 13 to 17 and the zero-scroll
BG3 plane is enabled. $2131=A0 selects the backdrop. The comparison
needs no color arithmetic on these winning points. The tests check
the result at each relevant pixel and leave the rest of the frame
outside the layer model.

The engine check at `12d90e3ea87b48a14846a9298e24379a6834dbf2`
still finds the `CarrierBreak` flag at `X3IntroControl.cs` line 263.
The existing `X3IntroTrail` uses OBJ palette 5 for the diagonals.
Check the new debris separately with the palette, queue and priority
above. This report covers X3 USA and leaves the final XSharp render
comparison open.

## Private verification

Use the [cold-start directories](b355-carrier-debris.md#engine-handoff-and-verification).
For 69 of the displays, the exact VRAM page already exists under
`trails`. On 2422, 2423 and 2430 both original runs use the same
remaining page. A short independent cold start to 2422 stores this
one page under a new private directory. It matches the paired SHA-256
`{extra.PAGE}`.
BizHawk 2.11 ran muted on BSNESv115+ with Xvfb.
The log recorded two X11 BadMatch reports and zero Waterbox hash
mismatches. The Lua observer completed normally.

From `tools/parity`, use
`python -B linux_x3_carrier_map.py PRIVATE_DIR EMUHAWK_EXE X3_ROM CX4`.
Set `XSHARP_TEST_X3_CARRIER_MAP` to that new directory,
`XSHARP_TEST_X3_AIRCRAFT` to the parent of the earlier runs and
`XSHARP_TEST_ROM_X3` to the headerless USA image. Then run
`python -B -m unittest test_x3_carrier_visibility` or regenerate
with `python -B native_x3_carrier_visibility.py --write`.
Keep all captured inputs and outputs outside Git.

* SHA-256 of RGB bytes in display order, 2359–2430, for either input
  is `{RGB}`.
* SHA-256 of the comparison rows in display, Y, slot and X order
  is `{proof.digest}`. Each LF-terminated row contains the
  display, Y, X, slot, owner, candidate index, selected OBJ slot,
  winning layer, winning index and classification as comma-separated
  fields. No pixel data is stored in the report.
"""


def main():
    import argparse
    import os

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, default=os.getenv("XSHARP_TEST_X3_AIRCRAFT"))
    parser.add_argument("--late", type=Path, default=os.getenv("XSHARP_TEST_X3_CARRIER_MAP"))
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if not args.directory or not args.late:
        parser.error("Supply --directory and --late or the corresponding private test variables")
    output = render(collect(args.directory, args.late, crash.asm.load_game("X3")))
    if args.write:
        DOC.write_text(output, encoding="utf-8", newline="\n")
    elif output != DOC.read_text(encoding="utf-8"):
        raise SystemExit("Different carrier display accounting")


if __name__ == "__main__":
    main()
