"""P04. Load the suspended X2 wait loop and verify the active reconstructed layers."""

from hashlib import sha1

from linux_movie_audit import require
import native_x2_moth_reaching as reach

game, slope, moth = reach.game, reach.slope, reach.moth
rx, WRAM = slope.rx, slope.WRAM
SAVED = ((0, slope.LOW), (0xFA00, 0xFE00), (0xFFFE, 0xFFFF), (0x18000, 0x18400), (0x1D000, 0x1D002))


def restore(task, image, data, layers, *, extra=(), odd=False):
    """Read only identified save ranges. Return the PC, MAR and stack for route-specific checks."""
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Different X2 revision")
    spans = SAVED+extra
    wanted = {a//rx.PAGE for a in (rx.COUNTER, rx.CPU, rx.SMP)}
    for a, end in spans:
        wanted.update(range((WRAM+a)//rx.PAGE, (WRAM+end-1)//rx.PAGE+1))
    pages = rx.pages(data, wanted)

    def take(a, size):
        i, pos = divmod(a, rx.PAGE)
        return b"".join(pages[k] for k in range(i, (a+size-1)//rx.PAGE+1))[pos:pos+size]

    def field(a, size=1, signed=False):
        return int.from_bytes(take(a, size), "little", signed=signed)

    c = rx.CPU
    cpu = take(c, 0x50)
    flags = cpu[25:33]
    status = sum(v << i for i, v in enumerate(flags))
    regs = (field(c+12, 2), field(c+14, 2), field(c+16, 2), status, field(c+22, 2), field(c+24), field(c+20, 2))
    require(not cpu[33] and max(flags) == 1 and regs[3:] == (0x36, 0, 6, 0x2FF), "Unexpected wait-loop state")
    origin = field(rx.COUNTER, 8)
    phase = moth.vblank_phase(1, origin)
    clock = rx.Seed(origin, 1, 0, 0, field(c+0x48, 8), field(rx.SMP+0x20, 8), field(rx.SMP+0x28, 8, True))
    require(phase.origin == origin and phase.odd == odd and (clock.cpu_rate, clock.receiver_rate) == (21477272, 2050560)
            and clock.debt in (2, 4), "Different clock convention")
    rx.device_phase(data, origin, 4-clock.debt)
    low = take(WRAM, slope.LOW)
    high = {0x7E0000+a+i: b for a, end in spans[1:] for i, b in enumerate(take(WRAM+a, end-a))}
    p = task(image, low, high, regs)
    require(not p.byte(0x09CE), "Expected an idle wait")
    # Check the active extents. Unused tails need not be blank.
    fg, bg = layers
    checks = ((0x2000, 0x25DE), (0x2680, 0x26D5), (0x2800, fg), (0xA600, bg),
              (0xE800, 0xF000), (0xFFC0, 0xFFC6))
    slope.boot.check_high(data, {0x7E0000+a: p.byte(0x7E0000+a) for start, end in checks for a in range(start, end)})
    return p, phase, (field(c+8, 3), field(c+0x28, 3)), clock.debt, rx.cpu_page(data)


def verify_stack(page, pairs):
    require(len(page) == rx.PAGE, "Missing CPU thread")
    for offset, ret in (*pairs, (0xF28, 0x11EB17)):
        require(int.from_bytes(page[offset:offset+8], "little") == rx.HOST+ret, "Different suspended instruction")
