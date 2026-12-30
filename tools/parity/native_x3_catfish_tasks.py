"""P04. Controlled X3 Catfish tasks, with optional measured mid-task NMIs."""
from dataclasses import dataclass
from functools import lru_cache

import native_object_programs as objects
from native_x3_catfish_scenes import BEGIN, CLIMB, word
from native_x3_frost_post import FrostPost, Trace, WAIT


@dataclass(frozen=True)
class Interruption:
    pc: int
    x: int
    y: int
    stack: int  # At $7E:2000, after the 24-bit PC and P have been pushed.
    a: int
    status: int
    selector: int | None
    intrinsic: int  # Simulated $00:9987 to pc with ready device ports.


# These are conditional inputs and independent checks from the paired
# observations in docs/parity/cloud-reviews/p04-catfish-interrupts.md.
# X at $8F2C and $8F67 still holds the previous submission's slot address.
INTERRUPTS = {
    BEGIN: {
        538: Interruption(0x038F9C, 0x0D58, 0xA0, 0x12D, 0x04C8, 0x04, 0x26, 334384),
        878: Interruption(0x038DF0, 0x0001, 0x00, 0x130, 0x00B1, 0xB5, None, 334154),
        881: Interruption(0x038F2C, 0x0D98, 0xA0, 0x12F, 0x0000, 0x27, 0x18, 330004),
        884: Interruption(0x038FDC, 0x0D18, 0xA0, 0x12D, 0x0EF7, 0x04, 0x18, 334428),
        887: Interruption(0x038FA1, 0x1358, 0x90, 0x12D, 0x0911, 0x04, 0x0B, 329998),
        891: Interruption(0x038F8C, 0x0AE8, 0x70, 0x12D, 0x0040, 0x24, 0x00, 334400),
        895: Interruption(0x038FDF, 0x1358, 0xB0, 0x12D, 0x0EFC, 0x04, 0x0B, 334380),
    },
    CLIMB: {
        155: Interruption(0x038DF0, 0x0001, 0x00, 0x130, 0x00B1, 0xB5, None, 327756),
        161: Interruption(0x038DF0, 0x0001, 0x00, 0x130, 0x00B1, 0xB5, None, 328014),
        192: Interruption(0x038F79, 0x1858, 0x06, 0x12D, 0x0011, 0x24, 0x32, 329996),
        237: Interruption(0x038FCD, 0x10D8, 0x09, 0x12B, 0x87B7, 0x84, 0x03, 329962),
        239: Interruption(0x038F67, 0x0B28, 0x70, 0x12F, 0x1001, 0x24, 0x00, 321100),
        242: Interruption(0x038F6C, 0x0AE8, 0x70, 0x12F, 0x1001, 0x24, 0x00, 330520),
        245: Interruption(0x038F95, 0x1A38, 0x60, 0x12D, 0x0000, 0x26, 0x34, 330512),
        249: Interruption(0x038F70, 0x1918, 0x06, 0x12D, 0x0006, 0x24, 0x2B, 319438),
    },
}


@lru_cache(maxsize=8)
def metadata(image, task):
    p, _ = objects.probe_set("X3", image, objects.catalogue("X3", image), 5, task)
    return tuple((a, v) for a, v in p.writes if 0x7F8200 <= a < 0x7F8400)


def restore(image, initial):
    p = FrostPost(image, initial)
    # The stage load publishes set zero, then the selected object set.
    # Only CPU metadata in the two indexed byte arrays is relevant.
    for task in dict.fromkeys((0, initial[0x1F18])):
        for a, v in metadata(image, task):
            p.put(a, v)
    return p


class Boundary:
    """Distinguish repeated visits to one instruction by its measured X and Y."""

    def __init__(self, cpu, stop):
        self.cpu = cpu
        self.stop = stop

    def __contains__(self, pc):
        return pc == WAIT or (pc == self.stop.pc and self.cpu.x == self.stop.x and self.cpu.y == self.stop.y)


def replay(image, scene, first, last):
    """Yield the machine at each observation after an independent full 8 KiB comparison.

    The caller may inspect the yielded CPU before the next iteration resumes it.
    One prior sample supplies the initial state. Later observations supply the
    measured scheduler poll PC. Mid-task entries use the table above.
    """
    if not 1 <= first <= last < len(scene):
        raise ValueError("Expected an initial observation and a bounded interval")
    p = restore(image, scene.sample(first - 1))
    interrupts = INTERRUPTS.get(scene.name, {})
    t = first
    while t <= last:
        poll = word(scene.sample(t), 0x2FD)
        stop = interrupts.get(t + 1)
        p.trace = Trace(p)
        p.resume(scene.pad(t), poll)
        if stop is None:
            p.trace = []
            p.run(0x9987, stop=(WAIT,), limit=70000)
        else:
            p.run(0x9987, stop=Boundary(p, stop), limit=70000)
            if p.pc != stop.pc:
                raise AssertionError(f"Missing measured boundary before {scene.name} sample {t + 1}")
            observed = (p.s - 4, p.a, p.p, p.d, p.db, p.trace.elapsed)
            expected = (stop.stack, stop.a, stop.status, 0, 6, stop.intrinsic)
            if observed != expected:
                raise AssertionError(f"{scene.name} sample {t + 1}, {observed} != {expected}")
            if stop.selector is not None and (not p.byte(p.x) or p.byte(p.x + 10) != stop.selector):
                raise AssertionError(f"Unexpected slot at {scene.name} sample {t + 1}")
            scene.check(p, t)
            yield t, p
            if t == last:
                return
            t += 1
            p.interrupt(stop.pc, scene.pad(t))
            if p.trace.dma:
                raise AssertionError("Unexpected DMA request during the inhibited NMI")
            p.run(stop.pc, stop=(WAIT,), limit=35000)
        if p.pc != WAIT:
            raise AssertionError("Missing scheduler return")
        scene.check(p, t)
        yield t, p
        t += 1
