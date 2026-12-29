"""Run X1 USA's player shot helper and the Electric Spark weapon dispatcher.

Inputs to the helper are a completed charge request and the caller's pose.
The slot tests control only foreground cells and the available slot count.
No emulator state, rendered images or audio are part of the fixtures.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank83_weapons import PLAYER, WEAPON, Probe, asm, snapshot, visit, weapon


def admit(image, selection, charged, *, energy=1024, owners=0, used=False, full=False):
    p = Probe(image, db=0x86, d=PLAYER)
    p.put(PLAYER + 32, 0xA552, 2)
    p.put(PLAYER + 0x33, selection)
    p.put(PLAYER + 0x59, 4 if charged else 0)
    p.put(PLAYER + 0x35, owners)
    p.put(PLAYER + 0x7D, int(used))
    p.put(PLAYER + 0x67, asm.read(image, 0x86BAB8 + selection // 2, 1)[0])
    p.put(0x1F85 + selection, 0xC000 + energy, 2)
    if full:
        for k in range(8):
            p.put(WEAPON + 64 * k, 1)
    commands = []

    def command(cpu):
        commands.append((cpu.a & 255, cpu.byte(WEAPON), cpu.byte(0x1F0D)))

    p.run(0x8193A8, hooks={0x8088CD: command}, limit=4500)
    debit = energy - (p.word(0x1F85 + selection) & 16383)
    return commands, p.byte(WEAPON + 10), debit, p.byte(PLAYER + 53)


def spark(image, material, above=0, *, right=True, charged=False):
    p = weapon(image, 21 if charged else 12, right)
    p.put(0x0B92, 0x7F0000, 3)
    for row in (5, 6):
        for column in range(16):
            p.put(0x7E2000 + 2 * (16 * row + column), row, 2)
    p.put(0x7F0006, material)
    p.put(0x7F0005, above)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class SelectedWeapon(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_first_slot_last_slot_charge_lock_and_native_cue_before_activation(self):
        for selection, actor, count, costs, cues in (
                (2, 7, 2, (128, 768), (0x60, 2)), (8, 10, 6, (16, 768), (None, 0x61)),
                (10, 11, 1, (256, 512), (0x63, 2)), (12, 12, 3, (256, 512), (0x68, 0x68))):
            for charged, cue in enumerate(cues):
                column = actor + charged * 9
                calls = [] if cue is None else [(cue, 0, column + 1)]
                for options in (dict(), dict(energy=256), dict(owners=count-1), dict(owners=count),
                                dict(used=True), dict(energy=255), dict(full=True)):
                    with self.subTest(selection=selection, charged=charged, options=options):
                        owners = options.get("owners", 0)
                        energy = options.get("energy", 1024)
                        blocked = (owners == count or options.get("full") or energy < 256 or
                                   (options.get("used") and (charged or selection == 8)))
                        # $94BC has already written the tentative Buster ID
                        # into the inactive slot before $94D9 tests energy.
                        tentative = 2 if charged and energy < 256 else 0
                        expected = ([], tentative, 0, owners) if blocked else (
                            calls, column, min(energy, costs[charged]), owners + 1)
                        self.assertEqual(admit(self.image, selection, charged, **options), expected)

    def test_impact_probes_before_travel_then_splits_on_the_terminal_row(self):
        for material, above, vx, vy in (
                (0, 0, None, None), (1, 0, -1373, 686), (2, 0, -1373, 686),
                (3, 0, -1373, -686), (4, 0, -1373, -686), (5, 0, -1490, 372),
                (8, 0, -1490, 372), (9, 0, -1490, -372), (12, 0, -1490, -372),
                (13, 0, None, None), (0x33, 0, None, None), (0x34, 0, 0, 1536),
                (0x39, 1, -1373, 686), (0x3A, 4, -1373, -686), (0x39, 0, 0, 2570),
                (0x39, 0x34, 0, 4112), (0x84, 0, 0, 1536)):
            p = spark(self.image, material, above)
            for t in range(10):
                visit(p, sweep=True)
                self.assertEqual(p.word(WEAPON + 5), 144 + 3 * max(0, t-1) if vx is None or t < 3 else 147)
                if t == 2:
                    self.assertEqual(p.byte(WEAPON + 2), 0 if vx is None else 2)
                if t < 9:
                    self.assertFalse(p.byte(WEAPON + 64))
            if vx is None:
                self.assertEqual(p.byte(0x0BDD), 1)
                continue
            self.assertEqual((p.byte(WEAPON + 1), p.byte(0x0BDD)), (10, 3))
            for at, sign in ((WEAPON + 64, 1), (WEAPON + 128, -1)):
                self.assertEqual((p.word(at + 5), p.word(at + 8)), (147, 109))
                self.assertEqual((p.word(at + 26), p.word(at + 28)), (sign * vx & 65535, -sign * vy & 65535))
            visit(p, sweep=True)
            self.assertEqual((p.byte(0x0BDD), p.word(WEAPON + 69)), (2, 147))

    def test_contact_retires_but_reflection_and_terrain_respect_free_slots(self):
        for action in (4, 6, 8):
            for free in (0, 1, 2):
                p = spark(self.image, 0)
                for _ in range(2):
                    visit(p, sweep=True)
                for i in range(1 + free, 8):
                    p.put(WEAPON + i * 64, 1)
                p.put(WEAPON + 1, action)
                p.put(WEAPON + 2, 0, 2)
                # Dispatch only the parent so occupied sentinel records never execute.
                for _ in range(7 if action == 4 else 6):
                    visit(p)
                self.assertEqual(p.byte(WEAPON + 1), 10)
                self.assertEqual(p.byte(0x0BDD), 1 + (free if action == 4 else 0))

    def test_charged_growth_and_opposite_launch_without_a_second_debit(self):
        for right in (False, True):
            p = spark(self.image, 0x34, right=right, charged=True)
            x = 144 if right else 112
            sign = 1 if right else -1
            for t, flags in enumerate((0, 1, 2, 1, 0, 0, 3, 4, 5, 0x85, 0x85, 6, 6)):
                visit(p, sweep=True)
                self.assertEqual(p.byte(WEAPON + 15), flags)
                if t:
                    self.assertEqual(p.word(WEAPON + 32), 0xC000 + 4 * (flags & 15))
                self.assertEqual(p.byte(0x0C25), 1 if t < 10 else 2)
                self.assertEqual(snapshot(p, t)["vx"], 0 if t < 11 else sign * 2048)
                if t >= 10:
                    offset = sign * 8 * max(0, t-11)
                    self.assertEqual((p.word(WEAPON + 5), p.word(WEAPON + 69)), (x + offset, x - offset))
                    self.assertEqual((p.byte(WEAPON + 17) ^ p.byte(WEAPON + 81)) & 64, 64)
