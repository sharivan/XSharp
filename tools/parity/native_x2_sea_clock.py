"""P04. Page replacement and status timing in the X2 USA Sea Canthller recording."""
from dataclasses import dataclass, replace
from struct import unpack_from

from linux_movie_audit import require
from native_cx4_programs import decode
from native_cx4_segments import SegmentProbe
from native_cx4_windows import Window
from native_x2_moth_capsule import Capsule, GigaScan
from native_x3_poll_clock import USABLE, RETRY, elapsed_ticks
import native_x2_field_seed as seed

game, reach, rx = seed.game, seed.reach, seed.rx
cx = game.cx
PAGE_WORK = 256*5
MATH = (0x10, 0x1F, 0x22)


def saved_cache(data):
    """Read only HG51B wait and cache controls from the verified initial Waterbox image."""
    page, pos = divmod(0x52B878+0x209C, rx.PAGE)
    state = rx.pages(data, {page})[page]
    wait, _, enabled, selected, lock0, lock1, first, second, base = unpack_from("<BBxx4BIII", state, pos)
    require((wait, enabled, selected, lock0, lock1) == (4, 0, 1, 1, 0) and
            (first, second, base) == (0x028600, 0x028000, 0x028000),
            "Expected one locked slot and the resident sprite program")
    return (first-base)//512, (second-base)//512


def loads(locked, slot, pages):
    """With one locked slot each reference outside it can replace the remaining slot."""
    count = 0
    for page in pages:
        if page != locked and page != slot:
            count += 1
            slot = page
    return count, slot


class Device(SegmentProbe):
    def run(self, pc, **kwargs):
        self.sequence = []

        def visit(unit):
            page = unit.pc >> 8
            if not self.sequence or self.sequence[-1] != page:
                self.sequence.append(page)
        return super().run(pc, visit=visit, **kwargs)

    def ticks(self):
        """No bus waits in these commands. Taken jumps and returns each add two steps."""
        require(not self.bus, "Unexpected transfer in math or window program")
        total = sum(self.hits.values())
        for pc, count in self.hits.items():
            op = decode(self.table[pc])
            if op.name.startswith("J"):
                total += 2*(self.decisions[pc, True] if op.test else count)
            elif op.name == "SKIP":
                total += self.decisions[pc, True]
            elif op.name == "RTS":
                total += 2*count
        return total


@dataclass(frozen=True)
class Cost:
    display: int
    pc: int
    dispatch: int
    work: int
    misses: int
    lines: int
    ready: int


def completion(phase, dispatch, ticks):
    """Direct $7F4F write without $7F48. Debit starts at the preceding line synchronization."""
    require(dispatch >= 16*USABLE and dispatch % 2 == 0 and ticks > 0, "Unexpected direct launch")
    line = (dispatch+4*phase.odd)//USABLE
    origin = phase.origin+1364*line-4*phase.odd
    # A synchronization can finish the current CPU step up to six clocks past H0.
    # Bound both ends. Do not assign the final line if these bounds disagree.
    for n in range(1, 32):
        end = origin+1364*n
        if elapsed_ticks(origin+6, end) > ticks:
            return n, (line+n)*USABLE-4*phase.odd
        require(elapsed_ticks(origin, end+6) <= ticks, "Ambiguous synchronization phase")
    raise ValueError("Command exceeded the reviewed interval")


class Bridge(Window):
    def __init__(self, image, firmware, saved):
        super().__init__(image, firmware)
        self.core = Device(image, firmware)
        self.locked, self.slot = saved
        self.costs = []
        self.sprite = 0

    @property
    def next_sprite(self):
        return PAGE_WORK*int(self.slot != 0)

    def write(self, address, value):
        require(address not in (0x7F49, 0x7F4A, 0x7F4B, 0x7F4C, 0x7F50),
                "Cache setup changed")
        super().write(address, value)

    def execute(self, p, pc):
        if (self.page, pc) == (0, 0):
            require(len(self.pages) == 2, "Incomplete sprite command")
            self.sprite = self.next_sprite
            self.slot = 0
            self.loaded.clear()
            self.pages.clear()
            return
        require(self.page == 2 and pc in MATH and p.trace[-1] == 0x7E26F4, "Unreviewed command")
        super().execute(p, pc)
        work = self.core.ticks()
        path = self.core.sequence
        expected = 4 if pc == 0x22 else 9
        require(path == [2, expected, 2, expected, 2, expected, 2], "Unexpected device page path")
        misses, self.slot = loads(self.locked, self.slot, path)
        dispatch = p.start + p.trace.elapsed
        lines, ready = completion(p.phase, dispatch, work+PAGE_WORK*misses)
        self.costs.append(Cost(p.display, pc, dispatch, work, misses, lines, ready))
        # Window.execute separately checks both boundaries against the integer model.
        self.commands.clear()
        self.calls.clear()


class SeaScan(GigaScan):
    """Two indirect mode-zero streams of 112 and 113 lines, both transferring every line."""

    def __init__(self, p, phase, start, enabled):
        require(enabled == 12, "Unexpected HDMA mask")
        self.p, self.phase, self.at = p, phase, start
        self.window, self.mode = True, 0x40
        self.index = self.total = 0
        self.pending = False
        line0 = 37*USABLE-4*phase.odd
        self.requests = [(line0+12+(phase.origin+line0) % 8, 56)]
        for y in range(225):
            # Both channels advance and read one byte. On termination the final
            # channel skips the second indirect address byte.
            cost = 40+32*(y == 111)+24*(y == 224)
            self.requests.append((line0+USABLE*y+1064, cost))


