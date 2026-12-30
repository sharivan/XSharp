"""A08. Pre-owned Body, two controller attacks, deferred room release and retry.

One supplied upper-corridor alignment before marker 23. Set the inventory
before READY, then keep the game-created player, room, RT-55J, shots and
claw. Cartridge checks, concurrent jobs, interrupts and presentation remain
outside these bounded CPU windows. For the links provide only the quotient
of each observed divide-by-ten request, with no device timing.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from native_x1_cave import sweep
from test_x1_chameleon_axemax import BOUNDS, _player, entry, placements, foreground, fork, load_game, read, step
from test_x1_sky_claw_capture import CaptureWindow, JUMP, LEFT, P, RIGHT, SHOT, location, tick


A, W, C, I, S, R = 0x0E68, 0x1228, 0x1428, 0x1628, 0x1928, 0x1D08
LAND = (454, 508, 562, 615, 665, 714)
ROWS = (1503, 1523, 1543, 1563, 1583, 1603)


def _check(condition, message):
    if not condition:
        raise ValueError(message)


class RoomWindow(CaptureWindow):
    """Independent post-allocation calls retain the same CPU return stack."""

    def byte(self, address):
        if address == 0x864214:
            _check(self.trace[-1] == 0x81F266, "Unexpected divider consumer")
            writes = [(a, v) for a, v in self.writes if 0x864204 <= a <= 0x864206][-3:]
            _check([a for a, _ in writes] == [0x864204, 0x864205, 0x864206], "Missing dividend")
            lo, hi, by = [v for _, v in writes]
            _check(by == 10, "Unexpected divisor")
            product = lo | hi << 8
            self.requests.append((self.d, product))
            self.put(0x4214, product // 10, 2)
        if address & 65535 == 0x1F9D and self._address(address) == 0x7E1F9D:
            raise ValueError("Omitted effect counter consulted")
        return super().byte(address)

    def _group(self, p):
        _check((p.trace[-1], p.byte(0x1F08)) in ((0x87FC19, 9), (0x83FE15, 0), (0x83FE15, 2)),
               "Unexpected group request")
        self.groups += 1

    def run(self, start, *, stop=(), hooks=None, limit=1000):
        self.requests, self.effects, self.groups = [], [], 0
        if hooks and 0x81812E in hooks:
            hooks = {**hooks, 0x80B087: self._group}
        super().run(start, stop=stop, hooks=hooks, limit=limit)
        prefix = []
        while self.pc == 0x84A46D:
            _check((self.trace[-1], self.m, self.ix) == (0x84A46B, 8, 16), "Bad effect allocation")
            _check(len(self.effects) < 2 and S <= self.x < R and self.byte(self.x) == 0, "Bad free slot")
            self.effects.append((self.d, self.x))
            prefix += self.trace
            # See x1-service-84a4ab. The first common activation instruction
            # follows both local counter paths. Supply no readback or counter.
            super().run(0x84A484, stop=(*stop, 0x809B04), hooks=hooks, limit=limit)
        self.trace = prefix + self.trace


def setup(image):
    p = foreground(image, 2)
    # CP0 with one spare, pre-owned Body and the full-health command unlocked.
    for address, value in ((0x1F81, 0), (0x1F9A, 32), (0x1F11, 6), (0x1F12, 6),
                           (0xC0, 0x17), (0xB3, 15), (0xD2, 6), (0x1F80, 1),
                           (0x1F7E, 128), (0x1F99, 4)):
        p.put(address, value)
    for index, mask in enumerate(read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + index, mask)
    for t in range(175):
        entry._ready_step(p, t)
    _check((p.word(0xD3), p.byte(P+39)) == (4, 32), "Missing READY release")
    q = fork(p, share=True)
    q.d = P
    q.run(0x818136, stop=BOUNDS, limit=3000)
    _check((q.pc, p.word(P+2)) == (0x818246, 34), "Unexpected checkpoint action")
    q = fork(p, share=True)
    q.p &= ~M
    q.run(0x808077, stop=(0x80807D,), limit=4)
    for _ in range(175, 251):
        step(p, RIGHT)
    _check((location(p, P), p.byte(P+4), p.word(0xBA6)) == ((190, 671), 192, 0x73ED), "Initial path")
    entry.layers._camera(p, 1278, 256, 1510)
    for address, value in ((P+8, 431), (P+34, 1510), (P+36, 431),
                           (0x1E56, 0), (0x1E58, 7424), (0x1E5A, 256), (0x1E5C, 256),
                           (0x1E68, 256), (0x1E6E, 256)):
        p.put(address, value, 2)
    return RoomWindow(p)


def buttons(t):
    if t < 370 or 770 <= t <= 828 or 880 <= t <= 882:
        return RIGHT
    if 829 <= t <= 879:
        return LEFT
    if 1038 <= t <= 1082:
        return JUMP | (RIGHT if t <= 1060 else 0)
    for start in (883, 1085):
        if start <= t < start + 4:
            return (0x400, 0x400 | RIGHT, RIGHT, RIGHT | SHOT)[t - start]
    return 0


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CaveBody(unittest.TestCase):
    def test_preowned_body_needs_room_completion(self):
        p = setup(load_game("X1"))
        self.assertEqual((p.byte(0x7EFA75), p.word(R), p.word(A)), (0, 0, 0))
        for t in range(251, 1859):
            if t == 883:
                self._late_commands(p)
            pcs = tick(p, buttons(t), fall=t == 1061)
            self.assertEqual(pcs.count(0x848011), int(t in LAND), t)
            self.assertEqual(p.byte(P+39), 32, t)
            self.assertEqual((p.byte(0x1F99), p.byte(0x1F3F)), (4, int(t == 1858)), t)
            self.assertEqual(p.groups, int(t == 1226))
            if t <= 701:
                self._entry(p, t, pcs)
            if 701 <= t <= 1226:
                self._body(p, t, pcs)
            if 1226 <= t:
                self._exit(p, t, pcs)
        self._return(p)
        self._death(p)
        self._retry(p)

    def _entry(self, p, t, pcs):
        if t == 251:
            self.assertEqual((p.byte(0x7EFA75), p.word(R), p.word(R+10), p.word(R+12)),
                             (1, 1, 0x1D, 0xFA75))
            self.assertEqual((location(p, R), location(p, P), p.word(0x1E4D)),
                             ((1536, 320), (1512, 431), 1286))
        if t == 299:
            self.assertEqual((location(p, P), p.word(R)), ((1582, 431), 1))
        if t >= 300:
            self.assertEqual((location(p, P), p.byte(0x1F49)), ((1584, 431), int(t < 341)))
            self.assertEqual([p.word(i) for i in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)],
                             [1536, 1536, 256, 256])
            self.assertEqual(p.byte(P+2), 30 if t < 701 else 0)
        if 300 <= t <= 341:
            self.assertEqual((p.word(0x1E4D), p.byte(R+1)), (1456 + 2*max(t-301, 0), 2 if t < 341 else 4))
        if 341 <= t < 701:
            self.assertEqual((p.byte(R+1), p.byte(R+4), p.byte(R+7)),
                             (4, 6 - (t-341)//60, 60 - (t-341)%60))
        if t < 701:
            self.assertEqual(p.word(A), 0)
        if t in range(401, 702, 60):
            self.assertEqual((p.word(I), p.byte(I+10), location(p, I)), (1, 17, (1552, 256)))
        if t == 701:
            self.assertLess(pcs.index(0x849FFE), pcs.index(0x87FBE6))
            self.assertEqual((p.word(R+12), p.word(A), p.byte(A+10), location(p, A)),
                             (A, 1, 9, (1744, 224)))

    def _body(self, p, t, pcs):
        if t < 1226:
            self.assertEqual((p.word(R), p.word(R+12), p.byte(A)), (0x601, A, 1))
        if t == 747:
            self.assertEqual((location(p, A), p.word(A+1)), ((1744, 415), 0x404))
        if t in (827, 1001):
            self.assertIn(0x81CD9F, pcs)
            self.assertEqual((p.word(0xBA6), p.word(A+1)), (0xC03E, 2) if t == 827 else (0x8005, 8))
        if t == 828:
            self.assertEqual((p.word(P+5), p.word(A+26)), (1666, (-312) & 65535))
        if t == 835:  # 535 visits after reaching the threshold.
            self.assertEqual((p.word(R), location(p, A), p.byte(A+39)), (0x601, (1744, 415), 64))
        for start in (883, 1085):
            age = t - start
            if 0 <= age < 4:
                self.assertEqual((p.byte(P+127), p.byte(P+128)), ((2, 20), (4, 20), (6, 20), (0, 19))[age])
                if age == 3:
                    self.assertEqual(p.word(P+2), 0x242)
            if 0 <= age < 20:
                self.assertEqual(p.word(W), 0)
            if age == 20:
                self.assertEqual((p.word(W), p.byte(W+10), location(p, W), p.word(W+32)),
                                 (0x201, 4, (1622 if start == 883 else 1655, 428), 0xBEAC))
        if 702 <= t <= 1225:
            expected = 64 if t < 917 else 32 if t < 1106 else 0
            self.assertEqual(p.byte(A+39), expected | (128 if t in (917, 1106) else 0), t)
        if t == 916:
            self.assertEqual((location(p, W), location(p, A)), ((1670, 428), (1672, 384)))
        if t == 917:
            self.assertEqual((location(p, W), location(p, A), p.word(W)), ((1674, 428), (1670, 390), 0x801))
            self.assertLess(pcs.index(0x81CC1F), pcs.index(0x81CC3C))
            self.assertLess(pcs.index(0x81CC3C), pcs.index(0x849E6E))
        if 917 <= t <= 948:
            self.assertEqual((p.byte(A+58), p.byte(A+40)), (max(947-t, 0), 5 if 917 < t <= 947 else 6))
        if t == 1057:
            self.assertEqual((p.word(C), p.byte(C+10), p.word(C+12), location(p, C)), (1, 7, A, (1666, 426)))
        if 1058 <= t <= 1106:
            self._chain(p, t, pcs)
        if t == 1106:
            self.assertEqual((p.word(A+1), p.byte(A+55), p.word(W)), (10, 1, 0x601))
            self.assertNotIn(0x81CC1F, pcs)
            self.assertLess(pcs.index(0x81CC3C), pcs.index(0x81CC4C))
            self.assertLess(pcs.index(0x81CC4C), pcs.index(0x81F280))
        if t == 1107:
            self.assertEqual((p.byte(C+1), p.word(W), location(p, W)), (16, 0x201, (1659, 428)))
        if t == 1128:
            self.assertEqual(p.word(C), 0)
        if 1107 <= t <= 1226:
            self.assertEqual(p.byte(A+52), 1226-t)
            self.assertEqual(len(p.effects), int(t % 4 == 2))
        if t == 1226:
            self.assertLess(pcs.index(0x84A484), pcs.index(0x87FC19))
            self.assertEqual((p.word(A), p.word(R), p.byte(R+7), p.byte(0x1F08)), (0, 0x801, 96, 9))

    def _chain(self, p, t, pcs):
        slots = range(S + 64, S + 384, 32)
        if t == 1106:
            self.assertFalse(p.requests)
            self.assertEqual(pcs.count(0x81F280), 10)
            self.assertEqual([p.byte(s+1) for s in slots], [4] * 10)
            return
        distance = 1630 - p.word(C+5)
        self.assertEqual(p.word(C+49), 1630)
        self.assertEqual(p.requests, [(s, i*distance) for i, s in enumerate(slots, 1)])
        for i, slot in enumerate(slots, 1):
            self.assertEqual((p.byte(slot+11), p.word(slot+12), p.word(slot+26)), (i, C, A))
            self.assertEqual(location(p, slot), (1640 - i*distance//10, 426))
        if t == 1059:
            self.assertEqual((location(p, P), location(p, C)), ((1627, 376), (1624, 426)))
        if 1069 <= t <= 1105:
            self.assertEqual(distance, 54)

    def _late_commands(self, source):
        # Two branches from immediately before the first sequence. At 917
        # the earlier projectile is exactly 28 pixels left of the body.
        for start in (891, 892):
            p = RoomWindow(source)
            for t in range(883, 919):
                pcs = tick(p, buttons(883 + t-start) if start <= t < start+4 else 0)
                if t == 917:
                    self.assertEqual(location(p, A), (1670, 390))
                    self.assertEqual((p.word(P+5), location(p, W), p.word(W), p.byte(A+39)),
                                     (1597, (1642, 428), 0x801, 160) if start == 891
                                     else (1596, (1637, 428), 0x201, 64))
            if start == 891:
                self.assertEqual(p.byte(A+39), 32)
            else:
                self.assertLess(pcs.index(0x81CC1F), pcs.index(0x849E4B))
                self.assertLess(pcs.index(0x849E4B), pcs.index(0x81CC3C))
                self.assertEqual((location(p, W), p.word(W), p.byte(A+39)), ((1641, 428), 0x401, 64))

    def _exit(self, p, t, pcs):
        if 1226 <= t < 1322:
            self.assertEqual((p.word(A), p.word(R), p.byte(R+7)), (0, 0x801, 1322-t))
            return
        if t == 1322:
            self.assertEqual((p.word(A), p.byte(A+10), p.word(R+12), p.word(R)), (1, 77, A, 0xA01))
            return
        if t == 1323:
            self.assertLess(pcs.index(0x87CAC4), pcs.index(0x87FC44))
            self.assertEqual((p.word(A), p.word(R), p.byte(R+7), location(p, R)),
                             (0, 0xC01, 180, (1552, 272)))
        self.assertEqual(pcs.count(0x848000), int(t in ROWS))
        if t in ROWS:
            index = ROWS.index(t)
            self.assertEqual((p.byte(R+4), p.byte(R+7), location(p, R)),
                             (5-index, 20 if index < 5 else 255, (1552, 304+32*index)))
            self.assertLess(pcs.index(0x848000), pcs.index(0x84A484))
            self.assertLess(pcs.index(0x84A484), pcs.index(0x87FC9A))
            self.assertEqual(pcs.count(0x87FC9A), (8, 8, 8, 8, 6, 7)[index])
            self.assertEqual(p.effects, [(R, S + 64 + (index % 2)*32)])
        if 1603 <= t < 1858:
            self.assertEqual((p.word(R), p.byte(R+7)), (0xE01, 1858-t))
        if t == 1858:
            self.assertLess(pcs.index(0x87FCC8), pcs.index(0x828398, pcs.index(0x87FCC8)))
            self.assertEqual((p.word(R), p.byte(0x7EFA75)), (0, 1))
            self.assertEqual([p.word(i) for i in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)], [0, 7424, 256, 543])

    def _return(self, p):
        for t in range(1859, 2109):
            pcs = tick(p, LEFT if t < 2052 else 0, fall=t in (1972, 2027, 2053))
            self.assertEqual((p.byte(P+39), p.byte(0x1F3F)), (32, 1), t)
            self.assertEqual(p.groups, int(t in (1931, 1990)))
            if 1982 <= t <= 1986:
                self.assertEqual((p.byte(0x7EFA61), p.byte(0x7EFA66)),
                                 (int(t >= 1983), int(t >= 1985)))
                self.assertEqual((p.word(A), p.word(I)), (0 if t == 1982 else 1 if t == 1983 else 0x601,
                                                         int(t == 1985)))
            if t == 1985:
                self.assertEqual((p.word(I+10), p.word(I+12)), (13, 0xFA66))
            if t == 1986:
                self.assertEqual((p.word(0x1E4D), p.word(0x1E50)), (1313, 349))
                self.assertLess(pcs.index(0x83EF38), pcs.index(0x83EF65))
                self.assertIn(0x828398, pcs)
            if t >= 1986:
                self.assertEqual((p.word(A), p.word(I), p.byte(0x7EFA66)), (0x601, 0, 1))
                self.assertNotIn(0x83EFB6, pcs)
        self.assertEqual(location(p, P), (1351, 1020))

    def _death(self, p):
        # Keep the same player windows while the death-wait path runs.
        def player(owner):
            _player(CaptureWindow(owner, share=True))

        def run(*stops):
            entry._clear_lists(p)
            p.run(0x809976, stop=(*BOUNDS, *stops), hooks={0x81812E: player}, limit=75000)
            self.assertEqual((p.d, p.s, p.db, p.frames), (0, 0x1FF, 0x86, []))

        run(0x809AD6)
        self.assertEqual((p.pc, p.m, p.ix, location(p, P)), (0x809AD6, 16, 8, (1351, 1026)))
        self.assertEqual((p.byte(P+39), p.word(P+2), p.word(0xD3)), (0, 12, 6))
        # Independent return suffix. No external word read, increment or write.
        p.run(0x809ADF, stop=BOUNDS, limit=4)
        self.assertEqual((p.pc, p.m), (0x809AE1, 8))
        for n in range(1, 192):
            run(0x809B54)
            self.assertEqual((p.byte(0x1F3F), p.byte(0x1F80), p.byte(0x1F99)), (1, 1, 4))
            self.assertEqual((p.pc, p.byte(0x1F0B)),
                             (0x809B85, 0) if n < 191 else (0x809B54, 1))
            self.assertEqual(p.byte(P+139), 31-n if n <= 30 else 191-n)

    def _retry(self, p):
        # Omit fade and display reset calls. Observe the actual spare gate,
        # reset span and next checkpoint initialization.
        p.run(0x809B54, stop=(0x808A45, *BOUNDS),
              hooks=dict.fromkeys((0x808995, 0x808B90), entry._omit), limit=75000)
        self.assertEqual((p.pc, p.byte(0xD2), p.word(0xD3)), (0x808A45, 4, 0))
        self.assertLess(p.trace.index(0x809B59), p.trace.index(0x809B74))
        self.assertEqual(p.trace.count(0x80DB65), 0x9D1)
        self.assertEqual((p.byte(0x1F3F), p.byte(0x1F80), p.byte(0x1F99)), (0, 0, 4))
        markers = (0x7EFA61, 0x7EFA66, 0x7EFA75)
        self.assertEqual([p.byte(a) for a in markers], [1, 1, 1])
        for t in range(175):
            entry._ready_step(p, t)
            self.assertEqual([p.byte(a) for a in markers], [0, 0, 0])
        self.assertEqual((p.word(0xD3), p.byte(P+39), p.byte(0x1F99)), (4, 32, 4))
        q = CaptureWindow(p, share=True)
        q.d = P
        q.run(0x818136, stop=BOUNDS, limit=3000)
        self.assertEqual((q.pc, p.word(P+2)), (0x818246, 34))
        # Separate controlled camera crossing after READY, as in test_x1_cave.
        rows = placements.decode_directory(p.image, placements.DIRECTORIES["X1"])[2][2]
        self.assertEqual(entry._right(p, rows, 1216, 512, 1344), [(19, A), (20, I)])
        sweep(p, 1)
        self.assertEqual((p.word(A), p.word(I), p.byte(I+26), p.byte(I+11)), (0x601, 0x201, 29, 64))
        for n in range(2, 31):
            entry.layers._camera(p, 1536, 512, 1792)
            p.put(P+8, 630, 2)
            sweep(p, n)
            self.assertEqual(p.byte(A+64), int(n == 30))
        self.assertLess(p.trace.index(0x83EFD6), p.trace.index(0x83BC26))
        self.assertEqual((p.byte(I+11), p.byte(I+26), location(p, A+64)), (112, 30, (1784, 616)))


if __name__ == "__main__":
    unittest.main()
