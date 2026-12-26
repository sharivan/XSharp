"""Follow X2/X3 CX4 input directory selectors to command writes and bounded ROM records."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1, sha256
import json

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe


DEST = asm.ROOT/"docs/parity/native-cx4-inputs"


@dataclass(frozen=True)
class Profile:
    base: int
    size: int
    consume: int
    command: int
    producer_note: str


PROFILES = {
    "X2": Profile(0x28E000, 5, 0x08E48E, 0x7E2680, "x2-shared-04cb8e"),
    "X3": Profile(0x08E000, 11, 0x04DA7E, 0x7E26A0, "x3-shared-05a216"),
}


@dataclass(frozen=True)
class Source:
    label: str
    producer: int
    headers: tuple[int, ...]
    start: int = 0
    stop: int = 0
    raw: int | None = None
    end: int = 0


SOURCES = {
    "X2": (
        Source("Chop Register", 0x298534, (0,), end=0x29857E),
        Source("Actor 5E", 0x2AD939, (4, 8), 0x2AD162, 0x2AD176),
        Source("Actor 6D", 0x04CB8E, (16, 12)),
    ),
    "X3": (
        Source("Actor 60", 0x05A216, (0, 4), 0x05A018, 0x05A02C),
        Source("Actor 4F", 0x3CC3C9, (8,), 0x3CBF7C, 0x3CBF86),
        *(Source("Actor 10", 0x07B641, (header,), 0x07B4CC, 0x07B4DD, stage)
          for stage, header in enumerate((16, 36, 32, 12, 20, 24, 40, 28), 1)),
    ),
}


def inspect_stream(image, start, count):
    """Only report structure. No point coordinates, segment lists or rendered data leave the parser."""
    if not 1 <= count <= 255:
        raise ValueError("Invalid CX4 record count")
    raw = asm.read(image, start, count*5)
    bank = start & 0xFF0000
    points = set()
    reused = 0
    for pos in range(0, len(raw), 5):
        a = int.from_bytes(raw[pos:pos+2], "big")
        b = int.from_bytes(raw[pos+2:pos+4], "big")
        if a == 0xFFFF:
            if not pos:
                raise ValueError("No preceding segment")
            reused += 1
        else:
            points.add(bank | a)
        points.add(bank | b)
    low = min(points)
    if any((p-low) % 6 for p in points):
        raise ValueError("Misaligned CX4 point reference")
    for p in points:
        asm.read(image, p, 6)
    # Check whether two lists are byte-identical once near pointers are rebased.
    h = sha256()
    for pos in range(0, len(raw), 5):
        for k in (pos, pos+2):
            addr = int.from_bytes(raw[k:k+2], "big")
            h.update((0xFFFF if addr == 0xFFFF else (bank | addr)-low).to_bytes(2, "big"))
        h.update(raw[pos+4:pos+5])
    for p in sorted(points):
        h.update(asm.read(image, p, 6))
    return points, dict(source=asm.label(start), fileOffset=f"{asm.offset(start):06X}",
                        records=count, continuationMarkers=reused, distinctPoints=len(points),
                        attributeCount=len(set(raw[4::5])), normalizedSha256=h.hexdigest())


def parse(image, p):
    data, points, occupied = [], Counter(), []
    reserved = set()

    def claim(addr, size):
        block = range(addr, addr+size)
        if not reserved.isdisjoint(block):
            raise ValueError(f"CX4 regions overlap at {asm.label(addr)}")
        reserved.update(block)
        occupied.append((addr, size))

    claim(p.base, 4*p.size)
    for index in range(p.size):
        head = p.base+4*index
        addr = (p.base & 0xFF0000) | word(image, head)
        length, high = asm.read(image, head+2, 2)
        if high or addr < p.base+4*p.size:
            raise ValueError(f"Unexpected directory word at {asm.label(head)}")
        selected, record = inspect_stream(image, addr, length)
        claim(addr, length*5)
        points.update(selected)
        data.append(dict(header=4*index, entry=asm.label(head), **record))
    for addr in sorted(points):
        claim(addr, 6)
    spans = intervals(image, occupied)
    if len(reserved) != sum(row["length"] for row in spans):
        raise ValueError("CX4 input union mismatch")
    gaps = [dict(address=asm.label(k+1), length=v-k-1)
            for k, v in zip(sorted(reserved), sorted(reserved)[1:]) if v > k+1]
    return dict(directory=asm.label(p.base), fileOffset=f"{asm.offset(p.base):06X}",
                entries=data, distinctPoints=len(points), sharedPoints=sum(n > 1 for n in points.values()),
                directoryBytes=4*p.size, listBytes=sum(5*e["records"] for e in data),
                pointBytes=len(points)*6, uniqueBytes=len(reserved), unreferenced=gaps, spans=spans)


def catalogue(game, image):
    if game not in PROFILES or sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Expected X2 or X3 USA cartridge")
    return dict(game=game, romSha1=asm.REVISIONS[game], **parse(image, PROFILES[game]))


def locate(report, image, position):
    i = position - int(report["fileOffset"], 16)
    if 0 <= i < report["directoryBytes"]:
        slot, field = divmod(i, 4)
        entry = report["entries"][slot]
        return dict(kind=("sourceLow", "sourceHigh", "recordCount", "zero")[field],
                    header=slot*4, target=entry["source"])
    users = []
    for entry in report["entries"]:
        start = int(entry["fileOffset"], 16)
        rel = position-start
        if 0 <= rel < entry["records"]*5:
            line, field = divmod(rel, 5)
            name = ("firstHigh", "firstLow", "secondHigh", "secondLow", "attribute")[field]
            return dict(kind=name, header=entry["header"], index=line)
        points, _ = inspect_stream(image, snes(entry["source"]), entry["records"])
        for addr in points:
            if 0 <= position-asm.offset(addr) < 6:
                users.append(entry["header"])
                offset = position-asm.offset(addr)
    if users:
        return dict(kind="point", offset=offset, headers=users)
    raise ValueError("No CX4 reference to this byte")


def publish(image, source):
    d = 0x0D58 if source.raw is not None else 0x0D18
    cpu = Probe(image, d=d, db=6)
    if source.raw is not None:
        cpu.put(0x0D4F, source.raw)
    if source.start:
        cpu.run(source.start, stop=(source.stop,))
    cpu.put(0x1E28+8*len(source.headers), 0xCD)
    cpu.run(source.producer, stop=(source.end,) if source.end else ())
    if (cpu.byte(0x1F69) != 8*len(source.headers) or
            tuple(cpu.byte(0x1E28+8*j) for j in range(len(source.headers))) != source.headers):
        raise ValueError(f"Unexpected published rows at {asm.label(source.producer)}")
    return cpu


def consume(cpu, p):
    calls = []

    def command(c):
        # Read the CPU write log. The probe deliberately has no model for these device reads.
        saved = dict(c.writes)
        source = sum(saved[0x067F80+k] << (8*k) for k in range(4))
        calls.append((c.a & 255, c.x, c.y, c.m, c.ix, asm.label(source),
                      saved[0x066295], saved[0x066296]))

    cpu.d = 0
    cpu.run(p.consume, hooks={p.command: command, p.command+6: command})
    if (cpu.byte(0x1F69), cpu.byte(0x1F67), cpu.m, cpu.ix) != (0, 1, 8, 8):
        raise ValueError("Unexpected CX4 queue retirement")
    return calls


def exercise(image, report):
    game = report["game"]
    p = PROFILES[game]
    rows = []
    for source in SOURCES[game]:
        cpu = publish(image, source)
        calls = consume(cpu, p)
        if len(calls) != len(source.headers)+1 or calls[-1][:5] != (2, 0, 8*len(source.headers), 8, 8):
            raise ValueError("Expected one final CPU service")
        for k, header in enumerate(source.headers):
            ref = report["entries"][header//4]
            high = (source.headers+(0xCD,))[k+1]
            if calls[k] != (8, 1, int(k == 0), 8, 8, ref["source"], ref["records"], high):
                raise ValueError(f"Source or count mismatch at header {header}")
            rows.append(dict(label=source.label, raw=source.raw, producer=asm.label(source.producer),
                             initializer=asm.label(source.start) if source.start else None,
                             header=header, source=ref["source"], count=ref["records"],
                             index=k, nextByte=high))
    if sorted(r["header"] for r in rows) != list(range(0, p.size*4, 4)):
        raise ValueError("Incomplete directory coverage")
    return rows



def documents(images, catalogues):
    lines = [
        "# CX4 command 08 input directories", "",
        "The X2 and X3 CPU paths select 16 directory rows in all. Each row links a near pointer "
        "to a byte count. The cartridge probes check the CPU writes and argument order. The "
        "structural analysis checks the lists and references in place. It does not export point "
        "values or segment sequences, execute the device command, draw a frame or time a DMA.", "",
        "| Game | Directory | File | Entries | Directory bytes | List bytes | Referenced point bytes | Shared points | Unique bytes |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, d in catalogues.items():
        lines.append(f"| [{game}]({game.lower()}.json) | `{d['directory']}` | `{d['fileOffset']}` | "
                     f"{len(d['entries'])} | {d['directoryBytes']:,} | {d['listBytes']:,} | "
                     f"{d['pointBytes']:,} | {d['sharedPoints']} | {d['uniqueBytes']:,} |")
    lines += ["", "## CPU contract", "",
              "The producer writes one or two records at `$1E28`. Each is eight bytes long, starting "
              "with the directory displacement followed by three channels, a two-byte parameter, "
              "a constant and a live count. `$1F69` increases by eight per record. Producer rows are "
              "published at fixed destinations. Each trial begins with an empty queue, DBR 06 and "
              "eight-bit registers. D is 0D58 for actor 10 and 0D18 otherwise. Contact, placement, "
              "scheduler and rendering paths are outside the trial.", "",
              "With D zero the consumer uses byte indexes even during REP #20. The selected little-endian "
              "word goes to `$7F80` and the fixed bank to `$7F82`. The word at offset seven writes "
              "the count and the following byte to `$6295..96`. That high byte is the next header or an "
              "untouched sentinel (CD here). Command 08 uses X=1 and Y=1 on the first row, Y=0 thereafter. "
              "The closing call at the service plus six uses A=2, X=0 and Y equal to the queue size. "
              "The CPU then clears `$1F69` and increments `$1F67`. Both relocated calls are intercepted. "
              "An additional test changes the live count before consumption to distinguish the two "
              "sources of data.", "",
              "The separate [HG51B command study](../native-cx4-programs/segments.md) runs the "
              "relocated service and verifies the count, continuation markers, point fetches "
              "and low attribute bits on all sixteen lists. It also checks a change to the "
              "adjacent byte at `$6296` for each submission.", "",
              "## List layout", "",
              "These inputs are consistent with five-byte segment records. The first two words are "
              "big-endian near references in the selected bank. FFFF occurs only at the first endpoint "
              "after the first record, consistent with continuing the preceding segment. The fifth "
              "byte is an attribute. Its visible effect is unverified. Non-sentinel references point "
              "to six-byte records and may be shared. All ranges below exclude unreferenced bytes. "
              "The final byte of each directory row is zero. The tested producers read only the "
              "preceding count byte.", ""]
    per_game = {}
    for game, p in PROFILES.items():
        d = catalogues[game]
        calls = exercise(images[game], d)
        per_game[game] = calls
        lines += [f"## {game}", "",
                  f"[Consumer {asm.label(p.consume)}](../native-code/{game.lower()}/{p.producer_note}.md) "
                  f"calls `{asm.label(p.command)}`. The initializer column identifies an isolated seed fragment "
                  "executed before the producer. A dash means the producer loads the count itself.", ""]
        if game == "X3":
            lines += ["[Actor 10](../native-code/x3/x3-actor-10.md) uses the same saved index at "
                      "07:B4CC and 07:B641. With DBR 06, raw values 1 through 8 at `$0D4F` index the "
                      "map starting at 06:BD82 and select eight distinct rows. Their source count is "
                      "copied via `$0882..83`. [Actor 4F](../native-code/x3/x3-actor-4f.md) uses "
                      "a fixed displacement of eight. These results establish the consumer for both "
                      "publications under the indicated bank assumption. The test does not exhaust "
                      "all routes to that bank or all possible saved indexes.", ""]
        lines += ["| Producer | Raw | Initializer | Writer | Header | Source | File | Count | FFFF | Unique points | $6296 |",
                  "| --- | --- | --- | --- | --- | --- | --- | ---: | ---: | ---: | --- |"]
        for row in calls:
            item = d["entries"][row["header"]//4]
            lines.append(f"| {row['label']} | {row['raw'] or '–'} | {row['initializer'] or '–'} | "
                         f"`{row['producer']}` | `{row['header']:02X}` | `{row['source']}` | "
                         f"`{item['fileOffset']}` | {row['count']} | {item['continuationMarkers']} | "
                         f"{item['distinctPoints']} | `{row['nextByte']:02X}` |")
        missing = ", ".join(f"`{r['address']}` ({r['length']})" for r in d["unreferenced"])
        lines += ["", f"Unreferenced bytes within the envelope begin at {missing}.", ""]
    shared = [(r["header"], t["header"]) for r in catalogues["X2"]["entries"] for t in catalogues["X3"]["entries"]
              if r["normalizedSha256"] == t["normalizedSha256"]]
    if shared != [(4, 0), (8, 4)]:
        raise ValueError("Unexpected set of identical input streams")
    lines += ["## Cross-game checks", "",
              "After subtracting the minimum point address in each list, X2 headers 04 and 08 match "
              "X3 headers 00 and 04 respectively. The comparison hashes the rebased records, including "
              "sentinels and attributes, followed by the referenced six-byte records in ascending "
              "address order. These are the two rows of actors 5E and 60. This proves reuse of input "
              "data under relocation. Runtime channels, scale, visibility and pixels can still differ. "
              "X1 has no CX4 in the [cartridge inventory](../native-cartridge/README.md).", "",
              "Run `python -B tools/parity/native_cx4_inputs.py` with the X2 and X3 USA revisions. "
              "Add `--write` to regenerate the address inventories, [CPU calls](calls.json) and this report. "
              "A lookup by physical offset identifies the field and every header that references a "
              "shared point.", ""]
    return {"README.md": "\n".join(lines), "calls.json": json.dumps(per_game, indent=2)+"\n",
            **{g.lower()+".json": json.dumps(r, indent=2)+"\n" for g, r in catalogues.items()}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    images = {g: asm.load_game(g) for g in PROFILES}
    data = {g: catalogue(g, img) for g, img in images.items()}
    asm.verify(documents(images, data), DEST, parser.parse_args().write)
    for g, d in data.items():
        print(g, len(d["entries"]), "directory entries", d["uniqueBytes"], "distinct referenced bytes")


if __name__ == "__main__":
    main()
