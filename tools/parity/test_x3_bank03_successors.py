"""X3 USA fixed slot and the first stage 0D type-one $30 trigger."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
import native_placements as placements
from native_probe import N, Z, Probe
from test_x3_bank01_pickups import foreground
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText


FIXED = 0x0CC8
EFFECT = 0x1818


def setup_jobs(p):
    p.d = 0
    p.s = p.word(0x068067)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for slot in (0x10, 0x20, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x00D8BF, limit=1500)
    p.put(0x7F5E, 0)


def at_trigger(image, index, camera, player, *, alternate=0, visited=0):
    """Use the column loader before placing the player at the threshold.

    The camera is then fixed at the supplied test coordinates. No route
    between the two camera positions or prior session inventory is assumed.
    """
    p = foreground(image, 13, 13)
    setup_jobs(p)
    p.run(0x00DD75, limit=50000)
    e = placements.decode_directory(image, placements.DIRECTORIES["X3"])[13][2][index]
    x, y = e.x - 256, e.y - 112
    for a, v in ((0x1E5D, x), (0x1E7A, x - 1), (0x1E60, y), (0x1E7C, y)):
        p.put(a, v, 2)
    p.run(0x00DE3A, limit=5000)
    if (e.kind != 1 or e.selector != 48 or
            (p.word(EFFECT + 5), p.word(EFFECT + 8), p.word(EFFECT + 10), p.word(EFFECT + 12)) !=
            (e.x, e.y, e.selector | e.parameter << 8, 0xFA02 + 5 * index)):
        raise ValueError("Unexpected trigger admission")
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, camera[0], 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, camera[1], 2)
    x, y = player
    for a, value in ((0x09DD, x), (0x09E0, y), (0x09FA, x), (0x09FC, y),
                     (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80)):
        p.put(a, value, 2)
    for a, value in ((0x1F18, 2), (0x09D8, 1), (0x09D9, 2), (0x09F6, 64), (0x09FF, 16),
                     (0x0A03, 4), (0x1FB2, alternate), (0x1FE0, visited)):
        p.put(a, value)
    p.d = 0x09D8
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    return p


def drain(p, tick):
    p.d = 0
    for a in (0x09D3, *range(0xE8, 0xEE)):
        p.put(a, 0)
    if p.word(0xA4):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=2000)
    if p.word(0xA6):
        p.run(0x7E244E, limit=3500)
    if p.word(0xA4) or p.word(0xA6) or p.byte(0x1F38):
        raise ValueError("Unfinished transfer list")
    p.put(0x09CC, tick & 255)


def effect_pass(p):
    p.d = 0
    p.run(0x00DA16, stop=(0x00DA23,), limit=11000)


def geometry(p, slot):
    return p.word(slot + 5), p.word(slot + 8)

def first_crossing(p):
    """Starting immediately after #9. Fixed slot, player, then effect pass.

    Run the ordinary CPU game pass without external camera changes or input.
    Grant one such visit between admissions of the text job. Only that job
    receives held bit 7. Drain the two copied transfer consumers when needed.
    """
    t = -1
    states, activity, controls, windows, assignments = [], [], [], [], []
    old_state = old_counts = None
    pc_list = (0x03B39D, 0x03B3D8, 0x03B3F8, 0x03B4F4, 0x03B405, 0x02FCB1, 0x03BAEE,
               0x03B41D, 0x03B44B, 0x03B46B, 0x02C400, 0x03B49C, 0x03B4C2, 0x03B4C7,
               0x03B4CA, 0x04D180, 0x03B4D8)

    def advance():
        nonlocal t, old_state, old_counts
        t += 1
        if t > 750:
            raise ValueError("Expected fixed owner to finish")
        drain(p, t)
        p.run(0x00D957, limit=22000)
        state = p.word(0x09DA), p.byte(FIXED + 2), p.byte(FIXED)
        if old_state != state:
            states.append((t, *state, *geometry(p, 0x09D8), *geometry(p, FIXED)))
            old_state = state
        seen = set(p.trace)
        activity.extend((t, pc) for pc in pc_list if pc in seen)
        if 0x03B4C7 in seen:
            assignments.extend((a & 65535, value) for a, value in p.writes
                               if a & 65535 in (0x1F45, 0x1F4F, 0x1FE0, 0x0A7B, FIXED))
        if 0x02FCB1 in seen:
            windows.append((t, p.byte(EFFECT + 6), p.byte(0x1F3F), p.byte(FIXED + 67)))
        counts = p.byte(0x1F45), p.byte(0x1F4F), p.byte(0x1F3F)
        if old_counts != counts:
            controls.append((t, *counts))
            old_counts = counts

    while not p.byte(0x60) and p.byte(FIXED):
        advance()
    jobs = []
    if p.byte(0x60):
        start = t
        q = MaohText(p, 0, advance)
        q.run(0x0080FB, stop=Retired(q), limit=180000)
        jobs.append((start, t, q.admissions, q.pc))
    while p.byte(FIXED):
        advance()
    return dict(states=states, activity=activity, counts=controls, dialogue=windows, jobs=jobs, stores=assignments)

@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class FixedSlotTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_first_trigger_player_handoff_dialogue_patch_and_double_release(self):
        p = at_trigger(self.image, 9, (1536, 3584), (1600, 3759))
        self.assertEqual((p.word(EFFECT + 10), p.word(EFFECT + 12), p.byte(0x7EFA2F)), (0x0230, 0xFA2F, 1))
        effect_pass(p)
        self.assertEqual((p.word(EFFECT), p.byte(0x7EFA2F), p.word(FIXED), p.word(FIXED + 12)),
                         (0, 0, 0x10FF, 1600))
        self.assertEqual((p.byte(0x0A7B), p.word(0x0A88), p.byte(0x1F4F)), (0xE6, 1664, 1))
        r = first_crossing(p)
        # t=0 is the first actor pass after the effect posted the movement request.
        self.assertEqual(r["states"][:3], [(0, 0x0466, 0, 255, 1600, 3759, 0, 0),
                                           (1, 0x0666, 0, 255, 1600, 3759, 0, 0),
                                           (45, 0x0866, 0, 255, 1663, 3759, 0, 0)])
        self.assertEqual(r["states"][3:-1], [
            (t, 0x0866, step, 255, 1663, 3759, x, y) for t, step, x, y in (
                (46, 2, 1536, 3735), (72, 20, 1574, 3735), (82, 4, 1588, 3751),
                (83, 6, 1588, 3751), (391, 8, 1588, 3751), (392, 10, 1588, 3751),
                (494, 12, 1736, 3751), (554, 14, 1736, 3751), (598, 16, 1736, 3751),
                (625, 18, 1829, 3751))])
        self.assertEqual(r["states"][-1], (626, 0x0200, 18, 0, 1663, 3759, 1829, 3751))
        self.assertEqual(r["activity"], [
            (46, 0x03B39D), (72, 0x03B3F8), (82, 0x03B4F4), (83, 0x03B405), (83, 0x02FCB1),
            (391, 0x03BAEE), (392, 0x03B41D), (494, 0x03B3D8), (554, 0x03B44B), (561, 0x03B46B),
            (570, 0x02C400), (598, 0x03B49C), (625, 0x03B4C2), (626, 0x03B4C7),
            (626, 0x03B4CA), (626, 0x04D180), (626, 0x03B4D8)])
        self.assertEqual(r["dialogue"], [(83, 0x4F, 128, 0x50)])
        self.assertEqual(r["jobs"], [(175, 339, 165, 0x00811B)])
        self.assertEqual(r["counts"], [(0, 0, 1, 0), (46, 1, 2, 0), (83, 1, 3, 128),
                                       (86, 2, 3, 128), (390, 1, 2, 0), (626, 0, 0, 0)])
        self.assertEqual(r["stores"], [(0x1F45, 0), (0x1F4F, 1), (0x0A7B, 128), (0x1F4F, 0),
                                       (FIXED, 0), (0x1FE0, 1), (0x0A7B, 0)])

    def test_priority_and_width_of_each_trigger_exit(self):
        base = at_trigger(self.image, 9, (1536, 3584), (1600, 3759))
        # X, alternate, visited, movement blocked, postlude widths, patch,
        # old placement still live, owner header, player movement request
        for x, alt, visited, block, widths, patch, live, owner, request in (
                (1599, 0, 0, 0, None, False, 1, 0, 0),
                (1599, 0, 1, 0, (8, 16), True, 0, 0, 0),
                (1600, 64, 1, 0, (16, 16), False, 0, 0, 0),
                (1600, 0, 0, 16, (8, 8), False, 0, 0x10FF, 0),
                (1600, 0, 0, 0, (8, 8), False, 0, 0x10FF, 0xE6)):
            with self.subTest(x=x, alternate=alt, visited=visited, block=block):
                p = deepcopy(base)
                p.put(0x09DD, x, 2)
                for a, value in ((0x1FB2, alt), (0x1FE0, visited), (0x0A7D, block)):
                    p.put(a, value)
                effect_pass(p)
                actual = {i.bus: (i.m, i.x) for i in p.executed.values()}
                self.assertEqual(actual.get(0x03C134), widths)
                self.assertEqual(actual.get(0x03C130), (8, 8) if owner else None)
                self.assertEqual((p.byte(EFFECT), p.byte(0x7EFA2F), p.word(FIXED)), (live, live, owner))
                self.assertEqual((0x02C400 in p.trace, p.word(0xA6)), (patch, 56 if patch else 0))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x1F4F)), (request, int(bool(request))))

    def test_running_uses_negative_wrapped_difference_before_advancing_either_leg(self):
        for phase in (2, 10):
            for x in (1599, 1600, 1601, 1600 + 32768):
                with self.subTest(phase=phase, x=x):
                    p = Probe(self.image, db=6, d=FIXED)
                    p.put(FIXED + 1, 0x10)
                    p.put(FIXED + 2, phase)
                    p.put(FIXED + 12, 1600, 2)
                    p.put(FIXED + 5, x, 2)
                    p.run(0x03A822, stop=(0x03B3D8, 0x03B3E5))
                    self.assertEqual((p.m, p.ix, p.p & (N | Z)),
                                     (16, 8, N if x > 1600 else Z if x == 1600 else 0))
                    self.assertEqual(p.pc, 0x03B3D8 if x > 1600 else 0x03B3E5)
                    if x > 1600:
                        p.run(p.pc, stop=(0x03BB04,))
                        self.assertEqual((p.word(FIXED + 5), p.byte(FIXED + 2), p.a & 255, p.m),
                                         (1600, phase + 2, 0x50, 8))

    def test_dialogue_exhaustion_advances_without_retry(self):
        p = Probe(self.image, db=6, d=FIXED)
        p.put(FIXED + 1, 0x10)
        p.put(FIXED + 2, 4)
        p.put(0x1F4F, 2)
        p.put(0x1F3F, 1)
        for a in range(EFFECT, 0x1D18, 32):
            p.put(a + 1, 1)
        p.run(0x03A822, stop=(0x03BB04,))
        self.assertEqual((p.byte(FIXED + 2), p.byte(FIXED + 67), p.a & 255), (6, 0x50, 0x87))
        self.assertEqual((p.byte(0x1F3F), p.byte(0x1F4F)), (0, 2))
        self.assertIn(0x02FCC8, p.trace)
        self.assertNotIn(0x02FCCE, p.trace)
        p.put(EFFECT + 1, 0)
        p.run(0x03A822, stop=(0x03BB04,))
        self.assertEqual((p.byte(FIXED + 2), p.a & 255), (8, 0x50))
        self.assertNotIn(0x02FCC8, p.trace)

    def test_release_obeys_shared_mode_even_with_an_artificially_stale_owner_byte(self):
        for extra in (0, 64):
            p = Probe(self.image, db=6, d=FIXED)
            for a, value in ((FIXED, 255), (FIXED + 1, 16), (FIXED + 2, 18), (FIXED + 11, extra),
                             (0x1F4F, 2), (0x1F45, 1), (0x0A0B, 2), (0x1FE0, 0xA0)):
                p.put(a, value)
            p.run(0x03A822, limit=5000)
            self.assertIn(0x00872F, p.trace)
            self.assertEqual((p.byte(0x1F4F), p.byte(0x1F45), p.byte(0x1FE0), p.byte(FIXED)), (0, 0, 0xA1, 0))
            self.assertEqual((p.byte(FIXED + 2), p.byte(0x0A7B)), (2, 0) if extra else (18, 0x80))

    def test_stage_export_retains_the_two_type_one_events_without_same_origin_entities(self):
        archive = ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel"
        with zipfile.ZipFile(archive) as files:
            exported = json.loads(files.read("events/native.json"))
            entities = json.loads(files.read("entities/entities.json"))
        records = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])[13][2]
        for i in (9, 19):
            e, row = records[i], exported[i]
            self.assertEqual((e.kind, e.selector, e.parameter, e.x, e.y),
                             tuple(row[k] for k in ("type", "id", "subtype", "x", "y")))
            self.assertFalse(any(v["Properties"].get("origin") == {"x": str(e.x), "y": str(e.y)}
                                 for v in entities))


if __name__ == "__main__":
    unittest.main()
