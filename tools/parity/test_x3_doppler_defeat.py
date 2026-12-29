"""X3 USA. Dr. Doppler's local smoke, two palette changes, resource job and exit.

Use a fixed stage-12 camera and supplied combat entry. At hit time the two
palette ranges under test are black. Run the actual actor and effect walkers,
grant each scheduler pass for the resource and text tasks, and check the
player on control requests. These are CPU visits, not PPU frame numbers.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_bank01_pickups import foreground
from test_x3_boot_tail import Retired
from test_x3_boss_defeat import BODY, pack_first, player_visit
from test_x3_maoh_exit import MaohText


def actor_pass(p, tick):
    """Pin both clocks at the actor pass, release prior transfer lists and run the room."""
    p.d = 0
    for addr in (0x09CB, 0x09CC):
        p.put(addr, tick)
    for addr in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0x09D3, 0x1F38):
        p.put(addr, 0)
    p.run(0x00D9CB, stop=(0x00D9D8,), limit=30000)


def doppler_room(image):
    """Prepare the stage before dispatching the parameter-zero placement."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[12][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == 0x48 and e.parameter == 0]
    if (marker.index, marker.x, marker.y) != (56, 2688, 1152):
        raise ValueError("Unexpected Doppler body placement")
    p = foreground(image, 12, 12)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a, v in ((BODY, 1), (BODY + 10, marker.selector), (BODY + 5, marker.x), (BODY + 8, marker.y),
                 (0x09D8, 0x0201), (0x09DD, 2624), (0x09E0, 1207), (0x09F8, 0xB404),
                 (0x1E5D, 2560), (0x1E60, 1024), (0xC1, 0x1313)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1FB2, 1), (0xD2, 4), (0x0A03, 4), (0x09F6, 64), (0x1F18, 6)):
        p.put(a, v)
    return p


def prepare_doppler(image):
    """Use the parameter-zero placement, then skip opening dialogue to the last HP tick."""
    p = doppler_room(image)
    actor_pass(p, 0)
    actor_pass(p, 1)
    for a, v in ((BODY + 3, 8), (BODY + 57, 1), (BODY + 39, 0xA0), (0x1F5F, 0)):
        p.put(a, v)
    actor_pass(p, 2)
    p.put(0x0A7B, 0)
    if (p.word(BODY), p.word(BODY + 2), p.word(BODY + 32), p.word(0x1F1F)) != (0x0201, 0, 0xEA6F, BODY):
        raise ValueError("Unexpected first combat visit")
    return p


