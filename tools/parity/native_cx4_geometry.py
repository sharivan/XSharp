"""Independent fixed-point checks for the instrumented command. No graphics output."""


def wrap(x):
    return (x + 0x800000) % 0x1000000 - 0x800000


def rotation(rom, control):
    """The low seven bits of an angle select a full turn. The eighth bit is redundant."""
    phase = (control & 127)*4
    quadrant, index = divmod(phase, 128)
    idx = 128-index if quadrant & 1 else index
    sine, cosine = (65535, 0) if idx == 128 else (rom[512+idx] >> 8, rom[896+idx] >> 8)
    return (-sine if quadrant >= 2 else sine, -cosine if quadrant in (1, 2) else cosine)


def project(rom, angles, scale, center, vector):
    """Return the two full 24-bit results and the transformed depth."""
    def fixed(a, b):
        return (a*b)//65536

    x, y, z = map(wrap, vector)
    anchor = wrap(center)
    z = wrap(z-anchor)
    s, c = rotation(rom, angles)
    y, z = wrap(fixed(y, c)+fixed(z, s)), wrap(fixed(z, c)-fixed(y, s))
    s, c = rotation(rom, angles >> 8)
    x, z = wrap(fixed(x, c)-fixed(z, s)), wrap(fixed(z, c)+fixed(x, s))
    s, c = rotation(rom, angles >> 16)
    x, y = wrap(fixed(x, c)+fixed(y, s)), wrap(fixed(y, c)-fixed(x, s))
    return ((48+(x*wrap(scale)//16777216)) & 0xFFFFFF,
            (48+(y*wrap(scale)//16777216)) & 0xFFFFFF, (z+anchor) & 0xFFFFFF)


def path(rom, first, last, mask):
    """Yield the internal byte address and two-plane word mask for every inclusive step."""
    x0, y0 = first
    x1, y1 = last
    dx, dy = abs(x1-x0), abs(y1-y0)
    large, small = max(dx, dy), min(dx, dy)
    skew = (rom[large] >> 15)*small if small else 0
    sx, sy = (256, skew) if dx > dy else (skew, 256)
    if x0 >= x1:
        sx = -sx
    if y0 >= y1:
        sy = -sy
    for i in range(large+1):
        x = (x0*256+i*sx)//256
        y = (y0*256+i*sy)//256
        if not (0 <= x < 96 and 0 <= y < 96):
            raise ValueError("Synthetic command left the internal buffer")
        at = 0x300 + (y//8)*192 + (x//8)*16 + (y & 7)*2
        yield at, mask >> (x & 7)
