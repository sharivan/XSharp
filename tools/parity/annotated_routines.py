"""Decode reviewed 65C816 blocks and verify structure references and pointer values.

The entry widths, block boundaries, program/data banks and annotations come from
review. Do not infer code by walking through a table or following unbounded jumps.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import re
from typing import NamedTuple

from audit_research_symbols import REVISIONS, ROOT

SOURCE = Path(__file__).resolve().with_name("native_notes")
DEST = ROOT / "docs/parity/native-code"
TERMINATORS = {"RTS", "RTL", "RTI", "BRK", "COP", "JMP", "JML", "BRA", "BRL", "STP", "XCE", "PLP"}


def opcode_table():
    source = (ROOT / "EnemyExtractor/Cpu65816.cs").read_text(encoding="utf-8-sig")
    rows = source.split("string[] Rows =", 1)[-1].split("];", 1)[0]
    table = re.findall(r"\b([A-Z]{3}):([a-zA-Z]+)\b", rows)
    if len(table) != 256:
        raise ValueError("Expected all opcodes in EnemyExtractor/Cpu65816.cs")
    return table


# $00:801A copies words to $7E:2000. The preceding JSL at $00:8016
# copies a distinct block in descending bytes, with no intervening gap
# included in either mapping. The final twelve bytes at $06:8075
# form three long jumps in the bank-zero mirror. These are the reset
# templates only, before any IRQ redirection. Source ends are exclusive.
COPY_END = {"X2": 0x0885DE, "X3": 0x088624}
COPIES = {
    "X2": ((0x088000, COPY_END["X2"], 0x7E2000), (0x00CCF2, 0x00CE41, 0x7E2680),
           (0x068075, 0x068081, 0x001FEF)),
    "X3": ((0x088000, COPY_END["X3"], 0x7E2000), (0x00D770, 0x00D8BF, 0x7E26A0),
           (0x068075, 0x068081, 0x001FF3)),
}


def runtime(game, bus):
    for start, end, target in COPIES.get(game, ()):
        if start <= bus < end:
            return target + bus - start
    return bus


def storage(game, pc):
    for start, end, target in COPIES.get(game, ()):
        if 0 <= pc - target < end - start:
            return start + pc - target
    return pc


OPCODES = opcode_table()
OPERANDS = {
    "i": "", "a": "A", "m": "#{}", "x": "#{}", "b": "#{}",
    "ix": "({},X)", "iy": "({}),Y", "di": "({})", "I": "({})",
    "il": "[{}]", "K": "[{}]", "ily": "[{}],Y", "s": "{},S", "sy": "({},S),Y",
    "J": "({},X)", "dx": "{},X", "wx": "{},X", "lx": "{},X", "dy": "{},Y", "wy": "{},Y",
}


def load_game(game):
    key = "XSHARP_TEST_ROM_" + game
    if not os.environ.get(key):
        raise ValueError(f"Set {key} to the headerless USA image")
    image = Path(os.environ[key]).read_bytes()
    if hashlib.sha1(image).hexdigest() != REVISIONS[game]:
        raise ValueError(f"Unexpected {game} revision. Expected SHA-1 {REVISIONS[game]}")
    return image


def address(value):
    if not isinstance(value, str) or not re.fullmatch(r"[0-9A-Fa-f]{6}", value):
        raise ValueError(f"Expected a six-digit bus address, got {value!r}")
    return int(value, 16)


def label(bus):
    return f"{bus >> 16:02X}:{bus & 0xffff:04X}"


def offset(bus):
    if not 0 <= bus <= 0xFFFFFF or bus >> 16 in (0x7E, 0x7F) or not bus & 0x8000:
        raise ValueError(f"Not a mapped LoROM address {bus:06X}")
    return (bus >> 16 & 0x7F) * 0x8000 + (bus & 0x7FFF)


def read(image, bus, size):
    start = offset(bus)
    if size < 1 or (bus & 0xFFFF) + size > 0x10000 or start + size > len(image):
        raise ValueError(f"Out of range or crossing a bank at {label(bus)} + {size}")
    return image[start:start + size]


class Instruction(NamedTuple):
    bus: int
    raw: bytes
    mnemonic: str
    operand: str
    m: int
    x: int
    comment: str


def decode(image, bus, m, x, comment="", *, reader=read):
    """Use the LoROM reader by default. Probes may supply an initialized WRAM reader."""
    if m not in (8, 16) or x not in (8, 16):
        raise ValueError("M and X must each specify 8 or 16 bits")
    op, mode = OPCODES[reader(image, bus, 1)[0]]
    if mode in ("m", "x"):
        length = 1 + (m if mode == "m" else x) // 8
    elif mode in ("i", "a"):
        length = 1
    elif mode in ("w", "wx", "wy", "I", "J", "K", "R", "v"):
        length = 3
    elif mode in ("l", "lx"):
        length = 4
    else:
        length = 2
    raw = reader(image, bus, length)
    number = int.from_bytes(raw[1:], "little")
    if mode in ("r", "R"):
        delta = int.from_bytes(raw[1:], "little", signed=True)
        dest = (bus & 0xFF0000) | ((bus + length + delta) & 0xFFFF)
        operand = "$" + label(dest)
    elif mode == "v":
        # MVN and MVP store the destination bank before the source bank.
        operand = "$%02X,$%02X" % (raw[2], raw[1])
    else:
        text = "$" + format(number, f"0{(length - 1) * 2}X")
        operand = OPERANDS.get(mode, "{}").format(text)
    return Instruction(bus, raw, op, operand, m, x, comment)


def walk(image, bus, count, m, x, notes):
    if type(count) is not int or not 1 <= count <= 160:
        raise ValueError("Expected 1 to 160 instructions per reviewed block")
    parsed = {address(k): text(v) for k, v in notes.items()}
    if len(parsed) != len(notes):
        raise ValueError("Duplicate comment address")
    notes = parsed
    for pos in range(count):
        item = decode(image, bus, m, x, notes.pop(bus, ""))
        yield item
        if item.mnemonic in TERMINATORS and pos + 1 < count:
            raise ValueError(f"Split block after {label(bus)} {item.mnemonic}")
        if item.mnemonic in ("REP", "SEP"):
            width = 8 if item.mnemonic == "SEP" else 16
            if item.raw[1] & 0x20:
                m = width
            if item.raw[1] & 0x10:
                x = width
        bus += len(item.raw)
        if not bus & 0xffff and pos + 1 < count:
            raise ValueError("Block crosses a program bank")
    if notes:
        raise ValueError("Comment outside instruction starts " + ", ".join(map(label, notes)))


def text(value):
    if not isinstance(value, str) or not value.strip() or "\n" in value or "\r" in value:
        raise ValueError(f"Expected one line of text, got {value!r}")
    return value.strip()


def cell(value):
    return text(value).replace("|", r"\|")


def nonempty(rows):
    if not isinstance(rows, list) or not rows:
        raise ValueError("Expected a nonempty list")
    return rows


def receipt(image, bus, size):
    raw = read(image, bus, size)
    return {"address": label(bus), "length": size, "sha256": hashlib.sha256(raw).hexdigest()}


def pointer(image, row):
    source = address(row["at"])
    width = row["width"]
    if type(width) is not int or width not in (2, 3):
        raise ValueError("Pointer width must be two or three bytes")
    raw = read(image, source, width)
    target = int.from_bytes(raw, "little")
    if width == 2:
        bank = row["bank"]
        if not isinstance(bank, str) or not re.fullmatch(r"[0-9a-fA-F]{2}", bank):
            raise ValueError("A short pointer requires an explicit bank")
        target |= int(bank, 16) << 16
    if target != address(row["target"]):
        raise ValueError(f"Pointer at {label(source)} resolves to {label(target)}")
    return source, raw, target


def indexed_width(op, start, count, step, first=0):
    mode = OPCODES[op.raw[0]][1]
    if mode not in ("wx", "wy", "lx") or op.mnemonic not in (
            "LDA", "LDX", "LDY", "ADC", "SBC", "AND", "EOR", "ORA", "BIT", "CMP"):
        raise ValueError(f"Unsupported table reader at {label(op.bus)}")
    mask = 0xFFFFFF if mode == "lx" else 0xFFFF
    if (type(first) is not int or first < 0 or int.from_bytes(op.raw[1:], "little") != start & mask
            or first + (count - 1) * step >= (1 << op.x)):
        raise ValueError(f"Wrong table operand or index range at {label(op.bus)}")
    return (op.x if op.mnemonic in ("LDX", "LDY") else op.m) // 8


def fixed_width(op, row, start):
    """Validate one non-indexed absolute read at an explicitly reviewed DBR."""
    dbr = row.get("dbr")
    if (not isinstance(dbr, str) or not re.fullmatch(r"[0-9a-fA-F]{2}", dbr)
            or int(dbr, 16) != start >> 16):
        raise ValueError(f"Missing or conflicting data bank at {label(op.bus)}")
    mnemonic, mode = OPCODES[op.raw[0]]
    if (mode != "w" or len(op.raw) != 3 or mnemonic != op.mnemonic
            or mnemonic not in ("LDA", "LDX", "LDY", "ADC", "SBC", "AND", "EOR", "ORA", "BIT",
                                "CMP", "CPX", "CPY")
            or int.from_bytes(op.raw[1:], "little") != start & 0xFFFF):
        raise ValueError(f"Wrong absolute reader or operand at {label(op.bus)}")
    bits = op.x if mnemonic in ("LDX", "LDY", "CPX", "CPY") else op.m
    if (type(bits) is not int or bits not in (8, 16)
            or row["count"] != 1 or row["stride"] != bits // 8
            or set(row) - {"at", "use", "dbr", "count", "stride", "meaning"}):
        raise ValueError(f"Expected a single fixed read of the decoded width at {label(op.bus)}")
    return bits // 8


def data_read(image, row, instructions):
    """Verify a contiguous table footprint, including any overlapping word loads.

    A fixed read requires the data bank at the instruction.
    For indexed loads the caller supplies the bank of a short operand and a
    reviewed index range. For a block move require an immediately preceding
    LDX/LDY/LDA setup with word immediates. Neither form guesses a table end.
    """
    start, use = address(row["at"]), address(row["use"])
    count, step = row["count"], row["stride"]
    if any(type(v) is not int or v < 1 for v in (count, step)) or use not in instructions:
        raise ValueError("Expected a data read with a reviewed use, positive count and byte stride")
    op = instructions[use]
    if "dbr" in row or OPCODES[op.raw[0]][1] == "w":
        width = fixed_width(op, row, start)
    elif op.mnemonic == "MVN":
        if "firstIndex" in row:
            raise ValueError("A block move takes its starting index from the verified setup")
        init = [instructions.get(use - k) for k in (9, 6, 3)]
        if (any(i is None or len(i.raw) != 3 or i.m != 16 or i.x != 16 for i in init)
                or {i.mnemonic: OPCODES[i.raw[0]][1] for i in init} != {"LDX": "x", "LDY": "x", "LDA": "m"}
                or op.m != 16 or op.x != 16):
            raise ValueError(f"Missing word move setup at {label(use)}")
        values = {i.mnemonic: int.from_bytes(i.raw[1:], "little") for i in init}
        source, dest, last = values["LDX"], values["LDY"], values["LDA"]
        if (start != (op.raw[2] << 16 | source) or count != last + 1
                or dest + count > 0x10000):
            raise ValueError(f"Wrong move source, count or destination at {label(use)}")
        width = 1
    else:
        first = row.get("firstIndex", 0)
        width = indexed_width(op, start, count, step, first)
        start += first
    if step > width:
        raise ValueError("A data read cannot claim gaps between elements")
    size = (count - 1) * step + width
    span = receipt(image, start, size)
    return start, use, width, span


def advancing_record(image, instructions, start, count, step, first, uses, end):
    """Check one straight-line record where each LDA uses the same operand and a moving Y."""
    pc = uses[0]
    if pc > end or pc >> 16 != end >> 16 or pc not in instructions:
        raise ValueError("Expected one bank-local record starting at the first read")
    m, x = instructions[pc].m, instructions[pc].x
    if (m not in (8, 16) or x not in (8, 16) or type(first) is not int or first < 0
            or first + count * step >= (1 << x)
            or (start & 0xFFFF) + first + count * step > 0x10000):
        raise ValueError("Record would wrap the cursor or cross the source bank")
    readers = []
    consumed = advance = 0
    while pc <= end:
        op = instructions.get(pc)
        if op is None or (op.m, op.x) != (m, x) or decode(image, pc, m, x)[:6] != op[:6]:
            raise ValueError(f"Missing or inconsistent cursor instruction at {label(pc)}")
        if pc in uses:
            if (op.mnemonic != "LDA" or OPCODES[op.raw[0]][1] != "wy"
                    or uses[len(readers)] != pc or advance != consumed):
                raise ValueError(f"Expected the next adjacent Y read at {label(pc)}")
            width = indexed_width(op, start, count, step, first + advance)
            readers.append((pc, width))
            consumed += width
        elif op.mnemonic == "INY":
            advance += 1
            if advance > consumed:
                raise ValueError(f"Unverified byte before {label(pc)}")
        elif op.mnemonic in ("REP", "SEP"):
            if op.raw[1] & ~0x21:
                raise ValueError(f"Unexpected status mask at {label(pc)}")
            if op.raw[1] & 0x20:
                m = 16 if op.mnemonic == "REP" else 8
        elif op.mnemonic not in ("STA", "ADC", "ORA", "CLC"):
            raise ValueError(f"Unsupported instruction in advancing record at {label(pc)}")
        if pc == end and op.mnemonic == "INY":
            break
        pc += len(op.raw)
    if pc != end or consumed != step or advance != step or len(readers) != len(uses):
        raise ValueError("Expected one complete stride including the final INY")
    return start + first, readers, receipt(image, start + first, count * step)


def table_footprint(image, row, instructions):
    """Resolve a single reader or ordered fields covering exactly one full stride.

    For a group, use the same index register and width for every operand.
    The review and its tests establish which indices reach the listed sites.
    """
    if "throughPointers" in row:
        from native_indirect_reads import indirect_footprint
        return indirect_footprint(image, row, instructions)
    if "advanceThrough" in row and "uses" not in row:
        raise ValueError("An advancing record needs grouped readers")
    if "uses" not in row:
        start, use, width, span = data_read(image, row, instructions)
        return start, [(use, width)], span
    start, count, step = address(row["at"]), row["count"], row["stride"]
    first = row.get("firstIndex", 0)
    uses = [address(pc) for pc in nonempty(row["uses"])]
    if ("use" in row or "dbr" in row or len(set(uses)) != len(uses) or len(uses) < 2
            or any(type(v) is not int or v < 1 for v in (count, step))):
        raise ValueError("Expected distinct table readers with a positive count and stride")
    if "advanceThrough" in row:
        return advancing_record(image, instructions, start, count, step, first, uses,
                                address(row["advanceThrough"]))
    readers, index, size = [], None, 0
    for use in uses:
        op = instructions.get(use)
        if op is None:
            raise ValueError(f"Missing table reader at {label(use)}")
        width = indexed_width(op, start + size, count, step, first)
        actual = OPCODES[op.raw[0]][1][-1], op.x
        if index is not None and index != actual:
            raise ValueError("Inconsistent index register or width in a table record")
        readers.append((use, width))
        size += width
        index = actual
    if size != step:
        raise ValueError("Grouped reads must cover exactly one stride")
    return start + first, readers, receipt(image, start + first, count * step)


def destination(game, item):
    """Resolve only statically encoded control transfers, preserving the runtime bank."""
    mode = OPCODES[item.raw[0]][1]
    pc = runtime(game, item.bus)
    operand = item.raw[1:]
    if mode in ("r", "R") and item.mnemonic != "PER":
        delta = int.from_bytes(operand, "little", signed=True)
        return (pc & 0xff0000) | ((pc + len(item.raw) + delta) & 0xffff)
    if item.mnemonic in ("JSR", "JMP") and mode == "w":
        return (pc & 0xff0000) | int.from_bytes(operand, "little")
    if item.mnemonic in ("JSL", "JML"):
        return int.from_bytes(operand, "little")
    return None


class Review:
    """Deduplicate source locations and reject contradictory instruction boundaries."""

    def __init__(self, game):
        self.game = game
        self.code = {}
        self.by_note = {}
        self.owners = {}
        self.covered = {}
        self.pointer_sites = set()
        self.fields = 0
        self.interior_calls = {}
        self.tables = {}

    def add(self, note, instructions):
        key = note["id"]
        self.by_note[key] = instructions
        for bus, item in instructions.items():
            start = offset(bus)
            if start in self.code and item.raw != self.code[start].raw:
                raise ValueError(f"Conflicting instruction width at {label(bus)}")
            for byte in range(start, start + len(item.raw)):
                if self.covered.setdefault(byte, start) != start:
                    earlier = self.covered[byte]
                    raise ValueError(f"Instruction at {label(bus)} overlaps {self.owners[earlier]}")
            self.code.setdefault(start, item)
            self.owners.setdefault(start, set()).add(key)
        for row in note["pointers"]:
            at = address(row["at"])
            if at - 1 not in instructions:
                self.tables.setdefault(offset(at), (row["width"], key))
            if "interiorOf" not in row:
                continue
            # Keep the operand in the ordinary listing. A caller can contain
            # a literal address within it, even if no such path is live.
            site = address(row["use"])
            inst = instructions[site]
            target = address(row["target"])
            owner = address(row["interiorOf"])
            if (inst.mnemonic not in ("JSR", "JSL") or address(row["at"]) != site + 1
                    or destination(self.game, inst) != target or offset(site) in self.interior_calls):
                raise ValueError(f"Invalid interior call at {label(site)}")
            self.interior_calls[offset(site)] = (target, owner, key)
        self.fields += len(note["fields"])
        self.pointer_sites.update(offset(address(row["at"])) for row in note["pointers"])

    def summary(self):
        return (f"{len(self.code):,} distinct instruction addresses covering {len(self.covered):,} bytes, "
                f"{len(self.pointer_sites):,} pointer locations and {self.fields:,} field descriptions. "
                "Descriptions can refer to the same field in different contexts.")

    def direct_calls(self):
        """Return validated destination/offset pairs and their physical call sites."""
        calls = {}
        for site, item in self.code.items():
            target = destination(self.game, item)
            if target is None:
                continue
            src = storage(self.game, target)
            if site in self.interior_calls:
                expected, owner, key = self.interior_calls[site]
                start = offset(owner)
                in_code = start in self.code and self.covered.get(offset(src)) == start
                in_data = start in self.tables and 0 < offset(src) - start < self.tables[start][0]
                if target != expected or offset(src) == start or not (in_code or in_data):
                    raise ValueError(f"Unsubstantiated interior call at {label(item.bus)} in {key}")
                continue
            if src >> 16 in (0x7e, 0x7f) or not src & 0x8000:
                pos = None
            else:
                pos = offset(src)
                if pos in self.covered and pos not in self.code:
                    raise ValueError(f"{label(item.bus)} targets an operand at {label(target)}")
            if item.mnemonic in ("JSR", "JSL", "JML", "JMP"):
                calls.setdefault((target, pos), set()).add(site)
        return calls

    def index(self):
        calls = self.direct_calls()

        def link(key, title):
            return f"[{title}]({self.game.lower()}/{key}.md)"

        lines = [f"# {self.game} direct calls and jumps", "", self.summary(), "",
                 "The first column gives the runtime destination. The middle column links to the "
                 "review that contains the destination, when available. The final column links to "
                 "the source instruction in one of its reviews. Addresses in RAM are mapped to their "
                 "ROM sources only for the interrupt and cartridge service copies established at reset.", "",
                 "The counts fold LoROM mirrors and overlapping reviews. An instruction reached with "
                 "different register widths counts once when its bytes agree. The table covers direct "
                 "JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside "
                 "a known operand but omitted from this index. See each routine's pointer table for "
                 "reviewed indirect calls. A destination outside this index can still be covered in "
                 "a separate study.", ""]
        if self.interior_calls:
            lines += ["## Calls into operand or pointer bytes", "",
                      "These instructions encode destinations inside other reviewed instructions or table entries. "
                      "The table keeps the containing item and the literal call site separate. "
                      "It makes no assumption that the calls can run or return normally.", "",
                      "| Site | Encoded destination | Containing item |",
                      "| --- | --- | --- |"]
            for site, (target, owner, key) in sorted(self.interior_calls.items()):
                caller = link(key, label(self.code[site].bus))
                start = offset(owner)
                carrier = (link(min(self.owners[start]), label(owner)) + " (instruction)" if start in self.code
                           else link(self.tables[start][1], label(owner)) + " (table entry)")
                lines.append(f"| {caller} | `{label(target)}` | {carrier} |")
            lines.append("")
        for covered, heading in [(True, "Targets with a listing"), (False, "Targets without a listing")]:
            group = [(key, entries) for key, entries in calls.items() if (key[1] in self.owners) == covered]
            lines += [f"## {heading} ({len(group)})", "", "| Target | Reviews | Sites |",
                      "| --- | --- | --- |"]
            for (target, pos), sites in sorted(group, key=lambda row: (-len(row[1]), row[0][0])):
                matches = ", ".join(link(k, k) for k in sorted(self.owners.get(pos, ()))) or "—"
                entries = ", ".join(link(min(self.owners[site]), label(self.code[site].bus)) for site in sorted(sites))
                lines.append(f"| `{label(target)}` | {matches} | {entries} |")
            lines.append("")
        return "\n".join(lines)


def render_note(note, image, revision, review=None):
    game = note["game"]
    instructions = {}
    occupied = set()
    ranges = []
    assembly = []
    for block in nonempty(note["blocks"]):
        start = address(block["at"])
        if not block["notes"]:
            raise ValueError(f"Missing commentary for {label(start)}")
        decoded = list(walk(image, start, block["count"], block["m"], block["x"], block["notes"]))
        pc = runtime(game, start)
        last = decoded[-1].bus + len(decoded[-1].raw) - 1
        if (runtime(game, last) != pc + last - start or
                any(start < boundary <= last for lo, hi, _ in COPIES.get(game, ())
                    for boundary in (lo, hi))):
            raise ValueError("Split the block at the boundary of the relocated code")
        heading = "; Source    M   X   Instruction       Interpretation"
        assembly += [f"### {label(start)}", "", text(block["role"]), ""]
        for observation in block.get("observations", []):
            assembly += [text(observation), ""]
        if pc != start:
            assembly += [f"Executed from `{label(pc)}` after the boot copy. "
                         "Relative targets in the listing use source addresses.", ""]
            heading = "; Source   Runtime  M   X   Instruction       Interpretation"
        assembly += ["```asm", heading]
        length = 0
        for item in decoded:
            positions = range(item.bus, item.bus + len(item.raw))
            if not occupied.isdisjoint(positions):
                raise ValueError(f"Overlapping instructions at {label(item.bus)}")
            occupied.update(positions)
            length += len(item.raw)
            instructions[item.bus] = item
            op = f"{item.mnemonic} {item.operand}".rstrip()
            meaning = f"; {item.comment}" if item.comment else ""
            location = label(item.bus)
            if pc != start:
                location += "  " + label(runtime(game, item.bus))
            assembly.append(f"{location}  {item.m:2}  {item.x:2}   {op:<18}{meaning}".rstrip())
        assembly += ["```", ""]
        ranges.append(receipt(image, start, length))

    def ref(bus):
        value = address(bus)
        if value not in instructions:
            raise ValueError(f"Reference {bus} must point to an instruction in this note")
        return f"`{label(value)}`"

    fields = ["| Base | Offset | Bytes | Interpretation | Instructions |",
              "| --- | --- | ---: | --- | --- |"]
    for field in nonempty(note["fields"]):
        if type(field["size"]) is not int or field["size"] <= 0:
            raise ValueError(f"Invalid field size {field['size']!r}")
        refs = ", ".join(ref(a) for a in nonempty(field["refs"]))
        fields.append(f"| {cell(field['base'])} | {cell(field['offset'])} | {field['size']} "
                      f"| {cell(field['meaning'])} | {refs} |")

    pointers = ["| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |",
                "| --- | --- | --- | --- | --- | --- |"]
    for row in nonempty(note["pointers"]):
        start, raw, dest = pointer(image, row)
        bank = "encoded" if len(raw) == 3 else f"`{dest >> 16:02X}`"
        inside = f" Inside the item at `{label(address(row['interiorOf']))}`." if "interiorOf" in row else ""
        pointers.append(f"| `{label(start)}` | `{raw.hex(' ').upper()}` | {bank} | `{label(dest)}` "
                        f"| {ref(row['use'])} | {cell(row['meaning'])}{inside} |")
        if start in occupied:
            previous = instructions.get(start - 1)
            if not previous or previous.raw[1:] != raw:
                raise ValueError(f"Pointer inside a partial instruction at {label(start)}")
        else:
            if any(at in occupied for at in range(start + 1, start + len(raw))):
                raise ValueError(f"Pointer crosses into code at {label(start)}")
            ranges.append(receipt(image, start, len(raw)))
    data = []
    if "dataReads" in note:
        data = ["## Verified table reads", "",
                "The source is a SNES address. The file offset is hexadecimal in the headerless image. "
                "The count and stride describe the reviewed source indices. A word load can read past the "
                "last selected byte. Short operands assume the data bank established in the review.", "",
                "| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |",
                "| --- | --- | --- | ---: | ---: | ---: | ---: | --- |"]
        for row in nonempty(note["dataReads"]):
            start, readers, span = table_footprint(image, row, instructions)
            sites = ", ".join(f"`{label(use)}`" for use, _ in readers)
            widths = " + ".join(str(width) for _, width in readers)
            base = (f"Operand `{label(address(row['at']))}`, first byte index {row['firstIndex']}. "
                    if row.get("firstIndex") else "")
            if "throughPointers" in row:
                selector = row["throughPointers"]
                base = (f"Directory `{label(address(selector['table']))}`, "
                        f"entry `{label(address(selector['entry']))}`. Readers in byte order. ")
            if "advanceThrough" in row:
                base += f"Y advances through `{label(address(row['advanceThrough']))}`. "
            if "dbr" in row:
                base = f"Fixed read with reviewed DBR `${row['dbr'].upper()}`. "
            data.append(f"| `{label(start)}` | `{offset(start):06X}` | {sites} | "
                        f"{row['count']} | {row['stride']} | {widths} | {span['length']} | {base}{cell(row['meaning'])} |")
            ranges.append(span)
        data.append("")
    if review is not None:
        review.add(note, instructions)

    sources = ["- `" + text(source) + "`" for source in nonempty(note["sources"])]
    gaps = ["- " + text(gap) for gap in nonempty(note["gaps"])]
    observations = []
    if "observations" in note:
        section = note["observations"]
        observations = ["## " + text(section["title"]), ""]
        observations.extend(text(line) if line != "" else "" for line in nonempty(section["lines"]))
        observations.append("")
    lines = [
        f"# {game} — {text(note['title'])}", "", text(note["summary"]), "",
        f"USA revision with SHA-1 `{revision}`. [Review index](../README.md).", "",
        "## Structures and working memory", "", *fields, "",
        "## Pointers", "", *pointers, "",
        *data, "## Annotated 65C816 instructions", "",
        "M and X give the accumulator and index widths in bits before each instruction. "
        "Each block starts with the indicated widths.", "",
        *assembly, "## Sources", "", *sources, "", *observations, "## Open questions", "", *gaps, ""
    ]
    return "\n".join(lines), ranges, len(instructions)


def reject_duplicates(pairs):
    row = {}
    for key, val in pairs:
        if key in row:
            raise ValueError(f"Duplicate key {key!r}")
        row[key] = val
    return row


def source_sha256(path):
    """Hash tracked source text in Git line endings on Linux and Windows."""
    data = path.read_bytes()
    if path.suffix in {".cs", ".csproj", ".py", ".json"}:
        data = data.replace(b"\r\n", b"\n")
    return hashlib.sha256(data).hexdigest()


def read_note(path):
    return json.loads(path.read_text(encoding="utf-8-sig"), object_pairs_hook=reject_duplicates)


def compile_notes(paths, images, *, reviews=None):
    """Render notes, optionally retaining the same decoded reviews for a follow-up audit."""
    files = {}
    evidence = []
    summaries = {}
    seen = set()
    if reviews is None:
        reviews = {}
    elif reviews:
        raise ValueError("Expected an empty review collection")
    for path in sorted(paths, key=lambda path: path.name):
        try:
            note = read_note(path)
            key = note["id"]
            if key in seen or not re.fullmatch("[a-z0-9]+(?:-[a-z0-9]+)*", key):
                raise ValueError(f"Invalid or duplicate note ID {key!r}")
            seen.add(key)
            game = note["game"]
            if path.stem != key or not key.startswith(game.lower() + "-"):
                raise ValueError("Note ID must match the file stem and start with its game")
            for source in nonempty(note["sources"]):
                path_ref = PurePosixPath(text(source))
                if path_ref.is_absolute() or ".." in path_ref.parts or ":" in source or "\\" in source:
                    raise ValueError(f"Expected repository-relative source {source!r}")
                if not (ROOT / path_ref).is_file():
                    raise ValueError(f"Missing source {source!r}")
            review = reviews.setdefault(game, Review(game))
            content, spans, count = render_note(note, images[game], REVISIONS[game], review)
            name = f"{game.lower()}/{key}.md"
            files[name] = content
            evidence.append({"game": game, "romSha1": REVISIONS[game], "document": name, "ranges": spans})
            details = summaries.setdefault(game, [])
            details.append((name, note["title"], count, len(note["fields"]), len(note["pointers"])))
        except (KeyError, TypeError, ValueError) as exc:
            raise ValueError(f"{path}: {exc}") from exc
    if not files:
        raise ValueError("No research notes found")
    files["ranges.json"] = json.dumps({"entries": evidence}, indent=2) + "\n"
    index = [
        "# Annotated ROM routines", "",
        "See [checkpoint tables and relative pointers](../native-checkpoints/README.md) "
        "and [type 2 event dispatch and placements](../native-events/README.md). "
        "The [stage event tables](../native-placements/README.md) include each original record. "
        "The [object dispatch tables](../native-dispatch/README.md) link selectors to code. "
        "Use each game's call index to find the callers of a routine and the unreviewed destinations.", "",
        "Start at the [cartridge header and reset vectors](../native-cartridge/README.md) for each "
        "revision's bank-zero stubs, copied handlers and first scheduler boundary. "
        "The [layout and scene comparison](../native-layouts/README.md) follows both layers from "
        "their ROM directories to WRAM and the level packages. The "
        "[material audit](../native-materials/README.md) follows the foreground IDs to terrain "
        "samples and indexed floor calls. The [staging workers](../native-resource-streams/README.md) "
        "link the five-byte resource directories to compressed stream bounds and scheduler polls. "
        "The [sprite assembly directory](../native-sprite-assemblies/README.md) follows both "
        "pointer levels into the X1 OAM writer and the X2/X3 Cx4 command records. See "
        "[object load sets](../native-object-programs/README.md) for transfer commands "
        "and palette programs selected by stage and set.", "",
        "Use `python -B tools/parity/native_lookup.py X1 --file 0B0018 --evidence` to find the "
        "verified source spans covering a headerless hexadecimal file offset. The query uses the "
        "high LoROM mirror and preserves each listing’s own bank. `--evidence` rechecks matching "
        "hashes from tracked documentation and includes the byte index within each span. "
        "Use `python -B tools/parity/native_lookup.py X2 --bus 7E:2680` to follow a copied "
        "service to its cartridge source. Ordinary WRAM has no file offset.", "",
        "Each review links the control flow to fields and pointers used by that code. "
        "The tables identify the instruction that reads or consumes each pointer and the bank assumed for a short address. "
        "The instruction listings retain the CPU address and the width of both register groups.", "",
        "The local ROM verifies the instructions and pointer values. Field names and branch meanings are "
        "reviewed interpretations. See the open questions in each entry before using it as a behavioral reference.", "",
        "For a `dataReads` row, specify the six-digit source `at`, element `count`, byte `stride` and "
        "`meaning`. A single `use` names a reviewed indexed read, a fixed absolute read or a checked MVN. "
        "For a fixed absolute operand, provide the observed two-digit `dbr` at that instruction, "
        "set `count` to one and use the decoded byte width as `stride`. Omit `firstIndex`. "
        "The loader checks this declaration against the exact bank in `at`. It does not infer DBR "
        "across calls or bank changes. Cite the independent evidence for that bank. For a record "
        "read in several pieces, list `uses` in field order. Their indexed operands must cover one "
        "complete stride without gaps or overlaps, using the same index register and index width. "
        "An optional `firstIndex` is a byte displacement for indexed reads. The operand remains "
        "`at` and the verified span begins at `at + firstIndex`. "
        "When all fields share one absolute operand indexed by Y, add `advanceThrough` with the "
        "address of the last INY. The checker walks the decoded body from the first LDA, checks "
        "accumulator widths and requires one increment per consumed byte, including the last field. "
        "This form requires a straight path with no call, jump or index wrap. "
        "For a bank-local pointer directory, list the distinct `uses` in order of first read. "
        "Provide `throughPointers` with six-digit `entry`, `table`, `load` and `store` addresses and "
        "an integer initial `dp`. The bounded CPU probe starts in M8/X8 with A equal to each "
        "selector and DBR from `at`. It requires an indexed 16-bit pointer load, immediate storage "
        "to a zero-page pointer and consecutive `(dp),Y` reads of one whole stride per selector. "
        "Each executed instruction and width must be in the note. The output lists repeated "
        "readers for their actual fields. The directory itself needs separate pointer evidence. "
        "Document the data bank and index bounds separately. The operand checks alone cannot prove "
        "all iterations run.", "",
        "Run `python -B tools/parity/annotated_routines.py` from XSharp with the three "
        "`XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` paths set. "
        "To refresh the documentation after editing `tools/parity/native_notes`, add `--write`. "
        "The [source ranges](ranges.json) include hashes of the reviewed blocks and pointer storage. "
        "The [coverage audit](../../reverse-engineering-coverage.md) counts each file offset once per revision.", ""
    ]
    for game, rows in sorted(summaries.items()):
        review = reviews[game]
        calls = f"{game.lower()}-calls.md"
        files[calls] = review.index()
        index.extend([f"## {game}", "", f"[Call index]({calls}). {review.summary()}", "",
                      "| Review | Instructions | Fields | Pointers |",
                      "| --- | ---: | ---: | ---: |"])
        for name, title, count, fields, pointers in sorted(rows, key=lambda r: r[1].casefold()):
            index.append(f"| [{cell(title)}]({name}) | {count} | {fields} | {pointers} |")
        index.append("")
    files["README.md"] = "\n".join(index)
    return files


def verify(files, destination, write=False):
    stale = []
    for name, content in files.items():
        path = destination / name
        if path.is_file() and path.read_text(encoding="utf-8-sig") == content:
            continue
        if write:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            stale.append(name)
    obsolete = [p.relative_to(destination).as_posix() for p in destination.glob("x[123]/*.md")
                if p.relative_to(destination).as_posix() not in files]
    if stale or obsolete:
        raise ValueError(f"Stale documentation {stale}, orphaned reviews {obsolete}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="update generated notes and span hashes")
    args = parser.parse_args()
    files = compile_notes(SOURCE.glob("*.json"), {game: load_game(game) for game in REVISIONS})
    verify(files, DEST, args.write)
    total = sum(1 for name in files if "/" in name)
    print(f"{total} annotated routines checked against the three USA images.")


if __name__ == "__main__":
    main()
