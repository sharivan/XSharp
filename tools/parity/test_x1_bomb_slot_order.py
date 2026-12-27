"""X1 simultaneous Bomb Been marker admissions, cleanup and request ordering."""
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as checkpoints
import test_x1_bank81_successors as movement
import test_x1_carrier_readers as salvo
from native_probe import M


P = salvo.PLAYER
A, B, C = salvo.BODY, salvo.BODY + 64, salvo.BODY + 128
CASES = ((57, 68, "legs"), (57, 69, "legs"), (57, 70, "legs"), (57, 69, "stock"),
         (64, 45, "target"), (64, 46, "target"), (64, 47, "target"))
MARKERS = {57: (0x8584A0, 4192, 286), 60: (0x8584B7, 4288, 304),
           64: (0x8584D6, 4528, 272), 67: (0x8584ED, 4589, 304)}
COLUMNS = ("age", "marker", "ordinal", "address", "phase", "x", "y", "vx", "vy",
           "targetX", "targetY", "cameraX")


def _check(condition, message):
    if not condition:
        raise ValueError(message)


def roles(first):
    if first == 57:
        return ((57, -1), (60, -1), (57, 0), (57, 1), (60, 0), (57, 2))
    return ((64, -1), (67, -1), (60, -1), (64, 0), (64, 1), (67, 0), (60, 0))


def material(first, x, y):
    """Collision classes used in the managed controller fixture."""
    if first == 57:
        solid = ((x == 3984 and 368 <= y <= 400)
                 or (x in (4064, 4080) and 368 <= y <= 496)
                 or (x >= 4096 and 368 <= y <= 400))
        if not solid:
            return 0
        return (0x35 if x >= 4096 else 0x34) if y == 368 else 0x3B
    if x in (4384, 4400, 4480) or y < 336 or y > (368 if x < 4448 else 496):
        return 0
    return (0x35 if x == 4352 else 0x34) if y == 336 and x != 4432 else 0x3B