def contact(p, *, hp=1, clock=0):
    """Normal pellet overlaps the center. Contact runs after the action and submission."""
    for a, v in ((0x10D8, 0x0201), (0x10DD, p.word(BODY + 5)), (0x10E0, p.word(BODY + 8)),
                 (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(a, v, 2)
    p.put(BODY + 39, hp)
    p.put(0x10E9, 0x44)
    actor_pass(p, clock)


def doppler_timeline(p, *, clock=0):
    """Run from the grounded hit to the first victory dispatch with mapped $80 held in text.

    Grant the selected job after the actor and effect walkers. The worker shares
    WRAM with both. Its posted resource request uses the nested $60 slot. The
    copied queue consumer drains transfers without rendering their output.
    """
    contact(p, clock=clock)
    if p.byte(BODY + 39) != 0x80 or 0x04CF5C not in p.trace:
        raise ValueError("Missing Doppler hit")
    order = [pc for pc in p.trace if pc in (0x04B967, 0x02D636, 0x04CB74, 0x04CF5C, 0x04B94A, 0x04BCA2)]
    result = dict(order=order, phases=[], colors=[], jobs=[], window=[], smoke=[], queues=[], poses=[],
                  in_text=[], window_palette=[], controls=[], transferred=0)
    result["initial"] = (p.byte(BODY + 22), p.byte(BODY + 23) & 127, p.word(BODY + 20),
                         p.byte(BODY + 15), p.byte(BODY + 19), p.byte(BODY + 57), pack_first(p))
    t = 0
    last = 0

    def visit():
        nonlocal t, last
        t += 1
        p.d = 0
        if p.word(0xA4):
            p.run(0x7E2239, stop=(0x7E22CC,), limit=6000)
            result["transferred"] += p.trace.count(0x7E2270)
        if p.byte(0x0A7B) & 128:
            result["controls"].append((t, p.byte(0x0A7B), player_visit(p)))
        actor_pass(p, t + clock)
        if 0x3FE1C9 in p.trace or p.byte(0x50):
            raise AssertionError("Unexpected common defeat task")
        phase = p.byte(BODY + 58)
        if phase != last:
            result["phases"].append((t, phase, p.byte(BODY + 57), p.byte(BODY + 59)))
            last = phase
        if 0x02DF8A in p.trace:
            result["smoke"].append(t)
            if len(result["smoke"]) == 1:
                result["effect"] = (p.word(0x1818), p.word(0x181A), p.byte(0x1822), p.word(0x1834))
        if 0x02E016 in p.trace:
            writes = [(a & 65535) for a, v in p.writes if 0x0300 <= a & 65535 < 0x0500]
            result["colors"].append((t, p.word(0x320), p.word(0x480), p.byte(0x1F57), len(writes)))
        if 0x13DA8C in p.trace:
            result["targets"] = (t, p.trace.count(0x13DA8C), p.trace.count(0x13DA97), p.word(0x1F1F))
        if 0x13DAF3 in p.trace:
            result["transition"] = (t, p.trace.count(0x13DAF3), p.trace.count(0x13DAFF),
                                    p.word(0x7FC960), p.word(0x7FCAC0), p.word(0x480))
        if 0x13DB80 in p.trace:
            result["in_text"].append(t)
        if p.byte(0xEC):
            if p.byte(0xEC) != 1 or p.word(0x800) != BODY:
                raise AssertionError("Unexpected body queue")
            result["queues"].append(t)
            if t == 1 or result["queues"][-2] != t - 1:
                result["poses"].append((t, p.byte(BODY + 22), p.byte(BODY + 23) & 127, pack_first(p)))
        p.d = 0
        p.run(0x00DA16, stop=(0x00DA23,), limit=30000)
        for pc in (0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D):
            if pc in p.trace:
                result["window"].append((t, pc))
        addresses = [a & 65535 for a, v in p.writes if 0x0300 <= a & 65535 < 0x0500]
        if addresses:
            result["window_palette"].append((t, min(addresses), max(addresses), len(addresses)))
        if t > 1800:
            raise ValueError("Missing Doppler progression")

    def between():
        visit()
        # The pass counter has already been supplied for this visit. The
        # scheduler executes INC $09CB after the grant and must see the same value.
        p.put(0x09CB, clock + t - 1)

    while not p.byte(0x1F36):
        visit()
        if p.byte(0x40) or p.byte(0x60):
            slot = 0x10 if p.byte(0x40) else 0x30
            start = t
            job = p.word(0x32 + slot)
            if (slot, job) not in ((0x10, 0xB1FC), (0x30, 0xE624)):
                raise ValueError("Unexpected job")
            q = MaohText(p, 0, between)
            q.isolated = slot
            p.put(0x09CB, clock + t - 1)
            q.run(0x0080FB, stop=Retired(q), limit=250000)
            result["jobs"].append((start, t, job, q.admissions, q.s, q.trace.count(0x00B75A),
                                   q.trace.count(0x01804A), p.byte(0x1F18), p.byte(0x1F46)))
    result["signal"] = (t, p.byte(0x1FAF), p.byte(0x1F36), p.word(BODY))
    p.d = 0
    p.run(0x009C5D)
    result["stage"] = (p.byte(0xD2), p.word(0xD6))
    result["request"] = (t + 1, player_visit(p))
    if 0x0481E1 not in p.trace or 0x049D12 in p.trace:
        raise AssertionError("Unexpected first victory request")
    result["dispatch"] = (t + 2, player_visit(p))
    if 0x049D12 not in p.trace:
        raise AssertionError("Missing first victory action")
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3DopplerDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.start = prepare_doppler(cls.image)

    def test_grounded_hit_through_local_fades_replacement_resource_dialogue_and_victory(self):
        p = prepare_doppler(self.image)
        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 40)), (2768, 1192, 30))
        result = doppler_timeline(p)
        self.assertEqual(result["order"], [0x04B967, 0x02D636, 0x04CB74, 0x04CF5C, 0x04B967, 0x04B94A, 0x04BCA2])
        self.assertEqual(result["initial"], (0x94, 24, 0xC682, 128, 254, 120, 0x11E742))
        self.assertEqual(result["controls"], [(1, 0x9E, 0x041E)])
        self.assertEqual(result["phases"], [(1, 2, 120, 60), (313, 4, 0, 0), (318, 6, 0, 0),
                                            (569, 8, 30, 0), (599, 10, 0, 0), (1546, 12, 29, 0)])
        self.assertEqual(result["targets"], (1, 112, 32, 0))
        self.assertEqual(result["smoke"], list(range(5, 314, 4)))
        self.assertEqual(result["effect"], (0x0101, 0x0010, 0x10, 0xC0))
        self.assertEqual(result["queues"], [*range(1, 313), *range(319, 1576)])
        self.assertEqual(result["poses"], [(1, 0x94, 24, 0x11E742), (319, 0xBA, 8, 0x12E7D9)])
        colors = result["colors"]
        self.assertEqual(colors[:31], [(56 + 8 * i, 0x421 * i, 0x421 * i, 0, 288) for i in range(1, 32)])
        self.assertEqual(colors[31:33], [(312, 0x7FFF, 0x7FFF, 3, 0), (320, 0x7BDE, 0x7BDE, 0, 256)])
        self.assertEqual([(t, bg) for t, bg, _, _, _ in colors[32:-1]],
                         [(312 + 8 * i, 0x421 * (31 - i)) for i in range(1, 32)])
        self.assertEqual(colors[-2:], [(560, 0, 0x310B, 0, 226), (568, 0, 0x310B, 3, 0)])
        self.assertEqual(result["transition"], (318, 224, 64, 0, 0x310B, 0x7FFF))
        self.assertEqual(result["jobs"], [(313, 317, 0xB1FC, 5, 0x017F, 1, 1, 17, 0),
                                          (690, 1495, 0xE624, 806, 0x01FF, 0, 0, 17, 30)])
        self.assertEqual(result["transferred"], 13)
        self.assertEqual(result["window"], [(690, 0x02FB10), (1496, 0x02FB21),
                                            (1545, 0x02FB52), (1546, 0x02FB9D)])
        self.assertEqual(result["window_palette"], [(601, 0x300, 0x31F, 32), (1546, 0x300, 0x31F, 32)])
        self.assertEqual((len(result["in_text"]), result["in_text"][0], result["in_text"][-1]), (366, 692, 1446))
        self.assertEqual(result["signal"], (1575, 3, 1, 0x0401))
        self.assertEqual(result["stage"], (8, 480))
        self.assertEqual((result["request"], result["dispatch"]), ((1576, 0x001A), (1577, 0x041A)))

    def test_nonlethal_overlap_advances_a_different_script_on_the_same_queue(self):
        p = deepcopy(self.start)
        contact(p, hp=32)
        self.assertIn(0x13D785, p.trace)
        self.assertNotIn(0x13D799, p.trace)
        self.assertEqual((p.word(BODY), p.byte(BODY + 39), p.byte(BODY + 40), p.byte(BODY + 55),
                          p.byte(0x0A7B), p.word(BODY + 20), pack_first(p)), (0x0201, 0x9F, 1, 96, 0, 0xC57F, 0x11E066))

    def test_lethal_hit_during_a_real_ascent_preserves_the_gate_until_floor_contact(self):
        p = deepcopy(self.start)
        p.put(BODY + 2, 4)
        p.put(0x09E0, 1092, 2)
        for tick in range(1, 134):
            actor_pass(p, tick)
            if tick == 116:
                self.assertIn(0x13D937, p.trace)
                self.assertEqual((p.byte(BODY + 47), p.word(BODY + 28)), (1, 256))
        self.assertEqual((p.word(BODY + 8), p.word(BODY + 28)), (1150, 768))
        contact(p)
        self.assertIn(0x04CF5C, p.trace)
        self.assertEqual((p.word(BODY + 8), p.word(BODY + 28), p.byte(BODY + 47),
                          p.byte(BODY + 57), pack_first(p)), (1147, 0, 1, 0, 0x11E742))
        self.assertEqual(player_visit(p), 0x041E)
        for tick in range(1, 24):
            actor_pass(p, tick)
            self.assertEqual(0x04C0F7 in p.trace, tick <= 19)
            self.assertEqual(0x13DA4A in p.trace, tick == 19)
            self.assertEqual(0x02DF8A in p.trace, tick == 23)
            if tick < 19:
                self.assertEqual((p.byte(BODY + 47), p.byte(BODY + 58), p.word(0x1F1F)), (1, 0, BODY))
            if tick == 19:
                self.assertEqual((p.word(BODY + 8), p.byte(BODY + 43) & 4, p.byte(BODY + 47),
                                  p.byte(BODY + 58), p.byte(BODY + 59), p.word(0x1F1F)), (1191, 4, 0, 2, 60, 0))

    def test_counter_phase_and_last_object_word_can_separate_the_completion_bits(self):
        for phase in range(8):
            p = deepcopy(self.start)
            contact(p, clock=phase)
            actor_pass(p, phase + 1)
            p.put(BODY + 59, 0)
            for a in (*range(0x320, 0x400, 2), *range(0x480, 0x4C0, 2)):
                p.put(a, 0x7FFF, 2)
            p.put(0x4BE, 0x7FFE, 2)
            first = 2 + (-(phase + 2) & 7)
            for t in range(2, first + 10):
                actor_pass(p, phase + t)
                self.assertEqual(p.trace.count(0x02E016), {first: 2, first + 8: 1}.get(t, 0))
                self.assertEqual(p.byte(0x1F57), 0 if t < first else 1 if t < first + 8 else 3)
                self.assertEqual(p.word(0x4BE), 0x7FFE if t < first else 0x7FFF)
                self.assertEqual(p.byte(BODY + 58), 4 if t == first + 9 else 2)
            self.assertEqual((p.word(0x40), p.word(0x42), p.byte(0x1F18)), (0x0101, 0xB1FC, 17))

    def test_full_effect_pool_skips_message_but_spends_first_exit_count_immediately(self):
        p = deepcopy(self.start)
        p.put(BODY + 1, 4)
        p.put(BODY + 58, 8)
        p.put(BODY + 57, 1)
        p.put(0x09DA, 0x041E, 2)
        for a in range(0x1818, 0x1D18, 32):
            p.put(a + 1, 1)
        actor_pass(p, 599)
        self.assertIn(0x02FCCC, p.trace)
        self.assertNotIn(0x02FCCE, p.trace)
        self.assertEqual((p.byte(BODY + 58), p.byte(0x1F3F)), (10, 0))
        p.put(0x1818, 0, 2)
        for t in range(600, 630):
            actor_pass(p, t)
            self.assertNotIn(0x02FCB1, p.trace)
            self.assertEqual((p.byte(BODY + 58), p.byte(BODY + 57), p.byte(0x1F36)), (12, 629 - t, int(t == 629)))
        self.assertEqual((p.byte(0x1FAF), p.word(0x1818), p.word(0x60), p.word(BODY)), (3, 0, 0, 0x0401))

    def test_first_trail_request_advances_on_the_issuing_pass_and_queues_its_terminal_marker(self):
        p = deepcopy(self.start)
        contact(p)
        for t in range(1, 6):
            actor_pass(p, t)
        self.assertIn(0x02DF92, p.trace)
        self.assertEqual((p.word(0x1818), p.word(0x1820), p.byte(0x181F), p.word(0x182C)), (257, 1192, 0, 0xA98E))
        p.d = 0x1818
        frames = []
        for age in range(1, 26):
            p.put(0xEA, 0)
            p.run(0x02F263)
            if age < 25:
                self.assertEqual((p.byte(0xEA), p.word(0x780)), (1, 0x1818))
                self.assertEqual(p.word(0x1820) * 256 + p.byte(0x181F), 1192 * 256 - 192 * age)
                self.assertEqual(p.byte(0x1827), 128 if age == 24 else 0)
                frames.append(p.byte(0x182F) & 127)
            else:
                self.assertIn(0x02F35F, p.trace)
                self.assertNotIn(0x02D78E, p.trace)
                self.assertEqual((p.byte(0xEA), p.word(0x1818)), (0, 0))
        self.assertEqual(frames, [3] * 5 + [4] * 5 + [5] * 5 + [6] * 3 + [7] * 3 + [31] * 3)
