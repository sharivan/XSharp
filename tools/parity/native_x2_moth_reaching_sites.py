"""P04. Expand the repeating wait loops for optional comparison to the Linux CPU callbacks."""

from copy import copy
import csv

from linux_movie_audit import require
import native_x2_moth_reaching as reaching


game, moth = reaching.game, reaching.moth
IDLE, BRANCH = game.ready.IDLE, game.ready.BRANCH
FIRST, LAST = 630, 647
PAGE, COMMAND = 0x7E26B8, 0x7E26C5


def retry_visits(records, cost):
    """Reconstruct both polling loops in displays without HDMA from the calculated read counts."""
    seen = []
    delay = 0
    for pc, at, a, x, y, status, direct, db, sp in records:
        at += delay
        yield pc, at, a, x, y, status, direct, db, sp
        if pc in (PAGE, COMMAND):
            seen.append(pc)
            count = cost.page_reads if pc == PAGE else cost.command_reads
            require(count >= 1 and status & game.M, "Expected byte status reads")
            for i in range(1, count):
                # LDA $7F5E / AND #$40 leaves N and Z clear on a busy retry.
                yield pc, at+reaching.RETRY*i, a & 0xFF00 | 0x40, x, y, status & 0x7D, direct, db, sp
            delay += reaching.RETRY*(count-1)
    require(seen == [PAGE, COMMAND] and delay == cost.extra, "Incomplete pair of status loops")


def idle_visits(phase, scan, p):
    """Walk the observed idle instructions at the same HDMA request phases as Scan.finish."""
    edge = game.hold.WINDOW-4*phase.odd
    saved = game.ready.state(p, IDLE, scan.at)
    _, _, a, x, y, status, direct, db, sp = saved
    require(status & game.M and not p.byte(0x09CE), "Expected unposted byte LDA")
    visits = []
    while scan.at < edge+54:
        for pc, steps in ((IDLE, (8, 8, 8, 8)), (BRANCH, (8, 8, 6))):
            visits.append((pc, scan.at, a, x, y, status, direct, db, sp))
            for step in steps:
                scan.pay(step)
                test = scan.at
                scan.at += step
            if pc == IDLE:
                a, status = a & 0xFF00, status & 0x7F | 2
            if test >= edge+6:
                require(scan.index == len(scan.requests), "Unserviced HDMA in idle")
                return visits, (BRANCH if pc == IDLE else IDLE, scan.at-edge)
    raise ValueError("Missed idle interrupt")


def instrumented(basic, extra):
    """Select addresses only. No observed call counts, clocks, registers or samples enter the prediction."""
    base = frozenset(basic)
    require(set(moth.SITES) <= base and {PAGE, COMMAND} <= base, "Missing common sites")
    added = frozenset(extra)-base
    require({IDLE, BRANCH} <= added, "Missing idle sites")

    class Watched(reaching.Reaching):
        carry = ()

        def service(self, pc, phase, offset, pad):
            detailed = FIRST <= phase.display <= LAST
            self.extra_sites = (base | added if detailed else base) - frozenset(moth.SITES)
            visits, end, *rest = super().service(pc, phase, offset, pad)
            if detailed:
                require(pc in (IDLE, BRANCH), "Unexpected continuation in the detailed window")
                # Game.service normally omits the short wait between RTI and admission.
                start = end-self.trace.elapsed
                visits.extend((site, start+t, *regs) for site, t, *regs in self.trace.visits)
                visits = list(self.carry)+visits
            self.carry = ()
            return visits, end, *rest

        def execute(self, phase, start, target):
            direct = self.scan is None
            visits, now, target, command = super().execute(phase, start, target)
            if direct and command:
                visits = list(retry_visits(visits, command.cost))
            return visits, now, target, command

        def finish(self, phase, scan, visits):
            if not FIRST-1 <= phase.display <= LAST:
                return scan.finish()
            idle, following = idle_visits(phase, copy(scan), self)
            edge = game.hold.WINDOW-4*phase.odd
            if phase.display >= FIRST:
                visits.extend(row for row in idle if row[1] < edge)
            if phase.display < LAST:
                self.carry = tuple((site, t-edge, *regs) for site, t, *regs in idle if t >= edge)
            pc, delay = scan.finish()
            require(following == (pc-3, delay), "Expanded idle disagrees with the skipped pairs")
            return pc, delay

    return Watched


def compare(rows, folder, *, transfers=None, end=reaching.LAST, expected=288844):
    """The archive-derived schedules must match every callback in each mode, in order."""
    if transfers is None:
        from linux_x2_moth_reaching import transfers

    require([row.phase.display for row in rows] == list(range(1, end+1)), "Incomplete CPU playback")
    totals = []
    for mode in ("normal", "paused-a"):
        count = 0
        strobes = transfers(folder / mode)
        require(sorted(strobes) == list(range(1, end+1)), f"Missing {mode} fields")
        with (folder / mode / "beam.csv").open(encoding="utf-8", newline="") as stream:
            recorded = csv.DictReader(stream)
            for row in rows:
                display = row.phase.display
                require(strobes[display] == list(row.strobes), f"Different {mode} DMA at {display}")
                for predicted in row.schedule:
                    sample = next(recorded, None)
                    require(sample is not None, f"Truncated {mode} callback stream")
                    actual = tuple(int(sample[k]) for k in ("pc", "cycles", *game.ready.REGS))
                    beam = {k: int(sample[k]) for k in ("frame", "cycles", "v", "h")}
                    require(beam["frame"] == row.phase.display and actual == predicted and row.phase.matches(beam),
                            f"{mode} callback {count} at {row.phase.display}, "
                            f"expected {predicted}, observed {actual}")
                    if predicted[0] == moth.VECTOR:
                        require(int(sample["stacked"]) == row.pc and int(sample["status"]) == int(sample["p"]) and
                                bool(int(sample["post"])) == (row.kind == "blocked"), "Interrupt resume state")
                    if predicted[0] == moth.RTI:
                        require(tuple(int(sample[k]) for k in ("held", "old", "edge")) == row.pad,
                                f"Wrong RTI inputs at {display}")
                    count += 1
            require(next(recorded, None) is None, f"Trailing {mode} callbacks")
        totals.append(count)
    require(totals[0] == totals[1] == expected, "Mismatched playback modes")
    return totals[0]
