"""Decompose the remaining controller work from the verified Frost entry at 763."""
import os
from pathlib import Path
import unittest

import linux_x3_task_clock as clock
from x3_task_work import CameraTrace, RAM, cost, setup


FOLDER = Path(os.environ.get("XSHARP_TEST_X3_CAPTURES", "")) / "Frost Shield"


class ContactTrace(CameraTrace):
    """Include negative short slots in the diagnostic call list for this contact."""

    def append(self, address):
        if address == 0xDB42:
            self.wrappers.entries[len(self)+1] = 5, self.cpu.byte(self.cpu.d+10)
        super().append(address)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_CAPTURES") and (FOLDER / "tasks.bin").is_file(),
                     "Requires the private BizHawk Frost Shield task windows")
class RecoveryCalls(unittest.TestCase):
    def test_first_recovery_after_the_discarded_post(self):
        ref, = [r for r in clock.wram.references() if r["movie"] == "Frost Shield.bk2"]
        events, _, _ = clock.verify(FOLDER, ref, clock.review_windows(ref))
        starts = [e for e in events if e.pc == 0x9987]
        event, = [e for e in starts if e.frame == 763]
        with (FOLDER / "tasks.bin").open("rb") as stream:
            stream.seek(starts.index(event)*RAM)
            p = setup((FOLDER / "source.sfc").read_bytes(), stream.read(RAM))
        p.s, p.p, p.a, p.x, p.y, p.d, p.db = event.sp, event.p, event.a, event.x, event.y, event.d, event.b
        p.trace = trace = ContactTrace(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
        row = trace.project_actors(clocks)["Restricted"]
        self.assertEqual((156022, 38204, 7318),
                         (sum(clocks), row["Sparks"]["Other"], row["Recovery"]["Other"]))

        # This is an isolated diagnostic. Production exports still carry
        # these charges as measured work when an ordinary pass is interrupted.
        windows = []
        for start in trace.wrappers.entries:
            caller = start-1
            resume = trace[caller]+len(trace.operations[caller][0].raw)
            windows.append((start, trace.index(resume, start)))
        row["Wrappers"] = calls = trace.wrappers.project(trace, windows, clocks, row["Recovery"]["Other"])
        self.assertEqual((14, 4236), (len(calls["Calls"]), calls["Other"]))
        armor = trace.armor.project(calls, clocks, calls["Other"])
        self.assertEqual(3148, armor["Other"])
        charge = trace.charge.project(trace, row, clocks, armor["Other"])
        self.assertEqual(1932, charge["Other"])
        shields = trace.frost.project(trace, row, clocks, charge["Other"])
        self.assertEqual(0, shields["Other"])
