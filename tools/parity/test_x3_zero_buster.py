"""B447. X3 USA playable Zero, both ordinary and buffered ground buster shots."""

from hashlib import sha256
from pathlib import Path
import json
import os
import sys
import unittest

import annotated_routines as asm
from native_obj_order import Submission, project
from native_object_pixels import opaque_points
from test_x3_arm_exit import CORE, D, SLOTS, launch, tick

RECEIPT = Path(__file__).resolve().parents[2] / 'docs/parity/cloud-reviews/b447-zero-buster.json'
BANK = {0x4D: 0x05DD84, 0x4E: 0x05DDE5}


def value(image, address, count):
    return int.from_bytes(asm.read(image, address, count), "little")


def transfers(image, group, pose):
    # Empty rows keep their predecessor's upload. The four tiny trail
    # cells are resident in the full shot's first transfer.
    table = BANK[group]
    for source in range(0 if pose >= 12 else pose, -1, -1):
        row = table + value(image, table + source * 2, 2)
        if value(image, row, 1):
            break
    for _ in range(4):
        size = value(image, row, 1) * 16
        source = value(image, row + 1, 3)
        address = value(image, row + 4, 2)
        if not size or size % 32 or (address & 15):
            raise AssertionError("Invalid Zero transfer")
        yield 2 * (address & 0x7FFF), asm.read(image, source, size)
        if address & 0x8000:
            return
        row += 6
    raise AssertionError("Missing end marker")


def page(image, group, pose, bias):
    vram = bytearray(65536)
    valid = bytearray(65536)
    for start, tiles in transfers(image, group, pose):
        start += 32 * bias
        vram[start:start+len(tiles)] = tiles
        valid[start:start+len(tiles)] = bytes([1]) * len(tiles)
    return vram, valid


def capture(image, group, pose, right, bias):
    source = group if pose < 12 else 0x9E
    record = Submission(CORE, 0, 128, 112, 0x66 if right else 0x26, source, pose, bias)
    dots = opaque_points(project("X3", image, [record], (0, 0), 0), *page(image, group, pose, bias))
    pixels = bytearray(96 * 96)
    for (x, y), hits in dots.items():
        part, color = hits[0]
        if part.entry.attr & 0x3E != 0x26 or not (80 <= x < 176 and 64 <= y < 160):
            raise AssertionError("Bad placement")
        pixels[(y-64)*96+x-80] = color & 15
    return len(dots), sha256(pixels).hexdigest().upper()


def charged(image, age, right):
    p = launch(image)
    p.put(0x1FAE, 0)
    for offset, value in ((2, 0), (17, 0x62 if right else 0x22), (22, 0x4A), (0xB6, 2),
                          (0x27, 28), (0x67, 3), (0x8E, 0), (0x8F, 0)):
        p.put(D + offset, value)
    for tick_no in range(age + 1):
        p.d = D
        p.put(D + 0x37, 64 if tick_no < age else 0)
        p.run(0x04AB61, limit=2200)
    expected = {25: (2, 0, 0), 85: (8, 0, 0), 152: (0, 0x4A, 0x101), 211: (0, 0x4A, 0x202)}
    if (p.byte(D + 0x59), p.byte(D + 2), p.word(D + 0x8E)) != expected[age]:
        raise AssertionError(("Unexpected release", age, right))
    if age < 140:
        p.d = D
        p.put(D + 0xAC, 0)
        p.a = 0x12
        p.run(0x04A407, limit=4000)
    return p


def volley(image, age, right, contact):
    # Isolate projectile dispatch from terrain, movement after departure,
    # available armor and unrelated enemies. Visits are numbered at release.
    p = charged(image, age, right)
    records = []
    for n in range(48):
        p.put(0x09CB, n)
        p.put(D + 0x3B, 64 if n == 8 and age >= 140 else 0)
        if n == 10 and contact:
            # Supply a receiver result at the end of visit 9. A lethal
            # result leaves the shot's flight state intact.
            p.put(CORE + 1, contact)
            if contact != 6:
                p.put(CORE + 2, 0, 2)
            p.put(CORE + 0x33, p.word(CORE + 5), 2)
            p.put(CORE + 0x35, p.word(CORE + 8), 2)
        tick(p, n)
        for s in SLOTS:
            if not p.byte(s):
                continue
            index = (s - CORE) // 64
            wid = 1 if age in (25, 152) and index == 0 else 3
            group = 0x4D if wid == 1 else 0x4E
            selector = (p.word(s+10), p.byte(s+17), p.byte(s+18), p.byte(s+22), p.byte(s+24))
            expected = (0x200 + wid, 0x66 if right else 0x26, 4 * index, group,
                        8 if age >= 140 and index == 0 else 0)
            if index > 1 or selector != expected:
                raise AssertionError((age, right, n, s, selector, expected))
            row = (n, index, wid, p.byte(s+1), p.byte(s+2), p.byte(s+3),
                   p.word(s+5) - p.word(D+5), p.word(s+8) - p.word(D+8),
                   p.byte(s+19), p.byte(s+15), p.byte(s+23) & 127, p.word(s+20),
                   p.word(s+32), p.byte(s+14) & 1)
            records.append(",".join(map(str, row)) + "\n")
    return dict(age=age, right=right, contact=contact, count=len(records),
                sha=sha256("".join(records).encode()).hexdigest().upper())


