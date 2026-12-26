"""X2 USA Wire Sponge entry and guard probes.

This controller comparison explicitly schedules the body before the hook.
The game loop schedules main projectiles first at $00:CED4. A hook spawned
by a body waits until the next main-projectile scan there.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
HOOK = 0x1318
LINK = 0x1818
SIGNAL = 0x7FCD91
COUNT = 0x7FCD90


def combat(image, player_x=150, seed=11):
    """Same integral coordinates as WireSpongeHookTests.Ready, all terrain clear."""
    p = Probe(image, d=BODY, db=6)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x23)
    p.run(0xDA22)
    for offset, value in ((5, 208), (8, 160), (32, 0xC989)):
        p.put(BODY + offset, value, 2)
    for offset, value in ((39, 32), (40, 9), (38, 5), (18, 4)):
        p.put(BODY + offset, value)
    p.put(0x1FAD, 2)
    p.put(0x09DD, player_x, 2)
    p.put(0x09E0, 10, 2)
    p.put(0x09FF, 16)
    p.put(0x09D6, seed, 2)
    p.put(0x09C2, 0x7F0000, 3)
    p.a = 0
    p.run(0x08C690)
    return p


def clear_queues(p):
    for addr in (0xE7, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xA4, 0x9D3, 0x1F69):
        p.put(addr, 0)


def visit(p, tick, commands=None):
    """One pass in body, main projectile and small effect order."""
    clear_queues(p)
    p.put(0x09CC, tick & 255)
    trace = []

    def log(c):
        if commands is not None:
            commands.append((tick, c.trace[-1], c.a & 255))

    for pc in (0xD1C1, 0xD15A, 0xD008):
        p.d = 0
        p.run(pc, limit=5500, hooks={0x849D: log, 0x8457: log})
        trace.extend(p.trace)
    return trace


def entry_hook_samples(image):
    """Match EntryWaitsForLastLinkThenReleasesLandingOnlyBeyondFortyOnePixels.

    Time zero is the hook's snap visit. Corrected floor Y=159 and an early
    landing marker are supplied as in the controller test. Hold the body
    between that marker and snap, and after consuming the acknowledgement.
    """
    p = combat(image)
    p.put(BODY + 1, 0)
    p.put(BODY + 2, 2)

    def floor(c):
        c.put(BODY + 43, 4)
        c.put(BODY + 8, 159, 2)

    samples = {}
    for t in range(174):
        clear_queues(p)
        if t < 69 or t == 94:
            p.d = 0
            if t == 68:
                p.put(BODY + 15, 0x40)
            p.run(0xD1C1, hooks={0x08CD5E: floor} if t == 67 else {}, limit=4000)
        p.d = 0
        p.run(0xD15A, limit=2000)
        if t == 93 and (0x03D9E6 not in p.trace or 0x03DA01 not in p.trace or 0x03DA02 in p.trace):
            raise ValueError("Expected snap to return before the first decrement")
        if t >= 91:
            samples[t - 93] = dict(
                phase=p.byte(HOOK + 1), timer=p.byte(HOOK + 58), x=p.word(HOOK + 5), y=p.word(HOOK + 8),
                snapped=0x03D9D5 in p.trace, draw=0x00D859 in p.trace, removed=not p.byte(HOOK),
            )
    return samples


def guard_link_samples(image, player_x=150):
    """Guard cast n=0 through n=41. X positions are in pixels, None if retired.

    The body starts in Choose, with all ten small slots available. The script
    itself supplies the cast marker. No hook, link, clock or signal is forced.
    """
    p = combat(image, player_x)
    samples = {}
    for t in range(1, 186):
        trace = visit(p, t)
        if 0x03EE3D in trace or 0x03EE4F in trace:
            raise ValueError("Unexpected guard wait path")
        if t < 144:
            continue
        links = tuple(p.word(a + 5) if p.byte(a) else None for a in range(LINK, LINK + 320, 32))
        samples[t - 144] = dict(
            hook=p.word(HOOK + 5) if p.byte(HOOK) else None,
            extension=p.byte(COUNT), signal=p.byte(SIGNAL), links=links,
            body=p.word(BODY + 2), returning=trace.count(0x03EE60),
        )
    return samples


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03Wire(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_guard_cast_reverses_all_ten_links_without_an_ordinal_wait(self):
        samples = guard_link_samples(self.image)
        self.assertEqual(set(samples), set(range(42)))
        for n, row in samples.items():
            if n <= 20:
                elapsed = min(n, 19)
                hook = 174 - 7 * elapsed
                extension = 10 - (n + 1) // 2
                links = tuple(182 - 7 * max(0, elapsed - (19 - 2 * i)) for i in range(10))
                returning = 0
            else:
                hook = 41 + 7 * min(19, n - 20) if n <= 40 else None
                extension = (n - 19) // 2
                links = tuple(182 - 14 * i + 7 * (n - 20) if n < 23 + 2 * i else None for i in range(10))
                returning = sum(n <= 23 + 2 * i for i in range(10))
            self.assertEqual(row, dict(hook=hook, extension=extension, signal=int(n >= 20) + int(n >= 40),
                                       links=links, body=0x0606 if n < 41 else 0, returning=returning), n)

    def test_both_original_rooms_from_entry_to_guard_termination(self):
        events = decode_directory(self.image, DIRECTORIES["X2"])
        for stage, index, left, top, x, y, land, count, release, turn in (
            (2, 107, 6144, 0, 6352, 166, 83, 254, 270, 20),
            (12, 19, 768, 1024, 960, 1174, 75, 255, 262, 17),
        ):
            p = foreground(self.image, stage)
            event = events[stage][2][index]
            self.assertEqual((event.kind, event.selector, event.parameter), (3, 0x23, 0))
            p.put(BODY, 1)
            p.put(BODY + 10, event.selector)
            p.put(BODY + 5, event.x, 2)
            p.put(BODY + 8, event.y, 2)
            p.put(0x1E5D, left, 2)
            p.put(0x1E60, top, 2)
            p.put(0x09DD, left, 2)
            p.put(0x09E0, top, 2)
            p.put(0x1F39, 1)
            commands, changes = [], []
            previous = None
            for t in range(release + 1):
                if t == 1:
                    p.put(0x40, 0)  # Treat the loader as complete on the next visit.
                trace = visit(p, t, commands)
                pair = p.byte(BODY + 1), p.byte(BODY + 3)
                if pair != previous:
                    changes.append((t, *pair))
                    previous = pair
                if t == 0:
                    self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)),
                                     (7, 0x0101, 0xAD38) if stage == 2 else (0, 0, 0))
                elif t == 1:
                    self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 51)), (x, top, 20))
                    self.assertEqual((p.word(BODY + 32), p.word(0x1F1F), p.byte(COUNT)), (0xC989, BODY, 11))
                    self.assertEqual((p.word(HOOK + 5), p.word(HOOK + 8)), (x + 6, (top - 32) & 65535))
                elif t <= land:
                    self.assertEqual(p.word(BODY + 8), y if t == land else top + 2 * (t - 1))
                    self.assertEqual(p.byte(COUNT), (11 - (t - 1) // 6) & 255)
                    self.assertEqual(p.byte(SIGNAL), int(t == land))
                if t == land + 22:
                    self.assertIn(0x03D9D5, trace)
                    self.assertEqual((p.word(HOOK + 8), p.byte(BODY + 15), p.byte(HOOK + 58)), (y, 128, 20))
                if t >= release - 66:
                    self.assertEqual(p.byte(BODY + 39) & 127, min(32, (t - release + 66) // 2))
            self.assertEqual(changes, [(0, 0, 0), (1, 0, 2), (land, 0, 4), (land + 17, 0, 6),
                                       (land + 23, 0, 8), (land + 43, 0, 10), (land + 103, 0, 12),
                                       (land + 121, 0, 14), (release, 2, 0)])
            self.assertEqual(commands, [(0, 0x049A58, 0x58), (0, 0x049A64, 0x27), (release, 0x049C7D, 0x1A)])
            self.assertEqual((p.byte(COUNT), p.byte(SIGNAL), p.word(BODY + 53)), (count, 1, left + 16))
            p.put(0x09DD, x - 58, 2)
            p.put(0x09D6, 11, 2)
            for k in range(1, 144 + 2 * turn + 2):
                trace = visit(p, release + k)
                n = k - 144
                self.assertNotIn(0x03EE4F, trace)
                if n == 0:
                    self.assertEqual((p.byte(COUNT), p.word(HOOK + 5)), (10, x - 34))
                if n == turn:
                    self.assertIn(0x03D7FD, trace)
                    self.assertEqual(0x08CB5C in trace, stage == 12)
                    self.assertEqual((p.byte(SIGNAL), p.word(HOOK + 5)), (1, x - 34 - 7 * (turn - 1)))
                    self.assertEqual(p.word(LINK + 9 * 32 + 5), x - 26 - 7 * (turn - 2))
                if n == turn + 1:
                    self.assertEqual(trace.count(0x03EE60), 10)
                    self.assertEqual(p.word(LINK + 9 * 32 + 5), x - 26 - 7 * (turn - 3))
                if n == 2 * turn:
                    self.assertEqual((p.word(HOOK + 5), p.byte(SIGNAL)), (x - 34, 2))
            self.assertEqual((p.word(BODY + 2), p.word(HOOK), p.word(LINK + 9 * 32)), (0, 0, 0))

    def test_entry_hook_consumes_twenty_holds_after_the_snap(self):
        rows = entry_hook_samples(self.image)
        self.assertEqual(set(rows), set(range(-2, 81)))
        for t, row in rows.items():
            phase = 4 if t < 0 else 6 if t < 20 else 8 if t < 80 else 0
            timer = 0 if t < 0 else 20 - t if t < 20 else 80 - t
            self.assertEqual(row, dict(phase=phase, timer=timer, x=214 if t < 0 else 208,
                                       y=130 + 6 * t if t < 0 else 159, snapped=t == 0,
                                       draw=t < 0 or 20 < t < 80, removed=t == 80), t)

    def test_guard_table_has_no_wait_between_reversal_and_retraction(self):
        words = tuple(int.from_bytes(read(self.image, 0x03EDBA + 2 * n, 2), "little") for n in range(4))
        self.assertEqual(words, (0xEDC2, 0xEE02, 0xEE19, 0xEE60))
        self.assertEqual(0xEDBA + 2 * len(words), words[0])
        for phase in (2, 4):
            for facing in (0, 64):
                for dx in (17, 18, 19):
                    p = combat(self.image)
                    p.d = LINK
                    p.put(BODY + 2, 6)
                    p.put(LINK, 1)
                    p.put(LINK + 2, BODY, 2)
                    p.put(LINK + 5, 208 + (dx if facing else -dx), 2)
                    p.put(LINK + 10, 0x021F, 2)
                    p.put(LINK + 12, 9)
                    p.put(LINK + 17, facing)
                    p.run(0x03ECBE)
                    self.assertEqual((p.byte(LINK + 1), p.word(LINK + 8)), (2, 153))
                    p.put(LINK + 1, phase)
                    p.put(SIGNAL, 1)
                    p.put(COUNT, 1)
                    p.run(0x03ECBE)
                    self.assertEqual((p.byte(LINK + 1), p.word(LINK + 26)), (6, 0xF900 if facing else 0x700))
                    self.assertNotIn(0x00D9E3, p.trace)
                    # Shift parent Y after the reversal. The live phase does not re-anchor.
                    p.put(BODY + 8, 187, 2)
                    p.run(0x03ECBE)
                    self.assertIn(0x03EE60, p.trace)
                    self.assertEqual((p.byte(LINK), p.word(LINK + 8)), (int(dx >= 18), 153))
                    delta = dx - 7 if dx >= 18 else dx
                    self.assertEqual(p.word(LINK + 5), 208 + (delta if facing else -delta))

    def test_isolated_ee3d_island_only_writes_eight_on_an_ordinal_match(self):
        # Direct entry measures the bytes in isolation. There is no corresponding
        # guard word in $03:EDBA, and the preceding routine returns at $03:EE3C.
        for index in (0, 9):
            p = combat(self.image)
            p.d = LINK
            p.put(BODY + 8, 187, 2)
            p.put(LINK, 0x0601, 2)
            p.put(LINK + 2, BODY, 2)
            p.put(LINK + 5, 182, 2)
            p.put(LINK + 12, index)
            p.put(COUNT, 9)
            p.run(0x03EE3D)
            self.assertEqual((p.byte(LINK + 1), p.word(LINK + 5), p.word(LINK + 8)),
                             (8 if index == 9 else 6, 182, 180))
            self.assertLess(p.trace.index(0x03F242), p.trace.index(0x03EE4F))
            self.assertIn(0x00D859, p.trace)

    def test_spin_setup_failure_and_guard_signal_precedence(self):
        for px in (150, 208, 266):
            for full in (False, True):
                p = combat(self.image, px)
                p.put(BODY + 2, 6)
                p.put(SIGNAL, 255)
                if full:
                    for addr in range(HOOK, 0x1518, 64):
                        p.put(addr, 0x100, 2)
                p.run(0x04A13F)
                self.assertEqual((p.byte(SIGNAL), p.byte(BODY + 17) & 64), (0, 64 if px > 208 else 0))
                self.assertEqual((p.word(BODY + 2), p.word(BODY + 51)), (0, 0) if full else (0x206, 1))
                if not full:
                    self.assertEqual((p.word(HOOK + 10), p.word(HOOK + 56)), (0x210, BODY))
                    self.assertIn(0x08C673, p.trace)
        for face, x, signal, state in ((0, 209, 255, 2), (64, 207, 255, 2),
                                       (0, 209, 0, 0), (64, 207, 1, 0),
                                       (0, 208, 0, 0x406), (64, 208, 2, 0x406)):
            p = combat(self.image, x)
            p.put(BODY + 17, face)
            p.put(BODY + 2, 0x0206, 2)
            p.put(BODY + 51, 119, 2)
            p.put(SIGNAL, signal)
            p.run(0x04A13F)
            self.assertEqual((p.word(BODY + 2), p.word(BODY + 51)), (state, 120 if state == 0x406 else 119))
            self.assertEqual(0x08C673 in p.trace, state == 0x406)

    def test_cast_marker_sets_owner_and_ordinals_for_available_slots(self):
        for facing in (0, 64):
            for free in (0, 1, 9, 10, 11):
                p = combat(self.image)
                p.put(BODY + 2, 0x0406, 2)
                p.put(BODY + 17, facing)
                p.put(BODY + 15, 64)
                p.put(COUNT, 7)
                for i in range(free, 40):
                    p.put(LINK + 32 * i, 0x100, 2)
                p.run(0x04A13F, limit=4000)
                length = min(10, free)
                self.assertEqual((p.word(BODY + 2), p.byte(COUNT), p.m, p.ix), (0x0606, length, 8, 8))
                self.assertEqual(p.trace.count(0x00DA97), length + int(free < 10))
                for i in range(length):
                    slot = LINK + 32 * i
                    self.assertEqual((p.word(slot + 10), p.byte(slot + 12), p.word(slot + 2),
                                      p.word(slot + 5)), (0x021F, i, BODY, 234 if facing else 182))

    def test_guard_word_counter_uses_n_after_comparison(self):
        for start, cast in ((118, False), (119, True), (120, True), (0x8076, True),
                            (0x8077, False), (0xFFFF, False)):
            p = combat(self.image)
            p.put(BODY + 2, 0x0206, 2)
            p.put(BODY + 51, start, 2)
            p.run(0x04A13F)
            self.assertEqual(p.word(BODY + 51), (start + 1) & 65535)
            self.assertEqual(p.byte(BODY + 3), 4 if cast else 2)

    def test_entry_gate_loader_and_camera_mask(self):
        for stage, cleared, enabled in ((2, 64, 1), (2, 0, 0), (12, 64, 0)):
            p = combat(self.image)
            p.put(BODY + 1, 0)
            p.put(0x1FAD, stage)
            p.put(0x1FC5, cleared)
            p.put(0x1F39, enabled)
            p.put(0x1E5D, 0xF2B1, 2)
            p.put(0x1E60, 0x83FE, 2)
            commands = []
            visit(p, 0, commands)
            if stage == 2 and cleared:
                self.assertEqual((p.word(BODY), p.byte(0x1FC5), p.byte(0x1F36), commands), (0, 255, 1, []))
                continue
            self.assertEqual(commands, [(0, 0x049A58, 0x58)])
            for pending in (1, 2):
                p.put(0x40, pending)
                visit(p, pending)
                self.assertEqual((p.word(BODY + 2), p.word(HOOK), p.word(LINK)), (2, 0, 0))
            p.put(0x40, 0)
            p.put(BODY + 61, 0xFF)
            for addr in range(COUNT, COUNT + 7):
                p.put(addr, 0x39)
            p.d = BODY
            p.run(0x049A29, limit=4000)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (0x12D0 if stage == 2 else 0x12C0, 0x300))
            self.assertEqual(span(p, COUNT, 7), bytes([11, 0, 0, 0, 0, 0, 0]))
            self.assertEqual([v for a, v in p.writes if a == BODY + 61], [0, 0])
            self.assertEqual((p.byte(BODY + 38), p.byte(BODY + 39), p.byte(BODY + 40)), (5, 0, 9))
            self.assertEqual((p.byte(BODY + 22), p.byte(BODY + 18), p.word(BODY + 28)), (62, 4, 0xFE00))

    def test_absent_entry_hook_keeps_the_previous_link_ordinal(self):
        for main_full, start, free, expected in (
            (False, 7, 12, 11), (True, 7, 12, 4), (True, 7, 2, 2), (True, 11, 12, 12),
        ):
            p = combat(self.image)
            p.put(BODY + 1, 0)
            p.put(BODY + 2, 2)
            p.put(COUNT, start)
            if main_full:
                for a in range(HOOK, 0x1518, 64):
                    p.put(a, 0x100, 2)
            for slot in range(LINK + 32 * free, 0x1D18, 32):
                p.put(slot, 0x100, 2)
            p.run(0x049A29, limit=6000)
            first = start if main_full else 0
            self.assertEqual(p.byte(COUNT), first + expected)
            actual = [p.byte(a + 12) for a in range(LINK, 0x1D18, 32) if p.byte(a)]
            self.assertEqual(actual, list(range(first, first + expected)))
            self.assertEqual((0x049B5E in p.trace, p.word(BODY + 2)), (not main_full, 0x0204))

    def test_landing_counts_down_before_next_floor_eligibility(self):
        p = combat(self.image)
        p.put(BODY + 1, 0)
        p.put(BODY + 2, 2)
        p.run(0x049A29, limit=4000)
        for t in range(1, 22):
            p.run(0x049A29, hooks={0x08CD5E: lambda c: c.put(BODY + 43, 4)})
            self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 51), p.byte(SIGNAL)),
                             (4 if t == 21 else 2, max(0, 20 - t), int(t == 21)))
        p.put(BODY + 15, 64)
        p.run(0x049A29)
        self.assertEqual(p.byte(BODY + 3), 6)
        for _ in range(30):
            p.run(0x049A29)
            self.assertEqual(p.byte(BODY + 3), 6)
            self.assertNotIn(0x08C673, p.trace)

    def test_final_fill_pulse_releases_on_full_hp_with_command_disabled(self):
        p = combat(self.image)
        p.put(BODY + 1, 0)
        p.put(BODY + 2, 0x0E04, 2)
        p.put(BODY + 51, 2)
        p.put(BODY + 39, 31)
        for t in range(1, 5):
            p.run(0x049A29)
            self.assertEqual(p.byte(BODY + 39), 31 if t == 1 else 160)
            self.assertEqual(0x00851E in p.trace, t == 2)
            self.assertEqual(0x08DD02 in p.trace, t == 4)
            self.assertNotIn(0x008457, p.trace)
        self.assertEqual((p.byte(BODY + 1), p.word(BODY + 2)), (2, 0))


if __name__ == "__main__":
    unittest.main()
