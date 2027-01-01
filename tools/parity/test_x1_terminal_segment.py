"""Stage 01 segmented enemy, three receivers and the history countdown.

Camera positions, object set, projectile aim and optional HP and capacity
controls are supplied. The initial approach executes item, actor, effect
and event sweeps. After launching a pellet only the enemy pass advances.
These are CPU visits and do not imply a display frame or a player route.
"""
from contextlib import contextmanager
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_damage_rows as damage
import native_x1_oam_order as oam
import test_x1_anglerge as scene
from test_x1_anglerge import ACTOR as HEAD, EVENT, SMALL, _require, select
from test_x1_boss_victory import P, W, _queue_reset, weapon_visit
from test_x1_stage01_emitter import _tick


BODY, TAIL = HEAD + 6 * 64, HEAD + 7 * 64
STOPS = (*scene.STOP, 0x8087A2, 0x818246, 0x818526, 0x80CF02)
PC = {0x849C4E: (2,), 0x849C59: (3,), 0x849C80: (0, 1), 0x849CCE: (1, 2)}
ROOM = {46: (6176, 5600, 5872, 800, 1048), 52: (6688, 6144, 6400, 256, 536)}
BOXES = {
    0xCC30: (0, 5, 11, 19),
    0xCCC2: (0, 0, 10, 12),
    0xCD09: (0, 0, 12, 13),
    0xCD0D: (0, 241, 10, 26),
}


@contextmanager
def _inspect(p):
    """Capture stores and effective reads for a single selected visit.

    The X pointer belongs to the current actor. Save its D before the
    rectangle service changes it to zero. Only observe, never patch RAM.
    """
    log = dict(writes=[], data=[], shots=[], boxes=[])
    write, byte = p._write, p.byte
    owner = None

    def store(address, value, bits):
        write(address, value, bits)
        pc = p.trace[-1]
        if pc in (0x82BDEE, 0x82C74A, 0x8194BC, 0x82C3F4, 0x82C3F8, 0x82C79E, 0x82C822, 0x82C829):
            log["writes"].append((pc, address, value & ((1 << bits) - 1), bits, p.d, p.ix))

    def read(address):
        nonlocal owner
        value = byte(address)
        pc = p.trace[-1] if p.trace else None
        if pc == 0x849C47:
            owner = p.d
        elif pc in PC and p.y == 0xBE1D and p.x in BOXES:
            _require((p.d, p.db, p.m, p.ix) == (0, 0x86, len(PC[pc]) * 8, 16),
                     "Unexpected rectangle widths or bank")
            log["boxes"].append((owner, p.x, pc, address, value))
        elif pc in (0x82BDCE, 0x82BDD3, 0x82BDD9, 0x82BDDF, 0x82BDE5):
            _require((p.d, p.db, p.m, p.ix) == (HEAD, 0x86, 16, 8), "Unexpected setup width")
            log["data"].append((pc, p.x, address, value))
        elif pc in (0x849E25, 0x849E40, 0x849E6E):
            _require((p.x, p.db, p.m, p.ix) == (W, 0x86, 16 if pc == 0x849E25 else 8, 16),
                     "Unexpected response width")
            log["shots"].append((p.d, pc, address, value))
        return value

    p.byte, p._write = read, store
    try:
        yield log
    finally:
        del p.byte, p._write


def _first(image, marker):
    if marker == 52:
        return scene.admit(image, 52)
    _require(marker == 46, "Expected stage 01 event $14")
    base, events, sets = scene.water(image)
    p = deepcopy(base)
    e = events[46]
    _require((e.address, e.column, e.kind, e.selector, e.parameter, e.x, e.y)
             == (0x858713, 188, 2, 20, 1, 6032, 1168), "Unexpected horizontal room")
    # Use only the object-set metadata. Crossing the preceding $15 at
    # (5602,1193) to the right would select the low nibble of $56.
    obj, _ = scene.programs.probe_set("X1", image, sets, 1, 6)
    for address, value in obj.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    _require(scene.entry._right(p, events, 5760, 1048, 5944) == [(46, EVENT)], "Unexpected admission")
    return p


def _room_visit(p, t, marker):
    if marker == 52:
        _tick(p, t)
        return
    scene.entry.layers._camera(p, 5872, 1048, 6032)
    p.put(P + 8, 1168, 2)
    scene.sweep(p, t)
    if t == 3:
        for src, dst in ((0x1E5E, 0x1E56), (0x1E60, 0x1E58), (0x1E68, 0x1E5A), (0x1E6E, 0x1E5C)):
            p.put(dst, p.word(src), 2)


