"""B195. The charged shot, its trailing objects and the fatal Kaiser contact."""
from dataclasses import replace
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

import linux_x3_kaiser_display as display
import linux_x3_kaiser_exit as exit_study
import linux_x3_kaiser_live as live
import linux_x3_kaiser_release as release
import native_x3_kaiser_redirect as redirect

BASE = os.getenv("XSHARP_TEST_KAISER_TRAILS")
ROM = os.getenv("XSHARP_TEST_ROM_X3")
LIFT = release.TRIALS["lift"]
EXTRA = frozenset(range(6578, 6651))
START, SIZE = 0x1818, 40 * 32
RETENTION = SIZE + 128
DEST = display.DEST.with_name("b195-kaiser-engine-trails.json")


def observer(folder, mode):
    code = LIFT.observer(folder, mode)
    for old, new in (
        (' local combat,hit={},{}', ' local trails=assert(io.open(out.."trails.bin","wb"))\n local combat,hit={},{}'),
        ('   if states[n] then',
         '   keep(trails,"WRAM",0x1818,1280)\n   keep(trails,"WRAM",0x10D8,64)\n'
         '   keep(trails,"WRAM",0x1358,64)\n   if states[n] or n>=6578 and n<=6650 then'),
        (' input:close()', ' trails:close()\n input:close()')
    ):
        live.require(code.count(old) == 1, "Changed lift observer")
        code = code.replace(old, new)
    return code


TRIAL = replace(LIFT, snapshots=LIFT.snapshots | EXTRA, observer=observer)


class Observer(unittest.TestCase):
    def test_only_add_small_objects_and_the_two_projectiles(self):
        with TemporaryDirectory() as root:
            folder = Path(root)
            for mode in live.MODES:
                source = observer(folder, mode)
                code = "\n".join(line for line in source.split("\n") if "trails" not in line)
                self.assertEqual(code.replace(" or n>=6578 and n<=6650", ""), LIFT.observer(folder, mode))


def paired(base):
    folder, raw, visits, pixels, warnings = live.pairs(base, TRIAL)
    hashes = (pixels, *(display.digest(folder/name) for name in live.PRODUCTS))
    live.require(hashes == exit_study.HASHES["lift"], "Changed lift execution")
    live.require(all(row["waterboxHashMismatch"] == 0 for row in warnings), "Changed core")
    small = (folder/"trails.bin").read_bytes()
    live.require(len(small) == RETENTION*(TRIAL.last-live.FIRST+1), "Incomplete slot history")
    live.require(small == (base/live.MODES[1]/"trails.bin").read_bytes(), "Different slot histories")
    return display.Scene(folder, raw, visits, display.asm.load_game("X3")), small


def objects(command):
    labels = {}
    for actor, kind in zip(command.actors, command.kinds, strict=True):
        owner = actor.owner
        if owner == redirect.HERO:
            labels[owner] = "player"
        elif owner == redirect.SHOT:
            labels[owner] = "missile"
        elif owner == redirect.WEAPON:
            labels[owner] = "buster"
        elif START <= owner < START+SIZE:
            if kind & 255 == 0x34:
                labels[owner] = "trail"
            elif kind == 0x0502 and owner == 0x18B8:
                labels[owner] = "impact"
    return labels


