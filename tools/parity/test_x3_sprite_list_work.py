"""X3 USA sprite submission from $03:8DAE to the successful $7E:26E5 poll.

Use the game's own list reader and stack. The CX4 RAM aperture retains its
writes. The three waits have independent, synthetic status responses.
"""
import csv
import os
import unittest

from test_x3_task_resume import Task, asm, work

GROUPS = (0x0D18, 0x10D8, 0x1A38, 0x1358, 0x0D58, 0x1818)
FIXED = (0x0B08, 0x0B28, 0x0AE8, 0x09D8)
LIST_RETURNS = (0x8EC5, 0x8EDC, 0x8EF3, 0x8F0B, 0x8F22, 0x8F39)
FIXED_RETURNS = (0x8F4E, 0x8F5E, 0x8F6E, 0x8FEB)


class SpriteTask(Task):
    def __init__(self, image, waits=(0, 0, 0)):
        super().__init__(image, ix=16, s=0x135, p=4)
        for n, byte in enumerate(asm.read(image, 0x00D770, 0x55)):
            self.put(0x7E26A0 + n, byte)
        for n, byte in enumerate(bytes.fromhex("34 5C DD 00 5C 9C 8B 99")):
            self.put(0x136 + n, byte)
        self.calls = [("RTS", 0x13B), ("RTS", 0x139), ("RTL", 0x136)]
        self.put(0x9CE, 0xFF)
        self.put(0x1E5D, 123, 2)
        self.put(0x1E60, 456, 2)
        self.put(0x6620, 19)
        self.waits = iter([value for count in waits for value in [64] * count + [0]])
        self.entries = []

    def byte(self, addr):
        if addr == 0x007F5E:
            return next(self.waits)
        return super().byte(addr)

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if 0x066200 <= addr < 0x066630:
            self.put(addr, value, bits // 8)
            if addr == 0x066620 and value:
                self.entries.append((self.word(0x134), self.word(0x132), self.x, self.byte(self.x + 10)))

    def actor(self, slot, owner=1, draw=0x81, event=0):
        self.put(slot, owner)
        self.put(slot + 5, slot, 2)
        self.put(slot + 8, 172, 2)
        self.put(slot + 10, event)
        self.put(slot + 14, draw)
        self.put(slot + 17, 0x60)
        self.put(slot + 22, 1)
        self.put(slot + 23, 2)
        self.put(slot + 24, 0xA3)

    def enqueue(self, group, slot):
        count = self.byte(0xE8 + group)
        self.put(0x700 + group * 64 + count * 2, slot, 2)
        self.put(0xE8 + group, count + 1)

    def segment(self, start=0x038DAE, end=0x7E26E5):
        self.run(start, stop=(end,), limit=20000)
        cycles, dma = work(self)
        if dma:
            raise AssertionError("Unexpected transfer in sprite task")
        return cycles


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SpriteListWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_unoccupied_and_full_submission_order_and_stacks(self):
        for full in (False, True):
            for waits in ((0, 0, 0), (1, 0, 0), (0, 1, 0), (0, 0, 1), (3, 2, 7)):
                p = SpriteTask(self.image, waits)
                if full:
                    for group, slot in enumerate(GROUPS):
                        p.actor(slot)
                        p.enqueue(group, slot)
                    for slot in FIXED:
                        p.actor(slot)
                # Stop before the first completion poll. Its retries run
                # in the second segment, just before the successful read.
                self.assertEqual((21766 if full else 2550) + 78 * sum(waits[:2]), p.segment())
                self.assertEqual((0x131, 1, 0, 0x8DEF, 3), (p.s, p.x, p.y, p.word(0x132), p.byte(0x134)))
                self.assertEqual((123, 456), (p.word(0x6621), p.word(0x6623)))
                order = GROUPS[:3] + FIXED + GROUPS[3:] if full else ()
                self.assertEqual(len(order), p.byte(0x6620))
                self.assertEqual(list(order), [r[2] for r in p.entries])
                for index, slot in enumerate(order):
                    offset = 0x6220 + 16 * index
                    self.assertEqual((slot, 172), (p.word(offset), p.word(offset + 2)))
                    self.assertEqual((0x20, 0xA3, 0x40), tuple(p.byte(offset + n) for n in range(4, 7)))
                self.assertEqual(1046 + 78 * waits[2], p.segment(0x7E26E5, 0x00998C))
                self.assertEqual(0x13D, p.s)
                self.assertIsNone(next(p.waits, None))

    def test_frozen_pointers_and_live_fixed_flags(self):
        p = SpriteTask(self.image)
        # The list is already assembled. Replacing the owner or clearing
        # the draw flag cannot cancel the earlier reservation here.
        p.actor(GROUPS[0], owner=0, draw=0)
        p.enqueue(0, GROUPS[0])
        p.enqueue(0, GROUPS[0])
        p.actor(FIXED[0], owner=0)
        p.actor(FIXED[1], draw=0)
        p.actor(FIXED[2], draw=1)
        p.actor(FIXED[3], owner=0, draw=1)
        self.assertEqual(2550 + 2 * 1996 + 48 + 1828 + 1756, p.segment())
        self.assertEqual([GROUPS[0], GROUPS[0], *FIXED[2:]], [r[2] for r in p.entries])

    def test_observed_caller_pairs_reached_by_their_own_slot_types(self):
        # Exercise every recorded pair independently. Neither a list index
        # nor a beam phase is inferred from the fact that the next task held.
        count = 0
        with (asm.ROOT / "docs/parity/x23-movies/task-boundaries.csv").open(encoding="utf8") as rows:
            for row in csv.DictReader(rows):
                if row["path"] not in ("list", "fixed"):
                    continue
                expected = tuple(int(row[k], 16) for k in ("callerReturn", "emitReturn", "slot", "id"))
                _, inner, slot, event = expected
                p = SpriteTask(self.image)
                p.actor(slot, event=event)
                if row["path"] == "list":
                    p.enqueue(LIST_RETURNS.index(inner), slot)
                else:
                    self.assertEqual(FIXED[FIXED_RETURNS.index(inner)], slot)
                p.segment()
                self.assertEqual([expected], p.entries)
                count += 1
        self.assertEqual(23, count)

    def test_blocked_nmi_restores_register_widths_inside_the_record(self):
        for pc, sp, clocks in ((0x038F70, 0x131, 1816), (0x038F73, 0x131, 1852),
                               (0x038F7F, 0x131, 1990), (0x038FA5, 0x12F, 2524),
                               (0x038FBE, 0x131, 2888), (0x038FCB, 0x12F, 3086),
                               (0x038FD5, 0x131, 3312), (0x038F23, 0x133, 3532),
                               (0x7E26B6, 0x130, 4076), (0x7E26C2, 0x130, 4188)):
            p = SpriteTask(self.image)
            p.actor(0xD58, event=0x26)
            p.enqueue(4, 0xD58)
            prefix = p.segment(end=pc)
            self.assertEqual((sp, clocks), (p.s, prefix))
            state = p.a, p.x, p.y, p.d, p.p, p.s, p.db
            p.interrupt(pc)
            self.assertEqual(state, (p.a, p.x, p.y, p.d, p.p, p.s, p.db))
            self.assertEqual((0, 0xFF, 0xFF), (p.byte(0x9CF), p.byte(0x9CE), p.byte(0x9CB)))
            self.assertEqual(4546, prefix + p.segment(start=pc))
            self.assertEqual([(0x8DE2, 0x8F22, 0xD58, 0x26)], p.entries)

    def test_lift_with_different_amounts_of_prior_work(self):
        # Catfish has 10 previous records including five dust slots.
        # Use synthetic occupants for the other records and vary the dust.
        for dust, prefix in ((4, 19744), (5, 21740), (6, 23736)):
            p = SpriteTask(self.image)
            for slot in FIXED:
                p.actor(slot)
            for slot in range(0x1818, 0x1818 + 32 * dust, 32):
                p.actor(slot)
                p.enqueue(1, slot)
            for slot in (0xD18, 0xD58, 0xD98):
                p.actor(slot, event=0x26 if slot == 0xD58 else 0)
                p.enqueue(4, slot)
            clocks = p.segment(end=0x038FA5)
            for _ in range(dust + 5):
                clocks += p.segment(0x038FA5, 0x038FA7)
                clocks += p.segment(0x038FA7, 0x038FA5)
            self.assertEqual((prefix, 0xD58, 1, 3), (clocks, p.x, p.byte(0x0E), p.byte(0xEC)))
            self.assertEqual((0x8DE2, 0x8F22, 0xD58, 0x26), p.entries[dust + 5])
            p.interrupt(0x038FA5)
            self.assertEqual(4018, p.segment(start=0x038FA5))
            self.assertEqual(dust + 7, len(p.entries))


if __name__ == "__main__":
    unittest.main()