def _seeds(image, marker):
    p = _first(image, marker)
    for t in (1, 2):
        _room_visit(p, t, marker)
    _require(p.word(HEAD + 10) == (0x123 if marker == 46 else 0x23) and not p.byte(EVENT),
             "Marker did not hand off to the head")
    with _inspect(p) as init:
        _room_visit(p, 3, marker)
    _require(p.word(TAIL + 10) == 0x0C25 and p.word(TAIL + 12) == HEAD, "Missing terminal record")
    _require(p.word(TAIL + 2) == 0 and p.byte(TAIL + 39) == p.byte(HEAD + 39) == 72,
             "Unexpected initial tail phase or HP")
    _require((p.word(HEAD + 5), p.word(HEAD + 8)) == ((6176, 1184) if marker == 46 else (6400, 736)),
             "Unexpected initial center")
    _require(tuple(p.word(a) for a in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)) == ROOM[marker][1:],
             "Unexpected camera bounds")
    snapshots = {}
    init["old"] = []
    for t in range(4, 129 if marker == 46 else 435):
        if t == 116 and marker == 52:
            # Change only the vertical origin for one sweep, within the
            # installed bounds. The main replay keeps its original 496.
            low = deepcopy(p)
            scene.entry.layers._camera(low, 6272, 536, 6400)
            low.put(P + 8, 608, 2)
            scene.sweep(low, t)
            snapshots[117] = low
        _room_visit(p, t, marker)
        if marker == 52:
            writes = [(a, v) for a, v in p.writes if 0x7FD24C <= a <= 0x7FD250]
            if writes:
                init["old"].append((t, writes))
            if t == 225:
                _require(all(k in p.trace for k in (0x82C28F, 0x82C295, 0x82C2A1)), "Absent ring update")
                _require((p.word(HEAD + 52), p.word(HEAD + 5), p.word(HEAD + 8)) == (81, 6400, 770),
                         "Unexpected old head record")
        if marker == 52 and t == 433:
            snapshots[434] = deepcopy(p)
        _require(0x82C7CE in p.trace, f"Absent action-zero return on t{t}")
        _require(bool(p.byte(TAIL + 14)) == (t == (128 if marker == 46 else 434)),
                 f"Unexpected visibility gate on {marker}/{t}")
    snapshots[t + 1] = p
    return snapshots, init


def _enemies(p, t):
    _queue_reset(p, t)
    select(p, 0)
    p.run(0x80D267, stop=(0x80D274, *STOPS), limit=35000)
    _require((p.pc == 0x80D274 and p.s == 0x1FF) or p.pc == 0x84A46D,
             f"Unexpected actor exit {p.pc:06X} on t{t}")


def _impact(base, t, x, y, hp=None):
    """Request an ordinary shot from the body, then visit the original target slots."""
    p = deepcopy(base)
    if hp is not None:
        p.put(HEAD + 39, hp)
        p.put(TAIL + 39, hp)
    # Requested muzzle point. These controlled origins need not be standable.
    _require(p.byte(P + 53) == p.byte(W) == p.byte(0x1F0D) == 0, "Occupied weapon slot")
    for off, value in ((5, x - 16), (8, y + 3), (32, 0xA552), (51, 0)):
        p.put(P + off, value, 2)
    p.put(P + 17, 64)
    p.put(P + 103, 1)
    p.put(P + 89, 0)
    p.d, p.a = P, 0
    with _inspect(p) as log:
        p.run(0x8193A8, limit=10000, stop=STOPS)
        _require(p.pc == 0x81942A and 0x8193E8 in p.trace, "Missing Buster admission")
        weapon_visit(p, sweep=True, stop=STOPS)
        _require(p.pc == 0x80D40F, "Unexpected weapon exit")
        weapon_visit(p, trails=True, stop=STOPS)
        _require(p.pc == 0x80D46C, "Unexpected trail exit")
        _require((p.word(W + 5), p.word(W + 8), p.word(W + 32)) == (x, y, 0xBE1D),
                 "Muzzle alignment failed")
        _enemies(p, t)
    _require(p.pc == 0x80D274, "Unexpected effect on contact")
    return p, log


