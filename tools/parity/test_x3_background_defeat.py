"""X3 USA. Background, introductory and room-boss defeat branches.

Use original initializers, synthetic late-combat state and one pellet. Run the
body in the ordinary or gated enemy pass with the other actor slots disabled.
Use the independently measured worker status sequence. No media is emitted.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import Probe
from test_x3_banks13_3f import press_core
from test_x3_boss_defeat import BODY, advance, pack_first, player_visit
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_bank01_pickups import foreground


# Stage ID, camera, initializer and origin at contact. Press uses the core
# fixture with its two initial updates and HP fill rather than an inner entry.
SCENES = {
    0x5A: (10, 5632, 1536, None, 5840, 1600),
    0x4A: (11, 4480, 456, 0x3CB666, 4608, 536),
    0x5D: (10, 5632, 1792, 0x058E5F, 5788, 1930),
    0x50: (0, 6784, 256, 0x02E81B, 6912, 315),
    0x42: (4, 4352, 1280, 0x3DF8D6, 4480, 1392),
}


def prepare_body(image, actor, *, hp=1):
    stage, cx, cy, init, x, y = SCENES[actor]
    if actor == 0x5A:
        p = press_core(image)
    elif actor == 0x50:
        p = foreground(image, stage, stage)
        p.d = BODY
    else:
        p = Probe(image, db=6, d=BODY)
    for a, value in ((0x1FAE, stage), (0x1E5D, cx), (0x1E60, cy), (BODY + 10, actor)):
        p.put(a, value, 2)
    p.put(0x1FB2, 1)  # Native command suppression at $00:84D2.
    p.put(BODY, 1)
    if init:
        p.run(init, limit=6000)
    if actor == 0x5A:
        p.d = 0
        spec = layouts.GAMES["X3"]
        row = layouts.pointer_rows(image, spec)[10]
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, False, descriptors=False)
        layouts.run_layer(image, spec, layer, False, probe_factory=lambda image, db: p)
        p.p |= 0x30
        p.d, p.x, p.y = BODY, 0, 12
        p.put(0x09C2, row[4], 3)
        p.put(0x09C5, row[3], 3)
        # Replay the fill-exit patch on the freshly loaded foreground.
        p.put(0xA6, 0, 2)
        p.run(0x13CF6B, limit=4000)
        p.put(0xA6, 0, 2)
        p.put(0x50, 0, 2)  # Prior scene task retired before the supplied late fight.
    elif actor == 0x5D:
        p.run(0x058EFB)
        p.put(0xC1, 0x1313, 2)
    elif actor == 0x4A:
        p.put(BODY + 47, 1)
    elif actor == 0x50:
        p.put(0x1E9D, 128, 2)
        p.put(0xC1, 0x1313, 2)
        p.put(BODY + 60, x, 2)
        p.put(BODY + 30, 16)
        p.run(0x02E9AB)
    elif actor == 0x42:
        p.put(0xC1, 0x1313, 2)
        p.put(BODY + 57, 0xFF)
        p.run(0x3DF957)
        p.put(BODY + 60, 1)
    # Leave the body in a late fight phase. Suppress independent actors.
    for other in range(BODY + 64, 0x10D8, 64):
        p.put(other, 0, 2)
    for a, value in ((BODY + 1, 0x0C02 if actor == 0x50 else 2), (BODY + 5, x), (BODY + 8, y),
                     (0x09D8, 0x0201), (0x09DD, x - 96), (0x09E0, y),
                     (0x09F8, 0xB404), (0x10D8, 0x0201), (0x10F2, 0x0600), (0x10F8, 0xB7FB),
                     (0x1F1F, BODY), (0x1E5D, cx), (0x1E60, cy), (0x1FAE, stage)):
        p.put(a, value, 2)
    for a, value in ((BODY + 3, 0), (BODY + 14, 1), (BODY + 39, hp), (BODY + 57, 16),
                     (0x09FF, 16), (0x10E9, 0x44), (0x1F57, p.byte(BODY + 40)),
                     (0xD2, 4), (0x0A7B, 0)):
        p.put(a, value)
    box = 0x060000 | p.word(BODY + 32)
    for offset, center in enumerate((x, y)):
        delta = (p.byte(box + offset) ^ 128) - 128
        p.put(0x10DD + 3 * offset, center + delta, 2)
    p.d = 0
    return p


def background_timeline(image, actor, *, inspect=None):
    """Collect visits from the t=0 pellet to the retirement of this body.

    A positive stage result is sampled after the actor pass. As in the eight
    Maverick cases, only a pending player request and the first two victory
    visits invoke the player. A final optional callback receives the probe
    immediately after retirement for a separate continuation test.
    """
    p = prepare_body(image, actor)
    result = dict(moving=[], bursts=[], masks=[], submissions=[], calls=[],
                  controls=[], states=[], events=[], image=None)
    phases = dict(PALETTE_PHASES)
    posted = None
    last = None
    for t in range(1001):
        if posted and t - posted in phases:
            p.put(0x58, phases[t - posted])
        if p.byte(0x0A7B) & 128:
            result["controls"].append((t, p.byte(0x0A7B), player_visit(p)))
        advance(p, t)
        if t == 0:
            if not (0x04CF5C in p.trace and p.byte(0x10D9) == 6 and p.byte(BODY + 1) == 4):
                raise AssertionError("Expected a lethal buster hit")
            result["scan"] = (p.byte(BODY + 39), p.byte(BODY + 40),
                              p.trace.index(0x02D636) < p.trace.index(0x04CB74),
                              0x04B967 in p.trace[p.trace.index(0x04CF5C):])
        if 0x3FE21B in p.trace:
            if (p.word(0x50), p.word(0x52)) != (0x0101, 0x96F6):
                raise AssertionError("Wrong palette task")
            posted = t
            result["post"] = t
        if 0x3FE303 in p.trace:
            result["moving"].append(t)
        if 0x3FE38F in p.trace:
            result["bursts"].append(t)
        if 0x02D636 in p.trace:
            result["calls"].append((t, p.trace.count(0x02D636), p.trace.count(0x02D68E)))
        if any(a & 65535 in (0xC1, 0xC2) for a, v in p.writes):
            result["masks"].append((t, p.word(0xC1)))
        if p.byte(0xEC):
            if p.byte(0xEC) != 1 or p.word(0x0800) != BODY:
                raise AssertionError("Extra submission")
            result["submissions"].append(t)
        elif any(p.byte(i) for i in (0xE8, 0xE9, 0xEA, 0xEB, 0xED)):
            raise AssertionError("Unexpected queue")
        status = (p.byte(BODY + 1), p.word(BODY + 2), p.word(BODY + 58),
                  p.byte(BODY + 52), p.word(0x1F1F))
        if status != last:
            result["states"].append((t, *status, p.byte(BODY + 57)))
            last = status
        for site in (0x3FE1E5, 0x3FE2BA, 0x3FE23D, 0x3FE25F, 0x3FE28B):
            if site in p.trace:
                result["events"].append((t, site))
        if t == 0 and p.byte(0xEC):
            result["image"] = (p.byte(BODY + 22), p.byte(BODY + 23) & 127, pack_first(p))
        if not p.byte(BODY):
            if inspect is not None:
                inspect(p)
            result["end"] = (t, p.byte(0x58), p.byte(BODY + 52), p.byte(0x1F36), p.byte(0x1FAF))
            result["gates"] = (p.byte(0x1F45), p.byte(0x1F4F), p.byte(0x1F27), p.byte(0x1F2B))
            break
    else:
        raise AssertionError("Body failed to retire")
    if p.byte(0x1F36) == 1:
        p.d = 0
        p.run(0x009C5D)
        request = player_visit(p)
        if 0x0481E1 not in p.trace or 0x049D12 in p.trace:
            raise AssertionError("The request must precede substate zero")
        dispatch = player_visit(p)
        if 0x049D12 not in p.trace:
            raise AssertionError("Expected victory substate zero")
        result["player"] = (p.byte(0xD2), p.word(0xD6), t + 1, request, t + 2, dispatch)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3BackgroundDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_shared(self, r, post, *, early=False, intro=False):
        self.assertEqual(r["post"], post)
        expected = [(post - 61, 0x3FE1E5), (post - 1, 0x3FE2BA), (post + 489, 0x3FE23D)]
        if not early:
            expected += [(post + 521, 0x3FE25F), (post + 581, 0x3FE28B)]
        self.assertEqual(r["events"], expected)
        self.assertEqual(r["moving"], [] if intro else list(range((post + 4) & ~3, post + 247, 4)))
        self.assertEqual(r["bursts"], [post + t for t in (*range(1, 65, 16), *range(65, 163, 14),
                                                        *range(163, 247, 12), *range(247, 488, 10))])

    def check_published_masks(self, entries):
        # Execute only the two mask stores from the reset-copied NMI path.
        # A later HDMA program, if active, can override either layer mask.
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        for t, pair in entries:
            p.put(0xC1, pair, 2)
            p.run(0x7E2334)
            self.assertEqual(p.writes, [(0x06212C, pair & 255), (0x06212D, pair >> 8)], t)

    def test_press_and_kurageil_toggle_bg2_without_enqueuing_a_body(self):
        for actor, row, initial, fortress in ((0x5A, 27, 0x1313, 1), (0x4A, 26, 0x1317, 2)):
            with self.subTest(actor=actor):
                r = background_timeline(self.image, actor)
                self.check_shared(r, 93)
                self.assertEqual(r["scan"], (128, row, True, False))
                self.assertEqual(r["controls"], [(1, 158, 0x041E), (33, 152, 24), (93, 158, 0x041E)])
                self.assertIsNone(r["image"])
                self.assertFalse(r["submissions"])
                self.assertEqual(r["calls"], [(t, 1, 1) for t in range(32)] + [(t, 2, 2) for t in range(32, 582)])
                hidden = initial & ~0x0202
                self.assertEqual(r["masks"], [(t, hidden if t % 2 else initial) for t in range(582)] +
                                 [(t, hidden) for t in range(582, 674)])
                self.check_published_masks(r["masks"])
                self.assertEqual(r["end"], (675, 255, 255, 1, fortress))
                self.assertEqual(r["player"], (8, 480, 676, 26, 677, 0x041A))

    def test_press_lethal_guard_and_next_visit_floor_patch(self):
        p = prepare_body(self.image, 0x5A)
        p.put(0xC1, 0x1717, 2)
        self.assertEqual(p.word(0x1FA9), 0x0404)
        surviving = deepcopy(p)
        surviving.put(BODY + 39, 2)
        advance(surviving, 0)
        self.assertEqual((surviving.byte(BODY + 39), surviving.byte(BODY + 55), surviving.byte(BODY + 1),
                          surviving.word(0x1FA9), surviving.word(0xC1)), (129, 60, 2, 0x0404, 0x1715))
        advance(p, 0)
        self.assertLess(p.trace.index(0x13C7ED), p.trace.index(0x13C81A))
        self.assertNotIn(0x13C809, p.trace)
        self.assertEqual((p.word(0x1FA9), p.word(0xC1), p.word(0xA6)), (0, 0x1313, 0))
        cells = range(0x7E6D82, 0x7E6D9E, 2)
        self.assertEqual([p.word(a) for a in cells], [0x2A9] + [0x2AA] * 12 + [0x2AF])
        advance(p, 1)
        self.assertLess(p.trace.index(0x02C411), p.trace.index(0x13CCE6))
        self.assertEqual([p.word(a) for a in cells], [0x2A] + [0x2B] * 12 + [0x2C])
        self.assertEqual((p.word(0x2C), p.word(0x2E), p.word(0xA6)), (5656, 1736, 120))
        self.assertEqual([(p.byte(a), p.word(a + 1), p.byte(a + 3)) for a in (0x7EF000, 0x7EF03C)],
                         [(128, 0x5302, 56), (128, 0x5322, 56)])

    def test_godkarmachine_takes_positive_marker_before_last_palette_step(self):
        r = background_timeline(self.image, 0x5D)
        self.check_shared(r, 94, early=True)
        self.assertEqual(r["scan"], (128, 20, True, False))
        self.assertEqual(r["image"], (0x69, 0, 0x10CCC4))
        self.assertEqual(r["submissions"], list(range(583)))
        self.assertEqual(r["controls"], [(1, 158, 0x041E), (34, 152, 24), (94, 158, 0x041E)])
        self.assertEqual([(t, outer, delay) for t, _, _, outer, _, _, delay in r["states"]],
                         [(0, 0, 15), (1, 2, 29), (30, 4, 0), (31, 6, 0), (32, 8, 0),
                          (33, 8, 0), (93, 8, 0), (94, 8, 0), (583, 10, 30), (613, 10, 0)])
        self.assertEqual(r["masks"], [(583, 0x1311)])
        self.check_published_masks(r["masks"])
        self.assertEqual(r["end"], (613, 5, 1, 1, 1))
        self.assertEqual(r["player"], (8, 480, 614, 26, 615, 0x041A))
        # At the assumed one-admission rate the task publishes FF after
        # t=614. No later worker call is made by this retired body.
        self.assertEqual(r["post"] + PALETTE_PHASES[-1][0] - 1, 614)
        self.assertEqual(r["gates"], (127, 127, 0, 0))

    def test_godkarmachine_explicitly_distinguishes_zero_positive_and_negative(self):
        for status in (0, 1, 2, 127, 128, 255):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 52, status)
            p.put(BODY + 58, 8)
            p.put(0xC1, 0x1313, 2)
            p.run(0x05925B)
            self.assertEqual((p.byte(BODY + 58), p.byte(BODY + 57)), (10, 30) if status else (8, 0))
            self.assertEqual(p.word(0xC1), 0x1311 if 0 < status < 128 else 0x1313)

    def test_maoh_suppresses_moving_requests_then_transfers_to_the_fixed_slot(self):
        state = []

        def inspect(p):
            state.append((p.byte(0x1FD3), p.word(0x0CC8), p.byte(0x0CCA), p.byte(0x0CD2)))

        r = background_timeline(self.image, 0x50, inspect=inspect)
        self.check_shared(r, 63, intro=True)
        self.assertEqual(r["scan"], (128, 16, True, False))
        self.assertEqual(r["image"], (0x45, 6, 0x0FB7B1))
        self.assertEqual(r["submissions"], list(range(552)))
        self.assertEqual(r["controls"], [(3, 152, 24), (63, 158, 0x041E)])
        self.assertEqual(r["states"][-2], (644, 4, 4, 1024, 255, 0, 250))
        self.assertEqual(r["end"], (894, 255, 255, 0, 0))
        self.assertEqual(state, [(1, 0x06FF, 0, 1)])
        self.assertNotIn("player", r)

    def test_hotareeca_left_and_right_select_different_script_images_after_the_hit(self):
        for dx, branch, index, pointer in ((-96, 0x3DFC2C, 11, 0x0ECA2E), (96, 0x3DFC28, 10, 0x0EC9A1)):
            with self.subTest(player_dx=dx):
                p = prepare_body(self.image, 0x42)
                p.put(0x09DD, SCENES[0x42][4] + dx, 2)
                advance(p, 0)
                self.assertEqual((p.byte(0xEC), p.word(0x0800)), (1, BODY))
                self.assertEqual(p.trace.count(0x04B967), 2)
                order = [p.trace.index(pc) for pc in (0x02D636, 0x04B967, 0x04CF5C, branch)]
                order.append(p.trace.index(0x04B967, order[1] + 1))
                self.assertEqual(order, sorted(order))
                self.assertEqual((p.byte(BODY + 15), p.byte(BODY + 19)), (0x80, 12))
                self.assertEqual((p.byte(BODY + 22), p.byte(BODY + 23)), (0x23, 128 | index))
                self.assertEqual(pack_first(p), pointer)

    def test_hotareeca_new_image_is_read_through_the_old_queued_pointer(self):
        r = background_timeline(self.image, 0x42)
        self.check_shared(r, 93)
        self.assertEqual(r["scan"], (128, 26, True, True))
        self.assertEqual(r["image"], (0x23, 11, 0x0ECA2E))
        self.assertEqual(r["submissions"], list(range(582)))
        self.assertEqual(r["controls"], [(2, 158, 0x041E), (33, 152, 24), (93, 158, 0x041E)])
        self.assertEqual(r["end"], (675, 255, 255, 0, 0))
        self.assertEqual(r["gates"], (0, 0, 0, 0))
        self.assertNotIn("player", r)


if __name__ == "__main__":
    unittest.main()
