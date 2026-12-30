"""ENG-20261229-07. Link X3 USA submissions, CX4 output and next OAM transfer."""

from collections import defaultdict
import csv
from dataclasses import dataclass

from linux_movie_audit import require
from native_obj_order import Submission, address, project, unpack
from native_x3_catfish_scenes import word

# Next PC after each JSR. The 65816 stacks one less.
RETURNS = (0x8EC6, 0x8EDD, 0x8EF4, 0x8F0C, 0x8F23, 0x8F3A)
FIXED = {0x8F4F: 0x0B08, 0x8F5F: 0x0B28, 0x8F6F: 0x0AE8, 0x8FEC: 0x09D8}
SELECTORS = (10, 0, 2, 4, 6, 8)
NMI, DMA, START, PACK, GO, DONE = (0x7E2000, 0x7E2043, 0x038DAE, 0x038F70, 0x038DEC, 0x038DF0)


@dataclass(frozen=True)
class Command:
    start: int
    logic: int
    camera: tuple
    reserve: int
    actors: tuple
    kinds: tuple
    trigger: int
    returned: int

    def project(self, image):
        return project("X3", image, self.actors, self.camera, self.reserve)


def read_events(folder):
    with (folder/"events.csv").open(encoding="utf-8", newline="") as stream:
        return [dict((key, int(v)) for key, v in row.items()) for row in csv.DictReader(stream)]


def timeline(rows):
    """Group all six queues and intervening direct calls before associating any picture."""
    begin = go = None
    commands, uploads, ports = [], [], defaultdict(dict)
    for e in rows:
        at, t = e["at"], e["frame"]
        if at == DMA:
            uploads.append(t)
        elif at == START:
            require(begin is None and go is None, "Reentrant command")
            begin, actors, kinds = e, [], []
        elif at == PACK:
            require(begin is not None and go is None, "Submission outside a list")
            caller, owner = e["caller"], e["x"]
            if caller in FIXED:
                require(FIXED[caller] == owner, "Different fixed slot")
                queue = "fixed"
            else:
                queue = SELECTORS[RETURNS.index(caller)]
            actors.append(Submission(owner, queue, e["px"], e["py"], e["attr"],
                                     e["group"], e["pose"], e["bias"]))
            kinds.append(e["id"])
        elif at == GO:
            require(begin is not None and go is None, "Unmatched command trigger")
            go = t
        elif at == DONE:
            require(begin is not None and go is not None, "Unmatched command return")
            commands.append(Command(begin["frame"], begin["logic"], (begin["camx"], begin["camy"]),
                                    begin["held"], tuple(actors), tuple(kinds), go, t))
            begin = go = None
        elif at != NMI:
            ports[t][at & 0xFFFF] = e["value"]
    require(begin is None and go is None, "Incomplete command")
    return tuple(commands), tuple(uploads), dict(ports)


def check_queues(command, sample):
    """Independent last low-WRAM image of each pointer list and its live source fields."""
    t = command.start
    counts = [0]*6
    order = []
    require(command.camera == (word(sample, 0x1E5D), word(sample, 0x1E60)), f"Camera {t}")
    for actor, kind in zip(command.actors, command.kinds, strict=True):
        p = actor.owner
        if actor.queue == "fixed":
            order.append(3+tuple(FIXED.values()).index(p))
        else:
            i = SELECTORS.index(actor.queue)
            order.append(i if i < 3 else i+4)
            selector = sample[p+18]
            require((10 if selector & 128 else selector) == actor.queue, f"Selector {t} ${p:04X}")
            row = 0x700+64*i+2*counts[i]
            require(counts[i] < 32 and word(sample, row) == p, f"Queue {t} ${p:04X}")
            counts[i] += 1
        require((word(sample, p+10), word(sample, p+5), word(sample, p+8),
                 sample[p+17], sample[p+22], sample[p+23], sample[p+24]) ==
                (kind, actor.x, actor.y, actor.attr, actor.group, actor.pose, actor.bias),
                f"Live slot {t} ${p:04X}")
    require(order == sorted(order), f"Unexpected traversal at {t}")


