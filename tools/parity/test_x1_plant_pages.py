"""X1 Spark Mandrill event 0D and direct type 2 event 10 placements.

The original scanner admits the selected columns. Camera and player positions
are supplied controls. The CPU builds the real transfer queue. No DMA or PPU
output, player motion or unbounded stage replay is simulated.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
import test_x1_pool_transfers as transfer
import test_x1_stage_admission as stage
from native_probe import Probe
from test_x1_bee_capacity import Reads


E, P, A = 0x1D08, 0x0BA8, 0x0E68
MASK, LOGIC = 0xC0, 0x80D3B1


def _check(ok, message):
    if not ok:
        raise ValueError(message)


def plant(image):
    """Initialize both map layouts and the placement directory, without any prior claim."""
    p = Probe(image, db=0x86)
    p.put(0x1F7A, 6)
    p.run(0x80BAD7, limit=250000)
    _check(p.pc == 0x80BB69, "Incomplete map load")
    p.run(0x80DB70, limit=6000)
    p.run(0x80DB87, limit=30000)
    return p, placements.decode_directory(image, placements.DIRECTORIES["X1"])[6][2]


def claim_transition(p, rows):
    # This position gives the scanner player (2880,768). The previous BG2
    # state follows half the camera plus offset (0,384), already settled.
    _check(stage._right(p, rows, 2752, 625, 2880) == [(40, E)], "Missing transition marker")
    _check((p.word(E+10), p.word(E+12), p.word(P+8)) == (13, 0xFACA, 768),
           "Wrong stage 06 controller")
    for address, value in ((0x1E88, 0x0201), (0x1E8D, 1376), (0x1E90, 696), (0x1E94, 384)):
        p.put(address, value, 2)
    p.put(MASK, 0x17)


def _advance(p, screen, x=2880, y=768):
    # Enter immediately after the CPU has moved the camera. BG2 first,
    # small slots next and the ordinary logical event scan last.
    p.put(P+5, x, 2)
    p.put(P+8, y, 2)
    p.d = 0
    stage._clear_lists(p)
    with Reads(p, 0x86E479, 0x86E47B) as reads:
        p.run(0x80D28D, stop=(0x80D2AD, *transfer.STOP), limit=26000)
    _check((p.pc, p.s, p.db, p.m, p.ix) == (0x80D2AD, 0x1FF, 0x86, 8, 8),
           "Unexpected scheduler boundary")
    _check(p.trace.index(0x80DEF1) < p.trace.index(0x88EBE7), "Wrong update order")
    _check(reads == ([(0x88EC8C, 0x86E479), (0x88EC8C, 0x86E47A)] if 2816 <= x < 3104 else []),
           "Unexpected Y threshold access")
    screen.drain(p)


def transition(p, rows):
    """Yield the live state after the request (0) and each of the 34 page steps."""
    claim_transition(p, rows)
    screen = transfer.Screen()
    for t in range(35):
        _advance(p, screen)
        yield t, screen


def _scroll(p, mask):
    # Run only the display publisher on a copy. The queue has already
    # been measured by Screen.drain and is empty in the copy.
    k = deepcopy(p)
    stage.layers._publish(k)
    _check(stage.layers._port(k, 0x212C) == [mask], "Unexpected TM")
    x, y = (stage.layers._port(k, port) for port in (0x210F, 0x2110))
    return (x[0] | x[1] << 8, y[0] | y[1] << 8)


def _read_adjustment(p):
    p.d = 0
    with Reads(p, 0x86E47F, 0x86E4BC) as reads:
        p.run(LOGIC, limit=7000)
    _check((p.pc, p.s, p.db) == (0x80D3D1, 0x1FF, 0x86), "Unexpected logical pass exit")
    _check(0x82FCE6 not in p.trace, "Unexpected timer advance")
    return reads


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class PlantPages(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.p, cls.rows = plant(cls.image)

    def test_packaged_background_controller_matches_transition_inputs(self):
        # Load just the two metadata documents. The native rows also include
        # the two BG3 writers even if they do not have a dedicated entity.
        with ZipFile(asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel") as package:
            native = json.loads(package.read("events/native.json"))
            entities = json.loads(package.read("entities/entities.json"))
        for i in (40, 56, 58):
            row, event = self.rows[i], native[i]
            self.assertEqual((event["index"], event["type"], event["id"], event["subtype"], event["x"], event["y"]),
                             (i, row.kind, row.selector, row.parameter, row.x, row.y))
        motion, = [e["Properties"] for e in entities if e["ClassName"] == "env_background_transition"]
        target, = [e["Properties"] for e in entities if e["ClassName"] == "env_background_follow"]
        self.assertEqual((motion["Target"], motion["BandMode"], motion["FollowMode"]),
                         (target["targetname"], "Vertical", "Half"))
        self.assertEqual((motion["RiseAbove"], motion["HideDuringRise"], motion["HiddenTicks"]), (False, True, 0))
        p = self.p
        self.assertEqual([motion[key] for key in ("MinimumX", "MaximumX", "MinimumY", "RisePixels", "RiseStep")],
                         [p.word(a) for a in (0x88EC04, 0x88EBFB, 0x86E479, 0x80DFFF, 0x80E00C)])
        for field, x in (("origin", self.rows[40].x), ("FirstPage", p.word(0x88EC43)),
                         ("SecondPage", p.byte(0x88EC64) | p.byte(0x88EC69) << 8)):
            y = self.rows[40].y if field == "origin" else p.word(0x88EC49)
            self.assertEqual(tuple(int(motion[field][axis]) for axis in ("x", "y")), (x, y))

    def test_no_external_direct_edge_to_the_adjacent_countdown(self):
        # Over-approximation over every possible byte alignment, including
        # data. Restrict short control flow to bank $82 and its mirror.
        starts = {op.bus & 65535 for op in asm.walk(self.image, 0x82FCE6, 13, 8, 8, {})}
        source = asm.read(self.image, 0x828000, 0x8000)
        entries = []
        for i, op in enumerate(source):
            if op in (0x20, 0x4C, 0x82) and i+3 <= len(source):
                word = int.from_bytes(source[i+1:i+3], "little")
                target = (0x8000+i+3+word) & 65535 if op == 0x82 else word
            elif op in (0x10, 0x30, 0x50, 0x70, 0x80, 0x90, 0xB0, 0xD0, 0xF0) and i+2 <= len(source):
                target = (0x8000+i+2+((source[i+1]^128)-128)) & 65535
            else:
                continue
            if target in starts:
                entries.append((0x8000+i, target))
        self.assertEqual(entries, [(0xFCF1, 0xFCF8)])
        for address in starts:
            for bank in (0x02, 0x82):
                for opcode in (0x22, 0x5C):
                    call = bytes((opcode, address & 255, address >> 8, bank))
                    self.assertEqual(self.image.find(call), -1)
        # A manufactured return or dynamic target can still enter this code.
        self.assertEqual((source.find(b"\xe5\xfc"), source.find(b"\xe6\xfc")), (-1, -1))

    def test_both_page_rises_drain_136_requests_and_restore_after_the_last_row(self):
        p = deepcopy(self.p)
        for t, screen in transition(p, self.rows):
            self.assertEqual(p.word(E), 0x101)
            self.assertEqual((p.byte(E+2), p.byte(E+3)), (2 if t < 34 else 4, 2 if t < 17 else 4))
            self.assertEqual(p.byte(MASK), 0x15 if t < 34 else 0x17)
            self.assertEqual(p.byte(0x1F27), 6 if t < 34 else 0)
            self.assertEqual(p.byte(0x1E89), 6 if t < 34 else 12)
            # The shadow words already published by the BG2 routine can
            # still show a different page from the event's new request.
            shadow = (1376, 696) if not t else (0 if t <= 17 else 256, 1280 - (t-1) % 17 * 16)
            pending = (0, 1024) if t == 0 else (256, 1024) if t == 17 else shadow
            self.assertEqual((p.word(0xB8), p.word(0xBA)), shadow)
            self.assertEqual((p.word(0x1E8D), p.word(0x1E90)), pending)
            self.assertEqual(len(screen.requests), t*4)
            if t:
                self.assertEqual(screen.batches[-1], (160, (t-1)*4, t*4))
                self.assertEqual([(mode, count) for mode, _, _, count in screen.requests[-4:]],
                                 [(128, 64), (128, 64), (128, 8), (128, 8)])
            if t in (0, 1, 16, 17, 18, 33, 34):
                self.assertEqual(_scroll(p, 0x15 if t < 34 else 0x17), shadow)
            if t in (1, 17, 18, 34):
                first = {1: 0x5B80, 17: 0x5800, 18: 0x5F80, 34: 0x5C00}[t]
                self.assertEqual([addr for _, addr, _, _ in screen.requests[-4:]],
                                 [first, first+32, first ^ 0x400, (first ^ 0x400)+32])
            if t in (17, 34):
                gate = [(a & 65535, v) for a, v in p.writes if a & 65535 in (0x1F27, 0x1F28)]
                self.assertEqual(gate, [(0x1F27, 0), (0x1F28, 0)] + ([(0x1F27, 6)] if t == 17 else []))
        self.assertEqual((p.byte(0x1E88), p.byte(0x1E9A)), (0, 12))
        _advance(p, screen)
        self.assertEqual((len(screen.requests), p.word(0xB8), p.word(0xBA)), (136, 256, 1024))

    def test_switches_before_polling_and_rearms_only_on_the_left_exit(self):
        for inner, outer, flag in ((2816, 2815, 0), (3103, 3104, 1)):
            with self.subTest(x=inner):
                p, screen = deepcopy(self.p), transfer.Screen()
                claim_transition(p, self.rows)
                _advance(p, screen, inner, 767)
                self.assertEqual((p.byte(E+4), p.byte(0x1E89), p.byte(MASK)), (0, 2, 23))
                _advance(p, screen, inner, 768)
                self.assertEqual((p.byte(E+4), p.byte(0x1E89), p.byte(MASK)), (2, 6, 21))
                _advance(p, screen, inner, 767)
                self.assertLess(p.trace.index(0x80DFF9), p.trace.index(0x88EC21))
                self.assertNotIn(0x88EC5A, p.trace)
                self.assertEqual((p.byte(0x1E89), p.byte(MASK), p.byte(0x1F27)), (2, 21, 6))
                self.assertEqual(p.word(0xBA), 1280)
                _advance(p, screen, inner, 768)
                self.assertEqual((p.byte(E+3), p.word(0x1E8D), p.word(0x1E90)), (2, 0, 1024))
                _advance(p, screen, outer, 768)
                self.assertEqual((p.word(E), p.byte(0x7EFACA), p.byte(MASK), p.byte(0x1F27)), (0, flag, 21, 6))
                self.assertEqual(stage._right(p, self.rows, 2752, 625, 2880), [] if flag else [(40, E)])

    def test_two_direct_scroll_markers_coexist_and_never_advance_the_delay(self):
        p = deepcopy(self.p)
        self.assertEqual(stage._right(p, self.rows, 4256, 864, 4384), [(56, E)])
        expected = [(0x82FCB3, 0x86E47F), (0x82FCB9, 0x86E480)]
        self.assertEqual(_read_adjustment(p), expected)
        self.assertEqual((p.word(E+12), p.word(E+6), p.word(0xBE)), (0xFB1A, 0x3000, 256))
        self.assertEqual(stage._right(p, self.rows, 4352, 864, 4480), [(58, E+16), (59, A)])
        self.assertEqual(_read_adjustment(p), expected)
        self.assertEqual((p.word(E+28), p.word(E+22), p.word(0xBE)), (0xFB24, 0x3000, 256))
        for _ in range(49):
            self.assertEqual(_read_adjustment(p), [])
            self.assertEqual(p.trace.count(0x82FCE4), 2)
        self.assertEqual([p.word(E+i) for i in (0, 6, 16, 22)], [0x101, 0x3000]*2)
        self.assertEqual([p.byte(a) for a in (0x7EFB1A, 0x7EFB24, 0xC9, 0xCA)], [1, 1, 0, 0])
        stage.layers._publish(p)
        self.assertEqual(stage.layers._port(p, 0x2112), [0, 1])

    def test_artificial_reference_alias_changes_word_only_if_camera_step_is_skipped(self):
        p = deepcopy(self.p)
        self.assertEqual(stage._right(p, self.rows, 4256, 864, 4384), [(56, E)])
        p.put(0x1F2E, A, 2)
        skip = deepcopy(p)
        skip.put(0x1F19, 1)
        skip.run(0x80D285, stop=(0x80D2AD, *transfer.STOP), limit=6000)
        self.assertNotIn(0x80D55D, skip.trace)
        self.assertEqual((skip.word(0x1F2D), skip.word(0xBE)), (0x6800, 0))
        p.run(0x80D28D, stop=(0x80D2AD, *transfer.STOP), limit=6000)
        self.assertLess(p.trace.index(0x80D57F), p.trace.index(0x82FCC4))
        self.assertEqual((p.word(0x1F2D), p.word(0xBE)), (0, 256))

    def test_artificial_entry_traverses_adjustments_excluded_from_normal_visits(self):
        p = deepcopy(self.p)
        self.assertEqual(stage._right(p, self.rows, 4256, 864, 4384), [(56, E)])
        _read_adjustment(p)
        p.d = E
        changes, hits = [], []
        for t in range(1, 317):
            with Reads(p, 0x86E47F, 0x86E4BC) as reads:
                p.run(0x82FCE6)
            if reads:
                changes.append((t, p.byte(E+6)))
                hits.extend(reads)
        self.assertEqual([index for _, index in changes], [*range(2, 60, 2), 0])
        self.assertEqual((changes[0], changes[-1]), ((48, 2), (316, 0)))
        self.assertEqual((p.byte(0x1F2D), p.word(E+6)), (0, 0x3000))
        self.assertEqual({addr for _, addr in hits}, set(range(0x86E47F, 0x86E4BC)))
        self.assertEqual(hits[-3:], [(0x82FCEE, 0x86E4BB), (0x82FCF5, 0x86E47F), (0x82FCFB, 0x86E480)])


if __name__ == "__main__":
    unittest.main()
