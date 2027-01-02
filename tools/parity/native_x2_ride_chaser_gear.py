"""B79. Drive the singleton, player, armor and packer on a stage 07 foreground."""
from dataclasses import dataclass
from struct import unpack

import native_object_programs as programs
from native_cx4_bridge import SynchronousMath
from native_cx4_segments import signed
from native_obj_order import Submission
from test_x2_bank02_vehicle import VEHICLE, dispatch, placed
from test_x2_crab_rematch import drain
from test_x2_intro_arrival import PLAYER
from test_x2_slidame_contact import Watch, fork
from test_x2_snail_capture import pack

FIXED = (0xB08, 0xB28, 0xAE8)
LOADOUTS = (0, 15, 1, 2, 4, 8)
SPEEDS = (0, 1, 256, 456, 512, 864, 896, 960, 1024, 1152, 1184, 1536, -896, -960, -1536)


@dataclass(frozen=True, slots=True)
class Division:
    speed: int
    divisor: int
    result: int
    instructions: int


class Crest(SynchronousMath):
    """The crest is the only HG51B request accepted by this control."""

    def execute(self, p, pc):
        if ((self.page, pc) != (2, 5) or len(self.pages) != 2 or
                not set(range(0x7F80, 0x7F86)).issubset(self.loaded)):
            raise ValueError("Expected the complete operands and page of command 02:05")
        d = self.core
        n, divisor = d.gpr[:2]
        if n & 255 or n > 0x800000 or divisor not in (236, 251):
            raise ValueError("Unexpected crest arguments")
        d.hits.clear()
        d.decisions.clear()
        d.run(0x205, limit=5000)
        if d.pending is not None or d.stack or d.bus:
            raise ValueError("Unexpected command I/O or return")
        result = signed(d.gpr[0])
        self.calls.append(Division(n >> 8, divisor, result, sum(d.hits.values())))
        p.put(0x7F80, result, 3)
        self.loaded.clear()
        self.pages.clear()


def signed16(v):
    return (v ^ 0x8000) - 0x8000


def center(p, slot):
    return tuple((p.word(slot+i) << 8) + p.byte(slot+i-1) for i in (5, 8))


def reads(p):
    end = p.word(0xA4)
    if end % 8 or end > 256:
        raise ValueError("Unexpected player transfer length")
    result = []
    for dest in range(0x500, 0x500+end, 8):
        mode, target, size, low, bank = unpack("<BHHHB", bytes(p.byte(dest+i) for i in range(8)))
        result.append((mode, target, size, bank << 16 | low))
    return tuple(result)


def requests(p):
    slots, headers = pack(p)
    rows = []
    for i, slot in enumerate(slots):
        x, y, attr, bias, flips, group, pose = headers[slot]
        rows.append(Submission(slot, i, x, y, attr | flips, group, pose, bias))
    return tuple(rows)


@dataclass(frozen=True, slots=True)
class Step:
    tick: int
    player: tuple
    vehicle: tuple
    velocity: tuple
    grade: tuple
    phase: int
    action: int
    pilot: tuple
    selector: int
    body: tuple
    queue: tuple
    dma: tuple
    crest: tuple
    events: tuple
    terrain: tuple
    contact: tuple


def keys(mode, t):
    if mode == 0 and t >= 2:
        return 0x100, 0
    if mode == 1 and t >= 20:
        return 0x200, 0
    if mode == 2 and t == 22:
        return 0x800, 0x8000
    if mode == 4 and 35 <= t < 74:
        return 0x80, 0
    return 0, 0


