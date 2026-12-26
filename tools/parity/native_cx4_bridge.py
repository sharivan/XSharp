"""Connect isolated 65C816 port writes to the bounded CX4 math probe."""
from contextlib import contextmanager
from dataclasses import dataclass

from native_cx4_segments import SegmentProbe, SETUP
from native_probe import Probe


MATH = {(2, pc) for pc in (0x0D, 0x10, 0x13, 0x15, 0x1F)}


@dataclass(frozen=True)
class Call:
    page: int
    pc: int
    args: tuple
    result: tuple
    count: int


def cpu(game, image, direct):
    p = Probe(image, d=0, db=6)
    p.run(SETUP[game][1], limit=1400)
    p.put(0x7F5E, 0)
    p.put(0xC3, 0x81)
    p.d = direct
    return p


class SynchronousMath:
    """Complete a command during the start write. Busy and cache timing are external."""
    def __init__(self, image, firmware):
        self.core = SegmentProbe(image, firmware)
        self.calls = []
        self.page = 0
        self.pages = set()
        self.loaded = set()

    def write(self, address, value):
        if address in (0x7F4D, 0x7F4E):
            shift = 8*(address-0x7F4D)
            self.page = (self.page & ~(255 << shift)) | (value << shift)
            self.pages.add(address)
        elif 0x7F80 <= address < 0x7FB0:
            idx, byte = divmod(address-0x7F80, 3)
            shift = byte*8
            self.core.gpr[idx] = (self.core.gpr[idx] & ~(255 << shift)) | (value << shift)
            self.loaded.add(address)

    def execute(self, p, pc):
        if (self.page, pc) not in MATH or len(self.pages) != 2:
            raise ValueError(f"Unverified host page or command {self.page:04X}:{pc:02X}")
        length = 9 if pc == 0x0D else 6
        if not set(range(0x7F80, 0x7F80+length)) <= self.loaded:
            raise ValueError("Command relies on an unspecified argument byte")
        d = self.core
        d.hits.clear()
        d.decisions.clear()
        args = tuple(d.gpr[:length//3])
        d.run((self.page << 8) | pc, limit=5000)
        if d.pending is not None or d.stack or d.bus:
            raise ValueError("Unexpected I/O or return state")
        self.calls.append(Call(self.page, pc, args, tuple(d.gpr[:5]), sum(d.hits.values())))
        for i, value in enumerate(d.gpr):
            p.put(0x7F80+3*i, value, 3)
        self.loaded.clear()
        self.pages.clear()

    @contextmanager
    def attach(self, p):
        original = p._write

        def observe(addr, value, bits):
            start = len(p.writes)
            original(addr, value, bits)
            for bus, val in p.writes[start:]:
                address = p._address(bus)
                if address == 0x7F4F:
                    self.execute(p, val)
                elif address is not None and 0x7F40 <= address < 0x8000:
                    self.write(address, val)

        if "_write" in vars(p):
            raise ValueError("Host write hook already installed")
        p._write = observe
        try:
            yield self
        finally:
            del p._write
