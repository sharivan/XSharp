"""Stage 01 Sea Attacker marker admissions, preparation effects, body movement and contacts."""
from copy import deepcopy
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
from native_probe import M, X
from test_x1_bee_capacity import Reads


P, A, B, S, E = 0x0BA8, 0x0E68, 0x0EA8, 0x1928, 0x1D08
STOP = actions.salvo.STOP
MARKERS = {
    13: (0x858610, 1775, 677, 1), 14: (0x858618, 1907, 664, 1),
    15: (0x858620, 2143, 704, 0), 16: (0x858628, 2272, 704, 1),
    17: (0x858630, 2384, 680, 1),
}
COLUMNS = ("visit", "phase", "subphase", "wait", "sphere", "right", "x", "y",
           "vx", "up", "playerX", "playerY", "contact")
TARGETS = {33: (1803, 168, 649, 147), 34: (1805, 32, 648, 146), 35: (1806, 152, 648, 146)}


def _check(ok, reason):
    if not ok:
        raise ValueError(reason)


def _select(p, h):
    p.d = h
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def _base(image):
    p = stage.foreground(image, 1)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    # Supply the object set 1 metadata at this boundary. The preceding
    # crossing at X=1494 and the transfer timing are outside the probe.
    sets = programs.catalogue("X1", image)
    objects, _ = programs.probe_set("X1", image, sets, 1, 1)
    for address, value in objects.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[1][2]
    for index, values in MARKERS.items():
        row = events[index]
        _check((row.address, row.x, row.y, row.parameter) == values and
               (row.kind, row.selector) == (2, 15), "Unexpected Sea Attacker marker")
    return p, events


def _claim(base, index, top=512):
    p, events = base
    p = deepcopy(p)
    x = (events[index].column - 8)*32
    _check(stage._right(p, events, x, top, x + 128) == [(index, E)], "Unexpected claim")
    p.put(0xBA6, 0x1234, 2)
    return p


def _begin(base):
    p = _claim(base, 14, 537)
    # The starting camera window and standing player are supplied. The
    # horizontal route below does not write subsequent positions or poses.
    for i, limit in enumerate((16, 6912, 287, 543)):
        p.put(0x1E56 + i*2, limit, 2)
    _select(p, P)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    _select(p, 0)
    p.run(0x80DDF1, stop=STOP)
    _check(p.pc == 0x80DE28 and p.s == 0x1FF, "Bad camera setup")
    p.put(0x1E89, 14)
    p.put(0x1E8D, 816, 2)
    p.put(0x1E90, 0, 2)
    actions._player(p, p.image, 1760, 656)
    _check((p.byte(0x0C32), p.byte(0x0C30), p.word(P + 32)) == (0, 0, 0xA552),
           "Expected ordinary player contact")
    return p


def _sample(p, t, contact):
    def signed(offset):
        return (p.word(B + offset) ^ 32768) - 32768

    def position(addr):
        return p.word(addr)*256 + p.byte(addr - 1)

    return [t, p.byte(B + 1), p.byte(B + 2), p.byte(B + 58), int(p.word(B + 32) == 0xCB29),
            int(bool(p.byte(B + 17) & 64)), position(B + 5), position(B + 8),
            signed(26), signed(28), position(P + 5), position(P + 8), contact]


def _right(p, age, last):
    def move(q):
        pc = actions._action(q, 0x100 if age <= last else 0)
        _check(pc not in STOP, "Unexpected action boundary")

    _select(p, 0)
    stage._clear_lists(p)
    p.put(0xB9C, age & 255)
    p.run(0x809A96, hooks={0x81812E: move}, stop=(0x809AA0, *STOP), limit=45000)
    _check((p.pc == 0x809AA0 and p.s == 0x1FF) or
           (p.pc == 0x849D07 and p.d == B), f"Unexpected actor boundary at {age}")


