"""Bound and time the three text task directories without exporting scripts or glyphs."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1, sha256
import json

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe


DEST = asm.ROOT/"docs/parity/native-dialogue-programs"


@dataclass(frozen=True)
class Profile:
    table: int
    mask: int
    register: int
    task: int
    reader: int
    suspend: int
    end: int
    buttons: int
    review: str


PROFILES = {
    "X1": Profile(0x84C886, 63, 0x80E9EE, 0x80E6C7, 0x80E994, 0x808100, 0x8080B9, 0x0BDE, "x1-shared-80e9d8"),
    "X2": Profile(0x27D800, 63, 0x00EA07, 0x00E6B3, 0x00E9AD, 0x00815F, 0x008118, 0x0A0E, "x2-shared-00ea07"),
    "X3": Profile(0x39C1BC, 127, 0x00E97B, 0x00E624, 0x00E921, 0x008162, 0x00811B, 0x0A0E, "x3-shared-00e66f"),
}

# Only encodings encountered at instruction boundaries in these three directories.
COMMANDS = {
    0x80: (0, "Next line and rebase"), 0x81: (0, "Wait for advance"), 0x82: (0, "End"),
    0x83: (1, "Add columns"), 0x86: (1, "Scroll rows"), 0x87: (1, "Delay"),
    0x88: (1, "Set character delay"), 0x89: (2, "Place cursor"),
    0x8A: (0, "Increment visibility"), 0x8B: (1, "Set visibility"),
}


def directory(image, profile):
    """The smallest offset after the table ends the directory, even if entry zero points elsewhere."""
    base = profile.table
    limit = base & 0xFF0000 | 0xFFFF
    cursor = base
    result = []
    while cursor < limit:
        pointer = base & 0xFF0000 | word(image, cursor)
        if pointer < cursor+2 or len(result) > profile.mask:
            raise ValueError("Invalid message directory")
        limit = min(limit, pointer)
        result.append(pointer)
        cursor += 2
    if not result or cursor != limit:
        raise ValueError("Unaligned message directory")
    return result


def tokens(data):
    """Yield local offsets and encoded units, keeping operands separate from commands."""
    pos = 0
    while pos < len(data):
        op = data[pos]
        if 0x80 <= op < 0xC0 and op not in COMMANDS:
            raise ValueError(f"Unreviewed control byte {op:02X}")
        end = pos+1+COMMANDS.get(op, (0,))[0]
        if end > len(data):
            raise ValueError("Command crosses the extent")
        yield pos, op, data[pos+1:end]
        if op == 0x82:
            return
        pos = end
    raise ValueError("Missing end command")


def timing(units, mode):
    """Count suspension units at normal scroll speed with a drained resource queue."""
    if mode not in ("page", "advance", "start"):
        raise ValueError("Unknown input pattern")
    total = 1
    batch = speed = 1
    marks = []
    for _, op, args in units:
        if op < 128:
            batch -= 1
            if batch == 0:
                if speed:
                    total += speed if mode == "page" else 1
                batch = 8 if mode == "start" else 1
        elif op == 0x81:
            total += 1
        elif op == 0x86:
            total += 4*(args[0] or 256)+1
        elif op == 0x87:
            total += 1
            if mode == "page":
                total += args[0] or 256
            batch = 1
        elif op == 0x88:
            speed = args[0]
        elif op in (0x8A, 0x8B):
            marks.append(total)
            total += 1
    return dict(wait=total, visibility=marks)


def parse(image, start, stop, last):
    if not start < stop or start >> 16 != (stop-1) >> 16:
        raise ValueError("Bad message interval")
    data = asm.read(image, start, stop-start)
    units = list(tokens(data))
    length = units[-1][0]+1
    if not last and length != len(data):
        raise ValueError("Unaccounted bytes after an interior terminator")
    counts = Counter(op for _, op, _ in units if 0x80 <= op < 0xC0)
    return dict(fileOffset=f"{asm.offset(start):06X}", length=length,
                sha256=sha256(data[:length]).hexdigest(), end=asm.label(start+length-1),
                glyphs=sum(op < 128 for _, op, _ in units),
                attributes=sum(op >= 192 for _, op, _ in units),
                controls={f"{key:02X}": n for key, n in sorted(counts.items())},
                operands=length-len(units),
                timing={m: timing(units, m) for m in ("page", "advance", "start")})


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unexpected dialogue revision")
    p = PROFILES[game]
    slots = directory(image, p)
    starts = sorted(set(slots))
    programs = {}
    for start, end in zip(starts, starts[1:]+[(p.table & 0xFF0000)+65536]):
        program = parse(image, start, end, start == starts[-1])
        program["capsuleSubset"] = not restrictions(game, program)
        program["selectors"] = [i for i, target in enumerate(slots) if start == target]
        programs[asm.label(start)] = program
    used = [(p.table, 2*len(slots))]+[(snes(label), d["length"]) for label, d in programs.items()]
    return dict(game=game, romSha1=asm.REVISIONS[game], table=asm.label(p.table),
                slots=[asm.label(addr) for addr in slots], programs=programs, spans=intervals(image, used))


class Reader(Probe):
    """Collect actual banked reads at the indexed LDA, independently of the static parser."""

    def __init__(self, image, p, selector, mode):
        super().__init__(image, db=0x86 if p.buttons == 0xBDE else 6, a=selector)
        self.reader_pc = p.reader+4
        self.reads = []
        self.pulse = None
        self.buttons = p.buttons
        self.put(p.buttons, {"start": 0x1000, "advance": 0x80, "page": 0}[mode], 2)

    def byte(self, addr):
        if addr & 0x8000 and self.trace and self.trace[-1] == self.reader_pc:
            self.reads.append(addr)
            if self.pulse:
                self.put(self.buttons, 0, 2)
                self.pulse = None
        return super().byte(addr)


def probe(image, report, selector, mode):
    game = report["game"]
    p = PROFILES[game]
    index = selector & p.mask
    if not 0 <= selector < 256 or index >= len(report["slots"]):
        raise ValueError("Selector outside the reviewed directory")
    label = report["slots"][index]
    start = snes(label)
    program = report["programs"][label]
    expected = program["timing"][mode]
    page, increment, assign = {
        "X1": (0x80E817, 0x80E98E, None),
        "X2": (0x00E81E, 0x00E995, 0x00E9A1),
        "X3": (0x00E78F, 0x00E909, 0x00E915),
    }[game]
    cpu = Reader(image, p, selector, mode)
    cpu.run(p.register)
    cpu.put(0xA0, 0x30)
    spent = 0
    visible = []
    waits = Counter()

    def advance(c, counted=False):
        nonlocal spent
        pc = c.trace[-1]
        if pc in (increment, assign):
            visible.append(spent)
        if pc == page and mode == "page":
            c.pulse = True
            c.put(p.buttons, 0x80, 2)
        count = (c.a & 255 or 256) if counted else 1
        waits[pc] += count
        spent += count
        c.put(0xA4 if game == "X1" else 0xA5, 0)

    cpu.run(p.task, hooks={p.suspend: advance, p.suspend+12: lambda c: advance(c, True)}, stop={p.end}, limit=350000)
    end = start+program["length"]
    if (cpu.pc != p.end or cpu.byte(0x60) or cpu.reads != list(range(start, end))
            or cpu.word(0x68)+cpu.y != end & 65535):
        raise ValueError(f"{game} selector {selector:02X} {mode} diverged in stream reads or retirement")
    result = dict(wait=spent, visibility=visible)
    if result != expected:
        raise ValueError(f"{game} selector {selector:02X} {mode}: {result} differs from {expected} at {waits}")
    return cpu


def verify_all(image, report):
    count = 0
    for i in range(len(report["slots"])):
        for mode in ("page", "advance", "start"):
            probe(image, report, i, mode)
            count += 1
    return count


def verify_capsules(report):
    """Anchor previous message IDs and source receipts without repeating the asset extraction."""
    old = asm.ROOT/"docs/parity"/(report["game"].lower()+"-capsule-dialogue-source.json")
    messages = json.loads(old.read_text(encoding="utf-8"))["messages"]
    for row in messages:
        address = report["slots"][row["message"]]
        entry = report["programs"][address]
        if (snes(address) != int(row["address"], 16) or entry["sha256"] != row["sha256"].lower() or
                entry["length"] != row["length"] or not entry["capsuleSubset"]):
            raise ValueError("Prior capsule program differs from the bounded text inventory")
    return [item["message"] for item in messages]


def locate(report, image, position):
    """Return the selector, physical role and control boundary, without the text."""
    root = asm.offset(snes(report["table"]))
    if root <= position < root+2*len(report["slots"]):
        index = (position-root)//2
        return dict(kind="pointer", selector=index, target=report["slots"][index])
    for address, d in report["programs"].items():
        pos = position-int(d["fileOffset"], 16)
        if 0 <= pos < d["length"]:
            data = asm.read(image, snes(address), d["length"])
            for offset, op, args in tokens(data):
                if pos <= offset+len(args):
                    item = dict(program=address, selectors=d["selectors"], offset=pos)
                    if op in COMMANDS:
                        item.update(kind="operand" if offset < pos else "control",
                                    command=f"{op:02X}", commandOffset=offset)
                    else:
                        item.update(kind="glyph" if op < 128 else "attributes")
                    return item
    raise ValueError("Outside the verified message intervals")


def restrictions(game, d):
    rejected = []
    if d["length"] > 1024:
        rejected.append("length")
    if game != "X1" and "83" in d["controls"]:
        rejected.append("83")
    if "8B" in d["controls"]:
        rejected.append("8B")
    return rejected


def render_game(d):
    game = d["game"]
    p = PROFILES[game]
    ids = verify_capsules(d)
    programs = d["programs"]
    count = Counter()
    for rec in programs.values():
        count.update(rec["controls"])
    lines = [
        f"# {game} dialogue programs", "",
        f"USA SHA-1 `{d['romSha1']}`. [Source ranges and timing]({game.lower()}.json). "
        f"See the [task listing](../native-code/{game.lower()}/{p.review}.md) for register widths, "
        "queue gates and scheduling boundaries.", "",
        "| Operation | SNES | Headerless file |", "| --- | --- | --- |",
    ]
    for name, pc in (("Registration", p.register), ("Text task", p.task), ("Read one byte", p.reader),
                     ("Near pointers", p.table), ("Wait one", p.suspend), ("Counted wait", p.suspend+12)):
        lines.append(f"| {name} | `{asm.label(pc)}` | `{asm.offset(pc):06X}` |")
    lines += [
        "", f"Mask the selector with `{p.mask:02X}`, then double it for the near word. "
        f"The pointer table ends at `{min(d['slots'])}` (exclusive). The last confirmed end command "
        f"is at `{programs[max(programs)]['end']}`. The [prior capsule receipts]"
        f"(../{game.lower()}-capsule-dialogue-source.json) agree at "
        +", ".join(f"`{i:02X}`" for i in ids)+" by address, length and SHA-256.", "",
        "## Observed controls", "",
        "Totals count each physical program once. The control column and selector values are hexadecimal.", "",
        "| Control | Operands | Meaning | Uses |", "| --- | ---: | --- | ---: |",
    ]
    for op, n in sorted(count.items()):
        width, action = COMMANDS[int(op, 16)]
        lines.append(f"| `{op}` | {width} | {action} | {n:,} |")
    lines += ["", "## Physical programs", "",
              "Page, Advance and Start give wait units before retirement under the "
              "[three input conditions](README.md). The last column lists capsule reader restrictions. "
              "A dash indicates acceptance. The report retains no message text.", "",
              "| Selectors | SNES | File | Bytes | Glyphs | Pages | Page | Advance | Start | Restrictions |",
              "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |"]
    for label, r in programs.items():
        slots = ", ".join(f"`{i:02X}`" for i in r["selectors"])
        times = [r["timing"][m]["wait"] for m in ("page", "advance", "start")]
        rest = ", ".join(restrictions(game, r)) or "—"
        lines.append(f"| {slots} | `{label}` | `{r['fileOffset']}` | {r['length']} | {r['glyphs']} | "
                     f"{r['controls'].get('81', 0)} | {times[0]} | {times[1]} | {times[2]} | {rest} |")
    return "\n".join(lines)+"\n"


def documents(reports):
    files = {}
    lines = [
        "# Dialogue task bounds and wait counts", "",
        "Each table contains near offsets in its own bank. The minimum pointer follows the final table "
        "word. Physical programs are sorted by address. Each intervening end command closes a program "
        "exactly at the next start. The final interval stops with its own end command. No additional "
        "bytes in that bank are counted.", "",
        "| Game | Selectors | Distinct programs | Pointer bytes | Program bytes | Capsule subset |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        k = g.lower()
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
        files[k+".md"] = render_game(d)
        rows = d["programs"].values()
        lines.append(f"| [{g}]({k}.md) | {len(d['slots'])} | {len(rows)} | {len(d['slots'])*2} | "
                     f"{sum(s['length'] for s in rows):,} | {sum(s['capsuleSubset'] for s in rows)} |")
    lines += [
        "", "X1 and X2 use the low six selector bits. The high bit of $8F or $90 in the "
        "[X1 scene](../native-code/x1/x1-shared-80a676.md) does not index a further directory. "
        "X3 uses seven low bits. Entries $13/$69 and $20/$24 in X3 are pairs of physical aliases. "
        "Masked indices beyond the physical table are excluded. Actual call sites may use only a subset.", "",
        "## Wait accounting", "",
        "The three fixtures start with the registration routine, D zero, M8/X8 and DBR $86 in X1 "
        "or $06 in X2 and X3. Each starts a fresh task in slot $30. The ordinary queue is empty, "
        "the inline cursor drains on each suspension and scrolling starts at zero with a two-pixel step. "
        "A counted wait with A low zero costs 256 units. Delay zero on the glyph path bypasses that "
        "wait. A scrolling row takes four units and the command ends with one more. Visibility commands "
        "record their clock just before their own one-unit wait.", "",
        "- **Page** supplies a button after the compulsory page suspension and releases it at the next "
        "byte read. Character and delay waits run in full.",
        "- **Advance** holds the low input bit $80. The page and initial delay suspensions still occur.",
        "- **Start** holds high bit $10 in the second input byte. Completed glyph batches reload eight "
        "instead of one. The delay command resets the batch to one.", "",
        "The CPU check observes every stream address at the indexed load, including operands and "
        "the final end command. It also compares the exact visibility clocks, total wait counts, "
        "terminal cursor and cleared task slot. Calls that suspend are intercepted. The test does not "
        "establish display timing, queue contention, glyph appearance or synchronized scene behavior.", "",
        "## Scope of the C# comparison", "",
        "The comparison compiles the existing X1 and X3 capsule text controls. X2's "
        "`X2CapsuleDialogueHUD` also delegates text to the X3 class. The capsule API limits its input "
        "to 1,024 bytes. The X3 reader omits controls $83 and $8B, while X1 supports $83. "
        "The acceptance counts are structural. They include programs outside capsule scenes. "
        "A rejection outside the capsule repertoire is not evidence of a broken capsule. "
        "For accepted programs the harness compares waits until completion and checks input consumption "
        "and terminal visibility. It neither renders nor exports messages.", "",
        "```sh", "python -B tools/parity/native_dialogue_programs.py --write --execute-all",
        "python -B tools/parity/native_dialogue_programs.py --compare-managed", "```", "",
        "The first command uses the three pinned images. The second requires a .NET 9 SDK. "
        "Omit `--write` to verify the existing documentation.", ""]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--execute-all", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    reports = {}
    for game in PROFILES:
        image = asm.load_game(game)
        reports[game] = catalogue(game, image)
        if args.execute_all:
            print(game, verify_all(image, reports[game]), "text task runs")
    if args.compare_managed:
        from native_dialogue_comparison import compare
        compare(reports)
    asm.verify(documents(reports), DEST, args.write)
    print("Verified text script boundaries and wait counts for the three revisions.")


if __name__ == "__main__":
    main()
