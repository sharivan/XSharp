"""B169. X2 USA Stage 06 shell publication and small object admissions.

Keep page buffers and opaque samples in memory. No capture or display device.
"""
from dataclasses import dataclass
from hashlib import sha256
from struct import unpack
from types import SimpleNamespace

import native_cx4_segments as hg
import native_layouts as layouts
import native_materials as materials
import native_obj_order as obj
import native_object_programs as programs
import native_resource_streams as streams
import native_sprite_assemblies as sprites
from native_x2_moth_parts import Allocation, game, opening
from test_x2_bank07_snail_entry import BODY, room
from test_x2_snail_alignment import observe_body, parameters, transfers
from test_x2_snail_capture import fork
from test_x2_snail_trail import SMALL, pos, prepare, speed, visit

BANK = "02f3986b0d9279eaa382c58cbeca1f7071b532b893bc21acebe1963b7523d50d"
CAMERA = (5376, 512)
DIRECT = ((-1, 0),) * 3
ZERO = ((0, 0),) * 3
PLUME = ((0, 0), (0, 1), (0, 1))
DIVE = ((164, 0), (188, 0), (188, 0))


def bounds(dots):
    if not dots:
        return ()
    xs, ys = zip(*dots)
    return len(xs), min(xs), min(ys), max(xs), max(ys)


