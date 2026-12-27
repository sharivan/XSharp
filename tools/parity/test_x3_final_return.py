"""X3 USA checkpoint four, the second entry and the next dispatch.

Default CPU tests bracket the suspended calls directly. With --complete run
the stage loader, camera and message task in the real scheduler. The worker
alone sees mapped $0A0F bit four held. Record state and clocks only.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, Z, Probe
from test_x3_gauntlet_history import Staging


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")


class LastStage(Staging):
    """Supply the final $AD8D countdown visit and the grant-clock phase.

    The starting actor, camera and device state is isolated. Match the
    stage, route, mask and $09CB residue at the late handoff in
    test_x3_final_checkpoint. The next scene reset clears the actor pool.
    Use the same scheduler and drain assumptions as test_x3_gauntlet_rooms.
    """

    def __init__(self, image):
        super().__init__(image)
        self.checkpoint = 0
        self.limits = []
        self.markers = []
        self.begins = []
        self.ends = []
        self.actors = []
        self.polls = []
        self.signals = []
        self.mapped = 0
        self.put(0x09CB, 6891 & 255)
        for a, v in ((0x1FB5, 4), (0x1FB3, 1), (0x1FD3, 1), (0x1FD2, 32), (0x1FB2, 1),
                     (0xB4, 15), (0x30, 1), (0x7EFFC2, 32), (0xD0, 2), (0xD1, 6), (0xD2, 0),
                     (0xD3, 4), (0xDE, 1), (0xD8, 255), (0xDC, 159)):
            self.put(a, v)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)

    def _write(self, addr, value, bits):
        if addr & 65535 == 0x1E70 and addr >> 16 != 0x7F and getattr(self, "running", False):
            self.limits.append((self.grants, self.trace[-1], self.d, bits, value))
        super()._write(addr, value, bits)

    def byte(self, addr):
        # Probe advances the PC past a load before reading its operand.
        if self.pc in (0x00E72B, 0x00E978) and addr & 65535 == 0x0A0F:
            self.mapped += 1
            return 0x10
        return super().byte(addr)

    def __contains__(self, pc):
        if pc == 0x00AF4A:
            return True
        if pc in (0x00AD97, 0x00ADB9, 0x00A1C9, 0x00ADF8, 0x00AE31, 0x00AE59, 0x00AE9D,
                  0x00AF19, 0x00AF38):
            self.markers.append((self.grants, pc, self.byte(0xD3), self.byte(0xD4),
                                 self.byte(0x1FAE), self.byte(0x1FB5)))
        elif pc == 0x00AEBE:
            self.actors.append((self.grants, self.word(0xB5), self.word(0xB9)))
        elif pc == 0x00E624 and self.byte(0xA0) == 0x30:
            self.begins.append(self.grants)
        elif pc == 0x00815A and self.byte(0xA0) == 0x30:
            self.ends.append(self.grants)
        elif pc == 0x00AF2A:
            self.polls.append((self.grants, self.byte(0x60)))
        elif pc == 0x00AF41:
            self.signals.append(self.grants)
        return super().__contains__(pc)

    def follow(self):
        self._grants(2500000)
        return self


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3FinalReturnTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_request_must_land_on_the_exact_limit_after_subtraction(self):
        for old in (0, 7, 8, 255, 256, 260, 263, 264, 265, 512, 65535):
            p = Probe(self.image, db=6)
            p.put(0x1E70, old, 2)
            p.run(0x00ADE2, stop=(0x00ADF3, 0x00ADF8))
            new = (old - 8) & 65535
            self.assertEqual((p.word(0x1E70), p.m, p.ix, p.d, p.db), (new, 16, 8, 0, 6))
            self.assertEqual((p.pc, bool(p.p & Z), bool(p.p & C)),
                             (0x00ADF8 if old == 264 else 0x00ADF3, old == 264, new >= 256))
        # The camera's initialization vector republishes the effective bound.
        p = Staging(self.image)
        p.put(0x1FB2, 1)
        for a in (0x1E5D, 0x1E68, 0x1E70):
            p.put(a, 512, 2)
        for expected in (512, 504):
            p.run(0x00ADE2, stop=(0x00ADDF,), limit=18000)
            self.assertEqual((p.word(0x1E70), p.byte(0x1E59), p.pc), (expected, 2, 0x00ADDF))
            self.assertEqual(0x00E00E in p.trace, expected == 512)
            self.assertIn(0x00D957, p.trace)
            self.assertNotIn(0x00DD59, p.trace)

    def test_target_reached_resets_only_the_selected_axes(self):
        p = Staging(self.image)
        p.put(0x1E70, 264, 2)
        for addr in (0xB5, 0xB7, 0xB9, 0xBB, 0x1E5D, 0x1E60, 0x1E9D, 0x1EA0):
            p.put(addr, 128, 2)
        p.run(0x00ADE2, stop=(0x00B47A,), limit=4000)
        self.assertEqual((p.pc, p.y, p.d, p.db, p.m, p.ix), (0x00B47A, 32, 0, 6, 8, 8))
        self.assertNotIn(0x00D957, p.trace)
        self.assertEqual([p.word(i) for i in (0xB5, 0xB7, 0xB9, 0xBB, 0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)],
                         [128, 0, 128, 0, 0, 128, 0, 128])
        self.assertEqual((p.word(0x09DD), p.word(0x0CCD), p.byte(0x1F2B)), (168, 208, 1))
        self.assertEqual([(a, v) for a, v in p.writes if a in (0x062107, 0x062108)],
                         [(0x062107, 0x52), (0x062108, 0x5A)])
        # Isolate the next yield and its entry widths after group completion.
        p.run(0x00AE2E, stop=(0x008162,))
        self.assertEqual((p.pc, p.m, p.ix), (0x008162, 8, 8))

    def test_second_resume_keeps_the_first_scroll_word_and_seeds_the_other_twice(self):
        p = Staging(self.image)
        p.put(0xD2, 2)
        p.put(0xD4, 1)
        p.put(0x1FB2, 1)
        p.put(0xB5, 0x1383, 2)
        p.put(0x109D, 0x0100, 2)
        p.run(0x00AE31, stop=(0x008162,))
        self.assertEqual(tuple(p.word(i) for i in (0xD6, 0xD8, 0xDA, 0xDC)), (254, 255, 0, 224))
        p.run(0x00AB85)
        self.assertIn(0x00ADB6, p.trace)
        self.assertNotIn(0x00A1C9, p.trace)
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix, p.word(0xD3)), (0x00AE9D, 0, 6, 8, 8, 2))
        self.assertEqual([(a, v) for a, v in p.writes if a in (0x06109D, 0x0610DD)], [(0x0610DD, 0x83)] * 2)
        self.assertEqual((p.word(0x109D), p.word(0x10DD)), (256, 0x1383))
        self.assertEqual((p.word(0x09E0), p.word(0x10B2), p.word(0x10F2)), (1968, 0xFE80, 0xFF80))
        self.assertEqual((p.byte(0xB4), p.word(0xC1), p.byte(0xC5), p.byte(0xC8)), (15, 0x1717, 0x33, 3))
        for i in range(1, 33):
            p.run(0x00AB85, stop=(0x00AED8,))
            self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0x00AED8, 0, 6, 8, 8))
            self.assertEqual(p.trace.count(0x02D7F3), 2)
            self.assertEqual((p.word(0xB5), p.word(0xB9)), ((512 - i * 3) // 2, (2 * 0x1383 - i) // 2))
            self.assertEqual((p.byte(0x109C), p.byte(0x10DC)), (128 * (i & 1),) * 2)
            self.assertEqual((p.word(0x0CD0), p.word(0xD6)), (1960, max(0, 254 - 8 * i)))
            self.assertEqual((p.byte(0xD4), p.byte(0x60)), (2, 1) if i == 32 else (0, 0))
        self.assertEqual((p.word(0x62), p.byte(0x1F46), p.byte(0x1F48), p.byte(0x1F4B)),
                         (0xE624, 0x92, 2, 0))

    def test_task_signals_and_the_negative_exit_take_different_paths(self):
        for active, previous, current, phase, waits in (
                (2, 0, 0, 2, False), (1, 1, 2, 2, True), (2, 255, 0, 2, True),
                (0, 0, 0, 4, True), (0, 7, 8, 4, True)):
            p = Probe(self.image, db=6)
            p.put(0x60, active)
            p.put(0xDE, previous)
            p.put(0x1F50, current)
            p.put(0xD4, 2)
            p.run(0x00AF2A, stop=(0x008162,))
            self.assertEqual((p.byte(0xD4), p.byte(0xA3), p.pc), (phase, 4 if waits else 0,
                                                               0x008162 if waits else 0x00AF49))
            if waits:
                p.put(0x1F50, current + 1)
                p.run(0x00AF44)
                self.assertEqual(p.byte(0xDE), (current + 1) & 255)
        p = Staging(self.image)
        for a, v in ((0x1FB2, 1), (0x1F2B, 1), (0xD4, 2), (0x60, 1)):
            p.put(a, v)
        p.run(0x00AE9E, limit=15000)
        self.assertEqual([i for i in p.trace if i in (0x00AED8, 0x00D957, 0x00DD59)],
                         [0x00AED8, 0x00D957, 0x00DD59])
        for signal in (0, 1, 127, 128, 255):
            p = Probe(self.image, db=6)
            p.put(0xD3, 0x0202, 2)
            p.put(0xD5, 0xCC)
            p.put(0x60, 1)
            p.put(0x1F36, signal)
            p.put(0xB4, 15)
            p.run(0x00AE9E, stop=(0x00AED8,))
            self.assertEqual((p.pc, p.word(0xD3), p.byte(0xD5), p.byte(0xB4)),
                             (0x00AED7, 4, 0, 0) if signal & 128 else (0x00AED8, 0x0202, 0xCC, 15))

    if COMPLETE:
        def test_the_first_camera_initialization_undoes_one_limit_step(self):
            p = LastStage(self.image).follow()
            self.assertEqual((p.grants, p.pc), (261, 0x00AF4A))
            self.assertEqual(p.markers, [
                (1, 0x00AD97, 4, 0, 0, 4), (33, 0x00ADB9, 0, 0, 0, 4),
                (38, 0x00A1C9, 0, 0, 0, 4), (105, 0x00ADF8, 0, 1, 0, 4),
                (107, 0x00AE31, 0, 1, 0, 4), (109, 0x00AE59, 2, 0, 0, 4),
                (109, 0x00AE9D, 2, 0, 0, 4), (141, 0x00AF19, 2, 2, 0, 4),
                (259, 0x00AF38, 2, 2, 0, 4)])
            self.assertEqual(p.limits[:4], [(33, 0x008851, 0, 16, 0), (44, 0x00E5A7, 0, 16, 512),
                                          (73, 0x00ADEB, 0, 16, 504), (73, 0x00E00E, 0x1E58, 16, 512)])
            self.assertEqual(p.limits[4:], [(74 + i, 0x00ADEB, 0, 16, 504 - i * 8) for i in range(32)])
            self.assertEqual((len(p.actors), p.actors[-1]), (138, (261, 0xFF31, 383)))
            for i, (_, x, y) in enumerate(p.actors, 1):
                self.assertEqual((x, y), ((-3 * i // 2) & 65535, 452 - (i + 1) // 2))
            self.assertTrue(p.mapped)
            self.assertEqual((p.begins, p.ends, len(p.polls), p.polls[-1]), ([141], [258], 105, (259, 0)))
            self.assertEqual(p.signals, [149, 159, 169, 180, 192, 203, 210, 218, 225, 232, 238, 244, 249, 259])
            self.assertEqual((p.word(0x1FAE), p.byte(0x1FB3), p.byte(0x1FB5)), (0, 2, 4))


if __name__ == "__main__":
    unittest.main()
