"""B160. X2 USA opening commands, controlled retries and first equipment slots."""
from copy import deepcopy
from dataclasses import dataclass

from annotated_routines import read
import native_obj_order as obj
from native_object_programs import scatter_rows, word
import native_resource_streams as streams
from native_sprite_assemblies import pointer
from test_x2_intro_arrival import BIKE, PLAYER, cross, drain, entry, placements, play, run, world
from test_x2_snail_capture import Watch

INITIAL = 0x1CF8
SECOND = 0x1C38
PARTNER = 0x1858
BODY = 0xD18
ANGLES = (104, 106, 105, 23, 24, 25, 0)
LAYERS = (0xB08, 0xB28, 0xAE8, PLAYER)
EXTENT = 16


@dataclass(frozen=True, slots=True)
class Visit:
    camera: tuple
    slots: tuple
    delay: int
    ready: bool
    pose: int
    admission: tuple

    def project(self, image):
        return obj.project("X2", image, self.slots, self.camera, EXTENT)


def observe(p, *, gameplay=True):
    """D42A encodes one 16-byte record from the actor selected in X."""
    records, admission = [], []

    def pack(pc):
        if pc in (0xD859, 0xD879, 0xD87E) and p.d == INITIAL:
            admission.append((pc, *world(p)[2:]))
        if pc == 0xD42A:
            x = p.x
            records.append(obj.Submission(x, len(records), p.word(x+5), p.word(x+8),
                                          p.byte(x+17), p.byte(x+22), p.byte(x+23), p.byte(x+24)))

    p.trace = Watch(pack)
    if gameplay:
        play(p)
    else:
        drain(p)
        run(p, stop={0x8465})
        p.put(0xB4, 15)
    p.trace = list(p.trace)
    return Visit(world(p)[2:], tuple(records), p.byte(INITIAL+12), 0x1EB05 in p.trace,
                 p.byte(INITIAL+23) & 127, tuple(admission))


def opening(p):
    """The B107 load boundary. Count only actual visits to $00:98B7."""
    run(p, stop={0x97E3})
    run(p, 0x9D67, stop={0x815F}, limit=80000)
    run(p, 0x97E6)
    for _ in range(180):
        sample = observe(p, gameplay=False)
        if 0x98B7 in p.trace:
            yield sample
        if p.byte(0xD2) == 4:
            return
    raise AssertionError("Ready never released the stage task")


def retry(base, checkpoint):
    """Cross one actual marker from a controlled camera and shorten the death wait."""
    p = deepcopy(base)
    for _ in range(5):
        play(p)
    if checkpoint:
        index = {1: 6, 2: 63}[checkpoint]
        mark = placements.decode_directory(p.image, placements.DIRECTORIES["X2"])[0][2][index]
        cross(p, mark)
        p.put(0x9DD, mark.x+1, 2)
        p.d = 0
        p.run(0xCF3C, stop={0xCF49}, limit=15000)
        p.d = 0
    p.put(0x9FF, 0)
    p.put(0x1FB3, 3)
    p.put(0x1F53, 4)
    run(p, 0x990E)
    p.put(0xD6, 1)
    run(p, stop={0x86CD}, limit=50000)
    if (p.byte(0x1FB4), p.byte(0x1F53)) != (checkpoint, 0):
        raise AssertionError("Checkpoint or old signal differs")
    return p


def load_tiles(image, pose):
    """Consume only the dynamic transfers of an unequipped X. Keep data in memory."""
    vram = bytearray(65536)
    start = 0x59609
    pc = start+word(image, start+pose*2)
    for _ in range(64):
        size = 16*read(image, pc, 1)[0]
        if not size:
            break
        source, dest = pointer(image, pc+1), word(image, pc+4)
        lo = (dest & 0x7FFF)*2
        if not (0xC000 <= lo < lo+size <= 0xE000):
            raise AssertionError("Unexpected X transfer range")
        vram[lo:lo+size] = read(image, source, size)
        pc += 6
        if dest & 0x8000:
            break
    else:
        raise AssertionError("Unterminated dynamic pose")
    return vram


def bike_tiles(image, resource):
    """Follow the original worker and scatter offsets for one stage resource."""
    vram = bytearray(65536)
    size = streams.descriptor("X2", image, resource)[2]
    worker = streams.probe("X2", image, resource)[0]
    start = 0x2AFB02
    offset = 0
    for row in scatter_rows(image, start+word(image, start+resource*2))[0]:
        lo = row["page"]*512
        # The final $23 scatter requests four extra tiles outside its source.
        end = min(size, offset+row["units"]*16)
        vram[lo:lo+end-offset] = bytes(worker.byte(0x7F0000+i) for i in range(offset, end))
        offset = end
    if offset != size:
        raise AssertionError("Unconsumed resource")
    return vram


def mask(image, vram, group, pose, attr=0, bias=0):
    """Return the opaque coordinates relative to the actor before screen clipping."""
    actor = obj.Submission(0, 0, 128, 112, attr, group, pose, bias)
    result = set()
    for part in obj.project("X2", image, [actor], (0, 0), 0):
        e = part.entry
        for y in range(e.y, e.y+e.side):
            for x in range(e.x, e.x+e.side):
                if obj.ink(e, vram, x, y):
                    result.add((x-128, y-112))
    return result
