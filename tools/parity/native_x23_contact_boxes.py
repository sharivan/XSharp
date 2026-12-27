"""Reconcile X2 and X3 rectangle loads with previously executed direct-page stores."""
import argparse
from collections import defaultdict
from hashlib import sha1
import json
from pathlib import Path

import annotated_routines as asm
import native_contact_watch as watch


DEST = asm.ROOT / "docs/parity/native-x23-contact-boxes"
PLAN = Path(__file__).with_name("native_x23_contact_cases.json")
ROUTES = asm.read_note(PLAN)
OWNERS = {"X2": "x2-service-08d865", "X3": "x3-buster-hit"}
READERS = {
    "X2": watch.Reader("X2", 6, 0x08D89E, 0x08D89B, {
        0x08D8A5: ("X", (2,)), 0x08D8A9: ("Y", (2,)),
        0x08D8B0: ("X", (3,)), 0x08D8B4: ("Y", (3,)),
        0x08D8D7: ("X", (0, 1)), 0x08D8BD: ("Y", (0, 1)),
        0x08D925: ("X", (1, 2)), 0x08D913: ("Y", (1, 2)),
    }),
    "X3": watch.Reader("X3", 6, 0x04CC95, 0x04CC92, {
        0x04CC9C: ("X", (2,)), 0x04CCA0: ("Y", (2,)),
        0x04CCA7: ("X", (3,)), 0x04CCAB: ("Y", (3,)),
        0x04CCCE: ("X", (0, 1)), 0x04CCB4: ("Y", (0, 1)),
        0x04CD24: ("X", (1, 2)), 0x04CD0A: ("Y", (1, 2)),
    }),
}


def hashes(game):
    base = asm.ROOT / "tools/parity"
    names = {"native_probe", *(name.split(".")[0] for name in ROUTES[game]["cases"])}
    paths = [base / (name + ".py") for name in sorted(names)]
    paths.extend((PLAN, Path(__file__), Path(watch.__file__)))
    return {p.name: asm.source_sha256(p) for p in paths}


def sources(game, image):
    """Check both instructions at every proposed producer against its canonical note."""
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Wrong revision for contact measurements")
    stores = {}
    groups = defaultdict(set)
    for pos, name in ROUTES[game]["stores"].items():
        store = asm.address(pos)
        groups[name].update((store - 3, store))
    code = {key: watch.instructions(image, game, key, group) for key, group in groups.items()}
    for pos, name in ROUTES[game]["stores"].items():
        store = asm.address(pos)
        src, dst = code[name][store-3], code[name][store]
        if ((src.mnemonic, dst.mnemonic) not in (("LDA", "STA"), ("LDX", "STX"))
                or len(src.raw) != 3 or not src.operand.startswith("#") or dst.operand != "$20"
                or (dst.m if dst.mnemonic == "STA" else dst.x) != 16):
            raise ValueError(f"Expected a word-sized immediate pointer store at {pos}")
        pointer = int.from_bytes(src.raw[1:], "little")
        if not 0x8000 <= pointer <= 0xFFFC:
            raise ValueError("Descriptor crosses the bank or lies outside the mapped cartridge")
        stores[store] = (src.bus, pointer, name, dst.mnemonic)
    return stores


def observer(game, image):
    stores = sources(game, image)

    def classify(p, target):
        if len(p.trace) < 2:
            return "unresolved", 0, 0
        src, dst = p.trace[-2:]
        if dst in stores:
            load, pointer, _, op = stores[dst]
            if src == load and target == pointer and (p.m if op == "STA" else p.ix) == 16:
                return "immediate", src, dst
        return "unresolved", 0, dst

    return watch.Observation(image, READERS[game], classify, ROUTES[game]["cases"])


def consumer(game, image):
    reader = READERS[game]
    targets = {reader.current, reader.peer, *reader.reads}
    code = watch.instructions(image, game, OWNERS[game], targets)
    for pc, expected in ((reader.current, ("LDX", "$20")), (reader.peer, ("LDY", "$0020,X"))):
        op = code[pc]
        if (op.mnemonic, op.operand) != expected or op.x != 16:
            raise ValueError("Rectangle reader no longer loads the slot pointers")
    for pc, (role, offsets) in reader.reads.items():
        op = code[pc]
        if (op.operand, op.m, op.x) != (f"${offsets[0]:04X},{role}", 8 * len(offsets), 16):
            raise ValueError(f"Unexpected reader at {pc:06X}")
    return code


