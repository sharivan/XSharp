"""P04. X3 Begin CPU control around an opaque external service.

Inputs after the first vector are counts of consecutive polls. Never
read service data, emulate a peripheral, or consume port values.
"""
import csv
from dataclasses import dataclass

from native_x3_poll_clock import Phase, USABLE, beam, held, wait


VECTOR, RTI, PAD, END_PAD = 0x7E2000, 0x7E2042, 0x7E25DC, 0x7E25E2
POLL, STEP, ISSUE, DECREMENT = 0x8450, 0x8455, 0x8458, 0x845D
FINAL, HEADER, READY = 0x8460, 0x84AC, 0x842A
CHECKS = POLL, FINAL, HEADER, READY
SITES = (*CHECKS, STEP, ISSUE, DECREMENT, VECTOR, RTI)


def require(test, message):
    if not test:
        raise ValueError(message)


def groups(path):
    with path.open("r", encoding="ascii", newline="") as stream:
        reader = csv.reader(stream)
        require(next(reader, None) == ["pc", "cycles", "count", "first"], "Expected grouped clock records")
        result = [list(map(int, row)) for row in reader]
    previous = -1
    for pc, end, count, first in result:
        require(pc in SITES and previous < first <= end and 0 < count < 65536
                and (first == end) == (count == 1), "Invalid grouped callback")
        previous = end
    return result


def samples(path, first=39, last=74):
    # Select CPU timing and control only. Even interrupted A is excluded.
    keys = ("frame", "pc", "cycles", "v", "h")
    state = ("sp", "stacked", "status", "x", "y")
    with path.open("r", encoding="utf-8-sig", newline="") as stream:
        for event in csv.DictReader(stream):
            if first <= int(event["frame"]) <= last:
                fields = keys + (state if int(event["pc"]) == VECTOR else ())
                yield {key: int(event[key]) for key in fields}


def anchor(previous, first):
    """Use the preceding scheduled vector and the first interrupted entry."""
    require((previous["frame"], first["frame"]) == (38, 39) and
            previous["v"] == first["v"] == 225 and previous["pc"] == first["pc"] == VECTOR,
            "Expected the Begin 38 and 39 vectors")
    choices = []
    for odd in (False, True):
        for half in (0, 2):
            before = Phase(38, previous["cycles"] - 4 * previous["h"] - half, odd)
            if before.matches(previous) and before.matches(first):
                choices.append(before.at(39))
    require(len(choices) == 1, "Ambiguous field phase")
    return choices[0]


@dataclass(frozen=True)
class Block:
    # The first operation is already past its poll. Each subsequent block
    # has a priming visit that bypasses the main wait.
    ready: int
    preamble: int
    polls: tuple
    final: int
    header: int


def structure(rows):
    """Strip clocks, vector positions and all nonpoll instructions before replay."""
    waits = []
    previous = None
    for pc, _, n, _ in rows:
        if pc in (VECTOR, RTI):
            continue
        if pc in CHECKS:
            if previous == pc:
                waits[-1] = pc, waits[-1][1] + n
            else:
                waits.append((pc, n))
        previous = pc
    result = []
    i = 0
    while i < len(waits):
        ready = preamble = 0
        if waits[i][0] == READY:
            require(i + 1 < len(waits) and waits[i + 1][0] == HEADER, "Missing first header")
            ready, preamble = waits[i][1], waits[i + 1][1]
            i += 2
        polls = []
        while i < len(waits) and waits[i][0] == POLL:
            polls.append(waits[i][1])
            i += 1
        require(i + 1 < len(waits) and waits[i][0] == FINAL and waits[i + 1][0] == HEADER,
                "Missing block terminator")
        result.append(Block(ready, preamble, tuple(polls), waits[i][1], waits[i + 1][1]))
        i += 2
    require(result and not result[0].ready and sum(bool(b.ready) for b in result) == 4,
            "Expected the nested calls and tail service")
    return tuple(result)


def stamp(phase, elapsed):
    """Restore refresh and the short scanline to a within-field CPU offset."""
    short = int(phase.odd and elapsed >= 16 * USABLE - 4)
    lines, h = divmod(elapsed + 4 * short, USABLE)
    origin = phase.origin + lines * 1364 - 4 * short
    return origin + h + 40 * int(h >= 538 - origin % 8)