class Stage:
    def __init__(self, image, firmware):
        self.image, self.firmware = image, firmware
        # Stage 07 checkpoint one requests selector two. Only the $23
        # object header is carried into the isolated actor fixture.
        table = programs.catalogue("X2", image)
        task, _ = programs.probe_set("X2", image, table, 7, 2)
        self.hull = task.byte(0x7F8223), task.byte(0x7F8323)
        self.markers = {}
        for event, p in placed(image):
            p.put(0x7F8223, self.hull[0])
            p.put(0x7F8323, self.hull[1])
            p.put(0x1F22, 2)
            p.run(0xCE41, limit=1400)
            p.put(0xC3, 0x81)
            p.put(0x7F5E, 0)
            self.markers[event.index] = p

    def start(self, index, bits):
        p = fork(self.markers[index])
        p.d = PLAYER
        p.put(PLAYER+1, 2)
        p.put(PLAYER+4, 128)
        p.put(PLAYER+7, 64)
        p.put(PLAYER+14, 1)
        p.put(PLAYER+0x31, 0x9609, 2)
        p.put(PLAYER+0x69, 64)
        p.put(PLAYER+0x2B, 4)
        p.put(0x1FD0, bits)
        p.run(0x89573, stop={0x8957F})
        p.run(0x8C335, limit=2000)
        if 0x8C339 not in p.trace or (0x8C344 in p.trace) != bool(bits & 1):
            raise AssertionError("Unexpected gear initialization")
        p.d = 0
        return p

    def divide(self, previous, vx):
        p = fork(self.markers[15])
        p.d = VEHICLE
        p.put(VEHICLE+0x35, 4 | previous << 8, 2)
        p.put(VEHICLE+0x10, 4)
        p.put(VEHICLE+0x1A, vx, 2)
        device = Crest(self.image, self.firmware)
        with device.attach(p):
            p.run(0x2A381, limit=2000)
        call, = device.calls
        if 0x7E2683 not in p.trace or p.word(VEHICLE+0x1C) != call.result & 65535:
            raise AssertionError("Crest result was not committed")
        return call

    def motion(self, mode=0, bits=15, end=153, index=15, *, phase=0, sounds=None):
        p = self.start(index, bits)
        device = Crest(self.image, self.firmware)
        for t in range(end+1):
            # Keep all actor centers in the view and clear only the queues.
            if t:
                x, y = p.word(VEHICLE+5), p.word(VEHICLE+8)
                for addr, value in ((0x1E5D,x-128), (0x1E60,y-112), (0x1E66,x-128), (0x1E68,x+1024)):
                    p.put(addr, value, 2)
            for a in range(0xE8, 0xEE):
                p.put(a, 0)
            drain(p)
            p.d = 0
            terrain = []
            if sounds is not None or (mode == 0 and bits == 15 and t in range(58, 63)):
                def observe(pc):
                    if sounds is not None and pc in (0x851E, 0x8549):
                        sounds.append((t, pc, p.a & 255))
                    if pc in (0x8D15D, 0x8D451):
                        terrain.append((pc, p.word(0), p.word(2), p.a & 255))
                    if pc == 0x8D52A:
                        terrain.append((pc, p.byte(0x0E), p.byte(0), p.a & 255))
                p.trace = Watch(observe)
            count = len(device.calls)
            with device.attach(p):
                dispatch(p, (t + phase) & 255, *keys(mode, t))
            trace = p.trace[:]
            p.trace = []
            if t >= 2:
                p.d = 0
                p.run(0xCE9F, stop={0xCEAB}, limit=15000)
                trace.extend(p.trace)
                p.d = 0
                p.run(0xCF80, limit=4000)
                trace.extend(p.trace)
                p.d = 0
            pilot = (p.byte(PLAYER+22), p.byte(PLAYER+23) & 127, p.byte(PLAYER+17))
            hull = (p.byte(VEHICLE+22), p.byte(VEHICLE+23) & 127, p.byte(VEHICLE+17))
            yield Step(t, center(p, PLAYER), center(p, VEHICLE),
                       tuple(signed16(p.word(VEHICLE+i)) for i in (26, 28)),
                       tuple(p.byte(VEHICLE+i) for i in (53,54)),
                       p.byte(VEHICLE+2), p.byte(PLAYER+2), pilot, p.byte(PLAYER+0x7B), hull,
                       requests(p), reads(p), tuple(device.calls[count:]),
                       tuple(pc for pc in trace if pc in (0x2A435, 0x2A43E, 0x2A4A5, 0x8962D, 0x8B3A4,
                                                         0x8B3AA, 0x8C6D2, 0x8C9C1, 0x894C1, 0x182FA,
                                                         0x2A3DF, 0x2A77F, 0x2A41C, 0x2A429, 0x2A381, 0x2A3B7)),
                       tuple(terrain), (p.byte(VEHICLE+0x2B), p.byte(VEHICLE+0x2E)))
