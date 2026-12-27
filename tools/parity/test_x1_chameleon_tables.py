"""Two actual X1 boss entries and directed Sting Chameleon control branches."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify
import native_x1_chameleon_tables as ch
from native_x1_chameleon_tables import B, W, STOP
from test_x1_bank82_successors import motion, select
from test_x1_bee_capacity import weapon_visit


def _action(image, action, step=0, *, timer=0, hidden=False):
    """Inject a combat branch at the actual marker with no concurrent tasks."""
    p = ch.start(image, 2)
    for off, n in ((1, 4), (2, action), (3, step), (14, 0x81), (17, 0x2B), (22, 0x23), (38, 6),
                   (39, 32), (47, 1), (48, int(hidden)), (52, timer), (55, int(hidden)), (58, 10)):
        p.put(B+off, n)
    select(p, B)
    p.a = 3
    p.run(0x848F07)
    p.put(0xC32, 1)
    p.put(0xBA6, 0, 2)
    return p


def _combat(p, tick):
    select(p, B)
    ch.boss._queue_reset(p, tick)
    p.run(0x88870E, stop=(*STOP, 0x8280B4), limit=25000)
    ch._require((p.pc, p.s, p.db, p.d, p.m, p.ix) == (0x8280B4, 511, 0x86, B, 8, 8), "Bad combat return")


def _shots(p):
    return [s for s in range(0x1428, 0x1628, 64) if p.byte(s) and p.byte(s+10) == 17]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class ChameleonTables(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(ch._initial.cache_clear)

    def test_cpu_read_receipts_exclude_the_unread_terrain_prefix_and_the_dma_requests(self):
        data = ch.report(self.image)
        asm.verify(ch.documents(data), ch.DEST)
        self.assertEqual([(r["stage"], r["marker"], r["layerY"]) for r in data["rooms"]],
                         [("02", 74, 512), ("0B", 23, 256)])
        for room in data["rooms"]:
            self.assertEqual([e["visit"] for e in room["changes"]], [1, 60, 90, 150, 240, 263, 279, 451, 514, 531])
            self.assertEqual([e["y"] for e in room["changes"]], [320, 320, 320, 350, 350, 414, 414, 414, 414, 414])
            self.assertEqual((room["updates"], room["firstHP"], room["lastHP"], room["firstScan"]),
                             (472, 452, 514, 532))
            requested = {addr for source in room["publishedStarts"]
                         for addr in range(int(source.replace(":", ""), 16), int(source.replace(":", ""), 16)+64)}
            self.assertEqual(requested, set(range(ch.WAVE, ch.WAVE+126)))
        self.assertEqual([r["pose"] for r in data["poses"]], list(range(50)))
        for result in data["tongue"]:
            d = result["aim"]
            visits = [(e["visit"], e["marker"]) for e in result["rows"]]
            self.assertEqual(visits, [(t, 2*d-int(t < 11)) for t in range(9, 15)] if d
                             else [(t, 1) for t in range(18, 22)])
        source = "docs/parity/native-x1-chameleon-tables/x1.json"
        actual = list(evidence_ranges(data, source))
        self.assertEqual(actual, [("X1", row["address"], row["length"], row["sha256"]) for row in data["ranges"]])
        offsets = {n for _, base, count, digest in actual for n in verify(self.image, base, count, digest, source)}
        self.assertEqual(offsets, set(range(0x3471F, 0x34771)) | set(range(0x34776, 0x3479F)))
        self.assertEqual((len(offsets), data["cpuBytes"]), (123, 123))
        self.assertEqual(data["hdmaRanges"][0]["length"], 126)
        self.assertEqual(list(evidence_ranges(dict(data, ranges=[]), source)), [])
        with self.assertRaisesRegex(ValueError, "revision"):
            ch.report(b"unrecognized")

    def test_clear_gate_does_not_remove_the_fortress_actor(self):
        for stage in ch.MARKERS:
            p = ch.start(self.image, stage)
            p.put(0x1F8A, 64)
            p.put(0x1F86+2*stage, 64)
            previous = p.byte(0x1F23)
            ch.boss._scan(p, 1, stop=STOP)
            self.assertEqual(0x888555 in p.trace, stage == 2)
            self.assertEqual(p.byte(0x1F23), previous + int(stage == 2))
            self.assertEqual((p.byte(B), p.byte(0xBAA)), (0, 0) if stage == 2 else (1, 30))
            if stage == 11:
                self.assertEqual((p.byte(B+52), p.word(0x1E90)), (59, 256))
        p = ch.start(self.image, 2)
        p.put(0x1F26, 1)
        ch.boss._scan(p, 1, stop=STOP)
        self.assertEqual((p.pc, p.trace[-1]), (0x8087A2, 0x888598))

    def test_seven_descriptors_leave_an_unchecked_eighth_write(self):
        for occupied in range(8):
            p = ch.Probe(self.image, d=B, db=0x86)
            for n in range(occupied):
                p.put(0xAA1+7*n, 1)
            p.run(0x888D79)
            s = 0xAA1+7*occupied
            self.assertEqual((p.byte(B+53), p.word(s)), (7*occupied, 0x4201))
            self.assertEqual([p.byte(s+j) for j in range(2, 7)], [15, 210, 10, 0, 134])
            p.run(0x888D2F)
            ch.layers._publish(p)
            self.assertEqual(ch._header(p, 1), 0x86C7B1)
            channels = ch.layers._channels(p)
            if occupied < 7:
                self.assertEqual(channels[7-occupied], ch.CHANNEL)
            else:
                self.assertEqual((s, p.word(s)), (0xAD2, 0xB1A0))
                self.assertEqual(sorted(channels), list(range(1, 8)))
                self.assertNotIn(ch.CHANNEL, channels.values())
            p.put(0xAD3, 0xAE)
            with self.assertRaisesRegex(ValueError, "address"):
                ch._header(p, 1)

    def test_diagonal_timeout_skips_the_same_motion_terrain_correction(self):
        base = _action(self.image, 4, 2, hidden=True)
        for y, count, terminal_y, flags, next_step in (
                (350, 1, 352, 0, 4), (350, 2, 352, 0, 2),
                (413, 1, 415, 0, 4), (413, 2, 414, 4, 4)):
            p = deepcopy(base)
            p.put(B+8, y, 2)
            p.put(B+28, -512, 2)
            p.put(B+52, count)
            _combat(p, 1)
            self.assertIn(0x888A18, p.trace)
            self.assertEqual(0x8491BE in p.trace, count == 2)
            self.assertEqual((motion(p, B)[1], p.byte(B+43), p.word(B+32)), (terminal_y*256, flags, 0xC771))
            self.assertEqual((p.byte(B+3), p.byte(B+52)), (next_step, 32 if next_step == 4 else 1))
            self.assertNotIn(0x849B43, p.trace)

    def test_all_reveal_exits_see_an_ordinary_pellet_on_the_first_visible_call(self):
        for step, exit_pc in ((6, 0x888A67), (12, 0x888ADA), (16, 0x888AE4)):
            p = _action(self.image, 4, step, timer=2, hidden=True)
            p.put(B+57, 1)
            p.put(W, 1)
            p.put(0xBAD, p.word(B+5)-16, 2)
            p.put(0xBB0, p.word(B+8)+3, 2)
            p.put(0xBB9, 64)
            p.put(0xBDD, 1)
            weapon_visit(p)
            self.assertEqual((p.word(W+5), p.word(W+8), p.word(W+32)), (8144, 320, 0xBE1D))
            if step != 16:
                _combat(p, 1)
                self.assertNotIn(0x849B43, p.trace)
                self.assertEqual((p.byte(B+48), p.byte(B+55)), (1, 1))
            _combat(p, 2)
            self.assertLess(p.trace.index(exit_pc), p.trace.index(0x88873B))
            self.assertLess(p.trace.index(0x88873B), p.trace.index(0x849B43))
            self.assertEqual((p.byte(B+39), p.byte(B+51), p.byte(B+55)), (0x9F, 59, 0))

    def test_rain_consumes_the_failed_marker_and_waits_for_the_next_frame(self):
        base = _action(self.image, 6)
        for blocked in (False, True):
            p = deepcopy(base)
            if blocked:
                for s in range(0x1428, 0x1628, 64):
                    p.put(s, 1)
            attempts, births = [], []
            for t in range(1, 130):
                _combat(p, t)
                if 0x828358 in p.trace:
                    attempts.append(t)
                    self.assertLess(p.trace.index(0x888B38), p.trace.index(0x828358))
                    self.assertLess(p.byte(B+23), 128)
                if 0x888B40 in p.trace:
                    births.append(t)
                if t == 33:
                    self.assertEqual((p.byte(B+3), p.byte(B+52)), (4, 60))
                if t == 34 and blocked:
                    p.put(0x1428, 0)
                if t == 97:
                    self.assertEqual((p.byte(B+3), p.byte(B+52)), (6, 32))
            self.assertEqual(attempts, [34, 41, 49, 57, 65, 73, 81, 89])
            self.assertEqual(births, [41] if blocked else attempts)
            self.assertEqual(p.word(B+2), 2)
            for s in _shots(p):
                self.assertEqual((p.byte(s+11), p.word(s+12)), (0, B))

    def test_volley_stops_after_the_first_failed_allocation_in_each_burst(self):
        p = _action(self.image, 8)
        calls = []
        for t in range(1, 170):
            _combat(p, t)
            if 0x828358 in p.trace:
                calls.append((t, p.trace.count(0x828358), p.trace.count(0x888EF8)))
        self.assertEqual(calls, [(9, 3, 3), (65, 3, 3), (121, 3, 2)])
        self.assertEqual((len(_shots(p)), p.word(B+2)), (8, 0))
        for n in (0, 1):
            q = _action(self.image, 8)
            for s in range(0x1428+n*64, 0x1628, 64):
                q.put(s, 1)
            for t in range(1, 10):
                _combat(q, t)
            self.assertEqual((q.trace.count(0x828358), len(_shots(q))), (n+1, n))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X2", "X3")),
                         "Requires the approved X2 and X3 USA images")
    def test_numeric_tables_are_not_reused_verbatim(self):
        for game in ("X2", "X3"):
            other = asm.load_game(game)
            for address, length in ((ch.SHAPES, 50), (ch.BODY, 32), (ch.GROUND, 36), (ch.WAVE, 126)):
                self.assertEqual(other.find(asm.read(self.image, address, length)), -1, (game, address))
