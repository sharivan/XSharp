"""Verify the internal LoROM header, vector paths and first task on the three USA revisions."""
import argparse
import hashlib
import json
from struct import unpack

import annotated_routines as asm
from native_probe import Probe, C, I

DEST = asm.ROOT / "docs/parity/native-cartridge"
SCHEDULERS = {"X1": 0x808099, "X2": 0x0080F8, "X3": 0x0080FB}
VECTORS = ("reserved", "reserved", "COP", "BRK", "ABORT", "NMI", "reserved", "IRQ",
           "reserved", "reserved", "COP", "reserved", "ABORT", "NMI", "RESET", "IRQ/BRK")


def checksum(image, exponent):
    """The revision set has 2 MiB logical images with either 48 or 64 distinct banks."""
    if exponent != 11 or len(image) not in (0x180000, 0x200000):
        raise ValueError("Unsupported logical or physical ROM size")
    # X1/X2 mirror exactly the last 512 KiB. Never extend the file or its coverage.
    return (sum(image) + (sum(image[0x100000:]) if len(image) == 0x180000 else 0)) & 0xFFFF


def header(image):
    raw = asm.read(image, 0xFFC0, 32)
    title, mode, kind, rom, ram, region, maker, revision, complement, stored = unpack("<21s7BHH", raw)
    if complement ^ stored != 0xFFFF:
        raise ValueError("Invalid checksum pair")
    if checksum(image, rom) != stored:
        raise ValueError("Checksum mismatch after mirroring")
    fields = dict(title=title.decode("ascii").rstrip(), mapMode=f"{mode:02X}", cartridge=f"{kind:02X}",
                  romExponent=rom, ramExponent=ram, region=region, maker=f"{maker:02X}", version=revision,
                  complement=f"{complement:04X}", checksum=f"{stored:04X}", physicalBytes=len(image),
                  mirroredBytes=(1024 << rom) - len(image))
    if maker == 0x33:
        extra = asm.read(image, 0xFFB0, 16)
        fields.update(publisher=extra[:2].decode("ascii"), gameCode=extra[2:6].decode("ascii"),
                      reservedZero=not any(extra[6:12]), flash=extra[12], expansionRam=extra[13],
                      specialVersion=extra[14], subtype=f"{extra[15]:02X}")
    return fields