def slot_address(value):
    """The named tests use the player, a player projectile and two object strides."""
    return (value in (0x09D8, 0x0CC8) or value in range(0xD18, 0x1518, 0x40)
            or value in range(0x1518, 0x1818, 0x30))


def report(game, image, evidence):
    stores = sources(game, image)
    reader, instructions = READERS[game], consumer(game, image)
    expected = ROUTES[game]["cases"]
    if len(set(expected)) != len(expected) or {r["test"] for r in evidence} != set(expected):
        raise ValueError("Missing, duplicate or extraneous contact test")
    seen, used, controls = set(), set(), []
    boxes = {}
    for i, row in enumerate(evidence):
        slot, at = int(row["slot"], 16), asm.address(row["at"])
        if not slot_address(slot) or not 0x068000 <= at <= 0x06FFFC:
            raise ValueError("Invalid contact slot or descriptor bank")
        x, y = reader.counts(row)
        key = tuple(row[t] for t in ("test", "index", "slot", "at", "origin", "source", "store"))
        if key in seen:
            raise ValueError("Duplicate witness")
        seen.add(key)
        if row["origin"] in ("input", "unresolved"):
            if row["source"] is not None or row["origin"] == "input" and row["store"] is not None:
                raise ValueError("Unexpected producer for control")
            controls.append(i)
            continue
        if row["origin"] != "immediate" or row["store"] is None or row["source"] is None:
            raise ValueError("Unknown or incomplete producer")
        store = asm.address(row["store"])
        if store not in stores:
            raise ValueError("Store outside the reviewed set")
        source, pointer, owner, _ = stores[store]
        if asm.address(row["source"]) != source or at != 0x060000 + pointer:
            raise ValueError("Store does not supply this descriptor")
        used.add(store)
        dx, dy, w, h = asm.read(image, at, 4)
        box = boxes.setdefault(at, dict(at=row["at"], x=(dx ^ 128)-128, y=(dy ^ 128)-128,
                                        halfWidth=w, halfHeight=h, calls=0, vertical=0,
                                        owners=[], witnesses=[]))
        box["calls"] += x
        box["vertical"] += y
        if owner not in box["owners"]:
            box["owners"].append(owner)
            box["owners"].sort()
        box["witnesses"].append(i)
    if used != stores.keys():
        raise ValueError("Missing contact producer")
    spans, offsets = [], set()
    ordered = []
    for at, row in sorted(boxes.items()):
        role = evidence[row["witnesses"][0]]["index"]
        span = reader.receipt(image, role, at, instructions)
        start = asm.offset(at)
        region = set(range(start, start + span["length"]))
        if not region.isdisjoint(offsets):
            raise ValueError("Overlapping descriptors need a shared layout")
        offsets.update(region)
        spans.append(span)
        ordered.append(row)
    return dict(game=game, romSha1=asm.REVISIONS[game], tests=len(expected), hashes=hashes(game),
                distinctBytes=len(offsets), descriptorCount=len(ordered), producerCount=len(used),
                controls=controls, ranges=spans, boxes=ordered, witnesses=evidence)


def replay(game, image):
    return report(game, image, observer(game, image).execute())


def recorded(game, image):
    previous = asm.read_note(DEST / (game.lower() + ".json"))
    if previous["hashes"] != hashes(game):
        raise ValueError("Changed contact sources. Repeat the contact replay.")
    return report(game, image, previous["witnesses"])


