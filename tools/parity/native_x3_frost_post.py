"""P02. Offline task-zero timing from one prior X3 USA low-WRAM observation.

No movie driver. The caller supplies pad words and an entrance to the waiting
scheduler. Compute work first. A later RAM observation can independently test
the result. Never infer CPU costs from the held flag or the sample number.
"""
from dataclasses import dataclass
from functools import lru_cache

import annotated_routines as asm
from native_cx4_programs import decode
from native_cx4_segments import SegmentProbe
import native_layouts as layouts
import native_object_programs as programs
from native_probe import I, M, X, Probe, _BRANCH
from test_x3_bank01_pickups import foreground


POLL = 0x7E26E5
WAIT = 0x008103
POST = 0x7E2000
FIELD = 262 * 1324
FIXED = {"RTL": 44, "RTS": 42, "JSL": 62, "PEA": 40, "XBA": 20, "REP": 22, "SEP": 22, "BRL": 30}
MODIFY = {"ASL", "LSR", "ROR", "ROL", "DEC", "INC", "TRB", "TSB"}
INDEX_WIDTH = {"LDX", "LDY", "STX", "STY", "CPX", "CPY"}


def intrinsic(p, item):
    """Slow program bank, native mode, binary arithmetic. Exclude refresh and DMA."""
    op, mode = asm.OPCODES[item.raw[0]]
    m, x = item.m // 8, item.x // 8
    if op in FIXED:
        return FIXED[op]
    if op in ("JSR", "JMP"):
        return {"JSR": 62 if mode == "J" else 46, "JMP": 46 if mode == "J" else 24}[op]
    if op == "JML" and mode == "l":
        return 32
    if op in ("PHA", "PHX", "PHY", "PHB", "PHD", "PHP", "PLA", "PLX", "PLY", "PLB", "PLD", "PLP"):
        width = {"A": m, "X": x, "Y": x, "B": 1, "D": 2, "P": 1}[op[-1]]
        return (14 if op[1] == "H" else 20) + 8 * width
    if mode == "r":
        if op == "BRA":
            return 22
        flag, sense = _BRANCH[op]
        return 22 if bool(p.p & flag) == sense else 16
    if mode in ("i", "a"):
        return 14
    if mode in ("m", "x"):
        return 8 * len(item.raw)
    if mode not in ("w", "wx", "wy", "l", "lx", "d", "dx", "dy", "di", "ix", "iy", "il", "ily", "s"):
        raise ValueError(f"Unreviewed cost for {op} {mode} at {asm.label(item.bus)}")
    arg = int.from_bytes(item.raw[1:], "little")
    width = x if op in INDEX_WIDTH else m
    rmw = op in MODIFY
    pointer = {"di": 2, "ix": 2, "iy": 2, "il": 3, "ily": 3}.get(mode, 0)
    idle = int(bool(p.d & 255) and (mode.startswith("d") or pointer > 0))
    idle += rmw + (mode in ("dx", "dy", "ix", "s"))
    if mode in ("wx", "wy", "iy"):
        carry = (p._effective(mode, arg) & 255) < (p.x if mode == "wx" else p.y)
        idle += x == 2 or op.startswith("ST") or rmw or carry
    # On these paths the only short I/O operands are in the ordinary NMI.
    # The CX4 RAM window and $7F5E are both on the eight-clock bus.
    bus = 6 if mode in ("w", "wx", "wy", "l", "lx") and 0x2000 <= arg < 0x6000 else 8
    return 8 * (len(item.raw) + pointer) + width * bus * (1 + rmw) + 6 * idle


class Trace(list):
    """Probe.run calls append with the pre-instruction registers and widths."""

    def __init__(self, p):
        super().__init__()
        self.p = p
        self.clear()

    def clear(self):
        super().clear()
        self.elapsed = 0
        self.start = {}
        self.dma = []

    def append(self, pc):
        super().append(pc)
        self.start.setdefault(pc, self.elapsed)
        op = self.p.executed[pc, self.p.p & (M | X)]
        self.elapsed += intrinsic(self.p, op)
        if op.mnemonic == "STA" and int.from_bytes(op.raw[1:], "little") == 0x420B:
            # The following opcode fetch precedes the DMA halt.
            self.dma.append((self.elapsed + 8, pc))


