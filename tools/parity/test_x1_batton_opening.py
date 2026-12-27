"""X1 Batton activation, shared proximity words and the first pursuit updates."""
from copy import deepcopy
import gzip
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
import test_x1_bomb_slot_order as actions
import test_x1_stage_admission as stage
from native_probe import C, M, N, Probe, X, Z
from test_x1_bee_capacity import Reads


A, P, S = 0x0E68, 0x0BA8, 0x1928
STOP = actions.salvo.STOP
CAVE = asm.ROOT / "docs/parity/penguin-stage-cave/native"
REV1 = "C65216760BA99178100A10D98457CF11496C2097"
SCENE = "58CAA46E81C397FF5A3C12B2E746B6D4EB975525EDCB1004133681DA44D625D6"
# Stage, marker address, integer X, Y, parameter, first update and last update.
MARKERS = {
    14: (8, 0x859A87, 1637, 1104, 129, 158, 204),
    15: (8, 0x859A8F, 1784, 1204, 129, 245, 307),
    17: (3, 0x858A90, 1232, 569, 0, 1, 71),
    19: (3, 0x858A9F, 1360, 571, 1, 1, 71),
}
COLUMNS = ("visit", "mode", "phase", "flags", "remaining", "pose", "opening",
           "aimCountdown", "period", "timer", "x", "y", "playerX", "playerY")


def _check(condition, message):
    if not condition:
        raise ValueError(message)


def captured_scene():
    """Load the separate Rev 1 WRAM evidence, never as a code image."""
    metadata = json.loads((CAVE / "metadata.json").read_text(encoding="utf-8"))
    _check(metadata["rom_sha1"] == REV1 and metadata["scene_sha256"] == SCENE,
           "Unexpected cave revision or capture")
    scene = gzip.decompress((CAVE / "scene.bin.gz").read_bytes())
    _check(metadata["scene_bytes_per_frame"] == 8192 and len(scene) == 8192 * (metadata["frames"] + 1)
           and sha256(scene).hexdigest().upper() == SCENE, "Unexpected cave recording")
    return scene


def _read(scene, t, address, width=1):
    start = t*8192 + address
    return int.from_bytes(scene[start:start+width], "little")


def _claim(image, index, scene):
    k, address, x, y, kind, start, _ = MARKERS[index]
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[k][2]
    row = events[index]
    _check((row.address, row.kind, row.selector, row.x, row.y, row.parameter) ==
           (address, 3, 45, x, y, kind), "Unexpected Batton placement")
    p = stage.foreground(image, k)
    p.run(0x80DB70, limit=6000)
    p.run(0x80DB87, limit=30000)
    if k == 8:
        # The release path leaves old fractions, velocities and scratch.
        # Supply exactly these eleven bytes from the vacant pre-claim slot.
        _check(_read(scene, start-2, A, 2) == 0, "Occupied pre-claim slot")
        for offset in (4, 7, 26, 27, 28, 29, 30, 42, 43, 45, 46):
            p.put(A + offset, _read(scene, start-2, A + offset))
        # Set 0 is a source of the two metadata bytes. No particular loading
        # history is inferred. Sets 1 through 3 install the same pair.
        objects, _ = programs.probe_set("X1", image, programs.catalogue("X1", image), 8, 0)
        for target, value in objects.writes:
            if target in (0x7F824A, 0x7F834A):
                p.put(target, value)
        left, top, px, py = (_read(scene, start-1, offset, 2) for offset in (0x1E4D, 0x1E50, P + 5, P + 8))
    else:
        left, top, px, py = row.column*32 - 256, 512, x - 128, y + 112
    _check(stage._right(p, events, left, top, px) == [(index, A)], "Unexpected right-edge claim")
    actions._player(p, image, px, py)
    _check((p.word(A), p.word(A + 5), p.word(A + 8), p.word(A + 32)) == (1, x, y, 0),
           "Nonempty descriptor at claim")
    p.put(0x1F19, 1)
    return p


