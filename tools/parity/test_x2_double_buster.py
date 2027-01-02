"""X2 USA. Run the real arm dispatcher and Wire Sponge's post-action receiver.

The boss stays at one standing descriptor. Flight starts at the existing
airborne second-stock release. The mixed probes isolate slot arbitration with
two already active, centered records, independent of the firing animation.
"""
import os
import unittest

from annotated_routines import load_game, read
from native_probe import Probe
from test_x23_buster_contact import CELLS, D, TIMERS, W, boss2, for_boss, impact, x2
from test_x2_arm_flight_work import WEAPON, empty_queues, flight, start, visits

BODY = 0x0D58


def setup(p, x, y, cooldown):
    for k, v in ((0, 1), (1, 2), (2, 4), (10, 0x23), (14, 1), (39, 32), (55, cooldown)):
        p.put(BODY + k, v)
    for k, v in ((5, x), (8, y), (32, 0xC989)):
        p.put(BODY + k, v, 2)


def scan(p):
    p.d, p.s, p.db = BODY, 0x136, 6
    p._status(0x36)
    p.run(0x049CD1, stop={0x049D39, 0x049D3E}, limit=5000)
    if 0x08DAD4 in p.trace:
        a = p.word(0x1F30)
        return (p.byte(BODY + 40), p.byte(a + 10), p.byte(a + 11),
                p.byte(BODY + 39) & 127, p.byte(BODY + 55), p.byte(a + 1), p.byte(a + 48))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class DoubleBuster(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_stock_and_flash_tables(self):
        self.assertEqual(read(self.image, 0x06AFF4, 6), bytes((0, 1, 3, 0, 29, 29)))
        base = 0x06F3A4
        for row, expected in ((0, (128, 128, 128)), (5, (0, 0, 1)), (9, (1, 2, 2))):
            table = base + int.from_bytes(read(self.image, base + 2 * row, 2), "little")
            self.assertEqual(tuple(read(self.image, table + i, 1)[0] for i in (1, 3, 29)), expected)

    def test_purple_core_at_each_maverick_receiver(self):
        # Controlled post-action entry. For the second case select the flash
        # descriptor explicitly. The trigger for that row is tested separately.
        for stage, body in x2.BODIES.items():
            for flashing in (False, True):
                with self.subTest(stage=stage, flashing=flashing):
                    p = boss2(self.image, stage)
                    status, a = p.p, p.a
                    self.assertEqual(for_boss(p, "X2", 6), (0, 0xBA4D))
                    self.assertEqual([p.byte(W + i * 64 + 11) for i in range(3)], [0, 2, 1])
                    self.assertEqual(p.byte(W + 10), 29)
                    p.d, p.p, p.a = D, status, a
                    timer = D + TIMERS[stage]
                    if flashing:
                        p.put(D + 40, 5)
                        p.put(timer, 11)
                    row = 5 if flashing else body[4]
                    cell = 0x06F430 if flashing else 0x060000 + CELLS["X2"][stage - 1]
                    amount = 1 if flashing or stage == 1 else 2
                    self.assertEqual(impact(p, body[-1], 0x08DAD4, 0x06F3A4),
                                     [(row, cell + 29, amount)])
                    self.assertEqual(p.byte(D + 39) & 127, 24 - amount)
                    self.assertEqual(p.byte(timer), {1: 60, 5: 89}.get(stage, 59))
                    self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (8, 1))

    def test_parts_after_real_release(self):
        # Visit zero is the first arm dispatch with $1D present.
        for x, y, cooldown, expected in (
            (800, 795, 0, [(10, 1, 30), (11, 0, 29), (16, 2, 28)]),
            (800, 795, 10, [(10, 1, 30), (11, 0, 29), (16, 2, 28)]),
            (800, 795, 11, [(10, 1, 31), (11, 0, 30), (16, 2, 29)]),
            (800, 765, 59, [(10, 1, 31), (11, 0, 30)]),
            (800, 740, 0, []),
            (800, 849, 0, [(14, 2, 30)]),
            (755, 795, 0, [(0, 0, 30), (1, 1, 29), (3, 2, 28)]),
            (610, 795, 0, [(5, 0, 30), (8, 1, 29), (9, 2, 28)]),
        ):
            with self.subTest(position=(x, y), cooldown=cooldown):
                p = start(self.image, left=x < 700)
                # Place the standing target at the same screen Y as stage 2.
                # An orbit passing below 239 retires before reaching it.
                p.put(0x1E60, y - 166, 2)
                list(visits(p, 8))
                setup(p, x, y, cooldown)
                hits = []
                for t in range(40):
                    hit = scan(p)
                    if hit:
                        row, column, variant, hp, timer, routine, inhibit = hit
                        self.assertEqual(row, 5 if hits or t < cooldown else 9)
                        self.assertEqual((column, timer, routine, inhibit), (29, 59, 8, 1))
                        hits.append((t, variant, hp))
                    empty_queues(p)
                    flight(p)
                self.assertEqual(hits, expected)

    def test_each_part_can_continue_into_another_receiver_after_depletion(self):
        from test_x2_buster_handoff import FIRST, SECOND, X2BusterHandoffTests
        source = start(self.image)
        list(visits(source, 8))
        fixture = X2BusterHandoffTests()
        fixture.image = self.image
        for i, variant in enumerate((0, 2, 1)):
            for hp in (9, 10, 11):
                with self.subTest(variant=variant, hp=hp):
                    # Keep the launched record and isolate it from its siblings.
                    p = fixture.arrange(source, 3, hp, False)
                    slot = W + 64 * i
                    for offset in range(64):
                        p.put(slot + offset, source.byte(slot + offset))
                    if i:
                        p.put(W, 0)
                    for receiver in (FIRST, SECOND):
                        for offset in (5, 8):
                            p.put(receiver + offset, p.word(slot + offset), 2)
                    self.assertEqual(p.byte(slot + 11), variant)
                    self.assertEqual(fixture.receive(p, FIRST), max(0, hp - 10))
                    self.assertEqual((p.byte(slot + 1), p.byte(slot + 48)),
                                     (6, 0) if hp <= 10 else (8, 1))
                    self.assertEqual(fixture.receive(p, SECOND), 38 if hp <= 10 else 48)
                    self.assertEqual((p.byte(slot + 1), p.byte(slot + 48)), (8, 1))

    def test_interval_between_the_two_impacts(self):
        # Both launches use $08:B711 and the original weapon scheduler.
        # These are controlled requests, without player movement or boss AI.
        from copy import deepcopy
        from native_probe import M, X
        from test_x23_buster_contact import P, launch
        seed = boss2(self.image, 2)
        for request, delay, first, first_hp, end in (
            (2, 62, 15, 31, 28), (2, 63, 15, 31, 27),
            (8, 59, 12, 30, 27), (8, 60, 12, 30, 26),
        ):
            with self.subTest(request=request, delay=delay):
                p = deepcopy(seed)
                for a in range(W, W + 64):
                    p.put(a, 0)
                for off, value in ((17, 64), (105, 64), (103, 3), (53, 0), (125, 0)):
                    p.put(P + off, value)
                p.put(P + 5, 705, 2)
                p.put(P + 8, 798, 2)
                p.put(0x1E5D, 576, 2)
                p.put(0x1E60, 629, 2)
                setup(p, 800, 795, 0)
                hits = []
                for t in range(delay + 24):
                    p._status(0x36)
                    if t in (0, delay):
                        launch(p, "X2", request if t == 0 else 6, 2)
                    empty_queues(p)
                    p.d = 0
                    p.p |= M | X
                    p.run(0xCEA8, stop=(0xCEBD,), limit=15000)
                    if t in (0, delay):
                        self.assertEqual((p.word(W + 5), p.word(W + 8)),
                                         (724, 796) if t == 0 else (721, 795))
                    hit = scan(p)
                    if hit:
                        hits.append((t, hit[1], hit[3]))
                self.assertEqual(hits, [(first, 1 if request == 2 else 3, first_hp),
                                        (delay + 12, 29, end + 2), (delay + 13, 29, end + 1),
                                        (delay + 17, 29, end)])

    def test_overlapping_slots(self):
        for first, second, timer, hp1, hp2 in (
            (1, 29, 0, 31, 30), (3, 29, 0, 30, 29), (29, 3, 0, 30, 30),
            (1, 29, 1, 32, 30), (1, 29, 59, 32, 31), (3, 29, 59, 32, 31),
        ):
            with self.subTest(first=first, second=second, timer=timer):
                p = Probe(self.image, db=6, d=BODY, ix=8)
                setup(p, 800, 795, timer)
                for a, col in ((WEAPON, first), (WEAPON + 64, second)):
                    for k, v in ((0, 1), (1, 2), (10, col), (14, 1), (17, 64)):
                        p.put(a + k, v)
                    for k, v in ((5, 800), (8, 795), (32, 0xBA51)):
                        p.put(a + k, v, 2)
                self.assertEqual(scan(p)[1:4], (first, 0, hp1))
                self.assertEqual(p.byte(WEAPON + 65), 2)
                self.assertEqual(scan(p)[1:4], (second, 0, hp2))


if __name__ == "__main__":
    unittest.main()
