"""USA task dispatch from checkpoint zero through READY, before the teleport."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_palette_cycles import asm, PROFILES
from test_x1_stage_admission import foreground, _ready_step
from test_x2_gator_wave import WaveRam, run, layouts, foreground as foreground2, play
from test_x3_stage01_checkpoint import load_stage, clear_outputs


def x1(image, stage):
    p = foreground(image, stage)
    for address, value in ((0x1F81, 0), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                           (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(address, value)
    for t in range(240):
        _ready_step(p, t)
        if t >= 10:
            yield p
            if not p.byte(0x1CE8):
                return


def x2(image, stage):
    # Same setup and output-only hooks as the CP3 wave probe, with CP0
    # selected here. Observe $1818 during loading, before the player pass.
    p = WaveRam(image, db=6)
    p._ram = foreground2(image, stage)._ram
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[stage]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    for address in (0x7F5E, 0x6620, 0x1FB4):
        p.put(address, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, stage)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    for _ in range(180):
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        if p.byte(0x1CF8) or p.byte(0xD2) == 4:
            yield p
        if p.byte(0xD2) == 4:
            return


def x3(image, stage):
    p = load_stage(image, 0, stage=stage)
    p.run(0x009BA1, stop=(0x009C06,), limit=20000)
    yield p
    for _ in range(180):
        clear_outputs(p)
        p.run(0x009BA1, stop=(0x009C16,), limit=20000)
        yield p
        if not p.byte(0x1CF8):
            return


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in PROFILES),
                     "Requires the three local USA images")
class ReadyPaletteDispatch(unittest.TestCase):
    def test_stag_tile_transfer_waits_for_the_enemy_pass(self):
        # Neither Stag transfer marker is at CP0. Reserve a vacant slot
        # for one of the two placed $02/04 controllers after allocation.
        # The enemy scheduler, camera and effect tasks all run unmodified.
        slot = 0x0E18
        for i, p in enumerate(x2(asm.load_game("X2"), 4)):
            if not i:
                self.assertEqual(0, p.word(slot))
                p.put(slot, 1, 2)
                p.put(slot + 5, 1392, 2)
                p.put(slot + 8, 1664, 2)
                p.put(slot + 10, 0x0402, 2)
            self.assertEqual(1, p.word(slot))
            self.assertNotIn(0x01ACB9, p.trace)
            self.assertNotIn(0x00D211, p.trace)
            self.assertEqual(int(i != 0), p.trace.count(0x00D008))
        self.assertEqual(164, i)
        # The first gameplay pass initializes it. CP0 is outside the
        # horizontal band, so the following visits release the record.
        for state in (0x0201, 0x0401, 0):
            play(p)
            self.assertEqual(1, p.trace.count(0x01ACB9))
            self.assertEqual(state, p.word(slot))

    def test_allocation_first_write_and_last_pass(self):
        cases = [
            ("X1", x1, 6, (164, 1, 163, 656), range(1, 165, 4)),
            ("X1", x1, 5, (492, 3, 489, 5584), range(1, 165)),
            ("X2", x2, 3, (328, 1, 162, 14), [2, 65, 75, 85, 127, 137, 147]),
            ("X2", x2, 5, (328, 2, 324, 660), range(2, 165, 2)),
            ("X3", x3, 1, (492, 3, 486, 253), range(2, 165, 16)),
            ("X3", x3, 2, (165, 1, 162, 41), range(2, 165, 4)),
        ]
        for game, run_stage, stage, totals, writes in cases:
            with self.subTest(game=game, stage=stage):
                spec = PROFILES[game]
                ready = 0x1CE8 if game == "X1" else 0x1CF8
                visits = []
                for visit, p in enumerate(run_stage(asm.load_game(game), stage)):
                    self.assertEqual(16, p.byte(spec.hp) & 127)
                    self.assertEqual(visit < 164, bool(p.byte(ready)))
                    visits.append(tuple(p.trace.count(pc) for pc in
                                        (spec.handler, spec.init, spec.tick, spec.transfer)))
                self.assertEqual(165, len(visits))
                self.assertEqual((0, 0, 0, 0), visits[0])
                self.assertEqual(totals, tuple(map(sum, zip(*visits))))
                self.assertEqual(list(writes), [i for i, row in enumerate(visits) if row[-1]])
