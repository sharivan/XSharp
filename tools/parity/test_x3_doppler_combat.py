"""Actor $48 before its local defeat. The private image supplies the original
room, programs and player weapons. Each digest contains observed scalar fields
only. These are actor visits with supplied scheduler grants.
"""
from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_doppler_defeat import BODY, MaohText, Retired, actor_pass, doppler_room, prepare_doppler


def record(p, address, size=64):
    return bytes(p.byte(address + j) for j in range(size))


def word(row, index, length=3):
    return int.from_bytes(row[index:index + length], "little", signed=True)


def motion(row):
    return struct.pack("<ii", word(row, 4), word(row, 7))


def shot(row):
    if not row[0]:
        return bytes(15)
    # No selector has run when the owner first issues the shot.
    pose = (row[23] & 127, row[19], row[15]) if row[1] else (0, 0, 0)
    return bytes((row[1], row[2], row[11], row[14], *pose)) + motion(row)


def action(p, t):
    p.d = 0
    for address in (0x09CB, 0x09CC):
        p.put(address, t)
    for address in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0x09D3, 0x1F38, 0x0A7B):
        p.put(address, 0)
    p.run(0x00D9B1, stop=(0x00D9D8,), limit=40000)


def effect_track(p, rows, start, variant):
    # The body pass ends before the small-effect pass. Replay just that
    # effect against each original owner record. Variant zero reuses the
    # same issued record to expose the inherited pointer's high byte.
    p = deepcopy(p)
    p.put(0x1818 + 11, variant)
    data = bytearray()
    for t, body in enumerate(rows[start - 3:], start):
        for offset, value in enumerate(body):
            p.put(BODY + offset, value)
        for i in range(3):
            p.put(0x1F54 + i, body[1 + i])
        p.d = 0x1818
        for address in (0x09CB, 0x09CC):
            p.put(address, t)
        for address in range(0xE8, 0xEE):
            p.put(address, 0)
        p.run(0x03DBEB, limit=5000)
        item = record(p, 0x1818, 32)
        if not item[0]:
            break
        submitted = sum(p.byte(i) for i in range(0xE8, 0xEE))
        data.extend(bytes((*item[1:4], submitted, item[23] & 127, item[19], item[15])) + motion(item))
    return len(data) // 15, hashlib.sha256(data).hexdigest()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3DopplerCombatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_body_shots_and_small_effects_share_the_action_clock(self):
        for heal, count, digest in (
                (False, 975, "b3646db8d30d12c44e03937253ac590a0266bafb44c03208db6f5ecc32636944"),
                (True, 180, "240e8142184dcb6470871bba958ded421963095700550eff8e9e54322eed9682")):
            p = prepare_doppler(self.image)
            rows, launches = [], []
            body, shots = bytearray(), bytearray()
            first = None
            for t in range(3, count + 3):
                if heal:
                    p.put(0x0A0D, int(t == 8))
                    if t == 47:
                        p.put(BODY + 39, 27)
                action(p, t)
                row = record(p, BODY)
                rows.append(row)
                body.extend(bytes((*row[2:4], row[57], row[58], row[60], row[54], row[39] & 127,
                                   (row[17] >> 6) & 1, row[23], row[19], row[15], row[47])))
                body.extend(motion(row))
                body.extend(struct.pack("<ii", word(row, 26, 2), word(row, 28, 2)))
                for address in (0x1318, 0x1358):
                    item = record(p, address)
                    if item[0] and item[1] == 0:
                        launches.append((t, item[11]))
                    shots.extend(shot(item))
                self.assertFalse(any(p.byte(a) for a in range(0x1398, 0x1518, 64)))
                if first is None and p.byte(0x1818):
                    first = deepcopy(p), t
            self.assertEqual(hashlib.sha256(body).hexdigest(), digest)
            start, issued = first
            if heal:
                self.assertEqual(launches, [])
                self.assertEqual((issued, start.byte(0x1823)), (24, 2))
                self.assertEqual(effect_track(start, rows, issued, 2),
                                 (132, "2b845eb571c2d94f766617ee9a7b59c740a7dee46266c8d433728ef24bce8f73"))
                self.assertEqual(effect_track(start, rows, issued, 0),
                                 (159, "0e2dfc0c6295e3189453061f53e140ccf75a2209017378fa941baf925024eead"))
            else:
                self.assertEqual(launches, [(143, 0), (189, 0), (235, 0), (408, 2), (915, 0), (961, 0)])
                self.assertEqual(hashlib.sha256(shots).hexdigest(),
                                 "80caf17f57373d9b61ea7d5cf520629d6ac6f000ba6b3f853806a7807fca83b3")
                self.assertEqual((issued, start.byte(0x1823)), (499, 4))
                self.assertEqual(effect_track(start, rows, issued, 4),
                                 (143, "f55716310e1b1d9055c9eb33ee3a81bcb6d3507bc23532838207f4b6339412d6"))

    def test_opening_reveals_both_ranges_before_message_then_fills_the_bar(self):
        p = doppler_room(self.image)
        # Supply the helper's backed-up background as white and the actual
        # stage resource's OBJ4 row. Only the two fade groups matter here.
        for i, value in enumerate(self.image[0x66F48:0x66F68]):
            p.put(0x480 + i, value)
        for i in range(96):
            p.put(0x7FC9E0 + i, 127 if i & 1 else 255)
            p.put(0x3A0 + i, 0)
        data = bytearray()
        edges = []
        t = -1

        def visit():
            nonlocal t
            t += 1
            self.assertLessEqual(t, 1350)
            p.d = 0
            if p.word(0xA4):
                p.run(0x7E2239, stop=(0x7E22CC,), limit=6000)
            actor_pass(p, t)
            if t:
                data.extend(bytes((p.byte(BODY + 23) & 127, p.byte(BODY + 19), p.byte(BODY + 15),
                                   bool(p.byte(0xEC)), p.byte(BODY + 39) & 127)))
            if t in (248, 256, 257, 288) or 0x13DC61 in p.trace:
                edges.append((t, p.byte(BODY + 3), p.byte(0x1F57)))
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=30000)

        def between():
            visit()
            p.put(0x09CB, t - 1)

        while p.byte(BODY + 1) == 0:
            visit()
            if p.byte(0x60):
                q = MaohText(p, 0, between)
                q.isolated = 0x30
                p.put(0x09CB, t - 1)
                q.run(0x0080FB, stop=Retired(q), limit=250000)
                self.assertEqual((t, q.admissions), (1215, 837))
        self.assertEqual(edges, [(248, 0, 2), (256, 0, 3), (257, 2, 3), (288, 4, 3), (1276, 6, 3)])
        self.assertEqual((t, p.byte(BODY + 1), p.byte(BODY + 39)), (1350, 2, 160))
        self.assertEqual(hashlib.sha256(data).hexdigest(),
                         "d591671919a8f6cb91d1e277eb466201bf78c07ea369463b5de0d87b475ed73d")