def route(image, last, *, base=None, save=False):
    """Right through the named visit, then neutral. Stop at the first damage entry."""
    p = _begin(_base(image) if base is None else base)
    rows, pending = [], None
    facts = dict(events={}, reads={}, stores=[], queue={})
    write = p._write

    def observe(address, value, bits):
        if (address & 65535) in (A + 32, B + 32):
            _check(bits == 16 and (address & 65535) == p.d + 32, "Wrong descriptor width or address")
            facts["stores"].append((age, p.d, p.trace[-1], value))
        write(address, value, bits)

    for age in range(1, 149):
        if age >= 55:
            p._write = observe
            try:
                with Reads(p, 0x86CB10, 0x86CB2D) as reads:
                    _right(p, age, last)
            finally:
                del p._write
            if age in (55, 56, 83, 84, 124) or p.pc == 0x849D07:
                facts["reads"][age] = reads
                facts["queue"][age] = (p.byte(0xE8), p.byte(0xEA), p.byte(B + 18),
                                       p.word(0x960), p.word(0x9E0))
            hit = p.pc == 0x849D07
            _check(p.trace.count(0x849B1F) == (0 if age == 55 else 2), "Unexpected comparator count")
            rows.append(_sample(p, age, int(hit) if age > 55 else -1))
            if hit:
                break
        else:
            _right(p, age, last)
            if age == 54:
                _check((p.word(A + 32), p.word(B + 32)) == (0, 0), "Unexpected existing descriptor")
                if save:
                    pending = deepcopy(p)
        if age in (16, 17, 18, 53, 54, 55, 56, 64, 84, 124):
            facts["events"][age] = (p.word(P + 5), p.word(0x1E4D), p.word(0x1E50),
                                    p.word(E), p.byte(E + 3), p.word(S), p.word(S + 8),
                                    p.word(A), p.word(B), p.word(A + 8), p.word(B + 8))
    _check(p.pc == 0x849D07 and p.trace[-1] == 0x849B25, "No contact with the second body")
    return rows, facts, pending


def _body(p, age):
    _select(p, B)
    p.put(0xB9C, age)
    stage._clear_lists(p)
    p.run(0x80D546, stop=STOP, limit=6000)
    _check((p.pc == 0x849D07 and p.trace[-1] == 0x849B25) or
           (p.pc not in STOP and p.s == 0x1FF), "Unexpected single actor exit")


def _ready(pending, right, sphere):
    # The pending bodies already contain the emitter pointer and band.
    # Use only the lower body. Move the target before initialization to
    # control the direction, then let the original phases reach the sample.
    p = deepcopy(pending)
    _check((p.word(B), p.word(B + 10), p.word(B + 12), p.byte(B + 51)) == (1, 0x11C, E, 0),
           "Expected the pending low body of marker 14")
    px = 2009 if right else 1805
    stage.layers._camera(p, px - 128, 537, px)
    p.put(P + 8, 648, 2)
    for age in range(55, 84 if sphere else 56):
        _body(p, age)
        _check(p.pc not in STOP and p.word(B + 32) == 0xCB24, "Wrong pre-transformation state")
    return p


def edge_samples(pending, right, sphere):
    """Eight synthetic contact directions, one pixel inside, equal, one outside."""
    p = _ready(pending, right, sphere)
    dx, dy = (0, 1) if sphere else (-2 if right else 2, -3)
    rx, ry = (14, 22) if sphere else (13, 33)
    rows = []
    for sx in (-1, 0, 1):
        for sy in (-1, 0, 1):
            if not (sx or sy):
                continue
            for delta in (-1, 0, 1):
                q = deepcopy(p)
                q.put(P + 5, p.word(B + 5) + dx + sx*(rx + delta), 2)
                q.put(P + 8, p.word(B + 8) + dy + sy*(ry + delta), 2)
                _body(q, 84 if sphere else 56)
                _check((0x82A27D in q.trace) == sphere and 0x849B1F in q.trace,
                       "Missing contact comparison")
                rows.append(_sample(q, len(rows) + 1, int(q.pc == 0x849D07)))
    return rows


