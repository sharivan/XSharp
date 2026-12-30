"""B52. Count visible indices in one isolated X2 or X3 defeat effect. No media output."""

from collections import Counter
from functools import lru_cache

from annotated_routines import read
from native_obj_order import Submission, ink, project
from native_resource_streams import descriptor, probe


SCRIPTS = {
    "X2": {8: (0x2FA982, 9), 0x17: (0x2FC69B, 6)},
    "X3": {8: (0x3F8598, 9), 0x17: (0x3FA98E, 6)},
}
ROWS = {"X2": (0x05B220, 0x05B9A0), "X3": (0x0CB0E0, 0x0CB760)}


def pose_ids(image, game, group):
    address, count = SCRIPTS[game][group]
    return tuple(v & 127 for v in read(image, address, 3*count)[2::3])


def changed_indices(image, game):
    before, after = ROWS[game]
    return frozenset(i for i in range(1, 16) if read(image, before+2*i, 2) != read(image, after+2*i, 2))


@lru_cache(maxsize=2)
def common_page(image, game):
    """Replay the resource worker privately and stage its 4 KiB at the common OBJ base."""
    entry, _, size = descriptor(game, image, 10)
    if game not in SCRIPTS or size != 4096 or entry != {"X2": 0x06FA33, "X3": 0x06F764}[game]:
        raise ValueError("Unexpected common resource")
    cpu, _ = probe(game, image, 10)
    memory = bytearray(65536)
    memory[0xD000:0xE000] = bytes(cpu.byte(0x7F0000+n) for n in range(size))
    return bytes(memory)


def ink_profile(image, game, group, pose):
    """Return an index histogram. Keep only the front opaque part at each point."""
    if game not in SCRIPTS or group not in SCRIPTS[game] or (pose & 127) not in pose_ids(image, game, group):
        raise ValueError("Expected a known burst or smoke pose")
    memory = common_page(image, game)
    entry = Submission("effect", 0 if group == 8 else 255, 128, 112, 0x24, group, pose, 0)
    parts = project(game, image, [entry], (0, 0), 16)
    covered = {}
    for part in parts:
        e = part.entry
        if (e.attr & 15) != 4 or e.tile < 128 or not (
                0 <= e.x <= 256-e.side and 0 <= e.y <= 224-e.side):
            raise ValueError("Unexpected OBJ page, palette or clip")
        for y in range(e.y, e.y+e.side):
            for x in range(e.x, e.x+e.side):
                index = ink(e, memory, x, y)
                if index:
                    covered.setdefault((x, y), index & 15)
    return Counter(covered.values())
