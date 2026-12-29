"""Gravity Beetle. Verify the complete scanout, including HDMA reads during a sweep."""
from linux_x3_tunnel import pixels, stage_cell, u16, visible_objects, visible_source


# $01:D205, $01:D212 and $01:D23E, $01:D249 write the left edge
# before the right, starting at row zero. HDMA may read an intermediate
# pair. Never infer the phase from a black OBJ or an already black pixel.
OLD, LEFT, BOTH = 1, 2, 4
ALL = OLD | LEFT | BOTH


def next_phases(previous, allowed):
    """One sweep can catch up to scanout once, including one split line."""
    candidates = 0
    if previous & OLD:
        candidates = ALL
    elif previous & (LEFT | BOTH):
        candidates = BOTH
    return allowed & candidates


def row_phases(before, after, pixels, backdrop=0):
    """Possible publications for one line, constrained by *all* visible background samples."""
    left, right = before
    next_left, next_right = after
    choices = ALL
    changes = 0
    for x, source, color, displayed in pixels:
        if source.startswith("OBJ"):
            if displayed != color:
                raise ValueError(f"Different {source} at column {x}")
            continue
        original = backdrop if left <= x <= right else color
        half = backdrop if next_left <= x <= right else color
        final = backdrop if next_left <= x <= next_right else color
        choices &= ((OLD if displayed == original else 0) |
                    (LEFT if displayed == half else 0) |
                    (BOTH if displayed == final else 0))
        if not choices:
            raise ValueError(f"Unreachable window at column {x}")
        changes += displayed != original
    return choices, changes


def check_frame(folder, frame):
    """Validate every RGB555 pixel and return line constraints and reference plane counts."""
    def read(i, key):
        return (folder / f"{i}-{key}.bin").read_bytes()

    vram, cgram, oam = (read(frame, key) for key in ("VRAM", "CGRAM", "OAM"))
    objects = visible_objects(vram, oam, cgram)
    before, after = (read(i, "edge-WRAM") for i in (frame - 1, frame))
    clock = read(frame, "WRAM")[0x09CC]
    previous = frame - 1
    scroll = read(previous, "WRAM")
    while scroll[0x09CC] == clock:
        previous -= 1
        scroll = read(previous, "WRAM")
    if ((scroll[0x09CC] + 1) & 255) != clock:
        raise ValueError(f"Missing scroll update at {frame}")
    x1, y1, x2, y2 = (u16(scroll, pos) for pos in range(0xB5, 0xBD, 2))
    video = pixels(folder / f"{frame}.png")
    palette = [u16(cgram, 2*k) & 32767 for k in range(128)]
    if any(vram[0x1000:0x2000]):
        raise ValueError(f"Unexpected BG3 at {frame}")

    sky = masked = 0

    def samples(y, prior):
        nonlocal sky, masked
        for x in range(256):
            source, value = visible_source(stage_cell(vram, 1, x+x1, y+1+y1),
                                           stage_cell(vram, 2, x+x2, y+1+y2), objects.get((x, y)))
            if not source.startswith("OBJ"):
                value = palette[value]
                inside = prior[0] <= x <= prior[1]
                sky += not inside and source == "BG2L"
                masked += inside
            offset = 4 * (y*256+x)
            actual = ((video[offset] >> 3) | ((video[offset+1] >> 3) << 5)
                      | ((video[offset+2] >> 3) << 10))
            yield x, source, value, actual

    phases = bytearray()
    changes = 0
    state = OLD
    for row in range(224):
        if row <= 88 and scroll[0x8ED]:
            old = (before[row], before[256+row])
            new = (after[row], after[256+row])
        else:
            old = new = (255, 0)
        try:
            allowed, changed = row_phases(old, new, samples(row, old), palette[0])
        except ValueError as error:
            raise ValueError(f"Frame {frame}, row {row}: {error}") from error
        state = next_phases(state, allowed)
        if not state:
            raise ValueError(f"Out-of-order window update at frame {frame}, row {row}")
        phases.append(allowed)
        changes += changed
    return bytes(phases), (sky, masked, changes)