def scenarios(image):
    base = _base(image)
    rows = {}
    for last in TARGETS:
        trial, _, pending = route(image, last, base=base, save=last == 34)
        rows[f"sea_route{last}"] = trial
        if pending is not None:
            for shape in ("tall", "sphere"):
                for side in ("left", "right"):
                    rows[f"sea_{shape}_{side}"] = edge_samples(pending, side == "right", shape == "sphere")
    return rows


def _sweep(p, age, home):
    # A stationary camera and supplied player. Enter range on visit 3
    # and leave it after the delay expires to prevent a second group.
    dx = -128 if age <= 2 or age > 39 else -127
    stage.layers._camera(p, home - 128, 512, home + dx)
    stage._clear_lists(p)
    p.put(0xB9C, age)
    p.put(0x1F19, 1)
    _select(p, 0)
    p.run(0x80D25A, stop=(0x80D2AD, *STOP), limit=30000)
    _check(p.pc == 0x80D2AD and p.s == 0x1FF, "Unexpected actor sweep ending")


def _marker(base, index):
    p = _claim(base, index)
    actions._player(p, p.image, MARKERS[index][1] - 128, 544)
    return p


def _effect_end(initial, top):
    # Follow only the rising $17 on an independent copy. The effect has
    # already moved 60 pixels and is on screen at all selected top values.
    p = deepcopy(initial)
    p.put(0x1E50, top, 2)
    start = p.word(0xB92) + (p.byte(0xB94) << 16)
    history = []
    for age in range(65, 300):
        stage._clear_lists(p)
        p.put(0xB9C, age & 255)
        _select(p, S)
        with Reads(p, start, start + 1024) as reads:
            p.run(0x82EE62, stop=STOP, limit=3000)
        _check(p.pc not in STOP and p.s == 0x1FF, "Unexpected effect boundary")
        lookup = [a for pc, a in reads if pc == 0x82EF04]
        _check(len(lookup) == 2 and lookup[1] == lookup[0] + 1, "Expected the actual material word")
        history.append((age, p.word(S + 8), p.byte(lookup[0]), 0x82EECC in p.trace, p.byte(S)))
        if not p.byte(S):
            return history
    raise ValueError("Effect did not release")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SeaAttackerReaders(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_marker14_player_contact_after_both_native_stores(self):
        rows, facts, _ = route(self.image, 34)
        samples = facts["events"]
        self.assertEqual(samples[16][:5], (1778, 1650, 537, 0x201, 1))
        self.assertEqual(samples[17][:7], (1780, 1652, 537, 0x401, 36, 1, 664))
        self.assertEqual(samples[18][3:7], (0x401, 35, 0x401, 664))
        self.assertEqual(samples[53][3:], (0x601, 0, 0x401, 629, 0, 0, 0, 0))
        self.assertEqual(samples[54][3:], (0x201, 60, 0x401, 628, 1, 1, 664, 664))
        self.assertEqual(samples[55][7:], (0x201, 0x201, 664, 664))
        self.assertEqual(samples[64][7:], (0x401, 0x401, 576, 632))
        self.assertEqual(facts["stores"], [
            (55, A, 0x82A1F7, 0xCB24), (55, B, 0x82A1F7, 0xCB24),
            (84, A, 0x82A27D, 0xCB29), (84, B, 0x82A27D, 0xCB29)])
        for age, low in ((56, 0x86CB24), (83, 0x86CB24), (84, 0x86CB29), (146, 0x86CB29)):
            want = [(0x849C4E, low + 2), (0x849C59, low + 3), (0x849C80, low), (0x849C80, low + 1)]
            if age == 146:
                want.extend(((0x849CCE, low + 1), (0x849CCE, low + 2)))
            self.assertEqual([r for r in facts["reads"][age] if r[0] >= 0x840000], want*2)
        self.assertEqual(facts["queue"][55][:4], (3, 0, 0, A))
        self.assertEqual(facts["queue"][56], (1, 2, 4, S, A))
        self.assertEqual(facts["queue"][84], (1, 2, 4, S, A))
        self.assertEqual(facts["queue"][124][:4], (3, 0, 0, A))
        self.assertEqual([r[0] for r in rows if r[-1] == 1], [146])
        self.assertEqual(rows[-1], [146, 4, 2, 0, 1, 0, 1819*256, 632*256, -1024, 0,
                                    1805*256 + 32, 648*256, 1])
        self.assertEqual(rows[-2][6], 1823*256)

    def test_five_real_markers_cover_both_band_groups_and_preparation(self):
        base = _base(self.image)
        for index, (_, x, y, parameter) in MARKERS.items():
            p = _marker(base, index)
            rates = (11, 4) if parameter else (14, 6, 2)
            slots = tuple(A + i*64 for i in range(len(rates)))
            offsets = list(reversed(range(0, 2*len(rates), 2)))
            reads = []
            for age in range(1, 144):
                with Reads(p, 0x86CB10, 0x86CB24) as r:
                    _sweep(p, age, x)
                if r:
                    reads.append((age, r))
                if age == 2:
                    self.assertEqual((p.byte(E + 1), p.byte(E + 3), p.byte(S)), (2, 1, 0))
                if age == 3:
                    self.assertEqual((p.byte(E + 1), p.byte(E + 3), p.byte(E + 15)), (4, 36, 3))
                    self.assertEqual((p.word(S), p.word(S + 10), p.word(S + 5), p.word(S + 8)),
                                     (1, 0x117, x, y))
                if age in (4, 39, 40):
                    self.assertEqual((p.word(S), p.word(S + 8), p.word(S + 28)),
                                     (0x401, y - (age-4), 256))
                if age == 39:
                    self.assertEqual((p.byte(E + 1), p.byte(E + 3), p.byte(A)), (6, 0, 0))
                if age == 40:
                    self.assertEqual((p.byte(E + 1), p.byte(E + 3)), (2, 60))
                    self.assertNotIn(0x82A189, p.trace)
                    for slot, offset in zip(slots, offsets):
                        self.assertEqual((p.word(slot), p.word(slot + 10), p.word(slot + 12),
                                          p.byte(slot + 51)), (1, parameter*256 + 28, E, offset))
                if 41 <= age <= 50:
                    for slot, rate in zip(slots, rates):
                        self.assertEqual((p.word(slot + 5), p.word(slot + 8), p.word(slot + 28)),
                                         (x, y - max(0, age-42)*rate, rate*256))
                        if age >= 42:
                            self.assertEqual(p.word(slot + 56), y - 8*rate)
                if age in (50, 70, 110):
                    expected = {50: (0, 60, 0xCB24), 70: (4, 40, 0xCB29), 110: (2, 0, 0xCB29)}
                    self.assertEqual((p.byte(A + 2), p.byte(A + 58), p.word(A + 32)), expected[age])
                if age in (142, 143):
                    self.assertEqual((p.word(A + 5), p.word(A + 8), p.word(A + 26)),
                                     (x - 128, y - 8*rates[0] + (age-142)*6, 0xFC00 if age == 142 else 0))
            speed = (0x82A315, 0x86CB20) if parameter else (0x82A31C, 0x86CB1A)
            displacement = (0x82A21C, 0x86CB16) if parameter else (0x82A223, 0x86CB10)

            def table(pc, start):
                return [(pc, start + offset + i) for offset in offsets for i in (0, 1)]

            self.assertEqual(reads, [(41, table(*speed)), (42, table(*displacement)), (110, table(*speed))])

    def test_rising_effect_releases_on_surface_or_visibility_first(self):
        p = _marker(_base(self.image), 15)
        for age in range(1, 65):
            _sweep(p, age, 2143)
        self.assertEqual((p.word(S + 10), p.word(S + 8)), (0x117, 644))
        for top, last in ((449, 275), (450, 275), (451, 274), (512, 213)):
            history = _effect_end(p, top)
            self.assertEqual(history, [
                (t, 708-t, 13 if t <= 258 else 14 if t <= 274 else 0, t < 275, int(t < last))
                for t in range(65, last + 1)])

    def test_group_capacity_rearm_and_visible_full_queue(self):
        base = _base(self.image)
        p = _marker(base, 15)
        for age in range(1, 40):
            _sweep(p, age, 2143)
        for seats in range(4):
            # Never dispatch the synthetic headers. Only the real emitter runs.
            q = deepcopy(p)
            for slot in range(A + seats*64, 0x1228, 64):
                q.put(slot, 1)
            _select(q, E)
            q.run(0x82FB6D, stop=STOP, limit=4000)
            self.assertNotIn(q.pc, STOP)
            self.assertEqual((q.byte(E + 1), q.byte(E + 2), q.byte(E + 3)), (2, 6, 60))
            self.assertEqual(q.trace.count(0x828321), min(3, seats + 1))
            self.assertEqual([(q.byte(s + 10), q.byte(s + 51), q.word(s + 12))
                              for s in range(A, A + seats*64, 64)], [(28, i, E) for i in (4, 2, 0)[:seats]])
        p = _marker(base, 14)
        for age in range(1, 41):
            _sweep(p, age, 1907)
        p = _ready(p, False, False)
        for count in (31, 32):
            q = deepcopy(p)
            _select(q, B)
            stage._clear_lists(q)
            q.put(0xEA, count)
            q.put(0xA1E, 0xABCD, 2)
            q.run(0x80D546, stop=STOP, limit=3500)
            self.assertEqual((q.byte(B + 14), q.byte(B + 18), q.byte(0xEA)), (0x81, 4, 32))
            self.assertEqual(q.word(0xA1E), B if count == 31 else 0xABCD)
            self.assertEqual(0x828141 in q.trace, count == 31)

    def test_admission_equality_rolls_and_neighbor_attribute(self):
        base = _base(self.image)
        p = _marker(base, 13)
        events = base[1]
        stage._right(p, events, 1632, 512, 1760)
        self.assertEqual((p.word(E + 5), p.word(E + 16 + 5)), (1775, 1907))
        _select(p, 0)
        p.run(0x80D3B1, stop=STOP, limit=3000)
        self.assertEqual((p.byte(E + 1), p.byte(E + 17), p.byte(E + 15)), (2, 2, 1))
        for dx in (-128, 128, -127, 127):
            for seed in (12, 13):
                q = deepcopy(p)
                _select(q, E)
                q.put(P + 5, 1775 + dx, 2)
                q.put(0xBA6, seed, 2)
                with Reads(q, 0x86E47B, 0x86E480) as reads:
                    q.run(0x82FB6D, stop=STOP, limit=3000)
                self.assertEqual(reads, [(0x82FC4F, byte) for byte in (0x86E47B, 0x86E47C)]*2)
                if abs(dx) == 128:
                    self.assertEqual((q.byte(E + 1), q.byte(E + 3), q.byte(S)), (2, 1, 0))
                    self.assertEqual(q.word(0xBA6), seed)
                else:
                    self.assertEqual((q.byte(E + 1), q.byte(E + 3), q.byte(E + 15)),
                                     (4, 36, 3 if seed == 12 else 1))
                    self.assertEqual((q.word(S + 10), q.byte(S + 17)), (0x117, 0))
        for occupied in (False, True):
            q = deepcopy(p)
            # Inject bit 6 only for this isolated call. No real event is
            # assumed to enter phase $42 or to dispatch with that value.
            q.put(E + 17, 0x42)
            if occupied:
                for slot in range(S, 0x1D08, 32):
                    q.put(slot, 1)
            _select(q, E)
            q.run(0x82FB6D, stop=STOP, limit=3000)
            self.assertEqual((q.byte(E + 1), q.byte(E + 3)), (4, 36))
            self.assertEqual(q.byte(S + 17), 0 if occupied else 64)
            self.assertEqual(0x82FC93 in q.trace, not occupied)


if __name__ == "__main__":
    unittest.main()