def port_program(image, table):
    """Return one record per group and one ordered observation per byte port write."""
    cursor = table
    records, writes = [], []
    while cursor < table + 0x67:
        control = asm.read(image, cursor, 1)[0]
        if not control:
            if cursor != table + 0x66:
                raise ValueError("Early register terminator")
            return records, writes
        count, width = control >> 1, 1 + (control & 1)
        if not count or cursor + 3 + count * width > table + 0x66:
            raise ValueError("Unbounded register record")
        base = int.from_bytes(asm.read(image, cursor + 1, 2), "little")
        if not any(a <= base <= base + count - 1 <= b for a, b in ((0x2100, 0x2133), (0x4200, 0x420D))):
            raise ValueError("Register destination outside the startup tables")
        records.append(dict(address=asm.label(cursor), fileOffset=f"{asm.offset(cursor):06X}",
                            port=f"{base:04X}", count=count, writesPerPort=width))
        for index, byte in enumerate(asm.read(image, cursor + 3, count * width)):
            writes.append(((table & 0xFF0000) | (base + index // width), byte))
        cursor += 3 + count * width
    raise ValueError("Missing register terminator")


def startup(game, image, sentinel=0xA5):
    vector = int.from_bytes(asm.read(image, 0xFFFC, 2), "little")
    if vector != 0x8000 or asm.read(image, vector, 3) != bytes.fromhex("78 18 FB"):
        raise ValueError("Unexpected reset prologue")
    # SEI / CLC / XCE put the old E bit in C and leave M and X set. The
    # probe begins after the exchange and does not emulate power-on timing.
    cpu = Probe(image, db=0, p=I | C)
    for addr in range(0x2000):
        cpu.put(addr, sentinel)
    cpu.run(vector + 3, stop={SCHEDULERS[game]}, limit=25000)
    if cpu.pc != SCHEDULERS[game]:
        raise ValueError("Unexpected exit from reset")
    return cpu


def vector_table(game, image, cpu):
    """Resolve each active word in bank zero. Fetch installed stub operands in their final state."""
    records = []
    for i, (kind, target) in enumerate(zip(VECTORS, unpack("<16H", asm.read(image, 0xFFE0, 32)))):
        site = 0xFFE0 + 2 * i
        row = dict(address=asm.label(site), fileOffset=f"{asm.offset(site):06X}",
                   mode="native" if i < 8 else "emulation", kind=kind, word=f"{target:04X}")
        if kind != "reserved":
            source = asm.storage(game, target)
            row.update(source=asm.label(source), sourceOffset=f"{asm.offset(source):06X}")
            if kind != "RESET":
                raw = bytes(cpu.byte(target + i) for i in range(4))
                if raw[0] != 0x5C or raw != asm.read(image, source, 4):
                    raise ValueError("Vector does not reach the installed JML template")
                dest = int.from_bytes(raw[1:], "little")
                origin = asm.storage(game, dest)
                row.update(jump=asm.label(dest), handlerSource=asm.label(origin),
                           handlerOffset=f"{asm.offset(origin):06X}")
        records.append(row)
    return records


def describe(game, image):
    if hashlib.sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} image")
    fields = header(image)
    table = 0x868000 if game == "X1" else 0x068000
    records, sequence = port_program(image, table)
    cpu = startup(game, image)
    # The initial disable writes have DB=0. The parser and subsequent
    # setup use DB=$86 or $06. Compare every parser write in bus order.
    actual = [(pc, value) for pc, value in cpu.writes
              if pc >> 16 == table >> 16 and 0x2100 <= pc & 65535 < 0x4300]
    if actual[:len(sequence)] != sequence or actual[-1] != ((table & 0xFF0000) | 0x4200, 0xB1):
        raise ValueError(f"Register stream differs from {game} reset writes")
    tops = unpack("<7H", asm.read(image, table + 0x67, 14))
    if tuple(cpu.word(0x36 + i * 16) for i in range(7)) != tops:
        raise ValueError(f"Task stack table mismatch for {game}")
    for source, end, target in asm.COPIES.get(game, ()):
        if bytes(cpu.byte(target + i) for i in range(end - source)) != asm.read(image, source, end - source):
            raise ValueError(f"Reset copy differs at {asm.label(target)}")
    state = dict(boundary=asm.label(cpu.pc), status=f"{cpu.p:02X}", d=f"{cpu.d:04X}", db=f"{cpu.db:02X}",
                 stack=f"{cpu.s:04X}", stackTops=[f"{w:04X}" for w in tops],
                 firstTask=asm.label((cpu.pc & 0xFF0000) | cpu.word(0x32)),
                 taskState=cpu.byte(0x30), delay=cpu.byte(0x31), interruptEnable=f"{actual[-1][1]:02X}",
                 irqMasked=bool(cpu.p & I), parserWrites=len(sequence), ports=len(set(x for x, _ in sequence)))
    start = 0xFFB0 if fields["maker"] == "33" else 0xFFC0
    spans = [(start, 0x10000 - start), (table, 0x67), (table + 0x67, 14)]
    return dict(game=game, romSha1=asm.REVISIONS[game], header=fields,
                vectors=vector_table(game, image, cpu), registerRecords=records, schedulerEntry=state,
                ranges=[asm.receipt(image, addr, length) for addr, length in spans])


def render(data):
    lines = [
        "# Cartridge metadata and the first scheduler boundary", "",
        "Use the project’s headerless USA images. Each [receipt](cartridge.json) binds the internal "
        "header, vectors, register program and task stack table to a SHA-1 revision and SHA-256 spans. "
        "Offsets are hexadecimal from byte zero, with no external copier header. "
        "Run `python -B tools/parity/native_cartridge.py --write`, stage the generated files and refresh "
        "the [coverage audit](../../reverse-engineering-coverage.md) with "
        "`python -B tools/parity/native_review_queue.py --write`.", "",
        "## Image identity", "",
        "The 21-byte title starts at `00:FFC0` (file `007FC0`). Fields at `FFD5..FFDB` are mapping, "
        "cartridge type, ROM and SRAM size codes, destination, maker and revision. The three headers "
        "use size code `0B` (2 MiB logical), zero SRAM code, destination `01` and revision `00`. "
        "X1 has FastROM LoROM mode `30`. X2 and X3 use `20` and cartridge type `F3` (Cx4). "
        "Maker `33` selects the extended header at `00:FFB0`. The ASCII maker occupies two bytes, "
        "the game code four, and the remaining fields are recorded in JSON. No extension is inferred "
        "for the legacy X1 header.", "",
        "The little-endian words at `FFDC` and `FFDE` must be complements. Summing the bytes of the "
        "logical image, including both words, must also reproduce the second word modulo 65536. "
        "In the two shorter images the final 512 KiB is read twice for this sum. Coverage credits each "
        "physical file byte once. A successful sum alone cannot identify a revision.", "",
        "| Game | Title | Mode/type | Maker/code | Physical bytes | Mirrored bytes | Complement | Sum |",
        "| --- | --- | --- | --- | ---: | ---: | --- | --- |",
    ]
    for r in data:
        h = r["header"]
        publisher = h.get("publisher", h["maker"]) + " " + h.get("gameCode", "")
        lines.append(f"| {r['game']} | `{h['title']}` | `{h['mapMode']}/{h['cartridge']}` | "
                     f"`{publisher.strip()}` | {h['physicalBytes']:,} | {h['mirroredBytes']:,} | "
                     f"`{h['complement']}` | `{h['checksum']}` |")
    lines += ["", "## Reset and dispatch", "",
              "The hardware fetches a word at `00:FFFC`. `SEI` masks IRQ, `CLC` clears carry and "
              "`XCE` exchanges the old E=1 with C=0. The native probe starts at `00:8003` with "
              "C=I=1, M8/X8, D=DB=0, S=`01FF` and a nonzero fill in low RAM. It stops before "
              "the first scheduler instruction, with no simulated interrupts or substituted calls. "
              "The instruction listings linked below explain individual opcodes. The test compares "
              "every installed ROM copy and the ordered register writes to independently parsed records.", "",
              "All three parsers consume nine records and a terminator at bank `86` or `06`, "
              "offset `8000..8066`. Each control byte encodes the port count above bit 0 and "
              "one or two writes per address in bit 0. A little-endian port address precedes the "
              "payload. This yields 75 writes to 61 ports. Seven little-endian words at `8067..8074` "
              "supply initial stacks `013F..02BF` by `40`, stored at `0036 + 10h × slot`. "
              "The running S is `02FF`. Slot zero has both state and delay equal to one. "
              "The other six slots start inactive.", "",
              "| Listing | Scheduler | First task | P | DB | $4200 | IRQ masked by I |",
              "| --- | --- | --- | --- | --- | --- | --- |"]
    for r in data:
        g, s = r["game"], r["schedulerEntry"]
        slug = g.lower()
        lines.append(f"| [{g}](../native-code/{slug}/{slug}-boot-scheduler.md) | `{s['boundary']}` | "
                     f"`{s['firstTask']}` | `{s['status']}` | `{s['db']}` | `{s['interruptEnable']}` | "
                     f"{'yes' if s['irqMasked'] else 'no'} |")
    lines += ["", "X1 executes `CLI` at `80:8093` after storing `B1`. The other two still have I set. "
              "NMI is independent of I. X1 enables FastROM at `00:420D` and clears low WRAM in odd "
              "word pairs from `1F9F` through `0001`. The register parser has already exhausted `0000`. "
              "The corresponding even word loops clear `0000..1FDD` in X2 and `0000..1FE1` in X3. "
              "X3 then clears the word at `1FFE`, rewriting the zero bank of the last jump.", "",
              "## Vector resolution", "",
              "Each active 16-bit vector selects a bank-zero address. For an interrupt the following "
              "four bytes form a JML instruction. X1 fetches it directly in ROM. X2 and X3 install "
              "three templates from `06:8075..8080` in low RAM. The handler may itself reside in a "
              "second copy. The two source columns refer to the physical image. The hardware reset "
              "entry has no installed interrupt stub. Reserved words are retained only as metadata.", "",
              "| Game | Mode | Vector | Word at | Entry | Source file | JML destination | Handler file |",
              "| --- | --- | --- | --- | --- | --- | --- | --- |"]
    for r in data:
        for v in r["vectors"]:
            if v["kind"] == "reserved":
                continue
            lines.append(f"| {r['game']} | {v['mode']} | {v['kind']} | `{v['address']}` | `00:{v['word']}` | "
                         f"`{v['sourceOffset']}` | {v.get('jump', '—')} | {v.get('handlerOffset', '—')} |")
    lines += ["", "The table covers the installed state before later task writes. "
              "[X2 can redirect the IRQ](../native-code/x2/x2-service-7e23c0.md). "
              "A live WRAM fetch only counts in the [probe register](../cloud-reviews/follow-ups.md) "
              "when it still matches the source instruction. The fallback path is a loop, so a valid "
              "pointer does not imply that an exception recovers.", "",
              "## XSharp boundary and open evidence", "",
              "`MegaEDXCore/MegaEDX/SNESCore.cs` in `Init` tests the complement pair when choosing "
              "a header position. `MMXCore.cs` in `CheckROM` uses the title to select the game and "
              "also recognizes expanded layouts. Those gates alone do not distinguish an altered "
              "payload with an intact title and header. Research tools additionally require the "
              "exact SHA-1 revision. Keep these checks separate from runtime parity.", "",
              "The tests establish CPU-visible stores on this bounded path. They leave actual port "
              "side effects, the instant of the first interrupt, scheduler wake-up and whole-scene "
              "equivalence open. No console time or device responses are inferred.", ""]
    return "\n".join(lines)


def build(images):
    data = [describe(game, images[game]) for game in SCHEDULERS]
    return {"README.md": render(data),
            "cartridge.json": json.dumps(dict(schemaVersion=1, entries=data), indent=2) + "\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the tables and source receipts")
    args = parser.parse_args()
    asm.verify(build({game: asm.load_game(game) for game in SCHEDULERS}), DEST, args.write)
    print("Checked three cartridge headers, vector tables and reset paths.")