def execute(image, command):
    """Execute the USA CPU packer and command zero, retaining only occupied entries."""
    from native_cx4_segments import SegmentProbe
    from native_sprite_assemblies import probe

    require(command.reserve % 4 == 0 and len(command.actors) <= 64, "Unexpected HUD or list size")
    unit = SegmentProbe(image, None)
    for n, actor in enumerate(command.actors):
        cpu = probe("X3", image, actor.group, actor.pose, address("X3", image, actor),
                    attr=actor.attr, x=actor.x, y=actor.y, tile=actor.bias, count=n)
        for at, value in cpu.writes:
            if 0x6220 <= at & 0xFFFF <= 0x6620:
                unit.data[at & 0xFFF] = value
    for offset, coord in zip((0x621, 0x623), command.camera, strict=True):
        unit.data[offset:offset+2] = coord.to_bytes(2, "little")
    unit.data[0x626] = command.reserve
    unit.data[0x627:0x629] = (command.reserve*4).to_bytes(2, "little")
    unit.data[0x629] = command.reserve//4
    accepted = []

    def visit(device):
        if device.pc == 0x96:
            # R15 is the current record pointer, R10 its remaining count.
            record = (device.gpr[15]-0x220)//16
            accepted.append((record, device.gpr[10], device.dpr//4))

    unit.run(0, limit=80000, visit=visit)
    output = unpack(unit.data[:544])
    projected = command.project(image)
    counts = [image[((p >> 16) & 127)*32768+(p & 32767)]
              for p in (address("X3", image, actor) for actor in command.actors)]
    require(len(accepted) == len(projected) and
            all((p.record, counts[p.record]-p.part, p.entry.slot, p.entry) == (r, left, slot, output[slot])
                for p, (r, left, slot) in zip(projected, accepted, strict=True)), "Different CX4 output")
    require(all(e.y == 240 for e in output[command.reserve+len(projected):]), "Hidden tail changed")
    return projected


def match(image, command, oam):
    output = unpack(oam)
    placed = command.project(image)
    return (all(p.entry == output[p.entry.slot] for p in placed) and
            all(e.y == 240 for e in output[command.reserve+len(placed):]))


def repack(image, actors, camera):
    """Run the real selector for each candidate and rebuild the order in a scratch bus.

    Reuses no recorded queue counts, pointers or output records. The caller
    chooses the order of visits and supplies the already accepted candidates.
    Fixed slots pass their direct checks independently of this selector.
    """
    from native_cx4_segments import SegmentProbe
    from native_probe import Probe

    class Host(Probe):
        def _write(self, addr, value, bits):
            super()._write(addr, value, bits)
            if 0x066000 <= addr < 0x06662A:
                self.put(addr, value, bits//8)

    p = Host(image, db=6)
    owners = {}
    for actor in actors:
        slot = actor.owner
        require(slot not in owners and 0x9D8 <= slot <= 0x1FE0, "Expected distinct actors")
        owners[slot] = actor
        p.d = slot
        p.put(slot, 1)
        p.put(slot+5, actor.x, 2)
        p.put(slot+8, actor.y, 2)
        p.put(slot+17, actor.attr)
        p.put(slot+22, actor.group)
        p.put(slot+23, actor.pose)
        p.put(slot+24, actor.bias)
        if actor.queue == "fixed":
            require(slot in FIXED.values(), "Unexpected direct control")
            p.put(slot+14, 0x81)
        else:
            require(actor.queue in (*SELECTORS, 12) or 128 <= actor.queue <= 255, "Unknown selector")
            p.put(slot+18, actor.queue)
            p.run(0x02D65B)
            require(p.byte(slot+14) == 0x81, "Lost camera admission")

    p.d = 0
    p.put(0x1E5D, camera[0], 2)
    p.put(0x1E60, camera[1], 2)
    p.put(0x1F22, 0x0406, 2)
    ordered = []

    class Stop:
        def __contains__(self, pc):
            if pc == PACK:
                actor = owners[p.x]
                caller = p.word(p.s+1)+1
                if actor.queue == "fixed":
                    require(FIXED[caller] == p.x, "Unexpected fixed order")
                else:
                    require(SELECTORS[RETURNS.index(caller)] ==
                            (10 if actor.queue & 128 else actor.queue), "Different selector")
                ordered.append(actor)
            return pc == 0x038DE3

    p.run(0x038DA0, stop=Stop(), limit=30000)
    require(p.byte(0x6620) == len(ordered) and p.byte(0x6626) == 16, "Different command header")
    unit = SegmentProbe(image, None)
    for pos in range(0x220, 0x62A):
        unit.data[pos] = p._ports.get(0x6000+pos, 0)
    unit.run(0, limit=80000)
    output = unpack(unit.data[:544])
    placed = project("X3", image, ordered, camera, 16)
    require(unit.hits[0x96] == len(placed) and all(output[v.entry.slot] == v.entry for v in placed),
            "Ordered CPU and device pass disagree with projection")
    return tuple(ordered), placed


def coverage(folder, t, command, image, state, ports, owners):
    """Return first source row and visible/covered row counts after checking real pixels.

    Check earlier entries from the complete physical OAM, including HUD slots.
    Only borrowed measurements are read. The routine returns no image data.
    """
    from collections import Counter
    from PIL import Image
    from linux_probe_series import descriptor, lookup
    from linux_x2_water import rgb5
    from native_obj_order import ink, mode1_winner, row_budget

    require([ports[a] for a in (0x2102, 0x2103, 0x2105, 0x212C, 0x212D, 0x2131)] ==
            [0, 0, 9, 0x13, 0, 0], f"Unexpected display setup at {t}")
    oam, vram, colors = ((folder/f"{t}-{d}.bin").read_bytes() for d in ("OAM", "VRAM", "CGRAM"))
    entries = unpack(oam)
    assigned = {p.entry.slot: p.owner for p in command.project(image)}
    with Image.open(folder/f"native-{t}.png") as img:
        screen = img.convert("RGB")
    require(screen.size == (256, 224), "Unexpected observed view")
    checked = set()
    first = {}
    counts = {owner: defaultdict(Counter) for owner in owners}
    for e in entries:
        owner = assigned.get(e.slot)
        if owner not in owners:
            continue
        for dy in range(e.side):
            y = (e.y+dy) & 255
            if y >= 224:
                continue
            if y not in checked:
                n, tiles = row_budget(entries, y)
                require(n <= 32 and tiles <= 34, f"Line {y} needs a separate overflow test")
                checked.add(y)
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                i = ink(e, vram, x, y)
                if i == 0:
                    continue
                first[owner] = min(y, first.get(owner, y))
                if any(ink(old, vram, x, y) for old in entries[:e.slot]):
                    continue
                layers = {}
                values = {"OBJ"+str(e.priority): i}
                for layer, offset in ((1, 0x1E5D), (2, 0x1E9D)):
                    u, v = word(state, offset)+x, word(state, offset+3)+y+1
                    _, attr = descriptor(vram, layer, u, v)
                    if color := lookup(vram, attr, u, v):
                        high = bool(attr & 0x2000)
                        layers[layer] = high
                        values[f"BG{layer}{'H' if high else 'L'}"] = color
                winner = mode1_winner(9, e, layers)
                actual = rgb5(screen.getpixel((x, y)))
                require(actual == word(colors, values[winner]*2), f"Screen {t} pixel {x},{y}")
                counts[owner][winner][y] += 1
    return {a: (first.get(a), {w: (min(rows), max(rows), sum(rows.values()))
                               for w, rows in counts[a].items()}) for a in owners}
