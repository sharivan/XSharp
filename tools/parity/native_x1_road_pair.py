"""X1 controls for selector changes, slot ties and hardware OBJ order."""
from functools import lru_cache
import json
import re

import native_layouts as layouts
import native_x1_stage_composition as stages
import native_x1_oam_order as order
from native_probe import Probe
from managed_field_symbols import source_bytes
from test_x1_bank81_effects import foreground
from test_x1_stage_admission import STOP
from test_x1_road_chassis import SHEET, READ_PNG, screen_part


REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
SOURCE = "XSharp.Tests/RoadAttackerPairImportTests.cs"
WHEELS, SHELL, OTHER, UPPER = 0x0EE8, 0x0F28, 0x0F68, 0x0FA8
PLAYER = 0x0BA8
FIXED = (0x0C38, 0x0C58, 0x0C78, PLAYER)


@lru_cache
def fixture():
    """Read the test's pair and apply its integer scene translation privately."""
    text = source_bytes(SOURCE, revision=REVISION).decode()
    order.require("PrepareStoppedRoadAttacker" in text, "Missing source fixture")
    pair = {}
    for d in (WHEELS, SHELL):
        block, = re.findall(r'Convert\.FromHexString\(([^)]+?)\).CopyTo\(ram, 0x%04X\)' % d, text)
        raw = bytes.fromhex("".join(re.findall(r'"([\dA-F]+)"', block)))
        order.require(len(raw) == 64, "Unexpected record length")
        order.require((raw[6], raw[9], raw[0x23], raw[0x25]) == (27, 1, 27, 1), "Wrong original room")
        pair[d] = bytes(v if i not in (6, 9, 0x23, 0x25) else 0 for i, v in enumerate(raw))
    return pair


@lru_cache(maxsize=1)
def _terrain(image):
    # Keep the cartridge map in its original coordinate system. The
    # integration fixture translates only the actors into its small world.
    p = foreground(image, 0)
    p.put(0x0B95, layouts.pointer_rows(image, layouts.GAMES["X1"])[0][3], 3)
    return p._ram


def fresh(image, resource=None, *, grounded=True):
    p = Probe(image, db=0x86)
    left, top = 0, 0
    if grounded:
        p._ram.update(_terrain(image))
        left, top = 6912, 256
    p.run(0x808A4F)
    stages._camera(p, left, top, left + 300)
    p.put(0xBB0, top + 160, 2)
    p.put(0xBCF, 16)
    p.put(0xC32, 1)
    p.put(0x1F9A, 16)
    p.put(0x1F12, 4)
    p.put(0xC0, 0x17)
    p.put(0xB3, 15)
    if resource is not None:
        resource.seed(p)
    return p


def install(p, address=WHEELS, *, right=True, shift=0, front=False):
    """Second copy, if requested, is a controlled offset and peer selector."""
    for ordinal, source in enumerate((WHEELS, SHELL)):
        d = address + ordinal * 64
        for index, value in enumerate(fixture()[source]):
            p.put(d + index, value)
        for offset in (5, 0x22):
            p.put(d + offset, p.word(d + offset) + p.word(0x1E4D) + shift, 2)
        for offset in (8, 0x24):
            p.put(d + offset, p.word(d + offset) + p.word(0x1E50), 2)
        if not right:
            p.put(d + 0x11, p.byte(d + 0x11) ^ 64)
        if front:
            p.put(d + 0x12, 2 - 2 * ordinal)
        p.put(d + 0x33, address + (1 - ordinal) * 64, 2)


def scan(p):
    p.d = 0
    p.run(0x80D500, limit=40000, stop=(0x80D51C, 0x8087A2, *STOP))
    order.require((p.pc, p.m, p.ix, p.db, p.s) == (0x80D51C, 8, 8, 0x86, 0x1FF),
                  f"Unexpected regular scan exit at {p.pc:06X}")


@lru_cache
def atlas():
    """Existing bounds and alpha reference. Do not write or export a composite."""
    frames = json.loads(SHEET.with_suffix(".json").read_bytes())
    width, _, colors = READ_PNG(SHEET.with_suffix(".png"))
    return frames, width, colors


def silhouette(p, owner):
    record = bytes(p.byte(owner + i) for i in range(64))
    camera = {"camera_x": p.word(0x1E4D), "camera_y": p.word(0x1E50)}
    return screen_part(record, camera, *atlas())
