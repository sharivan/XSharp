"""X1 CPU evidence and bounded PPU projections for water and power-plant lighting."""
import argparse
from hashlib import sha1, sha256
import json
from struct import unpack

import annotated_routines as asm
import native_object_programs as objects
import native_placements as placements
import native_resource_streams as resources
import native_stage_jobs as jobs
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-x1-stage-composition"
ACTOR = 0x0E68
EFFECT = 0x1928
EVENT = 0x1D08


def _check(test, reason):
    if not test:
        raise ValueError(reason)


def _at(address):
    return dict(address=asm.label(address), fileOffset=f"{asm.offset(address):06X}")


def _hex(value):
    return f"{value:02X}"


def _color(value):
    return f"{value & 0x7FFF:04X}"


def half_add(top, below):
    """BGR555. Both screens opaque, unclipped, no brightness correction."""
    return sum(((top >> k & 31) + (below >> k & 31)) // 2 << k for k in (0, 5, 10))


def subtract(word, channel):
    """BGR555, equal fixed-color channels and no halving."""
    return sum(max(0, (word >> k & 31) - channel) << k for k in (0, 5, 10))


def _port(cpu, port):
    return [value for address, value in cpu.writes if address & 65535 == port]


def _dma(cpu):
    """Capture the bus state immediately before each channel zero request."""
    reg = {}
    for address, value in cpu.writes:
        a = address & 65535
        if a == 0x420B and value == 1:
            dest = None
            if reg[0x4301] == 0x18:
                _check(reg[0x2115] == 0x80, "Expected word-swapped VRAM ports")
                dest = reg[0x2116] | reg[0x2117] << 8
            source = reg[0x4302] | reg[0x4303] << 8 | reg[0x4304] << 16
            yield reg[0x4300], reg[0x4301], dest, source, reg[0x4305] | reg[0x4306] << 8
        reg[a] = value


def _publish(cpu):
    """Run the ordinary display publisher with no pending interrupt work."""
    saved = cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.p
    _check((cpu.m, cpu.ix) == (8, 8), "Expected byte entry")
    cpu.d, cpu.db = 0, 0x80
    cpu.run(0x8083D9, limit=6000)
    for shadow, port in ((0xC0, 0x212C), (0xC1, 0x212D), (0xC9, 0x2130),
                         (0xCA, 0x2131), (0xC3, 0x420C)):
        _check(_port(cpu, port) == [cpu.byte(shadow)], f"Missed display register {port:04X}")
    _check(_port(cpu, 0x2112) == [cpu.byte(0xBE), cpu.byte(0xBF)], "BG3 vertical scroll mismatch")
    _check(_port(cpu, 0x2132) == [cpu.byte(0xCB + i) | (32 << i) for i in range(3)],
           "COLDATA channel mismatch")
    _check(list(_dma(cpu))[0] == (0, 4, None, 0x700, 544), "Expected OAM transfer first")
    cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.p = saved


def _channels(cpu):
    """Read the actual HDMA register writes in descending channel order."""
    regs = [(a & 65535, v) for a, v in cpu.writes if 0x4310 <= a & 65535 < 0x4380]
    channels = {}
    for channel in range(7, 0, -1):
        if not cpu.byte(0xC3) & 1 << channel:
            continue
        addresses = [0x4300 + 16 * channel + j for j in (0, 1, 2, 3, 4, 7)]
        _check([a for a, _ in regs[:6]] == addresses, "HDMA register order")
        mode, port, lo, hi, bank, other = [v for _, v in regs[:6]]
        del regs[:6]
        channels[channel] = mode, port, lo | hi << 8 | bank << 16, other
    _check(not regs, "Extra HDMA writes")
    return channels


def _oam(cpu, index):
    at = 0x700 + 4 * index
    high = cpu.byte(0x900 + index // 4) >> (2 * (index & 3)) & 3
    x = cpu.byte(at) - 256 * (high & 1)
    attribute = cpu.byte(at + 3)
    return dict(index=index, x=x, y=cpu.byte(at + 1), size=16 if high & 2 else 8,
                tile=_hex(cpu.byte(at + 2)), attribute=_hex(attribute),
                palette=attribute >> 1 & 7, priority=attribute >> 4 & 3)


def _pose(cpu, d):
    return dict(x=cpu.word(d + 5) - cpu.word(0x1E4D), y=cpu.word(d + 8) - cpu.word(0x1E50),
                group=_hex(cpu.byte(d + 0x16)), image=cpu.byte(d + 0x17) & 127,
                raw17=_hex(cpu.byte(d + 0x17)), marker=_hex(cpu.byte(d + 15)),
                tick=cpu.byte(d + 0x13), frame=asm.label(0xAF0000 | cpu.word(d + 0x14)))


def _insert(cpu, row, address):
    """Already admitted with marker occupied. Camera and allocator gates are upstream."""
    cpu.put(address, 1)
    cpu.put(address + 5, row.x, 2)
    cpu.put(address + 8, row.y, 2)
    cpu.put(address + 10, row.selector)
    cpu.put(address + 11, row.parameter)
    marker = 0xFA02 + 5 * row.index
    cpu.put(address + 12, marker, 2)
    cpu.put(0x7E0000 | marker, 1)


def _camera(cpu, x, y, player):
    for at, value in ((0x1E4D, x), (0x1E50, y), (0x1E6A, x), (0x1E6C, y),
                      (0xB4, x), (0xB6, y), (0xBAD, player), (0xBB0, y + 32)):
        cpu.put(at, value, 2)


def _controls(cpu):
    return [_hex(cpu.byte(a)) for a in (0xC0, 0xC1, 0xC9, 0xCA)]


class Scene:
    """All temporary sprite lookups stay in process. Reports contain just selected observations."""

    def __init__(self, image):
        _check(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Wrong X1 revision")
        self.image = image
        self.events = [rows for _, _, rows in placements.decode_directory(image, placements.DIRECTORIES["X1"])]
        self.object_data = objects.catalogue("X1", image)
        self.tasks = {}
        self.workers = {}
        self.hud = jobs.probe(image, jobs.catalogue("X1", image), 0, deferred=False)[1]
        self._video()

    def _video(self):
        cpu = Probe(self.image, db=0x86)
        cpu.run(0x80801F, stop=(0x808052,), limit=3000)
        _check(_port(cpu, 0x2101) == [3], "Expected OBSEL = $03")
        cpu.run(0x8088EC)
        _check([_port(cpu, a) for a in (0x2105, 0x2109, 0x210C)] == [[9], [10], [0]],
               "Expected mode 1 with high BG3 priority, 32 by 64 map, character base zero")
        cpu.x = 1
        cpu.run(0x808B90, limit=2500)
        _check([_port(cpu, a) for a in (0x2115, 0x2116, 0x2117)] == [[128], [0], [0]],
               "Expected VRAM word zero")
        planes = [_port(cpu, a) for a in (0x2118, 0x2119)]
        _check(all(len(plane) == 256 for plane in planes), "Expected 256 VRAM words")
        for tile, color in ((0, 0), (2, 1)):
            _check(all(sum((planes[k][8 * tile + y] >> x & 1) << k for k in range(2)) == color
                       for x in range(8) for y in range(8)), "Unexpected BG3 pixel index")

    def _group(self, stage, group):
        if (stage, group) not in self.tasks:
            task, batches = objects.probe_set("X1", self.image, self.object_data, stage, group)
            metadata = [(a, v) for a, v in task.writes
                        if 0x7F8200 <= a < 0x7F8400 or 0x300 <= (a & 65535) < 0x500]
            self.tasks[stage, group] = metadata, [row for _, batch in batches for row in batch]
        return self.tasks[stage, group]

    def prepare(self, stage):
        """Checkpoint zero. Run palette jobs, omitting waits and unrelated map transfers."""
        cpu = Probe(self.image, db=0x86)
        cpu.put(0x1F7A, stage)
        cpu.put(0x1F81, 0)
        cpu.run(0x809DB4, stop=(0x809DD0,))
        _check(cpu.byte(0x1F08) == cpu.byte(0x1F0A) == 0, "Unexpected initial selectors")
        cpu.run(0x809DE9, stop=(0x809DFB,), limit=6000)
        cpu.run(0x80E60D, limit=2500)
        cpu.run(0x809E36, stop=(0x809E59,), hooks={0x80B301: lambda c: None}, limit=6000)
        for a, value in self._group(stage, 0)[0]:
            cpu.put(a, value)
        cpu.run(0x80B4FD, limit=6000)
        cpu.put(0x1F9A, 16)
        cpu.put(0xBCF, 16)
        cpu.put(0x1F12, 4)
        cpu.put(0xC0, 0x17)
        cpu.put(0xB3, 15)
        return cpu

    def sample(self, cpu, index, dx, dy, resource):
        """Resolve one OBJ pixel via the resource job, OAM name, tile and palette."""
        row = _oam(cpu, index)
        _check(0 <= dx < row["size"] and 0 <= dy < row["size"], "Outside OAM entry")
        attr = int(row["attribute"], 16)
        u = row["size"] - dx - 1 if attr & 64 else dx
        v = row["size"] - dy - 1 if attr & 128 else dy
        tile = int(row["tile"], 16)
        tile = ((tile + u // 8) & 15) | ((tile + 16 * (v // 8)) & 240)
        dest = 0x6000 + (attr & 1) * 0x1000 + tile * 16
        if resource == 10:
            base, queue = 0, self.hud
        else:
            stage = cpu.byte(0x1F7A)
            addr = self.object_data["stages"][stage]["selectors"][0]
            task, = [item for item in self.object_data["loadSets"] if item["address"] == addr]
            record, = [r for r in task["records"] if r["resource"] == _hex(resource)]
            base, queue = record["stagingOffset"], self._group(stage, 0)[1]
        matches = [(source + 2 * (dest - at), count) for control, at, count, source, bank in
                   (unpack("<BHHHB", raw) for raw in queue)
                   if control == 128 and bank == 127 and at <= dest and 2 * (dest - at) + 32 <= count]
        _check(len(matches) == 1, "Expected one transfer covering the sampled tile")
        position, _ = matches[0]
        _check(base <= position and position + 32 <= base + resources.descriptor("X1", self.image, resource)[2],
               "Sample outside the requested resource")
        if (resource, base) not in self.workers:
            self.workers[resource, base] = resources.probe("X1", self.image, resource, base=base)[0]
        worker = self.workers[resource, base]
        offset = 0x7F0000 + position + 2 * (v & 7)
        value = sum((worker.byte(offset + delta) >> (7 - (u & 7)) & 1) << k
                    for k, delta in enumerate((0, 1, 16, 17)))
        _check(value, "Transparent sample")
        color = 128 + 16 * row["palette"] + value
        return dict(x=row["x"] + dx, y=row["y"] + dy, local=[dx, dy], resource=_hex(resource),
                    tileWord=f"{dest:04X}", index=value, cgram=_hex(color),
                    bgr555=_color(cpu.word(0x300 + 2 * color)))


def _render(cpu):
    cpu.d = 0
    cpu.run(0x80D585, limit=30000)
    _check(0x80D7E4 in cpu.trace and 0x80D5F5 in cpu.trace, "Missing OAM publication")


def _water_marker(scene, cpu, event=2, *, background=False):
    if background:
        _insert(cpu, scene.events[1][1], EFFECT)
    _insert(cpu, scene.events[1][event], EFFECT + int(background) * 32)
    cpu.d = 0
    cpu.run(0x80D35B, limit=15000)
    _check(0x82F033 in cpu.trace and 0x82FCA9 in cpu.trace and cpu.trace.count(0x82F061) == 1088,
           "Expected stage-one BG3 producer and first scroll visit")
    _check(all(cpu.word(0x7FD000 + i) == 0x2002 for i in range(0, 0x880, 2)),
           "Wrong BG3 tilemap fill")
    _check(cpu.word(EVENT) == 0x101 and cpu.byte(EVENT + 10) == 16 and cpu.byte(EVENT + 7) == 48,
           "Missing logical controller")
    _check(cpu.byte(0xA2) == 4 and cpu.byte(0xA3) == 8 and cpu.word(0x302) == 0x5565,
           "Missing BG3 clear, transfer or palette")
    _check(_controls(cpu) == ["17", "13", "02", "7F"], "Wrong water layer setup")
    cpu.run(0x80D3B1)
    _check(cpu.trace.count(0x82FCA9) == 1, "Expected regular event visit")


def _water_publication(cpu, background):
    _publish(cpu)
    _check(list(_dma(cpu)) == [(0, 4, None, 0x700, 544), (0, 0x22, None, 0x300, 512),
                               (9, 0x18, 0x800, 0x00FFB0, 4096), (1, 0x18, 0xBC0, 0x7FD000, 2176)],
           "Expected OAM and palette before map clear and overlay")
    _check(cpu.byte(0x00FFB0) == 0, "Expected transparent map fill")
    _check(_channels(cpu) == ({5: (0x42, 0x10, 0xAE6, 127)} if background else {}),
           "Unexpected water HDMA")


def first_wet(scroll):
    """First projected 224-line output row. SNES BG fetch Y is one-based."""
    _check(0 <= scroll <= 256, "Outside the event's vertical clamp")
    return next((y for y in range(224) if ((y + 1 + scroll) & 511) >= 240), None)


def _water_sweep(cpu):
    samples = []
    for height in range(513):
        cpu.put(0x1E50, height, 2)
        cpu.d = EVENT
        cpu.run(0x82FCA9)
        scroll = cpu.word(0xBE)
        _check(scroll == min(256, max(0, height - 176)) and cpu.byte(EVENT + 7) == 48
               and 0x82FCE6 not in cpu.trace, "Vertical clamp or skipped timer changed")
        if height in (0, 176, 191, 192, 256, 287, 328, 414, 415, 431, 432, 512):
            _publish(cpu)
            samples.append(dict(cameraY=height, bg3Y=scroll, firstWet=first_wet(scroll)))
    return samples


def water(scene):
    cpu = scene.prepare(1)
    camera = [cpu.word(0x1E4D), cpu.word(0x1E50)]
    _check(camera == [16, 287] and cpu.word(0x1E90) == 591, "Checkpoint zero changed")
    before = _color(cpu.word(0x302))
    _water_marker(scene, cpu, background=True)
    _render(cpu)
    _water_publication(cpu, True)
    _check(cpu.word(0xBE) == 111, "Wrong initial BG3 scroll")
    samples = _water_sweep(cpu)

    # Run the separate stage-palette loader with all five selected groups.
    # A retained wet color is a consequence of its untouched destination.
    cpu.d = 0
    for group in range(5):
        cpu.put(0x1F0A, group)
        cpu.run(0x80B4FD, limit=6000)
        _check(cpu.word(0x302) == 0x5565 and not any(a & 65535 in (0x302, 0x303) for a, _ in cpu.writes),
               "Stage palette changed the BG3 color")

    cases = []
    for camera_y in (256, 287, 328):
        cpu = scene.prepare(1)
        _camera(cpu, 176, camera_y, 200)
        _insert(cpu, scene.events[1][3], ACTOR)
        cpu.run(0x80D500, limit=12000)
        _check(0x82AB0F in cpu.trace, "Expected Amenhopper")
        pose = _pose(cpu, ACTOR)
        _water_marker(scene, cpu)
        _render(cpu)
        _water_publication(cpu, False)
        index = 0 if camera_y == 328 else 16
        oam = _oam(cpu, index)
        if index == 0:
            points = [(2, 6), (2, 7)]
            resource = 0x0A
        else:
            points = [(6, 2), (6, 3), (6, 4)]
            resource = 0x2C
        scan = first_wet(cpu.word(0xBE))
        pixels = []
        for dx, dy in points:
            sample = scene.sample(cpu, index, dx, dy, resource)
            main = "BG3" if scan is not None and sample["y"] >= scan else "OBJ"
            original = int(sample["bgr555"], 16)
            projected = half_add(cpu.word(0x302), original) if main == "BG3" else original
            pixels.append(dict(**sample, main=main, projected=_color(projected)))
        cases.append(dict(camera=[176, camera_y], player=[200, camera_y + 32],
                          actor=pose, oam=oam, firstWet=scan, samples=pixels))
    return dict(marker=_at(0x82F033), controller=_at(0x82FCA9), camera=camera, initialBg3Y=111,
                firstWet=first_wet(111), paletteBefore=before, wetColor=_color(cpu.word(0x302)),
                controls=_controls(cpu), sweepCount=513, heights=samples, cases=cases)


def _lighting(scene, left, top, marker, player):
    cpu = scene.prepare(6)
    _camera(cpu, left, top, player)
    _insert(cpu, scene.events[6][marker], EVENT)
    cpu.run(0x80D3B1)
    _check(0x87FDC7 in cpu.trace and cpu.byte(EFFECT + 10) == 0x3A,
           "Missing lighting effect request")
    _check(cpu.byte(0x1F90) & 64 == 0, "Outage bit is set")
    for age in range(1, 49):
        cpu.d = EFFECT
        cpu.run(0x87F5FF)
        if age == 1:
            for a, value in ((0x2123, 0), (0x2124, 0), (0x2125, 0xA0), (0x212A, 0), (0x212B, 0),
                             (0x212E, 0), (0x212F, 0), (0x2131, 0xAF)):
                _check(_port(cpu, a) == [value], f"Lighting setup at {a:04X}")
        level = min(22, max(0, age // 2 - 1))
        _check([cpu.byte(a) for a in (0xCB, 0xCC, 0xCD)] == [level] * 3,
               "Unexpected lighting ramp")
    _check((cpu.byte(EFFECT + 1), cpu.byte(EFFECT + 0x1F)) == (2, 23),
           "Lighting counter failed to clamp")
    _check((cpu.word(EFFECT + 0x1A), cpu.word(EFFECT + 0x1C)) ==
           ((1256, 2561) if marker == 2 else (6199, 6912)), "Wrong corridor")
    cpu.d = 0
    return cpu


def _edges(cpu):
    """Rebuild each pair from the published list, including its 225th sample."""
    channels = _channels(cpu)
    edge = {}
    for k, (mode, port, desc, bank) in channels.items():
        _check(4 <= k <= 7 and (mode, port, desc, bank) ==
               (64, 0x26 + 7 - k, 0xAD2 + (7 - k) * 10, 127), "Wrong edge descriptor")
        at = cpu.word(desc + 1)
        values = []
        for j, control in enumerate((0xF0, 0xF0, 1)):
            segment = desc + j * 3
            src = cpu.word(segment + 1)
            _check(cpu.byte(segment) == control and src == at + 112 * j, "Wrong edge run")
            values.extend(cpu.byte(0x7F0000 | (src + i)) for i in range(control & 127))
        _check(not cpu.byte(desc + 9) and len(values) == 225, "Missing edge terminator")
        edge[k] = at, values
    pairs = []
    for k in (7, 5):
        if k in edge:
            start, left = edge[k]
            other, right = edge[k - 1]
            _check(start in ((0xD1FE, 0xD3FC) if k == 7 else (0xD5FA, 0xD7F8))
                   and other == start + 255, "Unexpected indirect bases")
            pairs.append((start, list(zip(left, right))))
    _check(len(pairs) * 2 == len(edge), "Incomplete light pair")
    return pairs


def _extent(edges, y):
    return [list(pair[y]) for _, pair in edges]


def _lit(cpu, edges, x, y):
    return cpu.byte(0xC9) == 32 and any(lo <= x <= hi for lo, hi in _extent(edges, y))


def _evidence(base, rows, line):
    enabled = [i for i, (lo, hi) in enumerate(rows[:224]) if lo <= hi]
    return dict(source=asm.label(0x7F0000 | base), rows=len(enabled),
                first=enabled[0] if enabled else None, last=enabled[-1] if enabled else None,
                sample=list(rows[line]), sha256=sha256(bytes(v for pair in rows for v in pair)).hexdigest())


def hotarion(scene, camera, marker, actors, line, *, visits=4):
    left, top = camera
    player = left + 128
    cpu = _lighting(scene, left, top, marker, player)
    for j, index in enumerate(actors):
        _insert(cpu, scene.events[6][index], ACTOR + 64 * j)
    sequence = []
    samples = {}
    for visit in range(1, visits + 1):
        cpu.d = 0
        cpu.run(0x80D500, limit=60000)
        _check(cpu.trace.count(0x87A45F) == len(actors), "Incorrect actor count")
        calls = [asm.label(pc) for pc in cpu.trace if pc in (0x87A6A1, 0x87A740, 0x87A74D)]
        poses = []
        for j in range(len(actors)):
            d = ACTOR + 64 * j
            poses.append(dict(**_pose(cpu, d), phase=cpu.byte(d + 2), direction=cpu.byte(d + 11),
                              owner=_hex(cpu.byte(d + 0x2D)), vertex=cpu.word(d + 0x34)))
        if visit == 1:
            _check(_port(cpu, 0x2128) == [255] and _port(cpu, 0x2129) == [0],
                   "First admission did not close the opposite window")
        _render(cpu)
        _publish(cpu)
        edges = _edges(cpu)
        sequence.append(dict(visit=visit, actors=poses, calls=calls, controls=_controls(cpu),
                             hdma=_hex(cpu.byte(0xC3)), edges=[_evidence(at, rows, line) for at, rows in edges]))
        if visit == 2 and camera == (1303, 512):
            _check(_port(cpu, 0x2132) == [0x36, 0x56, 0x96], "Expected fixed RGB 22")
            oam = _oam(cpu, 16)
            part = scene.sample(cpu, 16, 12, 9, 0x55)
            _check(not _lit(cpu, edges, part["x"], part["y"]), "Expected unprotected object")
            backdrop = cpu.word(0x300)
            samples = dict(oam=oam, obj=dict(**part, projected=part["bgr555"]),
                           backdrop=[dict(x=x, y=line, bgr555=_color(backdrop),
                                          projected=_color(backdrop if _lit(cpu, edges, x, line)
                                                           else subtract(backdrop, cpu.byte(0xCB))))
                                     for x in (234, 235)])
    return dict(camera=list(camera), player=[player, top + 32], event=marker, actors=list(actors),
                sampleLine=line, sequence=sequence, samples=samples)


def lighting(scene):
    return dict(producer=_at(0x87FDC7), effect=_at(0x87F5FF), actor=_at(0x87A45F),
                publisher=_at(0x8083D9), left=hotarion(scene, (1303, 512), 2, (24,), 56),
                right=hotarion(scene, (1494, 512), 2, (24,), 56),
                pair=hotarion(scene, (6585, 768), 45, (86, 87), 110))


def _crossing(scene, stage, event):
    row = scene.events[stage][event]
    cpu = Probe(scene.image, db=0x86, d=EVENT)
    cpu.put(0x1F7A, stage)
    cpu.put(0xC0, 0x17)
    _insert(cpu, row, EVENT)
    _camera(cpu, row.x - 128, row.y - 112, row.x - 1)
    changes = []
    for x in (row.x - 1, row.x, row.x - 1):
        cpu.put(0xBAD, x, 2)
        cpu.run(0x81F91A)
        action = [asm.label(a) for a in cpu.trace if a in (0x81FA66, 0x81FA7D, 0x81FC24, 0x81FC3B)]
        _check(len(action) == int(bool(changes)), "Wrong initial side or transition")
        changes.append(dict(playerX=x, action=action[0] if action else None, controls=_controls(cpu)))
    return dict(stage=_hex(stage), event=event, **_at(row.address), x=row.x, y=row.y, visits=changes)


def _lock(scene, x, y):
    row = scene.events[11][42]
    _check((row.kind, row.selector, row.parameter) == (2, 0, 9), "Expected the stage $0B region")
    cpu = Probe(scene.image, db=0x86, d=EVENT)
    cpu.put(0x1F7A, 11)
    cpu.put(0xC0, 0x17)
    _insert(cpu, row, EVENT)
    _camera(cpu, row.x - 128, row.y - 112, x)
    cpu.put(0xBB0, y, 2)
    cpu.run(0x81F69B)
    inside = 1664 <= x < 1712 and 656 <= y < 704
    _check(cpu.trace.count(0x81F708) == 4 * inside, "Unexpected region writes")
    _check(_controls(cpu) == (["17", "15", "02", "7F"] if inside else ["17", "00", "00", "00"]),
           "Unexpected region masks")
    return _controls(cpu)


def classification(scene):
    # Capture source records even when the same numerical ID belongs to a different pool.
    markers = []
    for stage, events in enumerate(scene.events):
        for row in events:
            if (row.kind, row.selector) in ((1, 0x19), (1, 0x27), (2, 8), (2, 0x10), (2, 0x21)):
                markers.append(dict(stage=_hex(stage), event=row.index, family=row.kind, id=_hex(row.selector),
                                    x=row.x, y=row.y, **_at(row.address)))
    for x in (1663, 1664, 1711, 1712):
        for y in (655, 656, 703, 704):
            _lock(scene, x, y)
    return dict(markers=markers,
                crossings=[_crossing(scene, stage, event) for stage, event in ((2, 50), (2, 64), (11, 59))],
                cameraLock=dict(stage="0B", event=42, **_at(scene.events[11][42].address),
                                x=[1664, 1712], y=[656, 704], controls=_lock(scene, 1664, 656)))


def describe(image):
    scene = Scene(image)
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], scope="CPU probes and conditional PPU projections",
                controlOrder=["TM", "TS", "CGWSEL", "CGADSUB"], sources=classification(scene),
                water=water(scene), lighting=lighting(scene))


def render(report):
    water_report = report["water"]
    lines = [
        "# X1 water and power-plant windows", "",
        f"USA 1.0, SHA-1 `{report['romSha1']}`. The [trace summaries](x1.json) link the "
        "[source events](../native-placements/README.md) to CPU register writes, OAM and "
        "selected five-bit color calculations. Bus labels, register values, stages, object IDs and "
        "BGR555 words are hexadecimal. Coordinates, visit numbers and event indices are decimal.", "",
        "**Evidence boundary.** The CPU executes the cartridge instructions. The colors below "
        "are projections for opaque samples at full brightness. They assume the stated pixel wins "
        "priority against other scenery. No emulator frame or Windows render was measured here. "
        "The model takes image row zero as PPU line one, the OAM Y byte as the top output row "
        "and the first HDMA transfer as the interval for row zero. Verify that alignment on a live "
        "view before treating an offset of one row as an engine error.", "",
        "## Which control changes the picture?", "",
        "The mask columns give TM, TS, CGWSEL and CGADSUB in that order. A controller may "
        "change these again after a crossing. This inventory covers the listed event families.", "",
        "| Stage | Trigger | Masks | Observed role |",
        "| --- | --- | --- | --- |",
        "| 00 | Type 1 ID 19, events 0, 53, 86 | Intro branch | Creates the "
        "[highway controller](../native-code/x1/x1-event-11.md) through $82:F0D2. |",
        "| 01 | Type 1 ID 19, events 2, 29, 63 | 17 13 02 7F | Sets up the BG3 water map and "
        "allocates type 2 ID 10. |",
        "| 02 | Type 2 ID 04, events 50 and 64 | 13 10 02 4B | "
        "[Foreground blend](../native-code/x1/x1-event-04.md). Crossing to X=5184 enables it. "
        "X=6976 restores 17 00 00 00. Moving back across each marker reverses the action. |",
        "| 06 | Type 2 ID 10, events 56 and 58 | Unchanged | Updates BG3 scroll. "
        "The scroll routine alone leaves the map, palette and math settings untouched. |",
        "| 06 | Type 2 ID 21, events 2 and 45 | 17 00 00 AF, then 17 00 20 AF | "
        "Powered lights with the ordinary $17 main mask and a color window. |",
        "| 0B | Camera event 42, then crossing event 59 | 17 15 02 7F | "
        "[Region 09](../native-code/x1/x1-event-00.md) sets these masks in "
        "X [1664,1712), Y [656,704). X=2816 disables them on a forward crossing. "
        "The sub-screen selection differs from stage 01. |", "",
        "The 16 physical streams have no type 2 ID 08 marker. The "
        "[other BG3 window](../native-code/x1/x1-event-08.md) therefore has no direct placement "
        "witness here. A palette change, a wet collision flag or a shared operation byte alone "
        "does not identify the water map.", "",
        "## Stage 01 water", "",
        "The small-effect scanner at $80:D35B enters $82:F033 with M8/X8, DBR $86 and "
        "D on an admitted $20-byte record. At nonzero stage, a matching event ID 10 aborts "
        "before video setup. On a fresh request, $82:F04B prepares the display before trying "
        "to allocate. A full logical pool keeps the map and color changes without creating a "
        "scroll follower. Success calls [$82:FCA9](../native-code/x1/x1-event-10.md) immediately. "
        "The ordinary $80:D3B1 scan reaches it again on the same pass.", "",
        "1. $80:88EC sets BGMODE 09, BG3SC 0A and BG34NBA 00. The "
        "[$80:8B90](../native-code/x1/x1-shared-808b90.md) selector-one pass makes "
        "tile zero transparent and all 64 samples of tile two index one in 2 bpp.",
        "2. The ordinary [$80:83D9 publisher](../native-code/x1/x1-shared-808a45.md) requests OAM, "
        "then the 512-byte CGRAM copy. The [$80:82C8 clear](../native-code/x1/x1-service-8082c8.md) "
        "uses fixed zero at $00:FFB0 for VRAM words $0800..0FFF. The queued transfer then writes "
        "1,088 copies of $2002 from $7F:D000 to words $0BC0..0FFF. The 32×64 BG3 map switches "
        "from tile zero to high-priority tile two at row 30, or source Y=240.",
        f"3. CGRAM index 01 changes from ${water_report['paletteBefore']} to ${water_report['wetColor']} "
        "at $82:F0A7..F0AE. The five [stage palette groups](../native-stage-palettes/README.md) "
        "leave this word alone. The water operand is RGB5 (5,11,21).",
        "4. The [ID 27 oscillator](../native-code/x1/x1-pool-f3cf-27.md) at events 1 and 28 "
        "uses HDMA channel 5 for **BG2** VOFS $2110. The water scroll reaches **BG3** VOFS "
        "$2112 through the low and high bytes of $00BE.", "",
        "The event computes a 16-bit camera Y difference against $1F2D, then subtracts 176 "
        "and clamps to 0..256. Only the low byte of $1F2D is reset. A retained $01 in $1F2E "
        "therefore shifts the result by another 256 before clamping. The normal path branches "
        "past the candidate animation at $82:FCE6. The initial count 48 remains unchanged. "
        "For a zero adjustment the tests cover all 513 camera heights from 0 through 512. "
        "The projected first tinted row is the first y in 0..223 where y+1+BG3VOFS reaches 240.", "",
        "| Camera Y | BG3VOFS | First tinted row |", "| ---: | ---: | ---: |",
    ]
    for row in water_report["heights"]:
        wet = row["firstWet"] if row["firstWet"] is not None else "none"
        lines.append(f"| {row['cameraY']} | {row['bg3Y']} | {wet} |")
    lines += [
        "", "Checkpoint zero starts at (16,287) with BG2 Y=591. The test cameras below "
        "use X=176 and the same first resource group. Type 3 event 3 is "
        "[Amenhopper](../native-code/x1/x1-actor-amenhopper.md) at (304,411). "
        "Its first frame in group 2E has pointer $AF:BA17, +$17=85, +$0F=00 and 16 ticks. "
        "$80:D585 submits slot 16, name $72 and attributes $28. The "
        "[HP gauge](../native-code/x1/x1-shared-80d902.md) supplies OAM slot 0 at (8,80), "
        "name $86 and attributes $34. Its size is 16×16. The actor sample uses resource "
        "$2C from object group zero. The gauge uses resource $0A from "
        "[$80:B301](../native-stage-jobs/x1.md) and the $82:8000 palette call with "
        "X=$20, Y=$1C. The report includes the selected tile word and local offsets.", "",
        "High-priority BG3 in mode 09 supplies the main pixel at and below the edge. An "
        "opaque sprite that wins on the sub-screen then contributes to the per-channel "
        "sum divided by two, rounded down before RGB expansion. An OBJ palette 0..3 exemption "
        "applies to a main-screen object. The covered gauge instead supplies a secondary "
        "operand. Test both sides at the same palette index before adding any HUD exception.", "",
        "| Camera Y | OAM | Pixel | Main | CGRAM | OBJ | Projected |",
        "| ---: | ---: | --- | --- | --- | --- | --- |",
    ]
    for case in water_report["cases"]:
        for sample in case["samples"]:
            lines.append(f"| {case['camera'][1]} | {case['oam']['index']} | {sample['x']},{sample['y']} | "
                         f"{sample['main']} | {sample['cgram']} | {sample['bgr555']} | {sample['projected']} |")
    lines += [
        "", "## Stage 06 powered sections", "",
        "With bit 6 of $1F90 clear, [event 21](../native-code/x1/x1-event-21.md) requests "
        "effect 3A. $87:F61C sets W12SEL=W34SEL=0, WOBJSEL=A0, both window logic registers to "
        "zero and TMW=TSW=0. The result is an OR of two inclusive **color** windows. "
        "No BG or OBJ is individually hidden by the windows. The prepared main mask $17 "
        "enables BG1, BG2, BG3 and OBJ in mode 1. The sub-screen is empty. CGADSUB=$AF "
        "selects full fixed-color subtraction for BG1..4 and the backdrop, leaving the OBJ "
        "bit clear. BG4 is absent in this mode.", "",
        "The two powered intervals use player X [1256,2561) and [6199,6912). The fixtures "
        "keep the player inside for 48 visits to $87:F5FF. Calls 46 and 47 publish level 22. "
        "Call 48 clamps the counter at 23 without publishing another level. The display "
        "writes $36, $56 and $96 through COLDATA, removing 22 from each selected five-bit "
        "component outside the light and saturating at zero.", "",
        "The [Hotarion controller](../native-code/x1/x1-actor-hotarion.md) at $87:A45F "
        "runs via the ordinary $80:D500 slot loop. A left-moving body enters at relative "
        "X in [-32,223], a right-moving body at [32,287]. In separate tests X=224 or 31 "
        "delays activation by one additional visit. A successful first visit enables HDMA "
        "but the color math still applies everywhere. $87:A740 selects CGWSEL=$20 on the "
        "next visit, suppressing subtraction inside either window. The following active "
        "visit rebuilds the contour. The publisher is run once after each body sweep.", "",
        "Event 24 has world position (1526,568). The paired trial admits events 86 and 87 "
        "at (6637,878) and (6808,880), in slots $0E68 and $0EA8. Player X is camera left "
        "plus 128 and player Y is camera top plus 32. The intervals below are the observed "
        "left and right boundary bytes for one zero-based HDMA row. The JSON includes digests "
        "over all 225 interleaved edge pairs per channel pair. Only 224 rows are projected.", "",
        "| Camera | Visit | Body X | Image +$17 | HDMAEN | CGWSEL | Row | Window 1 | Window 2 |",
        "| --- | ---: | --- | --- | --- | --- | ---: | --- | --- |",
    ]
    for key in ("left", "right", "pair"):
        case = report["lighting"][key]
        for row in case["sequence"]:
            positions = ", ".join(str(a["x"]) for a in row["actors"])
            images = ", ".join(a["raw17"] for a in row["actors"])
            ranges = [f"{e['sample'][0]}..{e['sample'][1]}" for e in row["edges"]]
            lines.append(f"| {case['camera'][0]},{case['camera'][1]} | {row['visit']} | {positions} | {images} | "
                         f"{row['hdma']} | {row['controls'][2]} | {case['sampleLine']} | "
                         f"{ranges[0]} | {ranges[1] if len(ranges) == 2 else 'off'} |")
    lines += [
        "", "**Both calls in paired visit 2 copy the last writer's edge values.** The phase "
        "two handler does no rasterization. Both pairs read the same scratch planes left by "
        "event 87 even though the indirect destinations differ. Reversing the two admitted "
        "slots produces two copies of 0..40 instead. Separate rebuilds resume on visit 3. "
        "This is an ordering test with simultaneous admission. Natural traversal could stagger "
        "the two activations.", "",
        "At (1303,512) on visit 2 the image is still $AF:C9B7, +$17=80 and marker +$0F=00. "
        "OAM entry 16 at (207,47), tile 00, attributes 29, uses resource 55. At (219,56), "
        "CGRAM CC gives $737C. As an OBJ it keeps this color outside the protected range. "
        "For a backdrop-only test on the same line, use CGRAM 00=$0C40 from the stage palette. "
        "It projects to $0000 at X=234 and $0C40 at X=235. Those two inputs isolate the "
        "backdrop decision without asserting that either world coordinate exposes the backdrop.", "",
        "## Comparison and replay", "",
        "[HighwayLighting](../../../XSharp/Engine/HighwayLighting.cs) applies the plant level "
        "to the tile palettes. [HotarionLightMask](../../../XSharp.Enemies.X1/Enemies/Functional/HotarionLightMask.cs) "
        "also draws a black alpha layer after the world. This ordering can darken OBJ outside "
        "the light and leaves already modified tile colors inside it. Preserve the untouched "
        "source for the inside case. Check slot order before combining two masks. "
        "[ForegroundBlend](../../../XSharp/Engine/Entities/Logical/ForegroundBlend.cs) implements "
        "a five-bit average for two opaque inputs. The separate "
        "[sprite path](../../../XSharp/Engine/SnesColorComposition.cs) classifies main-screen OBJ "
        "by palette. Test stage 01 with BG3 as the main operand and with a HUD sample on the "
        "sub-screen. These comparisons refer to the reviewed source tree.", "",
        "Run `python -B tools/parity/native_x1_stage_composition.py` to check the report, "
        "or append `--write` to regenerate it. Run "
        "`python -B tools/parity/test_native_x1_stage_composition.py` for the focused tests. "
        "Fixtures seed already admitted slots. They isolate selected palette, animation, "
        "display and resource passes, including the existing task boundaries in "
        "[object programs](../native-object-programs/README.md). The direct stage loader call "
        "is replaced during palette setup and checked separately. The resource workers read "
        "the original image privately. No tile data, full palettes, screenshots or movies are "
        "exported. Remaining checks include natural slot timing, actual pixel priority, "
        "blank sub-screen fallback, interrupts and the displayed scanline at the edge.", "",
    ]
    return "\n".join(lines)


def documents(image):
    report = describe(image)
    return {"README.md": render(report), "x1.json": json.dumps(report, indent=2) + "\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the report")
    args = parser.parse_args()
    asm.verify(documents(asm.load_game("X1")), DEST, args.write)
    print("Verified X1 water and power-plant inputs.")
