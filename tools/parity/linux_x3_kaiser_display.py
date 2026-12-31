"""B195. Link observed BG2 writes, submitted records and the physical X3 output."""
import argparse
from bisect import bisect_left
from pathlib import Path
from collections import Counter, defaultdict
from dataclasses import dataclass
from struct import unpack_from

import annotated_routines as asm
import linux_x3_kaiser_live as audit
from linux_x3_kaiser_live import BODY, FIRST, PARTS, read, require
from linux_movie_audit import digest
from linux_probe_series import descriptor, lookup
from linux_x2_water import rgb5
from native_obj_order import ink, mode1_winner, row_budget, unpack
import native_x3_object_order as order

KAISER = (BODY, *PARTS)
KINDS = (0x085F, 0x0444, 0x0044, 0x0244)
BG2 = 0xB000


def word(data, p):
    return unpack_from("<H", data, p)[0]


def palette(data, index):
    return word(data, 2*index) & 0x7FFF


def scroll(values):
    require(len(values) == 2 and all(0 <= v <= 255 for v in values), "Expected two writes to a scroll latch")
    return values[0] | values[1] << 8


def owner(c):
    return tuple((a.owner, k, a.attr, a.pose & 127) for a, k in zip(c.actors, c.kinds, strict=True)
                 if a.owner in KAISER)


def oam_points(entries, vram, keep=None):
    """Use the first opaque physical OBJ, including slots outside the actor lists."""
    result = {}
    for e in entries:
        for dy in range(e.side):
            y = (e.y + dy) & 255
            if y >= 224:
                continue
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                key = x, y
                if key in result or (keep is not None and key not in keep):
                    continue
                if color := ink(e, vram, x, y):
                    result[key] = e, color
    return result


def high_page(vram):
    """Source coordinates on the one-screen BG2 page. Never treat tile zero as occupied."""
    require(len(vram) == 65536 and not any(vram[0x2000:0x2020]), "Unexpected BG2 character zero")
    tiles = []
    points = {}
    for i in range(1024):
        attr = word(vram, BG2 + 2*i)
        tile = attr & 1023
        if not tile:
            continue
        require((attr >> 10 & 15) == 13 and 299 <= tile <= 418, "Different occupied BG2 descriptor")
        x0, y0 = i%32*8, i//32*8
        tiles.append(tile)
        for y in range(y0, y0+8):
            for x in range(x0, x0+8):
                if color := lookup(vram, attr, x, y):
                    points[x, y] = color
    require(len(tiles) == 123 and set(tiles) == set(range(299, 419)), "Unexpected Kaiser map")
    return points


@dataclass(frozen=True)
class Display:
    n: int
    produced: int
    h: int
    v: int
    accepted: int
    skipped: int
    background: int
    colored: int
    shared: tuple
    hidden: int
    distinct: int
    witnesses: tuple
    earlier: tuple
    other: int


