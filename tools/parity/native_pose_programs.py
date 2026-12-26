"""Bound the sprite pose transfer tables and replay the 65C816 queue writers."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import pack

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe

DEST = asm.ROOT / "docs/parity/native-pose-programs"


@dataclass(frozen=True)
class Profile:
    worker: int
    db: int
    cursor: int
    budget: int
    stride: int
    regions: tuple
    review: str


# Exclusive limits leave the next non-directory data and all intervening gaps unclaimed.
PROFILES = {
    "X1": Profile(0x848FCA, 0x86, 0xA3, 0x1F25, 5, ((0x85A597, 0x85B382),),
                  "x1-service-848fca"),
    "X2": Profile(0x08C9B8, 0x06, 0xA4, 0x1F38, 6,
                  ((0x058581, 0x058639), (0x059609, 0x05A719)), "x2-service-08c9b8"),
    "X3": Profile(0x04BCA2, 0x06, 0xA4, 0x1F38, 6,
                  ((0x05876A, 0x0588AC), (0x05CE45, 0x05D5ED), (0x05D60C, 0x05E0E3),
                   (0x05E0E4, 0x05E6DF), (0x05E6E0, 0x05E739), (0x05F0DD, 0x05F127),
                   (0x05F128, 0x05F2E0), (0x05F2E1, 0x05F46B), (0x05F46C, 0x05F64E),
                   (0x05F64F, 0x05F72A)), "x3-service-04bca2"),
}

# One concrete store for each immediate initializer identified in reviewed listings.
# Keys are near pointers within the worker's data bank. Values are store PCs.
STORES = {
    "X1": """
    A597=80A1F2 A886=818EE0 A8E8=87ABDE A957=838DF7 A96E=88A3C2 AA2D=888F86
    AAF3=81A2F8 AB50=83A5C6 AB9A=838C6E ABE5=838F1D ACA5=8399D9 AD8A=8283F9
    AE67=8395A5 AECF=839FF8 AF87=83933A B049=83A409 B0F5=829559 B2E0=87CB01
    B307=88A7F5 B32E=8789FA""",
    "X2": """
    85B9=07E441 9609=0896B9 9BFC=018688 9C58=2AC239 9CC1=018AF3 9D7A=01905E
    9F2E=0784DA 9F83=0195D8 9FBE=01A594 9FEF=019218 A0B1=08E5C3 A139=02AE32
    A1AA=02B08F A1C8=0181AF A35E=299377 A387=29B413 A3B0=079F62 A49C=07BE7E
    A4B1=04ABC7 A4C1=058849 A4C9=299B30 A4D1=29B5D8 A4D9=03AB00 A548=08F305
    A5CB=04CA57 A664=03B718 A6D9=2AAF6B""",
    "X3": """
    CE45=03BB6E D334=048C2E DB47=049B50 DC19=0189C6 DCF0=01C145 DD2D=01C1A8
    DD84=0189B8 DE72=0191DC DFDC=01ACB2 E076=019A9B E0E4=01B44D E2DC=01A1C1
    E31D=01A43C E5A5=01AA79 E5EE=018E66 F128=03D124 F1D7=05A4C5 F228=05A3F7
    F2E1=07FE9D F34E=13E56E F3EB=13D65D F46C=05ABC4 F505=3CC549 F5B0=13EB2E
    F64F=058ED1 F6EA=038260""",
}


def initializers(game, image):
    bank = PROFILES[game].regions[0][0] & 0xFF0000
    anchors = {}
    for token in STORES[game].split():
        value, store = (int(v, 16) for v in token.split("="))
        lo, hi = value & 255, value >> 8
        if asm.read(image, store-3, 5) == bytes((0xA9, lo, hi, 0x85, 0x31)):
            first, stop, width = store-3, store+2, 16
        elif asm.read(image, store-2, 8) == bytes((0xA9, lo, 0x85, 0x31, 0xA9, hi, 0x85, 0x32)):
            first, stop, width = store-2, store+6, 8
        else:
            raise ValueError(f"Unexpected +31 initializer at {asm.label(store)}")
        cpu = Probe(image, db=PROFILES[game].db, m=width, d=0xC00)
        cpu.run(first, stop={stop}, limit=4)
        if cpu.word(0xC31) != value:
            raise ValueError("Immediate store failed")
        anchors[bank | value] = dict(store=asm.label(store), m=width, kind="immediate")
    if game == "X3":
        store = 0x04A645
        cpu = Probe(image, db=6, d=0x9D8)
        cpu.run(0x04A642, stop={0x04A64C}, limit=4)
        if cpu.word(0x9D8+0x31) != 0xD6A8:
            raise ValueError("X3 alternate player pointer")
        anchors[0x05D6A8] = dict(store=asm.label(store), m=8, kind="06:B26A")
    return anchors


def directory(image, table):
    """First local record bounds the directory. Earlier records can be shared by wrapped sums."""
    start = table + 256
    result = []
    while table+2*len(result) < start:
        delta = word(image, table+2*len(result))
        source = (table & 0xFF0000) | ((table+delta) & 0xFFFF)
        if not source & 0x8000 or source == table:
            raise ValueError("Invalid bank-local pointer")
        if source > table:
            start = min(start, source)
        result.append(source)
    if table+2*len(result) != start or start not in result:
        raise ValueError("No aligned local record at the end of the directory")
    return result, start


def descriptors(image, first, stride):
    requests = []
    if not asm.read(image, first, 1)[0]:
        return requests, first+1
    for i in range(32):
        at = first+stride*i
        data = asm.read(image, at, stride)
        units, source = data[0], int.from_bytes(data[1:4], "little")
        dest = data[4] << 8 if stride == 5 else int.from_bytes(data[4:6], "little")
        if not units:
            raise ValueError("Zero count within a transfer")
        count = units*16
        if source >> 16 == 0x7F:
            role = "staging"
        elif not source & 0x8000:
            role = "low half"
        else:
            asm.read(image, source, count)
            role = "ROM"
        requests.append(dict(address=asm.label(at), source=asm.label(source), size=count,
                             destinationWord=f"{dest & 0x7FFF:04X}", role=role))
        if dest & 0x8000:
            return requests, at+stride
    raise ValueError("Missing list end within queue capacity")


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong ROM revision")
    p = PROFILES[game]
    anchors = initializers(game, image)
    tables, lists, sources, wraps = [], {}, [], []
    for lo, hi in p.regions:
        table = lo
        while table < hi:
            selected, cursor = directory(image, table)
            for start in sorted(set(selected)):
                if start < table:
                    if asm.label(start) not in lists:
                        raise ValueError("Backward reference is not a known list start")
                    continue
                if start != cursor:
                    raise ValueError(f"Gap or overlap at {asm.label(cursor)}")
                rows, cursor = descriptors(image, start, p.stride)
                if cursor > hi:
                    raise ValueError("Unexpected table extent")
                sources.extend((snes(r["source"]), r["size"]) for r in rows if r["role"] == "ROM")
                lists[asm.label(start)] = rows
            for i, start in enumerate(selected):
                if start < table:
                    wraps.append(dict(table=asm.label(table), pose=f"{i:02X}",
                                      pointer=asm.label(table+2*i), target=asm.label(start)))
            row = dict(asm.receipt(image, table, cursor-table), fileOffset=f"{asm.offset(table):06X}",
                       targets=[asm.label(addr) for addr in selected], end=asm.label(cursor))
            if table in anchors:
                row["initializer"] = anchors.pop(table)
            tables.append(row)
            table = cursor
    if anchors:
        raise ValueError("Store outside the candidate directory set")
    headers = intervals(image, [(lo, hi-lo) for lo, hi in p.regions])
    payloads = intervals(image, sources)
    control = sum(s["length"] for s in headers)
    inputs = sum(s["length"] for s in payloads)
    slots = sum(len(t["targets"]) for t in tables)
    records = [r for rows in lists.values() for r in rows]
    empty = sum(not rows for rows in lists.values())
    if sum(t["length"] for t in tables) != control:
        raise ValueError("Control regions overlap")
    if 2*slots+p.stride*len(records)+empty != control:
        raise ValueError("Structural coverage mismatch")
    spans = [dict(r, role="opaque at base zero") for r in payloads]
    return dict(game=game, romSha1=asm.REVISIONS[game], writer=asm.label(p.worker), stride=p.stride,
                slots=slots, listCount=len(lists), emptyLists=empty, descriptors=len(records),
                controlBytes=control, opaqueBytes=inputs, staged=sum(r["role"] == "staging" for r in records),
                lowHalf=sum(r["role"] == "low half" for r in records),
                initialized=sum("initializer" in t for t in tables), wrapped=wraps,
                tables=tables, lists=lists, spans=spans)


def expected(rows, page=0, base=0, extra=0):
    for r in rows:
        src = snes(r["source"])
        dest = int(r["destinationWord"], 16)+((page << 4) | extra)
        yield (128, dest, r["size"], (src+base) & 65535, src >> 16)


def probe(image, report, table, index, *, page=0, base=0, cursor=0, budget=0, extra=0, pending=True):
    """Use a private actor record. No queue reader or DMA device executes."""
    game = report["game"]
    p = PROFILES[game]
    if extra and (game != "X3" or extra != 0x1000):
        raise ValueError("Unknown entry")
    if not 0 <= index < len(table["targets"]):
        raise ValueError("Unbounded pose")
    start = table["targets"][index]
    rows = report["lists"][start] if pending else []
    if cursor+len(rows)*8 > 256:
        raise ValueError("Queue beyond the tested page")
    cpu = Probe(image, db=p.db, d=0x0C00, a=0xAB00, s=0x2FF)
    cpu.put(cpu.d+0x10, 0xFF)
    cpu.put(cpu.d+0x17, index | (128 if pending else 0))
    cpu.put(cpu.d+0x18, page)
    cpu.put(cpu.d+0x31, snes(table["address"]), 2)
    cpu.put(0x7F81FE, base, 2)
    cpu.put(p.cursor, cursor)
    cpu.put(p.budget, budget)
    cpu.put(6, 0xF00F, 2)
    cpu.run(0x04BC95 if extra else p.worker, limit=4096)
    queue = b"".join(pack("<BHHHB", *r) for r in expected(rows, page, base, extra))
    end = (cursor+len(queue)) & 255
    charge = sum(r["size"]//32 for r in rows)
    if (cpu.byte(p.cursor), cpu.byte(p.budget), cpu.byte(cpu.d+0x17), cpu.m, cpu.ix, cpu.db) != (
            end, (budget+charge) & 255, index, 8, 8, p.db):
        raise ValueError(f"{game} {table['address']} pose {index:02X} counters or status mismatch")
    writes = [(a & 0xFFFF, v) for a, v in cpu.writes if 0x500 <= (a & 0xFFFF) < 0x600]
    if sorted(writes) != list(enumerate(queue, 0x500+cursor)):
        raise ValueError(f"{game} {table['address']} pose {index:02X} queue mismatch")
    if pending and cpu.x & 255 != (snes(start)+(len(rows)-1)*p.stride if rows else snes(start)) & 255:
        raise ValueError("List cursor mismatch")
    return cpu


def locate(report, image, pos):
    """Preserve all list users when two tables reuse records or physical inputs."""
    matches = []
    for t in report["tables"]:
        i = pos-int(t["fileOffset"], 16)
        if 0 <= i < 2*len(t["targets"]):
            return dict(role="relative pointer", table=t["address"], pose=f"{i//2:02X}",
                        byte=i % 2, target=t["targets"][i//2])
    for label, rows in report["lists"].items():
        hits = []
        if not rows and asm.offset(snes(label)) == pos:
            hits.append(dict(role="empty marker"))
        for row in rows:
            j = pos-asm.offset(snes(row["address"]))
            if 0 <= j < report["stride"]:
                hits.append(dict(role="descriptor", address=row["address"], byte=j))
            if row["role"] == "ROM":
                j = pos-asm.offset(snes(row["source"]))
                if 0 <= j < row["size"]:
                    hits.append(dict(role="opaque at base zero", address=row["address"], index=j))
        if hits:
            users = [dict(table=t["address"], pose=f"{i:02X}")
                     for t in report["tables"] for i, target in enumerate(t["targets"]) if target == label]
            matches.append(dict(start=label, matches=hits, users=users))
    if not matches:
        raise ValueError("Offset is outside the covered pose data")
    return dict(lists=matches)


def render_game(d):
    game = d["game"]
    k = game.lower()
    worker = PROFILES[game]
    lines = [
        f"# {game} pose descriptors and request lists", "",
        f"USA image `{d['romSha1']}`. The [annotated queue writer](../native-code/{k}/{worker.review}.md) "
        f"is at `{d['writer']}`, headerless file `{asm.offset(worker.worker):06X}`. "
        f"The [JSON inventory]({k}.json) includes each relative pointer target, shared list, "
        "source, byte count, base destination and verified range.", "",
        "The example store writes the first byte or the whole word of the actor’s +31 field. "
        "Each example runs from the load through both bytes of the assignment. A blank example "
        "leaves the producer open. Counts include all structurally bounded slots, including aliases "
        "and empty lists. The first byte after the last local list is exclusive.", "",
        "| Table | File | Slots | Distinct targets | Empty slots | End | Example store | M |",
        "| --- | --- | ---: | ---: | ---: | --- | --- | ---: |",
    ]
    for t in d["tables"]:
        keys = t["targets"]
        empty = sum(not d["lists"][label] for label in keys)
        init = t.get("initializer", {})
        store = "`"+init["store"]+"`" if init else ""
        lines.append(f"| `{t['address']}` | `{t['fileOffset']}` | {len(keys)} | {len(set(keys))} | "
                     f"{empty} | `{t['end']}` | {store} | {init.get('m', '')} |")
    lines.extend(["", "## Backward references", "",
                  "Each of these offsets wraps the 16-bit sum to an earlier list in the same bank. "
                  "The target must already be a checked list start.", "",
                  "| Table | Pose | Word at | Effective address |",
                  "| --- | --- | --- | --- |"])
    for row in d["wrapped"]:
        lines.append("| "+" | ".join("`"+v+"`" for v in row.values())+" |")
    lines += ["", "## Source interpretation", "",
              f"At zero displacement, {d['staged']} descriptors read bank 7F and {d['lowHalf']} "
              "select other low-half addresses. Both classes stay outside the ROM payload count. "
              "The remaining upper-half addresses form the opaque input intervals listed in the JSON. "
              "Before drawing a scene-level conclusion, trace the active resource and its base, "
              "the actor’s page, the queue reader and any competing transfers.", ""]
    if game == "X2":
        lines.extend(["See [the player cache gate](../native-code/x2/x2-shared-08949c.md) for "
                      "the callback replay and the latch on unchanged poses.", ""])
    return "\n".join(lines)


def documents(reports):
    lines = [
        "# Pose transfer programs", "",
        "A pending image at actor +17 selects a list through the word at +31. This audit expands "
        "the [listed writers](../native-code/README.md) across bounded tables. It stops at the queue. "
        "The [sprite assembly inventory](../native-sprite-assemblies/README.md) concerns piece positions "
        "and assembly IDs. These tables describe the separate transfer requests.", "",
        "| Game | Tables | With store example | Pose slots | Lists | Empty lists | Descriptors | "
        "Control bytes | Opaque ROM bytes at base zero |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    files = {}
    for g, r in reports.items():
        k = g.lower()
        lines.append(f"| [{g}]({k}.md) | {len(r['tables'])} | {r['initialized']} | {r['slots']:,} | "
                     f"{r['listCount']} | {r['emptyLists']} | {r['descriptors']} | "
                     f"{r['controlBytes']:,} | {r['opaqueBytes']:,} |")
        files[k+".md"] = render_game(r)
        files[k+".json"] = json.dumps(r, indent=2)+"\n"
    lines += [
        "", "## Bounds and evidence", "",
        "The first local list bounds a contiguous run of little-endian relative words, at most "
        "128 entries. Wrapped sums can point into a previous table’s lists. Every local record must "
        "fit between adjacent list starts. A zero count on entry consumes one byte. A nonempty list "
        "ends on bit 7 of its last byte. Gaps between reviewed regions remain open. The X3 patch "
        "directory at 05:E739, for example, belongs to a different consumer.", "",
        "A store example proves a value assigned to +31 under the stated entry widths. It does not "
        "prove every slot is used. Tables without one are candidates supported by their contiguous "
        "layout, relative addresses, complete lists and successful controlled execution. Record an "
        "initializer and pose-producing animation before promoting a candidate to a live association.", "",
        "A compatible list can have multiple consumers. The all-slot sweep runs the queue writer "
        "under controlled inputs. The [seven X2 Cx4 tables](../native-code/x2/x2-shared-08ca5c.md) "
        "at A4B1h, A4C1h, A4C9h, A4D1h, A4D9h, A548h and A6D9h also have direct chip writes. "
        "See the [Crystal Snail shell](../native-code/x2/x2-service-07bdc6.md) for A49Ch and "
        "the [X3 stage preview](../native-code/x3/x3-shared-03822d.md) for F6EAh. "
        "Use those consumers to reproduce the specific actor or screen.", "",
        "The [coverage ledger](../../reverse-engineering-coverage.md) counts the physical union of "
        "control structures and source intervals. For data, the model fixes the base word at "
        "7F:81FE to zero. Only mapped, bank-local ROM inputs of complete requests contribute. "
        "The probes check the addresses and lengths. They never execute DMA or render tiles.", "",
        "## Queue behavior", "",
        "The input is native mode, M8 and X8, decimal clear, an actor direct page and a data bank "
        "of 86h on X1 or 06h otherwise. A clear pending bit skips processing. A set bit is cleared "
        "even for an empty list. The resource byte at +10 selects a word at 7F:8000 plus twice the "
        "ID. The low seven bits at +17 select a relative word in bank 85h or 05h. The selected "
        "source word wraps independently of its bank after adding the resource base.", "",
        "Each job at 0500 plus the queue cursor stores 80h, a VRAM word, byte length, source word and "
        "source bank. Multiply the count by 16 for length. Its integer half adds to the budget "
        "byte at 1F25h or 1F38h. Each job advances the cursor by eight, published only after the last "
        "record at 00A3h or 00A4h. The last PLP restores entry flags. The serviced path installs "
        "a fixed return DB via PLB. No capacity check is inferred from the harness limit.", "",
        "X1 uses five bytes per descriptor, with seven destination bits shifted left eight. "
        "X2 and X3 use six with a 15-bit destination word. All add 16 times actor +18 to the "
        "destination. The alternate X3 entry 04:BC95 also sets bit 12 of that adjustment.", "",
        "## Managed comparisons", "",
        "The X2 `X2SpriteGraphicsControl.Step` reader matches all bounded requests at the two "
        "tested settings. The embedded `X2PlayerGraphicsData.Bank05` also matches all 112 player "
        "poses at 05:9609. The existing Gap Jumps capture covers 4,185 callback pairs. The CPU "
        "replay checks the carried cache, pose flag and all 2,097 ordered requests totaling "
        "883,648 bytes. Video frame 2,185 has no callback row. No timing or visual match is claimed.", "",
        "With the real X1 and X3 `EnemyExtractor` list-address expressions and a single injected "
        "relative word, X1 pose 06 at 85:A929 attempts 86:A7B4 while the CPU uses 85:A7B4. "
        "The X3 reader rejects eight wrapped poses across 05:D334 and 05:DB47. The probe isolates "
        "the pointer calculation with empty dependencies. Actual exporter use of these particular "
        "tables remains open. For X2 the 16-bit wrap in the request model agrees with the CPU.", "",
        "## Reproduction", "",
        "Run `python -B tools/parity/native_pose_programs.py`. Add `--execute-all` to run every "
        "pose with zero adjustment and again with page FFh, source base FE34h, queue cursor 58h "
        "and budget FEh. The second X3 run also uses 04:BC95. Add `--compare-managed` to include "
        "both runs and the local .NET 9 readers. Use `--write` to regenerate. The callback replay "
        "is in `tools/parity/test_native_pose_cpu.py`. The address lookup accepts "
        "`python -B tools/parity/native_lookup.py X3 --bus 05:D382 --evidence`.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true", help="Replay the bounded pose slots")
    parser.add_argument("--compare-managed", action="store_true", help="Also check the managed readers")
    parser.add_argument("--write", action="store_true", help="Regenerate reports")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        for g, d in reports.items():
            for t in d["tables"]:
                for i in range(len(t["targets"])):
                    probe(images[g], d, t, i)
                    probe(images[g], d, t, i, page=255, base=0xFE34, cursor=0x58,
                          budget=0xFE, extra=0x1000 if g == "X3" else 0)
    if args.compare_managed:
        from native_pose_comparison import compare
        compare(images, reports)
    asm.verify(documents(reports), DEST, args.write)
    print("Checked the pose transfer tables in three USA revisions.")


if __name__ == "__main__":
    main()
