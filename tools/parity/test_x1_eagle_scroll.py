"""X1 stage $05, effect $2F and the following type-zero support visit.

The checkpoint cases reuse the bounded stage-entry harness. The crossing
selects the camera and player samples explicitly. It does not play a route.
Only CPU-side transfers are checked, including the normal HDMA publisher.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_hdma_tables as hdma
import native_placements as placements
from native_probe import Probe
from test_x1_bank83_riders import SMALL, visit
import test_x1_stage_admission as entry


BRIDGE = 0x80F536
RATES = 0x86E26A
PROGRAM = 0x86E2AA
TRACK = 0x7FD084
FIRST = 0x7FD000
CHANNEL = (0x42, 0x0F, 0x000B02, 0x7F)
SUPPORTS = (0x1628, 0x1658, 0x1688)


def _require(value, message):
    if not value:
        raise ValueError(message)


class EagleProbe(Probe):
    """Collect data reads independently of instruction coverage."""
    def __init__(self, image):
        self.reads = []
        super().__init__(image, db=0x86)
        self.put(0x1F7A, 5)
        self.run(0x80DB70, limit=4000)
        self.run(0x80DB87, limit=30000)
        self.reads.clear()

    def byte(self, addr):
        if 0x86E1F5 <= addr < 0x86E2C4 and self.trace:
            self.reads.append((self.trace[-1], addr))
        return super().byte(addr)


def stage_rows(image):
    return placements.decode_directory(image, placements.DIRECTORIES["X1"])[5][2]


def _checkpoint(image, events, point, previous):
    # The previous player X may come from an earlier scene. Preserve the
    # distinction between a zero-initialized harness and a saved position.
    p = entry.foreground(image, 5)
    p.put(0xBCA, previous, 2)
    for addr, value in ((0x1F81, point), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                        (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(addr, value)
    claims = []
    for t in range(11):
        entry._ready_step(p, t)
        if 1 <= t <= 8:
            claims.extend((t, i, s) for i, s in preload.claims(p, events))
        _require(0x83FACF not in p.trace and p.word(0xBCA) == previous, "Unexpected early update")
    return p, claims


def _activate(p, slot=SMALL, clock=1):
    visit(p, clock, slot, BRIDGE)
    _require((p.pc, p.db, p.d, p.m, p.ix, p.s) == (BRIDGE + 4, 0x86, slot, 8, 8, 0x1FF),
             "Wrong $2F bridge return")


def _top(p, slot=SMALL):
    return p.byte(slot + 7) | p.word(slot + 8) << 8


def _line_table(p, first, base=0x0B52):
    for index in range(8):
        at = base + 3 * index
        count, pointer = (0xA0, first & 65535) if index < 7 else (1, 0xD040)
        _require((p.byte(at), p.word(at + 1)) == (count, pointer), "Wrong indirect run")
    _require(p.word(base + 24) == 0, "Missing HDMA terminators")


def eagle_cycle(image, *, continuous=False):
    """Replay all twelve transitions, with an optional uninterrupted 1408-visit pass.

    In the shorter pass fast-forward only the countdown. Both versions
    compare the actual row order and independently integrated 24-bit values
    on every executed update, including the one following a rate change.
    """
    p = EagleProbe(image)
    events = stage_rows(image)
    steps, p = preload.preload(p, dict(index=1, camera=(3312, 0)), events)
    slot = SMALL + 32
    _require(steps[3][-1] == (54, slot), "Missing CP1 effect")
    p.put(0xBAD, 3440, 2)
    p.put(0x1E8D, 1024, 2)
    for offset in (0x40, 0x82):
        p.put(FIRST + offset, 0x5510 + offset, 2)
    raw = asm.read(image, RATES, 64)
    speeds = [int.from_bytes(raw[i:i + 2], "little", signed=True) for i in range(0, 64, 2)]
    delta = [0] * 32
    factor, count, cursor, command = 1, 128, 0, 0
    chronology = []
    tick = visits = 0
    while tick < 1408:
        if not continuous and visits % 2 and count > 1:
            tick += count - 1
            count = 1
            p.put(slot + 0x11, 1, 2)
        tick += 1
        visits += 1
        _activate(p, slot, visits)
        screen = 1024 + visits
        top = -((visits - 1) // 2) & 65535
        _require((p.word(0x1E8D), p.word(0xB8), p.word(0x1E90), p.word(0xBA), _top(p, slot))
                 == (screen, screen, top, top, 128 * visits), "Scroll integration")
        first = FIRST + (0 if visits % 2 else 0x42)
        _require((p.word(slot + 4), p.byte(slot + 6)) == (first & 65535, 0x7F), "Output buffer")
        _line_table(p, first)
        for row in range(32):
            delta[row] += speeds[row] * factor
            source = TRACK + 3 * row
            accumulated = p.byte(source) | p.word(source + 1) << 8
            dest = first + 2 * ((row - top) & 31)
            _require((accumulated, p.word(dest)) == (delta[row] & 0xFFFFFF,
                                                      (screen + (delta[row] >> 8)) & 65535),
                     "Unexpected accumulation or row rotation")
        count -= 1
        if not count:
            if cursor == 24:
                cursor = 0
            value = int.from_bytes(asm.read(image, PROGRAM + cursor, 2), "little")
            command, count = value & 15, value & 0xFFF0
            cursor += 2
            chronology.append((tick, command, count))
            factor = {0: 1, 2: -1, 4: 0}[command]
        _require((p.byte(slot + 0x0B), p.word(slot + 0x11), p.byte(slot + 0x0E))
                 == (command, count, cursor), "Command boundary")
        _require(all(p.word(0x7FD0E7 + 2 * i) == speed * factor & 65535
                     for i, speed in enumerate(speeds)), "Rate sign or selector")
    _require((p.word(FIRST + 0x40), p.word(FIRST + 0x82)) == (0x5550, 0x5592),
             "Unexpected transfer tail write")
    return chronology, p


def eagle_crossing(image, *, continuous=False):
    """Controlled rightward scans from the CP1 effect with no support contact.

    Replay the occupied columns at camera 5184..5376. The last support
    remains at screen x=0 while X moves from 5712 to 5713. The optional
    denser control advances every intervening camera pixel separately.
    """
    events = stage_rows(image)
    p, _ = _checkpoint(image, events, 1, 0)
    entry._ready_step(p, 11)
    slot = SMALL + 32
    claims = []
    rows = []
    cameras = range(5184, 5584) if continuous else (5184, 5248, 5312, 5376, 5496, 5568)
    for t, (left, x) in enumerate([*((k, k + 128) for k in cameras), (5584, 5712)] + [(5584, 5713)] * 19):
        if left < 5584:
            claims.extend(entry._right(p, events, left, 96, x))
        entry.layers._camera(p, left, 96, x)
        p.put(0xBB0, 120, 2)
        p.put(0xBCA, x - 1 if x < 5713 or not p.byte(0x1F45) else x, 2)
        p.put(0xB9C, t & 255)
        entry._clear_lists(p)
        p.d = 0
        p.put(0xBCF, 16)
        p.put(0x1F19, 1)  # Skip player terrain and camera motion for these samples.
        p.run(0x80D25A, stop=(0x80D2AD, *entry.STOP), limit=70000)
        _require(p.pc == 0x80D2AD and p.s == 0x1FF and 0x83FACF in p.trace, "Unexpected sweep exit")
        _require(all(not p.byte(s + 0x2C) for s in SUPPORTS), "Unexpected rider")
        if left == 5584:
            active = [s for s in SUPPORTS if p.byte(s)]
            _require(active == [SUPPORTS[-1]], "Wrong surviving support")
            s = active[0]
            rows.append(dict(player=x, trigger=p.byte(0x1F45), minimum=p.word(0x1E5E),
                             mode=p.byte(slot + 3), speed=p.word(slot + 0x1C),
                             support=p.byte(s + 1), timer=p.byte(s + 11), vy=p.word(s + 0x1C),
                             y256=_top(p, s), pcs=tuple(k for k in p.trace if k in
                                                        (0x87EEE9, 0x87EF14, 0x83FCEB, 0x84A311, 0x83FD10))))
    return claims, rows


CYCLE = [(128, 0, 96), (224, 4, 128), (352, 2, 96), (448, 4, 128),
         (576, 2, 64), (640, 4, 144), (784, 2, 64), (848, 4, 144),
         (992, 0, 64), (1056, 4, 160), (1216, 0, 64), (1280, 4, 128), (1408, 0, 96)]
CLAIMS = [(94, 0x1628), (95, 0x1658), (96, 0x1688), (97, 0x0E68)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "X1 USA required")
class EagleScroll(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.events = stage_rows(cls.image)

    def first(self):
        p = EagleProbe(self.image)
        self.assertEqual(entry._right(p, self.events, 320, 900, 448), [(11, SMALL)])
        return p

    def test_checkpoint_effect_pass_and_previous_x(self):
        for point, previous, jump in ((1, 0, False), (2, 0, True), (2, 5712, True),
                                      (2, 5713, False), (2, 6800, False)):
            with self.subTest(point=point, previous=previous):
                p, claims = _checkpoint(self.image, self.events, point, previous)
                slot = SMALL + 32 if point == 1 else SMALL
                self.assertEqual(claims, ([(4, 52, SMALL), (4, 53, 0x1D08), (4, 54, slot)] if point == 1 else
                                          [(4, 103, SMALL), (4, 104, SMALL + 32)]))
                minimum = 0 if point == 1 else 6656
                self.assertEqual((p.word(0xBAD), p.word(0x1E5E), p.word(slot + 8), p.word(0x1E8D)),
                                 (3440 if point == 1 else 6800, minimum, 128, 1024))
                entry._ready_step(p, 11)
                self.assertEqual([a for a in p.trace if a in (0x80D35B, 0x80F536, 0x83FACF, 0x83FCEB)],
                                 [0x80D35B, 0x80F536, 0x83FACF] + ([0x83FCEB] if jump else []))
                self.assertEqual((p.word(0x1E8D), p.word(0x1E90), _top(p, slot)), (1025, 0, 128))
                self.assertEqual((p.byte(slot + 3), p.word(slot + 0x1C), p.byte(0x1F45), p.word(0x1E5E)),
                                 (2, 132, 2, 5584) if jump else (0, 128, 0, minimum))
                if jump:
                    self.assertEqual([p.byte(k) for k in (0x1E78, 0x1E79, 0x1E82, 0x1E7E)], [1, 255, 3, 1])
                entry._clear_lists(p)
                self.assertEqual(hdma.display(p), ({3: CHANNEL}, []))
                _line_table(p, FIRST, 0x0B02)

    def test_high_placement_byte_and_alternating_published_buffers(self):
        p = self.first()
        # The scanner retained the step from 319 to 320. Its +1 combines with
        # one pixel of drift. +$09 survives STZ.w +$07 for this 1024-high marker.
        p.put(FIRST + 0x40, 0x9876, 2)
        for t, left in enumerate((320, 315, 315), 1):
            if t > 1:
                p.put(0x1E6A, p.word(0x1E4D), 2)
                p.put(0x1E4D, left, 2)
            _activate(p, clock=t)
            self.assertEqual((p.word(0xB8), p.word(0xBA), _top(p)),
                             ((left - 319 + t) & 65535, (-799 - (t - 1) // 2) & 65535, 1024 * 256 + 128 * t))
            self.assertEqual(hdma.display(p), ({3: CHANNEL}, []))
            _line_table(p, FIRST + (0 if t % 2 else 0x42), 0x0B02)
            self.assertEqual(p.word(FIRST + 0x40), 0x9876)

    def test_retirement_rectangle_and_duplicate_do_not_clear_the_same_channel(self):
        seed = self.first()
        for x, y, released in ((799, 1182, False), (799, 1183, True), (800, 1183, False)):
            p = deepcopy(seed)
            p.put(0xBAD, x, 2)
            p.put(0xBB0, y, 2)
            visit(p, 1, SMALL, BRIDGE)
            self.assertEqual((0x828387 in p.trace, p.m, p.ix), (released, 8, 16 if released else 8))
            self.assertEqual([p.byte(a) for a in (SMALL, preload.OCCUPANCY + 5 * 11, 0xABD)],
                             [0 if released else 1] * 3)
            self.assertEqual(0x83FB79 in p.trace, not released)
        p = seed
        _activate(p)
        self.assertEqual(entry._right(p, self.events, 3168, 0, 3296)[-1], (54, SMALL + 64))
        visit(p, 2, SMALL + 64, BRIDGE)
        self.assertIn(0x83FADA, p.trace)
        self.assertNotIn(0x83FAF2, p.trace)
        self.assertEqual((p.byte(SMALL), p.byte(SMALL + 64), p.byte(preload.OCCUPANCY + 270),
                          p.byte(0xABD), p.ix), (1, 0, 0, 1, 16))

    def test_signed_rows_command_reads_and_low_only_sentinel(self):
        chronology, p = eagle_cycle(self.image)
        self.assertEqual(chronology, CYCLE)

        def seen(pc):
            return [a for k, a in p.reads if k == pc]

        self.assertEqual(seen(0x83FAF2), list(range(0x86E263, RATES)))
        rates = [RATES + i + b for i in range(62, -1, -2) for b in (0, 1)]
        self.assertEqual(seen(0x83FB5E), rates * 5)
        self.assertEqual(seen(0x83FC6F), rates * 3)
        self.assertEqual(seen(0x83FC3B), list(range(PROGRAM, PROGRAM + 25, 2)) + [PROGRAM])
        self.assertEqual(seen(0x83FC4C), list(range(PROGRAM, PROGRAM + 24)) + [PROGRAM, PROGRAM + 1])
        self.assertEqual({a for k, a in p.reads}, set(range(0x86E263, 0x86E2C3)))

    def test_crossing_occurs_after_support_sampling_and_triggers_delayed_fall(self):
        claims, rows = eagle_crossing(self.image)
        self.assertEqual(claims, CLAIMS)
        self.assertEqual([(r["player"], r["trigger"], r["minimum"], r["speed"], r["support"]) for r in rows[:3]],
                         [(5712, 0, 0, 128, 2), (5713, 2, 5584, 132, 2), (5713, 2, 5584, 136, 4)])
        self.assertEqual(rows[1]["pcs"], (0x87EEE9, 0x83FCEB, 0x84A311, 0x83FD10))
        self.assertEqual(rows[2]["pcs"], (0x87EEE9, 0x83FD10))
        self.assertEqual([r["timer"] for r in rows[2:-1]], list(range(16, -1, -1)))
        self.assertEqual({(r["y256"], r["vy"]) for r in rows[:-1]}, {(272 * 256, 0)})
        self.assertEqual((rows[-1]["y256"], rows[-1]["vy"], rows[-1]["pcs"]),
                         (272 * 256 + 64, 0xFFC0, (0x87EF14, 0x83FD10)))

    def test_crossing_gate_and_late_boss_flag_leave_this_ticks_displacement_intact(self):
        seed = self.first()
        for trigger in (0, 1, 2):
            p = deepcopy(seed)
            p.put(0xBAD, 5713, 2)
            p.put(0xBCA, 5712, 2)
            p.put(0x1F45, trigger)
            p.put(0x1F42, 1)
            _activate(p)
            initial = 128 if trigger else 132
            self.assertEqual((0x84A311 in p.trace, p.byte(SMALL + 3), p.word(SMALL + 0x1C)),
                             (not trigger, 4, initial))
            self.assertEqual(_top(p), 1024 * 256 + 128)
            p.put(0xBCA, 5713, 2)
            _activate(p, clock=2)
            self.assertEqual((_top(p), p.word(SMALL + 0x1C)), (1024 * 256 + 128 + initial, initial - 8))
            # Deliberate state near the lower speed bound. The 24-bit ADD
            # propagates carry into +$09 but does not sign-extend the rate.
            p.put(SMALL + 0x1C, 0xF004, 2)
            p.put(SMALL + 7, 0x01FFFF, 3)
            _activate(p, clock=3)
            self.assertEqual((_top(p), p.word(SMALL + 0x1C)), (0x02F003, 0xF000))

    def test_shake_request_at_speed_cap_needs_both_random_and_bounds_checks(self):
        seed = self.first()
        _activate(seed)
        for random, right, request in ((0, 64, True), (0, 63, False), (1, 64, False)):
            p = deepcopy(seed)
            p.put(SMALL + 3, 2)
            p.put(SMALL + 0x1C, 0x07FC, 2)
            p.put(0xBA6, random, 2)
            p.put(0x1E58, right, 2)
            p.put(0x1E60, 64, 2)
            _activate(p, clock=2)
            self.assertEqual(p.word(SMALL + 0x1C), 0x0800)
            self.assertEqual((p.trace.count(0x849086), 0x84A31A in p.trace), (1 + request, request))
            if request:
                self.assertEqual([p.byte(a) for a in (0x1E79, 0x1E82, 0x1E7E)], [30, 1, 2])


if __name__ == "__main__":
    if sys.argv[1:] == ["--replay"]:
        image = asm.load_game("X1")
        _require(eagle_cycle(image, continuous=True)[0] == CYCLE, "Wrong full command cycle")
        claims, rows = eagle_crossing(image, continuous=True)
        short_claims, samples = eagle_crossing(image)
        _require(claims == short_claims == CLAIMS and rows[1:] == samples[1:], "Wrong dense crossing")
        print("Verified 1408 consecutive controller visits and 420 consecutive camera samples")
    else:
        unittest.main()