class Scene:
    def __init__(self, folder, raw, visits, image):
        self.folder = folder
        self.raw = raw
        self.image = image
        self.visits = visits
        self.last = FIRST + len(raw)//audit.SIZE - 1
        rows = list(audit.events(folder, max(self.last, audit.LAST)))
        self.commands, self.uploads, self.ports = order.timeline(rows)
        self.times = [c.returned for c in self.commands]
        self.writes = defaultdict(lambda: defaultdict(list))
        self.nmi = []
        self.config = []
        for e in rows:
            if e["at"] == order.NMI:
                self.nmi.append(e["frame"])
            if e["at"] not in audit.EXEC:
                self.writes[e["frame"]][e["at"] & 65535].append(e["value"])
                if e["at"] & 65535 == 0x2108:
                    self.config.append(e)

    def state(self, n):
        return audit.state(self.raw, n)

    def field(self, n, address, width=1, *, signed=False):
        return read(self.state(n)[0], address, width, signed=signed)

    def at(self, pc):
        return [r[0] for r in self.visits if r[1] == pc]

    def vram(self, n):
        return (self.folder/f"vram-{n}.bin").read_bytes()

    def active(self, n):
        """Use the last complete producer before the most recent DMA admission."""
        i = bisect_left(self.uploads, n+1) - 1
        require(i >= 0, f"No admitted OAM transfer at or before {n}")
        dma = self.uploads[i]
        j = bisect_left(self.times, dma) - 1
        require(j >= 0, f"No complete command before {dma}")
        return self.commands[j], dma

    def scrolls(self, n):
        return tuple(scroll(self.writes[n][r]) for r in range(0x210D, 0x2111))

    def display(self, n):
        """Cross-check all visible, opaque Kaiser map points, including prior physical objects."""
        from PIL import Image

        c, dma = self.active(n)
        _, oam, colors = self.state(n)
        vram = self.vram(n)
        # A held frame retains the scroll and mode from the last DMA.
        p = dict(self.ports[dma])
        for t in range(dma+1, n+1):
            require(not any(r in self.writes[t] for r in range(0x210D, 0x2111)), "Scroll during hold")
            p.update(self.ports[t])
        require(order.match(self.image, c, oam) and self.ports[dma][0x2102] == self.ports[dma][0x2103] == 0,
                f"Different OAM transfer at {n}")
        require(tuple(p[k] for k in (0x2100, 0x2105, 0x212C, 0x212D, 0x2130, 0x2131)) == (15, 9, 19, 0, 0, 0),
                f"Different display setup at {n}")
        fx, fy, h, v = self.scrolls(dma)
        owners = {part.entry.slot: part.owner for part in c.project(self.image)}
        entries = unpack(oam)
        source = high_page(vram)
        points = {((x-h) & 255, (y-v-1) & 255): i for (x, y), i in source.items() if (y-v-1) & 255 < 224}
        obj = oam_points(entries, vram, points)
        subset = [e for e in entries if owners.get(e.slot) in KAISER]
        isolated = oam_points(subset, vram, points)
        lines = {y for _, y in points}
        unsafe = {y for y in lines if any(v > lim for v, lim in zip(row_budget(entries, y), (32, 34)))}
        counts, shared, earlier = Counter(), Counter(), Counter()
        witnesses = {}
        with Image.open(self.folder/f"native-{n}.png") as image:
            frame = image.convert("RGB")
        for (x, y), bg in points.items():
            if y in unsafe:
                counts["skipped"] += 1
                continue
            kind = {2: True}
            indices = {"BG2H": bg}
            _, attr = descriptor(vram, 1, fx+x, fy+y+1)
            if color := lookup(vram, attr, fx+x, fy+y+1):
                kind[1] = bool(attr & 8192)
                indices["BG1H" if kind[1] else "BG1L"] = color
            sprite, index = obj.get((x, y), (None, None))
            who = None
            if sprite is not None:
                who = owners.get(sprite.slot)
                indices[f"OBJ{sprite.priority}"] = index
            winner = mode1_winner(p[0x2105], sprite, kind)
            observed = rgb5(frame.getpixel((x, y)))
            require(observed == palette(colors, indices[winner]),
                    f"Unexpected {winner} color at display {n}, point {x},{y}")
            counts["accepted"] += 1
            if winner == "BG2H":
                counts["background"] += 1
                counts["colored"] += bool(observed)
            if sprite is not None and who not in KAISER:
                counts["other"] += 1
                if (x, y) in isolated:
                    covered = owners[isolated[x, y][0].slot]
                    earlier[who or 0, covered] += 1
            if who in KAISER:
                shared[who] += 1
                different = palette(colors, index) != palette(colors, bg)
                if winner == "BG2H":
                    counts["hidden"] += 1
                    counts["distinct"] += different
                if different:
                    witnesses.setdefault(who, (who, x, y, sprite.slot, index, bg, winner))
        return Display(n, c.start, h, v-65536, counts["accepted"], counts["skipped"],
                       counts["background"], counts["colored"], tuple(shared[s] for s in KAISER),
                       counts["hidden"], counts["distinct"], tuple(sorted(witnesses.values())),
                       tuple(sorted(earlier.items())), counts["other"])