def as_markdown(data):
    game = data["game"]
    reader = READERS[game]
    rows = data["witnesses"]
    boxes = data["boxes"]
    current = asm.label(reader.current)
    peer = asm.label(reader.peer)
    owner = OWNERS[game]
    test_data = game.lower() + ".json"
    prefix = f"../native-code/{game.lower()}/"
    lines = [
        f"# {game} rectangle pointers and the original contact reader",
        "",
        f"The [original reader]({prefix}{owner}.md) loads the peer word at `{peer}` with "
        f"`LDY $0020,X` and the current word at `{current}` with `LDX $20`. The two earlier "
        "zero tests can return before either load. A successful pointer lookup leaves the "
        "current descriptor indexed by X and the peer indexed by Y, with D reset to zero. "
        "Both descriptors use DBR $06 and 16-bit indices.",
        "",
        f"On the USA revision with SHA-1 `{data['romSha1']}`, {data['tests']} bounded tests "
        f"connect {data['producerCount']} producer stores to {len(boxes)} physical descriptors. "
        f"Together the descriptors occupy {data['distinctBytes']} distinct bytes. The global "
        "ledger also deduplicates any earlier coverage of these ranges.",
        "",
        "## Record layout and flags",
        "",
        "The signed byte at +0 shifts the horizontal center. Bit 6 of the corresponding "
        "record's +$11 byte reverses its sign. Byte +1 supplies the signed vertical shift. "
        + ("X3 also uses bit 7 of each +$11 byte to negate its vertical shift."
           if game == "X3" else "X2 applies the vertical shift directly."),
        "The two unsigned bytes at +2 and +3 are the half-width and half-height. Each sum "
        "uses byte arithmetic before the word comparison. The +0 word load also fetches "
        "byte +1. The horizontal comparison must accept before the +1 word is loaded. "
        "Equality on each axis is accepted. A horizontal miss clears carry without testing Y. "
        "A successful contact returns carry set and a signed depth of one at an exact edge.",
        "",
        "| Direction of read | Instruction | M/X | Bytes within the descriptor |",
        "| --- | --- | --- | --- |",
    ]
    for pc, (role, offsets) in sorted(reader.reads.items()):
        indexes = ", ".join(f"+{n}" for n in offsets)
        lines.append(f"| {role} | `{asm.label(pc)}` | {8*len(offsets)}/16 | {indexes} |")
    lines.extend([
        "", "## Stores followed to actual operands", "",
        f"The [measurement file]({test_data}) records both instruction counts and the test, "
        "slot, load and store behind each row. The two count columns below count reads of "
        "this descriptor in one role. Two measured roles in one collision can contribute "
        "two counts. No count represents elapsed frames or confirmed hits.",
        "",
        "| Address | File | Center shift | Half extents | X reads | Y reads | Stores at +$20 |",
        "| --- | --- | ---: | ---: | ---: | ---: | --- |",
    ])
    for box, span in zip(boxes, data["ranges"], strict=True):
        stores = sorted({rows[index]["store"] for index in box["witnesses"]})
        links = ", ".join(f"[`{asm.label(int(pos, 16))}`]({prefix}{ROUTES[game]['stores'][pos]}.md)"
                          for pos in stores)
        lines.append(f"| `{span['address']}` | `{span['fileOffset']}` | {box['x']}, {box['y']} "
                     f"| {box['halfWidth']}, {box['halfHeight']} | {box['calls']} "
                     f"| {box['vertical']} | {links} |")
    lines.extend([
        "", "## Controls and limits", "",
        f"{sum(b['calls'] for b in boxes):,} horizontal reads include "
        f"{sum(b['vertical'] for b in boxes):,} that reached the vertical word. "
        f"{sum(not b['vertical'] for b in boxes)} descriptors have no observed vertical comparison. "
        "The three unconditional operands still account for the four bytes in each descriptor.",
        "",
    ])
    for kind, detail in (("input", "No tracked matching write survives."),
                         ("unresolved", "The immediate word producer could not be proven.")):
        subset = [rows[i] for i in data["controls"] if rows[i]["origin"] == kind]
        lines.append(f"- `{kind}` covers {len(subset)} rows and "
                     f"{sum(reader.counts(row)[0] for row in subset):,} horizontal reads. {detail}")
    lines.extend([
        "",
        "A qualifying store is adjacent to a 16-bit immediate load in a reviewed instruction "
        "stream. The same probe must retain both bytes through the corresponding reader. "
        "Writing either byte, including the same value through a mirror, invalidates the "
        "association. No range comes from a control row alone.",
        "",
        "The controller tests can use supplied positions, pointer inputs on the other side, "
        "and isolated services. Direct edge sweeps are separate controls. These readings do "
        "not establish live placement, animation duration, damage, or engine parity.",
        "",
    ])
    return "\n".join(lines)


def documents(data):
    stem = data["game"].lower()
    return {stem + ".md": as_markdown(data),
            stem + ".json": json.dumps(data, ensure_ascii=False, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", choices=tuple(READERS))
    parser.add_argument("--write", action="store_true", help="Rerun the named tests and replace the readings")
    parser.add_argument("--replay", action="store_true", help="Rerun the named tests and compare with the saved readings")
    args = parser.parse_args()
    for game in [args.game] if args.game else READERS:
        image = asm.load_game(game)
        data = replay(game, image) if args.replay or args.write else recorded(game, image)
        asm.verify(documents(data), DEST, args.write)
        print(f"{game} verified {data['producerCount']} stores and {data['descriptorCount']} descriptors.")


if __name__ == "__main__":
    main()
