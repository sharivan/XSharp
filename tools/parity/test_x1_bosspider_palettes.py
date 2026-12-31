"""Bosspider OBJ rows and submission order during the X1 stage 09 slot pass."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bosspider import B, SMALL, _fire, _room, _scan


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class BosspiderPalettes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_body_and_bridge_palette_bits_on_preview_impact_and_retreat(self):
        # $86:AF43 transfers OBJ rows 4 and 5. Populate $7F:8397 as the
        # loader does before $82:827D publishes +$11 and $DBB5 saves +$34.
        self.assertEqual(asm.read(self.image, 0x86AF43, 7), bytes.fromhex("97 00 10 D8 01 40 FF"))
        self.assertEqual(asm.read(self.image, 0x868806, 5), bytes.fromhex("20 80 CA 80 00"))
        self.assertEqual(asm.read(self.image, 0x86836F, 5), bytes.fromhex("10 E0 B7 80 00"))
        self.assertEqual(asm.read(self.image, 0x85B7E2, 30),
                         b"".join((0x8000 - i).to_bytes(2, "little") for i in range(1, 16)))

        def submitted(p, slot):
            # $82:8135 appends the body to queue 4, $814A the spans to 6.
            count, base = (0xEA, 0x9E0) if slot == B else (0xEB, 0xA20)
            return any(p.word(base + 2 * i) == slot for i in range(p.byte(count)))

        p = _room(self.image)
        p.put(0x7F8397, 0x29)
        for t in range(348):
            _scan(p, t)
            if 191 <= t <= 196:
                self.assertTrue(submitted(p, B))
                self.assertEqual((p.byte(B + 14), p.byte(B + 17), p.byte(B + 52)), (129, 0x29, 8))
                for slot in SMALL[:8]:
                    self.assertEqual(submitted(p, slot), t < 196)
                    self.assertEqual((p.byte(slot + 14) & 128, p.byte(slot + 17)),
                                     (128 if t < 196 else 0, 0x2B))
        initial = p
        # Test both reflected boundaries and a second pellet while +$3F runs.
        for shots in ((), (348,), (349,), (357,), (372,), (373,), (349, 369)):
            impact = next((t for t in shots if 349 <= t <= 372), None)
            p = deepcopy(initial)
            for t in range(348, 398):
                if t in shots:
                    _fire(p, hp=p.byte(B + 39) & 127)
                _scan(p, t)
                # $82:DCB7 clears the palette bits. $DCCC restores them
                # on the first miss even while the +$3F counter is running.
                self.assertEqual((p.byte(B + 14) & 128, p.byte(B + 17), p.byte(B + 52)),
                                 (128, 0x21 if t == impact else 0x29, 8), (shots, t))
                self.assertTrue(submitted(p, B))
                damaged = impact is not None and t >= impact
                self.assertEqual(p.byte(B + 39) & 127, 31 if damaged else 32, (shots, t))
                self.assertEqual(p.byte(B + 63), max(0, 24 + impact - t) if damaged else 0, (shots, t))
                if t <= 377:
                    for slot in SMALL[:8]:
                        self.assertEqual(submitted(p, slot), t >= 373)
                        self.assertEqual((p.byte(slot + 14) & 128, p.byte(slot + 17)),
                                         (128 if t >= 373 else 0, 0x2B))
                if t == 378:
                    self.assertTrue(all(p.byte(slot) == 0 for slot in SMALL[:8]))
