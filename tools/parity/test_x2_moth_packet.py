"""B95 and B96. Separate slot state, priority admission and committed CX4 entry counts."""
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_moth_parts import Allocation, game, opening, ordered
from test_x2_pararoid_receivers import BODY, PARTS, LOW, CENTER, AUX, CAP
from test_x2_pararoid_tube import begin, fork, visit, START


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class Packet(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        p = begin(cls.image, 62)
        visit(p, START)
        cls.actors = p

    def test_each_room_lower_visibility_windows_capacity_and_parity(self):
        second = begin(self.image, 118)
        visit(second, START)
        self.assertEqual(second.byte(LOW), 0)
        visit(second, START+1)
        for p, x, y, cx, cy, initial in ((self.actors, 3022, 444, 2816, 256, 129),
                                        (second, 4032, 2032, 3840, 1792, 0)):
            self.assertEqual((p.word(LOW+5), p.word(LOW+8), p.word(0x1E5D), p.word(0x1E60),
                              p.byte(LOW+14)), (x, y, cx, cy, initial))
            self.assertEqual((p.word(LOW+10), p.byte(LOW+18), p.word(LOW+32), p.byte(LOW+55)),
                             (0xA15, 4, 0xC41B, 0))
            # One changed screen coordinate at a time. Keep the live actor origin.
            for dx, dy, length, blink, tick, flag, added in (
                    (288, 188, 0, 0, 1, 0, False), (287, 188, 0, 0, 1, 129, True),
                    (-33, 188, 0, 0, 1, 0, False), (-32, 188, 0, 0, 1, 129, True),
                    (192, 240, 0, 0, 1, 0, False), (192, 239, 0, 0, 1, 129, True),
                    (192, -17, 0, 0, 1, 0, False), (192, -16, 0, 0, 1, 129, True),
                    (192, 239, 31, 0, 1, 129, True), (192, 239, 32, 0, 1, 129, False),
                    (192, 239, 0, 1, 1, 1, False), (192, 239, 0, 1, 2, 129, True)):
                with self.subTest(room=x, dx=dx, dy=dy, length=length, blink=blink, tick=tick):
                    q = fork(p)
                    q.d = LOW
                    q.put(0x1E5D, x-dx, 2)
                    q.put(0x1E60, y-dy, 2)
                    q.put(LOW+14, 1)
                    q.put(LOW+55, blink)
                    q.put(0x09CC, tick)
                    q.put(0xEB, length)
                    address = 0x7C0+length*2
                    q.put(address, 0xBEEF, 2)
                    q.run(0x048FA5)
                    self.assertIn(0x04914E, q.trace)
                    self.assertEqual(0x00D859 in q.trace, not (blink and tick & 1))
                    self.assertEqual(0x00D8E6 in q.trace, added)
                    self.assertEqual((q.byte(LOW+14), q.byte(0xEB), q.word(address)),
                                     (flag, length+added, LOW if added else 0xBEEF))

    def prepare(self, *, camera=256, horizontal=2816, hp=30, count=7):
        # Keep only low actor and queue state from the aligned first-room fixture.
        p = self.actors
        q = game.cx.Ready(p.image)
        q._ram.update({k: v for k, v in p._ram.items() if 0x7E0000 <= k < 0x7E2000})
        self.assertEqual((q.word(0x1E60), q.byte(CENTER+39), q.byte(0xEB)), (256, 30, 7))
        q.put(0x1E60, camera, 2)
        q.put(0x1E5D, horizontal, 2)
        q.put(CENTER+39, hp)
        q.put(0xEB, count)
        q.run(0xD25A, stop=(0xD29D,), limit=5200)
        self.assertEqual((q.pc, q.word(0x6627), q.byte(0x6620), q.trace.count(0xD42A)),
                         (0xD29D, 64, 2+count, 2+count))
        low = bytes(q.byte(i) for i in range(8192))
        slots = ordered(low, opening.requests(q))
        self.assertEqual(slots, (AUX, CAP, *PARTS[:count]))
        self.assertEqual((q.word(LOW+10), q.byte(LOW+14), q.word(0x07CC)), (0xA15, 0x81, LOW))
        parts, ticks = game.command_cost(q)
        return q, SimpleNamespace(parts=parts, count=len(slots), ticks=ticks), slots

    def test_center_hp_does_not_retract_an_existing_queue_entry(self):
        for hp in (30, 0):
            q, command, slots = self.prepare(hp=hp)
            packet = Allocation(q.image, None)
            counts = packet.measure(q, command, slots)
            self.assertEqual((command.parts, command.ticks, packet.cursor), (44, 6519, 240))
            self.assertEqual(counts[2:], tuple((d, n, n) for d, n in zip(PARTS, (4, 4, 2, 12, 6, 2, 11))))
            self.assertEqual((packet.hits[0x73], packet.hits[0x83], packet.hits[0x96]), (44, 44, 44))
            self.assertNotIn(BODY, slots)

    def test_a_stale_slot_word_does_not_submit_the_lower_part(self):
        q, command, slots = self.prepare(count=6)
        packet = Allocation(q.image, None)
        counts = packet.measure(q, command, slots)
        self.assertEqual((len(counts), command.parts, packet.cursor), (8, 33, 196))
        self.assertNotIn(LOW, slots)

    def test_changing_vertical_scroll_after_queueing_can_reject_every_component(self):
        q, command, slots = self.prepare(camera=768)
        packet = Allocation(q.image, None)
        counts = packet.measure(q, command, slots)
        self.assertEqual((command.parts, command.ticks, packet.cursor), (44, 4836, 64))
        self.assertEqual((packet.hits[0x73], packet.hits[0x83], packet.hits[0x96]), (44, 44, 0))
        self.assertEqual(counts[-1], (LOW, 11, 0))
        self.assertTrue(all(done == 0 for _, _, done in counts))

    def test_reject_a_truncated_command_or_early_capacity_exit(self):
        q, command, slots = self.prepare()
        with self.assertRaisesRegex(ValueError, "Submission count"):
            Allocation(q.image, None).measure(q, command, slots[:-1])
        q._write(0x066626, 127, 8)
        q._write(0x066627, 508, 16)
        packet = Allocation(q.image, None)
        with self.assertRaisesRegex(ValueError, "saturation"):
            packet.measure(q, command, slots)
        self.assertEqual((packet.cursor, packet.hits[0xBA], packet.hits[0xEC]), (512, 1, 1))


if __name__ == "__main__":
    unittest.main()
