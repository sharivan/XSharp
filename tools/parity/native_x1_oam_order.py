"""Trace the X1 producer and consumer without replacing either.

Only the stage palette, assembly metadata and per-pixel winners of a local
comparison are needed. Never persist tile planes, screen buffers or WRAM.
"""
from dataclasses import dataclass
from struct import unpack

import native_x1_stage_composition as stages
from native_probe import Probe


def require(ok, reason):
    if not ok:
        raise ValueError(reason)


@dataclass(frozen=True)
class Part:
    owner: int
    index: int
    piece: int
    x: int
    y: int
    size: int
    name: int
    attr: int

    @property
    def priority(self):
        return self.attr >> 4 & 3

    @property
    def palette(self):
        return self.attr >> 1 & 7


@dataclass(frozen=True)
class Packing:
    queues: tuple
    consumed: tuple
    accepted: tuple
    prefix: int
    previous: int
    count: int
    clipped: int
    capacity: bool

    def parts(self, owner):
        return tuple(part for part in self.accepted if part.owner == owner)


class Provenance(list):
    """Observe X before the writer reuses it as the low OAM cursor."""

    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.records = []
        self.items = []
        self.rejected = 0

    def append(self, pc):
        super().append(pc)
        if pc == 0x80D6BD:
            require((self.cpu.m, self.cpu.ix, self.cpu.db) == (8, 16, 0x8D), "Bad actor read modes")
            self.records.append(self.cpu.x)
            self.next_piece = 0
        elif pc == 0x80D72B:
            self.next_piece += 1
        elif pc == 0x80D730 and self.cpu.p & 1:
            self.rejected += 1
        elif pc == 0x80D745:
            require(self.cpu.x == self.cpu.byte(0xE4) * 4, "Wrong OAM cursor")
            self.items.append((self.records[-1], self.cpu.x // 4, self.next_piece - 1))


def submit(cpu, slots):
    """Call the ordinary gate for each supplied slot, in caller order."""
    for slot in slots:
        cpu.d = slot
        cpu.run(0x8280B4)


def pack(cpu, *, full=False):
    """Read the six pointer queues, then run the entire ordinary display list writer."""
    queues = tuple(tuple(cpu.word(0x920 + group * 64 + i * 2)
                         for i in range(cpu.byte(0xE7 + group))) for group in range(6))
    previous = cpu.byte(0xE3)
    before = cpu.trace
    cpu.trace = source = Provenance(cpu)
    try:
        if full:
            # At capacity $D77B removes two JSR returns with PLX. Stop
            # before the outer RTS and check the actual hardware stack
            # instead of asking Probe to pair them with normal returns.
            saved = cpu.s, cpu.db, cpu.p
            cpu.d = 0
            cpu.run(0x80D585, stop=(0x80D5F4,), limit=30000)
            require(cpu.pc == 0x80D5F4 and (cpu.s, cpu.db, cpu.p) == saved, "Bad capacity exit")
            require(0x80D77B in source and 0x80D77C in source, "Both PLX operations required")
        else:
            stages._render(cpu)
    finally:
        cpu.trace = before
    count = cpu.byte(0xE3)
    require(all(cpu.byte(a) == 0 for a in range(0xE4, 0xED)), "Unconsumed list")
    parts = []
    for owner, index, piece in source.items:
        row = stages._oam(cpu, index)
        parts.append(Part(owner, index, piece, row["x"], row["y"], row["size"],
                          int(row["tile"], 16), int(row["attribute"], 16)))
    prefix = count - len(parts)
    require([part.index for part in parts] == list(range(prefix, count)), "Noncontiguous packing")
    return Packing(queues, tuple(source.records), tuple(parts), prefix, previous, count,
                   source.rejected, 0x80D77B in source)


def publish(cpu):
    """Check the next admitted ordinary publication, with fixed OAM address and no rotation."""
    stages._publish(cpu)
    require(all(stages._port(cpu, port) == [0] for port in (0x2102, 0x2103)), "Unexpected OAM start")
    return list(stages._dma(cpu))[0]


def line_load(cpu, line):
    """Conservative count including the HUD. Do not claim winners on saturated lines."""
    require(0 <= line < 224, "Line outside 224-line mode")
    visible = []
    for slot in range(128):
        row = stages._oam(cpu, slot)
        if ((line - row["y"]) & 255) < row["size"]:
            visible.append(row["size"])
    return len(visible), sum(visible) // 8


def mode1_high_bg3(obj_priority, opaque):
    """Winner for BGMODE $09 after OBJ arbitration, without windows or color math."""
    order = ("BG3H", "OBJ3", "BG1H", "BG2H", "OBJ2",
             "BG1L", "BG2L", "OBJ1", "BG3L", "OBJ0")
    require(obj_priority in range(4), "Unknown OBJ priority")
    require(set(opaque) <= {layer for layer in order if layer.startswith("BG")}, "Bad BG")
    return next(layer for layer in order if layer == f"OBJ{obj_priority}" or layer in opaque)


class ObjResource:
    """Use one actual stage object job and its private staging worker.

    The samples are only meaningful while every selected tile and palette
    belongs to this job. Reject mixed input instead of guessing an address.
    """

    def __init__(self, image, stage, selector, resource):
        video = Probe(image, db=0x86)
        video.run(0x80801F, stop=(0x808052,), limit=3000)
        require(stages._port(video, 0x2101) == [3], "Expected OBSEL $03")
        video.run(0x8088EC)
        require(stages._port(video, 0x2105) == [9], "Expected BGMODE $09")
        data = stages.objects.catalogue("X1", image)
        address = data["stages"][stage]["selectors"][selector]
        group, = [item for item in data["loadSets"] if item["address"] == address]
        record, = [item for item in group["records"] if item["resource"] == f"{resource:02X}"]
        self.first = record["stagingOffset"]
        self.last = self.first + stages.resources.descriptor("X1", image, resource)[2]
        self.palette = record["adjustment"] // 16
        runtime, batches = stages.objects.probe_set("X1", image, data, stage, selector)
        self.metadata = [(addr, val) for addr, val in runtime.writes
                         if 0x7F8200 <= addr < 0x7F8400 or 0x300 <= (addr & 0xFFFF) < 0x500]
        self.queue = [unpack("<BHHHB", raw) for _, batch in batches for raw in batch]
        self.worker = stages.resources.probe("X1", image, resource, base=self.first)[0]

    def seed(self, cpu):
        for addr, value in self.metadata:
            cpu.put(addr, value)

    def sample(self, part):
        """Yield the opaque screen coordinates and CGRAM indices of a packed part."""
        require(part.palette == self.palette, "Unexpected palette")
        for cy in range(part.size // 8):
            for cx in range(part.size // 8):
                name = ((part.name + cx) & 15) | ((part.name + 16 * cy) & 240)
                dest = 0x6000 + (part.attr & 1) * 0x1000 + name * 16
                base, = [source + 2 * (dest - at) for control, at, count, source, bank in self.queue
                         if control == 128 and bank == 127 and at <= dest and 2 * (dest - at) + 32 <= count]
                require(self.first <= base <= self.last - 32, "Sample outside the staged resource")
                for v in range(8):
                    offset = 0x7F0000 + base + 2 * v
                    planes = [self.worker.byte(offset + delta) for delta in (0, 1, 16, 17)]
                    for u in range(8):
                        color = sum((byte >> (7 - u) & 1) << k for k, byte in enumerate(planes))
                        if not color:
                            continue
                        dx, dy = 8 * cx + u, 8 * cy + v
                        x = part.x + (part.size - 1 - dx if part.attr & 64 else dx)
                        y = (part.y + (part.size - 1 - dy if part.attr & 128 else dy)) & 255
                        if 0 <= x < 256 and y < 224:
                            yield (x, y), 128 + 16 * part.palette + color

    def owners(self, cpu, packing):
        """Keep the first opaque OAM item for each owner, independent of OBJ priority."""
        result = {}
        for part in packing.accepted:
            pixels = result.setdefault(part.owner, {})
            for point, index in self.sample(part):
                word = cpu.word(0x300 + 2 * index)
                color = tuple((word >> (5 * channel)) & 31 for channel in range(3))
                pixels.setdefault(point, (part, color))
        return result

    def vram(self):
        """Unpublished local view limited to this resource. Use only with checked parts."""
        memory = bytearray(65536)
        for control, at, count, source, bank in self.queue:
            if control == 128 and bank == 127 and self.first <= source < self.last:
                require(source + count <= self.last and 2 * at + count <= 65536, "Transfer split needed")
                memory[2 * at:2 * at + count] = bytes(
                    self.worker.byte(0x7F0000 + source + delta) for delta in range(count))
        return memory


def cross_check(cpu, packing):
    """Match the independent trilogy projection to the CPU entries and high table."""
    import native_obj_order as common

    actors = tuple(common.Submission(
        d, cpu.byte(d + 0x12), cpu.word(d + 5), cpu.word(d + 8), cpu.byte(d + 0x11),
        cpu.byte(d + 0x16), cpu.byte(d + 0x17), cpu.byte(d + 0x18), cpu.byte(d + 0x19))
        for d in packing.consumed)
    camera = cpu.word(0x1E4D), cpu.word(0x1E50)
    predicted = common.project("X1", cpu.image, actors, camera, packing.prefix)
    memory = bytes(cpu.byte(a) for a in range(0x700, 0x920))
    entries = common.unpack(memory)
    for estimate, actual in zip(predicted, packing.accepted, strict=True):
        entry = entries[actual.index]
        require(entry == common.Entry(actual.index, actual.x, actual.y,
                                      actual.name, actual.attr, actual.size), "OAM unpack")
        require((estimate.owner, estimate.part, estimate.entry) ==
                (actual.owner, actual.piece, entry), "Assembly did not match CPU packing")
    return memory


def display_request(cpu, scheduler=0, irq=0):
    """Test an ordinary NMI up through its display call, before any controller handling.

    Use a private copy so that a withheld test and an admitted test can
    start with exactly the same CPU-produced buffer and display requests.
    """
    display = Probe(cpu.image, db=0x86)
    display._ram = cpu._ram.copy()
    require(display.byte(0xBA1) == display.byte(0xBA5) == 0, "Expected ordinary display selector")
    display.put(0x4210, 0x80)
    display.put(0xB9D, scheduler)
    display.put(0xBA0, irq)
    display.run(0x808168, stop=(0x808188,), limit=6000)
    require(display.byte(0xB9E) == (cpu.byte(0xB9E) + 1) & 255, "Missed video clock")
    sent = list(stages._dma(display))
    if sent:
        require(sent[0] == (0, 4, None, 0x700, 544), "Expected complete OAM transfer first")
        require(all(stages._port(display, port) == [0] for port in (0x2102, 0x2103)), "OAM rotation")
    return bool(sent)
