"""Tie the Hotarion exit to the actor bound, the NMI copy and the following display."""
import unittest

import annotated_routines as asm
import native_x1_lamp_timing as lamp


def replay(rom, left):
    p = lamp.seed(rom, left)
    result = []
    while p.byte(lamp.BODY):
        if len(result) >= 80:
            raise ValueError("Lamp did not retire")
        mask = lamp.publish(p)
        before = p.byte(lamp.BODY+43)
        body = lamp.visit(p)
        body.update(mask=mask, before=before, active=p.byte(lamp.BODY), reservation=p.byte(0x1F2C))
        result.append(body)
    return result, lamp.publish(p)


class HotarionExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def test_first_exit_executes_both_publications_and_only_one_move(self):
        rows, after = replay(self.rom, 1249)
        self.assertEqual(len(rows), 75)
        self.assertEqual(after, 0)
        self.assertEqual([i for i, r in enumerate(rows, 1) if r["second"]], [58])
        self.assertEqual([row["motion"] for row in rows], [0]+[1]*74)
        self.assertEqual([row["mask"] for row in rows], [0]*10+[192]*65)
        self.assertEqual([r["publications"] for r in rows], [1]*57+[2]+[1]*17)
        for data in rows:
            self.assertEqual(data["toggles"], data["publications"])
            self.assertEqual(data["selector"], data["before"] ^ (data["toggles"] & 1))
        self.assertEqual([(r["x"], r["hp"], r["live"], r["pending"]) for r in rows[56:59]],
                         [(-59, 2, 0xD3FC, 0xD1FE), (-65, 0, 0xD1FE, 0xD1FE),
                          (-71, 0, 0xD1FE, 0xD3FC)])
        self.assertEqual([(r["active"], r["reservation"]) for r in rows],
                         [(1, 64)]*74 + [(0, 0)])
        self.assertEqual([r["inset"] for r in rows[-10:]], list(range(24, 241, 24)))

    def test_one_pixel_changes_the_first_invalid_scan_and_buffer(self):
        rows, after = replay(self.rom, 1248)
        self.assertEqual((len(rows), after), (76, 0))
        self.assertEqual([r["x"] for r in rows[57:59]], [-64, -70])
        self.assertEqual([i for i, r in enumerate(rows, 1) if r["second"]], [59])
        self.assertEqual((rows[57]["hp"], rows[58]["hp"]), (2, 0))
        self.assertEqual((rows[58]["live"], rows[58]["pending"]), (0xD3FC, 0xD3FC))
        self.assertEqual([r["motion"] for r in rows[57:59]], [1, 1])

    def test_activation_uses_the_7f_lookup(self):
        p = lamp.seed(self.rom)
        self.assertEqual((p.byte(0x86A651), p.byte(0x7F8355)), (0x55, 0x29))
        lamp.visit(p)
        self.assertIn(0x828299, p.trace)
        self.assertEqual(p.byte(lamp.BODY+0x11), 0x29)
        p = lamp.seed(self.rom)
        p.put(0x7F8355, 0)
        lamp.visit(p)
        self.assertEqual(p.byte(lamp.BODY+0x11), 0)

    def test_capture_guard_checks_untouched_bytes_and_slot(self):
        p = lamp.seed(self.rom)
        state = bytearray(131072)
        for start, end in lamp.REGIONS:
            for i in range(start, end):
                state[i] = p.byte(0x7E0000+i)
        state[0x18355] = 0x29
        lamp.verify_seed(state)
        lamp.check(p, state)
        for address in (lamp.BODY+0x1C, 0x0B22, 0x1D005, 0x1D5FF):
            state[address] ^= 1
            with self.assertRaisesRegex(ValueError, f"{0x7E0000+address:06X}"):
                lamp.check(p, state)
            state[address] ^= 1
        state[0x18355] = 0
        with self.assertRaisesRegex(ValueError, "lookup"):
            lamp.verify_seed(state)
        p.put(lamp.BODY, 0)
        with self.assertRaisesRegex(ValueError, "Inactive"):
            lamp.visit(p)


if __name__ == "__main__":
    unittest.main()
