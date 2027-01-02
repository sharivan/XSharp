"""Order and opacity checks for one SNES OBJ plane on the three USA revisions.

The caller supplies the observed submission order, HUD reservation and display
delay. Do not sort by priority, slot address, direction or distance. Coordinates
use the OAM rows before any presentation offset. Only 8/16 square OBJs in a
non-interlaced, unrotated view are in scope. For overflow, use overflow_pixels.
"""

from dataclasses import dataclass


@dataclass(frozen=True, slots=True)
class Entry:
    slot: int
    x: int  # signed nine-bit position
    y: int  # low byte with wrap
    tile: int  # low byte, page is attr bit zero
    attr: int
    side: int

    @property
    def priority(self):
        return self.attr >> 4 & 3


@dataclass(frozen=True, slots=True)
class Submission:
    owner: int | str
    queue: int | str
    x: int
    y: int
    attr: int
    group: int
    pose: int
    bias: int
    dy: int = 0  # X1 field +19


@dataclass(frozen=True, slots=True)
class Placement:
    entry: Entry
    owner: int | str
    queue: int | str
    record: int
    part: int


def unpack(oam):
    """Decode actual slots, including the HUD, hidden tail and stale fields."""
    if len(oam) != 544:
        raise ValueError("Expected exactly 544 OAM bytes")
    result = []
    for slot in range(128):
        x, y, tile, attr = oam[4*slot:4*slot+4]
        flags = oam[512+(slot >> 2)] >> ((slot & 3)*2)
        result.append(Entry(slot, x-((flags & 1) << 8), y, tile, attr, 16 if flags & 2 else 8))
    return tuple(result)


def address(game, image, submission):
    from native_sprite_assemblies import TABLES, pointer
    table = pointer(image, TABLES[game].root+3*submission.group)
    return pointer(image, table+3*(submission.pose & 127))


def _signed(value, bits):
    half = 1 << (bits-1)
    return ((value+half) & (half*2-1))-half


def project(game, image, submissions, camera, reserve):
    """Predict accepted part numbers and final OAM slots without touching VRAM.

    Rejected rows never consume a slot. Preserve the source index across those
    gaps and the submission index across omissions. X1 uses CPU word arithmetic.
    X2 and X3 sign extend input words before the CX4 arithmetic.
    """
    from native_sprite_assemblies import parts
    if game not in ("X1", "X2", "X3") or not 0 <= reserve < 128:
        raise ValueError("Expected a known game and room for at least one OBJ")
    x1 = game == "X1"
    result = []
    for record, actor in enumerate(submissions):
        px = _signed(actor.x, 16)-_signed(camera[0], 16)
        py = _signed(actor.y, 16)-_signed(camera[1], 16)
        if x1:
            py += _signed(actor.dy, 8)
        flip = actor.attr & (0x40 if x1 else 0xC0)
        source = address(game, image, actor)
        for part, (dx, dy, tile, flags, side) in enumerate(parts(game, image, source)):
            x = px+(-dx-side if flip & 0x40 else dx)
            y = py+(-dy-side if flip & 0x80 else dy)
            if x1:
                x, y = _signed(x, 16), _signed(y, 16)
                if not -16 <= x <= 254:
                    continue
            if not -15 <= y <= 223:
                continue
            attr = ((flags & 0xCE) | (actor.attr & 63)) ^ flip
            entry = Entry(reserve+len(result), _signed(x, 9), y & 255, (tile+actor.bias) & 255, attr, side)
            result.append(Placement(entry, actor.owner, actor.queue, record, part))
            if entry.slot == 127:
                if x1:
                    raise ValueError("Full X1 list requires a separate abort-path observation")
                return tuple(result)
    return tuple(result)


def row_budget(entries, y):
    """Conservative object and 8-pixel tile counts before horizontal clipping."""
    visible = tuple(e for e in entries if ((y-e.y) & 255) < e.side)
    return len(visible), sum(e.side//8 for e in visible)


def ink(entry, vram, x, y, *, base=0xC000, gap=0x2000):
    """Palette address or zero for a transparent or uncovered OBJ pixel."""
    if len(vram) != 65536:
        raise ValueError("Expected a 64 KiB byte-addressed VRAM")
    dx, dy = x-entry.x, (y-entry.y) & 255
    if dx < 0 or dx >= entry.side or dy >= entry.side:
        return 0
    if entry.attr & 0x40:
        dx = entry.side-1-dx
    if entry.attr & 0x80:
        dy = entry.side-1-dy
    col = ((entry.tile & 15)+(dx >> 3)) & 15
    row = ((entry.tile >> 4)+(dy >> 3)) & 15
    ptr = base+gap*(entry.attr & 1)+(row*16+col)*32+(dy & 7)*2
    mask = 128 >> (dx & 7)
    index = sum(1 << bit for bit, offset in enumerate((0, 1, 16, 17)) if vram[(ptr+offset) & 65535] & mask)
    return 128+((entry.attr >> 1) & 7)*16+index if index else 0


def overflow_pixels(entries, vram, y):
    """Changed (unlimited, fetched) CGRAM indices on one OBJ scanline.

    Range selection keeps the first 32 entries in OAM order. Fetch runs
    backwards over those entries, taking at most 34 columns even when a
    tile is transparent. Pixel priority is still the lower slot number.
    """
    row = [e for e in entries if ((y - e.y) & 255) < e.side and (e.x == -256 or e.x > -e.side)]
    if len(row) <= 32 and sum(e.side for e in row) <= 34 * 8:
        return {}
    remaining = 34
    all_ink, fetched = {}, {}
    for i in reversed(range(len(row))):
        e = row[i]
        for left in range(e.x, e.x + e.side, 8):
            if e.x != -256 and not -7 <= left < 256:
                continue
            visible = i < 32 and remaining > 0
            if visible:
                remaining -= 1
            for x in range(max(0, left), min(left + 8, 256)):
                color = ink(e, vram, x, y)
                if color:
                    all_ink[x] = color
                    if visible:
                        fetched[x] = color
    return {x: (c, fetched.get(x, 0)) for x, c in all_ink.items() if fetched.get(x) != c}


def samples(oam, vram, x, y, *, base=0xC000, gap=0x2000):
    """All opaque (Entry, CGRAM index) pairs, nearest OBJ first."""
    entries = unpack(oam)
    objects, tiles = row_budget(entries, y)
    if objects > 32 or tiles > 34:
        raise ValueError("The conservative line budget needs an overflow analysis")
    return tuple((entry, index) for entry in entries
                 if (index := ink(entry, vram, x, y, base=base, gap=gap)))


MODE_1 = {
    1: ("OBJ3", "BG1H", "BG2H", "OBJ2", "BG1L", "BG2L", "OBJ1", "BG3H", "OBJ0", "BG3L"),
    9: ("BG3H", "OBJ3", "BG1H", "BG2H", "OBJ2", "BG1L", "BG2L", "OBJ1", "BG3L", "OBJ0"),
}


def mode1_winner(mode, obj, backgrounds):
    """Order a single enabled plane after OBJ selection, before color math.

    Pass the first opaque Entry or None and map actual opaque BG numbers to
    booleans for high (True) and low (False). Mask layers and windows first.
    """
    if any(bg not in (1, 2, 3) or type(high) is not bool for bg, high in backgrounds.items()):
        raise ValueError("Expected opaque BG numbers 1..3 and boolean priority bits")
    active = {f"BG{bg}{'H' if high else 'L'}" for bg, high in backgrounds.items()}
    if obj is not None:
        active.add(f"OBJ{obj.priority}")
    return next((name for name in MODE_1[mode & 15] if name in active), "backdrop")