DEST = asm.ROOT / "docs/parity/cloud-reviews/b195-kaiser-display.md"
ENGINE = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
SAMPLE = (5597, 5598, 5599, 5600, 5601, 6027, 6028, 6034, 6035, 6347, 6350, 6417, 6501, 6542, 6543)
PRODUCTS = {
    "events.csv": "76DD5698268E5CBFDC2697EDF21E2FE0AE684065666F91337C0C04E93E69E368",
    "domains.csv": "1725C4B53CA7B1437DA3676DC20DCD70E4226FB02645848B7920ADE3C884F346",
    "input.csv": "47B5EE7C40FA2911B3AAB61CDF527E6592C48127E938F054B7101A515E7AA431",
    "low.bin": "5D1E5B82038E0C8A5BF81422774FB1A67A31D99B716890A839B8E1F1A4B393EB",
    "calls.csv": "D6645387B5D6B41F229766CD79A483AE08A251F94A6BF19E287957B7BBCF2604",
}


def wram_row(scene, n, offset):
    low = scene.state(n)[0]
    return bytes(read(low, offset+j) for j in range(32))


def find(start, end, predicate):
    return next((n for n in range(start, end+1) if predicate(n)), None)


def callbacks(scene):
    """Use actor and player clocks independently of screen publication."""
    trace = scene.visits
    require(scene.at(0x04CF38) == scene.at(0x04CF5C) == [4647], "Expected one positive Cap hit")
    require(trace[1][3:8] == (BODY, 0, 0x1118, 0x494, 0xA4)
            and trace[1][19:] == (32, 94, 0, 1975, 2731) and trace[2][19] == 1,
            "Different pre-contact column, flags or HP")
    ranges = {
        0x05979C: (5455, 5455), 0x0597C9: (5456, 5487), 0x0597F1: (5488, 5488),
        0x059948: (5489, 5506), 0x05998B: (5507, 5534), 0x059A26: (5536, 5536),
        0x059A6E: (5597, 5597), 0x059AE4: (6027, 6027), 0x059AF6: (6028, 6283),
        0x059B25: (6285, 6347),
    }
    for addr, (start, end) in ranges.items():
        expected = list(range(start, end+1, 2 if addr == 0x059B25 else 1))
        require(scene.at(addr) == expected, f"Changed visit sequence at {addr:06X}")
    for row in trace:
        if row[1] in ranges:
            require(row[3] == BODY and row[7] & 48 == 48, "Unexpected opening D, M or X")
    require(not scene.at(0x059E04) and not scene.at(0x059E1E), "Unexpected Kaiser defeat")
    require(all(scene.field(n, 0x1F1F, 2) == BODY and scene.field(n, BODY+12, 2) == 0xFA98
                for n in range(4088, 6548)), "Changed admitted actor or placement")
    require(scene.field(5487, BODY+10) == 94 and scene.field(5488, BODY+10, 2) == KINDS[0],
            "Cap did not become Kaiser")
    for n in range(5536, 6548):
        require(all(scene.field(n, s+10, 2) == k for s, k in zip(KAISER, KINDS, strict=True))
                and all(scene.field(n, s+62, 2) == BODY for s in PARTS), "Different part links")
        require((scene.field(n, BODY+54) & 1, scene.field(n, BODY+18)) ==
                ((1, 12) if n < 6027 else (0, 6)), "Changed owner hold or queue")
    require([scene.field(n, BODY+39) & 127 for n in scene.at(0x059B25)] == list(range(1, 33)),
            "Changed HP sequence")
    require(scene.field(6348, BODY+1) == 0 and scene.field(6349, BODY+1) == 2
            and scene.field(6546, 0x09FF) == 3 and scene.field(6547, 0x09FF) == 0
            and scene.field(6547, BODY+39) == 32, "Unexpected combat state")


