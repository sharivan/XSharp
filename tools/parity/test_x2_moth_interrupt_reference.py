"""Integrity checks for the local X2 interrupt comparison, including split tasks."""
from hashlib import sha256
from pathlib import Path
from struct import pack
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import x2_moth_interrupt_reference as check


class MothInterruptReference(unittest.TestCase):
    def setUp(self):
        self.rows = [dict(frame=475, event="ack-slot", cycles=2398056718)]
        self.clock = 2398200000
        ticks = bytearray()
        for frame in range(476, 492):
            if frame == 484 or frame == 491:
                pc, tick, cost = ("00DD18", 2401091800, 5312) if frame == 484 else ("00817E", 2403593372, 5378)
                for name, arrival in (("nmi", tick), ("rti", tick + cost)):
                    self.rows.append(dict(frame=frame, event=name, cycles=arrival,
                                          pending="255", sp="302", stack_pc=pc))
            names = check.ARRIVALS
            if frame == 483:
                names = names[:3]
            elif frame == 484:
                names = names[3:]
            elif frame == 490:
                names = names[:-1]
            elif frame == 491:
                names = names[-1:]
            for event in names:
                self.clock += 10
                ticks += pack("<q", self.clock)
                self.rows.append(dict(frame=frame, event=event, cycles=self.clock))
        self.expected = sha256(ticks).hexdigest().upper()

    def test_the_observer_is_bounded_and_the_normal_capture_remains_uninstrumented(self):
        root = Path("/private")
        ordinary = check.wram.script(root, "X2", 917)
        self.assertNotIn("scheduler.csv", ordinary)
        observed = check.wram.script(root, "X2", 917, scheduler_window=check.WINDOW)
        for text in ('sites[0x00CF49]="armor"', "frame >= 474 and frame <= 493",
                     "movie.getreadonly()", "cfg.FrameSkip==0", "client.SetSoundOn(false)"):
            self.assertIn(text, observed)
        self.assertNotIn("SCHEDULER_", observed)

    def test_each_interrupted_task_finishes_before_the_next_admission(self):
        with patch.object(check, "EXPECTED", self.expected):
            self.assertEqual(self.expected, check.check_schedule(self.rows))
            for event, field, wrong in (("main", "cycles", 0), ("nmi", "stack_pc", "00DD1A"),
                                        ("rti", "sp", "299"), ("hud", "frame", 483)):
                with self.subTest(event=event):
                    broken = [r.copy() for r in self.rows]
                    next(r for r in broken if r["event"] == event and r["frame"] >= 484)[field] = wrong
                    with self.assertRaises(ValueError):
                        check.check_schedule(broken)
            for broken in (self.rows[:-1], self.rows + self.rows[-1:]):
                with self.assertRaises(ValueError):
                    check.check_schedule(broken)

    def test_the_beam_fingerprint_is_sensitive_to_order_and_every_coordinate(self):
        rows = [dict(frame=str(i), event="player", cycles=str(10*i), h="3", v="12") for i in range(474, 494)]
        rows.extend([dict(frame="493", event=name, cycles="4990", h="5", v="12") for name in ("rti", "resume")])
        expected = sha256("".join(",".join(row.values()) + "\n" for row in rows).encode("ascii")).hexdigest()
        with patch.dict(check.BEAM, {check.BURNER: (len(rows), expected)}):
            self.assertEqual(check.beam_events(rows, check.BURNER)["players"], 20)
            for key in ("event", "cycles", "h", "v", "frame"):
                bad = rows[:-1] + [{**rows[-1], key: "0"}]
                with self.assertRaises(ValueError):
                    check.beam_events(bad, check.BURNER)
            for bad in (rows[:-1], rows[:-2] + rows[-2:][::-1], rows + rows[-1:], rows[1:]):
                with self.assertRaises(ValueError):
                    check.beam_events(bad, check.BURNER)
            with self.assertRaises(ValueError):
                check.beam_events(rows, check.MOVIE)
