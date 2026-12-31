"""B195. Rebuild the compact Kaiser layer controls for the packaged room."""
from hashlib import sha256
import json
import os
from pathlib import Path
from struct import pack
import sys
import unittest

import native_x3_kaiser_occlusion as source

DEST = source.DEST.with_name("b195-kaiser-engine-layers.json")
DEFEAT = DEST.with_name("b195-kaiser-engine-defeat.json")
# These combat producers have independent VRAM snapshots in the opening pair.
CAPTURED = (*range(18, 22), *range(102, 106), *range(126, 132), *range(141, 145))
# Include command changes, both 255/0 page seams and samples of each fall.
VISITS = sorted((*source.SAMPLES, *CAPTURED, 1, 2, 118, 119, 153, 154, 174, 235, 236, 237,
                 493, 494, 495, 593, 594, 645, 646, 666))


def project(image, machine, resources, visit):
    """Select the first opaque OBJ before comparing its priority with BG2."""
    sample = source.compare(image, machine, visit, resources)
    vram, valid, page = resources
    h, v = sample.scroll
    pixels = bytearray(256 * 224)
    for (u, w), color in page.items():
        x, y = (u - h) & 255, (w - v - 1) & 255
        if y < 224:
            pixels[256 * y + x] = color

    records = source.words(machine, 0x800, 0x802, 0x804, 0x806)
    actors = tuple(source.Submission(s, machine.byte(s + 18), machine.word(s + 5), machine.word(s + 8),
                                     machine.byte(s + 17), machine.byte(s + 22), machine.byte(s + 23),
                                     machine.byte(s + 24)) for s in records)
    _, placed = source.repack(image, actors, source.words(machine, 0x1E5D, 0x1E60))
    for (x, y), candidates in source.opaque_points(placed, vram, valid).items():
        actor, color = candidates[0]
        pos = y * 256 + x
        if not pixels[pos] or source.mode1_winner(9, actor.entry, {2: True}) != "BG2H":
            pixels[pos] = color
    # $1C is positive upwards, while the managed vertical speed grows downwards.
    return dict(visit=visit, action=machine.byte(source.BODY + 2), step=machine.byte(source.BODY + 3),
                x=sample.body[0], y=sample.body[1], fraction=machine.byte(source.BODY + 7),
                speed=-machine.word(source.BODY + 28) & 0xFFFF, h=h & 255, v=v & 255,
                poses=list(sample.poses), shared=sum(sample.shared), hidden=sample.hidden,
                indices=sha256(pixels).hexdigest().upper())


def controls():
    image = source.asm.load_game("X3")
    resources = source.layers(image)
    machine = source.room_start(image)
    if source.words(machine, 0x1E5D, 0x1E60, 0x1EA2, 0x1EA4) != (1792, 2560, 76, 0):
        raise ValueError("Unexpected camera or offsets at the isolated opening")
    # Match the original HalfX entrance that the isolated opening bypasses.
    for address, value in ((0x1E98, 0x0E01), (0x1E9D, 716), (0x1EA0, -512)):
        machine.put(address, value, 2)
    machine.put(0x1EA3, 0xFF)
    machine.put(0x1EA5, 0xF4)
    rows = []
    for t in range(VISITS[-1] + 1):
        if t:
            source.with_projectiles(machine, 827 + t)
        source.camera(machine)
        if t in VISITS:
            rows.append(project(image, machine, resources, t))
    # Color zero is transparent in the indexed sheet.
    palette = source.asm.read(image, 0x0CE4E8 + 2, 30)
    return dict(ascentRow=sha256(palette).hexdigest().upper(), samples=rows)


def physical_indices(entries, vram, h, v):
    import linux_x3_kaiser_display as display

    pixels = bytearray(256 * 224)
    for (u, w), color in display.high_page(vram).items():
        x, y = (u - h) & 255, (w - v - 1) & 255
        if y < 224:
            pixels[256 * y + x] = color
    for (x, y), (sprite, color) in display.oam_points(entries, vram).items():
        pos = 256 * y + x
        if not pixels[pos] or sprite.priority == 3:
            pixels[pos] = color
    return sha256(pixels).hexdigest().upper()


