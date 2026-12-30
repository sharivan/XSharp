"""X2 USA Morph Moth probes."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from native_layouts import GAMES, pointer_rows
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
SMALL = range(0x1818, 0x1D18, 32)


@lru_cache(maxsize=2)
def room(image, stage):
    """The original $3B event and foreground of stage one or the rematch."""
    index = {1: 158, 12: 22}[stage]
    event = decode_directory(image, DIRECTORIES["X2"])[stage][2][index]
    if (event.index, event.kind, event.selector, event.parameter) != (index, 3, 0x3B, 0):
        raise ValueError("Unexpected cocoon placement")
    p = foreground(image, stage)
    row = pointer_rows(image, GAMES["X2"])[stage]
    p.put(0x09C5, row[3], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x1E5D, event.x - 128, 2)
    p.put(0x1E60, event.y - 16, 2)
    return p, event


def cocoon(image, stage=1, d=BODY):
    base, event = room(image, stage)
    p = deepcopy(base)
    p.d = d
    p.put(d, 1)
    p.put(d + 10, event.selector, 2)
    p.run(0xDA22)
    p.put(d + 1, 4)
    p.put(d + 39, 12)
    p.put(d + 5, event.x, 2)
    p.put(d + 8, event.y + 48, 2)
    p.put(0x1F1F, d, 2)
    return p


def clear_queues(p):
    for addr in (0xE7, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xA4, 0x9D3, 0x1F69, 0x1F38):
        p.put(addr, 0)


def roof_samples(image, stage=1):
    """Visits 1..29 from the first roof pair, camera at the room top left.

    Each row records ordered (x,y,map ID) writes, new (slot,x,y) explosions
    and (slot,vx) fragments, then the number of live explosions. Run the
    ordinary small-slot scan after visits 1..28. Stop at the split on 29.
    """
    p = cocoon(image, stage)
    p.run(0x03B155)
    camera = p.word(0x1E5D), p.word(0x1E60)
    result = {}
    for t in range(1, 30):
        clear_queues(p)
        p.d = BODY
        p.put(0x09CC, t)
        p.run(0x03B16C, limit=4000)
        cells = [(addr, p.word(addr)) for addr, _ in p.writes if 0x7E2800 <= addr < 0x7EA600 and not addr & 1]
        updates = []
        for addr, value in cells:
            scene = p.byte(0x7EE800 + (camera[1] >> 8) * 32 + (camera[0] >> 8))
            offset = addr - (0x7E2800 + scene * 512)
            if not 0 <= offset < 512:
                raise ValueError("Edited a different scene")
            x = camera[0] + (offset % 32) * 8 + 8
            y = camera[1] + (offset // 32) * 16 + 8
            updates.append((x, y, value))
        if cells:
            order = (0x2AA8C4, 0x08E0BE, 0x03B21A, 0x03B23B)
            events = [pc for pc in p.trace if pc in order]
            if events != [order[0], order[0], order[1]] * 2 + [order[2]] + [order[3]] * (2 if t == 29 else 0):
                raise ValueError("Unexpected map, explosion, cue or fragment order")
        allocated = [a & 65535 for a, value in p.writes if a & 65535 in SMALL and value == 1]
        requests = [(slot, p.word(slot + 5), p.word(slot + 8)) for slot in allocated if p.word(slot + 10) == 0x0502]
        if any(p.byte(slot + 22) != 8 for slot, _, _ in requests):
            raise ValueError("Expected explosion group eight")
        pieces = [(slot, p.word(slot + 26)) for slot in allocated if p.word(slot + 10) == 0x0237]
        if t < 29:
            p.d = 0
            p.run(0xD008, limit=12000)
        live = sum(bool(p.byte(slot)) and p.word(slot + 10) == 0x0502 for slot in SMALL)
        result[t] = dict(cells=updates, explosions=requests, shells=pieces, live=live)
    return result


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03Moth(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_two_roof_rooms_include_explosions_and_ordered_shells(self):
        for stage, cx, y, last_pair in ((1, 0x1480, 0x708, (0x285, 0x2AF, 0x161, 0x162)),
                                      (12, 0x480, 0x508, (0x10D, 0x10E, 0x0EF, 0x10F))):
            visits = roof_samples(self.image, stage)
            for t, row in visits.items():
                index = (t - 1) // 4
                expected = min(12, (index + 1) * 2) - (2 if t in (23, 24, 27, 28) else 0)
                self.assertEqual(row["live"], expected, (stage, t))
                if t % 4 != 1:
                    self.assertEqual((row["cells"], row["explosions"], row["shells"]), ([], [], []))
                    continue
                ids = (0, 0, 0, 0)
                if index == 7:
                    ids = last_pair
                elif stage == 1 and index < 2:
                    ids = (0x49 - index, 0x49 - index, 0, 0)
                x0, x1 = cx - 8 - 16 * index, cx + 8 + 16 * index
                coords = ((x0, y), (x0, y + 16), (x1, y), (x1, y + 16))
                self.assertEqual(row["cells"], [(x, z, n) for (x, z), n in zip(coords, ids)])
                first = 0x1818 + 64 * (index % 6)
                self.assertEqual(row["explosions"], [(first, x0, y + 16), (first + 32, x1, y + 16)])
                self.assertEqual(row["shells"], [(0x1998, 0xFF80), (0x19B8, 128)] if t == 29 else [])

    def test_roof_edits_survive_one_or_both_failed_explosions(self):
        for free in range(3):
            p = cocoon(self.image)
            p.run(0x03B155)
            for slot in SMALL[free:]:
                p.put(slot, 0x100, 2)
            p.run(0x03B16C, limit=4500)
            self.assertEqual([pc for pc in p.trace if pc in (0x2AA8C4, 0x08E0BE, 0x03B21A)],
                             [0x2AA8C4, 0x2AA8C4, 0x08E0BE] * 2 + [0x03B21A])
            self.assertEqual((p.byte(BODY + 52), p.byte(BODY + 54)), (4, 1))
            self.assertEqual([p.word(slot + 10) for slot in SMALL[:2]], [0x502] * free + [0] * (2 - free))
            self.assertEqual([p.word(a) for a in (0x7E9A0E, 0x7E9A2E, 0x7E9A10, 0x7E9A30)], [73, 73, 0, 0])

    def test_split_replacement_scans_by_slot_order_and_preserves_retired_fractions(self):
        for stage in (1, 12):
            for old, new in ((BODY, BODY + 64), (BODY + 64, BODY)):
                p = cocoon(self.image, stage, old)
                for k in range(0x6000, 0x6480):
                    p.put(k, 0)  # Synthetic return area for the cocoon's final Cx4 strip copy.
                p.d = new
                p.put(new, 0x0201, 2)
                p.put(new + 4, 0x99)
                p.put(new + 7, 0xBB)
                p.run(0xDB5C)
                p.d = old
                p.a = 4
                p.run(0x08C690)
                p.put(old + 2, 10)
                p.put(old + 52, 1)
                p.put(old + 4, 0x34)
                p.put(old + 5, 0xA0)
                p.put(old + 7, 0x56)
                for t in range(1, 5):
                    p.d = 0
                    clear_queues(p)
                    if t == 4:
                        p.put(0x40, 0)  # End the independent busy interval in this boundary test.
                    p.run(0xD1C1, limit=10000)
                    requested = t == 1 + int(new < old)
                    self.assertEqual(0x298834 in p.trace, requested)
                    if t == 1:
                        self.assertEqual([pc for pc in p.trace if pc in (0x03B29E, 0x03B364, 0x08C673, 0x00D859)],
                                         [0x03B29E, 0x03B364, 0x08C673, 0x00D859])
                        self.assertEqual((p.word(old), p.word(new), p.byte(new + 10), p.byte(new + 39)), (0, 1, 75, 12))
                    if requested:
                        self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)),
                                         (15 if stage == 1 else 1, 0x0101, 0xAD38))
                    x, y = (0x1480, 0x740) if stage == 1 else (0x480, 0x540)
                    self.assertEqual((p.byte(new + 4), p.word(new + 5), p.byte(new + 7), p.word(new + 8)),
                                     (0x99, x, 0xBB, y))
                    if t < 4:
                        self.assertEqual((p.word(0x1F1F), p.word(0x1818)), (old, 0))
                    else:
                        self.assertEqual((p.word(0x1F1F), p.word(new + 56)), (new, 0x1818))
                        self.assertEqual((p.word(0x1822), p.word(0x1824), p.word(0x181A)), (0x2110, new, 0x1E1E))
                        edges = tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E))
                        self.assertEqual(edges, (5120, 5120, 1568, 1792) if stage == 1 else (1024, 1024, 1024, 1280))

    def test_adult_loader_schedule_with_immediate_decode_and_per_poll_queue_drain(self):
        for stage, request in ((1, 15), (12, 1)):
            p = self.probe(BODY)
            p.put(0x1FAD, stage)
            p.put(BODY, 1)
            p.put(BODY + 10, 0x4B)
            p.run(0x298820)
            self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)), (request, 0x0101, 0xAD38))
            p.d = 0
            p.p &= ~(M | X)
            p.run(0x8085, stop={0x809F})  # Restore the distinct task stack tops.
            p.p |= M | X
            original, polls = p.byte, []

            def post(addr):
                if addr == 0x0609CE and p.trace[-1] == 0x8100:
                    polls.append((original(0x40), original(0x98), original(0xA4), original(0x1F38)))
                    p.put(0x9CE, 1)
                    p.put(0xA4, 0)
                    p.put(0x1F38, 0)
                return original(addr)

            p.byte = post
            try:
                p.run(0x80F8, stop={0xADC6}, limit=185000)
            finally:
                p.byte = original
            self.assertEqual(polls, [(1, 0, 0, 0), (2, 75, 0, 0)] + [(2, 75, 8, 32)] * 7 +
                             [(2, 75, 16, 18), (2, 115, 0, 0), (2, 115, 16, 18)])
            self.assertEqual((p.trace.count(0xB25E), p.trace.count(0xAE17), p.byte(0x40), p.db), (2, 2, 0, 6))
            p.d = BODY
            p.p |= M | X
            p.run(0x298820)
            self.assertEqual((p.byte(BODY + 1), p.word(0x1F1F), p.word(0x1822)), (2, BODY, 0x2110))
            # $29:8820 and the first small-slot pass submit body and
            # wings behind the player, with both in color math palette 4.
            self.assertEqual((p.byte(BODY + 17), p.byte(BODY + 18)), (0x29, 4))
            p.d = 0x1818
            p.run(0x03EAC9)
            self.assertEqual((p.byte(0x1818 + 17), p.byte(0x1818 + 18)), (0x29, 6))

    def test_release_projection_uses_coast_angle_then_transformation_side_priority(self):
        for transform in (False, True):
            for side in range(4):
                p = cocoon(self.image)
                p.put(BODY + 3, 0 if transform else 6)
                p.put(BODY + 52, 1)
                p.put(BODY + 43, side)
                p.put(BODY + 39, 11 if side & 1 else 17)
                p.put(BODY + 26, 0x5588, 2)
                p.put(0x1F53, 0xA3FE, 2)
                # Only the Cx4 response is a fixture. The relocated uploader runs.
                p.put(0x7F87, 0xFF30, 2)
                p.put(0x7F8A, 0x02A1, 2)
                p.run(0x03B05D if transform else 0x03AC17)
                ports = [(a & 65535, v) for a, v in p.writes if 0x7F80 <= a & 65535 <= 0x7F85]
                self.assertEqual(ports, [(0x7F80, 0xA3), (0x7F81, 0), (0x7F83, 0),
                                         (0x7F84, 4), (0x7F82, 0), (0x7F85, 0)])
                self.assertIn((0x7F4F, 0x13), p.writes)
                self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, BODY))
                vx = (0xFF30, 1, 0xFFFF, 0xFFFF)[side] if transform else 0xFF30
                self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 30)), (vx, 673, 64))
                if transform:
                    self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 39)), (2, 12 if side & 1 else 17))
                    self.assertEqual((p.word(0x1F53), p.word(BODY + 56), p.word(BODY + 58)), (0x8000,) * 3)
                else:
                    self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52)), (8, 12))
                    self.assertEqual((p.word(0x1F53), p.byte(BODY + 39)), (0xA3FE, 11 if side & 1 else 17))

    def test_coast_refreshes_anchor_until_the_expiry_visit_clears_links(self):
        p = cocoon(self.image)
        p.put(BODY + 3, 6)
        p.put(BODY + 52, 2)
        p.put(BODY + 56, 0x270, 2)
        p.put(0x1F53, 0xFF10, 2)
        for i, slot in enumerate((0x1818, 0x1838, 0x1858)):
            p.put(0x7FBE00 + (0, 22, 24)[i], slot, 2)
            p.put(slot, 0x0201, 2)
            p.put(slot + 2, 0x1234, 2)
            p.put(slot + 4, 0x1180A0 + i, 3)
            p.put(slot + 7, 0x078088 + i, 3)
        p.run(0x03AC17)
        self.assertEqual((p.word(0x1F53), p.byte(BODY + 3)), (0x0180, 6))
        self.assertEqual(span(p, BODY + 4, 6), span(p, 0x183C, 6))
        p.put(0x7F87, 1, 2)
        p.put(0x7F8A, 2, 2)
        p.run(0x03AC17)
        self.assertEqual((p.word(0x1F53), p.byte(BODY + 3)), (0x0180, 8))
        self.assertEqual(span(p, 0x7FBE00, 60), bytes(60))
        for slot in (0x1818, 0x1838, 0x1858):
            self.assertEqual(span(p, slot, 4), bytes(4))

    def test_roll_on_unmodified_floors_turns_at_the_wall_and_brakes_asymmetrically(self):
        for stage, direction in ((1, 1), (1, -1), (12, 1), (12, -1)):
            p = cocoon(self.image, stage)
            p.put(BODY + 1, 2)
            p.put(BODY + 3, 8)
            p.put(BODY + 32, 0xD300, 2)
            p.put(BODY + 30, 64)
            p.put(0x1F53, 0x80A1, 2)
            p.put(0x09DD, p.word(BODY + 5) + 10 * direction, 2)
            p.put(0x09D6, 0, 2)
            x0 = p.word(0x1E5D)
            y0 = p.word(0x1E60)
            brake, finish = (175, 235) if direction > 0 else (179, 212)
            for t in range(1, finish + 1):
                clear_queues(p)
                p.put(BODY + 34, p.word(BODY + 5), 2)
                p.put(BODY + 36, p.word(BODY + 8), 2)
                p.put(0x09CC, t)
                p.run(0x03AC17 if t <= 31 else 0x03ACF6, limit=3000)
                state = (0x0800 if t < 31 else 2 if t == 31 else 0x0202 if t == 32
                         else 0x0402 if t < brake else 0x0602 if t < finish else 4)
                self.assertEqual(p.word(BODY + 2), state, (stage, direction, t))
                if t >= 31:
                    self.assertEqual(p.word(BODY + 8), y0 + 191)
                if t == 33:
                    self.assertEqual((p.byte(BODY + 52), p.trace.count(0x08CB42)), (2, 1))
                if t == 114:
                    self.assertIn(0x03ADCF, p.trace)
                    wall = (229, 200, 5, 64) if direction > 0 else (26, 56, 6, 0)
                    self.assertEqual((p.word(BODY + 5) - x0, p.byte(BODY + 4), p.byte(BODY + 43),
                                      p.byte(BODY + 17) & 64), wall)
                    self.assertEqual((p.word(BODY + 26), p.byte(BODY + 54)), (0, 1))
                    self.assertNotIn(0x03B2D1, p.trace)
                if t == brake:
                    self.assertIn(0x03ADE8, p.trace)
                    self.assertNotIn(0x08CD5E, p.trace)
                    self.assertEqual(p.word(BODY + 26), 0xFE20 if direction > 0 else 512)
            self.assertEqual((p.word(BODY + 5) - x0, p.byte(BODY + 4), p.word(BODY + 26)),
                             (117, 72, 0) if direction > 0 else (139, 176, 248))

    def test_roll_alignment_signed_crossings_and_zero_high_byte(self):
        for high, previous, speed, visits, final in (
            (127, 0, 512, 2, 129), (129, 128, 0xFE00, 2, 127), (128, 0, 0, 1, 128),
        ):
            p = cocoon(self.image)
            p.put(BODY + 61, previous)
            p.put(0x1F54, high)
            p.put(0x09DD, p.word(BODY + 5), 2)
            p.put(0x09D6, 7, 2)
            p.run(0x03ACF6)
            self.assertEqual((p.byte(BODY + 3), p.word(BODY + 56)), (2, speed))
            for _ in range(visits):
                p.run(0x03ACF6)
            self.assertEqual((p.byte(0x1F54), p.byte(BODY + 3), p.byte(BODY + 52)), (final, 4, 9))
            self.assertEqual(p.byte(BODY + 17) & 64, 0)
        for flags, before, after in ((0, 0x108, 0x100), (0, 0x107, 255), (64, 0xFFF8, 0), (64, 0xFFF7, 0xFFFF)):
            p = cocoon(self.image)
            p.put(BODY + 17, flags)
            p.put(BODY + 26, before, 2)
            p.put(BODY + 31, 8)
            p.put(BODY + 2, 0x0602, 2)
            p.run(0x03ACF6)
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 2)), (after, 4 if after < 256 else 0x0602))
            self.assertEqual(0x03B2D1 in p.trace, after >= 256)

    def test_catch_observes_the_previous_head_pass_then_removes_nine_strands(self):
        for stage in (1, 12):
            p = cocoon(self.image, stage)
            top = p.word(0x1E60)
            p.put(BODY + 1, 2)
            p.put(BODY + 2, 4)
            p.put(BODY + 8, top + 191, 2)
            p.put(BODY + 5, p.word(BODY + 5) - 11, 2)
            p.put(BODY + 4, 72)
            for t in range(1, 119):
                clear_queues(p)
                p.put(0x09CC, t)
                p.d = BODY
                p.run(0x03AE1C, limit=5000)
                if t < 45:
                    self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52)), (2, min(t - 1, 3)))
                elif t < 118:
                    pulled = t - 45
                    self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52), p.byte(BODY + 54)),
                                     (6 if t == 117 else 4, pulled, 2 * (pulled // 8)))
                    self.assertEqual((p.word(BODY + 8), p.word(BODY + 28)), (top + 191 - pulled, 256))
                else:
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 54)), (6, 24))
                p.d = 0
                p.run(0xCFA1, limit=3300)
                if t == 44:
                    self.assertEqual((p.word(0x1520), p.byte(0x1F56)), (top + 21, 21))
                self.assertEqual(p.byte(0x1F55), 255 if t >= 44 else 0)
                p.d = 0
                p.run(0xD008, limit=5000)
                links = min(21, t // 2) - max(t - 45, 0) // 8
                self.assertEqual(sum(bool(p.byte(s)) for s in SMALL), links)
                if t == 118:
                    self.assertEqual([p.word(s + 10) & 255 for s in SMALL[:12]], [0x2D] * 12)

    def test_wait_for_thread_uses_a_ready_byte_independent_of_length(self):
        for timer, ready, length in ((0, 1, 0), (1, 255, 0), (2, 0, 21), (3, 0, 0), (200, 0, 18)):
            p = cocoon(self.image)
            p.put(BODY + 2, 0x0204, 2)
            p.put(BODY + 52, timer)
            p.put(BODY + 54, 7)
            p.put(BODY + 26, 0xFF18, 2)
            p.put(0x1F55, ready)
            p.put(0x1F56, length)
            p.run(0x03AE1C)
            self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52), p.byte(BODY + 54)),
                             (4, 0, 0) if ready else (2, timer + int(timer < 3), 7))
            self.assertEqual(p.word(BODY + 26), 0 if ready else 0xFF18)

    def test_drop_checks_side_before_ground_and_returns_after_both_cues(self):
        for contact in (0, 1, 2, 3, 4, 5, 6):
            p = cocoon(self.image)
            p.put(BODY + 2, 0x0800, 2)
            p.put(BODY + 26, 0x120, 2)
            p.put(BODY + 30, 64)
            calls = []

            def terrain(c):
                c.put(BODY + 43, contact)

            p.run(0x03AC17, hooks={0x08CD5E: terrain, 0x00851E: lambda c: calls.append(c.a & 255)})
            wall, floor = bool(contact & 3), bool(contact & 4)
            self.assertEqual(calls, [0x22] * (wall + floor))
            self.assertEqual([pc for pc in p.trace if pc in (0x08DF87, 0x08DFA9)],
                             [0x08DF87] * wall + [0x08DFA9] * floor)
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 2)),
                             (0 if wall else 0x120, 2 if floor else 0x0800))


if __name__ == "__main__":
    unittest.main()
