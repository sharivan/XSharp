"""X3 stage 00 CP0. Follow the scripted player, aircraft and fixed actor.

Run the room setup and active gameplay CPU passes in order. A scheduler
grant is supplied after each relevant pass. Only the dialogue job receives
held bit 7. Hold Right after the script releases the player, stopping
before the first window build. This is not a hardware frame or display latency test.
"""
from hashlib import sha256
import os
from struct import pack
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText
from test_x3_stage01_checkpoint import clear_outputs, load_stage, scene


X = 0x09D8
FIXED = 0x0CC8
AIR = 0x0D18
WINDOW = 0x1818


def _start(image):
    p = load_stage(image, 0, stage=0)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.put(0x7EFFC0, 0x8040, 2)
    p.put(0x7EFFC2, 0x20)
    p.run(0x008016, stop=(0x008047,), limit=7500)
    p.run(0x009BA1, stop=(0x009C06,), limit=20000)
    return p


def _xy(p, addr):
    return p.word(addr + 5), p.word(addr + 8)


def _state(p, actor):
    return (p.byte(actor), p.byte(actor + 1), p.byte(actor + 2), p.byte(actor + 3),
            *_xy(p, actor), p.byte(actor + 10), p.byte(actor + 14))


class _WindowEntry:
    """Observe the window controller immediately after the player starts walking."""

    def __init__(self, p, t, rows):
        self.p, self.t, self.rows = p, t, rows

    def __contains__(self, pc):
        if pc in (0x01E5D5, 0x01E668, 0x01E67F):
            p = self.p
            self.rows.append((self.t, pc, p.d, p.db, p.m, p.ix, p.word(p.d),
                              _xy(p, X), p.word(0x1E5D), p.word(0x1E60),
                              p.word(0x1E9D), p.word(0x1EA0), p.byte(0x09CC),
                              p.byte(0x09FF), p.byte(0x1F18), p.byte(0x1F56), p.byte(0x1FB5),
                              p.byte(0x7EFA34), p.byte(0x7EFA48),
                              tuple(p.byte(p.d + i) for i in range(5, 14)),
                              tuple(p.byte(p.d + i) for i in range(0x26, 0x30))))
        return pc in (0x009C57, 0x01E67F)


