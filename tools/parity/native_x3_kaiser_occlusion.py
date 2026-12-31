"""B195. Check high BG2 against four linked Kaiser submissions on the X3 USA image.

Keep all map, tile, CX4 and color data in memory. Output aggregate counts and
two numerical controls. Omit other objects, other planes, shake, beam windows,
color math and the latency between OBJ preparation and transfer.
"""
import argparse
from collections import Counter
from dataclasses import dataclass, replace
from struct import unpack

import annotated_routines as asm
from linux_probe_series import lookup
from native_obj_order import Submission, mode1_winner
from native_object_programs import catalogue
from native_resource_streams import descriptor, probe
from native_x3_bg_coverage import initial_tiles
from native_x3_object_order import repack
from native_object_pixels import object_page, opaque_points
from test_x3_cap_attacks import with_projectiles
from test_x3_kaiser_attacks import room_start
from test_x3_kaiser_layers import camera, words
from test_x3_sigma_defeat import BODY, LINKS


DEST = asm.ROOT / "docs/parity/cloud-reviews/b195-kaiser-occlusion.md"
SAMPLES = (0, 3, 67, 68, 151, 152, 175, 560, 561, 643, 644, 667)


@dataclass(frozen=True)
class Sample:
    visit: int
    body: tuple
    poses: tuple
    scroll: tuple
    slots: int
    first: tuple
    shared: tuple
    hidden: int
    offset_only: int
    promote_only: int
    witnesses: tuple


def layers(image):
    """Expand the stage characters and map alongside the stage 13 selector 3 OBJ transfer."""
    def expand(key):
        worker, _ = probe("X3", image, key)
        return bytes(v for a, v in worker.writes if 0x7F0000 <= a < 0x7F8000)

    transfers = {0x7C: (0x06F99E, 0x25FF81, 19776), 0xC2: (0x06FAFC, 0x29C989, 2048),
                 0xCF: (0x06FB3D, 0x2AB464, 7680)}
    if any(descriptor("X3", image, key) != info for key, info in transfers.items()):
        raise ValueError("Unexpected resource pointer or length")
    data = catalogue("X3", image)
    if data["stages"][13]["selectors"][3] != "08:90BD":
        raise ValueError("Unexpected object load set")
    vram, valid, _ = object_page("X3", image, data, 13, 3, {0xCF})
    entry = 0x060000 | int.from_bytes(asm.read(image, 0x06F3C3 + 4 + 13 * 2, 2), "little")
    key, size, dest = unpack("<BHH", asm.read(image, entry, 5))
    if (entry, key, size, dest, sum(valid)) != (0x06F4FF, 0x7C, 19776, 0x9100, 7680):
        raise ValueError("Unexpected stage 13 character transfer")
    start = (dest & 0x7FFF) * 2
    vram[0x2000:start] = initial_tiles(image)
    vram[start:start + size] = expand(key)
    cells = unpack("<1024H", expand(0xC2))
    if len(vram) != 65536 or any(vram[0x2000:0x2020]):
        raise ValueError("Missing character data or nontransparent tile zero")
    if {(w >> 10 & 7, w >> 13 & 1, w & 1023) for w in cells if w & 1023} != {
            (5, 1, i) for i in range(299, 419)}:
        raise ValueError("Expected high BG2, palette five and the complete Kaiser range")
    # BG2SC $58 selects one page. Opposite edges address the same 32 columns.
    opaque = {}
    for i, word in enumerate(cells):
        if word & 1023:
            x0, y0 = i % 32 * 8, i // 32 * 8
            for y in range(y0, y0 + 8):
                for x in range(x0, x0 + 8):
                    if color := lookup(vram, word, x, y):
                        opaque[x, y] = color
    return vram, valid, opaque


