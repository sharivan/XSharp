"""Additional X1/X2/X3 +$20 stores with measured rectangle operands and signed edge controls."""
import argparse
from collections import defaultdict
from hashlib import sha1
import json
from pathlib import Path

import annotated_routines as asm
import native_contact_watch as watch
import native_x1_contact_boxes as one
import native_x23_contact_boxes as original
from native_probe import C, Probe

DEST = asm.ROOT / "docs/parity/native-contact-followup"
PLAN = Path(__file__).with_name("native_contact_followup_cases.json")
ROUTES = asm.read_note(PLAN)
READERS = {"X1": one.READER, **original.READERS}
OWNERS = {"X1": "x1-drop-motion", **original.OWNERS}
# Comparator and standing X. The operand bank is taken from the matching reader.
STANDING = {"X1": (0x849C0E, 0xA552), "X2": (0x08D865, 0xA153), "X3": (0x04CC5C, 0xB404)}
DIRECTIONS = ((-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (-1, 1), (1, -1), (1, 1))


def require(ok, why):
    if not ok:
        raise ValueError(why)


def baseline(game):
    return (one.DEST if game == "X1" else original.DEST) / (game.lower()+".json")


def slots(game):
    return (0x1628, 0x0BA8) if game == "X1" else (0x0D18, 0x09D8)


def valid_slot(game, addr):
    if game == "X1":
        # $1658 is the second $30-byte door record. $1988 is the fixed column in the course control.
        return addr in (0x0BA8, 0x1628, 0x1658, 0x1988) or addr in range(0x0E68, 0x1628, 64)
    return original.slot_address(addr)


def consumer(game, image):
    if game != "X1":
        return original.consumer(game, image)
    reader = READERS[game]
    targets = {reader.current, reader.peer, *reader.reads}
    code = watch.instructions(image, game, OWNERS[game], targets)
    for pc, expected in ((reader.current, ("LDX", "$20")), (reader.peer, ("LDY", "$0020,X"))):
        op = code[pc]
        require((op.mnemonic, op.operand) == expected and op.x == 16, "Different X1 pointer operands")
    for pc, (role, offsets) in reader.reads.items():
        op = code[pc]
        require((op.operand, op.m, op.x) == (f"${offsets[0]:04X},{role}", 8 * len(offsets), 16),
                "Different X1 rectangle operands")
    return code


def hashes(game):
    modules = {"native_probe", "native_contact_watch", "native_x1_contact_boxes", "native_x23_contact_boxes",
               *(t.split(".")[0] for t in ROUTES[game]["cases"])}
    paths = [asm.ROOT / "tools/parity" / f"{name}.py" for name in sorted(modules)]
    paths.extend((PLAN, Path(__file__), baseline(game)))
    return {p.name: asm.source_sha256(p) for p in paths}


def sources(game, image):
    require(sha1(image).hexdigest() == asm.REVISIONS[game], "Unexpected cartridge revision")
    stores = ROUTES[game]["stores"]
    cases = ROUTES[game]["cases"]
    other_cases = one.CASES if game == "X1" else original.ROUTES[game]["cases"]
    other_stores = {f"{k:06X}" for k in one.ORIGINS} if game == "X1" else original.ROUTES[game]["stores"]
    require(cases == sorted(set(cases)) and set(cases).isdisjoint(other_cases)
            and set(stores).isdisjoint(other_stores), "Repeated store or test")
    groups = defaultdict(set)
    for pos, owner in stores.items():
        site = asm.address(pos)
        groups[owner].update((site-3, site))
    code = {key: watch.instructions(image, game, key, group) for key, group in groups.items()}
    result = {}
    for pos, owner in stores.items():
        site = asm.address(pos)
        src, dst = code[owner][site-3], code[owner][site]
        require((src.mnemonic, dst.mnemonic) in (("LDA", "STA"), ("LDX", "STX"))
                and (src.m, src.x) == (dst.m, dst.x) and len(src.raw) == 3
                and src.operand.startswith("#") and dst.operand == "$20"
                and (dst.m if dst.mnemonic == "STA" else dst.x) == 16,
                f"Expected an immediate word followed by a direct-page store at {pos}")
        address = int.from_bytes(src.raw[1:], "little")
        require(0x8000 <= address <= 0xFFFC, "Unmapped or crossing descriptor")
        result[site] = src, dst, address
    return result


def observer(game, image):
    stores = sources(game, image)

    def classify(p, pointer):
        pc = p.trace[-1]
        if pc in stores and len(p.trace) >= 2:
            src, dst, at = stores[pc]
            if (p.trace[-2] == src.bus and pointer == at
                    and (p.m if dst.mnemonic == "STA" else p.ix) == 16):
                return "immediate", src.bus, dst.bus
        return "unresolved", 0, pc

    return watch.Observation(image, READERS[game], classify, ROUTES[game]["cases"])


def edges(game, image, address, box):
    """Only new rectangles. Test them as receivers, separately from the provenance trace."""
    entry, standing = STANDING[game]
    bank = READERS[game].bank
    require(asm.read(image, (bank << 16) | standing, 4) == bytes((0, 255, 6, 14)), "Unexpected standing box")
    d, peer = slots(game)
    by_flags = []
    for flags in (0, 64, 128, 192):
        p = Probe(image, db=bank, d=d, x=peer, y=0x33CC, ix=16)
        p.put(d+32, address & 65535, 2)
        p.put(peer+32, standing, 2)
        p.put(d+17, flags)
        p.put(d+4, 192)
        p.put(d+7, 64)
        p.put(peer+4, 32)
        p.put(peer+7, 224)
        p.put(d+5, 256, 2)
        p.put(d+8, 256, 2)
        x = 256 + (-box["x"] if flags & 64 else box["x"])
        y = 256 + (-box["y"] if game == "X3" and flags & 128 else box["y"])
        hits = []
        for step in (-1, 0, 1):
            mask = 0
            for j, (a, b) in enumerate(DIRECTIONS):
                p.put(peer+5, x + a*(box["halfWidth"]+6+step), 2)
                p.put(peer+8, y + b*(box["halfHeight"]+14+step) + 1, 2)
                p.run(entry)
                require((p.d, p.x, p.y, p.m, p.ix, p.s) == (d, peer, 0x33CC, 8, 16, 0x1FF),
                        "Lost comparator context")
                if p.p & C:
                    mask |= 1 << j
            hits.append(mask)
        require(hits == [255, 255, 0], f"Changed boundary at {address:06X} flags {flags:02X}")
        by_flags.append([flags, x, y, *hits])
    return by_flags


def report(game, image, witnesses):
    stores = sources(game, image)
    reader, instructions = READERS[game], consumer(game, image)
    bank = reader.bank << 16
    earlier = asm.read_note(baseline(game))
    require(earlier["game"] == game and earlier["romSha1"] == asm.REVISIONS[game], "Different baseline")
    previous = {asm.address(b["at"])+i for b in earlier["boxes"] for i in range(4)}
    cases = set(ROUTES[game]["cases"])
    seen, used, tests, excluded = set(), set(), set(), []
    boxes = {}
    for n, row in enumerate(witnesses):
        case, origin = row["test"], row["origin"]
        address = asm.address(row["at"])
        key = tuple(row[k] for k in ("test", "slot", "index", "at", "origin", "source", "store"))
        require(key not in seen and case in cases, "Repeated or unexpected witness")
        seen.add(key)
        require(valid_slot(game, int(row["slot"], 16)) and bank+0x8000 <= address <= bank+0xFFFC,
                "Unexpected slot or bank")
        if game == "X1" and row["slot"] == "1988":
            require(origin == "unresolved" and case.startswith("test_x1_launch_course."), "Invalid column control")
        first, second = reader.counts(row)
        if origin in ("unresolved", "input"):
            require(row["source"] is None and (origin != "input" or row["store"] is None),
                    "Control claims a source")
            excluded.append(n)
            continue
        require(origin == "immediate" and row["store"] and row["source"], "Unknown store origin")
        pc = asm.address(row["store"])
        require(pc in stores, "Unlisted store")
        source, target, word = stores[pc]
        require(asm.address(row["source"]) == source.bus and address == bank + word,
                "Producer does not select this rectangle")
        used.add(pc)
        tests.add(case)
        x, y, w, h = asm.read(image, address, 4)
        require(0 < w <= 249 and 0 < h <= 241, "Extent outside the standing sweep")
        box = boxes.setdefault(address, dict(at=row["at"], x=(x ^ 128)-128, y=(y ^ 128)-128,
                                              halfWidth=w, halfHeight=h, calls=0, vertical=0, witnesses=[]))
        box["calls"] += first
        box["vertical"] += second
        box["witnesses"].append(n)
    require(used == set(stores) and cases == tests, "Unobserved producer or empty test")
    spans, ordered, covered = [], [], set()
    for address, box in sorted(boxes.items()):
        role = witnesses[box["witnesses"][0]]["index"]
        span = reader.receipt(image, role, address, instructions)
        region = set(range(address, address+span["length"]))
        require(len(region) == 4 and region.isdisjoint(previous) and region.isdisjoint(covered),
                "Overlapping physical rectangle")
        box["edges"] = edges(game, image, address, box)
        spans.append(span)
        covered.update(region)
        ordered.append(box)
    return dict(game=game, romSha1=asm.REVISIONS[game], hashes=hashes(game), cases=len(cases),
                producers=len(used), rectangles=len(ordered), distinctBytes=len(covered), controls=excluded,
                ranges=spans, boxes=ordered, witnesses=witnesses)


def replay(game, image):
    return report(game, image, observer(game, image).execute())


def recorded(game, image):
    saved = asm.read_note(DEST / (game.lower()+".json"))
    require(saved["hashes"] == hashes(game), "Changed sources. Repeat the contact replay.")
    return report(game, image, saved["witnesses"])


def as_markdown(data):
    game, boxes, rows = data["game"], data["boxes"], data["witnesses"]
    slug, owner = game.lower(), OWNERS[game]
    earlier = "native-x1-contact-boxes/README.md" if game == "X1" else f"native-x23-contact-boxes/{slug}.md"
    reader = READERS[game]
    bank, (d, peer) = reader.bank, slots(game)
    entry, standing = STANDING[game]
    mirror = ("Only bit 6 changes a center. Bit 7 leaves the Y adjustment alone." if game != "X3" else
              "Bit 6 negates the X adjustment. Bit 7 independently negates the Y adjustment.")
    lines = [
        f"# {game} · Contact pointers outside the first sample",
        "",
        f"On the USA image `{data['romSha1']}`, {data['cases']} extra tests connect "
        f"{data['producers']} instructions to {len(boxes)} rectangles. The "
        f"{data['distinctBytes']} bytes in the table are disjoint from the "
        f"[previous sample](../{earlier}). "
        "The global ledger counts physical overlaps with any other study only once.",
        "",
        f"The [reader](../native-code/{slug}/{owner}.md) at `{asm.label(entry)}` "
        f"(file `{asm.offset(entry):06X}`) takes the receiver in D and the peer in X. "
        f"`{asm.label(reader.peer)} LDY $0020,X` reads the peer pointer first. "
        f"`{asm.label(reader.current)} LDX $20` then replaces X with the receiver pointer. "
        f"Both addresses have bank ${bank:02X}. Each record begins with two signed center shifts "
        "and ends with two unsigned half extents. The shifts use +$11 from the owning slot. "
        + mirror,
        "",
        "A word read of +0 obtains both offsets. The one-byte +2 and +3 reads supply "
        "the extents. The later word at +1 is conditional on the horizontal test passing. "
        "Each count below is for one pointer in one role. The same comparison can read "
        "two tracked rectangles. Both roles remain separate in the "
        f"[test and slot records]({slug}.json).",
        "",
        "| Bus | File | X, Y | Half W, H | Horizontal | Vertical | Roles | +$20 stores |",
        "| --- | --- | ---: | ---: | ---: | ---: | --- | --- |",
    ]
    for box, span in zip(boxes, data["ranges"], strict=True):
        observed = [rows[j] for j in box["witnesses"]]
        roles = ", ".join(sorted({r["index"] for r in observed}))
        stores = sorted({r["store"] for r in observed})
        links = ", ".join(f"[`{asm.label(asm.address(k))}`](../native-code/{slug}/{ROUTES[game]['stores'][k]}.md)"
                          for k in stores)
        lines.append(f"| `{span['address']}` | `{span['fileOffset']}` | {box['x']}, {box['y']} | "
                     f"{box['halfWidth']}, {box['halfHeight']} | {box['calls']:,} | "
                     f"{box['vertical']:,} | {roles} | {links} |")
    lines.extend([
        "", "## Accounting for early returns", "",
        f"Of {sum(b['calls'] for b in boxes):,} horizontal word reads, "
        f"{sum(b['vertical'] for b in boxes):,} reach the vertical word. "
        f"{sum(b['vertical'] == 0 for b in boxes)} rectangles never reach it in the observed role. "
        "This still accounts for four distinct bytes through the three unconditional operands.",
        "",
        f"{len(rows)-len(data['controls'])} of {len(rows)} rows retain a proven pointer. "
        "The other rows contribute nothing to the table.",
        "",
    ])
    for kind, reason in (("input", "No surviving store"), ("unresolved", "Producer outside this sample")):
        part = [rows[j] for j in data["controls"] if rows[j]["origin"] == kind]
        lines.append(f"- {reason} covers {len(part)} rows with "
                     f"{sum(reader.counts(r)[0] for r in part):,} horizontal reads.")
    lines += [
        "", "## Independent boundary controls", "",
        f"All {len(boxes)*96:,} probes call the reader again with D=${d:04X} and X=${peer:04X}. "
        f"The peer uses the standing rectangle `{bank:02X}:{standing:04X}` at file "
        f"`{asm.offset((bank << 16) | standing):06X}` with center shift (0, −1) and half size (6, 14). "
        "The receiver origin is (256, 256). Its two fractional bytes are $C0 and $40. "
        "The peer uses $20 and $E0. For each of the four settings of bits 6 and 7, "
        "test left, right, top, bottom and all four corners at the combined half extents, "
        "then one integer pixel inside and outside. Carry is set inside and at equality, "
        "clear outside. D, X, Y and S return intact with A8 and 16-bit indices. "
        "Each array under `edges` stores flags, adjusted center X and Y, then the three masks "
        "for inside, equality and outside in that order. The eight directions use bits 0–7 "
        "in the order above with left-top, left-bottom, right-top and right-bottom last.",
        "",
        "These probes explicitly assign the rectangle to the receiver. The original role, "
        "slot and producer come only from the first pass. A positive result does not "
        "establish a damage callback, rendering order or whole-scene agreement with XSharp.",
        "",
        "See [regeneration](README.md) for the distinction between the saved and live checks.",
        "",
    ]
    return "\n".join(lines)


def documents(data):
    stem = data["game"].lower()
    return {stem+".md": as_markdown(data), stem+".json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", choices=tuple(STANDING))
    parser.add_argument("--replay", action="store_true", help="Reproduce the store and reader observations")
    parser.add_argument("--write", action="store_true", help="Rebuild after replaying all selected tests")
    args = parser.parse_args()
    for game in [args.game] if args.game else STANDING:
        image = asm.load_game(game)
        data = replay(game, image) if args.replay or args.write else recorded(game, image)
        asm.verify(documents(data), DEST, args.write)
        print(f"{game} checked {data['producers']} stores and {data['rectangles']} contact rectangles.")


if __name__ == "__main__":
    main()