def _window(image, first):
    layer = salvo._layer(image, 0)
    low, high = (3984, 4192) if first == 57 else (4352, 4496)
    for x in range(low, high, 16):
        for y in range(256, 576, 16):
            scene = layer.layout.grid[y // 256 * layer.layout.width + x // 256]
            cell = layer.map_words(scene)[y // 16 % 16 * 16 + x // 16 % 16]
            _check(layer.materials[cell] == material(first, x, y), f"Changed collision cell at {x},{y}")


def _begin(image, first):
    _window(image, first)
    events = salvo.placements.decode_directory(image, salvo.placements.DIRECTORIES["X1"])[0][2]
    for i, expected in MARKERS.items():
        e = events[i]
        _check((e.address, e.x, e.y) == expected and (e.kind, e.selector, e.parameter) == (3, 25, 0),
               "Changed highway marker")
    p = salvo._carrier(image, 0, first)
    points, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    cp = next(row for row in points if row["stage"] == 0 and row["index"] == 1)
    _check(cp["address"] == 0x86A80F and cp["limits"] == [0, 6912, 256, 256], "Changed CP1 limits")
    for i, limit in enumerate(cp["limits"]):
        p.put(0x1E56 + i*2, limit, 2)
    # Use the native four focus stores and scroll phase 0. This initializes
    # the follow controller at the selected column without scrolling from CP1.
    salvo._slot(p, P)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    salvo._slot(p, 0)
    p.run(0x80DDF1, stop=salvo.STOP)
    _check((p.pc, p.byte(0x1E49), p.word(0x1E74), p.word(0x1E76), p.s) ==
           (0x80DE28, 2, 128, 128, 0x1FF), "Unexpected camera setup")
    return p, events


def _player(p, image, x, y, *, action=0, fraction=0, legs=False):
    # Reuse the established player record, leaving the loaded stage and its
    # WRAM material pointer intact. The ground bit is an initial condition.
    model = movement.player_probe(image, action)
    for offset in (1, 2, 3, 0x6F, 0x50, 0x27, 0x1E, 0x2F):
        p.put(P + offset, model.byte(P + offset))
    for offset in (0x20, 0x31, 0x5C, 0x5F):
        p.put(P + offset, model.word(P + offset), 2)
    for offset, value in ((5, x), (8, y), (26, 376)):
        p.put(P + offset, value, 2)
    for offset, value in ((4, fraction), (0x11, 0x62), (0x2B, 4)):
        p.put(P + offset, value)
    p.put(0x1F99, 8 if legs else 0)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)


def _action(p, raw):
    """Step the named subroutines on the same WRAM without taking over the
    scheduler's call stack. No device results or wrapper return are assumed.
    """
    q = copy(p)
    q.__dict__.pop("_write", None)
    q.trace, q.writes, q.executed, q.branch_results = [], [], {}, {}
    salvo._slot(q, 0)
    q.put(0xA7, raw, 2)
    q.run(0x80E559, stop=salvo.STOP)
    q.d = P
    q.run(0x81813C, stop=(0x818142,))
    q.run(0x818258, stop=salvo.STOP, limit=5000)
    terminal = q.pc
    if terminal in salvo.STOP:
        return terminal
    q.run(0x81818F, stop=(0x818197,))
    _check(q.s == p.s and q.word(P + 0x36) == raw, "Unexpected action stack or held buttons")
    # No incoming secondary-contact source in this restricted action model.
    q.put(P + 0x2C, 0)
    return terminal


def _buttons(t, claim):
    if t <= claim:
        return 0 if t == 1 and claim == 70 else 0x100
    if t == claim + 1:
        return 0x200
    return 0x280 if t <= claim + 27 else 0


def _target(t, claim):
    """Synthetic movement input for the open road under marker 64."""
    forward = max(0, min(t - claim + 44, 44))
    backward = max(0, t - claim - 2)
    return 4384 + max(0, forward*376//256 - backward*376//256)


def slot_order_trace(image, first, claim, mode):
    """Replay the stationary foreground with its ordinary camera and actor calls.

    Return controller rows and an event timeline. Each row is keyed to the
    body which actually executed the projectile reservation.
    """
    _check((first, claim, mode) in CASES, "Unknown scene")
    p, events = _begin(image, first)
    road = first == 57
    if road:
        _player(p, image, 4064, 352, fraction=240 if claim == 68 else 0, legs=mode == "legs")
    else:
        p.put(P + 8, 272, 2)
    markers = {A: first, B: 60 if road else 67}
    if not road:
        markers[C] = 60
    owners, shots = {}, {}
    rows = []
    record = dict(claims=[], writes=[], player=[], callbacks=[])
    write = p._write

    def track(address, value, bits):
        pc = p.trace[-1]
        slot = address & 0xFFFF
        if pc in (0x82A043, 0x8283A5) and 0x1428 <= slot < 0x1628:
            if pc == 0x82A043:
                _check(bits == 8 and value == 1 and slot not in owners and slot == p.x,
                       "Carrier reserved an occupied projectile")
                key = (markers[p.d], p.byte(p.d + 2))
                _check(key in roles(first) and key not in shots, "Duplicate projectile birth")
                owners[slot] = key
                shots[key] = slot
            else:
                _check(bits == 16 and value == 0 and slot == p.d, "Malformed projectile release")
                key = owners.pop(slot)
                del shots[key]
            record["writes"].append((age, pc, *key, slot, p.byte(slot + 4), p.byte(slot + 7)))
        write(address, value, bits)

    def move(cpu):
        terminal = _action(cpu, _buttons(age, claim))
        _check(terminal not in salvo.STOP, "Player action reached a device boundary")

    def supply(cpu):
        cpu.put(P + 5, _target(age, claim), 2)
        cpu.put(P + 8, 272, 2)

    hooks = {0x81812E: move if road else supply, 0x80DEF1: lambda cpu: None}
    if not road:
        hooks[0x819D5D] = lambda cpu: None
    p._write = track
    for age in range(207 if road else 182):
        if age:
            salvo._slot(p, 0)
            salvo.stage_entry._clear_lists(p)
            p.put(0xB9C, (p.byte(0xB9C) + 1) & 255)
            # Advance RNG, the original object controller, follow and
            # right/left exposure scanner. The new claims run next visit.
            p.run(0x809A96, hooks=hooks, stop=(0x809AA0, *salvo.STOP), limit=28000)
            _check(p.pc == 0x809AA0 and p.s == 0x1FF, f"Unexpected stop at {p.pc:06X}")
            order = (0x80D257, 0x80D271, 0x80D28A, 0x809A9D)
            cuts = [p.trace.index(pc) for pc in order]
            _check(cuts == sorted(cuts), "Changed scheduler order")
            if 0x80DCF1 in p.trace:
                for marker, address in salvo.stage_entry.preload.claims(p, events):
                    record["claims"].append((age, marker, address))
        px, py, left = p.word(P + 5), p.word(P + 8), p.word(0x1E4D)
        _check(px == left + 128 and p.word(0x1E50) == 256, "Changed camera focus or bounds")
        record["player"].append((*movement.position(p), p.word(P + 2), p.byte(P + 43)))
        active = {slot for slot in range(0x1428, 0x1628, 64) if p.byte(slot)}
        _check(active == set(owners), "Untracked projectile or missed cleanup")
        current = dict(shots)
        for address, marker in markers.items():
            if p.byte(address) and p.byte(address + 1):
                _check(p.byte(address + 10) == 25, "Unexpected selected enemy")
                current[marker, -1] = address
        for marker, ordinal in roles(first):
            key = marker, ordinal
            address = current.get(key)
            if address and ordinal >= 0:
                _check(p.byte(address + 10) == 11 and (p.byte(address + 11) & 127) == ordinal,
                       "Wrong projectile variant")
            if address and ordinal < 0 and (age == 0 or rows[-len(roles(first))][4] == -1):
                record["callbacks"].append((age, marker, address))
            sample = salvo._row(p, age, ordinal, address)
            rows.append([age, marker, ordinal, *sample[2:8], px, py, left])
    return rows, record


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class BombSlotOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_admission_through_player_actions_and_the_same_visit_slot_reuse(self):
        rows, record = slot_order_trace(self.image, 57, 69, "legs")
        self.assertEqual(record["claims"], [(26, 59, 0x1628), (69, 60, 0x0EA8),
                                           (79, 56, 0x1658), (89, 54, 0x0EE8)])
        self.assertEqual(record["callbacks"], [(0, 57, A), (70, 60, B)])
        player = record["player"]
        self.assertEqual(player[68:72], [(1064720, 89856, 0x0204, 4), (1065096, 89856, 0x0204, 4),
                                         (1064720, 89856, 0x0204, 4), (1063835, 89856, 0x0214, 4)])
        self.assertEqual(player[114], (1041710, 89856, 0x0200, 4))
        self.assertTrue(all(b[1] == 351*256 and b[3] == 4 for b in player[1:]))
        self.assertEqual(record["writes"], [
            (115, 0x82A043, 57, 0, 0x1428, 0, 0),
            (139, 0x82A043, 57, 1, 0x1468, 0, 0),
            (185, 0x8283A5, 57, 1, 0x1468, 128, 192),
            (185, 0x82A043, 60, 0, 0x1468, 128, 192),
            (187, 0x82A043, 57, 2, 0x14A8, 0, 0)])
        self.assertEqual(rows[185*6+4][3:9], [0x1468, 0, 4175*256+128, 314*256+192, -384, 2880])
        self.assertEqual(rows[205*6+4][3:9], [0x1468, 4, 4166*256, 361*256+64, -128, 1216])

    def test_identical_buttons_with_initial_equipment_leave_both_earlier_bombs_planted(self):
        rows, record = slot_order_trace(self.image, 57, 69, "stock")
        self.assertEqual(record["callbacks"], [(0, 57, A), (70, 60, B)])
        self.assertEqual(record["player"][114], (1054944, 89856, 0x0200, 4))
        self.assertEqual(record["writes"][2:], [(185, 0x82A043, 60, 0, 0x14A8, 0, 0),
                                                (187, 0x82A043, 57, 2, 0x14E8, 0, 0)])
        self.assertEqual([r[3:6] for r in rows[185*6+2:185*6+4]],
                         [[0x1428, 4, 4090*256], [0x1468, 4, 4112*256]])

    def test_target_only_reversal_claims_a_third_marker_in_the_left_band(self):
        rows, record = slot_order_trace(self.image, 64, 46, "target")
        self.assertEqual(record["claims"], [(24, 66, 0x1658), (46, 67, B), (49, 60, C)])
        self.assertEqual(record["callbacks"], [(0, 64, A), (47, 67, B), (50, 60, C)])
        self.assertEqual(record["writes"][2:], [(162, 0x8283A5, 64, 0, 0x1428, 0, 64),
                                                (162, 0x82A043, 67, 0, 0x1428, 0, 64),
                                                (165, 0x82A043, 60, 0, 0x14A8, 0, 0)])
        self.assertEqual(rows[161*7+3][3:9], [0x1428, 2, 4392*256+128, 540*256+192, -128, 2880])
        self.assertEqual(rows[162*7+5][3:9], [0x1428, 0, 4476*256, 314*256+64, -128, 2944])
        self.assertEqual(rows[173*7+5][3:9], [0x1428, 4, 4471*256, 329*256, -128, 640])

    def test_walk_and_jump_controls_end_at_the_unmodelled_fall_boundary(self):
        # These controls do not supply a trajectory after leaving the road.
        # They bound what can be claimed for the independent target trial.
        for raw, stop, x in ((0x0100, 7, 4391*256+88), (0x8100, 23, 4416*256+80)):
            p, _ = _begin(self.image, 64)
            _player(p, self.image, 4384, 321, action=4)
            for age in range(1, stop + 1):
                p.put(P + 34, p.word(P + 5), 2)
                p.put(P + 36, p.word(P + 8), 2)
                endpoint = _action(p, raw)
                if endpoint in salvo.STOP:
                    break
                salvo._slot(p, 0)
                p.run(0x819D5D, stop=salvo.STOP, limit=3000)
                if raw == 0x100 and age == 5:
                    self.assertEqual(p.byte(P + 43), 0)
            self.assertEqual((age, endpoint, movement.position(p)[0]), (stop, 0x818526, x))


if __name__ == "__main__":
    unittest.main()