class EarlyStatus(reach.Status):
    """A resumed command can start before V240 and poll through the short line."""
    def __init__(self, scan):
        self.page = scan.at % USABLE
        self.ready = scan.at+USABLE-self.page-4*int(scan.at >= 15*USABLE)
        self.phase = scan.phase
        self.reads = self.lines = 0
        self.page_start = self.debit = None

    def step(self, p, scan, pc, before, cpu):
        super().step(p, scan, pc, before, cpu)
        if self.ready == 16*USABLE:
            self.ready -= 4


class Trace(reach.ReachingTrace):
    moves = reach.MOVES + (0x039125, 0x039686, 0x039692, 0x03969E, 0x0396AC, 0x0396B8, 0x0396C4)

    @staticmethod
    def final_cycle(op, mode, cycles):
        if (op, mode, cycles) == ("XBA", "i", 20):
            return 6, False
        if (op, mode, cycles) == ("TAX", "i", 14):
            return 6, True
        if (op, mode, cycles) in (("CMP", "d", 38), ("AND", "m", 16), ("LDX", "d", 24),
                                  ("CPX", "x", 24), ("INC", "w", 46)):
            return 8, False
        return reach.ReachingTrace.final_cycle(op, mode, cycles)

    def append(self, pc):
        p = self.p
        scan = p.scan
        if pc in p.sites:
            p.observe(pc)
        elif pc in (0x7E26D6, 0x7E26F8) or (scan and pc in (0x7E26B8, 0x7E26C5)):
            p.observe_poll(pc, p.start+self.elapsed)
        if pc == 0x7E26B4 and scan and scan.at < 16*USABLE-4 and scan.phase.odd:
            # Before any HDMA request, perform the regular CPU trace step and
            # install the earlier status clock for this one command.
            require(scan.index == 0 and scan.at+40 < scan.requests[0][0], "Early HDMA")
            self.visits.append(game.ready.state(p, pc, self.elapsed))
            before = self.elapsed
            game.TraceGame.append(self, pc)
            require(self.elapsed-before == 40, "Unexpected page write")
            scan.at += 40
            p.status = EarlyStatus(scan)
        else:
            super().append(pc)
        if pc == 0x7E26F8:
            current = p.unit.costs[-1]
            require(current.display == p.display, "Stale device result")
            p.put(0x7F5E, 64*int(p.start+self.elapsed-4 < current.ready))
        elif pc == 0x7E26C1 and scan is not None:
            p.status.ticks += p.unit.next_sprite


class Sea(Capsule):
    map_stage = 3
    scan_type = SeaScan

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.trace = Trace(self, None)
        self.sites = self.extra_sites = frozenset()
        self.marks = []
        self.pending = []
        self.unit = None

    def observe_poll(self, pc, t):
        self.pending.append((pc, cx.stamp(self.phase, t)))

    def observe(self, pc):
        pending = self.pending
        stamps = (0, 0, 0)
        if pending:
            require(all(k == pending[0][0] for k, _ in pending), "Missing command boundary")
            stamps = pending[0][1], len(pending), pending[-1][1]
            pending.clear()
        self.marks.append((pc, self.byte(0x9CB), self.byte(0x9CC), self.byte(0x9CE),
                           self.byte(0xA7B), *stamps))

    def transfers(self, phase, offset):
        ports = self.dma_ports
        ports.update({a & 65535: v for a, v in self.writes if 0x064200 <= a < 0x064380})
        self.enabled = ports.get(0x420C, 0)
        if self.enabled:
            require(self.enabled == 12, "Unreviewed HDMA channels")
            for reg, source, target in ((0x4330, 0x90C, 0x26), (0x4320, 0x913, 0x27)):
                require([ports[reg+i] for i in (0, 1, 2, 3, 4, 7)] ==
                        [0x40, target, source & 255, source >> 8, 0, 0x7F], "Different window stream")
                require([self.byte(source+3*i) for i in range(3)] == [240, 241, 0],
                        "Different indirect run lengths")
        return game.Game.transfers(self, phase, offset)

    def command(self, phase, start):
        cmd = super().command(phase, start)
        if self.scan is not None or not self.unit.sprite:
            return cmd
        ticks = cmd.ticks+self.unit.sprite
        return replace(cmd, ticks=ticks, cost=reach.timing(phase, cmd.entry, ticks))

    def execute(self, phase, start, target):
        self.phase, self.start = phase, start
        visits, now, next_pc, cmd = super().execute(phase, start, target)
        if not cmd or self.enabled:
            return visits, now, next_pc, cmd
        # The uncontented path uses the existing exact zero-retry trace
        # and computes both retry counts algebraically. Put the extra clocks
        # back into the observed internal sites as well as the return.
        partial = RETRY*(cmd.cost.page_reads-1)
        shifts = {0x7E26C1: partial, 0x7E26CD: cmd.cost.extra, 0x7E26D4: cmd.cost.extra}
        visits = [(pc, t+shifts.get(pc, 0), *rest) for pc, t, *rest in visits]
        return visits, now, next_pc, cmd