def physical(scene, n):
    from collections import Counter
    from test_x3_kaiser_engine_shots import check_player_source, resolve_pixels

    command, dma = scene.active(n)
    _, oam, colors = scene.state(n)
    vram = scene.vram(n)
    ports = scene.ports[dma]
    live.require(display.order.match(scene.image, command, oam) and ports[0x2102] == ports[0x2103] == 0, f"OAM at {n}")
    live.require(tuple(ports[k] for k in (0x2100, 0x2105, 0x212C, 0x212D, 0x2130, 0x2131)) == (15, 9, 19, 0, 0, 0),
                 f"Display setup at {n}")
    hero, = (a for a in command.actors if a.owner == redirect.HERO)
    check_player_source(scene, vram, hero.pose & 127)
    labels = objects(command)
    owners = {item.entry.slot:item.owner for item in command.project(scene.image)}
    entries = display.unpack(oam)
    points = display.oam_points([e for e in entries if owners.get(e.slot) in labels], vram)
    hidden = Counter()
    for actor, kind in labels.items():
        for p in display.oam_points([e for e in entries if owners.get(e.slot) == actor], vram):
            winner = owners[points[p][0].slot]
            if actor != winner:
                hidden[kind, labels[winner]] += 1
    bg, fg = bytearray(256*224), bytearray(256*224)
    pixels, counts, palette = resolve_pixels(scene, n, dma, vram, entries, points, colors, owners, labels, (bg, fg))
    mask, ink, planes = lifted_colors(pixels, palette, bg, fg)
    return mask, ink, counts, hidden, planes


def lifted_colors(pixels, palette, bg, fg):
    under, over = bytearray(len(pixels)*2), bytearray(len(pixels)*2)
    ink = bytearray(len(pixels)*2)
    for p, index in enumerate(pixels):
        if index:
            ink[2*p:2*p+2] = (0x8000 | display.palette(palette, index)).to_bytes(2, "little")
            under[2*p:2*p+2] = (0x8000 | display.palette(palette, bg[p] or index)).to_bytes(2, "little")
            over[2*p:2*p+2] = (0x8000 | display.palette(palette, fg[p] or bg[p] or index)).to_bytes(2, "little")
    return bytes(int(bool(i)) for i in pixels), ink, (bg, fg, under, over)


def record(small, n, address):
    offset = {redirect.WEAPON: SIZE, redirect.SHOT: SIZE+64}.get(address, address-START)
    start = (n-live.FIRST)*RETENTION+offset
    return small[start:start+32]