def colors(scene):
    """Follow both copies and both physical rows. Count transparent entry zero separately."""
    target = asm.read(scene.image, 0x0CE4E8, 32)
    initial = asm.read(scene.image, 0x0CE40E, 32)
    require(all(word(initial, i) != word(target, i) for i in range(0, 32, 2)), "Palette control")
    require(wram_row(scene, 5455, 0x3A0) == target and wram_row(scene, 5454, 0x1CBE0) != target
            and wram_row(scene, 5534, 0x1C9E0) != target, "Unexpected pre-copy rows")
    for n in range(5455, 6349):
        require(wram_row(scene, n, 0x1CBE0) == target and wram_row(scene, n, 0x1C9E0) ==
                (bytes(32) if n < 5535 else target), "Different palette buffer")
    rows = []
    for shadow, offset, dark in ((0x3A0, 0xA0, 5485), (0x480, 0x180, 5636)):
        def load(n):
            return wram_row(scene, n, shadow)

        def physical(n):
            return scene.state(n)[-1][offset:offset+32]

        first = (find(dark-1, 6033, lambda n: not any(load(n)[2:])),
                 find(dark-1, 6033, lambda n: not any(physical(n)[2:])),
                 find(dark, 6040, lambda n: any(load(n)[2:])),
                 find(dark+1, 6040, lambda n: any(physical(n)[2:])),
                 find(6034, 6283, lambda n: load(n) == target),
                 find(6034, 6283, lambda n: physical(n) == target))
        require(first == (dark, dark+1, 6034, 6035, 6266, 6267), "Unexpected first color or blackout")
        require(all(load(n-1) == physical(n) for n in range(dark+1, 6349)),
                "Changed CGRAM upload timing")
        rows.append(first)
    return tuple(rows)


def commands(scene):
    """Require complete slot and queue agreement through combat, including the pause."""
    setups = [e for e in scene.config if e["frame"] <= 6547]
    require(len(setups) == 1 and tuple(setups[0][k] for k in ("frame", "at", "value", "v", "h", "pc")) ==
            (5597, 0x062108, 88, 260, 318, 0x059A71), "Unexpected BG2SC write")
    require([scene.scrolls(n)[2] for n in range(5597, 5602)] == [768, 752, 736, 720, 716],
            "Different scroll sequence")
    for n in range(5597, 6548):
        c, dma = scene.active(n)
        require(order.match(scene.image, c, scene.state(n)[1]), f"Physical transfer {n}")
        require(c.camera == (1792, 2560) and c.reserve == 24, "Different view or HUD")
        h, v = scene.scrolls(dma)[2:]
        require((h, v) == tuple(scene.field(dma-1, k, 2) for k in (0xB9, 0xBB)),
                "Port timing differs from the previous shadows")
        if n < 6028:
            require(not owner(c), "Early active body")
        else:
            require(tuple((s, k, attr) for s, k, attr, _ in owner(c)) ==
                    tuple(zip(KAISER, KINDS, (57, 57, 57, 41), strict=True)), "Different slots or priorities")
            require(all(a.queue == 6 for a in c.actors if a.owner in KAISER), "Unexpected actor list")
    require([c.start for c in scene.commands if 6348 <= c.start <= 6399] == [6348, 6398, 6399],
            "Unexpected producer during hold")
    require([n for n in scene.uploads if 6349 <= n <= 6399] == [6349, 6399], "Different hold range")
    for n in range(6349, 6399):
        require(scene.field(n, 0x09CC) == 162 and scene.field(n, 0x09DA, 2) == 0x0866
                and scene.active(n)[0].start == 6348, "Player or transfer advanced early")
    require((scene.field(6399, 0x09CC), scene.field(6399, 0x09DA, 2)) == (163, 0x0200),
            "Expected first released update")