def compare(image, p, tick, resources):
    """Use actual pointers, perform queue selection again and check the CX4 projection."""
    vram, valid, opaque = resources
    owners = words(p, 0x800, 0x802, 0x804, 0x806)
    if owners != (BODY, *LINKS) or p.byte(0xEC) < 4:
        raise ValueError(f"Missing Kaiser queue on visit {tick}")
    actors = tuple(Submission(s, p.byte(s + 18), p.word(s + 5), p.word(s + 8), p.byte(s + 17),
                              p.byte(s + 22), p.byte(s + 23), p.byte(s + 24)) for s in owners)
    ordered, placed = repack(image, actors, words(p, 0x1E5D, 0x1E60))
    body, = {(a.x, a.y) for a in ordered}
    if actors != ordered or {(a.queue, a.group, a.bias) for a in actors} != {(6, 0xB3, 0)}:
        raise ValueError("Different command order or assembly group")
    if {(o.record, o.entry.priority) for o in placed} != {(0, 3), (1, 3), (2, 3), (3, 2)}:
        raise ValueError("Unexpected priority after command zero")
    points = opaque_points(placed, vram, valid)
    h, v = words(p, 0xB9, 0xBB)
    offset = p.byte(0x1EA2)
    first, shared = Counter(), Counter()
    hidden = offset_only = promote_only = 0
    witnesses = []
    for (x, y), candidates in points.items():
        part, color = candidates[0]
        first[part.record] += 1
        # OAM Y is one row before the displayed scanline.
        row = (y + v + 1) & 255
        offset_only += ((x + offset) & 255, row) in opaque
        bg = opaque.get(((x + h) & 255, row))
        if bg is None:
            continue
        shared[part.record] += 1
        e = part.entry
        winner = mode1_winner(9, e, {2: True})
        hidden += winner == "BG2H"
        promoted = replace(e, attr=e.attr | 0x10)
        promote_only += mode1_winner(9, promoted, {2: True}) == "BG2H"
        if tick == 0 and (x, y) in ((157, 134), (167, 90)):
            witnesses.append((x, y, e.slot, part.record, color, bg, winner))
    return Sample(tick, body, tuple(a.pose & 127 for a in actors), (h, v - 65536), len(placed),
                  tuple(first[i] for i in range(4)), tuple(shared[i] for i in range(4)),
                  hidden, offset_only, promote_only, tuple(sorted(witnesses)))


def measure(image):
    resources = layers(image)
    p = room_start(image)
    # This opening does not run the full ascent. Restore its measured HalfX state
    # and the high bytes preserved by the two 8-bit stores at $05:9A73/78.
    if words(p, 0x1E5D, 0x1E60, 0x1EA2, 0x1EA4) != (1792, 2560, 76, 0):
        raise ValueError("Unexpected synthetic opening camera or offset")
    for address, value in ((0x1E98, 0x0E01), (0x1E9D, 716), (0x1EA0, -512)):
        p.put(address, value, 2)
    p.put(0x1EA3, 0xFF)
    p.put(0x1EA5, 0xF4)
    rows = []
    for t in range(SAMPLES[-1] + 1):
        if t:
            with_projectiles(p, 827 + t)
        _, writes = camera(p)
        h, v = words(p, 0xB9, 0xBB)
        if writes != [(0x06210F, h & 255), (0x06210F, h >> 8), (0x062110, v & 255), (0x062110, v >> 8)]:
            raise ValueError(f"Different BG2 port order at visit {t}")
        if words(p, 0x1E5D, 0x1E60) != (1792, 2560):
            raise ValueError(f"Camera moved at visit {t}")
        if ((p.word(BODY + 5) + h) & 255, (p.word(BODY + 8) + v) & 255) != (128 + int(152 <= t < 644), 128):
            raise ValueError(f"Body alignment changed at visit {t}")
        if t in SAMPLES:
            rows.append(compare(image, p, t, resources))
    return len(resources[2]), rows


