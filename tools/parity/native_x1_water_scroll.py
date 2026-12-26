"""Execute the X1 type 1 ID $27 controller without advancing a game or drawing a layer."""
from native_probe import Probe

SLOT = 0x1948
OUTPUTS = ((SLOT, SLOT+32), (0x0AAF, 0x0AB6), (0x0B36, 0x0B6B), (0x1DA1A, 0x1DA62))
ENTRY = 0x80F50E


def seed(rom, state):
    """Import only the pool, BG2 Y and HDMA inputs of the selected call site."""
    if len(state) != 131072 or not state[SLOT] or state[SLOT+10] != 0x27:
        raise ValueError("Expected an active type 1 ID 27h at $1948")
    p = Probe(rom, db=0x86, d=SLOT)
    for start, end in ((0x1928, 0x1D08), (0x1E90, 0x1E92), *OUTPUTS[1:]):
        for i in range(start, end):
            p.put(0x7E0000+i, state[i])
    return p


def update(p):
    """The binding stub returns at its own RTS with byte registers and the selected D intact."""
    p.run(ENTRY, limit=2200)
    if (p.pc, p.db, p.d, p.m, p.ix) != (0x80F512, 0x86, SLOT, 8, 8):
        raise ValueError("Unexpected water scroll return contract")


def check(p, wram):
    """Compare the full slot, channel record, both indirect buffers and the staging area."""
    if len(wram) != 131072:
        raise ValueError("Expected a complete WRAM image")
    for start, end in OUTPUTS:
        for i in range(start, end):
            if wram[i] != p.byte(0x7E0000+i):
                raise ValueError(f"Scroll output differs at ${0x7E0000+i:06X}")


def controls(p):
    """Return (line count byte, indirect address) pairs up to the two-byte terminator."""
    rows = []
    for i in range(0xB36, 0xB6A, 3):
        count = p.byte(i)
        if not count:
            if p.byte(i+1):
                raise ValueError("Nonzero end high byte")
            return rows
        rows.append((count, p.word(i+1)))
    raise ValueError("Missing end of indirect list")
