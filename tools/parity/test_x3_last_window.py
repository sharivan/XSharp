"""Stage 0D X3 USA. Common window, victory request, and deadline handoff.

Default tests isolate the active stage gates and use boundary counts.
--complete reuses the two trigger histories in test_x3_final_intervention.
The two epochs use the same foreground and grant assumptions as that test.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_final_intervention import at_trigger, walk_to_pair, record, FIXED, BODY, drain


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")


def active_stage(p):
    """Supply stage-level state missing from the earlier actor-only fixture."""
    p.d = 0
    p.put(0x6620, 0)
    p.put(0xD2, 0)
    p.run(0x009A40)
    if (p.byte(0x1FAE), p.byte(0xD2), p.byte(0x1FD5)) != (13, 4, 1):
        raise ValueError("Unexpected stage 0D gate")
    for a, v in ((0xD0, 2), (0xD1, 4), (0x1F39, 1), (0x1FD2, 16), (0xB4, 15)):
        p.put(a, v)


class Watch(Probe):
    """Preserve a fresh stack boundary before the first call to $03:B867."""

    @classmethod
    def take(cls, p):
        q = cls(p.image, db=p.db, d=p.d, m=p.m, ix=p.ix, a=p.a, x=p.x, y=p.y, p=p.p, s=p.s)
        q._ram = p._ram.copy()
        q._ports = p._ports.copy()
        return q

    def run(self, start, **kwargs):
        if start == 0x00D957 and self.word(FIXED) == 0x12FF and self.byte(FIXED + 2) in (24, 44):
            if not hasattr(self, "before") and self.byte(FIXED + 3) == 0:
                self.before = self.take(self)
        return super().run(start, **kwargs)


def entries(image):
    shared, path = walk_to_pair(image)
    for alternate in (False, True):
        trial = Watch.take(shared)
        if alternate:
            trial.put(0x1FB2, trial.byte(0x1FB2) | 64)
        report = record(trial, path["last"] + 1)
        if trial.pc != 0x03B867 or report["last"] != (2618 if alternate else 2783):
            raise ValueError("Unexpected intervention end")
        p = trial.before
        # The stopped actor dispatch belongs to trial only. Run its whole
        # stage visit from the saved input, without resuming a partial call.
        active_stage(p)
        yield alternate, p, report["last"]


def stage_visit(p, tick):
    drain(p, tick)
    p.put(0x09CB, tick & 255)
    stage = p.byte(0xD2)
    if stage not in (4, 8):
        raise ValueError("Expected either an active stage or a positive completion request")
    p.run(0x009C28 if stage == 4 else 0x009D5F, limit=30000)
    if p.d != 0 or p.db != 6 or p.m != 8 or p.ix != 8:
        raise ValueError("Unexpected stage return context")


def timeline(p, epoch):
    """Return only decision sites, timing and state at each boundary."""
    previous = None
    moments, visits, signals = [], [], []
    for t in range(900):
        stage_visit(p, epoch + t)
        now = (p.byte(0xD2), p.byte(FIXED + 3), p.word(0x09DA), p.byte(0x1F36))
        if now != previous:
            moments.append((t, *now, p.byte(FIXED + 60), p.word(0xD6), p.word(0x0A63),
                            p.byte(0x1FAF), p.word(0x09DD), p.word(0x09E0)))
        previous = now
        if 0x03B965 in p.trace:
            visits.append(t)
        if p.byte(0x1F36):
            signals.append((t, [pc for pc in p.trace if pc in
                                 (0x03B867, 0x03B970, 0x03B975, 0x04B4BC, 0x048000, 0x04A86C,
                                  0x049E97, 0x00DD59, 0x009C7B, 0x009C8A, 0x009D6D, 0x009D72)]))
        if p.byte(0xD2) == 10:
            return moments, visits, signals
    raise ValueError("No stage handoff in the bounded history")



def choose_mode(p, alternate):
    p.d = 0
    p.a = 0x12
    p.run(0x04DC97)
    if (p.word(FIXED), p.byte(FIXED + 10)) != (0x12FF, 1):
        raise ValueError("Unexpected fixed actor admission")
    p.put(FIXED + 2, 44 if alternate else 24)
    p.put(FIXED + 12, BODY, 2)


def due(image):
    """Supply a last-count visit, a standing player and no remaining trigger."""
    p = at_trigger(image, 19, (2560, 1536), (2722, 1695), alternate=1)
    p.put(0x1818, 0, 2)
    active_stage(p)
    choose_mode(p, False)
    p.put(FIXED + 3, 6)
    p.put(FIXED + 60, 1)
    p.put(0x09DA, 0x0666, 2)
    p.put(0x1F36, 255)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3LastWindowTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_owner_coordinates_determine_both_switches_even_with_the_pool_full(self):
        for alternate, x, y, across, down in ((False, 2702, 1651, 36, 71), (True, 2683, 1679, 33, 69)):
            for full in (False, True):
                p = Probe(self.image, db=6)
                choose_mode(p, alternate)
                p.put(BODY, 0x0101, 2)
                p.put(BODY + 5, x, 2)
                p.put(BODY + 8, y, 2)
                p.put(BODY + 10, 100)
                if full:
                    for slot in range(BODY + 64, 0x10D8, 64):
                        p.put(slot, 1)
                for t in range(down + 2):
                    # Supply a stale signal before every pass. Run only the fixed slot.
                    p.put(0x1F36, 255)
                    p.d = 0
                    p.run(0x00DA3B, limit=10000)
                    self.assertEqual((p.pc, p.d, p.db, p.m, p.ix, p.byte(0x1F36)),
                                     (0x00DA4D, FIXED, 6, 8, 8, 0))
                    self.assertEqual(p.byte(FIXED + 3), 2 if t < across else 4 if t < down else 6)
                    self.assertEqual(p.byte(FIXED + 60), 0 if t < down else 240 - (t - down))
                    if t == 0:
                        self.assertIn(0x03B863 if alternate else 0x03B747, p.trace)
                        self.assertNotIn(0x00D957, p.trace)
                        self.assertEqual(0x02D8BC in p.trace, full)
                        self.assertEqual([p.word(FIXED + 61 + i * 2) for i in range(4)],
                                         [x & 255, (x & 255) + 1, (y & 255) - 1, y & 255])
                        if not full:
                            self.assertEqual([p.word(BODY + 64 + i) for i in (0, 5, 8, 10, 12)],
                                             [1, x, y, 0x0164, BODY])
                    if t == down:
                        self.assertEqual([p.word(FIXED + 61 + i * 2) for i in range(4)], [0, 255, 0, 255])
                        self.assertNotIn(0x03B965, p.trace)
                self.assertEqual(p.trace.count(0x04B501), 256)
                self.assertEqual((p.byte(0xA1), p.byte(0x1F5F) & 128), (1, 128))

    def test_signal_reaches_the_player_before_the_stage_deadline_and_clears_next_time(self):
        p = due(self.image)
        stage_visit(p, 0)
        order = (0x03B867, 0x03B970, 0x03B975, 0x04B4BC, 0x048000, 0x04A86C, 0x00DD59, 0x009C7B, 0x009C8A)
        self.assertEqual(tuple(pc for pc in p.trace if pc in order), order)
        self.assertEqual((p.byte(0x1F36), p.byte(0x1FAF), p.byte(0x1FD5), p.word(0x09DA)), (1, 5, 1, 26))
        self.assertEqual((p.byte(0xD2), p.word(0xD6), p.byte(FIXED + 60)), (8, 480, 0))
        self.assertNotIn(0x049D12, p.trace)
        for i, step in enumerate((4, 6, 8), 1):
            stage_visit(p, i)
            self.assertLess(p.trace.index(0x03B867), p.trace.index(0x048000))
            self.assertEqual((p.word(0x09DA), p.word(0xD6), p.byte(FIXED + 60), p.byte(0x1F36)),
                             (26 + 256 * step, 480 - i, 256 - i, 0))
            self.assertEqual(p.word(0x0A63), 0 if i == 1 else 32)
        # Inject the last duration of state eight. The optional pose is bypassed.
        p.put(0x0A63, 1, 2)
        stage_visit(p, 4)
        self.assertIn(0x049E4E, p.trace)
        self.assertNotIn(0x049E40, p.trace)
        self.assertEqual((p.word(0x09DA), p.byte(0x0A3C)), (0x0C1A, 12))

    def test_negative_signal_survives_the_late_position_adjustment(self):
        current = due(self.image)
        stage_visit(current, 0)
        for adjusted in (True, False):
            for fraction in (0, 1):
                p = Watch.take(current)
                # Synthetic one-subpixel step at the top edge. A real launch has +64 nonzero.
                p.put(0x09DA, 0x0E1A, 2)
                p.put(0x09DF, fraction)
                p.put(0x09E0, 1472, 2)
                p.put(0x09F4, 1, 2)
                p.put(0x0A3C, 0 if adjusted else 13)
                stage_visit(p, 1)
                self.assertLess(p.trace.index(0x02D58A), p.trace.index(0x04B58A))
                self.assertLess(p.trace.index(0x04B58A), p.trace.index(0x009D6D))
                self.assertEqual(0x04B5A7 in p.trace, adjusted)
                self.assertEqual(0x049E97 in p.trace, fraction == 0)
                self.assertEqual((p.word(0x09E0), p.byte(0x09DF)), (1471 + fraction + 16 * int(adjusted),
                                                                    (fraction - 1) & 255))
                self.assertEqual((p.word(0x09DA), p.byte(0x1F36), p.byte(0xD2), p.word(0xD6)),
                                 (0x0E1A, 0, 8, 479) if fraction else (24, 255, 10, 479))

    def test_one_remaining_visit_skips_the_window_and_the_player(self):
        p = due(self.image)
        stage_visit(p, 0)
        p.put(0xD6, 1, 2)
        stage_visit(p, 1)
        self.assertNotIn(0x03B867, p.trace)
        self.assertNotIn(0x048000, p.trace)
        self.assertNotIn(0x00DD59, p.trace)
        self.assertEqual((p.word(0x09DA), p.byte(0x1F36), p.byte(0xD2), p.word(0xD6)), (26, 1, 10, 0))


    if COMPLETE:
        def test_the_isolated_floor_start_needs_twenty_more_integrations(self):
            moments, visits, signals = timeline(due(self.image), 0)
            self.assertEqual(visits, list(range(65)))
            self.assertEqual([t for t, _ in signals], [0, 64])
            self.assertEqual(moments[-2:], [(43, 8, 6, 0x0E1A, 0, 213, 437, 0, 5, 2722, 1695),
                                            (64, 10, 6, 24, 255, 192, 416, 0, 5, 2722, 1471)])

        def test_trigger_histories_already_left_the_view_before_the_last_launch(self):
            for alternate, p, epoch in entries(self.image):
                across, ready, begin, leave, x = ((33, 69, 0x0234, 28, 2778) if alternate else
                                                  (36, 71, 0x0666, 63, 2673))
                signal = ready + 240
                end = signal + 44
                with self.subTest(alternate=alternate):
                    self.assertEqual((p.word(0x09DA), p.word(0x09E0), p.word(FIXED + 12)), (begin, 1695, BODY))
                    moments, visits, signals = timeline(p, epoch)
                    events = {row[0]: row[1:] for row in moments}
                    self.assertEqual(events[across][1], 4)
                    self.assertEqual(events[leave][2:], (24, 0, 0, 0, 0, 0, x, 1471))
                    self.assertEqual(events[ready], (4, 6, 24, 0, 240, 0, 0, 0, x, 1471))
                    self.assertEqual(visits, list(range(ready + 1, end + 1)))
                    self.assertEqual(events[signal], (8, 6, 26, 1, 0, 480, 0, 5, x, 1471))
                    self.assertEqual([(t - signal, action) for t, _, _, action, *_ in moments if t > signal],
                                     [(1, 0x041A), (2, 0x061A), (3, 0x081A), (35, 0x0C1A), (43, 0x0E1A), (44, 24)])
                    self.assertEqual(events[end], (10, 6, 24, 255, 212, 436, 0, 5, x, 1460))
                    self.assertEqual(signals, [
                        (signal, [0x03B867, 0x03B970, 0x03B975, 0x04B4BC, 0x048000, 0x04A86C,
                                  0x00DD59, 0x009C7B, 0x009C8A]),
                        (end, [0x03B867, 0x04B4BC, 0x048000, 0x049E97, 0x00DD59, 0x009D6D, 0x009D72]),
                    ])


if __name__ == "__main__":
    unittest.main()
