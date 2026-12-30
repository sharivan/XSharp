"""B99. Which X2 walks resume after a two or eight point recovery?"""
from copy import deepcopy
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_health_stance import ITEM, PLAYER, body, fields


def move(p, pad=2, support=4):
    """Use the player action consumer with held directions and contact bits."""
    p.d = PLAYER
    p.put(PLAYER + 0x37, pad)
    p.put(PLAYER + 0x5E, support)
    p.run(0x089611, limit=5000)


def initial(image, firing, action=4):
    p = Probe(image, db=6, d=PLAYER)
    for a, v in ((0x1F18, 9), (0x09DA, action), (0x09FF, 14), (0x1FD1, 22),
                 (0x0A47, 0 if firing else 0x49), (0x0A28, 31 if firing else 255)):
        p.put(a, v)
    p.put(0x09DD, 512, 2)
    p.put(0x09E0, 192, 2)
    return p


def cycle(image, firing):
    p = initial(image, firing)
    for phase in range(1, 29 if firing else 27):
        move(p)
        yield phase, p


def cell(p):
    return p.byte(0x09EF) & 127, p.byte(0x09EB)


def position(p):
    return 256 * p.word(0x09DD) + p.byte(0x09DC)


def movement(p):
    return body(p), fields(p, 0x4E, 0x4F, 0x50, 0x6F)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the pinned X2 image")
class WalkRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def recover(self, prior, amount, *, pending=False):
        """Assume a successful pickup just after movement. Return after release."""
        p = deepcopy(prior)
        p.d = ITEM
        for a, value in ((0, 1), (1, 2), (2, 6), (10, 2), (11, 2 if amount == 2 else 0)):
            p.put(ITEM + a, value)
        if pending:
            p.put(0x0A7B, 0x84)
        p.run(0x01D58D)
        saved = (0x84, 0) if pending else fields(prior, 2, 3)
        self.assertIn(0x08DC73 if pending else 0x08DC81, p.trace)
        self.assertEqual(fields(p, 0x6A, 0xA6, 0xA3, 0x6E), (*saved, 0x98, 1))
        held = movement(prior)
        for t in range(1, 4 * amount + 2):
            move(p)
            self.assertIn(0x08A734, p.trace)
            self.assertEqual(p.word(0x09DA), 0x0018)
            p.d = ITEM
            p.run(0x01D58D)
            release = t == 4 * amount + 1
            self.assertEqual(0x08DCA9 in p.trace, release)
            self.assertEqual((p.byte(0x09FF) & 127, p.byte(0x0A46)), (14 + t // 4, int(not release)))
            self.assertEqual(movement(p), held)
        self.assertEqual(fields(p, 0x6A, 0xA6, 0xA3, 0xA5), (*saved, saved[0] | 128, 128))
        return p

    def check_free(self, p, step, *, restore=True):
        self.assertEqual(0x08962B in p.trace, restore)
        self.assertEqual(0x0897BA in p.trace, step == 0)
        self.assertEqual(0x0897C9 in p.trace, step == 0)
        self.assertEqual(fields(p, 0xA3, 0xA5), (0, 0))
        self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (PLAYER, 6, 8, 8, 0x1FF))

    def test_restored_step_continues_each_phase_and_clearing_the_bit_restarts_it(self):
        for firing, length, start in ((False, 26, 0xA4F7), (True, 28, 0xA57D)):
            seen, coincidences = set(), []
            for phase, prior in cycle(self.image, firing):
                seen.add(cell(prior))
                expected = deepcopy(prior)
                move(expected)
                for amount in (2, 8):
                    with self.subTest(firing=firing, phase=phase, amount=amount):
                        p = self.recover(prior, amount)
                        restart = deepcopy(p)
                        restart.put(0x0A7D, restart.byte(0x0A7D) & 127)
                        move(p)
                        move(restart)
                        self.check_free(p, 2)
                        self.check_free(restart, 0, restore=False)
                        path = (0x08C664, 0x08962B, 0x0897CC, 0x089821, 0x08B930)
                        self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
                        self.assertEqual(movement(p), movement(expected))
                        for result in (p, restart):
                            self.assertEqual(result.word(0x09DA), 0x0204)
                            self.assertEqual(position(result) - position(prior), -376)
                            self.assertEqual(result.byte(0x0A28), 30 - phase if firing else 255)
                        self.assertEqual(cell(restart), (13, 2) if firing else (3, 1))
                        self.assertEqual(restart.word(0x09EC), start)
                        if cell(p) == cell(restart):
                            coincidences.append((phase, amount))
            self.assertEqual(len(seen), length)
            self.assertEqual(coincidences, [(length, 2), (length, 8)])

    def test_reversing_advances_and_three_nonmoving_exits_keep_the_held_cell(self):
        for firing in (False, True):
            prior = next(p for t, p in cycle(self.image, firing) if t == 19)
            self.assertEqual(cell(prior), (19 if firing else 10, 1))
            released = self.recover(prior, 2)
            for pad, support, branch, action, dx, resume in (
                (1, 4, 0x08980F, 0x0204, 376, 0),  # Reverse.
                (0, 4, 0x08980C, 0, 0, 10),        # Release.
                (2, 6, 0x0897F7, 0, 0, 0),         # Matching wall.
                (2, 0, 0x089800, 8, 0, 0),         # Lost floor.
            ):
                p = deepcopy(released)
                move(p, pad, support)
                self.check_free(p, 2)
                self.assertLess(p.trace.index(0x08962B), p.trace.index(branch))
                self.assertEqual(0x089821 in p.trace, bool(dx))
                self.assertEqual((p.word(0x09DA), p.byte(0x0A27)), (action, resume))
                self.assertEqual(position(p) - position(prior), dx)
                self.assertEqual(cell(p), (20 if firing else 11, 3) if dx else cell(prior))
                self.assertEqual(p.byte(0x0A28), 12 - int(bool(dx)) if firing else 255)

    def test_firing_timer_can_expire_on_the_first_free_visit_without_restart(self):
        for phase, after, pointer in ((18, (9, 1), 0xA509), (19, (10, 3), 0xA50C)):
            prior = next(p for t, p in cycle(self.image, True) if t == phase)
            prior.put(0x0A28, 0)
            self.assertEqual(cell(prior), (19, 20 - phase))
            p = self.recover(prior, 2)
            move(p)
            self.check_free(p, 2)
            self.assertIn(0x08B93B, p.trace)
            self.assertEqual(fields(p, 0x50, 0x6F), (255, 0x49))
            self.assertEqual((cell(p), p.word(0x09EC)), (after, pointer))
            move(prior)
            self.assertEqual(movement(p), movement(prior))

    def test_walk_entry_and_already_pending_walk_save_zero_and_install_a_new_row(self):
        # The fifth pre-walk visit requests walk. Its first cell is still due.
        entry = initial(self.image, False, action=2)
        for _ in range(5):
            move(entry)
        self.assertIn(0x0897A6, entry.trace)
        self.assertEqual((entry.word(0x09DA), cell(entry), position(entry)), (4, (81, 4), 508 * 256))
        moving = next(p for t, p in cycle(self.image, False) if t == 19)
        for prior, pending in ((entry, False), (moving, True)):
            p = self.recover(prior, 2, pending=pending)
            move(p)
            self.check_free(p, 0)
            self.assertLess(p.trace.index(0x08962B), p.trace.index(0x0897C9))
            self.assertEqual((p.word(0x09DA), cell(p), p.word(0x09EC)), (0x0204, (3, 1), 0xA4F7))
            self.assertEqual(position(p) - position(prior), -376)


if __name__ == "__main__":
    unittest.main()
