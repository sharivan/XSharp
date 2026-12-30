"""X2 USA stage twelve. Follow pads one, four and five with the default B jump.

Use the ordinary movement, camera, proximity, transfer and actor loops. Supply
the completed map state, task boundaries and video queue completion explicitly.
No controller timing relative to VBlank, video device or save medium is modelled.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_probe import Probe
from test_x2_bank01_pickups import foreground


def buttons(checkpoint, t):
    """Raw $A8 word. Restart t at zero for each first $D2=4 pass."""
    if t < 40:
        return 0
    if checkpoint == 0:
        return 0x0100 | (0x8000 if t >= 45 and t % 28 != 16 else 0)
    if checkpoint == 1:
        return 0x0200 | (0x8000 if t < 70 or 72 <= t < 99 or 165 <= t < 173 else 0)
    return 0


def drain(p):
    # Stand in for asynchronous consumption of presentation queues.
    for a in (0xE9, 0xEA, 0x9D3, 0x1F38, 0xA4, 0xA5, 0xA6, 0xA7):
        p.put(a, 0)


def wait(p):
    drain(p)
    if p.pc in (0x9F1A, 0x9F25):
        p.put(0x40 if p.pc == 0x9F1A else 0x50, 0)


def run(p, at=0x9785, *, stop=(), limit=30000):
    # Skip presentation tasks and audio command queues only. Keep the native
    # status-read loops, camera and spawn code. No writes patch instructions.
    hooks = dict.fromkeys((0xAFB6, 0x86CD, 0xB83A, 0xB347, 0xB350, 0x849D, 0x8457,
                           0x845C, 0x8465, 0x84FB, 0x8507), lambda c: None)
    hooks.update({0x815F: wait, 0x87AF: lambda c: c.put(0xB4, 0), 0x8619: lambda c: c.put(0xB4, 0x80)})
    native_write = p._write

    def watch(addr, v, bits):
        if addr == 0x700006:
            # Header $00:FFD8 declares zero SRAM. Observe this request only.
            p.requests.append((p.trace[-1], v & 65535, bits))
            return
        if addr & 65535 in (0x1F36, 0x1F40, 0x1F41, 0x1FB4, 0x1F18):
            p.keys.append((p.trace[-1], addr & 65535, v & ((1 << bits) - 1), bits))
        native_write(addr, v, bits)

    p._write = watch
    try:
        p.run(at, stop=stop, hooks=hooks, limit=limit)
    finally:
        del p._write


def play(p, raw=0):
    drain(p)
    p.put(0xA8, raw, 2)
    run(p)


def world(p):
    return tuple(p.word(a) for a in (0x09DD, 0x09E0, 0x1E5D, 0x1E60))


def select(image):
    # Only the foreground grid and collision/map references come from the
    # level decoder. Clear its helper stage value before exercising the cursor.
    p = foreground(image, 12)
    p.put(0x1FAD, 0)
    row = layouts.pointer_rows(image, layouts.GAMES['X2'])[12]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    for i in range(8):
        p.put(0x1FBA + 2 * i, 0xDC00, 2)
    p.put(0x1FAE, 3)
    p.put(0x1FD5, 18)
    p.keys, p.requests, p.selection = [], [], []
    for _ in range(40):
        run(p, 0xBC69)
    # Supply two confirmation decisions at the native latch handler. Map
    # animations and the interstitial scene are outside this experiment.
    p.d = 0x1E58
    for _ in range(2):
        run(p, 0xBF72)
        p.selection.append(tuple(p.byte(a) for a in (0x1E84, 0x1E81, 0x1EBF, 0x1FD5, 0x1FAD, 0x1E59)))
    p.d = 0
    p.put(0xD0, 2)
    run(p, 0x972A, limit=50000)
    return p


def start(p):
    # Split at JSR because the loader ends by jumping to the task wait.
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    for _ in range(180):
        run(p, stop={0x8465})
        p.put(0xB4, 15)
        if p.byte(0xD2) == 4:
            return
    raise AssertionError("The ready actor never cleared")


def transfer(p):
    # Start with the $0E written by $9932. No new selector, player coordinate,
    # camera, pad, marker, boss, height or stage value is supplied here.
    run(p, stop={0x9C5D}, limit=50000)
    erased = p.trace.count(0xDA65), p.word(0x1F40), p.byte(0x1FB4), p.byte(0x1FD9)
    run(p, 0x9D6E, stop={0x815F}, limit=80000)
    run(p, 0x9C60)
    scans = []
    for _ in range(9):
        run(p)
        scans.append((p.word(0x1E60), p.byte(0x1822), p.byte(0xD22)))
    for i in range(32):
        if i % 2 == 0:
            run(p, 0x85F7, stop={0x8612, 0x8618})
        play(p)
        if p.byte(0xD2) == 4:
            return erased, scans, world(p), p.byte(0x09CC), p.word(0x182C), p.word(0x1F40)
    raise AssertionError("The brightness worker never released gameplay")


def entry(p, n=4):
    """Reader height, BG3 VOFS, writer phase and private Y, shared Y, ordered PCs."""
    for _ in range(n):
        play(p)
        order = tuple(pc for pc in p.trace if pc in
                      (0x07C0BF, 0x07C0FC, 0x07C1A5, 0x07C1C9, 0x07C1CE, 0x02E389, 0x04D924, 0x04DA2D))
        yield p.word(0x182C), p.word(0xBF), p.byte(0x1839), p.word(0x1840), p.word(0x1F40), order


def rematch(image):
    """Run all ordinary stage visits once, keeping forks for the negative controls."""
    p = select(image)
    start(p)
    p.origin = world(p)
    p.touches, p.handoffs, p.creations = [], [], []
    forks = {}
    flags = (0x2AF06E, 0x2AF084, 0x2AF0A0, 0x2AF0DB, 0x2AF0E0, 0x9932)
    for checkpoint, selector, slot in ((0, 1, 0x1518), (1, 4, 0x15D8)):
        for t in range(450):
            if checkpoint == 1 and t in (40, 63, 182):
                forks[t] = deepcopy(p)
            play(p, buttons(checkpoint, t))
            if 0x2AF185 in p.trace:
                p.creations.append((checkpoint, t, p.trace.count(0x2AF1AB), p.word(slot + 10),
                                    p.word(slot + 5), p.word(slot + 8)))
            hit = tuple(pc for pc in p.trace if pc in flags)
            if hit:
                p.touches.append((t, p.byte(slot + 2), *world(p)[:2], p.byte(0x1FB4), p.byte(0x1F36), hit))
            if p.byte(0xD2) != 4:
                break
        if (p.byte(0xD2), p.byte(0x1FB4)) != (14, selector):
            raise AssertionError(f"Missed selector {selector} at t={t}")
        if selector == 4:
            forks['request'] = deepcopy(p)
        p.handoffs.append(transfer(p))
    forks['room'] = deepcopy(p)
    p.first = list(entry(p))
    return p, forks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2CrabRematch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_both_pads_from_stage_select_to_crab_release(self):
        self.route, self.forks = rematch(self.image)
        for check in (self.selector_and_both_player_controlled_pads,
                      self.hub_completion_mask_is_checked_at_marker_and_again_at_overlap,
                      self.checkpoint_four_scroll_admits_reader_then_body_before_writer_exists,
                      self.bubble_crab_first_publication_is_read_one_visit_later,
                      self.pretransfer_equal_low_byte_does_not_survive_work_clear,
                      self.captured_room_drop_and_release_clock,
                      self.fifth_pad_clears_the_weapon_and_stag_waits_through_both_beam_steps,
                      self.charged_burner_releases_on_the_first_wait_visit,
                      self.water_and_fight_survive_the_start_of_the_player_death_task):
            with self.subTest(check=check.__name__):
                check()

    def charged_burner_releases_on_the_first_wait_visit(self):
        # Keep the player, height, original pad and collision scan from the hub.
        # Supply only an armed $10 release at $08:98CD on either side of landing.
        player, shot = 0x09D8, 0x10D8
        for launch, touch, action, y in ((71, 76, 0x5E, 922), (78, 81, 0x5C, 927)):
            p = deepcopy(self.forks[40])
            for t in range(40, touch + 3):
                if t == launch:
                    p.put(player + 0x33, 0x10)
                    p.put(player + 0x67, 2)
                    p.put(0x1FC8, 0xDC00, 2)
                    p.put(player + 0x59, 4)
                    p.put(player + 0x3B, 0)
                    p.d = player
                    p.run(0x0898CD, stop={0x0898DC}, limit=5700)
                    self.assertEqual(0x17, p.word(shot + 10))
                    p.d = 0
                play(p, 0x0200 | (0x8000 if 57 <= t < 63 else 0))
                if t == touch:
                    self.assertLess(p.trace.index(0x02B0B9), p.trace.index(0x2AF06E))
                    self.assertEqual((action, 0x9E, 0x0201, 440, 922),
                                     (p.byte(0x09DA), p.byte(0x0A7B), p.word(shot), *world(p)[:2]))
                elif t == touch + 1:
                    self.assertLess(p.trace.index(0x08A757), p.trace.index(0x02B0BE))
                    self.assertEqual((0x021E, 0x0A01, 10, 1, 440, y),
                                     (p.word(0x09DA), p.word(shot), p.byte(shot + 48), p.byte(0x0A0D), *world(p)[:2]))
                elif t == touch + 2:
                    self.assertIn(0x02B102, p.trace)
                    self.assertEqual((0x041E if y == 927 else 0x021E, 0, 0),
                                     (p.word(0x09DA), p.word(shot), p.byte(0x0A0D)))

    def fifth_pad_clears_the_weapon_and_stag_waits_through_both_beam_steps(self):
        p = deepcopy(self.forks[40])
        p.put(0x0A0B, 4)
        for t in range(40, 137):
            play(p, 0x0200 | (0x8000 if 57 <= t < 63 else 0))
            self.assertEqual((p.byte(0xD2), p.byte(0x0A0B)), (4 if t < 136 else 14, 4))
        self.assertEqual(p.byte(0x1FB4), 5)
        self.assertEqual(transfer(p)[2], (1328, 1024, 1280, 1024))
        self.assertEqual(p.byte(0x0A0B), 0)
        entry_commands = []
        for t in range(302):
            play(p)
            if 0x04BEE2 in p.trace or 0x04C081 in p.trace:
                entry_commands.append((t, 0x04BEE2 in p.trace))
            if t < 64:
                self.assertIn(0x04BEBB, p.trace)
                self.assertEqual((p.byte(0x09DA), p.byte(0xA46), p.word(0xD1A)), (0x22, 0, 0))
            if t in (63, 64, 65):
                self.assertEqual(world(p), (1328, 1455, 1280, 1280))
            if t == 64:
                self.assertEqual((p.byte(0x09DA), p.byte(0xA46), p.word(0xD1A)), (0, 128, 2))
            if t == 65:
                self.assertEqual((p.word(0xD1A), p.word(0xD1D), p.word(0xD20)), (0x204, 1328, 1327))
            if t == 122:
                self.assertEqual((p.word(0xD1A), p.word(0xD1D), p.word(0xD20)), (0x604, 1412, 1447))
        self.assertEqual(entry_commands, [(64, True), (301, False)])
        self.assertEqual((p.byte(0xD3F), p.byte(0xA46)), (32, 0))

    def water_and_fight_survive_the_start_of_the_player_death_task(self):
        p = deepcopy(self.forks['room'])
        play(p)
        self.assertIn(0x07C0E6, p.trace)
        p = self.released
        self.assertIn(0x07C28E, p.trace)
        p.put(0x09FF, 0)
        heights = []
        for _ in range(100):
            play(p)
            self.assertEqual((p.byte(0xD2), p.byte(0xD18), p.byte(0xD22), p.byte(0xD3F)), (6, 1, 30, 32))
            self.assertEqual(world(p)[2:], (256, 1024))
            heights.append(p.word(0x1F40))
        self.assertEqual(heights[0], 1136)
        self.assertTrue(1136 < heights[-1] <= 1168)
        self.assertTrue(all(y <= next_y <= y + 1 for y, next_y in zip(heights, heights[1:])))

    def selector_and_both_player_controlled_pads(self):
        p = self.route
        self.assertEqual(p.selection, [(8, 63, 255, 18, 0, 6), (8, 63, 255, 63, 12, 12)])
        self.assertEqual(p.origin, (128, 768, 0, 768))
        self.assertEqual(p.creations, [(0, 254, 1, 0x010D, 200, 410), (1, 63, 2, 0x040D, 344, 890)])
        snap, floor, wait2, send = (0x2AF06E,), (0x2AF084,), (0x2AF0A0,), (0x2AF0DB, 0x2AF0E0, 0x9932)
        self.assertEqual(p.touches, [
            (344, 2, 200, 410, 0, 0, snap), (346, 4, 200, 415, 0, 0, floor),
            (370, 6, 223, 415, 0, 0, wait2), (394, 6, 224, 415, 1, 128, send),
            (182, 2, 344, 890, 1, 0, snap), (191, 4, 344, 895, 1, 0, floor),
            (215, 6, 367, 895, 1, 0, wait2), (239, 6, 368, 895, 4, 128, send),
        ])
        self.assertEqual(read(self.image, 0xFFD8, 1), bytes(1))
        self.assertEqual([(pc, bits) for pc, _, bits in p.requests], [(0x985F, 16), (0x9CA3, 16), (0x9CA3, 16)])
        self.assertEqual([v for pc, a, v, _ in p.keys if pc == 0x9D7E and a == 0x1F18], [0, 0, 4])

    def hub_completion_mask_is_checked_at_marker_and_again_at_overlap(self):
        marker = self.forks[63]
        self.assertEqual(world(marker), (479, 889, 351, 784))
        self.assertEqual((marker.word(0x1822), marker.word(0x1842)), (0x0340, 0x0440))
        self.assertEqual(marker.byte(0x06E69C), 4)
        for mask in (0, 1, 4):
            p = deepcopy(marker)
            p.put(0x1FD9, mask)
            play(p, buttons(1, 63))
            self.assertEqual(p.trace.count(0x2AF185), 2)
            self.assertEqual(p.trace.count(0x2AF1AB), 1 if mask == 4 else 2)
            self.assertEqual(0x2AF19F in p.trace, mask == 4)
            self.assertEqual((p.word(0x15B2), p.word(0x15E2)), (0x030D, 0 if mask == 4 else 0x040D))
        for mask, busy in ((0, 0), (1, 0), (4, 0), (0, 1)):
            p = deepcopy(self.forks[182])
            self.assertEqual((world(p), p.word(0x15E2), p.word(0x15F8)), ((353, 891, 256, 783), 0x040D, 0xE696))
            p.put(0x1FD9, mask)
            p.put(0x0A60, busy)
            play(p, buttons(1, 182))
            accepted = not busy and mask != 4
            self.assertEqual(0x2AF06E in p.trace, accepted)
            self.assertEqual(p.byte(0x15DA), 2 if accepted else 0)

    def checkpoint_four_scroll_admits_reader_then_body_before_writer_exists(self):
        hub, room = self.route.handoffs
        self.assertEqual(hub[0], (2767, 0, 1, 0))
        self.assertEqual(hub[2:], ((512, 768, 384, 768), 139, 0, 0))
        self.assertEqual(room[0], (2767, 0, 4, 0))
        self.assertEqual(room[1], [(min(1024, 768 + 32 * i), 0x20 if i >= 4 else 0, 0x1E if i >= 5 else 0)
                                   for i in range(1, 10)])
        self.assertEqual(room[2:], ((304, 1088, 256, 1024), 123, 626, 0))
        p = self.forks["room"]
        self.assertEqual((p.byte(0x1F18), p.byte(0x1F39), p.byte(0x1FBD), p.byte(0x9FF)), (4, 1, 0xDC, 16))
        self.assertEqual((p.word(0x181D), p.word(0x1820), p.byte(0x1819)), (384, 1152, 2))
        self.assertEqual((p.word(0xD1D), p.word(0xD20), p.word(0xD19), p.byte(0x1838)), (384, 1175, 0, 0))

    def bubble_crab_first_publication_is_read_one_visit_later(self):
        p = self.route
        step = (0x07C1CE, 0x02E389, 0x04D924, 0x04DA2D)
        self.assertEqual(p.first, [
            (626, 8, 0, 0, 0, (0x07C0BF, 0x02E389)),
            (626, 8, 4, 1264, 0, (0x07C0FC, 0x07C1A5, 0x07C1C9, 0x02E389, 0x04D924)),
            (626, 8, 4, 1263, 1263, step),
            (1263, 0xFF11, 4, 1262, 1262, step),
        ])
        self.assertEqual((p.word(0x0D62), p.word(0x1842)), (0x021E, 0x041C))
        self.assertEqual((p.word(0x0D49), p.word(0x0D8B)), (0x0D58, 0x0D18))
        start = p.keys.index((0x976C, 0x1FB4, 0, 8))
        work = [row for row in p.keys[start:] if row[1] != 0x1F18]
        edges = []
        for selector in (1, 4):
            edges.extend([(0x2AF0DB, 0x1FB4, selector, 8), (0x2AF0E0, 0x1F36, 128, 8),
                          (0xDA65, 0x1F36, 0, 16), (0xDA65, 0x1F40, 0, 16)])
        self.assertEqual(work, [(0x976C, 0x1FB4, 0, 8)] + edges
                         + [(0x04DA2D, 0x1F40, h, 16) for h in (1263, 1262)])

    def pretransfer_equal_low_byte_does_not_survive_work_clear(self):
        for value in (1136, 1392):
            p = deepcopy(self.forks["request"])
            self.assertEqual((p.byte(0xD2), p.word(0x1F40)), (14, 0))
            p.put(0x1F40, value, 2)
            self.assertEqual(transfer(p), self.route.handoffs[1])
            self.assertEqual(list(entry(p)), self.route.first)
            # Positive control after the real clear. The producer still sees a
            # matching low byte and enters a hold if supplied only at this point.
            p = deepcopy(self.forks["room"])
            p.put(0x1F40, value, 2)
            rows = list(entry(p, 3))
            self.assertEqual(rows[-1][2:5], (2, 1264, value))
            self.assertNotIn(0x04DA2D, rows[-1][-1])

    def test_nonrematch_checks_clear_and_requests_stage_load_before_polling(self):
        for stage, flag, announce in ((3, 64, 1), (3, 0, 1), (12, 64, 1), (12, 64, 0)):
            p = Probe(self.image, d=0xD18, db=6)
            for a, v in ((0xD18, 1), (0xD22, 30), (0x1FAD, stage), (0x1FBD, flag),
                         (0x1F39, announce), (0x9FF, 16), (0xC1, 0xFF)):
                p.put(a, v)
            commands = []
            hooks = dict.fromkeys((0x849D, 0x8457), lambda c: commands.append(c.a & 255))
            p.run(0x07C09D, stop={0x07CA51, 0xAD18}, hooks=hooks)
            if stage == 3 and flag:
                self.assertEqual((p.pc, p.byte(0xC1), p.byte(0xD1A), commands), (0x07CA51, 255, 0, []))
                continue
            self.assertEqual((p.pc, p.byte(0x1F18)), (0xAD18, 1) if stage == 3 else (0x07C0FB, 0))
            self.assertEqual((p.byte(0xC1), p.byte(0xD1A), p.byte(0xA7B)), (0xFD, 2, 0x9E))
            self.assertEqual(commands, [0x5D, 0x27] if announce else [0x5D])
            p.put(0x40, 1)
            p.run(0x07C09D)
            self.assertNotIn(0x00DA22, p.trace)
            p.put(0x40, 0)
            # Stress high camera bits and confirm both fractions survive.
            for a, v in ((0x1E5D, 0xE112), (0x1E60, 0xE40F)):
                p.put(a, v, 2)
            p.put(0xD1C, 123)
            p.put(0xD1F, 156)
            p.run(0x07C09D, limit=1200)
            self.assertEqual((p.word(0xD1A), p.word(0xD38), p.byte(0xD4C)), (0x204, 0xC644, 20))
            self.assertEqual((p.byte(0xD1C), p.word(0xD1D), p.byte(0xD1F), p.word(0xD20)),
                             (123, 464, 156, 1088 if stage == 12 else 1024))
            self.assertEqual((p.word(0x1F1F), p.word(0xD49)), (0xD18, 0xD58))

    def test_contact_only_lands_after_timer_is_already_zero(self):
        for timer, floor, expected in ((1, 4, 2), (0, 4, 4), (0, 1, 2)):
            p = Probe(self.image, d=0xD18, db=6)
            p.put(0xD1B, 2)
            p.put(0xD4C, timer)
            p.put(0xD4F, 96)
            p.run(0x07C1CE, hooks={0x08CD5E: lambda c: c.put(0xD43, floor),
                                   0x08C690: lambda c: None, 0x08C673: lambda c: None})
            self.assertEqual((p.byte(0xD4C), p.byte(0xD1B)), (0, expected))
            self.assertEqual(p.word(0xD34), 0 if expected == 4 else 0xFFA0)

    def test_final_release_without_command_returns_wide(self):
        p = Probe(self.image, d=0xD18, db=6)
        p.put(0xD4C, 1)
        p.put(0xD3F, 0xA0)
        p.put(0x1E5D, 0xFFF9, 2)
        p.run(0x07C25A)
        self.assertNotIn(0x8457, p.trace)
        self.assertEqual((p.word(0xD19), p.word(0xD4D), p.byte(0xA7B), p.m, p.ix), (2, 9, 128, 16, 8))

    def captured_room_drop_and_release_clock(self):
        p = deepcopy(self.route)
        marks, hp = [], []
        for t in range(4, 315):
            play(p)
            if t in (129, 130):
                self.assertEqual((p.word(0x1F40), p.byte(0x1839)), (1136, 4 if t == 129 else 2))
            if 0x07C26D in p.trace:
                self.assertEqual([pc for pc in p.trace if pc in (0x07C26D, 0xD745, 0xD79B)],
                                 [0x07C26D, 0xD745, 0xD79B])
                hp.append((t, [v for a, v in p.writes if a & 65535 == 0xD3F], p.byte(0xD3F)))
            if any(pc in p.trace for pc in (0x07C1E4, 0x07C201, 0x07C214, 0x07C249, 0x07C276)):
                if 0x07C249 not in p.trace or p.byte(0xD1B) == 10:
                    marks.append((t, p.byte(0xD1B), p.word(0xD20), p.byte(0xD4C)))
            if p.byte(0xD19) == 2:
                break
        self.released = p
        self.assertEqual(marks, [(25, 4, 1199, 0), (50, 6, 1199, 0), (166, 8, 1199, 80),
                                 (246, 10, 1199, 2), (312, 0, 1199, 2)])
        self.assertEqual(hp, [(246 + 2 * n, [0x80 | n, 0x80 | n, n], n) for n in range(1, 33)])
        self.assertEqual((p.word(0xD19), p.word(0xD4D), p.byte(0xA7B), p.byte(0xA46)), (2, 272, 128, 0))


if __name__ == "__main__":
    unittest.main()
