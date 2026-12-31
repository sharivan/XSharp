"""B195. Physical OAM, player overlap and both high planes for $0B48 during the lift."""
from collections import Counter
from copy import deepcopy
from hashlib import sha256
import json
from pathlib import Path
from struct import pack
import sys
import unittest

import linux_x3_kaiser_display as display
import linux_x3_kaiser_live as live
import native_x3_kaiser_redirect as redirect
from test_x3_kaiser_engine_shots import resolve_pixels
from test_x3_kaiser_engine_trails import BASE, ROM, lifted_colors, paired

DEST = display.DEST.with_name("b195-kaiser-engine-particles.json")
PARTICLE = 0x0B48
SPANS = ((21, 21), (66, 70), (102, 105), (126, 131), (141, 144), (150, 154), (174, 184))


def measure(scene):
    from PIL import Image

    states, overlap, gauge, output = sha256(), sha256(), sha256(), sha256()
    windows, visible, contacts = [], Counter(), Counter()
    for t in range(1, 186):
        n = 6399+t
        command, dma = scene.active(n)
        _, oam, colors = scene.state(n)
        live.require(display.order.match(scene.image, command, oam), f"OAM transfer at {n}")
        group = [(a, k) for a, k in zip(command.actors, command.kinds, strict=True)
                 if PARTICLE <= a.owner < PARTICLE+12*32]
        if t < 21 or t == 185:
            live.require(not group, f"Unexpected particle at {t}")
            continue
        (charge, kind), = group
        live.require((charge.owner, kind, charge.queue) == (PARTICLE, 1, 2) and
                     charge.group in (111, 112) and 128 <= charge.pose < 150, f"Particle at {t}")
        states.update(pack("<HHBB", charge.x, charge.y, 22*(charge.group-111)+(charge.pose & 127),
                           (charge.attr >> 1) & 7))
        span = next((s for s in SPANS if s[0] <= t <= s[1]), None)
        if span is None:
            continue
        ports = scene.ports[dma]
        live.require(tuple(ports[k] for k in (0x2100, 0x2102, 0x2103, 0x2105, 0x212C, 0x212D, 0x2130, 0x2131))
                     == (15, 0, 0, 9, 19, 0, 0, 0), f"Display setup at {n}")
        if t == span[0]:
            hashes = {k: sha256() for k in ("coverage", "colors", "background", "foreground", "under", "over")}
        vram = scene.vram(n)
        owners = {item.entry.slot: item.owner for item in command.project(scene.image)}
        entries = display.unpack(oam)
        points = display.oam_points([e for e in entries if owners.get(e.slot) == PARTICLE], vram)
        hero = display.oam_points([e for e in entries if owners.get(e.slot) == redirect.HERO], vram, points)
        physical = display.oam_points(entries, vram, points)
        live.require(all(e.priority == 2 for e, _ in points.values()), f"Unexpected priority at {t}")
        live.require([(e.x, e.y, e.tile, e.attr, e.side) for e in entries[:5]] ==
                     [(8, y, tile, 52, 16) for y, tile in ((80, 134), (74, 128), (58, 130), (48, 130), (32, 132))],
                     f"Different player gauge at {t}")
        shared, hud = bytearray(256*224), bytearray(256*224)
        for (x, y), (winner, _) in physical.items():
            if (x, y) in hero:
                live.require(owners.get(winner.slot) == PARTICLE, f"Player covers charge at {t}")
                shared[256*y+x] = 1
                contacts[t] += 1
            elif winner.slot != points[x, y][0].slot:
                live.require(winner.slot < 5 and winner.slot not in owners, f"Unexpected cover at {t}")
                hud[256*y+x] = 1
        gauge.update(hud)
        overlap.update(shared)
        bg, fg = bytearray(256*224), bytearray(256*224)
        pixels, counts, _ = resolve_pixels(scene, n, dma, vram, entries, points, colors, owners,
                                          {PARTICLE: "charge"}, (bg, fg))
        visible.update(counts)
        mask, ink, planes = lifted_colors(pixels, colors, bg, fg)
        for digest, data in zip(hashes.values(), (mask, ink, *planes), strict=True):
            digest.update(data)
        # Take the final BGR555 words from the native display. These
        # include the gauge even where its OBJ3 covers a high tile.
        with Image.open(scene.folder/f"native-{n}.png") as image:
            frame = image.convert("RGB")
        result = bytearray(2*len(mask))
        for x, y in points:
            p = 2*(256*y+x)
            result[p:p+2] = pack("<H", 0x8000 | display.rgb5(frame.getpixel((x, y))))
        output.update(result)
        if t == span[1]:
            windows.append(dict(first=span[0], last=span[1], **{k: h.hexdigest().upper() for k, h in hashes.items()}))
    live.require(visible == Counter(charge=729, BG1H=182, BG2H=54, other=81), f"Changed coverage {visible}")
    live.require(sum(contacts.values()) == 122 and contacts[182] == contacts[183] == 3, f"Changed overlap {contacts}")
    return dict(states=states.hexdigest().upper(), overlap=overlap.hexdigest().upper(),
                gauge=gauge.hexdigest().upper(), output=output.hexdigest().upper(), windows=windows)


@unittest.skipUnless(BASE and ROM, "Requires both private lift runs and X3 USA")
class PhysicalCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene, _ = paired(Path(BASE))

    def test_display_and_contact_order(self):
        self.assertEqual(measure(self.scene), json.loads(DEST.read_text()))

    def test_wall_idle_and_first_jump(self):
        # The capture starts with 3 HP. Repeat the same input at 16 HP in a
        # private CPU copy to cover the ordinary idle loop and its blink.
        initial = redirect.prepare(self.scene)
        for hp in (3, 16):
            cpu = deepcopy(initial)
            if hp == 16:
                cpu.put(0x09FF, hp)
            probe = redirect.Observe(cpu)
            for t in range(1, 128):
                probe.step(t, 20, 205)
                if hp == 3:
                    for a in (0x09DA, 0x09DB, 0x09EB, 0x09EC, 0x09ED, 0x09EF, 0x0A28):
                        self.assertEqual(cpu.byte(a), self.scene.field(redirect.ROOT+t, a), (t, a))
                if t not in (35, 36, 44, 54, 64, 101, 103, 104, 114, 124, 125):
                    continue
                self.assertEqual(cpu.word(0x09DA), 0x0200)
                def pose(p):
                    return p.word(0x09EC), p.byte(0x09EF), p.byte(0x09EB)
                branch = deepcopy(cpu)
                jump = redirect.Observe(branch)
                # Request Jump on the next visit with Left and Fire held.
                jump.step(t+1, 145-t, 205)
                self.assertEqual(branch.word(0x09DA), 6)
                self.assertEqual(pose(branch), pose(cpu), (hp, t))
                jump.step(t+2, 145-t, 205)
                self.assertEqual((branch.word(0x09DA), pose(branch)), (0x0206, (0xCF03, 23, 3)))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        live.require(BASE and ROM, "Requires the private lift pair and X3 USA")
        DEST.write_text(json.dumps(measure(paired(Path(BASE))[0]), indent=2)+"\n")
    else:
        unittest.main()