def pages(scene):
    """Compare all 1024 descriptors to the worker and sample all the occupied points."""
    from native_resource_streams import probe

    worker, _ = probe("X3", scene.image, 0xC2)
    original = bytes(v for a, v in worker.writes if 0x7F0000 <= a < 0x7F8000)
    require(len(original) == 2048, "Different map resource")
    display = {}
    snapshots = sorted(int(p.stem[5:]) for p in scene.folder.glob("vram-*.bin"))
    for n in snapshots:
        vram = scene.vram(n)
        require((vram[BG2:BG2+2048] == original) == (n >= 5493), "Unexpected physical map")
        if 5597 <= n <= 6547:
            display[n] = scene.display(n)
    require(set(SAMPLE) <= display.keys() and all(d.accepted == 5822 and d.skipped == 0
                                                 for d in display.values()), "Missing opaque point")
    return display


def evidence(base):
    folder, raw, visits, pixels, warnings = audit.pairs(base)
    require(pixels == "a06060b63c4717d9cb6047af31636bec3e1d36b1add476bb6b1de4f8d895591f",
            "Unexpected RGBA sequence")
    for name, expected in PRODUCTS.items():
        require(digest(folder/name) == expected, f"Unexpected {name}")
    return Scene(folder, raw, visits, asm.load_game("X3")), pixels, warnings


def measure(scene):
    callbacks(scene)
    palette_rows = colors(scene)
    commands(scene)
    displays = pages(scene)
    require(len(displays) == 48, "Different number of observed displays")
    return palette_rows, displays


