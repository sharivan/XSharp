"""P02. Follow Frost pieces in the ordinary and restricted X3 effect dispatchers."""
from dataclasses import dataclass
from functools import cache

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import WAIT
from test_x3_frost_receiver_recording import ChangedPath


SLOTS = range(0x1818, 0x1D18, 32)
PIECES = tuple(SLOTS[2:6])
FULL, RESTRICTED = 0x00DB0F, 0x00DB34


@dataclass(frozen=True)
class EffectsState:
    ram: bytes
    reads: tuple


class Effects(TaskProbe):
    suppress = False

    def __init__(self, image, prior):
        self.reads = []
        super().__init__(image, prior)

    def byte(self, addr):
        value = super().byte(addr)
        if (value and 0x1818 <= addr & 65535 < 0x1D18 and self.d == addr & 65535 and self.trace
                and self.trace[-1] in (FULL, RESTRICTED) and super().byte(self.d + 10) == 55):
            pc = self.trace[-1]
            flag = super().byte(0x1F29)
            if self.d not in SLOTS or (self.m, self.ix, flag) != (8, 8, int(pc == RESTRICTED)):
                raise ValueError("Unexpected Frost effect dispatch")
            if pc == RESTRICTED and value != 0x88:
                raise ValueError("Unexpected restricted header")
            self.reads.append((pc, self.d, value))
            if pc == RESTRICTED and self.suppress:
                # Skip just this call. Never vacate its slot or touch its motion.
                return 0
        return value


class Suppress(Effects):
    suppress = True


@cache
def dispatch(root, *, suppress):
    """From two incoming waits. The first branch ends at the test immediately before vector 778."""
    image = asm.load_game("X3")
    scene = load_scene(root, FROST)
    interrupts = vectors(FROST)
    path = ChangedPath(scene) if suppress else scene
    prepare = Suppress if suppress else Effects
    result = {}
    for start, last in ((349, 776), (4363, 4400)):
        for t, p in replay_tasks(image, path, start, last, interrupts, prepare=prepare):
            result[t] = EffectsState(p.low(), tuple(p.reads))
            p.reads.clear()
        if start == 349:
            # Compare the same list index and actor. Do not select on the Y
            # cursor, which is one of the outputs being measured.
            v = interrupts[778]

            class Marker:
                def __contains__(self, pc):
                    if pc == WAIT and not p.byte(0x09CE):
                        return True
                    return pc == v.pc and p.a == v.a and p.x == v.x and p.s - 4 == v.stack

            pc = p.admit(scene.pad(777), word(scene.sample(777), 0x02FD))
            p.run(pc, stop=Marker(), limit=100000)
            registers = p.pc, p.s - 4, p.a, p.x, p.y, p.db, p.p, p.d
            if not suppress:
                v.validate(p, 778)
                scene.check(p, 777)
            result[777] = EffectsState(p.low(), tuple(p.reads))
    return result, registers