def packed(page):
    """Map opaque 4 bpp source coordinates to the original palette nibble."""
    return {(x, y): v for y in range(48) for x in range(48)
            if (v := page[24*y+x//2] >> (4*(x % 2)) & 15)}


def floor(image):
    """Look up both sides of the floor and roof in the placed stage."""
    spec = layouts.GAMES["X2"]
    level = layouts.pointer_rows(image, spec)[6]
    layer = layouts.read_layer(layouts.Footprint(image), spec, level, False, descriptors=False)
    cpu = materials.load_cpu("X2", image, layer, level[4])
    for x in (5584, 5424):
        for y in (527, 528, 703, 704):
            scene = layer.layout.grid[x//256 + layer.layout.width*(y//256)]
            word = layer.map_words(scene)[(x//16) % 16 + 16*((y//16) % 16)]
            yield x, y, word, materials.sample(cpu, "X2", (x, y), word, level[4])


class Stage:
    def __init__(self, image, firmware):
        self.image = image
        self.firmware = firmware
        self.ready = game.cx.Ready(image)
        table = programs.catalogue("X2", image)
        selector = table["stages"][6]["selectors"][8]
        target, = [g for g in table["loadSets"] if g["address"] == selector]
        if (selector, [r["resource"] for r in target["records"]]) != ("2A:BA3D", ["2E", "87", "30"]):
            raise ValueError("Changed Stage 06 arena set")
        # The metadata service simulates worker completion. Execute the two
        # workers independently and consume only the relevant scatter records.
        self.cpu, batches = programs.probe_set("X2", image, table, 6, 8)
        if (self.cpu.word(0x7F805C), self.cpu.word(0x7F810E), self.cpu.byte(0x7F832E)) != (0, 0x1E00, 41):
            raise ValueError("Unexpected staging offset or body palette")
        body = self.worker(0x2E, 0, 0x1E00)
        self.data = self.worker(0x87, 0x1E00, 0x1200)
        if sha256(self.data[0x900:]).hexdigest() != BANK:
            raise ValueError("The staged shell pages differ from the field build")
        self.pages = (self.data[0x900:0xD80], self.data[0xD80:])
        self.vram = bytearray(65536)
        loaded = 0
        for _, batch in batches:
            for raw in batch:
                mode, dest, size, source, bank = unpack("<BHHHB", raw)
                if source >= len(body):
                    continue
                if (mode, source, bank, dest) != (128, loaded, 127, 0x7000+((loaded+511)//512)*256):
                    raise ValueError("Unexpected body scatter")
                loaded += size
                self.vram[2*dest:2*dest+size] = body[source:loaded]
        if loaded != len(body):
            raise ValueError("Missing body tiles")
        self.cache = {}

    def worker(self, resource, base, size):
        if streams.descriptor("X2", self.image, resource)[2] != size:
            raise ValueError("Unexpected resource length")
        cpu = streams.probe("X2", self.image, resource, base=base)[0]
        return bytes(cpu.byte(0x7F0000 + base + i) for i in range(size))

    def seed(self, p):
        for start, end in ((0x7F8000, 0x7F8400), (0x400, 0x500)):
            for a in range(start, end):
                p.put(a, self.cpu.byte(a))
        for k, value in enumerate(self.data):
            p.put(0x7F1E00+k, value)

    def band(self, i, angle, page):
        """Run the selected rotation band. Preserve both 64-byte row tails."""
        if (i, angle, page) not in self.cache:
            d = hg.SegmentProbe(self.image, self.firmware)
            d.gpr[:8] = parameters(i, angle)[1]
            d.data[0x600:0xA80] = self.pages[page]
            if angle == 0:
                d.run(0x700, stop=(0x742,), limit=150000)
                if (d.pc, *d.gpr[9:11]) != (0x742, 0, 4095):
                    raise ValueError("Unexpected zero-angle coefficients")
                d.run(0x742, limit=150000)
            else:
                d.run(0x700, limit=150000)
            base = 512*i
            expected = {base+256*j+k for j in range(2) for k in range(192)}
            if d.bus or set(d.stores) != expected or set(d.stores.values()) != {8}:
                raise ValueError("Unexpected rotation stores")
            self.cache[i, angle, page] = bytes(d.data[base:base+512])
        return self.cache[i, angle, page]

    def publish(self, shown):
        """Apply only the six queued 192-byte runs to the local OBJ test plane."""
        vram = self.vram.copy()
        for i, (angle, page) in enumerate(shown):
            if angle == -1:
                source = 0x480*page+384*i
                stripe, stride = self.data[source:source+384], 192
            else:
                stripe, stride = self.band(i, angle, page), 256
            for j in range(2):
                dest = 0xE000+512*(2*i+j)
                vram[dest:dest+192] = stripe[stride*j:stride*j+192]
        return vram

    def pack(self, p):
        """Preserve the ordered actor queue through the actual OAM command."""
        q = fork(self.ready)
        q.trace = []
        q._ram = p._ram.copy()
        ordered = opening.requests(q)
        slots = tuple(slot for _, slot in ordered)
        q.run(0xD25A, stop=(0xD29D,), limit=12000)
        camera = q.word(0x6621), q.word(0x6623)
        reserve = q.byte(0x6626)
        if (q.pc, q.trace.count(0xD42A), q.byte(0x6620), q.word(0x6627), camera) != (
                0xD29D, len(slots), len(slots), 4*reserve, CAMERA):
            raise ValueError("Unexpected Stage 06 host packing")
        inputs = []
        count = 0
        for index, (queue, slot) in enumerate(ordered):
            actor = obj.Submission(slot, queue, p.word(slot+5), p.word(slot+8), p.byte(slot+17),
                                   p.byte(slot+22), p.byte(slot+23) & 127, p.byte(slot+24))
            source = obj.address("X2", self.image, actor)
            base = 0x6220 + 16*index
            actual = (q.word(base), q.word(base+2), q.byte(base+4), q.byte(base+5), q.byte(base+6),
                      q.word(base+7) | q.byte(base+9) << 16)
            if actual != (actor.x, actor.y, actor.attr & 63, actor.bias, actor.attr & 192, source):
                raise ValueError("Host command differs from the actor fields")
            inputs.append(actor)
            count += len(tuple(sprites.parts("X2", self.image, source)))
        parts = obj.project("X2", self.image, inputs, camera, reserve)
        device = Allocation(self.image, None)
        device.measure(q, SimpleNamespace(parts=count, count=len(slots)), slots)
        actual = obj.unpack(device.data[:544])[reserve:device.cursor//4]
        if actual != tuple(item.entry for item in parts):
            raise ValueError("CX4 low or high table differs from the predicted pieces")
        return tuple(inputs), parts


def dots(stage, parts, shown):
    """World positions before backgrounds, math or display timing.

    Isolate this command's actors. Reject over-budget scanlines even
    before horizontal clipping. The reserved prefix has no HUD here.
    """
    entries = tuple(part.entry for part in parts)
    for y in range(224):
        sprites_on_row, tiles = obj.row_budget(entries, y)
        if sprites_on_row > 32 or tiles > 34:
            raise ValueError("Unexpected actor-only OBJ overflow")
    vram = stage.publish(shown)
    result = {}
    for part in parts:
        entry = part.entry
        samples = result.setdefault(part.owner, {})
        for k in range(entry.side):
            y = (entry.y+k) & 255
            if y >= 224:
                continue
            for x in range(max(0, entry.x), min(256, entry.x+entry.side)):
                value = obj.ink(entry, vram, x, y)
                if value:
                    samples.setdefault((x+CAMERA[0], y+CAMERA[1]), value & 15)
    return result


@dataclass(frozen=True)
class Shot:
    slot: int
    x: int
    y: int
    dx: int
    dy: int
    pose: int
    right: bool
    submitted: bool


def shot(p, slot, submitted):
    x, y, fx, fy = pos(p, slot)
    dx, up = speed(p, slot)
    return Shot(slot, 256*x+fx, 256*y+fy, dx, -up, p.byte(slot+23) & 127, bool(p.byte(slot+17) & 64),
                slot in submitted)


@dataclass(frozen=True)
class Sample:
    tick: int
    center: tuple
    group: int
    pose: int
    right: bool
    angle: int
    contact: int
    health: int
    requests: tuple
    published: tuple
    birth: tuple
    shots: tuple
    submissions: tuple
    parts: tuple


def publish(p, latest, previous):
    """Observe the actual queue. A request alone cannot publish its result."""
    commands = transfers(p)
    if not commands:
        return previous
    source = commands[0][3]
    if source == 0xC040:
        shown = tuple(latest)
        stride = 256
    elif source in (0x1E00, 0x2280):
        shown = ((-1, (source-0x1E00)//0x480),)*3
        stride = 192
    else:
        raise ValueError("Unexpected shell source")
    if None in shown or commands != [(128, 0x7000+256*i, 192, source+stride*i, 127) for i in range(6)]:
        raise ValueError("Unexpected shell row selection")
    return shown


def trace(stage, *, right=None, commits=(), end=None):
    """Use the installed entry and two established rush controls separately."""
    entry = right is None
    p = room(stage.image, 6) if entry else prepare(stage.image, right)
    stage.seed(p)
    latest = [None]*3
    shown = ()
    for t in range(end if end is not None else 692 if entry else 293):
        if entry:
            if t == 1:
                p.put(0x40, 0)
            for addr in range(0xE8, 0xEE):
                p.put(addr, 0)
            requests, _ = observe_body(p, t)
            births = []
        else:
            requests, _, _, births, before = visit(p, t)
            if births and (len(births) != 1 or before != [births[0][1]] or
                           [pc for pc in p.trace if pc in (0x07C038, 0x07B696, 0x00D008)] !=
                           [0x07C038, 0x07B696, 0x00D008]):
                raise ValueError("Changed pre-sweep birth order")
        writes = [(addr & 65535, value) for addr, value in p.writes if 0x6600 <= addr & 65535 < 0x6A80]
        if [a for a, _ in writes] != list(range(0x6600, 0x6A80))*len(requests):
            raise ValueError("Unexpected scratch data transfer order")
        pages = bytes(value for _, value in writes)
        for j, (i, data) in enumerate(requests):
            if (i, data) != parameters(i, data[0]):
                raise ValueError("Unexpected command parameters")
            index = stage.pages.index(pages[j*1152:(j+1)*1152])
            latest[i] = (data[0], index)
        shown = publish(p, latest, shown)
        submitted = tuple(slot for _, slot in opening.requests(p))
        shots = tuple(shot(p, slot, submitted) for slot in range(SMALL, SMALL+32*40, 32) if p.byte(slot))
        birth = tuple(births[0]) if births else ()
        if t in commits:
            actors, parts = stage.pack(p)
            if tuple(item.owner for item in actors) != submitted:
                raise ValueError("Changed admission order")
        else:
            parts = ()
        x, y, fx, fy = pos(p, BODY)
        yield Sample(t, (256*x+fx, 256*y+fy), p.byte(BODY+22), p.byte(BODY+23) & 127,
                     bool(p.byte(BODY+17) & 64), p.word(BODY+59), p.byte(BODY+43), p.byte(BODY+39),
                     tuple(requests), shown, birth, shots, submitted, parts)