def render(pixels, palette_rows, displays):
    timeline = []
    for name, stamps in zip(("BG2 row 5", "OBJ row 4"), palette_rows, strict=True):
        timeline.append(f"| {name} | " + " | ".join(map(str, stamps)) + " |")
    rows = []
    for n in SAMPLE:
        r = displays[n]
        rows.append(f"| {r.n} | {r.produced} | {r.h},{r.v} | {r.background} | {r.colored} | "
                    f"{sum(r.shared)} | {r.hidden} | {r.distinct} |")
    return f"""# B195 · The first visible Kaiser body on X3 USA

ENG-20261229-16, R48. **Display 6035 is the first with color in
the replacement body.** Its horizontal scroll is 716 (204 modulo
256) and vertical scroll is −512. The map is already present at
5493, the page changes at 5597 and the four records first reach
physical OAM on 6028. A screenshot alone cannot separate these
events. The BG and OBJ colors at the overlap are still identical
when the fade first becomes visible.

## From Cap to the second map

This is a controlled private BSNESv115+ run. Keep display numbers
separate from the [isolated opening clock](b195-doppler-final.md).
Follow the [ascent](b194-doppler-ascent.md) from a cold start.
On display 828 at `$00:9ABC` set the stage, checkpoint and selector
bytes `$1FAE/$1FAF/$1FB5` to 13/1/0. Match the ascent's five memory
domains and all RGBA images through 4088. Advance each dialogue
by holding A while bit 7 of `$1F3F` is set. Tap Y on the 50th
display from Cap entering primary state 2 and every 15 displays
after that while in combat.

At display 4647 the ordinary shot in `$1118` reaches (1975,2731).
The CPU has already selected positive damage before the only HP
intervention. At `$04:CF38` (file `$024F38`) D=`$0D58`, X=`$1118`,
Y=`$0494`, P=`$A4` (A8, X/Y16). Column zero selects
`$06:E4A5+$0494 = $06:E939`. The observer records 32 HP and writes
1 to `$0D7F`. At `$04:CF5C` the recorded HP is 1. The game handles
the lethal response. This shortens Cap's fight. The collision,
linked allocations, scroll, palette and video output are untouched.

The owner `$1F1F=$0D58` and placement `$0D64=$FA98` persist from
4088 through 6547. At 5455 the [palette save](../native-code/x3/x3-shared-05979c.md)
widens A and X/Y with `REP #$30`. At `$05:97A8` (file `$0297A8`)
`MVN $00,$7F` copies 256 bytes, A=`$00FF`, from `$0300` to
`$7F:CB40`. The saved BG row 5 at `$7F:CBE0` matches **all 16
words** from the [ascent source](b195-kaiser-layers.md)
`$0C:E4E8`. The fade had changed this row after Cap's hit and
restored it before the save. The target `$7F:C9E0` is zero on
5455–5534 and equals the saved row on 5535–6348.

The slot becomes `$5F/08` at `$05:97F1` on 5488. Its first
`$05:9948` visit on 5489 requests selector `$DA`. At 5492 the
physical page still differs from the replacement. At 5493 all
1,024 words at VRAM byte `$B000` match the private expansion
of resource `$C2`, descriptor `$06:FAFC` (file `$037AFC`),
stream `$29:C989` (file `$14C989`). Every occupied cell in the
upper and lower sections is high BG2, palette 5. The 123 occupied
cells reference characters 299–418. Both sections share one
32×32 screen at VRAM word `$5800`.

## Selection, scroll and admission

All the following callbacks have D=`$0D58` with 8-bit A, X and Y.
The [opening](../native-code/x3/x3-shared-059948.md) requests the
parts at `$05:9A26` on 5536. The actor and link addresses in
submission order are `$0D58`, `$0D98`, `$0DD8`, `$0E18`. The
three children have IDs `$44/04`, `$44/00`, `$44/02`. Each
`+$3E` points back to `$0D58`. While bit 0 of `+$36` is set the
body has selector `+$12=$0C` and none of the four reach OAM.

```asm
05:9A6E  STA $2108    ; A=$58 selects the single page at $06:2108
05:9A71  LDA #$4C
05:9A73  STA $1EA2    ; $FF80 becomes $FF4C, high byte retained
05:9A76  LDA #$00
05:9A78  STA $1EA4    ; $F400 keeps its high byte
05:9ADA  DEC $39      ; after dialogue, count through zero to $FF
05:9ADC  BPL $9AF5    ; return while N is clear
05:9ADE  LDA #$06
05:9AE0  STA $03      ; palette convergence on later visits
05:9AE2  LDA #$01
05:9AE4  TRB $36      ; clear the child hold
05:9AE6  LDA #$06
05:9AE8  STA $12      ; queue 6 in this same actor pass
```

At 5597 the NMI writes `$210F` low/high `$00/$03` and `$2110`
`$00/$FE` at V=229. The direct `$2108` write at V=260, H=318
comes **after** those pairs. The new horizontal shadow `$B9`
is 752. Display 5598 is the first with that value on the port.
At 5601 the scroll has settled. With foreground (1792,2560),
`$00:E28E` adds half X to `$FF4C` modulo 65536. The map's occupied
columns project to [132,228). See [the camera and NMI instructions](b195-kaiser-layers.md)
at `$00:E118` and `$7E:20D2–20E3`.

On 6027 the child hold clears. `$03:8F70` records all four actors
in queue 6 with low attributes `$39/$39/$39/$29`. There are 24
reserved OAM entries. The first matching transfer at `$7E:2043`
is on 6028. Both palette rows remain black in physical CGRAM
through 6034. The following table uses all 16 words to establish
the final row match and excludes transparent entry zero from
the first black and first nonblack tests.

| Row | Black WRAM | Black CGRAM | First WRAM color | First CGRAM color | WRAM target | CGRAM target |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(timeline)}

WRAM rows `$03A0/$0480` correspond to CGRAM byte offsets
`$A0/$180`. `$05:9AF6` runs on 6028–6283. The HP writes at
`$05:9B25` occur every two displays on 6285–6347. The next
check sees 32 already stored. State 2 starts at 6349, **860**
displays after 5489. The isolated control reached it at visit
827 under different resource, dialog and palette grants.

## Physical priority and the delayed first movement

Each selected display uses the last complete producer admitted
by the OAM transfer. Every entry from that producer and the
hidden tail match physical OAM throughout 5597–6547. `$2102/03`
are zero on transfer. Compare screen (x,y) against BG2 source
(x+HOFS, y+VOFS+1) modulo 256. Count the first opaque physical
OBJ, including reserved slots, and check BG1, BG2 and OBJ
priority in mode `$09` with main mask `$13`, no subscreen and
no color math. The occupancy and tile reads use actual VRAM.
The script checks the winner's CGRAM value against the displayed
RGB at {len(displays)*5822:,} points across {len(displays)} sampled displays. All fit the
conservative per-line limits. This checks the resulting colors.
Equal-color ties alone give no evidence about which layer won.

`Shared` counts map points covered by one of the four actors
after first-object selection. `Hidden` counts those where high
BG2 wins, all from `$44/02`. `Distinct` requires different RGB
between that object and BG2. The two BG2 columns count all its
winning points and the subset with nonzero color.

| Display | Producer | HOFS,VOFS | BG2 | BG2 colored | Shared | Hidden | Distinct |
| ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(rows)}

On 6035 the earlier `$38/05` record at `$1898` covers 41 map
points, ten in front of `$44/02`. This explains the change
from [1,530 isolated intersections](b195-kaiser-occlusion.md)
to 1,520. At 6347, screen (140,96) has slot 84 from `$44/02`
with CGRAM index 207 behind BG2 index 90. At (163,93) slot 32
from the owner wins over BG2. On 6543 the shot in `$10D8`
precedes the last child at five points.

The last producer before the hold starts at 6348. No further
DMA admission occurs on 6350–6398. The clock `$09CC` stays 162,
the player action stays `$0866`, and the first new list starts at
6398 for display 6399. Then `$09CC` becomes 163 and the action
becomes `$0200`. Counting from the state change advances input
by 49 updates relative to [the isolated wall route](b195-kaiser-wall.md).
The unadjusted release at 6534 misses the body. X reaches zero HP
on 6547 with Kaiser still at 32. This run does not reach
`$05:9E04` or `$05:9E1E` and cannot date Kaiser's defeat.

## Engine checks and reproduction

At XSharp `{ENGINE[:9]}`, compare the
[hull camera](https://github.com/sharivan/XSharp/blob/{ENGINE}/XSharp.Bosses.X3/DopplerSigmaHull.cs#L14-L17)
with [the initial 76](https://github.com/sharivan/XSharp/blob/{ENGINE}/XSharp.Bosses.X3/Controllers/DopplerSigmaBattle.cs#L31).
Using 76 as the complete scroll shifts the page by 128 pixels.
The [builder](https://github.com/sharivan/XSharp/blob/{ENGINE}/build/StageEffectResources.targets#L574-L581)
uses `$0C:E40E`, which differs in all 16 words from the observed
target. [All three linked priorities](https://github.com/sharivan/XSharp/blob/{ENGINE}/XSharp.Bosses.X3/DopplerSigmaPart.cs#L26)
are 3 there. Check the two different-color points above after
fixing the page and palette. This is source inspection. No Windows
rendering or equivalent X1 or X2 scene is asserted.

Set `XSHARP_TEST_ROM_X3` to the private USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. From `tools/parity`
use a fresh private directory outside Git and the pinned Linux
BizHawk 2.11 installation.

```sh
python -B linux_x3_kaiser_live.py --base "$XSHARP_TEST_KAISER_LIVE" --capture \\
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B linux_x3_kaiser_display.py --base "$XSHARP_TEST_KAISER_LIVE"
```

Add `--write` to the second command to regenerate. The two fresh
starts use Xvfb, muted sound, 100% speed, no skipping, one normal
and one paused after each advance. All 7,501 RGBA images including
frame 0 and every WRAM, VRAM, CGRAM, OAM and APURAM digest match.
Both private runs logged two X11 BadMatch warnings and zero
Waterbox hash mismatches. The comparison pins 375 CPU callbacks,
89,123 device and submission rows, the input sequence, 63 VRAM
snapshots and the room samples. The ROM and CX4 files stay private.

- RGBA sequence SHA-256 `{pixels.upper()}`
- Domain CSV SHA-256 `{PRODUCTS["domains.csv"]}`
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    scene, pixels, warnings = evidence(args.base)
    report = render(pixels, *measure(scene))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Stale B195 display report")
    print("Matched both whole runs and the selected physical displays", warnings)


if __name__ == "__main__":
    main()
