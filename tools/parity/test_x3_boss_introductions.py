"""B430. X3 USA boss speech history, separate from room selection and outcomes."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


BODY = 0x0D18
# Bit, Byte, fortress Vile. History test, mask, request, poll, fill, HP already full.
GATES = (
    (0x0790B4, 0x04, 0x38, 0x0790D7, 0x0790E5, 0x079101),
    (0x3CC5BF, 0x08, 0x35, 0x3CC5E7, 0x3CC607, 0x3CC623),
    (0x079551, 0x10, 0x1A, 0x079574, 0x079582, 0x07959E),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3BossIntroductions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_each_gate_uses_only_its_own_history_bit_before_effect_allocation(self):
        for gate, mask, request, _, _, _ in GATES:
            for previous in range(256):
                full = bool(previous & 1)
                p = Probe(self.image, db=6, d=BODY)
                p.put(0x1FB2, previous)
                p.put(0x1FD9, previous ^ 0xFF)
                if full:
                    for slot in range(0x1818, 0x1D18, 32):
                        p.put(slot + 1, 1)
                p.run(gate)
                repeat = bool(previous & mask)
                self.assertEqual(p.byte(0x1FB2), previous | mask)
                self.assertEqual(p.byte(0x1FD9), previous ^ 0xFF)
                self.assertEqual(p.byte(BODY + 3), (4 if mask == 16 else 8) + 2 * repeat)
                self.assertEqual(p.byte(BODY + 57), 120 if repeat else 0)
                self.assertEqual(0x02FCB1 in p.trace, not repeat)
                self.assertEqual(0x02FCCE in p.trace, not repeat and not full)
                self.assertEqual(p.byte(8), 0 if repeat else request)
                self.assertEqual(p.byte(0x1F3F), 0x80 if not repeat and not full else 0)

    def test_fill_delay_starts_after_the_first_window_or_directly_on_reentry(self):
        for gate, mask, _, poll, fill, finish in GATES:
            for repeat, first in ((False, 2), (True, 120)):
                p = Probe(self.image, db=6, d=BODY)
                p.put(0x1FB2, mask if repeat else 0)
                p.run(gate)
                if not repeat:
                    # Leave the effect resident. Supply the busy and idle
                    # signs at the poll without simulating the window.
                    p.run(poll)
                    self.assertEqual(p.byte(BODY + 57), 0)
                    p.put(0x1F3F, 0)
                    p.run(poll)
                self.assertEqual(p.byte(BODY + 57), first)
                increments = []
                for t in range(1, first + 65):
                    p.run(fill, hooks={0x01802B: lambda q: increments.append((t, q.a & 255))}, stop=(finish,))
                    self.assertEqual(p.byte(BODY + 39) & 127, min(32, max(0, (t - first + 2) // 2)))
                    self.assertEqual(p.pc == finish, t == first + 64)
                self.assertEqual(increments, [(first + 2 * i, 0x15) for i in range(32)])

    def test_life_and_game_over_routes_keep_history_but_new_session_clears_it(self):
        # Execute the game-over screen from $A17C through the password
        # confirmation. Exclude hardware setup, sound, drawing and waits.
        services = (0x0085C5, 0x008824, 0x00A52B, 0x008641, 0x00861F, 0x0087D7, 0x01804A,
                    0x01805B, 0x0086F5, 0x00F322, 0x00F3E4, 0x00DD59, 0x00B47A)
        hooks = dict.fromkeys(services, lambda q: None)
        hooks[0x008162] = lambda q: q.put(0xA9, 0x80)
        for lives in (0, 1, 2):
            p = Probe(self.image, db=6)
            for a, v in ((0x1FAE, 9), (0x1FB2, 0xDD), (0x1FB4, lives), (0x1FD3, 1), (0x1FD9, 0x45)):
                p.put(a, v)
            p.run(0x009D1C, hooks=hooks, stop=(0x009D40,))
            self.assertEqual(p.byte(0x1FB2), 0xDD)
            if lives:
                self.assertEqual((p.pc, p.byte(0x1FB4)), (0x009D40, lives - 1))
            else:
                self.assertEqual((p.pc, p.byte(0xD1)), (0x009D5E, 10))
                p.run(0x00A17C, hooks=hooks, limit=40000)
                self.assertIn(0x00EFA2, p.trace)
                self.assertEqual((p.pc, p.byte(0x1FB4), p.byte(0xD1)), (0x00A1C8, 2, 0))
                p.run(0x009A0A, hooks=hooks, stop=(0x009A3D,), limit=17000)
                self.assertEqual((p.byte(0x1FB2), p.byte(0x1FD9)), (0xDD, 0x45))

            p.run(0x009995, stop=(0x0099A7,))
            self.assertEqual(p.byte(0x1FB2), 0)

    def test_select_preserves_all_three_bits_on_a_stage_and_a_fortress_route(self):
        from test_x3_select_history import Select

        class PriorHistory(Select):
            def put(self, addr, value, size=1):
                # Extend only the supplied starting condition. The
                # instructions run by Probe write through _write.
                if addr == 0x1FB2 and value == 0x21:
                    value |= 0x1C
                super().put(addr, value, size)

        for owned, grant, stage, end in ((8, 49, 6, 97), (255, 56, 10, 104)):
            p = PriorHistory(self.image, {grant: 16}).follow_select(54, owned)
            self.assertEqual(p.mode[-1], (end, 2, 4, 0, stage))
            self.assertEqual(p.byte(0x1FB2), 0x3D)

    def test_armor_history_applies_only_to_the_underground_room(self):
        from test_x3_vile_defeat import next_visit, room

        for stage, mask, gate, request, entry in ((9, 0x10, 0x07956F, 0x1A, 65),
                                                  (14, 0, 0x05AC1E, 0x1C, 64)):
            for flags in (1, 0x1D):
                p = room(self.image, stage)
                p.put(0x1FB2, flags)
                for t in range(1, entry + 1):
                    next_visit(p, t)
                    self.assertEqual(p.byte(0x1FB2), flags | (mask if t == entry else 0))
                    if t < entry:
                        self.assertNotIn(0x02FCB1, p.trace)
                if not flags & mask:
                    self.assertIn(gate, p.trace)
                    self.assertEqual(p.byte(8), request)
                    self.assertIn(0x02FCCE, p.trace)
                    self.assertEqual(p.byte(BODY + 3), 4)
                    continue
                self.assertNotIn(0x02FCB1, p.trace)
                self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 57)), (6, 120))
                for t in range(1, 185):
                    next_visit(p, entry + t)
                    self.assertEqual(p.byte(BODY + 39) & 127, min(32, max(0, (t - 118) // 2)))
                    self.assertEqual(p.byte(BODY + 1) == 2, t == 184)