class Clock:
    def __init__(self, phase, cycles):
        self.phase = phase
        self.elapsed = cycles - phase.origin - 94
        self.events = []
        self.handlers = []
        self.pads = []
        self.mode = 0
        self.remaining = 0

    def mark(self, pc):
        current = stamp(self.phase, self.elapsed)
        if self.events and self.events[-1][0] == pc:
            self.events[-1][1] = current
            self.events[-1][2] += 1
        else:
            self.events.append([pc, current, 1, current])

    def enter(self, pc, zero):
        length, retries = held(self.phase, self.elapsed)
        require(length == 94 + 2380 + 66 * retries + 52, "Unexpected inhibited handler")
        self.handlers.append((self.phase.display, pc, zero, self.remaining,
                              0x137 if self.mode == 4 else 0x131, retries))
        self.elapsed += 94
        self.mark(VECTOR)
        for attempt in range(retries + 1):
            self.pads.append((PAD, beam(self.phase, self.elapsed + 1364 + 66 * attempt)[2]))
        self.pads.append((END_PAD, beam(self.phase, self.elapsed + 1424 + 66 * retries)[2]))
        self.elapsed += length - 94 - 52
        self.mark(RTI)
        self.elapsed += 52

    @property
    def capacity(self):
        return 262 * USABLE - 4 * int(self.phase.odd)

    def quiet(self, clocks):
        self.elapsed += clocks
        require(self.elapsed <= self.capacity + 6, "An unreviewed instruction could take the NMI")

    def step(self, cost, pc, zero):
        # Both the compare and the taken branch finish with six clocks.
        self.elapsed += cost
        if self.elapsed - 6 >= self.capacity + 6:
            self.elapsed -= self.capacity
            self.phase = self.phase.at(self.phase.display + 1)
            self.enter(pc, zero)

    def poll(self, pc, attempts):
        for attempt in range(attempts):
            self.mark(pc)
            self.quiet(46 if attempt + 1 == attempts else 52)

    def setup(self, attempts):
        self.mode += 1
        tail = self.mode == 4
        # $84B1 falls through, returns to $850A and advances Y.
        self.quiet(16 + 120 + 28 + 14 + 22)
        # $84FD crosses a page in the four observed visits.
        self.quiet(38 + 16 + (22 + 42 + 28 + 40 + 16 + 24 if tail else 16 + 22 + 16 + 46))
        # $83D5 through the 32 queue clears and one successful $8410.
        self.quiet(24 + 22 + 24 + 32 + 14 + 32 + 14 + 48 + 24 + 14 + 24 + 32 + 22)
        self.quiet(40 + 14 + 16 + 24 + 14 + 16 + 24 + 32 * (38 + 14 + 22) - 6 + 32 + 32 + 40 + 46)
        self.remaining = 0xFFFF
        for i in range(attempts):
            # $8415 and the optional second mode comparison, then $8425.
            self.quiet(24 + 16 + (32 if tail else 0) + 22 + 30)
            self.step(22, 0x8427, True)
            self.quiet(24)
            self.mark(READY)
            self.quiet(36 + 22 + (16 if i + 1 == attempts else 22))
        self.quiet(16 + 22)

    def header(self, attempts):
        self.quiet(22 + 3 * (48 + 20 + 14 + 22) + 14 + 48)
        self.quiet(30 + 14 + 22 + 20 + 30 + 24 + 16 + 14 + 30 + 16 + 28 + 30)
        self.poll(HEADER, attempts)

    def issue(self):
        self.mark(ISSUE)
        self.quiet(36 + 22)
        self.mark(DECREMENT)
        self.remaining -= 1
        self.quiet(14 + (22 if self.remaining else 16))

    def advance(self):
        self.mark(STEP)
        self.quiet(14 + 22)
        self.issue()

    def run(self, blocks):
        self.remaining = 1 + len(blocks[0].polls)
        self.enter(STEP, True)
        for i, block in enumerate(blocks):
            if block.ready:
                self.setup(block.ready)
                self.header(block.preamble)
            self.remaining = len(block.polls) + 1
            if i:
                self.quiet(22 + 48 + 14 + 22 + 20 + 16 + 22 + 22)
                self.issue()
            else:
                self.advance()
            for attempts in block.polls:
                self.quiet(20 + 48 + 14 + 22 + 20)
                for j in range(attempts):
                    self.mark(POLL)
                    success = j + 1 == attempts
                    self.step(30, 0x8453, success)
                    if success:
                        self.quiet(16)
                    else:
                        self.step(22, POLL, False)
                self.advance()
            self.poll(FINAL, block.final)
            self.quiet(16 + 16)
            self.header(block.header)
        self.quiet(16 + 120)
        return self

    def scheduled(self, return_cost):
        pc, within = wait(self.elapsed + return_cost - self.capacity)
        return pc, self.phase.at(self.phase.display + 1).origin + within + 94