@dataclass(frozen=True)
class Work:
    handler: int
    transfers: tuple
    resume: int
    prefix: int
    events: int
    meters: int
    lists: int
    submissions: int
    components: int
    device: int

    @property
    def tail(self):
        return self.events + self.meters + self.lists + 584

    @property
    def payload(self):
        return sum(size for _, _, size in self.transfers)


@lru_cache(maxsize=1)
def catfish(image):
    """Rebuild both map layers, the directory and relocated code in private WRAM."""
    p = foreground(image, 5, 5)
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[5]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, True, descriptors=False)
    for i, value in enumerate(layer.layout.grid):
        y, x = divmod(i, layer.layout.width)
        p.put(0x7EEC00 + 32 * y + x, value)
    for i, value in enumerate(layer.expanded()):
        p.put(0x7EA600 + i, value)
    p.put(0x09C8, row[8], 3)
    p.put(0x7EFFC0, 0x208040, 3)
    p.put(0x7EFFC3, 0x010408, 3)
    p.run(0x00DD75, limit=50000)
    # Stage 05 object task zero populates the metadata used by $02:E19B
    # and $02:E1A1 when the $11 slot becomes active. Task five agrees on
    # this key. Only the CPU bookkeeping for that key is needed here.
    task, _ = programs.probe_set("X3", image, programs.catalogue("X3", image), 5, 0)
    for address, value in task.writes:
        if address in (0x7F8211, 0x7F8311):
            p.put(address, value)
    for source, destination, length in ((0x088000, POST, 0x622), (0x00D770, 0x7E26A0, 0x55)):
        for i, value in enumerate(asm.read(image, source, length)):
            p.put(destination + i, value)
    return {a: b for a, b in p._ram.items() if a >= 0x7E2000}


def command_cost(p):
    """Execute the submitted CX4 program. Retain only work totals."""
    unit = SegmentProbe(p.image, None)
    for a in range(0x220, 0x62A):
        unit.data[a] = p._ports.get(0x6000 + a, 0)
    unit.run(0, limit=80000)
    ticks = sum(unit.hits.values()) + 3 * len(unit.bus)
    for pc, count in unit.hits.items():
        op = decode(unit.table[pc])
        if op.name.startswith("J"):
            ticks += 2 * (unit.decisions[pc, True] if op.test else count)
        elif op.name == "SKIP":
            ticks += unit.decisions[pc, True]
    return unit.hits[0x58], ticks


