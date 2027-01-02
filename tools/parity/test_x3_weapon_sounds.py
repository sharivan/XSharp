"""X3 USA special weapon launch commands, from player admission through the first weapon pass."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_bank01_successors import PLAYER, SLOTS, W, _idle, _input, asm, tick


def launch(image, selection, charged):
    p = _idle(image, selection)
    held = charged and selection in (4, 16)
    if held:
        # The cursors and attached drill are admitted at full blink, before release.
        for offset, value in ((0x58, 8), (0x5B, 1), (0x8E, 1), (0x8F, 1)):
            p.put(PLAYER + offset, value)
    elif charged:
        p.put(PLAYER + 0x59, 4)
    _input(p, 1, 0x40 if held or not charged else 0, 0 if charged else 0x40)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 to X3 USA")
class WeaponSounds(unittest.TestCase):
    def test_buster_and_upgraded_arm_commands(self):
        image = asm.load_game("X3")
        for request, actor, command in ((0, 0, 1), (2, 1, 4), (4, 3, 5), (6, 0x1D, 5), (8, 3, 5)):
            p = _idle(image, 0)
            p.put(PLAYER + 0x59, request)
            key = 0 if request else 0x40
            _input(p, 1, key, key)
            self.assertEqual((p.byte(SLOTS.start), p.byte(SLOTS.start + 10)), (1, actor))
            self.assertEqual([v for a, v in p.writes if a == 0x0609A2], [command])

    def test_frost_waits_for_its_animation(self):
        p = launch(asm.load_game("X3"), 14, False)
        commands = []
        for tick in range(2, 21):
            _input(p, tick, 0)
            commands.extend((tick, v) for a, v in p.writes if a == 0x0609A2)
        self.assertEqual(commands, [(15, 0x40)])

    def test_blades_queue_exit_after_the_invisible_movement(self):
        p = launch(asm.load_game("X3"), 8, False)
        for t in range(2, 7):
            tick(p, t, walker_only=True)
        # Move the camera after five flight steps, leaving both shots outside.
        p.put(0x1E5D, 0, 2)
        for t, (routine, x, sounds) in enumerate(((2, 2459, []), (10, 2456, []),
                                                  (0, 2456, [0x39, 0x39])), start=7):
            tick(p, t, walker_only=True)
            self.assertEqual((p.byte(W + 1), p.byte(W + 14), p.word(W + 5)), (routine, 0, x))
            self.assertEqual([v for a, v in p.writes if a in (0x0609A2, 0x0609A4)], sounds)
            self.assertEqual(p.trace.count(0x01A17E), len(sounds))

    def test_player_and_projectile_commands_in_queue_order(self):
        image = asm.load_game("X3")
        # Verify the emitted actor, the callers of $01:802B and the committed
        # low bytes. $00:872F transfers graphics, not a sound command.
        for selection, ordinary, charged in (
            (2, (7, "42", 0x04B858), (16, "01", 0x04B858)),
            (4, (8, "01", 0x04B858), (17, "03", 0x04B7AF)),
            (6, (9, "3c", 0x019A52), (18, "48", 0x01B189)),
            (8, (10, "3f3f", 0x01A091, 0x01A091), (19, "4f3f", 0x04B858, 0x01B494)),
            (10, (11, "43", 0x01A1C7), (20, "01", 0x04B858)),
            (12, (12, "01", 0x04B858), (21, "47", 0x04B858)),
            (14, (13, ""), (22, "54", 0x04B858)),
            (16, (14, "01", 0x04B858), (23, "0344", 0x04A7D2, 0x01BE9E)),
        ):
            for charge, (actor, expected, *sources) in enumerate((ordinary, charged)):
                with self.subTest(selection=selection, charged=charge):
                    p = launch(image, selection, charge)
                    self.assertEqual(p.byte(SLOTS.start + 10), actor)
                    self.assertEqual([p.trace[i - 1] for i, pc in enumerate(p.trace) if pc == 0x01802B], sources)
                    self.assertEqual(bytes(v for a, v in p.writes if a in range(0x0609A2, 0x0609B2, 2)).hex(),
                                     expected)


if __name__ == "__main__":
    unittest.main()
