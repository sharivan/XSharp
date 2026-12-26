"""US X1 small effects, from producer and pool pressure to indexed operands and release.

Seed a live owner at the indicated action, with short A and indices, binary arithmetic
and DBR $86. Copies retain unassigned bytes. The probes run the ordinary or restricted
small-slot pass, with camera fixed and the display queues emptied between visits.
They do not draw the poses or infer action frequencies from the fixtures.
"""
from collections import defaultdict
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, Z

PLAYER, BODY, BALL, SHIELD = 0x0BA8, 0x0E68, 0x1428, 0x1628
FIRST = 0x1928
SLOTS = tuple(range(FIRST, 0x1D08, 0x20))
ALLOCATOR, ORDINARY, RESTRICTED = 0x8282D3, 0x80D35B, 0x80D380
ROAD = {
    # Phase -> producer selector table, reader and ordinals in allocation order.
    2: (0x86C8F5, 0x81DB73, (9, 8, 7, 6, 1, 0)),
    4: (0x86C8FB, 0x81DBA5, (13, 12, 11, 10, 3, 2)),
    6: (0x86C901, 0x81DBD7, (15, 14, 13, 16, 11, 10, 17, 8, 7, 18, 5, 4)),
}


class EffectProbe(Probe):
    def __init__(self, image, owner, *, free=31, face=0x40, seed=13, x=128, y=100, fx=0, fy=0):
        super().__init__(image, d=owner, db=0x86)
        self.reads = defaultdict(list)
        self.put(owner, 1)
        self.put(owner + 5, x, 2)
        self.put(owner + 8, y, 2)
        self.put(owner + 0x11, face)
        self.put(owner + 0x18, 0x77)
        self.put(0x7F8300, 5)
        self.put(0x0BA6, seed, 2)
        for i, slot in enumerate(SLOTS):
            # A nonzero second byte blocks allocation, even with an inactive status.
            # This synthetic sentinel keeps nonparticipants out of the effect pass.
            if i >= free:
                self.put(slot + 1, 1)
            if fx:
                self.put(slot + 4, fx)
            if fy:
                self.put(slot + 7, fy)

    def byte(self, addr):
        if self.trace and (0x86C8F5 <= addr < 0x86C90D or 0x86DBBC <= addr < 0x86DD21
                           or 0x86EE37 <= addr < 0x86EEB7):
            self.reads[self.trace[-1]].append(addr)
        return super().byte(addr)

    def visit(self, clock=0, *, restricted=False, phase=None):
        self.put(0x0B9B, clock & 0xFF)
        self.put(0x0B9C, (clock if phase is None else phase) & 0xFF)
        for address in range(0xE7, 0xED):
            self.put(address, 0)
        self.run(RESTRICTED if restricted else ORDINARY, limit=20000)

    def ordinals(self):
        return tuple(self.byte(s + 11) for s in SLOTS if self.byte(s))

    def queued(self):
        return tuple(self.word(0x920 + q * 0x40 + i * 2)
                     for q in range(6) for i in range(self.byte(0xE7 + q)))


def signed(word):
    return (word ^ 0x8000) - 0x8000


def motion(p, s):
    """Two absolute subpixel positions, rightward and upward velocities."""
    return (signed(p.word(s + 5)) * 256 + p.byte(s + 4), signed(p.word(s + 8)) * 256 + p.byte(s + 7),
            signed(p.word(s + 0x1A)), signed(p.word(s + 0x1C)))


def step(state, gravity):
    x, y, vx, vy = state
    vy = signed((vy - gravity) & 0xFFFF)
    return x + vx, y - vy, vx, vy


def word_addresses(base, index):
    return [base + index, base + index + 1]


def shield(image, **kwargs):
    p = EffectProbe(image, SHIELD, **kwargs)
    p.put(SHIELD + 0x29, BODY, 2)
    p.put(BODY + 0x34, SHIELD, 2)
    p.run(0x81E2E0, limit=2000)
    return p


