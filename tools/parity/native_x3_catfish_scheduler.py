"""P04. Independent task stacks and observed X3 USA interrupt positions.

The movie sample can precede the final one or two instructions before a
vector. Check memory at the sample, then execute the remaining instructions
and validate the registers at the vector. Never correct memory from a later
observation.
"""
from collections import defaultdict
from dataclasses import dataclass
from functools import lru_cache

from native_probe import Probe
from native_x3_catfish_scenes import word
from native_x3_catfish_tasks import metadata
from native_x3_frost_post import FrostPost, WAIT


@dataclass(frozen=True)
class Vector:
    """S at $7E:2000 and status from the interrupted context. D is zero."""

    pc: int
    stack: int
    a: int
    x: int
    y: int
    db: int
    status: int
    sample_pc: int | None = None
    caller: int | None = None

    def validate(self, p, t):
        actual = (p.pc, p.s - 4, p.a, p.x, p.y, p.db, p.p, p.d)
        expected = (self.pc, self.stack, self.a, self.x, self.y, self.db, self.status, 0)
        if actual != expected:
            raise AssertionError(f"Vector {t}, got {actual}, expected {expected}")


class Stop:
    """Use the PC and the two indexes to select a visit, then check all registers."""

    def __init__(self, p, vector):
        self.cpu = p
        self.vector = vector

    def __contains__(self, pc):
        v = self.vector
        if pc == WAIT:
            return True
        if v is None or pc != (v.sample_pc or v.pc):
            return False
        p = self.cpu
        # $B795 stores the distance before $B797 increments Y.
        y = v.y - 1 if pc == 0x00B795 else v.y
        if p.x != v.x or p.y != y:
            return False
        # Two consecutive polls can have identical registers. Only consult
        # the active return word, never a value left below the stack.
        return v.caller is None or p.word(p.s + 1) == v.caller


class Calls:
    """Validate each task's 64-byte call stack across suspension and resumption."""

    def __init__(self, p, returns):
        self.cpu = p
        self.frames = defaultdict(list)
        for sp, target in returns:
            if p.word(sp + 1) + 1 != target:
                raise ValueError("Unexpected saved task return")
            self.frames[sp >> 6].append((("RTS", sp), target))

    def append(self, frame):
        self.frames[self.cpu.s >> 6].append((frame, self.cpu.pc))

    def pop(self):
        p = self.cpu
        frames = self.frames[p.s >> 6]
        if not frames:
            raise ValueError("Return without a call in the active context")
        frame, target = frames.pop()
        name, sp = frame
        bank = p.byte(sp + 3) if name == "RTL" else p.pc >> 16
        pc = bank << 16 | ((p.word(sp + 1) + 1) & 65535)
        if p.s != sp or target != pc:
            raise ValueError(f"Return to ${pc:06X}, expected ${target:06X}")
        return frame


@lru_cache(maxsize=1)
def comparison_word(image):
    # $00:B7C9 compares the worker's produced and remaining sum against
    # the first word of the buffer initialized by $00:A4BD.
    p = Probe(image, db=6)
    p.run(0x00A4BD, limit=15000)
    return p.word(0x7FD000)


class TaskProbe(FrostPost):
    def __init__(self, image, prior, *, y=0, returns=((0x13B, 0x998F),)):
        super().__init__(image, prior)
        for task in dict.fromkeys((0, prior[0x1F18])):
            for a, v in metadata(image, task):
                self.put(a, v)
        self.put(0x7FD000, comparison_word(image), 2)
        self.y = y
        self.calls = Calls(self, returns)
        self.trace = []

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        # $01:EA26 rereads the seven meter attributes during Heart Tank.
        if 0x066000 <= addr < 0x066200:
            self.put(addr, value, bits // 8)

    def admit(self, pad, pc):
        if pc not in (WAIT, WAIT + 3) or self.byte(0x09CE):
            raise ValueError("Expected an unposted scheduler wait")
        self.run(WAIT, stop=(WAIT + 3,))
        if pc == WAIT:
            self.run(WAIT + 3, stop=(WAIT,))
        self.interrupt(pc, pad)
        if pc == WAIT + 3:
            self.run(pc, stop=(WAIT,))
        self.run(WAIT, stop=(WAIT + 3,))
        return WAIT + 3

    def continue_at(self, pad, vector, t):
        if vector.sample_pc is not None:
            self.run(self.pc, stop=(vector.pc,), limit=6)
        vector.validate(self, t)
        self.interrupt(vector.pc, pad)
        return vector.pc

    def step(self, pc, vector):
        stop = Stop(self, vector)
        self.run(pc, stop=stop, limit=100000)
        if self.pc == WAIT and self.byte(0x09CE):
            # The worker can hand the scheduler a pending post via $819E.
            # $8131 can also receive a post after the gate has cleared.
            self.run(WAIT, stop=(WAIT + 3,))
            self.run(WAIT + 3, stop=stop, limit=100000)
        if (self.pc == WAIT) != (vector is None):
            raise AssertionError("Unexpected scheduler boundary")


def replay_tasks(image, scene, first, last, vectors, *, prepare=TaskProbe):
    """One prior low-WRAM observation, independent P1, supplied interrupt positions."""
    if not 1 <= first <= last < len(scene) or first in vectors:
        raise ValueError("Expected an initial observation at a scheduler wait")
    p = prepare(image, scene.sample(first - 1))
    for t in range(first, last + 1):
        pad = scene.pad(t)
        if t in vectors:
            pc = p.continue_at(pad, vectors[t], t)
        else:
            pc = p.admit(pad, word(scene.sample(t), 0x02FD))
        p.step(pc, vectors.get(t + 1))
        scene.check(p, t)
        yield t, p