def flight(image, *, task_origin=0, effects=None):
    """Start t0 at $00:9C40 after READY. Keep summaries instead of a CPU trace."""
    p = _start(image)
    t = -165
    tracks = [sha256() for _ in range(5)]

    def record(index, *values):
        # X3IntroControlTests writes the same signed little-endian 32-bit
        # fields for its independent managed pass. Retain only digests.
        tracks[index].update(pack("<" + "i" * len(values), *values))

    def point(a):
        return (p.byte(a) + (p.word(a + 1) << 8), p.byte(a + 3) + (p.word(a + 4) << 8))

    def motion(a):
        return (*point(a + 4), (p.word(a + 26) ^ 0x8000) - 0x8000,
                (p.word(a + 28) ^ 0x8000) - 0x8000)

    def observe():
        record(1, *motion(X), p.byte(X + 3), p.byte(X + 23) & 127, *point(0x1E5C))
        if 878 <= t <= 1583:
            record(2, int(bool(p.byte(FIXED))), p.byte(FIXED + 2), *motion(FIXED),
                   p.byte(FIXED + 22), p.byte(FIXED + 23) & 127, p.byte(FIXED + 14))
        if 878 <= t <= 1015:
            record(4, (p.byte(0xD18 + 17) >> 1) & 7)
            for address in (0x10D8, 0x1118):
                if p.byte(address):
                    record(4, p.byte(address), p.byte(address + 1), *motion(address),
                           p.byte(address + 22), p.byte(address + 23) & 127,
                           (p.byte(address + 17) >> 1) & 7, p.byte(address + 14))
                else:
                    record(4, *([0] * 10))
            if any(p.byte(0x10D8 + 64 * i) for i in range(2, 9)):
                raise AssertionError("Unexpected third opening weapon")
        if 62 <= t <= 1140:
            for address in (0xDD8, 0xD98, 0xD58, 0xD18):
                event = p.byte(address + 10)
                if p.byte(address) and p.byte(address + 1) == 2 and event in (0x14, 0x17):
                    record(3, event, *motion(address), p.byte(address + 14), p.byte(address + 23) & 127)
                else:
                    record(3, *([0] * 7))
    results = dict(ready=None,
                   jobs=[], player=[], fixed=[], aircraft=[], latch=[], camera=[], shots=[],
                   windows=[], air=[], intro=[], final=[], calls={}, emitted=[], checkpoints=[], entry=[])
    old = {}
    sites = (0x04811F, 0x049592, 0x0495EC, 0x049633, 0x07C346, 0x049672, 0x049685,
             0x0496DC, 0x0496E8, 0x049702, 0x02F5AB, 0x04976E, 0x04977C, 0x04A407, 0x04A450, 0x03A908,
             0x0497AB, 0x03A85C, 0x03A8C4, 0x03A8F6, 0x03A90B, 0x03A926, 0x03A970,
             0x03A984, 0x03A99D, 0x03A9A7, 0x03BAEE, 0x03A9FF, 0x049752)

    def transition(name, key, *extra):
        if name not in old or old[name] != key:
            results[name].append((t, key, *extra))
        old[name] = key

    def visit():
        nonlocal t
        t += 1
        if t > 2100:
            raise ValueError("Stage 00 did not yield control")
        p.d = 0
        if p.word(0xA4):
            p.run(0x7E2239, stop=(0x7E22CC,), limit=12000)
        if p.word(0xA6):
            p.run(0x7E244E, limit=12000)
        if p.word(0xA4) or p.word(0xA6):
            raise ValueError(f"Undrained transfer lists at {t}")
        if t < 0:
            clear_outputs(p)
            p.run(0x009BA1, stop=(0x009C16,), limit=20000)
            record(0, *point(X + 4), *point(0x1E5C))
            if bool(p.byte(0x1CF8)) != (t < -1):
                raise ValueError("Unexpected READY lifetime")
            if t == -1:
                p.run(0x008590)
                p.run(0x0085C5)
                results["ready"] = (p.word(0x1E5D), p.word(0x1E60), p.word(0x1FAE), p.word(0x1FB5))
            return
        if "exit" in results:
            clear_outputs(p)
            p.put(0xA8, 0x100, 2)
            p.put(0x09CB, t + task_origin)
            p.run(0x009C40, stop=_WindowEntry(p, t, results["entry"]), limit=40000)
            if t == 1850 or 0x3DFF59 in p.trace or (0x061FB5, 1) in p.writes:
                results["checkpoints"].append((t, p.word(X + 5), p.byte(0x1FB5), 0x3DFF59 in p.trace))
            if p.pc == 0x01E67F:
                results["preserved"] = tuple(p.word(a) for a in (0x0964, 0x0967, 0x095D, 0x0960))
                results["records"] = tuple(p.byte(a) for a in range(0x08ED, 0x08FB))
            elif p.pc == 0x009C57:
                p.put(0x1F38, 0)
            else:
                raise ValueError("Unexpected stop before the window build")
            return
        p.put(0xA8, 0, 2)
        camera = p.word(0x1E5D)
        aircraft = _xy(p, AIR)
        scene(p, t + task_origin)
        if effects is not None and 1 <= t <= 1160:
            effects.append((t, bytes(p.byte(i) for i in range(0x1D18))))
        observe()
        here = {i.bus for i in p.executed.values()}
        for pc in sites:
            if pc in here:
                results["calls"].setdefault(pc, []).append(t)
        transition("player", p.word(X + 2), *_xy(p, X), camera, p.byte(X + 78))
        transition("fixed", p.word(FIXED + 2), *_xy(p, FIXED), p.byte(FIXED))
        transition("aircraft", p.word(AIR), p.byte(AIR + 10), *_xy(p, AIR))
        transition("latch", p.byte(0x1F3F), p.byte(0x1F45), p.byte(0x1F4F))
        transition("windows", p.word(WINDOW + 2), p.byte(WINDOW), p.byte(WINDOW + 10))
        if 0x0496AF in here:
            results["air"].append((t, *_xy(p, X), *aircraft, *_xy(p, AIR)))
        if 0x0496D9 in here:
            results["shots"].append((t, p.byte(0x09CC), p.byte(X + 53), p.byte(0x1F1E)))
            results["emitted"].append((t, p.word(0x10D8), p.byte(0x10E2), p.byte(0x1114), *_xy(p, 0x10D8)))
        if here.intersection((0x0496E8, 0x03A85C, 0x049702, 0x03A9FF)):
            results["intro"].append((t, *_state(p, FIXED), camera, p.word(0x1E5D)))
        if t < 3 or 987 <= t <= 1138:
            results["camera"].append((t, camera, p.word(0x1E5D), p.word(0x1E60), p.word(0x1E6E),
                                      p.word(0x1E7E), p.byte(0x1FB5), p.byte(0x1F18)))
        if 0x0497AB in here or 0x049752 in here:
            results["final"].append((t, p.byte(0x1F45), p.byte(0x1F4F), p.word(0x09D6),
                                     p.word(0x1F54), p.byte(X + 48), p.byte(X + 100), p.byte(X + 125)))
        if 0x049633 in here:
            results["children"] = (p.word(0x1F57), p.word(0x1838), p.byte(0x1842),
                                   p.trace.index(0x049633) < p.trace.index(0x07C346))
        if 0x049702 in here:
            i = next(i for i in p.executed.values() if i.bus == 0x049712)
            results["word"] = (i.m, i.x, i.operand, p.word(X + 0x6F), p.word(X + 0xAD),
                               p.word(X + 0x64), p.word(X + 0x1E),
                               tuple(v for a, v in p.writes if a & 65535 == X + 0x1E))
        if t == 1583 and p.trace.index(0x03A9FF) >= p.trace.index(0x049752):
            raise ValueError("The fixed actor must release before the player in this pass")
        if t == 878 and 0x03A85C in here:
            raise ValueError("The new fixed actor ran before the next pass")
        p.put(0x1F38, 0)

    def between():
        visit()
        p.put(0x09CB, t + task_origin - 1)

    while True:
        visit()
        if p.pc == 0x01E67F:
            break
        if t >= 0 and "exit" not in results and p.byte(X + 2) != 0x5A:
            results["exit"] = (t, *_xy(p, X), p.byte(0x1FB5), p.byte(0x1F18),
                               p.word(0x1E5D), p.word(0x1E60), p.word(0x1E9D), p.word(0x1EA0))
        if p.byte(0x40) or p.byte(0x60):
            if p.byte(0x40) and p.byte(0x60):
                raise ValueError("More than one task requested")
            slot = 0x10 if p.byte(0x40) else 0x30
            entry = p.word(0x32 + slot)
            if (slot, entry) not in ((0x10, 0xB1FC), (0x10, 0xB51C), (0x30, 0xE624)):
                raise ValueError("Unexpected stage 00 task")
            start = t
            q = MaohText(p, 0 if slot == 0x30 else 4096, between)
            q.isolated = slot
            p.put(0x09CB, t + task_origin - 1)
            q.run(0x0080FB, stop=Retired(q), limit=300000)
            if q.s != p.word(0x36 + slot):
                raise ValueError("Task stack did not return to its own base")
            results["jobs"].append((start, t, entry, q.admissions, q.s, q.trace.count(0x00B75A),
                                    q.trace.count(0x00E921), q.trace.count(0x00E78C), p.byte(0x1F18)))
    results["tracks"] = tuple(track.hexdigest() for track in tracks)
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3IntroFlightTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_flight_uses_previous_aircraft_position_then_splits_the_two_landings(self):
        a = flight(self.image)
        self.assertEqual((
            "e8d6c8d5a944e26e6269f2c33085c04c17a4cba209faab03c72d1fc613fb245a",
            "764ad891e91abfdcdfc0b655079976db3833c196b0871ec14749d8af4080e67b",
            "c408913981cd87c252a5e424c3a574d7429ce8b4e2757f90948048b001260759",
            "ce12ed3d8f8df2d2687328e48e8df9ac0b620f3ef7b440f704ddc460c9bbd279",
            "6005756ec0194e6bb31ad2a4d1f1dc567ecf5cfddc247c23d366ebdd7fca8cc1"
        ), a["tracks"])
        self.assertEqual((582, 256, 0, 0), a["ready"])
        self.assertEqual([
            (0, 0x005A, 592, 256, 582, 0), (1, 0x025A, 616, 448, 584, 60),
            (61, 0x045A, 712, 448, 702, 0), (62, 0x065A, 714, 448, 704, 0),
            (526, 0x085A, 1642, 448, 1632, 60), (586, 0x0A5A, 1762, 448, 1752, 0),
            (587, 0x0C5A, 1764, 448, 1754, 0), (750, 0x0E5A, 2112, 448, 2080, 0),
            (801, 0x105A, 2239, 371, 2182, 0), (814, 0x125A, 2272, 368, 2208, 60),
            (874, 0x145A, 2424, 368, 2328, 0), (990, 0x165A, 2656, 368, 2560, 0),
            (1147, 0x185A, 2656, 1199, 2560, 60), (1207, 0x1A5A, 2656, 1199, 2560, 0),
            (1583, 0x1C5A, 2656, 1199, 2560, 20), (1603, 0x1E5A, 2656, 1199, 2560, 220),
            (1823, 0x205A, 2656, 1199, 2560, 0), (1824, 0, 2656, 1199, 2560, 0),
        ], a["player"])
        self.assertEqual([
            (0, 0, 0, 0, 0), (62, 0x0201, 20, 0, 0), (441, 0x0401, 20, 1402, 565),
            (443, 0, 20, 1402, 565), (587, 0x0201, 23, 1626, 384),
            (1138, 0x0401, 23, 2690, 1174), (1140, 0, 23, 2690, 1174),
        ], a["aircraft"])
        self.assertEqual((AIR, 0x201, 0x13, True), a["children"])
        self.assertEqual(list(range(802, 991)), [r[0] for r in a["air"]])
        for t, x, y, old_x, old_y, new_x, new_y in a["air"]:
            self.assertEqual((old_x - 32, old_y - 16), (x, y), t)
            self.assertNotEqual((new_x, new_y), (old_x, old_y), t)
        self.assertEqual((16, 16, "#$1805", 0, 0x1806, 0, 64, (0, 64, 64, 64)), a["word"])
        self.assertEqual([
            (0, 0, 0, 0, 0), (879, 2, 2594, 480, 1), (908, 4, 2565, 385, 1),
            (966, 6, 2664, 384, 1), (971, 8, 2694, 371, 1), (1015, 10, 2694, 500, 1),
            (1135, 12, 2694, 1191, 1), (1195, 14, 2694, 1191, 1),
            (1494, 16, 2694, 1191, 1), (1554, 18, 2694, 1191, 1),
            (1562, 20, 2694, 1191, 1), (1582, 22, 2694, 978, 1),
        ], a["fixed"])
        self.assertEqual([
            (878, 1, 0, 0, 0, 0, 0, 1, 0, 2336, 2338),
            (879, 1, 0, 2, 0, 2594, 480, 1, 0, 2338, 2340),
            (990, 1, 0, 8, 0, 2694, 375, 1, 129, 2560, 2560),
            (1583, 0, 0, 22, 0, 2694, 978, 1, 0, 2560, 2560),
        ], a["intro"])
        shots = list(range(879, 984, 8))
        self.assertEqual([(t, (t + 1) & 255, 1, 1) for t in shots], a["shots"])
        # Observe the first slot after the pool pass. It is not reserved to each new shot.
        self.assertEqual([(t, 0x0801, 0, 66, 2452 + 16 * i, 366) for i, t in enumerate(shots[:-1])]
                         + [(983, 0x0801, 2, 7, 2694, 363)], a["emitted"])
        self.assertEqual({
            0x04811F: [0], 0x049592: [1], 0x0495EC: [62], 0x049633: [587],
            0x07C346: [587], 0x049672: list(range(751, 802)), 0x049685: [801],
            0x0496DC: list(range(875, 991)), 0x0496E8: [878], 0x049702: [990],
            0x02F5AB: [987], 0x04976E: [1603], 0x04977C: [1603],
            0x04A407: shots, 0x04A450: shots, 0x03A908: [966], 0x0497AB: [1824],
            0x03A85C: [879], 0x03A8C4: [908], 0x03A8F6: [966],
            0x03A90B: list(range(967, 972)), 0x03A926: list(range(972, 1016)),
            0x03A970: list(range(1016, 1136)), 0x03A984: [1135], 0x03A99D: [1195],
            0x03A9A7: [1195], 0x03BAEE: [1494], 0x03A9FF: [1583], 0x049752: [1583],
        }, a["calls"])
        self.assertEqual([
            (-164, -163, 0xB51C, 2, 383, 1, 0, 0, 0), (1, 9, 0xB1FC, 9, 383, 2, 0, 0, 10),
            (526, 535, 0xB1FC, 10, 383, 1, 0, 0, 11), (1287, 1443, 0xE624, 157, 511, 0, 119, 2, 11),
            (1583, 1584, 0xB51C, 2, 383, 1, 0, 0, 11), (1603, 1608, 0xB1FC, 6, 383, 2, 0, 0, 0),
        ], a["jobs"][:-1])
        self.assertEqual((1905, 1910, 0xB1FC, 6, 383), a["jobs"][-1][:5])
        self.assertEqual([(0, 0, 2, 2), (1195, 128, 2, 3), (1493, 0, 3, 3)], a["latch"])
        self.assertEqual([
            (0, 0, 1, 18), (1195, 2, 1, 42), (1197, 4, 1, 42), (1198, 0, 1, 42),
            (1287, 2, 1, 42), (1444, 4, 1, 42), (1493, 6, 1, 42), (1494, 0, 0, 42),
        ], a["windows"])
        cameras = {r[0]: r[1:] for r in a["camera"]}
        self.assertEqual((2554, 2556, 256, 2560, 1024, 0, 11), cameras[987])
        self.assertEqual((2558, 2560, 256, 2560, 1024, 0, 11), cameras[989])
        self.assertEqual((2560, 2560, 256, 2560, 1024, 0, 11), cameras[990])
        self.assertEqual([256, 257, 1022, 1024], [cameras[t][2] for t in (1000, 1001, 1137, 1138)])
        self.assertEqual([(1583, 3, 3, 0x3650, 0, 1, 0, 2), (1824, 0, 0, 0, 0, 0, 0, 0)], a["final"])
        self.assertEqual((1824, 2656, 1199, 0, 0, 2560, 1024, 768, 1024), a["exit"])

        self.assertEqual((0, 0, 0xA800, 0x1100), a["preserved"])
        self.assertEqual((0, 0x40, 0x26, 12, 9, 0, 0x7F, 0, 0x40, 0x27, 19, 9, 0, 0x7F),
                         a["records"])
        self.assertEqual([(1850, 2688, 0, False), (1851, 2689, 1, True)], a["checkpoints"])
        self.assertEqual([(1970, 0x01E5D5, 1), (1971, 0x01E5D5, 0x201), (1972, 0x01E5D5, 0x401),
                          (1972, 0x01E668, 0x401), (1972, 0x01E67F, 0x401)],
                         [(r[0], r[1], r[6]) for r in a["entry"]])
        for row in a["entry"][-2:]:
            self.assertEqual((0x1518, 6, 8, 8, 0x401, (2931, 1199), 2816, 1024, 896, 1024, 0xB5,
                              16, 1, 1, 1, 1, 0, (0, 12, 0, 96, 4, 9, 0, 0x34, 0xFA)), row[2:-1])
        self.assertEqual((0, 255, 128, 4, 96, 4, 1, 96, 0, 0), a["entry"][-2][-1])
        self.assertEqual((255, 255, 128, 4, 96, 4, 1, 96, 0, 1), a["entry"][-1][-1])

    def test_effects_across_the_two_camera_waits_and_through_carrier_impact(self):
        from linux_x3_flight import effect_fingerprint
        # The cold start reaches t0 with $09CB=$F6. $09CC is still 1.
        # Keep this independent of the original visit-zero test.
        rows = []
        flight(self.image, task_origin=0xF6, effects=rows)
        self.assertEqual(1160, len(rows))
        self.assertEqual({
            "visible": [2219, 1681],
            "actors": "3c509de54666ca6e60c64f1aef1160c12ed8afecc353b7de1a3d92e0e1e99668",
            "seeds": "60b0cfed11792395c1b50960a25fd632ffa14b054668ddcc9cf7abd3ac52289a",
        }, effect_fingerprint(rows))

    def test_first_descending_integer_uses_the_sign_after_motion_for_both_actors(self):
        for actor, phase, begin, end, threshold in (
                (X, 0x0E5A, 0x049672, 0x049695, 368),
                (FIXED, 2, 0x03A8B1, 0x03A8D2, 376)):
            for y, speed, gravity, moved, passed in (
                    (threshold, 0, 0, threshold, False),
                    (threshold - 1, 0xFFFF, 0, threshold - 1, False),
                    (threshold, 0xFFFF, 0, threshold, True),
                    (threshold - 1, 0xFF00, 0, threshold, True),
                    (threshold - 1, 0xFF01, 1, threshold, True),
                    (threshold + 0x7FFF, 0xFFFF, 0, threshold + 0x7FFF, True),
                    (threshold + 0x8000, 0xFFFF, 0, threshold + 0x8000, False)):
                with self.subTest(actor=actor, y=y, speed=speed, gravity=gravity):
                    p = Probe(self.image, d=actor, db=6)
                    for offset, value in ((2, phase), (8, y), (0x1C, speed), (0x1E, gravity)):
                        p.put(actor + offset, value, 2)
                    if actor == X:
                        p.put(X + 0x69, 0xA0)
                        p.put(X + 0x6F, 0x50)
                        p.put(X + 0xAD, 0x1234, 2)
                    p.run(begin, stop=(end,), limit=2000)
                    self.assertEqual((end, 8, 8, actor, 6), (p.pc, p.m, p.ix, p.d, p.db))
                    self.assertEqual(moved, p.word(actor + 8))
                    self.assertEqual((speed - gravity) & 65535, p.word(actor + 0x1C))
                    self.assertEqual(phase + (512 if actor == X else 2) * passed, p.word(actor + 2))
                    self.assertEqual(passed, 0x04B967 in p.trace)
                    if actor == X:
                        self.assertEqual((0xE0, 0x126F) if passed else (0xA0, 0x1234),
                                         (p.byte(X + 0x69), p.word(X + 0xAD)))

    def test_exact_create_and_word_transition_are_independent_camera_tests(self):
        for camera, create, advance in (
                (2335, False, False), (2336, True, False), (2337, False, False),
                (2559, False, False), (2560, False, True), (2561, False, True),
                (0x89FF, False, True), (0x8A00, False, False)):
            for active, phase, pose in ((0, 0x14, 0), (1, 0x14, 0x50), (255, 255, 0x3450)):
                with self.subTest(camera=camera, active=active):
                    p = Probe(self.image, d=X, db=6)
                    p.put(0x1E5D, camera, 2)
                    for offset, value in ((0, 0x7600 + active), (2, 0xB904), (10, 0x0500),
                                          (5, 0x0123), (8, 0x2345)):
                        p.put(FIXED + offset, value, 2)
                    for offset, value in ((3, 0x8600 + phase), (26, 0x1234), (28, 0xABCD),
                                          (30, 0x43EF), (100, 0x9BEF), (111, pose), (173, 0x1234)):
                        p.put(X + offset, value, 2)
                    p.run(0x0496DC, stop=(0x0496AF,), limit=2000)
                    width = 8 if create else 16
                    self.assertEqual((0x0496AF, width, width, X, 6), (p.pc, p.m, p.ix, p.d, p.db))
                    self.assertEqual(((active + 1) & 255, 0, 0x501) if create else
                                     (0x7600 + active, 0xB904, 0x500),
                                     tuple(p.word(FIXED + i) for i in (0, 2, 10)))
                    self.assertEqual((0x123, 0x2345), _xy(p, FIXED))
                    self.assertEqual(0x8600 + phase + 2 * advance, p.word(X + 3))
                    self.assertEqual((0, 0, 0x4300, 0, 0x1806 + pose) if advance else
                                     (0x1234, 0xABCD, 0x43EF, 0x9BEF, 0x1234),
                                     tuple(p.word(X + i) for i in (26, 28, 30, 100, 173)))
                    self.assertEqual(advance, 0x04B8F4 in p.trace)
                    self.assertNotIn(0x049714, p.trace)  # High byte of the immediate.

    def test_fixed_actor_follows_the_pointer_before_testing_camera_sign(self):
        for camera, detach in ((2511, False), (2512, True), (2513, True),
                               (0x89CF, True), (0x89D0, False)):
            p = Probe(self.image, d=FIXED, db=6)
            p.put(FIXED + 2, 4)
            p.put(0x1E5D, camera, 2)
            p.put(0x1F57, AIR, 2)
            # An intentionally inactive owner. The position reads ignore its header.
            p.put(AIR + 5, 0xFFF8, 2)
            p.put(AIR + 8, 384, 2)
            p.run(0x03A8D6, stop=(0x03BB04, 0x03BB11))
            self.assertEqual((16, 384), _xy(p, FIXED))
            self.assertEqual((0x03BB04, 6, 0x600, 0x380) if detach else (0x03BB11, 4, 0, 0),
                             (p.pc, p.byte(FIXED + 2), p.word(FIXED + 26), p.word(FIXED + 28)))
            self.assertEqual((8, 8, FIXED, 6), (p.m, p.ix, p.d, p.db))
            if detach:
                self.assertEqual(0x72, p.a & 255)

    def test_text_30_poll_and_retirement_depend_on_when_hold_is_supplied(self):
        for delay, count in ((0, 157), (160, 277), (300, 411), (None, 177)):
            p = Probe(self.image, db=6, a=0x30)
            p.put(0x66, p.word(0x06806D), 2)
            p.run(0x00E97B)
            q = MaohText(p, 9999 if delay is None else delay)
            q.run(0x0080FB, stop=(0x00E7A9,) if delay is None else Retired(q), limit=250000)
            self.assertEqual(count, q.admissions)
            self.assertEqual((0xE7A9, 1, 60, 0x101, 3) if delay is None else
                             (0x811B, 2, 119, 0x100, 0),
                             (q.pc, q.trace.count(0x00E78C), q.trace.count(0x00E921),
                              q.word(0x1F50), q.byte(0x60)))
