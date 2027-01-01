"""P02: bind CPU submissions to OAM and the corresponding displayed RGB samples."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import linux_movie_audit as audit
from linux_x3_frost_video import LAST, SCREENS, TASKS
from linux_x3_tunnel import object_bounds, object_colors, stage_cell, visible_objects, visible_source
from native_x3_catfish_scenes import FROST, SCENES, word
from test_x3_frost_live_order import prefixes

VIDEO = os.environ.get("XSHARP_TEST_X3_FROST_VIDEO")
CLOCK = os.environ.get("XSHARP_TEST_X3_CLOCK")


def parts(oam):
    for i in range(128):
        x, y, size = object_bounds(oam, i)
        tile, flags = oam[i * 4 + 2:i * 4 + 4]
        yield x, y, tile + 256 * (flags & 1), flags, size


def channels(color):
    return tuple(color >> shift & 31 for shift in (0, 5, 10))


def selected(memory):
    """Only the three kinds that differ from a one-to-one living sprite list."""
    submissions = [word(memory, 0x700 + 64 * group + 2 * n)
                   for group in range(6) for n in range(memory[0xE8 + group])]
    for slot in submissions:
        if (slot >= 0x1818 and memory[slot + 10] == 0x32 or
                slot == 0x10D8 and submissions.count(slot) == 2 or
                slot == 0x1418 and not memory[slot]):
            yield slot


def assembly(memory, slot):
    x = word(memory, slot + 5) - word(memory, 0x1E5D)
    y = word(memory, slot + 8) - word(memory, 0x1E60)
    flags, sheet, pose = memory[slot + 17], memory[slot + 22], memory[slot + 23] & 127
    if slot == 0x10D8 and (sheet, pose) == (0x10, 41):
        offsets = [(-18, 18), (18, 18), (-18, -18), (18, -18), (24, 0), (-24, 0), (0, 24), (0, -24)]
        return [(x + (-u if flags & 64 else u) - 4, y + v - 4, 0x30, flags, 8) for u, v in offsets]
    if slot == 0x1418 and (sheet, pose) == (0x20, 11):
        return [(x - 8, y - 8, 0x182, flags, 16)]
    if slot >= 0x1818 and (sheet, pose) == (0x3A, 8):
        return [((x - 4 + 256) % 512 - 256, y - 4, 0x3E, flags, 8)]
    raise ValueError("Unexpected OBJ assembly")


def match(memory, slots, objects):
    cursor = 16  # first gameplay OBJ
    targets = {}
    for slot in slots:
        shape = assembly(memory, slot)
        start = next(i for i in range(cursor, 129 - len(shape)) if objects[i:i + len(shape)] == shape)
        kind = "trail" if slot >= 0x1818 else "spark" if slot == 0x1418 else "shield" if not targets else "repeat"
        if kind == "repeat":
            audit.require(start == cursor, "Nonadjacent shield copy")
        cursor = start + len(shape)
        for i in range(start, cursor):
            targets[i] = kind
    return targets


class FrostVideo(unittest.TestCase):
    def test_signed_x_large_size_bank_and_flips(self):
        oam, vram, palette = bytearray(544), bytearray(65536), bytearray(512)
        oam[4:8] = bytes([255, 1, 15, 0xC5])
        oam[512] = 3 << 2
        part = list(parts(oam))[1]
        self.assertEqual(part, (-1, 1, 271, 0xC5, 16))
        # Lower right tile wraps the column without carrying into the row.
        vram[0xC000 + 32 * 272 + 17] = 128
        palette[336:338] = bytes([0x1F, 0x7C])
        self.assertEqual(object_colors(vram, oam, palette, (1,), 0, 2), {(6, 8): 0x7C1F})

    @unittest.skipUnless(VIDEO and CLOCK, "Set XSHARP_TEST_X3_FROST_VIDEO and XSHARP_TEST_X3_CLOCK")
    def test_paired_buffers_and_queued_effects(self):
        from PIL import Image

        folders = [(Path(VIDEO) / mode, mode) for mode in ("normal", "paused-a")]
        first, second = audit.read_runs(folders, "X3", LAST, visits=LAST + 1)
        audit.compare(first, second, "paused-a")
        self.assertEqual(first["movie"].lower(), SCENES[FROST][2])
        self.assertEqual(set(first["dimensions"]), {(256, 224)})
        self.assertEqual(sha256("".join(first["pixels"]).encode()).hexdigest(),
                         "a81991e224b08fa0b4c1b326c9f86d51903bfbd1b556188939a7bfb627ee9779")
        folder = folders[0][0]
        buffers = {}
        for i in SCREENS:
            raw = (folder / f"video-{i}.bin").read_bytes()
            self.assertEqual(len(raw), 66592)
            self.assertEqual(raw, (folders[1][0] / f"video-{i}.bin").read_bytes())
            chunks = raw[:544], raw[544:1056], raw[1056:]
            for domain, chunk in zip(("OAM:544", "CGRAM:512", "VRAM:65536"), chunks, strict=True):
                self.assertEqual(sha256(chunk).hexdigest().upper(), first["rows"][i][first["fields"].index(domain)])
            buffers[i] = chunks

        with Image.open(audit.ROOT / "XSharp/Assets/Sprites/X/Weapons.png") as image:
            atlas = image.convert("RGBA")
        counts, colors, other, tasks = Counter(), Counter(), [], []
        trails, isolated = sha256(), {}
        for t, memory in prefixes(Path(CLOCK) / FROST):
            slots = list(selected(memory))
            if not slots:
                continue
            tasks.append(t)
            oam, cgram, vram = buffers[t + 1]
            objects = list(parts(oam))
            targets = match(memory, slots, objects)
            owners = visible_objects(vram, oam, cgram)
            sx, sy, bx, by = (word(memory, a) for a in range(0xB5, 0xBD, 2))
            with Image.open(folder / f"native-{t+1}.png") as native:
                rgb = native.convert("RGB")
            # A second pass isolates the reviewed effects in OAM priority
            # order to compare with XSharp.Tests without needing the maps.
            frame = bytearray(256 * 224 * 3)
            covered = set()
            for i, kind in targets.items():
                x0, y0, _, flags, _ = objects[i]
                pixels = object_colors(vram, oam, cgram, (i,), 2, (flags >> 1) & 7)
                inside = set(pixels)
                for x, y in inside - covered:
                    at = (256 * y + x) * 3
                    frame[at:at+3] = bytes(channel << 3 for channel in channels(pixels[x, y]))
                covered.update(inside)
                if kind == "trail":
                    top = {0: 656, 4: 690, 6: 674}[flags & 14]
                    colors[top] += 1
                    projected = {(x0 + u, y0 + v): tuple(c >> 3 for c in rgba[:3])
                                 for v in range(8) for u in range(8)
                                 if 0 <= x0 + u < 256 and (rgba := atlas.getpixel((367 + u, top + v)))[3]}
                    self.assertEqual({p: channels(c) for p, c in pixels.items()}, projected, (t, i))
                shown = 0
                for point in sorted(inside):
                    x, y = point
                    owner = owners[point]
                    bg1 = stage_cell(vram, 1, sx + x, sy + y + 1)
                    bg2 = stage_cell(vram, 2, bx + x, by + y + 1)
                    layer, value = visible_source(bg1, bg2, owner)
                    color = value if layer.startswith("OBJ") else word(cgram, 2 * value)
                    self.assertEqual(channels(color), tuple(v >> 3 for v in rgb.getpixel(point)), (t, i, point))
                    if owner[2] != i:
                        counts[kind, "behind"] += 1
                    elif layer == "OBJ2":
                        shown += 1
                    else:
                        other.append((t, i, point, layer, value))
                counts[kind, "parts"] += 1
                counts[kind, "visible"] += bool(shown)
                counts[kind, "shown"] += shown

            if "trail" in targets.values():
                trails.update(sha256(frame).digest())
            else:
                isolated[t] = sha256(frame).hexdigest()

        self.assertEqual(tuple(tasks), TASKS)
        self.assertEqual(trails.hexdigest(), "f870360dd8711fc80d338ebd84441ad2ff5f9b560541916019ac414074893338")
        self.assertEqual(isolated, {
            2760: "020f3f0eb1746203ba43eaecb15697c796d0c3ccebc8d58f23cafe89410b9dd6",
            3137: "ad113fdf2bc9adf739f7268cf7c48b913942727578f34a1c27dee5816dd34b50",
            3508: "e00b4f6c4f6bb3fa4ae5a2fabab1430f700a8fa3c099fdb8d93949da4bdb5dee",
            3819: "4f27e5cf7cf143a5cd316219155ca589e087676d7373ac5af582b1ce7be7fdb4",
            4573: "e00b4f6c4f6bb3fa4ae5a2fabab1430f700a8fa3c099fdb8d93949da4bdb5dee",
            5294: "afb37f72ee4616088fc6b97071299c09622055eb6f56812563e6bd6b479f7463",
        })
        self.assertEqual(colors, {656: 92, 690: 90, 674: 94})
        # The high-priority foreground covers the upper point of the lower spark.
        self.assertEqual(other, [(3508, 22, (161, 166), "BG1H", 33)])
        for key, expected in (("trail", (276, 216, 5746, 6138)), ("shield", (40, 40, 199, 0)),
                              ("repeat", (40, 0, 0, 200)), ("spark", (1, 1, 144, 4))):
            self.assertEqual(tuple(counts[key, tag] for tag in ("parts", "visible", "shown", "behind")), expected, key)


if __name__ == "__main__":
    unittest.main()