def check_lift_lights(scene, small):
    # Palette $4B targets CGRAM $1D..1F. The shorter first-form fight
    # changes its local phase at the handoff, independently of the boss.
    colors = (0x10, 0x0A, 0x17)
    for t in range(226):
        producer = 6398+t+(t >= 192)
        slot = record(small, producer, 0x1838)
        frame = (1+(t+3)//6)%3
        live.require((display.word(slot, 10), slot[15], slot[24]) == (0x4B33, 0x3A, 3),
                     f"Different floor program at {t}")
        live.require((display.word(slot, 20), slot[19]) == (0x8719+3*frame, 6-(t+3)%6),
                     f"Different floor timer at {t}")
        palette = scene.state(6398+t+1+(t >= 191))[2]
        live.require(tuple(display.palette(palette, 29+i) for i in range(3)) == colors[frame:]+colors[:frame],
                     f"Different floor colors at {t}")


def trail_windows(scene, small):
    from collections import Counter

    check_lift_lights(scene, small)
    origin = 6398
    slots = range(START, START+12*32, 32)
    initial = [record(small, origin, a) for a in slots]
    planes = {"player": ("fixed", 0x62), "missile": (4, 0x39), "impact": (0, 0x24),
              "buster": (0, 0x66), "trail": (2, 0x66)}
    live.require([display.word(r, 10) for r in initial[:4]] == [0x4C33, 0x4B33, 0x4E33, 0x4D33],
                 "Different palette animations")
    live.require([display.word(r, 0) for r in initial[4:]] == [0]*8 and
                 [(r[4], r[7]) for r in initial[4:]] ==
                 [(32, 88), (128, 88), (160, 208), (64, 64), (224, 64), (224, 128), (64, 192), (128, 0)],
                 "Different effect fractions")
    gun = record(small, origin, redirect.WEAPON)
    live.require((display.word(gun, 0), gun[4], gun[7]) == (0, 128, 0), "Different gun history")
    windows = []
    visible, overlaps = Counter(), Counter()
    emitted = {}
    for first, last in ((182, 183), (184, 185), (186, 188), (189, 190), (191, 192), (193, 212), (213, 216), (217, 218), (219, 225)):
        coverage, colors = sha256(), sha256()
        planes_hash = {k: sha256() for k in ("background", "foreground", "under", "over")}
        for t in range(first, last+1):
            n = origin+t+1+(t >= 191)
            c, dma = scene.active(n)
            live.require((c.start, dma) == (origin+t+(t >= 192), n), f"Unexpected transfer at {t}")
            labels = objects(c)
            for a, k in zip(c.actors, c.kinds, strict=True):
                if a.owner not in labels:
                    continue
                live.require((a.queue, a.attr) == planes[labels[a.owner]], f"Changed list or palette at {t}")
                if a.owner == redirect.HERO:
                    pose = 26 if t <= 184 else 35 if t == 185 else 36 if t <= 190 else 27 if t <= 218 else 0
                    live.require(a.pose & 127 == pose, f"Different player pose at {t}")
                    continue
                row = record(small, c.start, a.owner)
                live.require(row[0] and (display.word(row, 10), row[17], row[18], row[23]&127,
                                         display.word(row, 5), display.word(row, 8)) ==
                             (k, a.attr, a.queue, a.pose&127, a.x, a.y), f"Unexpected actor at {t}, {a.owner:04X}")
                if labels[a.owner] == "trail":
                    live.require(display.word(row, 12) == redirect.WEAPON, f"Different owner at {t}")
                    emitted.setdefault(k >> 8, (t, a.owner, row[4], row[7]))
            mask, ink, counts, hidden, maps = physical(scene, n)
            for digest, data in zip(planes_hash.values(), maps, strict=True):
                digest.update(data)
            coverage.update(mask)
            colors.update(ink)
            visible.update(counts)
            overlaps.update(hidden)
            if t == 190:
                # The NMI at 6590 keeps the preceding DMA. The CPU has
                # already submitted the next command at that display.
                live.require(scene.active(n+1) == (c, dma) and physical(scene, n+1) == (mask, ink, counts, hidden, maps),
                             "Changed held display")
        windows.append(dict(first=first, last=last, coverage=coverage.hexdigest().upper(), colors=colors.hexdigest().upper(),
                            **{k: h.hexdigest().upper() for k, h in planes_hash.items()}))
    live.require(visible == Counter(player=21829, buster=13120, impact=6793, BG2H=5787, BG1H=4922,
                                    trail=1482, missile=1692, other=6), f"Changed physical coverage: {visible}")
    live.require(overlaps == Counter({("player", "buster"): 496, ("trail", "buster"): 348, ("player", "impact"): 138}),
                 f"Changed OAM overlap: {overlaps}")
    births = [(0x1898, 248, 88), (0x18D8, 120, 208), (0x18F8, 24, 64), (0x1918, 184, 64),
              (0x1938, 184, 128), (0x1958, 24, 192), (0x1978, 88, 0), (0x18B8, 88, 88)]
    live.require(emitted == {i: (189+4*i, *birth) for i, birth in enumerate(births)}, f"Different slots: {emitted}")
    from test_x3_kaiser_engine_shots import contact_layers
    return dict(windows=windows, layers=contact_layers(scene, [(n, False) for n in (6583, 6584, 6585, 6591)]))


@unittest.skipUnless(BASE and ROM, "Requires both private lift runs and X3 USA")
class PhysicalTrails(unittest.TestCase):
    def test_physical_composition(self):
        self.assertEqual(trail_windows(*paired(Path(BASE))), json.loads(DEST.read_text()))


if __name__ == "__main__":
    if "--capture" in sys.argv:
        live.main(TRIAL)
    elif sys.argv[1:] == ["--write"]:
        live.require(BASE and ROM, "Requires the private lift pair and X3 USA")
        DEST.write_text(json.dumps(trail_windows(*paired(Path(BASE))), indent=2)+"\n")
    else:
        unittest.main()