def _saturated(seed, t):
    """Independent full-pool control. No synthetic occupants are dispatched."""
    p = deepcopy(seed)
    for slot in range(SMALL, EVENT, 32):
        if not p.byte(slot):
            p.put(slot, 1)
    rows = []
    _require(not seed.byte(SMALL), "Expected slot $1928 to be initially free")
    for n in range(1, 63):
        if n == 57:
            # A separate capacity control releases only the synthetic
            # occupant. Stop at the first cartridge access.
            slot = deepcopy(p)
            slot.put(SMALL, 0)
            _enemies(slot, t + n)
            _require(slot.pc == 0x84A46D and slot.x == SMALL and 0x82C82C in slot.trace,
                     "Expected a staged history request")
            free = (slot.word(0), slot.word(2), slot.word(4))

        with _inspect(p) as log, _trail_reads(p, log):
            _enemies(p, t + n)
        _require(p.pc == 0x80D274, f"Unexpected allocation on visit {n}")
        if n <= 57:
            changed = [a for a, _ in p.writes if 0x7FD24C <= a <= 0x7FD250]
            _require(changed == ([0x7FD24C] if n == 57 else []), f"Old record writes {changed} at {n}")
        rows.append(dict(n=n, spill=[a for a, _ in p.writes if 0x7FD600 <= a <= 0x7FD604],
                         cursor=p.word(HEAD + 52), distance=p.word(TAIL + 52),
                         timer=p.byte(TAIL + 54), head=p.word(HEAD + 1), tail=p.word(TAIL + 1),
                         hp=p.byte(HEAD + 39), tailHP=p.byte(TAIL + 39), advance=0x82C82C in p.trace,
                         first=0x82C7D5 in p.trace, retire=0x82C80F in p.trace,
                         read=log["trail"], written=[r for r in log["writes"] if r[0] in (0x82C822, 0x82C829)]))
    return rows, free


@contextmanager
def _trail_reads(p, log):
    old = p.byte
    log["trail"] = []

    def read(address):
        value = old(address)
        if p.trace and p.trace[-1] in (0x82C81E, 0x82C825):
            _require((p.m, p.ix, p.d) == (16, 16, TAIL), "History selected outside terminal actor")
            log["trail"].append((p.x, address, value))
        return value

    p.byte = read
    try:
        yield
    finally:
        p.byte = old


def _receiver(log):
    return next((owner for owner, pc, _, _ in log["shots"] if pc == 0x849E40), 0)


def edges(base, t, x0, y0, *, horizontal, low, high):
    """Group adjacent aimed points with the same receiving slot and weapon phase."""
    spans = []
    for value in range(low, high + 1):
        p, log = _impact(base, t, value if horizontal else x0, y0 if horizontal else value)
        result = _receiver(log), p.byte(W + 1)
        if not spans or result != spans[-1][2:]:
            spans.append((value, value, *result))
        else:
            spans[-1] = (spans[-1][0], value, *result)
    return spans