def _select(p, slot):
    p.d = slot
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def _tick(p, clock, px, py, left, top):
    stage.layers._camera(p, left, top, px)
    p.put(P + 8, py, 2)
    stage._clear_lists(p)
    p.put(0xB9C, clock, 2)
    _select(p, 0)
    p.run(0x80D267, stop=(0x80D2AD, *STOP), limit=45000)
    _check((p.pc, p.s, p.db) == (0x80D2AD, 0x1FF, 0x86), "Unexpected end of actor and effect sweeps")


def _sample(p, t):
    return [t, p.byte(A + 1), p.byte(A + 2), p.byte(A + 15), p.byte(A + 19),
            p.byte(A + 23) & 127, p.byte(A + 59), p.byte(A + 55), p.byte(A + 56), p.word(A + 51),
            p.word(A + 5)*256 + p.byte(A + 4), p.word(A + 8)*256 + p.byte(A + 7),
            p.word(P + 5), p.word(P + 8)]


def opening_trace(image, index, *, scene=None, save=()):
    """Start at a real placement. Return samples and observations at the two probes."""
    level, _, x, y, _, first, last = MARKERS[index]
    if level == 8 and scene is None:
        scene = captured_scene()
    p = _claim(image, index, scene)
    rows, forks = [], {}
    facts = dict(stores=[], reads=[], reach=[], bursts=[], charge=[], records=0)
    write = p._write

    def record(address, value, bits):
        if address & 65535 == A + 32:
            _check(p.d == A and bits == 16, "Unexpected pointer write")
            facts["stores"].append((t, p.trace[-1], value))
        if p.trace[-1] == 0x87A3E6:
            _check(p.word(p.x + 10) == 0x0C10 and address & 65535 == p.x + 8,
                   "Unexpected child record")
            facts["bursts"].append((t, p.x, p.word(p.x + 5), value))
        write(address, value, bits)

    for t in range(first, last+1):
        if level == 8:
            # Post-movement integer player and logic clock, pre-camera view.
            clock, px, py = (_read(scene, t, addr, 2) for addr in (0xB9C, P + 5, P + 8))
            left, top = (_read(scene, t-1, addr, 2) for addr in (0x1E4D, 0x1E50))
        else:
            clock, px, py = t, x - (128 if t <= 2 else 127), y + 112
            left, top = x - 128, 512
        p._write = record
        try:
            with Reads(p, 0x86CEFB, 0x86E47F) as reads:
                _tick(p, clock, px, py, left, top)
        finally:
            del p._write
        pointers = [(pc, address) for pc, address in reads if 0x849C0E <= pc <= 0x849D06]
        if pointers:
            _check(0x849B1F in p.trace, "Unexpected source of descriptor reads")
            facts["reads"].append((t, p.word(A + 32), pointers))
        threshold = [(pc, addr) for pc, addr in reads if 0x86E47B <= addr < 0x86E47F]
        if threshold:
            facts["reach"].append((t, x - px, threshold))
        if 0x87A3E6 in p.trace:
            effect = facts["bursts"][-1][1]
            _check(p.trace.index(0x87A3E6) < p.trace.index(0x82EDA9), "Late effect initialization")
            facts["charge"].append([(pc, addr) for pc, addr in reads if 0x86DD51 <= addr < 0x86DD55])
            _check((p.word(effect), p.word(effect + 10)) == (0x101, 0xC10), "Missing active effect")
            if level == 8:
                for offset, size in ((0, 2), (5, 2), (8, 2), (10, 2)):
                    _check(p.word(effect + offset) == _read(scene, t, effect + offset, size),
                           "Different child identity or coordinates")
        if level == 8:
            # Compare every byte at the end of the sweep, including the
            # residual values. Never copy a post-update field back into p.
            offset = t*8192 + A
            _check(bytes(p.byte(A + i) for i in range(64)) == scene[offset:offset + 64],
                   f"Different body slot on local cave frame {t}")
            facts["records"] += 1
        rows.append(_sample(p, t))
        if t in save:
            forks[t] = deepcopy(p)
    return rows, facts, forks