def chain(image, **kwargs):
    p = EffectProbe(image, BALL, **kwargs)
    p.run(0x81A96F, limit=3000)
    return p


def road(image, phase, **kwargs):
    p = EffectProbe(image, BODY, **kwargs)
    p.put(BODY + 1, phase)
    # Stop before the follow-up calls for the first two groups.
    p.run(0x81DB56, stop=(0x81DB90, 0x81DBC2), limit=5000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class EffectTables(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_shield_failure_keeps_the_prefix_but_detachment_is_unconditional(self):
        for free in range(4):
            p = shield(self.image, free=free)
            self.assertEqual(p.ordinals(), (2, 1, 0)[:free])
            self.assertEqual(p.trace.count(ALLOCATOR), min(3, free + 1))
            self.assertEqual((p.word(BODY + 0x34), p.byte(BODY + 0x37), p.word(SHIELD)), (0, 1, 0))
            for s in SLOTS[:free]:
                self.assertEqual((p.byte(s + 10), p.byte(s + 0x11), p.byte(s + 0x18)), (4, 0x45, 0x77))

    def test_shield_throw_facing_and_pre_move_cull_arm_a_distinct_release(self):
        for face in [0, 0x40]:
            p = shield(self.image, face=face, fx=0xAB, fy=0x8E)
            p.visit()
            self.assertEqual(p.queued(), SLOTS[:3])
            for s, i in zip(SLOTS, [2, 1, 0]):
                vx, vy = [(0x380, 0x397), (0x350, 0x2F5), (0x300, 0x221)][i]
                self.assertEqual(motion(p, s), (128 * 256 + 0xAB, 100 * 256 + 0x8E, -vx if face else vx, vy))
            for pc, base in [(0x81EF23, 0x86DBBC), (0x81EF30, 0x86DBBE)]:
                self.assertEqual(p.reads[pc], sum((word_addresses(base, 4 * i) for i in [2, 1, 0]), []))
            before = motion(p, FIRST)
            p.put(0x1E4D, 512, 2)
            p.visit(0)
            self.assertEqual(motion(p, FIRST), step(before, 0x28))
            self.assertEqual((p.queued(), p.byte(FIRST + 1)), ((), 2))
            p.visit(1)
            self.assertEqual(motion(p, FIRST), step(step(before, 0x28), 0x28))
            self.assertEqual(p.word(FIRST), 0x0401)
            p.visit(2)
            self.assertEqual(p.word(FIRST), 0)
            self.assertNotIn(0x828174, p.trace)

    def test_chain_reservation_rolls_back_only_status_and_detaches_all_five_links(self):
        for free in range(5):
            p = chain(self.image, free=free)
            self.assertEqual((bool(p.p & Z), p.ordinals(), p.trace.count(ALLOCATOR)), (True, (), free + 1))
            # Successful earlier requests retain coordinates and a stale backlink.
            for i, s in enumerate(SLOTS[:free]):
                self.assertEqual((p.word(s), p.byte(s + 10), p.word(s + 12)), (0, 5, BALL))
                self.assertEqual(p.word(BALL + 0x31 - 2 * i), s)
        for face in [0, 0x40]:
            p = chain(self.image, face=face, free=5)
            self.assertFalse(p.p & Z)
            p.visit()
            self.assertEqual(p.queued(), SLOTS[:5])
            self.assertNotIn(0x81EFBA, p.trace)
            p.d = BALL
            p.run(0x81A8F6)
            self.assertEqual(p.ordinals(), (8, 6, 4, 2, 0))
            p.visit()
            speeds = [0x340, 0x3A0, 0x270, 0x280, 0x380, 0x3E0]
            for s, i in zip(SLOTS, range(4, -1, -1)):
                x = 124 if face else 132
                self.assertEqual(motion(p, s), (256 * x, 25600, speeds[i] if face else -speeds[i], speeds[i + 1]))
            for pc, base in [(0x81EFBA, 0x86DBC8), (0x81EFC7, 0x86DBCA)]:
                self.assertEqual(p.reads[pc], sum((word_addresses(base, i) for i in range(8, -1, -2)), []))
            before = motion(p, FIRST)
            p.put(0x1E4D, 512, 2)
            p.visit(0)
            self.assertEqual(motion(p, FIRST), step(before, 0x40))
            p.visit(1)
            self.assertEqual((motion(p, FIRST), p.word(FIRST)), (step(before, 0x40), 0))

    def test_road_group_lists_claim_exactly_nineteen_nine_byte_records(self):
        touched = set()
        for phase, (base, reader, order) in ROAD.items():
            for free in [0, 1, len(order) - 1, len(order)]:
                p = road(self.image, phase, free=free)
                self.assertEqual(p.trace.count(ALLOCATOR), min(free + 1, len(order)))
                self.assertEqual(p.ordinals(), order[:free])
                self.assertEqual(p.reads[reader], [base + len(order) - 1 - i for i in range(free)])
            for face in [0, 0x40]:
                p = road(self.image, phase, face=face, fx=247, fy=222)
                # These reads resolve the indirect owner pointer at the time the child runs.
                p.put(BODY + 5, 137, 2)
                p.put(BODY + 8, 93, 2)
                p.visit()
                self.assertEqual(p.queued(), ())
                self.assertNotIn(0x8281E8, p.trace)
                self.assertEqual(p.reads[0x81F3CC], [0x86DC76 + i * 9 for i in order])
                readers = ([0x81F37C, 0x81F389, 0x81F392, 0x81F39B] if face
                           else [0x81F3A2, 0x81F3AB, 0x81F3B4, 0x81F3B9])
                for j, pc in enumerate(readers):
                    self.assertEqual(p.reads[pc], sum((word_addresses(0x86DC77 + i * 9, 2 * j) for i in order), []))
                for pc in [0x81F3CC, *readers]:
                    touched.update(p.reads[pc])
                expected = []
                for s, i in zip(SLOTS, order):
                    row = asm.read(self.image, 0x86DC76 + i * 9, 9)
                    dx, dy, vx, vy = [int.from_bytes(row[j:j + 2], "little", signed=True) for j in [1, 3, 5, 7]]
                    self.assertEqual((p.byte(s + 10), p.word(s + 12), p.byte(s + 0x16)), (15, BODY, 0x1F))
                    if face:
                        dx, vx = -dx, -vx
                    expected.append(((137 + dx) * 256 + 247, (93 + dy) * 256 + 222, vx, vy))
                    self.assertEqual(motion(p, s), expected[-1])
                p.visit(1, phase=0)
                self.assertEqual(p.queued(), tuple(s for s, i in zip(SLOTS, order) if i & 1))
                for s, state in zip(SLOTS, expected):
                    self.assertEqual(motion(p, s), step(state, 0x40))
                # Offscreen even pieces release after their update. Odd ones wait one more pass.
                p.put(0x1E4D, 512, 2)
                p.visit(0, phase=1)
                self.assertEqual(p.ordinals(), tuple(i for i in order if i & 1))
                for s, state in zip(SLOTS, expected):
                    self.assertEqual(motion(p, s), step(step(state, 0x40), 0x40))
                p.visit(1, phase=0)
                self.assertEqual(p.ordinals(), ())
        self.assertEqual(touched, set(range(0x86DC76, 0x86DD21)))


def mandrill(image, **kwargs):
    p = EffectProbe(image, BODY, **kwargs)
    # Enter at the action transition after the completed thaw script, before the thirty-count timer.
    p.run(0x88A2E7, stop=(0x88A31D,), limit=5000)
    return p


def octopus(image, **kwargs):
    p = EffectProbe(image, BODY, **kwargs)
    p.run(0x81CAD0, limit=3000)
    return p


def draw(seed):
    hi = (seed * 3 >> 8) & 255
    lo = (hi + seed) & 255
    return (hi << 8) | lo, ((seed * 3 & 255) << 8) | lo


def pair_seeds():
    """A representative seed for each of the 16 x 16 masked pairs at thaw."""
    pairs = {}
    for seed in range(65536):
        after, first = draw(seed)
        _, second = draw(after)
        pairs.setdefault((first & 60, second & 60), seed)
        if len(pairs) == 256:
            break
    return pairs


def thaw_samples(image, seed, free=16):
    """Observed birth speed, position and selector per live shard at a fixed origin.

    Visit zero already integrated the new motion. Recover offsets by backing out this
    one update, with zero fractional bytes and no owner movement between both passes.
    """
    p = mandrill(image, seed=seed, free=free)
    p.visit()
    out = []
    for slot, selector in zip(SLOTS, p.reads[0x88E99A]):
        x, y, vx, vy = motion(p, slot)
        if not p.byte(slot) or (x - vx) % 256 or (y + vy) % 256:
            raise ValueError("Expected an uncropped first step on the integer grid")
        out.append(dict(ordinal=p.byte(slot + 11), dx=(x - vx) // 256 - 128, dy=(y + vy) // 256 - 100,
                        vx=vx, up=vy + 48, selector=asm.read(image, selector, 1)[0]))
    return out, p.word(0x0BA6)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class BossFragments(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_cut_and_thaw_retain_partial_bursts_before_the_first_effect_scan(self):
        for create, count, family in [(mandrill, 16, 6), (octopus, 4, 7)]:
            for free in range(count + 1):
                p = create(self.image, free=free)
                self.assertEqual(p.trace.count(ALLOCATOR), min(free + 1, count))
                self.assertEqual(p.ordinals(), tuple(range(count - 1, count - 1 - free, -1)))
                self.assertEqual(p.word(0x0BA6), 13)
                self.assertEqual((p.m, p.ix), (8, 8))
                for s in SLOTS[:free]:
                    self.assertEqual((p.byte(s + 10), p.word(s + 5), p.word(s + 8)), (family, 128, 100))
                if family == 6:
                    self.assertEqual((p.pc, p.byte(BODY + 3), p.byte(BODY + 0x34)), (0x88A31D, 8, 30))
                else:
                    self.assertEqual(p.pc, 0x81CAF5)

    def test_mandrill_offsets_signed_velocities_and_the_delayed_offscreen_check(self):
        p = mandrill(self.image, fx=0xF1, fy=0x31, seed=0x0D37)
        p.visit(0, phase=1)
        self.assertEqual((p.queued(), p.trace.count(0x849086)), (SLOTS[:16:2], 32))
        seed = 0x0D37
        expected = []
        for s, i in zip(SLOTS, range(15, -1, -1)):
            row = i >> 2
            self.assertEqual(p.reads[0x88E956][2 * (15 - i):2 * (16 - i)], word_addresses(0x86DBDC, 4 * row))
            self.assertEqual(p.reads[0x88E964][2 * (15 - i):2 * (16 - i)], word_addresses(0x86DBEC, 4 * row))
            self.assertEqual(p.reads[0x88E99A][15 - i], 0x86DC3C + i)
            seed, a = draw(seed)
            seed, b = draw(seed)
            vx = int.from_bytes(asm.read(self.image, 0x86DBFC + (a & 60), 2), "little", signed=True)
            vy = int.from_bytes(asm.read(self.image, 0x86DC1C + (b & 60), 2), "little", signed=True)
            x = (128 + [21, 6, 9, 7][row]) * 256 + 0xF1
            y = (100 + [-27, -27, -11, 16][row]) * 256 + 0x31
            expected.append(step((x, y, vx if i & 8 else -vx, vy), 48))
            self.assertEqual(motion(p, s), expected[-1])
        self.assertEqual(p.word(0x0BA6), seed)
        p.put(0x1E4D, 512, 2)
        p.visit(1, phase=0)
        self.assertEqual(p.ordinals(), tuple(range(15, 0, -2)))
        self.assertNotIn(0x849086, p.trace)
        for s, state in zip(SLOTS, expected):
            self.assertEqual(motion(p, s), step(state, 48))
        p.visit(2, phase=1)
        self.assertEqual((p.ordinals(), p.word(0x0BA6)), ((), seed))

    def test_mandrill_reaches_both_halves_of_each_aliasing_velocity_lookup(self):
        # Select one seed per pair arithmetically, then require both operand addresses from execution.
        pairs = pair_seeds()
        self.assertEqual(set(pairs), {(x, y) for x in range(0, 64, 4) for y in range(0, 64, 4)})
        for (x, y), seed in pairs.items():
            p = mandrill(self.image, free=1, seed=seed)
            p.visit()
            self.assertEqual(p.reads[0x88E97A], word_addresses(0x86DBFC, x))
            self.assertEqual(p.reads[0x88E98D], word_addresses(0x86DC1C, y))
            self.assertEqual(p.word(0x0BA6), draw(draw(seed)[0])[0])
        sample, _ = thaw_samples(self.image, 1647, free=1)
        self.assertEqual(sample, [dict(ordinal=15, dx=7, dy=16, vx=64, up=-17, selector=13)])

    def test_octopus_moves_on_initialization_and_uses_the_low_nine_accumulator_bits(self):
        for face in [0, 0x40]:
            seed = 13
            p = octopus(self.image, face=face, seed=seed, fx=0xF3, fy=0xE9)
            p.visit(0, phase=1)
            self.assertEqual(p.queued(), SLOTS[:4:2])
            self.assertEqual(p.trace.count(0x849086), 8)
            for pc, base in [(0x88E9CE, 0x86DC50), (0x88E9D3, 0x86DC4C)]:
                self.assertEqual(p.reads[pc], [base + i for i in [3, 2, 1, 0]])
            for pc, base in [(0x88E9E0, 0x86DC54), (0x88E9E8, 0x86DC5C)]:
                self.assertEqual(p.reads[pc], sum((word_addresses(base, 2 * i) for i in [3, 2, 1, 0]), []))
            expected = []
            for s, i in zip(SLOTS, range(3, -1, -1)):
                seed, a = draw(seed)
                seed, b = draw(seed)
                right = i in (0, 3)
                self.assertEqual(p.byte(s + 0x11), 0x69 if right else 0x29)
                x = (128 + [22, -22, -17, 17][i]) * 256 + 0xF3
                y = (100 + [-14, -14, 11, 11][i]) * 256 + 0xE9
                expected.append(step((x, y, a & 511 if right else -(a & 511), b & 511), 44))
                self.assertEqual(motion(p, s), expected[-1])
            self.assertEqual(p.word(0x0BA6), seed)
            p.put(0x1E4D, 512, 2)
            p.visit(1, phase=0)
            self.assertNotIn(0x849086, p.trace)
            self.assertEqual(p.ordinals(), (3, 1))
            for s, state in zip(SLOTS, expected):
                self.assertEqual(motion(p, s), step(state, 44))
            p.visit(2, phase=1)
            self.assertEqual(p.ordinals(), ())


PULSES = {
    # Marker test, first point after the optional non-tail call, mask and subtype.
    0x818703: ((), 1, 0),
    0x818F1E: ((), 1, 0),
    0x818992: ((0x81899B,), 0x40, 1),
    0x81911D: ((0x819126,), 0x40, 1),
}


def pulse(image, site, marker, **kwargs):
    p = EffectProbe(image, PLAYER, **kwargs)
    stops, _, variant = PULSES[site]
    p.put(PLAYER + 2, (14, 20)[variant])
    p.put(PLAYER + 15, marker)
    p.run(site, stop=stops, limit=1000)
    return p


def pulse_trace(image, site=0x818703, *, restricted=True, leave=None):
    """Track from birth to the first release, with a one-pixel right/up player step per visit."""
    _, marker, _ = PULSES[site]
    p = pulse(image, site, marker, fx=23, fy=71)
    rows = []
    for t in range(32):
        if leave == t:
            p.put(PLAYER + 2, 0x2E)
        p.put(PLAYER + 5, 128 + t, 2)
        p.put(PLAYER + 8, 100 - t, 2)
        p.visit(t, restricted=restricted and t > 0)
        rows.append(dict(age=t, activity=p.byte(FIRST), x=motion(p, FIRST)[0], y=motion(p, FIRST)[1],
                         remaining=p.byte(FIRST + 19), cursor=p.word(FIRST + 20), flags=p.byte(FIRST + 15),
                         image=p.byte(FIRST + 23) & 127, submitted=p.queued() == (FIRST,)))
        if not p.byte(FIRST):
            return rows, p
    raise ValueError("Unexpected pulse lifetime")


def death_group(image, countdown=None, **kwargs):
    p = EffectProbe(image, PLAYER, **kwargs)
    if countdown is not None:
        p.put(PLAYER + 0x8B, countdown)
    p.run(0x818AD0 if countdown is None else 0x818B0D, limit=4500)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class PlayerEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_pulse_sites_test_distinct_bits_and_handle_a_full_pool(self):
        for site, (_, mask, variant) in PULSES.items():
            for marker, free in [(0, 1), (mask ^ 0x41, 1), (mask, 0), (mask, 1)]:
                p = pulse(self.image, site, marker, free=free)
                self.assertEqual(p.trace.count(ALLOCATOR), int(bool(marker & mask)))
                self.assertEqual(p.ordinals(), (variant,) if marker & mask and free else ())
                if p.byte(FIRST):
                    self.assertEqual((p.byte(FIRST + 10), p.byte(FIRST + 0x11)), (11, 0x40))

    def test_pulse_follows_only_for_zero_even_on_the_release_visit(self):
        for site, (_, _, variant) in PULSES.items():
            end = (17, 15)[variant]
            rows, p = pulse_trace(self.image, site)
            self.assertEqual(rows, pulse_trace(self.image, site, restricted=False)[0])
            self.assertEqual(len(rows), end + 1)
            self.assertEqual(p.reads[0x81F108], [0x86DC64 + variant] * end)
            for i, row in enumerate(rows):
                self.assertEqual(row["activity"], 0x81 if i < end else 0)
                self.assertEqual(row["submitted"], 0 < i < end)
                self.assertEqual(row["flags"], 0x80 if i == end - 1 else 0)
                track = i if variant == 0 else 0
                self.assertEqual((row["x"], row["y"]), ((128 + track) * 256 + 23, (100 - track) * 256 + 71))
                if i < end:
                    image = i // 4 if variant == 0 else 5 + max(0, (i - 2) // 2)
                    self.assertEqual(row["image"], image)
                    self.assertEqual(row["cursor"], (0xCB64 if variant == 0 else 0xCB75 - 15) + 3 * image)
                    self.assertEqual(row["remaining"], 4 - i % 4 if variant == 0 or i < 4 else 2 - i % 2)
            short, p = pulse_trace(self.image, site, leave=1)
            self.assertEqual((len(short), short[-1]["activity"]), (2, 0))
            self.assertEqual((short[-1]["x"], short[-1]["y"]), (rows[1]["x"], rows[1]["y"]))
            self.assertNotIn(0x848EEA, p.trace)
            self.assertNotIn(0x8280B4, p.trace)

    def test_death_countdown_requests_suffixes_before_decrement_and_pressure_keeps_prefix(self):
        for countdown in (None, 160, 128, 96, 64, 32, 159, 129, 33, 31, 1, 0):
            order = tuple(range(7, -1, -1)) if countdown is None else tuple(range(15, 7, -1))
            if countdown is not None and (countdown == 0 or countdown % 32):
                order = ()
            for free in (0, 3, 8):
                p = death_group(self.image, countdown, free=free)
                self.assertEqual(p.ordinals(), order[:free])
                self.assertEqual(p.trace.count(ALLOCATOR), min(len(order), free + 1))
                if countdown is not None:
                    self.assertEqual(p.byte(PLAYER + 0x8B), (countdown - 1) & 255)
                    self.assertEqual(p.byte(PLAYER + 3), 6 if countdown == 1 else 0)

    def test_death_initial_velocity_and_first_turn_read_all_even_vectors(self):
        for countdown in (None, 160):
            p = death_group(self.image, countdown)
            order = p.ordinals()
            p.visit()
            directions = tuple((i & 7) * 4 + (2 if i >= 8 else 0) for i in order)
            self.assertEqual(p.ordinals(), directions)
            self.assertEqual(p.reads[0x81F2F8], [0x86DC66 + i for i in order])
            self.assertEqual(p.queued(), SLOTS[:8])
            before = []
            for s, direction in zip(SLOTS, directions):
                vx = signed(int.from_bytes(asm.read(self.image, 0x86EE37 + 4 * direction, 2), "little"))
                vy = signed(int.from_bytes(asm.read(self.image, 0x86EE39 + 4 * direction, 2), "little"))
                self.assertEqual(motion(p, s), (128 * 256, 100 * 256, 2 * vx, vy))
                before.append(motion(p, s))
            p.visit(1)
            self.assertEqual(p.trace.count(0x848EEA), 16)
            for s, direction, state in zip(SLOTS, directions, before):
                base = 0x86EE37 + ((direction + 2) & 31) * 4
                vx = signed(int.from_bytes(asm.read(self.image, base, 2), "little"))
                vy = signed(int.from_bytes(asm.read(self.image, base + 2, 2), "little"))
                self.assertEqual(motion(p, s), (*step(state, 0)[:2], 2 * vx, 2 * vy))
                self.assertEqual((p.byte(s + 11), p.byte(s + 12), p.byte(s + 13)), (direction + 2, 2, 63))
            # The second movement spends one update without a turn. The third turns again.
            p.visit(2)
            self.assertNotIn(0x81F343, p.trace)
            p.visit(3)
            self.assertEqual(p.trace.count(0x81F343), 8)

    def test_death_release_still_submits_before_a_new_group_may_reuse_a_slot(self):
        # One full countdown, entering after the unrelated player timer each time.
        p = EffectProbe(self.image, PLAYER)
        p.put(PLAYER + 0x8B, 160)
        requests, active, submitted, turns = {}, {}, {}, []
        terminal = set()
        for t in range(161):
            p.d = PLAYER
            p.run(0x818AD0 if not t else 0x818B0D, limit=7000)
            if ALLOCATOR in p.trace:
                requests[t] = p.trace.count(ALLOCATOR)
            old_direction = p.byte(FIRST + 11)
            p.visit(t)
            if 0 < t <= 64 and old_direction != p.byte(FIRST + 11):
                turns.append(t)
            active[t], submitted[t] = len(p.ordinals()), len(p.queued())
            if t == 64:
                terminal = {s for s in p.queued() if not p.byte(s)}
                self.assertIn(FIRST, terminal)
                self.assertEqual((p.word(FIRST), p.byte(FIRST + 13), p.byte(FIRST + 14)), (0, 0, 0x81))
            if t == 65:
                self.assertTrue(all(p.byte(s) and p.byte(s + 13) == 64 for s in terminal))
        self.assertEqual(requests, {i: 8 for i in [0, 1, 33, 65, 97, 129]})
        self.assertEqual(turns, [1, 3, 6, 10, 15, 21, 28, 36, 45, 55])
        self.assertEqual(max(active.values()), 24)
        self.assertEqual([(active[t], submitted[t]) for t in (64, 65, 160)], [(13, 19), (16, 21), (13, 13)])
        self.assertEqual((p.byte(PLAYER + 3), p.byte(PLAYER + 0x8B)), (6, 0))


if __name__ == "__main__":
    unittest.main()
