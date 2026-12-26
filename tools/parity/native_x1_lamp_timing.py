"""Isolate the first Hotarion crossing and its channel buffers in X1 stage 06."""
from native_probe import Probe


BODY = 0x0EA8
# Addresses are linear WRAM offsets. The last region includes the untouched gaps.
REGIONS = ((BODY, BODY+64), (0xC3, 0xC4), (0xAA1, 0xAAF), (0xAD2, 0xAE6), (0xB22, 0xB36),
           (0x1F2C, 0x1F2D), (0x1D000, 0x1D600))


def seed(rom, camera=1249):
    """Observed subcase. Supply the allocation, stale fields and stationary camera once."""
    p = Probe(rom, db=0x86, d=BODY)
    for addr, word in ((0x1E4D, camera), (0x1E50, 527), (0xBAD, 1377), (0xBB0, 655),
                       (BODY+5, 1526), (BODY+8, 568), (BODY+12, 0xFA7A), (BODY+0x34, 0x7202)):
        p.put(addr, word, 2)
    for addr, byte in ((0x1F7A, 6), (0xBCF, 16), (BODY, 1), (BODY+10, 0x37),
                       (BODY+0x11, 0x2D), (BODY+0x38, 2), (0x7F8355, 0x29)):
        p.put(addr, byte)
    for offset in range(0x7FD000, 0x7FD600):
        p.put(offset, 0x55)
    return p


def verify_seed(w):
    """Keep the tested inputs distinct from implied power-on values."""
    if (len(w) != 131072 or w[0x18255] or w[0x18355] != 0x29 or w[0x1D000:0x1D600] != b"\x55"*1536
            or w[BODY+0x11] != 0x2D or w[BODY+0x34:BODY+0x36] != b"\x02\x72" or w[BODY+0x38] != 2):
        raise ValueError("Unexpected Hotarion slot or lookup values")


def publish(p):
    """Run the separate channel selector and 80-byte copy before the actor pass."""
    saved = p.a, p.x, p.y, p.d, p.db, p.p
    p.d, p.db = 0, 0x80
    p.run(0x8083D9, limit=9000)
    writes = [value for addr, value in p.writes if addr & 65535 == 0x420C]
    if writes != [p.byte(0xC3)]:
        raise ValueError("Unexpected HDMA enable write")
    p.a, p.x, p.y, p.d, p.db, p.p = saved
    return writes[0]


def visit(p):
    """One normal dispatch, including the snapshot and the unmodified camera check."""
    if not p.byte(BODY) or p.byte(BODY+10) != 0x37:
        raise ValueError("Inactive or different slot")
    p.run(0x80D546, limit=40000)
    if (p.pc, p.db, p.d, p.m, p.ix) != (0x80FADE, 0x86, BODY, 8, 8):
        raise ValueError("Unexpected actor return")
    return dict(publications=p.trace.count(0x87A5AE), toggles=p.trace.count(0x87A69D),
                motion=p.trace.count(0x82823E), second=0x87A4BC in p.trace,
                hp=p.byte(BODY+39), selector=p.byte(BODY+43), inset=p.byte(BODY+31),
                x=p.word(BODY+5)-p.word(0x1E4D), live=p.word(0xAD3), pending=p.word(0xB23))


def check(p, w):
    if len(w) != 131072:
        raise ValueError("Expected a complete WRAM image")
    for start, end in REGIONS:
        for i in range(start, end):
            if w[i] != p.byte(0x7E0000+i):
                raise ValueError(f"Hotarion results differ at ${0x7E0000+i:06X}")