LINES = (
    (117, 6400, 734, False, [(690, 693, 0, 2), (694, 746, TAIL, 8), (747, 751, BODY, 4), (752, 777, HEAD, 8)]),
    (117, 6400, 734, True, [(6383, 6385, 0, 2), (6386, 6414, TAIL, 8), (6415, 6417, 0, 2)]),
    (435, 6400, 735, False, [(651, 701, 0, 2), (702, 734, BODY, 4), (735, 751, TAIL, 8), (752, 758, 0, 2)]),
    (435, 6400, 735, True, [(6381, 6383, 0, 2), (6384, 6416, TAIL, 8), (6417, 6419, 0, 2)]),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class TerminalSegment(unittest.TestCase):
    def test_two_admissions_buster_precedence_and_terminal_history(self):
        image = asm.load_game("X1")
        self.addCleanup(scene.water.cache_clear)
        for marker in (46, 52):
            snapshots, init = _seeds(image, marker)
            with self.subTest(marker=marker, step="setup"):
                self._tables(marker, init)
            with self.subTest(marker=marker, step="first tail submission"):
                p = snapshots[129 if marker == 46 else 435]
                slots = tuple(range(HEAD, TAIL + 1, 64))
                self.assertEqual({p.byte(slot + 18) for slot in slots}, {4})
                packed = oam.pack(p)
                oam.cross_check(p, packed)
                self.assertEqual(packed.consumed, slots)
                self.assertEqual({part.priority for part in packed.accepted}, {2})
            if marker == 46:
                with self.subTest(marker=46, step="horizontal entry"):
                    p = snapshots[129]
                    self.assertEqual((p.word(TAIL + 5), p.byte(TAIL + 14)), (6159, 129))
                    for x, slot in ((6148, BODY), (6149, TAIL)):
                        q, log = _impact(p, 129, x, 1184)
                        self.assertEqual((_receiver(log), q.word(BODY + 5), q.word(TAIL + 5)), (slot, 6134, 6158))
                continue
            with self.subTest(step="stored visibility"):
                q, log = _impact(snapshots[434], 434, 6400, 736)
                self.assertEqual((_receiver(log), q.byte(TAIL + 14), q.byte(W + 1)), (0, 129, 2))
                self.assertFalse(any(owner == TAIL for owner, *_ in log["boxes"]))
            for t, x, y, horizontal, expected in LINES:
                with self.subTest(t=t, axis="X" if horizontal else "Y"):
                    if "--complete" in sys.argv:
                        self.assertEqual(edges(snapshots[t], t, x, y, horizontal=horizontal,
                                               low=expected[0][0], high=expected[-1][1]), expected)
                    else:
                        for low, high, receiver, phase in expected:
                            for value in (low, high):
                                p, log = _impact(snapshots[t], t, value if horizontal else x, y if horizontal else value)
                                self.assertEqual((_receiver(log), p.byte(W + 1)), (receiver, phase), value)
            with self.subTest(step="split stores and response rows"):
                self._contacts(snapshots)
            with self.subTest(step="head first"):
                self._head_hit(snapshots[117])
            with self.subTest(step="tail first"):
                self._tail_hit(snapshots[435], init)

    def _tables(self, marker, init):
        index = 2 if marker == 46 else 0
        expected = []
        for i, (pc, value) in enumerate(zip((0x82BDCE, 0x82BDD3, 0x82BDD9, 0x82BDDF, 0x82BDE5), ROOM[marker])):
            address = 0x86CCA2 + 4 * i + index
            expected.extend([(pc, index, address, value & 255), (pc, index, address + 1, value >> 8)])
        self.assertEqual(init["data"], expected)
        self.assertEqual(init["writes"], [(0x82BDEE, HEAD + 32, 0xCC30, 16, HEAD, 8),
                                          (0x82C74A, TAIL + 40, 6, 8, TAIL, 8)])

    def _contacts(self, snapshots):
        for t, y, box in ((117, 734, 0xCD0D), (435, 735, 0xCD09)):
            p, log = _impact(snapshots[t], t, 6400, y)
            # The three X pointers participate in the same full enemy
            # pass at t117. The first comparison can miss in X at t435.
            for owner, ptr in ((HEAD, 0xCC30), (BODY, 0xCCC2), (TAIL, box)):
                if t == 435 and owner == HEAD:
                    continue
                record = [(owner, ptr, pc, 0x860000 + ptr + offset, BOXES[ptr][offset])
                          for pc, offsets in PC.items() for offset in offsets]
                self.assertEqual([item for item in log["boxes"] if item[0] == owner][:6], record)
            self.assertEqual(log["writes"][0], (0x8194BC, 0x860000 + W + 10, 0, 8, P, 16))
            self.assertEqual(log["writes"][-3:], [(0x82C3F4, BODY + 32, 0xC2, 8, BODY, 8),
                                                 (0x82C3F8, BODY + 33, 0xCC, 8, BODY, 8),
                                                 (0x82C79E, TAIL + 32, box, 16, TAIL, 8)])
            self.assertEqual(p.byte(TAIL + 15) & 15, box - 0xCD09)
            self.assertEqual(log["shots"], [(TAIL, 0x849E25, 0x86EF43, 0xDC), (TAIL, 0x849E25, 0x86EF44, 0),
                                            (TAIL, 0x849E40, 0x86F013, 1), (TAIL, 0x849E6E, 0x86F013, 1)])
            self.assertEqual((p.byte(HEAD + 39), p.byte(TAIL + 39), p.byte(HEAD + 60)), (0xC7,) * 3)
            self.assertIn(0x82C7BD, p.trace)
            _enemies(p, t + 1)
            self.assertIn(0x82C783, p.trace)
            self.assertEqual((p.byte(HEAD + 39), p.byte(TAIL + 39), p.byte(HEAD + 60)), (71, 71, 0))
        p, log = _impact(snapshots[435], 435, 6400, 734)
        self.assertEqual(log["shots"], [(BODY, 0x849E25, 0x86EF37, 0x82), (BODY, 0x849E25, 0x86EF38, 0),
                                        (BODY, 0x849E40, 0x86EFB9, 0x80)])
        self.assertEqual((p.byte(HEAD + 39), p.byte(TAIL + 39), p.byte(W + 1)), (72, 72, 4))
        self.assertNotIn(0x82C7A8, p.trace)

    def _head_hit(self, base):
        p, log = _impact(base, 117, 6400, 752)
        self.assertEqual(_receiver(log), HEAD)
        self.assertLess(p.trace.index(0x82BE67), p.trace.index(0x82C783))
        self.assertEqual((p.byte(HEAD + 39), p.byte(TAIL + 39), p.byte(HEAD + 60)), (0xC7, 71, 0))
        p, log = _impact(base, 117, 6400, 752, hp=1)
        self.assertEqual(_receiver(log), HEAD)
        self.assertEqual([p.byte(s + 1) for s in range(HEAD, TAIL + 1, 64)], [4] * 8)
        self.assertIn(0x82C775, p.trace)
        self.assertNotIn(0x82C78E, p.trace)

    def _tail_hit(self, base, init):
        p, log = _impact(base, 435, 6400, 735, hp=1)
        self.assertEqual(_receiver(log), TAIL)
        self.assertEqual((p.byte(HEAD + 39), p.byte(TAIL + 39), p.word(TAIL + 2)), (1, 128, 2))
        self.assertLess(p.trace.index(0x82C7CE), p.trace.index(0x82C7B0))
        self.assertNotIn(0x82C7CF, p.trace)
        self.assertFalse(any(0x7FD24C <= a <= 0x7FD250 for a, _ in p.writes))
        free = deepcopy(p)
        _enemies(free, 436)
        self.assertEqual((free.pc, free.x, free.word(0), free.word(2), free.word(4)),
                         (0x84A46D, SMALL, 6400, 734, 0x508))
        self.assertIn(0x82C7D5, free.trace)
        self.assertNotIn(0x82C7D9, free.trace)
        rows, end = _saturated(p, 435)
        self.assertEqual([r["n"] for r in rows if r["first"]], [1])
        self.assertEqual([r["n"] for r in rows if r["advance"]], list(range(5, 58, 4)))
        self.assertEqual([r["n"] for r in rows if r["retire"]], [61])
        self.assertEqual(rows[40]["spill"], [0x7FD600, 0x7FD601])
        self.assertEqual(rows[40]["cursor"], 2)
        for row in rows[:61]:
            n = row["n"]
            distance = (560 - 40 * ((n - 1) // 4)) & 0xFFFF
            self.assertEqual((row["distance"], row["timer"]), (distance, 4 - (n - 1) % 4))
            self.assertEqual((row["hp"], row["tailHP"]), (int(n < 61), 0))
            self.assertEqual(row["tail"], 0x202)
            if not row["advance"]:
                self.assertEqual((row["read"], row["written"]), ([], []))
                continue
            index = (row["cursor"] - distance) & 1023
            self.assertEqual([(i, a) for i, a, _ in row["read"]],
                             [(index, 0x7FD200 + index + k) for k in range(4)])
            x0, x1, y0, y1 = [v for _, _, v in row["read"]]
            self.assertEqual(row["written"], [(0x82C822, 0x860000, x0 + 256 * x1, 16, TAIL, 16),
                                              (0x82C829, 0x860002, y0 + 256 * y1, 16, TAIL, 16)])
        self.assertEqual((rows[60]["head"], rows[61]["tail"]), (4, 4))
        # The last request reads the next index, one byte into an older
        # sample. Check its last writer as well as both newly assembled words.
        self.assertEqual(init["old"][-1], (225, list(zip(range(0x7FD24C, 0x7FD251), (0, 25, 2, 3, 6)))))
        self.assertEqual((rows[56]["cursor"], rows[56]["distance"]), (77, 0))
        self.assertEqual(end, (537, 1539, 0x508))

    def test_upper_slope_does_not_drop_the_last_body_submission(self):
        image = asm.load_game("X1")
        self.addCleanup(scene.water.cache_clear)
        p = _first(image, 52)
        for tick in range(1, 502):
            _room_visit(p, tick, 52)
        for tick in range(502, 671):
            scene.entry.layers._camera(p, 6400, 536, 6400)
            p.put(P + 8, 608, 2)
            scene.sweep(p, tick)
        packed = oam.pack(p)
        oam.cross_check(p, packed)
        for slot, y in ((BODY, 708), (TAIL, 684)):
            self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (6593, y))
            self.assertIn(slot, packed.consumed)
            self.assertEqual({part.priority for part in packed.accepted if part.owner == slot}, {2})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Requires both other approved revisions")
    def test_other_numeric_rows_and_absence_of_identical_handler_blocks(self):
        x1 = asm.load_game("X1")
        for game, values, hits in (("X1", (128, 1), 1), ("X2", (128, 1), 0), ("X3", (3, 3), 0)):
            image = asm.load_game(game)
            starts = damage.layout(image, damage.PROFILES[game])
            self.assertEqual(tuple(asm.read(image, starts[r], 1)[0] for r in (0, 6)), values)
            for addr, size in ((0x82C7CF, 23), (0x82C814, 28)):
                self.assertEqual(image.count(asm.read(x1, addr, size)), hits)


if __name__ == "__main__":
    unittest.main(argv=[a for a in sys.argv if a != "--complete"])
