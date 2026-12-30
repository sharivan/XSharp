"""B72 and P04. CPU gates from the hologram's active state to the capsule release."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_camera_follow import REQUEST, put, words


H = 0x0D98
SAVE = (0x7FF000, 0x7FF002, 0x7FF004, 0x7FF006)
OLD = (1024, 1024, 512, 1536)
NARROW = (1024, 1024, 512, 512)


def advance(p):
    """Keep CPU clocks and selectors. External commands and presentation are opaque."""
    p.d, p.s = H, 0x1FF
    p._status(0x30)
    callbacks = []
    targets = (0x01802B, 0x00856D, 0x01805B, 0x02FCC8, 0x02D636, 0x048E81, 0x04B6D0)
    hooks = {a: (lambda _, a=a: callbacks.append(a)) for a in targets}
    p.run(0x05C837, hooks=hooks, limit=3000)
    return callbacks


def fixture(image, stage=5, reason=0):
    p = Probe(image, db=6)
    p.put(0x1FAE, stage)
    p.put(0x1F4F, 1)
    p.put(0x09DA, 0x1E)
    p.put(H, 1)
    p.put(H + 10, 0x5C)
    p.put(H + 11, reason)
    put(p, REQUEST, NARROW)
    put(p, SAVE, OLD)
    advance(p)
    return p


def phase(p):
    return tuple(p.byte(H + i) for i in range(4))


def blink(p):
    return p.byte(H + 0x35), p.byte(H + 0x36)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CapsuleRestore(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_save_on_body_and_unconditional_restore_on_terminal_marker(self):
        for action, flags, pending, out, alternate in (
            (0x1E, 0xA8, 0x80, 8, 0), (0x1E, 0xB8, 0, 0xB8, 0x40), (2, 0xA8, 0, 0xA8, 0),
        ):
            p = fixture(self.image)
            original = 0x0311, 0x0A32, 0x0234, 0x0567
            put(p, REQUEST, original)
            p.d = 0x0D58
            p.run(0x13C177, stop=(0x13C1B4,))
            self.assertEqual(words(p, SAVE), original)
            self.assertEqual(words(p, REQUEST), NARROW)
            p.put(0x09DA, action)
            p.put(0x0A7D, flags)
            p.put(H + 2, 4)
            # Select the last script and advance it naturally to its terminal visit.
            markers = []
            for n in range(37):
                advance(p)
                if 0x05C9CB in p.trace:
                    markers.append(n)
                if n < 36:
                    self.assertEqual(words(p, REQUEST), NARROW, n)
                    self.assertEqual(phase(p), (1, 2, 4, 1))
            self.assertEqual(len(markers), 1)
            self.assertEqual(phase(p), (1, 4, 4, 1))
            self.assertEqual(words(p, REQUEST), original)
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A84)), (pending, out, alternate))
            self.assertEqual((p.byte(0x0A54), p.byte(0x1F4F)), (0, 1))
            self.assertLess(p.trace.index(0x04D1EF), p.trace.index(0x05C9E4))
            self.assertLess(p.trace.index(0x05CA02), p.trace.index(0x05C89B))
            self.assertEqual(advance(p), [])
            self.assertIn(0x05CA07, p.trace)
            self.assertEqual(phase(p), (0, 0, 0, 0))
            self.assertEqual((p.byte(0x0A54), p.byte(0x1F4F)), (0, 0))

    def test_blink_uses_old_visibility_and_does_not_hold_the_script(self):
        p = fixture(self.image)
        self.assertEqual(phase(p), (1, 2, 0, 0))
        self.assertEqual(blink(p), (3, 0))
        self.assertEqual(p.byte(H + 0x16), 0x89)
        self.assertEqual(p.byte(0x0A54), 1)
        for n in range(1, 38):
            calls = advance(p)
            self.assertEqual(0x02D636 in calls, n % 4 != 0)
            self.assertEqual(blink(p), ((3, 0), (2, 0), (1, 0), (1, 1))[n % 4])
            self.assertEqual(phase(p), (1, 2, 0, 1) if n < 37 else (1, 2, 2, 0))
            self.assertEqual((p.s, p.db, p.m, p.ix), (0x1FF, 6, 8, 8))
        self.assertEqual(p.byte(0x1F5F) & 4, 0)
        self.assertIn(0x05CA0E, p.trace)
        for _ in range(5):
            advance(p)
            self.assertIn(0x05C90B, p.trace)
            self.assertEqual(p.byte(H + 0x13), 8)
        p.put(H + 0x35, 0)
        advance(p)
        self.assertEqual(p.byte(H + 0x35), 0xFF)

    def test_speech_samples_visibility_print_gate_and_previous_mouth(self):
        for flags in range(4):
            p = fixture(self.image)
            p.put(H + 2, 2)
            p.put(0x1F50, 1)
            p.put(0x1FB2, flags)
            calls = advance(p)
            self.assertEqual(0x01802B in calls, flags == 0)
            self.assertEqual(phase(p), (1, 2, 2, 2))
            p.put(0x1F3F, 0x80)
            p.put(0x0060, 2)
            p.put(0x1F51, 1)
            advance(p)
            self.assertIn(0x05C949, p.trace)
            self.assertLess(p.trace.index(0x04B967), p.trace.index(0x04B94A))
            self.assertEqual((p.byte(H + 0x37), p.byte(H + 0x13)), (1, 7))
            advance(p)
            self.assertNotIn(0x04B967, p.trace)
            self.assertEqual(p.byte(H + 0x13), 6)
            p.put(0x1F51, 0)
            advance(p)
            self.assertIn(0x05C951, p.trace)
            p.put(0x0060, 0)
            p.put(0x1F51, 1)
            advance(p)
            self.assertNotIn(0x04B94A, p.trace)
            self.assertEqual((p.byte(H + 0x37), p.byte(H + 0x13)), (1, 7))
            p.put(0x1F3F, 0)
            advance(p)
            self.assertEqual(phase(p), (1, 2, 2, 4))
            advance(p)
            self.assertEqual(phase(p), (1, 2, 4, 0))

    def test_extension_consumes_its_latch_on_acceptance_or_after_a_refusal(self):
        for reason in (0, 1, 2):
            p = fixture(self.image, stage=6, reason=reason)
            for _ in range(37):
                advance(p)
            self.assertEqual(p.byte(0x1F5F) & 4, 4)
            p.put(0x1F50, 1)
            advance(p)
            advance(p)
            self.assertEqual(phase(p), (1, 2, 2, 4))
            advance(p)
            self.assertIn(0x05C981, p.trace)
            self.assertEqual(p.byte(0x1F5F) & 4, 4 if reason else 0)
            self.assertEqual(phase(p), (1, 2, 2, 6))
            advance(p)
            self.assertEqual(phase(p), (1, 2, 2, 8))
            advance(p)
            if reason:
                self.assertIn(0x05C9A2, p.trace)
                self.assertEqual(p.byte(0x1F5F) & 4, 0)
                self.assertEqual(phase(p), (1, 2, 2, 10))
                advance(p)
                self.assertEqual(phase(p), (1, 2, 2, 12))
                advance(p)
            self.assertEqual(phase(p), (1, 2, 4, 0))


if __name__ == "__main__":
    unittest.main()
