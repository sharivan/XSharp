"""B90. Wire Sponge weather marker ownership across repeated camera visits."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from native_x3_frost_post import Trace
from test_x2_slidame_contact import fork
import native_x2_wire_seed as seed

FIRST, SECOND, THIRD = 0xD18, 0xD58, 0xD98
SLOTS = tuple(range(FIRST, 0x10D8, 64))
LINK, MARK = 0xFA2A, 0x7EFA2A
PERIODS = ((1889, 1983, THIRD), (2125, 2245, THIRD),
           (2387, 2588, THIRD), (2713, 2844, SECOND))


def word(w, off):
    return int.from_bytes(w[off:off+2], "little")


def camera(p, previous, x, y):
    p.db, p.d, p.p, p.s = 6, 0, 0x34, 0x1FF
    for addr, v in ((0x1E7A, previous), (0x1E5D, x), (0x1E7C, y), (0x1E60, y)):
        p.put(addr, v, 2)
    p.trace = Trace(p)
    p.run(0xDC50, limit=2000)
    if (p.pc, p.s, p.db, p.d, p.m, p.ix) != (0xDCE8, 0x1FF, 6, 0, 8, 8):
        raise AssertionError("Unexpected camera return")
    return p.trace.elapsed


def directory(image, stage=2):
    p = Probe(image, db=6)
    p.put(0x1FAD, stage)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=35000)
    return p


def restore_low(p, w):
    # Carry high placement flags and resource lookup state across the isolated calls.
    p._ram.update(enumerate(w, 0x7E0000))
    p.trace = []
    p.db, p.d, p.p, p.s = 6, 0, 0x34, 0x1FF
    p.a = p.x = p.y = 0


def dispatch(p, rows, t, slot):
    a, b = rows[t-1], rows[t]
    restore_low(p, a)
    for addr in (0x09CC, 0x09DD, 0x09DE, 0x09E0, 0x09E1):
        p.put(addr, b[addr])
    p.d = slot
    p.run(0xD211, limit=7000)


def record(p, d):
    return bytes(p.byte(d+j) for j in range(64))


def writes(p, addr, size=1):
    return [v for address, v in p.writes if addr <= p._address(address) < addr+size]


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class WireOrb(unittest.TestCase):
    def test_each_column_with_its_neighbors_and_stage_one_control(self):
        image = load_game("X2")
        template = directory(image)
        for x, y, link, extra, also in (
                (448, 736, LINK, 0, ()), (1184, 752, 0xFA70, 326, ()),
                (2880, 224, 0xFB6A, 880, (0xFB65, 0xFB6F)), (4032, 224, 0xFB9C, 0, ())):
            for mode, clocks in (("new", 3850), ("claimed", 2174), ("busy", 5448)):
                with self.subTest(x=x, mode=mode):
                    p = fork(template)
                    flag = 0x7E0000+link
                    for neighbor in also:
                        p.put(0x7E0000+neighbor, 1)
                    if mode == "busy":
                        for d in SLOTS:
                            p.put(d+1, 1)
                    p.put(flag, int(mode == "claimed"))
                    self.assertEqual(camera(p, x-1, x, y), clocks+extra)
                    self.assertEqual(p.byte(flag), mode != "busy")
                    self.assertEqual(writes(p, flag), [1] if mode == "new" else [])
                    self.assertEqual(p.trace.count(0xDAEA), {"new": 1, "claimed": 0, "busy": 15}[mode])
                    if mode == "new":
                        self.assertEqual((p.word(FIRST), p.word(FIRST+10), p.word(FIRST+12)), (1, 32, link))
        for skipped in (1, 2):
            p = directory(image, 1)
            slot = SLOTS[skipped]
            for d in (FIRST, THIRD if skipped == 1 else SECOND):
                p.put(d, 0x200, 2)
            self.assertEqual(camera(p, 447, 448, 784), 3850+174*skipped)
            self.assertEqual((p.word(slot+10), p.word(slot+12), p.word(slot+5), p.word(slot+8)),
                             (0x49, 0xFA1B, 720, 896))

    def reuse(self, p, rows):
        # $0D98 retires as an orb and still contains its old link when
        # the Croaker in $0D18 creates a child in that same record.
        self.assertEqual(p.byte(MARK), 0)
        for t in range(2588, 2671):
            self.assertEqual((word(rows[t], THIRD), word(rows[t], THIRD+12)), (0, LINK))
        for t in range(2671, 2714):
            dispatch(p, rows, t, FIRST)
            if t == 2671:
                self.assertIn(0x07A718, p.trace)
                self.assertIn(0x07A71D, p.trace)
                self.assertEqual((p.word(THIRD), p.word(THIRD+10)), (1, 0x18))
            self.assertEqual(writes(p, 0x7E0000+THIRD+12, 2), [])
            self.assertEqual(writes(p, MARK), [])
            p.d = THIRD
            p.run(0xD211, limit=7000)
            self.assertEqual(writes(p, 0x7E0000+THIRD+12, 2), [])
            self.assertEqual(writes(p, MARK), [])
            self.assertEqual(record(p, THIRD), rows[t][THIRD:THIRD+64], t)
            self.assertEqual((p.word(THIRD+10), p.word(THIRD+12), p.byte(MARK)), (0x18, LINK, 0))

    def admit(self, p, rows, t, slot):
        a, b = rows[t-1], rows[t]
        restore_low(p, a)
        previous, x, y = word(a, 0x1E5D), word(b, 0x1E5D), word(b, 0x1E60)
        self.assertEqual((previous, x, y, word(a, 0x1E60)), (446 if t in (1889, 2387) else 447, 448, 784, 784))
        self.assertEqual((word(b, 0x1E7A), word(b, 0x1E7C)), (previous, y))
        self.assertEqual([d for d in SLOTS if p.word(d)], [FIRST, THIRD if slot == SECOND else SECOND])
        self.assertEqual(p.byte(MARK), 0)
        claimed = fork(p)
        claimed.put(MARK, 1)
        self.assertEqual(camera(claimed, previous, x, y), 2174)
        self.assertEqual((claimed.word(slot), claimed.trace.count(0xDAEA)), (0, 0))
        self.assertEqual(camera(p, previous, x, y), 3850+174*SLOTS.index(slot))
        self.assertEqual(writes(p, MARK), [1])
        self.assertIn(0xDD60, p.trace)
        self.assertIn(0xDD92, p.trace)
        self.assertNotIn(0x049915, p.trace)
        self.assertEqual(record(p, slot), b[slot:slot+64])
        self.assertEqual((p.word(slot), p.word(slot+10), p.word(slot+12)), (1, 0x20, LINK))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Set XSHARP_TEST_SCENE_DIR")
    def test_basic_movements_releases_then_reuses_the_record_without_claiming_the_marker(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        image = load_game("X2")
        rows = seed.slope.frames(root, seed.reference(seed.BASIC))
        saved = seed.begin(image, root, seed.BASIC)[0]
        p = directory(image)
        for addr in range(0x7F8200, 0x7F8400):
            p.put(addr, saved.byte(addr))
        skipped = []
        visits = 0
        for start, end, slot in PERIODS:
            if slot == SECOND:
                self.reuse(p, rows)
            self.admit(p, rows, start, slot)
            for t in range(start+1, end+1):
                a, b = rows[t-1], rows[t]
                if a[0x09CB] == b[0x09CB]:
                    skipped.append(t)
                    self.assertEqual(a[slot:slot+64], b[slot:slot+64])
                    if t == 2587:
                        bad = fork(p)
                        dispatch(bad, rows, t, slot)
                        self.assertEqual((bad.word(slot), bad.byte(MARK)), (0, 0))
                        self.assertEqual((word(b, slot), p.byte(MARK)), (0x0201, 1))
                    continue
                visits += 1
                dispatch(p, rows, t, slot)
                self.assertEqual(record(p, slot), b[slot:slot+64], t)
                self.assertEqual((p.byte(MARK), 0x049969 in p.trace, 0xDB58 in p.trace),
                                 (int(t < end), t == end, t == end), t)
                self.assertEqual(writes(p, MARK), [0] if t == end else [])
                if t == start+1:
                    self.assertEqual(p.word(slot), 0x201)
            self.assertEqual((p.word(slot), p.word(slot+12)), (0, LINK))
        self.assertEqual((skipped, visits), ([2567, 2577, 2587, 2819], 542))


if __name__ == "__main__":
    unittest.main()