def render(opaque, rows):
    table = []
    for r in rows:
        poses = "/".join(f"{v:02X}" for v in r.poses)
        table.append(f"| {r.visit} | {r.body[0]},{r.body[1]} | {r.scroll[0]},{r.scroll[1]} | "
                     f"`{poses}` | {r.slots} | {sum(r.first):,} | {sum(r.shared):,} | {r.hidden} |")
    intro = rows[0]
    breakdown = []
    for index, kind in enumerate(("$5F", "$44/04", "$44/00", "$44/02")):
        breakdown.append(f"| `{kind}` | {intro.first[index]:,} | {intro.shared[index]:,} | "
                         f"{'BG2 high' if index == 3 else 'OBJ3'} |")
    return f"""# B195 · Where the Kaiser body hides its last linked part

ENG-20261229-16, X3 USA. At the controlled combat entry the [BG2
page](b195-kaiser-layers.md) and the four actor records have
**{sum(intro.shared):,} opaque intersections**. BG2 wins at **{intro.hidden}** of them.
The hidden points belong to `$44/02`. No other actor or background
participates in this comparison.

## First contact between the planes

Use screen X and the OAM Y row. For example, at (157,134) the
first opaque object is slot 58, from `$44/02` with palette index
195. The map source is (105,135), palette index 95. High BG2
covers OBJ2. At (167,90) the first object is slot 16 from `$5F`
with palette index 207. Its OBJ3 outranks the opaque source at
(115,91), also index 95. These numbers identify CGRAM entries.
They do not specify final RGB values.

| Queue 6, in order | First opaque OBJ points | Also opaque on BG2 | Winner there |
| --- | ---: | ---: | --- |
{chr(10).join(breakdown)}

Keep the [controller's horizontal offset](b195-kaiser-layers.md#engine-checks)
separate from the BG2 scroll. At entry, substituting 76 for 716
reduces the intersection count to {intro.offset_only}. Keeping 716 and raising
only OBJ2 to OBJ3 leaves all {sum(intro.shared):,} intersections but reduces
the number won by the background to {intro.promote_only}. Changing one input
at a time isolates displacement from priority. These are projected
controls. They do not run the Windows renderer.

## Movement through both reversals

Visit 0 is the end of the [opening](b195-doppler-final.md), visit 827
on its original clock. Coordinates are integers. Poses are the low
seven bits of `+$17` in the queue order above. Slots count the
projected pieces excluding the reserved 16. OBJ points count each
screen coordinate once after selecting the first opaque object. The
last two columns count the intersections with BG2 and the subset
where BG2 wins.

| Visit | Body X,Y | HOFS,VOFS | Poses | Slots | OBJ points | Shared | BG2 wins |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

The [left clamp](../native-code/x3/x3-shared-059c9d.md) at
`$05:9C38–49` increments the offset once more on visit 152, while
returning the body to the same X. The map consequently shifts left
one pixel relative to the body. On visit 644, `$05:9C5D` restores
the offset to 76. For all 668 successive controls, body screen X plus
HOFS modulo 256 is 129 at visits 152–643 and 128 elsewhere. Body
screen Y plus VOFS modulo 256 stays 128. The projection uses
`(x + HOFS, y + VOFS + 1)` modulo 256. The extra row converts OAM
Y to the background sample scanline.

## Reproduction and limits

Run `python -B tools/parity/native_x3_kaiser_occlusion.py` in XSharp with
`XSHARP_TEST_ROM_X3` set. Add `--write` to regenerate the table. The
image SHA-1 is `{asm.REVISIONS['X3'].upper()}`. The test uses the
following private inputs in memory.

| Use | Descriptor on bus / file | Stream on bus / file | Output bytes |
| --- | --- | --- | ---: |
| Stage characters `$7C` | `06:F99E / 03799E` | `25:FF81 / 12FF81` | 19,776 |
| Map `$C2` | `06:FAFC / 037AFC` | `29:C989 / 14C989` | 2,048 |
| OBJ characters `$CF` | `06:FB3D / 037B3D` | `2A:B464 / 153464` | 7,680 |

The stage transfer at `$06:F4FF` begins at VRAM word `$1100`.
The [object program](../native-object-programs/x3.md) for stage 13,
selector 3, starts at `$08:90BD`. The map contains {opaque:,} opaque
points. Tile zero is transparent in the forced-blank initialization.

After the isolated opening, restore the settled HalfX record from
the [ascent and page checks](b195-kaiser-layers.md). Keep the foreground
camera at (1792,2560). Run the projectile and enemy passes followed by
the secondary camera, then check the four scroll port stores on each
visit. At the {len(rows)} selected visits, take the four queued pointers,
repeat selection at `$02:D65B`, run the packer at `$03:8DA0` and CX4
command zero, and compare all accepted entries to the assembly
projection. Reject missing tiles and possible line overflows.
Use mode 1 with BG3 priority enabled, retaining just OBJ and BG2.

These tests isolate the two layers on the same update. The actual
display can combine an older OBJ transfer with a later scroll.
Checking that delay, camera shake, BG1, windows, shots, HUD and color
math requires a second-form display capture. The [private
ascent](b194-doppler-ascent.md) only reaches the first form.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(*measure(asm.load_game("X3")))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Kaiser overlap report differs. Review before using --write.")
    print(f"Verified {len(SAMPLES)} Kaiser projections through visit {SAMPLES[-1]}.")


if __name__ == "__main__":
    main()