def _box_reads(pointer):
    base = 0x860000 | pointer
    return [(0x849C4E, base + 2), (0x849C59, base + 3), (0x849C80, base), (0x849C80, base + 1)]


_X2_READ = [(0x82FC4F, 0x86E47D), (0x82FC4F, 0x86E47E)]
_EFFECT_READ = [(0x82EDA9, 0x86DD51), (0x82EDC1, 0x86DD54), (0x82EDC6, 0x86DD52), (0x82EDCB, 0x86DD53)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class BattonOpening(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_mine_sibling_stores_then_contacts(self):
        for index, initial, second, turn, closed, opened in (
            (17, 0x87A176, 0x87A1E9, 44, 0xCEFB, 0xCF05),
            (19, 0x87A17E, 0x87A1F1, 29, 0xCF0F, 0xCF19),
        ):
            with self.subTest(index=index):
                rows, facts, forks = opening_trace(self.image, index, save=(1, turn-1, 36))
                self.assertEqual(facts["stores"], [(1, initial, closed), (turn, second, opened)])
                # The entry visibility byte suppresses the first contact.
                # When the second word is written the new box is read at once.
                self.assertEqual(facts["reads"], [
                    (t, ptr, _box_reads(ptr)) for t in range(2, 72)
                    for ptr in (closed if t < turn else opened,)
                ])
                self.assertEqual(facts["reach"], [(2, 128, _X2_READ), (3, 127, _X2_READ)])
                self.assertEqual([r[1:3] for r in rows[:3]], [[2, 0], [2, 0], [4, 0]])
                self.assertEqual(rows[turn-1][1:3], [4, 2])
                self.assertEqual(rows[turn-1][9], 600)
                self.assertEqual(rows[turn-1][10:12], rows[0][10:12])
                x, y = rows[0][10:12]
                self.assertEqual(rows[turn][9:12], [599, x-181, y+181])
                for previous, pointer in ((1, closed), (turn-1, opened)):
                    # Artificial overlap at the first eligible visit. Both
                    # actor pointers come solely from the original STA $20.
                    p = forks[previous]
                    p.put(P + 5, p.word(A + 5), 2)
                    p.put(P + 8, p.word(A + 8), 2)
                    _select(p, A)
                    with Reads(p, 0x86CEFB, 0x86CF1D) as reads:
                        p.run(0x80D546, stop=STOP, limit=9000)
                    self.assertEqual((p.pc, p.d, p.word(A + 32)), (0x849D07, A, pointer))
                    self.assertEqual(reads, _box_reads(pointer) + [
                        (0x849CCE, 0x860000 + pointer + i) for i in (1, 2)
                    ])
                    self.assertLess(p.trace.index(0x849B1F), p.trace.index(0x849B25))
                    if previous > 1:
                        self.assertLess(p.trace.index(second), p.trace.index(0x849B1F))
                if index == 17:
                    self.assertEqual((rows[2][4], rows[turn-1][6]), (20, 0))
                    self.assertEqual(facts["bursts"], [])
                else:
                    self.assertEqual([r[4:7] for r in rows[26:29]], [[2, 1, 0], [7, 4, 1], [3, 5, 1]])
                    self.assertEqual([b[0] for b in facts["bursts"]], [37, 45, 53, 61, 69])
                    self.assertEqual(facts["charge"], [_EFFECT_READ]*5)
                    # Keep all effect slots busy at attempt 1. Stop before
                    # dispatching any synthetic occupant in a later sweep.
                    p = forks[36]
                    self.assertEqual(p.byte(A + 58), 1)
                    for slot in range(S, 0x1CE8, 32):
                        self.assertEqual(p.byte(slot), 0)
                        p.put(slot, 1)
                    last = deepcopy(p)
                    _select(last, A)
                    last.run(0x80D546, stop=STOP, limit=9000)
                    self.assertIn(0x87A3E6, last.trace)
                    self.assertEqual((last.word(0x1CE8), last.word(0x1CF2)), (1, 0x0C10))
                    p.put(0x1CE8, 1)
                    _select(p, A)
                    p.run(0x80D546, stop=STOP, limit=9000)
                    self.assertEqual((p.trace.count(0x8282D8), p.word(0x1D08)), (31, 0))
                    self.assertIn(0x87A3CA, p.trace)
                    self.assertNotIn(0x87A3E6, p.trace)
                    self.assertEqual((p.pc, p.byte(A + 58)), (0x80FAAC, 8))

    def test_cave_recording_body_and_effects_before_lethal_contact(self):
        scene = captured_scene()
        for index, wake, turn, vy, bursts in (
            (14, 161, 186, 114, [(194, S, 1629, 1107), (202, S+32, 1622, 1111)]),
            (15, 261, 273, -114, [(281, S, 1776, 1200), (289, S+32, 1769, 1197),
                                 (297, S+64, 1762, 1193), (305, S, 1755, 1190)]),
        ):
            with self.subTest(index=index):
                rows, facts, _ = opening_trace(self.image, index, scene=scene)
                start, last = MARKERS[index][-2:]
                self.assertEqual(facts["records"], last-start+1)
                self.assertEqual(facts["stores"], [(start, 0x87A17E, 0xCF0F), (turn, 0x87A1F1, 0xCF19)])
                self.assertEqual(facts["reach"][-2:], [(wake-1, 128, _X2_READ), (wake, 127, _X2_READ)])
                self.assertEqual(len(facts["reads"]), last-start)
                self.assertEqual(facts["bursts"], bursts)
                self.assertEqual(facts["charge"], [_EFFECT_READ]*len(bursts))
                self.assertEqual(rows[wake-start][1:3], [4, 0])
                x, y = rows[0][10:12]
                pos = turn-start
                self.assertEqual(rows[pos-1][4:7], [7, 4, 1])
                self.assertEqual(rows[pos][9:12], [600, x, y])
                self.assertEqual(rows[pos+1][9:12], [599, x-229, y+vy])
        self.assertEqual([_read(scene, 243, A+i) for i in (4, 7)], [1, 118])

    def test_cave_sets_agree_on_child_metadata(self):
        catalogue = programs.catalogue("X1", self.image)
        for index in range(4):
            objects, _ = programs.probe_set("X1", self.image, catalogue, 8, index)
            self.assertEqual([(a, b) for a, b in objects.writes if a in (0x7F824A, 0x7F834A)],
                             [(0x7F824A, 0), (0x7F834A, 43)])

    def test_threshold_words_and_optional_vertical_branch(self):
        for x in (0, 2):
            for dx in (-128, -127, 127, 128):
                for dy in (-128, -127, 127, 128):
                    for y in (0, 1):
                        # Direct ABI controls. The placed bats use X=2, Y=0.
                        p = Probe(self.image, d=A, db=0x86, x=x, y=y)
                        for axis, delta in ((5, dx), (8, dy)):
                            p.put(A + axis, 0x400 + delta, 2)
                            p.put(P + axis, 0x400, 2)
                        with Reads(p, 0x86E47B, 0x86E47F) as reads:
                            p.run(0x82FC41)
                        vertical = abs(dx) < 128 and y
                        success = abs(dx) < 128 and (not y or abs(dy) < 128)
                        pcs = [0x82FC4F] + ([0x82FC64] if vertical else [])
                        self.assertEqual(reads, [(pc, 0x86E47B+x+i) for pc in pcs for i in (0, 1)])
                        self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix), (x, y, A, 0x86, 8, 8))
                        self.assertEqual((p.pc, p.a & 255), (0x82FC6D, 0) if success else (0x82FC72, 1))
                        flags = (Z if success else 0) | (0 if vertical and success else C)
                        self.assertEqual(p.p & (N | Z | C), flags)


if __name__ == "__main__":
    unittest.main()
