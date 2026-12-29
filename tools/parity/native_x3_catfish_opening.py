"""P04. The two CPU intervals on either side of the external Begin operation."""
from native_x3_catfish_scenes import BEGIN, word
from native_x3_catfish_scheduler import Stop, TaskProbe, Vector


SAVED = ((0x13B, 0x998C), (0x139, 0x9B3F), (0x137, 0xA2BF), (0x135, 0xB49E))
# Measured non-wait vectors in the first 37 transitions. The worker
# already owns the CPU when observation zero is taken.
OPENING = {
    1: Vector(0x00B779, 0x2BA, 0x0350, 0x0CC9, 0xB4E9, 0x7F, 0x24),
    2: Vector(0x00B785, 0x2BA, 0x0108, 0x0EFC, 0xB6C2, 0x7F, 0x25, 0x00B783),
    5: Vector(0x00B7E9, 0x2BA, 0x0100, 0x0238, 0xA123, 0x7F, 0x26),
    8: Vector(0x00B7B6, 0x2BA, 0x0600, 0x0640, 0x8DAF, 0x7F, 0xA5),
    9: Vector(0x00B77F, 0x2BA, 0x0408, 0x092C, 0x8F6B, 0x7F, 0x25),
    10: Vector(0x00B793, 0x2BA, 0x0100, 0x0BF0, 0x9126, 0x7F, 0xA4),
    15: Vector(0x00B77B, 0x2BA, 0x0601, 0x1038, 0xFAD9, 0x7F, 0x24, 0x00B779),
    16: Vector(0x00818C, 0x2B6, 0x034F, 0x1374, 0xFC44, 0x06, 0x26),
    17: Vector(0x00B7B8, 0x2BA, 0x130F, 0x1658, 0xFDC7, 0x7F, 0xA5),
    22: Vector(0x00B793, 0x2BA, 0x0202, 0x19E0, 0xD49D, 0x7F, 0xA5),
    28: Vector(0x008823, 0x133, 0xFFB1, 0x00FF, 0x0000, 0x06, 0xB5),
}


def opening(image, scene):
    if scene.name != BEGIN:
        raise ValueError("Expected X3 Catfish Begin")
    p = TaskProbe(image, scene.sample(0), returns=SAVED)
    p.s = 0x2BF
    p.run(0x00B730, stop=Stop(p, OPENING[1]), limit=100000)
    scene.check(p, 0)
    for t in range(1, 38):
        if t == 28:
            # The observation falls inside the NMI-disabled section.
            # Run the remaining loop and re-enable NMI before vectoring.
            p.run(p.pc, stop=(0x008823,), limit=1100)
            if len(p.trace) != 1089 or p.trace.count(0x0087F2) != 13 or 0x04DA70 not in p.trace:
                raise AssertionError("Unexpected interval before NMI 28")
        if t in OPENING:
            pc = p.continue_at(scene.pad(t), OPENING[t], t)
        else:
            pc = p.admit(scene.pad(t), word(scene.sample(t), 0x02FD))
        if t == 27:
            p.run(pc, stop=(0x0087F2,), limit=100000)
            if 0x04DA79 not in p.trace or p.byte(0x00B4) != 0x80:
                raise AssertionError("Expected forced blank before the first iteration")
            # The last counter on the stack is 2. Three complete iterations
            # precede the compatible point at the fourth PHA.
            for i in range(3):
                if p.a & 255 != i:
                    raise AssertionError("Unexpected blanking loop counter")
                p.run(0x0087F2, stop=(0x0087F3,))
                p.run(0x0087F3, stop=(0x0087F2,), limit=100)
        else:
            p.step(pc, OPENING.get(t + 1))
        scene.check(p, t)
        yield t, p


def after_external(image, prior):
    # At vector 75 the ordinary scheduler wait has Y=$C9.
    return TaskProbe(image, prior, y=0xC9)


def markers(scene):
    """Inspect only scheduler state, P1 and the occupied effect headers."""
    if scene.name != BEGIN:
        raise ValueError("Expected X3 Catfish Begin")
    for t in range(37, 75):
        row = scene.sample(t)
        active = 38 <= t < 74
        expected = (190 if t > 37 else 189, 30, 0, 255 if active else 0,
                    3 if active else 2, 0 if active else 1, 0, 0x138)
        actual = (row[0x09CB], row[0x09CC], row[0x09CD], row[0x09CE],
                  row[0x30], row[0x31], row[0xA0], word(row, 0x34))
        if actual != expected or scene.pad(t):
            raise AssertionError(f"Unexpected scheduler markers at Begin {t}")
        if [s for s in range(0x1818, 0x1D18, 0x20) if row[s]] != [0x1818, 0x1838]:
            raise AssertionError(f"Unexpected occupied effect headers at Begin {t}")
        yield t, actual