def defeat_colors():
    from managed_x3_sigma_exit import worker

    rows = worker(source.asm.load_game("X3"))
    ranges = (153, 248, 316, 522, 643, 673, 674, 703)
    out = []
    for first, end in zip(ranges, ranges[1:]):
        sample = dict(first=first, last=end - 1)
        # BG2 and the four OBJ4 draws leave the command list at t643.
        banks = ("tile", "armor", "effects") if first < 643 else ("effects",)
        for bank in banks:
            raw = b"".join(pack("<15H", *getattr(rows[t], bank)) for t in range(first, end))
            sample[bank] = sha256(raw).hexdigest().upper()
        out.append(sample)
    return out


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class KaiserEngineLayers(unittest.TestCase):
    def test_both_traversals_and_palette_source(self):
        data = controls()
        self.assertEqual(json.loads(DEST.read_text(encoding="utf-8")), data)
        rows = {s["visit"]: s for s in data["samples"]}
        self.assertEqual([rows[t]["h"] for t in (118, 119, 593, 594)], [255, 0, 0, 255])
        self.assertEqual([rows[t]["hidden"] for t in (151, 152, 643, 644)], [155, 185, 185, 155])
        self.assertEqual((rows[0]["h"], rows[0]["shared"], rows[0]["hidden"]), (204, 1530, 155))
        self.assertEqual(rows[0]["indices"], rows[667]["indices"])
        for start in (152, 644):
            self.assertEqual([rows[start + i]["speed"] for i in (0, 1, 2, 22, 23)], [0, 64, 128, 1408, 1472])

    def test_three_defeat_banks_through_both_waits(self):
        self.assertEqual(defeat_colors(), json.loads(DEFEAT.read_text(encoding="utf-8")))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_KAISER_LIVE"), "Requires both private opening runs")
    def test_captured_page_and_physical_oam_at_the_same_coordinates(self):
        import linux_x3_kaiser_display as display

        scene, _, _ = display.evidence(Path(os.environ["XSHARP_TEST_KAISER_LIVE"]))
        data = json.loads(DEST.read_text(encoding="utf-8"))
        rows = {s["visit"]: s for s in data["samples"]}
        # A held OAM list remains displayed through 6398. After the
        # resumption, producer 6399 is the first command after t0.
        cases = [(6347, 0), (6350, 0)]
        for path in sorted(scene.folder.glob("vram-*.bin")):
            n = int(path.stem[5:])
            if 6400 <= n <= 6547:
                command, dma = scene.active(n)
                self.assertEqual((command.start, dma), (n - 1, n))
                cases.append((n, command.start - 6398))
        self.assertEqual(sorted(t for _, t in cases), [0, 0, *CAPTURED])
        for n, visit in cases:
            with self.subTest(display=n, visit=visit):
                command, dma = scene.active(n)
                _, oam, colors = scene.state(n)
                self.assertTrue(display.order.match(scene.image, command, oam))
                for start in (0xA0, 0x180):
                    self.assertEqual(sha256(colors[start + 2:start + 32]).hexdigest().upper(), data["ascentRow"])
                sample = rows[visit]
                self.assertEqual([actor[-1] for actor in display.owner(command)], sample["poses"])
                slots = {part.entry.slot for part in command.project(scene.image) if part.owner in display.KAISER}
                entries = [e for e in display.unpack(oam) if e.slot in slots]
                vram = scene.vram(n)
                h, v = scene.scrolls(dma)[2:]
                self.assertEqual((h & 255, v & 255), (sample["h"], sample["v"]))
                self.assertEqual(physical_indices(entries, vram, h, v), sample["indices"])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_KAISER_CONTROLS"), "Requires the private early wall pair")
    def test_landing_draw_survives_until_the_last_enabled_defeat_display(self):
        import linux_x3_kaiser_display as display
        import linux_x3_kaiser_exit as late
        from managed_x3_kaiser_projection import START, END, setup, snapshots

        scene, _, _ = late.read(Path(os.environ["XSHARP_TEST_KAISER_CONTROLS"]), "lift")
        clock = late.Clock(scene, 0x5F)
        self.assertEqual(late.palette_clock(clock), ((6743, 6873, 7439, 7441, 7469), 727))
        rows = json.loads(DEST.read_text(encoding="utf-8"))["samples"]
        landing = next(r for r in rows if r["visit"] == 175)
        starts = {cmd.start: i - clock.origin for i, cmd in enumerate(scene.commands)}
        domains, blobs = snapshots(scene)
        seen, pages, indices = [], {}, {}
        for n in range(START, END + 1):
            cmd, dma = scene.active(n)
            t = starts[cmd.start]
            seen.append(t)
            key = domains[n][2]
            # Check every admitted transfer, held display and full VRAM
            # digest before reusing a projection with identical inputs.
            owners, oam, _, _ = setup(scene, n, t, cmd, dma, blobs[key], pages)
            self.assertEqual([o[-1] for o in display.owner(cmd)], landing["poses"], n)
            entries = tuple(e for e in oam if owners.get(e.slot) in display.KAISER)
            h, v = scene.scrolls(dma)[2:]
            self.assertEqual((h & 255, v & 255), (landing["h"], landing["v"]), n)
            signature = key, entries, h, v
            if signature not in indices:
                indices[signature] = physical_indices(entries, blobs[key], h, v)
            self.assertEqual(indices[signature], landing["indices"], n)
        self.assertEqual(len(seen), 589)
        self.assertEqual(list(dict.fromkeys(seen)), list(range(153, 643)))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write-defeat"]:
        DEFEAT.write_text(json.dumps(defeat_colors(), indent=2) + "\n", encoding="utf-8")
    elif sys.argv[1:] == ["--write"]:
        result = controls()
        rows = ",\n    ".join(map(json.dumps, result["samples"]))
        DEST.write_text('{\n  "ascentRow": "' + result["ascentRow"] + '",\n  "samples": [\n    '
                        + rows + '\n  ]\n}\n', encoding="utf-8")
    else:
        unittest.main()
