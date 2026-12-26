"""Assembly directories and per-entry consumer checks. Never writes frames or art."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1
import json

import annotated_routines as asm
from native_probe import Probe

DEST = asm.ROOT / "docs/parity/native-sprite-assemblies"
ACTOR = 0x0A80


@dataclass(frozen=True)
class Directory:
    root: int
    selector: int
    consumer: int
    review: str


TABLES = {
    "X1": Directory(0x8D8000, 0x80D6F8, 0x80D6BD, "x1-service-819588"),
    "X2": Directory(0x0D8000, 0x00D46B, 0x00D42A, "x2-service-00d25a"),
    "X3": Directory(0x0D8000, 0x038FB1, 0x038F70, "x3-shared-00dd55"),
}


def pointer(image, addr):
    dest = int.from_bytes(asm.read(image, addr, 3), "little")
    asm.read(image, dest, 1)
    return dest


def extent(begin, end, maximum):
    if begin >> 16 != end >> 16 or not 0 < end-begin <= 3*maximum or (end-begin) % 3:
        raise ValueError(f"Invalid pointer list at {asm.label(begin)}")
    return (end-begin)//3


def parts(game, image, addr):
    """Interpret only the counted geometry. Do not read tile bitplanes or palettes."""
    count = asm.read(image, addr, 1)[0]
    if not 1 <= count <= 128:
        raise ValueError(f"Unknown piece count at {asm.label(addr)}")
    data = asm.read(image, addr, 1+4*count)
    for i in range(count):
        row = data[1+4*i:5+4*i]
        if game == "X1":
            x, y, tile, flags = row
        else:
            flags, x, y, tile = row
        yield (x ^ 128)-128, (y ^ 128)-128, tile, flags, 16 if flags & 32 else 8


def partition(image, first, lengths):
    """Distinct records should tile each bank up to an unclaimed tail."""
    if not lengths or min(lengths) != first:
        raise ValueError("First assembly not at the end of the pointer lists")
    spans = []
    gaps = []
    start = end = first
    for addr, n in sorted(lengths.items()):
        if addr != end:
            if (addr >> 16 != (start >> 16)+1 or addr & 0xFFFF != 0x8000
                    or end > ((start >> 16)+1)*0x10000):
                raise ValueError(f"Gap or overlap inside record bank at {asm.label(addr)}")
            spans.append(asm.receipt(image, start, end-start))
            tail = ((start >> 16)+1)*0x10000 - end
            if tail:
                gaps.append(dict(address=asm.label(end), fileOffset=f"{asm.offset(end):06X}", length=tail))
            start = addr
        if n < 5 or n % 4 != 1:
            raise ValueError("Invalid record length")
        end = addr + n
    spans.append(asm.receipt(image, start, end-start))
    return spans, gaps


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unexpected assembly revision")
    spec = TABLES[game]
    operand = asm.decode(image, spec.selector, 16, 16)
    if operand.raw != bytes([0xBF]) + spec.root.to_bytes(3, "little"):
        raise ValueError("Assembly root differs from native indexed operand")
    first_list = pointer(image, spec.root)
    groups = extent(spec.root, first_list, 256)
    lists = [pointer(image, spec.root+3*i) for i in range(groups)]
    first = pointer(image, first_list)
    spans = [asm.receipt(image, spec.root, first_list-spec.root),
             asm.receipt(image, first_list, first-first_list)]
    data = []
    lengths, sizes, references = {}, Counter(), Counter()
    for index, (start, end) in enumerate(zip(lists, lists[1:]+[first], strict=True)):
        addresses = []
        for i in range(extent(start, end, 128)):
            addr = pointer(image, start + 3*i)
            addresses.append(asm.label(addr))
            references[addr] += 1
            if addr not in lengths:
                pieces = list(parts(game, image, addr))
                sizes.update(part[4] for part in pieces)
                lengths[addr] = 1 + 4*len(pieces)
        data.append(dict(group=f"{index:02X}", entry=asm.label(spec.root+3*index),
                         table=asm.label(start), fileOffset=f"{asm.offset(start):06X}",
                         frames=len(addresses), distinct=len(set(addresses)), pointers=addresses))
    records, gaps = partition(image, first, lengths)
    spans.extend(records)
    return dict(game=game, romSha1=asm.REVISIONS[game], directory=asm.label(spec.root),
                load=asm.label(spec.selector), consumer=asm.label(spec.consumer), groups=groups,
                frames=sum(references.values()), distinct=len(lengths), shared=sum(n>1 for n in references.values()),
                smallParts=sizes[8], largeParts=sizes[16], largest=max(lengths.values())//4,
                pointerBytes=first-spec.root, recordBytes=sum(lengths.values()),
                skippedTails=gaps, frameLists=data, spans=spans)


def x1_writes(image, address, x, y, attr, tile):
    """Independent model for the ordinary non-full OAM path, including tentative word writes."""
    expected = []
    emitted = high = 0
    for dx, dy, base, flags, size in parts("X1", image, address):
        slot = 0x700 + emitted*4
        px = (x + (-dx-size if attr & 0x40 else dx)) & 0xFFFF
        expected.extend(((slot, px & 255), (slot+1, px >> 8)))
        if (px+16) & 0xFFFF >= 0x10F:
            continue
        py = (y+dy) & 0xFFFF
        expected.extend(((slot+1, py & 255), (slot+2, py >> 8)))
        if (py+15) & 0xFFFF >= 0xEF:
            continue
        expected.extend(((slot+2, (base+tile) & 255),
                         (slot+3, ((flags & 0xCE) | (attr & 0x3F)) ^ (attr & 0x40))))
        high = (high >> 2) | ((px & 256) >> 2) | (0x80 if size == 16 else 0)
        emitted += 1
        if not emitted % 4:
            expected.append((0x900 + emitted//4 - 1, high))
    return expected, (emitted, emitted//4, high)


def cx4_writes(address, x, y, attr, tile, count):
    """CPU-side port writes only. Include the duplicated middle byte of the output pointer."""
    start = 0x6220 + 16*count
    return [(0x6620, (count+1) & 255), (start+6, attr & 0xC0),
            (start+4, attr & 0x3F), (start+5, tile),
            (start, x & 255), (start+1, (x >> 8) & 255),
            (start+2, y & 255), (start+3, (y >> 8) & 255),
            (start+7, address & 255), (start+8, (address >> 8) & 255),
            (start+8, (address >> 8) & 255), (start+9, address >> 16)]


def probe(game, image, group, frame, address, *, attr=0x25, x=128, y=112, tile=0xE5,
          dy=-5, count=0):
    """Use the original writers. No device, DMA or monitor is active."""
    spec = TABLES[game]
    if not 0 <= group <= 255 or not 0 <= frame <= 255 or not 0 <= count < 64:
        raise ValueError("Invalid assembly selector or record count")
    if game == "X1" and count:
        raise ValueError("The X1 probe requires empty OAM")
    db = 0x86 if game == "X1" else 6
    cpu = Probe(image, db=db, x=ACTOR, ix=16, a=0xFA55)
    cpu.put(ACTOR+0x05, x, 2)
    cpu.put(ACTOR+0x08, y, 2)
    cpu.put(ACTOR+0x11, attr)
    cpu.put(ACTOR+0x16, group)
    cpu.put(ACTOR+0x17, frame)
    cpu.put(ACTOR+0x18, tile)
    cpu.put(ACTOR+0x19, dy)
    cpu.put(0x6620, count)
    if game == "X1":
        cpu.put(0x1E4D, 3, 2)
        cpu.put(0x1E50, 4, 2)
    cpu.run(spec.consumer, limit=18000)
    table = pointer(image, spec.root+group*3)
    if (cpu.m, cpu.ix, cpu.s) != (8, 16, 0x1FF) or cpu.word(0x14) != frame & 0x7F:
        raise ValueError("Corrupted widths, stack or masked frame")
    if cpu.word(0x1C) | (cpu.byte(0x1E) << 16) != table:
        raise ValueError("Different group table")
    if game == "X1":
        expected, counters = x1_writes(image, address, x-3, y-4+((dy & 255) ^ 128)-128, attr, tile)
        actual = [(a & 0xFFFF, value) for a, value in cpu.writes if 0x700 <= a & 0xFFFF < 0x920]
        if tuple(cpu.byte(0xE4+i) for i in range(3)) != counters or cpu.x != counters[0]*4:
            raise ValueError("Incorrect X1 output cursor or high bits")
        if (cpu.word(0x18) | cpu.byte(0x1A) << 16) != address+4*asm.read(image, address, 1)[0]:
            raise ValueError("X1 did not advance past the expected parts")
    else:
        expected = cx4_writes(address, x, y, attr, tile, count)
        actual = [(a & 0xFFFF, value) for a, value in cpu.writes if 0x6000 <= a & 0xFFFF < 0x8000]
        if (cpu.x, cpu.y) != (ACTOR, count*16) or (cpu.word(0x18) | cpu.byte(0x1A) << 16) != address:
            raise ValueError("Incorrect Cx4 output offset or pointer")
    if actual != expected:
        raise ValueError(f"Ordered write mismatch in {game} group {group:02X} frame {frame:02X}")
    return cpu


def verify_selectors(game, image, report):
    total = 0
    for row in report["frameLists"]:
        group = int(row["group"], 16)
        for frame, text in enumerate(row["pointers"]):
            addr = asm.address(text.replace(":", ""))
            probe(game, image, group, frame, addr)
            probe(game, image, group, frame | 128, addr, attr=0xE5, count=0 if game == "X1" else 3)
            total += 1
    if total != report["frames"]:
        raise ValueError("Incomplete selector coverage")
    print(f"{game} checked {total:,} selector pairs with both settings of frame bit seven.")


def locate(report, image, position):
    """Resolve a byte to a directory field or all selectors sharing its counted record."""
    root = asm.offset(asm.address(report["directory"].replace(":", "")))
    if root <= position < root+3*report["groups"]:
        index, byte = divmod(position-root, 3)
        row = report["frameLists"][index]
        return dict(role="group pointer", group=row["group"], byte=byte, target=row["table"])
    first = root+report["pointerBytes"]
    candidate = None
    selectors = []
    for row in report["frameLists"]:
        start = int(row["fileOffset"], 16)
        if start <= position < start+3*row["frames"]:
            index, byte = divmod(position-start, 3)
            return dict(role="frame pointer", group=row["group"], frame=f"{index:02X}",
                        byte=byte, target=row["pointers"][index])
        if position < first:
            continue
        for index, addr in enumerate(row["pointers"]):
            pos = asm.offset(asm.address(addr.replace(":", "")))
            if pos <= position < pos+1+4*image[pos]:
                candidate = pos
                selectors.append(dict(group=row["group"], frame=f"{index:02X}"))
    if candidate is None:
        return None
    offset = position-candidate
    data = dict(role="assembly", fileOffset=f"{candidate:06X}", selectors=selectors)
    if not offset:
        return dict(data, field="piece count")
    part, field = divmod(offset-1, 4)
    names = ("signed X", "signed Y", "tile", "flags")
    if report["game"] != "X1":
        names = ("flags", "signed X", "signed Y", "tile")
    return dict(data, piece=part, field=names[field])


def render(d):
    game = d["game"]
    name = game.lower()
    spec = TABLES[game]
    lines = [
        f"# {game} assembly selectors", "",
        f"USA SHA-1 `{d['romSha1']}`. The group table starts at `{d['directory']}`, "
        f"file `{asm.offset(spec.root):06X}`. The [consumer](../native-code/{name}/{spec.review}.md) "
        f"uses `{d['load']}`, file `{asm.offset(spec.selector):06X}`, to load the low word "
        "of each group pointer. "
        f"See [all frame pointers and source spans]({name}.json) and the "
        "[verification contract](README.md).", "",
        f"{d['frames']:,} selector pairs address {d['distinct']:,} records. "
        f"{d['shared']:,} records have multiple selectors. A single assembly contains up to "
        f"{d['largest']} parts. The size flag identifies {d['smallParts']:,} small and "
        f"{d['largeParts']:,} large parts when each record is counted once.", "",
        "The frame index is zero-based. Distinct counts within individual groups can overlap "
        "other groups. The verified body of each frame is one count byte plus four bytes per "
        "part. No bytes between the last record of a bank and the next high half are included.", "",
        "## Group and frame tables", "",
        "| Group | Group word and bank | Frame table | Table file offset | Frames | Distinct |",
        "| --- | --- | --- | --- | ---: | ---: |",
    ]
    for r in d["frameLists"]:
        lines.append(f"| `{r['group']}` | `{r['entry']}` | `{r['table']}` | `{r['fileOffset']}` | "
                     f"{r['frames']} | {r['distinct']} |")
    lines += ["", "## Unclassified tails between record banks", "",
              "| Start | File offset | Bytes outside this study |", "| --- | --- | ---: |"]
    for r in d["skippedTails"]:
        lines.append(f"| `{r['address']}` | `{r['fileOffset']}` | {r['length']} |")
    return "\n".join(lines) + "\n"


def documents(reports):
    files = {}
    lines = [
        "# Sprite assembly directories and CPU consumers", "",
        "A group selects a packed list of 24-bit pointers. Its first entry describes a frame, "
        "whose first byte is the number of parts. The two levels of pointer values, the "
        "counted record sizes and source hashes determine the scope of this audit. The "
        "[coverage table](../../reverse-engineering-coverage.md) counts each byte once. "
        "Only structural metadata is exported.", "",
        "| Game | Groups | Frame pointers | Distinct records | Table bytes | Record bytes | Unclaimed bank tails |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, d in reports.items():
        files[game.lower()+".json"] = json.dumps(d, indent=2) + "\n"
        files[game.lower()+".md"] = render(d)
        lines.append(f"| [{game}]({game.lower()}.md) | {d['groups']} | {d['frames']:,} | {d['distinct']:,} | "
                     f"{d['pointerBytes']:,} | {d['recordBytes']:,} | {sum(r['length'] for r in d['skippedTails'])} |")
    lines += [
        "", "## Bounds and input", "",
        "The native long indexed load gives the directory root. Its first target marks the "
        "end of the group table. The first frame target bounds the last frame table. All "
        "successive list displacements are positive multiples of three. Every group fits "
        "the seven-bit frame index. Distinct counted records are contiguous inside each "
        "bank. A record can be shared across groups and the pointers can go backwards. "
        "No group count or frame count check is visible in the native lookup. Do not infer "
        "256 groups merely because a selector occupies a byte. Continuing the root scan "
        "past its first target would interpret frame pointers as additional groups.", "",
        "The probes enter with native M8/X16, D=0, decimal clear and X pointing to a private "
        "actor. Actor `+16` selects the group. Only the low seven bits of `+17` select "
        "the frame. The group lookup reads one extra byte into `1F`. Only `1C..1E` enter "
        "the indirect reads. Those reads overlap by a byte and form a pointer in `18..1A`. "
        "All original selector pairs are checked with bit seven set and clear and with two "
        "attribute patterns.", "",
        "## Three CPU paths", "",
        "- The [X1 selector](../native-code/x1/x1-service-819588.md) runs inside the "
        "[ordinary OAM writer](../native-code/x1/x1-service-8280b4.md) at `80:D6BD`. "
        "Each part is signed X, signed Y, tile and flags. Flag 20h sets a 16-pixel size, "
        "otherwise it is eight. Actor `+11` bit six reflects X to `−dx − size`. The "
        "signed `+19` adjusts Y before camera subtraction. The writer accepts top-left "
        "X from −16 through 254 and Y from −15 through 223. It tentatively stores "
        "coordinate words before rejection. Accepted parts overwrite their high bytes, "
        "add the tile bias, combine flags and pack X bit eight and size into `E6`. Every "
        "four accepted parts commit a high-table byte. The exhaustive pass starts with "
        "empty OAM and does not model a full-list abort.", "",
        "- The [X2 packer](../native-code/x2/x2-service-00d25a.md) at `00:D42A` and "
        "[X3 packer](../native-code/x3/x3-shared-00dd55.md) at `03:8F70` use "
        "`6220 + 16 × old(6620)`. The count increments before the record writes. "
        "Actor coordinate words are absolute. Bits seven and six of `+11` go to record "
        "`+6`, the low six to `+4`, and the tile offset to `+5`. The three-byte target "
        "at `+7` is written with two overlapping words, including two writes to `+8`. "
        "The field order flags, signed X, signed Y, tile in the target itself is interpreted "
        "by `EnemyExtractor/SpriteExtractor.cs`. This CPU path sends its pointer to Cx4. "
        "It does not unpack the parts on the main CPU.", "",
        "## Comparison and remaining evidence", "",
        "For the groups within these bounds, `SpriteExtractor.Frames` agrees on list "
        "addresses, frame addresses, counts, signed offsets, sizes, tile indices and flags. "
        "The extractor uses later table addresses as bounds, including candidates beyond "
        "the actual group directory. The independent check stops at the first list and "
        "first record. Only in-range selectors were compared. A matching assembly does "
        "not establish animation timing, live selector reachability, Cx4 execution, VRAM "
        "contents or screen parity.", "",
        "`XSharp/Engine/Graphics/X1SpritePieces.cs` uses the observed X1 clipping bounds "
        "for a 256 × 224 view. Its helper also allows vertical reflection. Here the tested "
        "actor path retains only bit six for coordinate reflection. Verify the specific "
        "caller before applying the general flip flag. The helper comment refers to "
        "`80:D76A`. The two tested comparisons on this revision are `80:D7C1` "
        "and `80:D7E0`.", "",
        "## Reproduction and field lookup", "",
        "Set the original image paths as in the [routine index](../native-code/README.md). "
        "Run `python -B tools/parity/native_sprite_assemblies.py` to verify structure, "
        "`--execute-all` to execute the 24,400 CPU fixtures, or `--compare-managed` to "
        "also compile the checked-out extractor with .NET 9 and compare the ordered fields "
        "in memory. Add `--write` to regenerate. No renderer or image writer runs. "
        "`python -B tools/parity/native_lookup.py X1 --bus 8D:AA58 --evidence` locates "
        "the first signed X field and all selectors sharing that record. Part indices "
        "and pointer byte indices are zero-based.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in TABLES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        for g, report in reports.items():
            verify_selectors(g, images[g], report)
    if args.compare_managed:
        import native_sprite_comparison
        native_sprite_comparison.compare(reports, images)
    asm.verify(documents(reports), DEST, args.write)
    print("Checked the frame directories and all counted assembly records.")


if __name__ == "__main__":
    main()
