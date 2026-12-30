"""Private occupancy checks for X3 backgrounds. Keep all input and scratch data in memory."""
from native_probe import Probe


def initial_tiles(image):
    """Run the first forced-blank pass. Return the 16 tiles at VRAM words $1000–10FF."""
    p = Probe(image, db=6, x=0)
    p.put(0x4210, 0)
    p.run(0x0087D7, limit=12000)
    control = [(a, v) for a, v in p.writes if 0x062115 <= a <= 0x062117]
    if control != [(0x062115, 128), (0x062116, 0), (0x062117, 16)]:
        raise ValueError("Unexpected VRAM port configuration")
    pairs = [(a, v) for a, v in p.writes if a in (0x062118, 0x062119)]
    if len(pairs) != 512 or any(a != 0x062118 + (i & 1) for i, (a, _) in enumerate(pairs)):
        raise ValueError("Expected 256 low/high word pairs")
    return bytes(v for _, v in pairs)


def occupied(tiles, descriptor, row):
    """Eight opacity bits, leftmost at bit 7. The byte array starts at VRAM word $1000."""
    if not 0 <= row < 8 or not 0 <= descriptor <= 0xFFFF:
        raise ValueError("Invalid tile row or descriptor")
    start = (descriptor & 1023) * 32
    if start + 32 > len(tiles):
        raise ValueError("Unpopulated tile slot")
    i = start + (7 - row if descriptor & 0x8000 else row) * 2
    bits = tiles[i] | tiles[i + 1] | tiles[i + 16] | tiles[i + 17]
    return int(f"{bits:08b}"[::-1], 2) if descriptor & 0x4000 else bits
