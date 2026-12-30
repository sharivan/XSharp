"""B167. Change charged Bomb energy and pool space before the same managed slot walk."""

import base64
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from test_x3_b167_bees_managed import B2, BEE, LATER, PROGRAM, SECOND, W, Sample, Weapon

LAST = 0x12D8
SCENARIOS = """
        if (t == 1)
        {
            int energy = group switch { 6 => 255, 7 or 12 => 256, 8 => 512, 13 => 257, 14 => 513, _ => 7168 };
            if (!engine.TrySetWeaponEnergy(id, energy)) throw new InvalidOperationException("Energy");
        }
        if (t == 33 && group is 9 or 10 or 11)
            for (int k = 4; k <= (group == 10 ? 7 : 8); k++)
                if (!ownership.TryAllocateAt(9000 + k, k, out _)) throw new InvalidOperationException("Hold");
        if (t == 34 && group == 11)
            for (int k = 4; k <= 8; k++)
                ownership.Release(9000 + k, Vector.NULL_VECTOR);
        if (t == 37 && group == 12)
            if (!engine.TrySetWeaponEnergy(id, 256)) throw new InvalidOperationException("Refill");
"""


def vary(program):
    sites = (("int group in new[] {0, 1, 2, 3, 4, 5}", "int group in new[] {6, 7, 8, 9, 10, 11, 12, 13, 14}"),
             ("        if (group != 1)", SCENARIOS + "        if (group != 1)"))
    for before, after in sites:
        if program.count(before) != 1:
            raise ValueError("Charged Bomb control changed")
        program = program.replace(before, after)
    return program


@unittest.skipUnless(B2 and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private B2 receiver build and X3 USA")
class BeeBudget(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(B2).resolve(strict=True)
        image = asm.load_game("X3")
        data = asm.read(image, 0x3F8459, 240) + asm.read(image, 0x06E10E, 256)
        lines = run_control(directory, vary(PROGRAM), [str(directory), base64.b64encode(data).decode()], x3_enemies=True)
        cls.rows = {}
        cls.births = {group: [] for group in range(6, 15)}
        for line in lines:
            fields = line.split()
            if fields[0] == "birth":
                group, hp, t, slot = map(int, fields[1:5])
                cls.births[group].append((t, slot))
                continue
            group, hp, t, *summary = map(int, fields[:8])
            active = {}
            for part in fields[8:]:
                address, mode, *details = part.split("/")
                slot = int(address, 16)
                if slot in active:
                    raise ValueError("Duplicate weapon in one visit")
                active[slot] = Weapon(mode, *map(int, details))
            key = group, t
            if hp != 12 or key in cls.rows:
                raise ValueError("Unexpected receiver or duplicate visit")
            cls.rows[key] = Sample(*summary, active)
        if set(cls.rows) != {(g, t) for g in cls.births for t in range(1, 63)}:
            raise ValueError("Incomplete energy control")

    def check_hits(self, group, *hits):
        for t in range(1, 63):
            row = self.rows[group, t]
            self.assertEqual((row.index, row.amount), (5 + hits.index(t), 5) if t in hits else (0, 0), (group, t))
            if t >= 2:
                self.assertEqual((row.left, row.right), (12 - 5 * sum(k <= t for k in hits), 12), (group, t))

    def check_births(self, group, *extra):
        cursors = [(i + 1, W + 64 * i) for i in range(4)]
        self.assertEqual(self.births[group], cursors + list(extra), group)

    def test_end_of_energy_removes_existing_children(self):
        self.assertFalse(self.births[6])
        for t in range(1, 63):
            self.assertEqual((self.rows[6, t].energy, self.rows[6, t].active), (255, {}))
        for group, last, slots in ((7, 33, {W, BEE}), (8, 36, {W, SECOND, BEE, LATER})):
            self.check_births(group, *((33, BEE), (36, LATER))[:group - 6])
            self.assertEqual((self.rows[group, last - 1].energy, self.rows[group, last].energy), (256, 0))
            self.assertEqual(set(self.rows[group, last].active), slots)
            for t in range(last + 1, 63):
                self.assertEqual(self.rows[group, t], Sample(0, 12, 12, 0, 0, {}))
            self.check_hits(group)

    def test_one_remaining_energy_tick_preserves_the_granted_child(self):
        self.check_births(13, (33, BEE))
        self.check_births(14, (33, BEE), (36, LATER))
        for group, last in ((13, 33), (14, 36)):
            self.assertEqual(self.rows[group, last - 1].energy, 257)
            for t in range(last, 63):
                self.assertEqual(self.rows[group, t].energy, 1)
        self.check_hits(13, 49)
        self.check_hits(14, 49, 52)
        self.assertEqual(self.rows[13, 36].active[SECOND].mode, "Lock")

    def test_refilling_after_retirement_restarts_with_cursors(self):
        self.check_births(12, (33, BEE), *((37 + i, W + 64 * i) for i in range(4)))
        for t in range(1, 37):
            self.assertEqual(self.rows[12, t], self.rows[7, t])
        self.assertEqual((self.rows[12, 37].energy, set(self.rows[12, 37].active)), (256, {W}))
        self.check_hits(12)

    def test_full_pool_retries_without_spending(self):
        self.check_births(9)
        self.check_births(10, (33, LAST), (50, LAST))
        self.check_births(11, (34, BEE), (36, LATER))
        for t in range(33, 63):
            row = self.rows[9, t]
            self.assertEqual((row.energy, row.active[W].mode, row.active[SECOND].mode), (7168, "Lock", "Lock"))
        self.check_hits(9)
        self.check_hits(10, 49)
        self.check_hits(11, 50, 52)
        for group, first, second in ((10, 33, 50), (11, 34, 36)):
            for t in range(1, 63):
                self.assertEqual(self.rows[group, t].energy, 7168 - 256 * ((t >= first) + (t >= second)))


if __name__ == "__main__":
    unittest.main()
