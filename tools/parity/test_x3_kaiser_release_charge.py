"""B195. First charge after the X3 approach hands the player back."""
from copy import deepcopy
from pathlib import Path
import unittest

import native_x3_kaiser_redirect as redirect
from test_x3_kaiser_engine_trails import BASE, ROM, display, paired, record


class ReleaseOrder(redirect.Observe):
    """Observe the charge and action handoff without replacing a player routine."""

    def __init__(self, cpu):
        super().__init__(cpu)
        self.events = []

    def __contains__(self, pc):
        if pc in (0x048207, 0x048213, 0x0482F4):
            p = self.cpu
            self.events.append((pc, p.word(0x09DA), p.word(0x0A2F), p.byte(0x0A7B)))
        return super().__contains__(pc)


@unittest.skipUnless(ROM and BASE, "Requires both private lift runs and X3 USA")
class ReleaseCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene, cls.small = paired(Path(BASE))
        cls.start = redirect.prepare(cls.scene)

    def test_held_fire_includes_the_standing_transition_and_every_blink(self):
        p = deepcopy(self.start)
        probe = redirect.Observe(p)
        self.assertEqual((p.word(0x09DA), p.word(0x0A2F), p.byte(0x0A7B)), (0x0866, 0, 128))
        for t in range(1, 186):
            mask = probe.step(t, 20, 205)
            n = redirect.ROOT+t
            self.assertEqual(mask, self.scene.field(n, 0xA8, 2))
            for a in (0x0A2F, 0x0A30, 0x0A32, 0x0A33):
                self.assertEqual(p.byte(a), self.scene.field(n, a), (t, a))
            self.assertEqual(p.byte(0x0A2F), min(t-1, 183))
            self.assertEqual(p.byte(0x0A30), 2 if t < 21 else 4 if t < 81 else 6 if t < 185 else 0)
            self.assertEqual(p.byte(0x0A32), 0 if t < 21 or t == 185 else 25-t if t < 25 else 1+t%2)
            self.assertEqual(p.byte(0x0A33), 0 if t < 21 else 4 if t < 81 else 2 if t < 185 else 0)
            # CGRAM $91 is the first white in X's palette on display n+1.
            white = display.palette(self.scene.state(n+1)[2], 0x91)
            self.assertEqual(white, 0x7FFF if 25 <= t < 185 and t % 4 in (1, 2) else 0x7BDE, t)
            self.assertEqual(bool(record(self.small, n, redirect.WEAPON)[0]), t == 185)
            if t == 1:
                self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x0200, 0))

    def test_a_press_and_a_hold_both_prime_charge_without_a_pellet(self):
        for old in (0, 0x4000):
            for new in (0, 0x4000):
                with self.subTest(old=old, new=new):
                    p = deepcopy(self.start)
                    probe = ReleaseOrder(p)
                    for t in (1, 2):
                        probe.t = t
                        redirect.wall.inputs(p, 162+t, new)
                        p.put(0xAA, old if t == 1 else new, 2)
                        p.put(0xAC, new & ~old if t == 1 else 0, 2)
                        p.put(0x09CB, 91+t)
                        p.run(0x009C40, stop=probe, limit=35000)
                        self.assertEqual((p.word(0x09DA), p.word(redirect.WEAPON)), (0x0200, 0))
                        self.assertEqual(p.word(0x0A2F), 0x0200+t-1 if new else 0)
                        if t == 1:
                            started = 0x0200 if new else 0
                            self.assertEqual(probe.events, [(0x048207, 0x0866, 0, 128),
                                                            (0x048213, 0x0866, started, 128),
                                                            (0x0482F4, 0x0200, started, 0)])


if __name__ == "__main__":
    unittest.main()