def graphics(image):
    # Mirror the optional package's independent transfer streams. Verify
    # the complete payload via digest only. All raw artwork stays private.
    data = bytearray(asm.read(image, 0x0CB5A0, 32))
    frames = []
    for group in (0x4D, 0x4E):
        for pose in range(12 if group == 0x4D else 16):
            for start, tiles in transfers(image, group, pose):
                data.extend((len(tiles) // 32, (start - 0xC000) // 32))
                data.extend(tiles)
            data.append(0)
            table = value(image, 0x0D8000 + group * 3, 3)
            address = value(image, table + pose * 3, 3)
            data.extend(asm.read(image, address, 1 + 4 * value(image, address, 1)))
            for right in (False, True):
                count, digest = capture(image, group, pose, right, 0)
                if capture(image, group, pose, right, 8) != (count, digest):
                    raise AssertionError("Bias changed a Zero shot")
                frames.append(dict(right=right, pixels=count, sha=digest))
    return dict(frames=frames, bank=sha256(data).hexdigest().upper())


def muzzle_digest(image):
    observations = bytearray()
    p = launch(image)
    p.put(D + 0xB6, 2)
    for image_id, key in enumerate(asm.read(image, 0x399161, 120)):
        for right in (False, True):
            p.put(D + 23, image_id | 128)
            p.put(CORE + 17, 0x66 if right else 0x26)
            p.put(CORE + 4, 71)
            p.put(CORE + 7, 25)
            p.put(CORE + 5, 0, 2)
            p.put(CORE + 8, 0, 2)
            p.d = CORE
            p.run(0x018B99)
            expected = (0, 0)
            if key:
                raw = asm.read(image, 0x3991D9 + key, 2)
                y, x = ((v + 128) % 256 - 128 for v in raw)
                expected = (2249 + (-x if right else x), 1167 + y)
            if (p.word(CORE + 5), p.word(CORE + 8)) != expected:
                raise AssertionError(("Gun origin", image_id, right))
            if (p.byte(CORE + 4), p.byte(CORE + 7)) != (71, 25):
                raise AssertionError(("Lost fraction", image_id, right))
            observations.append(int(key != 0))
            for coord in (5, 8):
                observations.extend(p.word(CORE + coord).to_bytes(2, "little"))
    return sha256(observations).hexdigest().upper()


def collect():
    image = asm.load_game("X3")
    controls = graphics(image)
    controls["muzzles"] = muzzle_digest(image)
    controls["sweeps"] = [volley(image, age, right, contact) for age in (25, 85, 152, 211)
                          for right in (False, True) for contact in ((0, 4, 6, 8) if age < 140 else (0,))]
    return json.dumps(controls, indent=2) + "\n"


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA revision")
class ZeroBuster(unittest.TestCase):
    def test_each_muzzle_image_and_rejection_preserve_slot_fractions(self):
        self.assertEqual(json.loads(RECEIPT.read_text())["muzzles"], muzzle_digest(asm.load_game("X3")))

    def test_slide_and_kick_debit_before_the_ordinary_allocator(self):
        image = asm.load_game("X3")
        for second in (False, True):
            for tier in (1, 2):
                p = launch(image)
                p.put(D + 0xB6, 2)
                p.put(D + 0x8E, 0 if second else tier)
                p.put(D + 0x8F, tier)
                p.run(0x049C51 if second else 0x049C31)
                expected = 8 if second or tier == 2 else 2
                self.assertEqual((p.byte(D + 0x59), p.word(D + 0x8E)), (expected, 0 if second else tier << 8))
                p.d = D
                p.put(D + 0xAC, 0)
                p.put(D + 0x67, 3)
                p.a = 0x12
                p.run(0x04A407)
                self.assertEqual((p.word(CORE + 10), p.byte(CORE + 18), p.byte(CORE + 24)),
                                 (0x203 if expected == 8 else 0x201, 0, 0 if second else 8))

    def test_charge_dispatch_and_pixels(self):
        self.assertEqual(RECEIPT.read_text(), collect())


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(collect())
    else:
        unittest.main()
