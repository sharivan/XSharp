"""X2 and X3 USA. Check which opaque OBJ wins in a controlled group before BG selection.

Rebuild the requested tiles in memory from the private revision. Missing tiles,
out-of-order slots and unsupported scanline loads are errors, never transparency.
"""

from struct import unpack

import native_object_programs as programs
from native_obj_order import ink, row_budget
import native_resource_streams as streams


def object_page(game, image, data, stage, selector, resources):
    """Replay one set and its selected workers. Return only in-memory inputs."""
    if game not in ("X2", "X3"):
        raise ValueError("Expected an X2 or X3 object table")
    path = data["stages"][stage]["selectors"][selector]
    listing, = [item for item in data["loadSets"] if item["address"] == path]
    task, publications = programs.probe_set(game, image, data, stage, selector)
    dispatches = [part for _, batch in publications for part in batch]
    staging = bytearray(32768)
    selected = set()
    for row in listing["records"]:
        key = int(row["resource"], 16)
        if key not in resources:
            continue
        selected.add(key)
        base = row["stagingOffset"]
        worker, _ = streams.probe(game, image, key, base=base)
        end = base + row["outputBytes"]
        if end != worker.x:
            raise ValueError("Worker size changed")
        for a, value in worker.writes:
            if 0x7F0000 + base <= a < 0x7F0000 + end:
                staging[a & 0xFFFF] = value
    if selected != set(resources):
        raise ValueError("Wrong stage set for requested graphics")
    # An unselected transfer invalidates any earlier data at the same destination.
    vram = bytearray(65536)
    valid = bytearray(65536)
    for part in dispatches:
        mode, dest, size, start, bank = unpack("<BHHHB", part)
        a = 2 * dest
        b = a + size
        if mode != 128 or bank != 127 or b > len(vram) or start + size > len(staging):
            raise ValueError("Unsupported scatter descriptor")
        row, = [r for r in listing["records"]
                if r["stagingOffset"] <= start and
                start + size <= r["stagingOffset"] + r["outputBytes"]]
        vram[a:b] = staging[start:start + size]
        valid[a:b] = bytes([int(row["resource"], 16) in selected]) * size
    metadata = tuple((a, v) for a, v in task.writes if 0x7F8200 <= a < 0x7F8400)
    return vram, valid, metadata


def validate_tile(entry, valid):
    for row in range(entry.side // 8):
        for col in range(entry.side // 8):
            tile = (((entry.tile >> 4) + row) & 15) * 16 + ((entry.tile + col) & 15)
            a = 0xC000 + 0x2000 * (entry.attr & 1) + 32 * tile
            if valid[a:a + 32] != bytes([1]) * 32:
                raise ValueError(f"Missing tile for OAM slot {entry.slot}")


def opaque_points(placements, vram, valid):
    """Keep every opaque candidate, including covered pieces of the same actor."""
    entries = [p.entry for p in placements]
    if len(vram) != 65536 or len(valid) != 65536:
        raise ValueError("Expected two byte-addressed 64 KiB maps")
    if any(a.slot >= b.slot for a, b in zip(entries, entries[1:])):
        raise ValueError("Expected increasing physical OAM indexes")
    for y in range(224):
        objects, tiles = row_budget(entries, y)
        if objects > 32 or tiles > 34:
            raise ValueError(f"Possible scanline overflow on row {y}")
    points = {}
    for part in placements:
        e = part.entry
        validate_tile(e, valid)
        for dy in range(e.side):
            y = (e.y + dy) & 255
            if y >= 224:
                continue
            for x in range(max(0, e.x), min(256, e.x + e.side)):
                color = ink(e, vram, x, y)
                if color:
                    points.setdefault((x, y), []).append((part, color))
    return points