class FrostPost(Probe):
    """Instrument the original CPU at the poll, saved task and sprite command."""

    def __init__(self, image, prior):
        if len(prior) != 8192 or prior[0x1FAE] != 5:
            raise ValueError("Expected one stage 05 low-WRAM sample")
        super().__init__(image, db=6)
        self.calls = []
        self._ram.update(catfish(image))
        low = {0x7E0000 + i: v for i, v in enumerate(prior)}
        self._ram.update(low)
        for start, stride, count in ((0xD18, 64, 15), (0x1518, 48, 16), (0x1818, 32, 40), (0x1D18, 16, 16)):
            for base in range(start, start + stride * count, stride):
                link = self.word(base + 12)
                if self.byte(base) and 0xFA02 <= link <= 0xFE00 and (link - 0xFA02) % 5 == 0:
                    self.put(0x7E0000 + link, 1)
        for port in (0x4210, 0x4212, 0x4218, 0x4219, 0x421A, 0x421B, 0x7F5E):
            self.put(port, 0)
        if cursor := self.word(0xA6):
            # Regenerate the previous transfer headers from the two camera
            # histories, independently of the CPU work under measurement.
            self.put(0xA6, 0, 2)
            for path in (0x00B87B, 0x00B889):
                self.run(path, limit=15000)
            if self.word(0xA6) != cursor:
                raise ValueError("Camera strips did not reproduce the earlier cursor")
            self._ram.update(low)
        self.d, self.db, self.p, self.s = 0, 6, 0x36, 0x2FF
        self.a, self.x, self.y = 0x0100, 0xFF, 0
        self.calls = [("RTS", 0x13B)]
        self.trace = Trace(self)

    def _call_stack(self):
        return self.calls

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if 0x066200 <= addr < 0x066630:
            self.put(addr, value, bits // 8)

    def low(self):
        return bytes(self._ram.get(0x7E0000 + a, 0) for a in range(8192))

    def interrupt(self, pc, first):
        self.put(0x4218, first, 2)
        self.put(0x2142, self.byte(0x7EFFFE))
        self._push(pc, 24)
        self._push(self.p, 8)
        self.p |= I
        self.run(POST, stop=(0x7E2042,), limit=8000)
        self._status(self._pull(8))
        if pc != self._pull(24):
            raise ValueError("Unexpected RTI address")

    def resume(self, first, pc=WAIT):
        if pc not in (WAIT, WAIT + 3, 0x8131) or self.byte(0x09CE) or self.word(0x30) != 0x0102:
            raise ValueError("Expected an unposted scheduler wait and saved task zero")
        if any(self.byte(0x8D1 + 7 * i) for i in range(7)):
            raise ValueError("An HDMA owner needs a different timing model")
        # First execute the idle load to obtain the poll flags. Some scheduler
        # visits have just left SEP with Z clear from setting the stack.
        if pc == 0x8131:
            if self.pc != pc or self.s != 0x138:
                raise ValueError("Expected the just-acknowledged task stack")
        else:
            self.run(WAIT, stop=(WAIT + 3,))
            if pc == WAIT:
                self.run(WAIT + 3, stop=(WAIT,))
        self.interrupt(pc, first)
        handler, transfers = self.handler_work()
        self.run(pc, stop=(0x9987,), limit=20000)
        return handler, transfers, self.trace.elapsed

    def handler_work(self):
        # Include native-mode entry, vector JML and RTI separately.
        handler = 62 + 32 + self.trace.elapsed + 52
        transfers = []
        size = 0
        writes = iter(self.trace.dma)
        for addr, byte in self.writes:
            if addr == 0x064305:
                size = byte
            elif addr == 0x064306:
                size |= byte << 8
            elif addr == 0x06420B:
                time, site = next(writes)
                if byte != 1 or not size:
                    raise ValueError("Unsupported DMA request")
                # An internal cycle after TXA is the halted cycle for the
                # general and inline queues. Other paths use eight clocks.
                halted = 6 if self.byte(site + 3) == 0x8A else 8
                transfers.append((62 + 32 + time, halted, size))
        if len(transfers) != len(self.trace.dma):
            raise ValueError("Unexpected DMA instruction count")
        return handler, tuple(transfers)

    def normal(self, first, pc=WAIT):
        handler, transfers, resume = self.resume(first, pc)
        self.run(0x9987, stop=(POLL,), limit=65000)
        marks = self.trace.start
        prefix = marks[0x9C54]
        events = marks[0xDD59] - prefix
        meters = marks[0x038DAE] - marks[0xDD59]
        lists = marks[0x038DEC] - marks[0x038DAE]
        if (self.trace.elapsed - marks[0x7E26C8] != 304
                or self.trace.elapsed - marks[0x038DEC] != 584 or self.s != 0x131):
            raise ValueError("Unexpected command-zero path")
        return Work(handler, transfers, resume, prefix, events, meters, lists,
                    self.byte(0x6620), *command_cost(self))

    def finish(self, interrupt_pc=None, first=0):
        if self.pc not in (POLL, 0x00817F):
            raise ValueError("Expected the successful command poll or the saved task")
        start = self.pc
        if interrupt_pc is not None:
            self.run(start, stop=(interrupt_pc,), limit=10000)
            self.interrupt(interrupt_pc, first)
            if self.trace.dma:
                raise ValueError("Expected the inhibited transfer path")
        self.run(interrupt_pc or start, stop=(WAIT,), limit=10000)
