"""X3 USA. Continue two player-weapon traces past their previously unlisted edges."""
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, N, Z


D, EMITTER, TRAIL = 0x09D8, 0x1118, 0x18D8
ROUTE = asm.ROOT / "docs/parity/x23-movies/frost-trail.csv"


def _effect(image, x, y):
    p = Probe(image, d=EMITTER, db=6)
    for a, v in ((0x1E5D, 1800), (0x1E60, 1050), (EMITTER, 0x0201), (EMITTER + 10, 0x8021)):
        p.put(a, v, 2)
    for slot in range(0x1818, TRAIL, 32):
        p.put(slot + 1, 1)  # Block the allocator without dispatching another effect.
    p.put(TRAIL + 4, 64)
    p.put(EMITTER + 4, x, 3)
    p.put(EMITTER + 7, y, 3)
    p.run(0x01BD65)
    if (p.x, p.ix, p.word(TRAIL), p.byte(TRAIL + 2), p.word(TRAIL + 12)) != (TRAIL, 16, 0x88, 18, EMITTER):
        raise ValueError("Unexpected Frost trail allocation")
    return p


def _visit(p):
    p.d = 0
    for a in range(0xE8, 0xED):
        p.put(a, 0)
    p.run(0x00DA16, stop=(0x00DA30,), limit=11000)


def _xy(p):
    return tuple(p.word(TRAIL + offset + 1) * 256 + p.byte(TRAIL + offset) for offset in (4, 7))


def _ground(image, *, substate=2, sheet=0, buffered=0, flags=0, contact=0, pressed=0):
    p = Probe(image, d=D, db=6)
    for offset, value in ((0, 1), (1, 2), (2, 0x4C), (3, substate), (15, flags), (22, sheet),
                          (0x3B, pressed), (0x5E, contact), (0x87, buffered), (0x8F, 1)):
        p.put(D + offset, value)
    p.put(0x1FD1, 2)
    p.put(D + 28, 0xF96D, 2)  # Distinguish explicit zero from an untouched velocity.
    p.run(0x049481)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class WeaponContinuations(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_frost_trail_follows_all_eight_recorded_positions_including_release(self):
        with ROUTE.open(newline="", encoding="utf-8") as f:
            rows = list(csv.DictReader(f))
        visits = [{k: int(v) for k, v in row.items()} for row in rows if int(row["frame"]) >= 5024]
        self.assertEqual([r["frame"] for r in visits], list(range(5024, 5032)))
        p = _effect(self.image, visits[0]["x"], visits[0]["y"])
        for i, row in enumerate(visits):
            p.put(EMITTER + 4, row["x"], 3)
            p.put(EMITTER + 7, row["y"], 3)
            p.put(0x09CC, row["clock"])
            _visit(p)
            self.assertEqual(_xy(p), (row["effectX"], row["effectY"]))
            self.assertEqual((bool(p.byte(TRAIL)), bool(p.byte(TRAIL + 14)), p.byte(TRAIL + 23) & 127,
                              p.byte(TRAIL + 19)), tuple(row[k] for k in ("active", "visible", "image", "remaining")))
            self.assertEqual(p.trace.count(0x02F36F), int(i != 0))
            path = [pc for pc in p.trace if pc in (0x04B967, 0x02D636, 0x04B94A, 0x02D928)]
            self.assertEqual(path, [0x04B967] if i == 0 else [0x02D928] if i == 7 else [0x02D636, 0x04B94A])
        self.assertEqual((p.word(TRAIL), p.word(TRAIL + 2), p.word(TRAIL + 14), p.word(TRAIL + 12)),
                         (0, 0, 0, EMITTER))

    def test_frost_substate_accepts_stale_source_address_before_retirement(self):
        # Supplied inactive and reused records. No claim that they arise in the movie.
        for header, identity in ((0, 0x8021), (0x0201, 7)):
            for marker in (0, 127, 128, 255):
                p = _effect(self.image, 1860 * 256 + 2, 1176 * 256 + 99)
                _visit(p)
                p.put(EMITTER, header, 2)
                p.put(EMITTER + 10, identity, 2)
                p.put(EMITTER + 4, 1922 * 256 + 123, 3)
                p.put(EMITTER + 7, 1191 * 256 + 42, 3)
                p.put(TRAIL + 15, marker)
                p.d = TRAIL
                p.run(0x02F263)
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, TRAIL, 6))
                self.assertEqual(_xy(p), (1922 * 256 + 64, 1191 * 256))
                self.assertEqual(p.byte(TRAIL), 0 if marker & 128 else 0x88)
                self.assertEqual(0x02D928 in p.trace, bool(marker & 128))
                self.assertEqual(0x02D636 in p.trace, not marker & 128)

    def test_jump_precedes_contact_emission_and_end_then_air_resumes_phase(self):
        # Synthetic marker deliberately combines end, emission and phase 5.
        for pressed in (0, 0x40, 0x80, 0xC0):
            for contact in (0, 4, 8, 12):
                p = _ground(self.image, flags=0xC5, contact=contact, pressed=pressed)
                jump = bool(pressed & 0x80)
                if not jump and contact & 4:
                    self.assertLess(p.trace.index(0x049CA6), p.trace.index(0x04A6EA))
                    self.assertEqual((p.word(D + 2), p.byte(0x1F44), p.byte(0x1114)), (0, 0x6C, 0x6C))
                    continue
                self.assertNotIn(0x049CA6, p.trace)
                self.assertEqual(0x0494B5 in p.trace, not jump)
                self.assertEqual((p.word(D + 2), p.byte(D + 0x90), p.byte(D + 0x8F)), (0x50, 5, 1))
                self.assertEqual((p.word(D + 28), p.byte(D + 30), p.byte(D + 47), p.word(D + 92)),
                                 (0x0553 if jump else 0, 64, 8, 0x0178))
                self.assertEqual((p.db, p.d, p.m, p.ix, p.a & 255, p.p & (N | Z)), (6, D, 8, 8, 0x50, 0))
                p.run(0x0499F4)
                self.assertEqual((p.word(D + 2), p.byte(D + 0xAD), p.byte(D + 0x90)), (0x0250, 0x4E, 0))
                self.assertEqual(p.word(D + 28), 0x0553 if jump else 0)

    def test_first_entry_can_inherit_a_non_player_group(self):
        for sheet in (0, 0x18, 0x33):
            for buffered in (0, 2):
                p = _ground(self.image, substate=0, sheet=sheet, buffered=buffered, pressed=128)
                phase = 3 if sheet == 0x33 else 0
                self.assertEqual((p.byte(D + 22), p.byte(D + 0xAD), p.byte(D + 0x87), p.byte(D + 0x90)),
                                 (sheet, 0x2A if buffered else 0x36, 0, phase))
                self.assertEqual(p.word(D + 2), 0x50)
                p.run(0x0499F4)
                self.assertEqual((p.word(D + 2), p.byte(D + 22), p.byte(D + 0xAD), p.byte(D + 0x90)),
                                 (0x0250, 0, 0x49 + phase, 0))


if __name__ == "__main__":
    unittest.main()
