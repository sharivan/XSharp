"""Verify 65C816 port transfer boundaries. Treat all payloads as opaque intervals."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from struct import unpack_from

import annotated_routines as asm
from native_probe import Probe
from native_resource_streams import advance, fragments

DEST = asm.ROOT / "docs/parity/native-port-transfers"


@dataclass(frozen=True)
class Profile:
    entry: int
    directory: int
    first: int
    db: int
    review: str


PROFILES = {
    "X1": Profile(0x8086C6, 0x898000, 0x80871B, 0x86, "x1-shared-8087a2"),
    "X2": Profile(0x00837B, 0x098000, 0x0083D0, 0x06, "x2-service-008457"),
    "X3": Profile(0x0083D5, 0x098000, 0x008435, 0x06, "x3-shared-0084ca"),
}


def target(image, directory, index):
    entry = directory + 3*index
    data = asm.read(image, entry, 3)
    bank = ((directory >> 16) + data[2]) & 255
    return bank << 16 | 0x8000 | int.from_bytes(data[:2], "little")


def envelope(image, start):
    """Walk headers only. The zero count also consumes its two address bytes."""
    rows = []
    bus = start
    for _ in range(128):
        pos = asm.offset(bus)
        if pos+4 > len(image):
            raise ValueError("Incomplete header")
        n, dest = unpack_from("<HH", image, pos)
        after = advance(bus, 4)
        rows.append(dict(header=asm.label(bus), fileOffset=f"{pos:06X}", count=n, target=f"{dest:04X}"))
        if not n:
            if len(rows) == 1:
                raise ValueError("No transfer before end marker")
            return rows, after
        if dest+n > 65536 or pos+4+n > len(image):
            raise ValueError("Out-of-bounds transfer")
        bus = advance(after, n)
    raise ValueError("No terminator within reader limit")


def catalogue(game, image):
    p = PROFILES[game]
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unexpected revision")
    if int.from_bytes(asm.read(image, p.entry+14, 3), "little") != p.directory:
        raise ValueError("Directory operand mismatch")
    root = asm.offset(p.directory)
    size = asm.offset(target(image, p.directory, 0))-root
    if size % 3 or not 3 <= size <= 768:
        raise ValueError("Invalid directory extent")
    slots, spans, holes = [], list(fragments(image, p.directory, size)), []
    owners = {}
    opaque = headers = crossings = 0
    for i in range(size//3):
        ptr = p.directory+3*i
        start = target(image, p.directory, i)
        pos = asm.offset(start)
        row = dict(id=f"{i:02X}", entry=asm.label(ptr), fileOffset=f"{root+3*i:06X}",
                   start=asm.label(start), startOffset=f"{pos:06X}")
        slots.append(row)
        if pos == root:
            continue
        if pos < root+size:
            raise ValueError("Directory overlap")
        if pos in owners:
            row["aliasOf"] = owners[pos]
            continue
        owners[pos] = row["id"]
        blocks, end = envelope(image, start)
        length = asm.offset(end)-pos
        portions = list(fragments(image, start, length))
        crossings += len(portions)-1
        spans.extend(portions)
        headers += 4*len(blocks)
        opaque += length-4*len(blocks)
        row.update(blocks=blocks, after=asm.label(end), extent=length)
    last = root+size
    filled = sorted((int(r["startOffset"], 16), r["extent"]) for r in slots if "blocks" in r)
    for pos, length in filled:
        if pos < last:
            raise ValueError("Duplicate or overlapping transfer")
        if pos > last:
            holes.append(dict(fileOffset=f"{last:06X}", size=pos-last))
        last = pos+length
    return dict(game=game, romSha1=asm.REVISIONS[game], uploader=asm.label(p.entry),
                directory=asm.label(p.directory), directoryBytes=size, streams=len(filled),
                headerBytes=headers, opaqueBytes=opaque, crossings=crossings,
                blocks=headers//4-len(filled), entries=slots, gaps=holes, spans=spans)


def locate(report, image, pos):
    """Return only transport metadata. Addresses in the destination space are not SNES PCs."""
    for slot in report["entries"]:
        relative = pos-int(slot["fileOffset"], 16)
        if 0 <= relative < 3:
            return dict(role="directory", selector=slot["id"], index=relative,
                        assigned="blocks" in slot or "aliasOf" in slot)
        for i, b in enumerate(slot.get("blocks", [])):
            relative = pos-int(b["fileOffset"], 16)
            if 0 <= relative < 4+b["count"]:
                role = "count" if relative < 2 else "destination" if relative < 4 else "opaque"
                return dict(role=role, selector=slot["id"], block=i, header=b["header"],
                            index=relative % 2 if relative < 4 else relative-4)
    raise ValueError("Outside the covered transfer metadata")


def control_fixture(image, report):
    """Place only the uploader, directory and headers in a sparse, zero-filled CPU fixture."""
    profile = PROFILES[report["game"]]
    result = bytearray(len(image))
    lo = asm.offset(profile.entry)
    hi = asm.offset(profile.first+0x86)+1
    result[lo:hi] = image[lo:hi]
    directory = asm.offset(profile.directory)
    end = directory+report["directoryBytes"]
    result[directory:end] = image[directory:end]
    for entry in report["entries"]:
        for block in entry.get("blocks", []):
            pos = int(block["fileOffset"], 16)
            result[pos:pos+4] = image[pos:pos+4]
    return bytes(result)


class TransferProbe(Probe):
    """Model immediate CPU port acknowledgements. Supply zero at both opaque load sites."""
    def __init__(self, fixture, p, index, command, *, delay=0):
        super().__init__(fixture, db=p.db, a=index, y=command)
        self.first = p.first
        self.expected = None
        self.zeroes = 0
        self.headers = []
        self.echo = 0
        self.delay = delay
        self.pending = 0
        self.put(0x7EFFFE, 0x27)

    def byte(self, addr):
        pc = self.trace[-1] if self.trace else None
        key = self._address(addr)
        if key == 0x2142:
            return 0x27
        if key in (0x2140, 0x2141):
            if self.m == 16:
                return 0xAA if key == 0x2140 else 0xBB
            if self.pending:
                self.pending -= 1
                return self.echo ^ 1
            return self.echo
        if key is None and pc in (self.first, self.first+16):
            if addr != self.expected:
                raise ValueError("Wrong source for transfer")
            self.zeroes += 1
            self.expected = advance(self.expected, 1)
            return 0
        if key is None and pc in (self.first+0x35, self.first+0x40,
                                  self.first+0x4C, self.first+0x57):
            if addr != self.expected:
                raise ValueError("Wrong header address")
            if pc == self.first+0x35:
                self.headers.append(addr)
            self.expected = advance(self.expected, 1)
        return super().byte(addr)

    def _write(self, addr, value, bits):
        if self._address(addr) == 0x2140:
            self.echo = value & 255
            self.pending = self.delay
        super()._write(addr, value, bits)


def probe(fixture, report, index, *, command=0xF9, delay=0):
    game = report["game"]
    p = PROFILES[game]
    item = report["entries"][index]
    if "aliasOf" in item:
        item = report["entries"][int(item["aliasOf"], 16)]
    if "blocks" not in item:
        raise ValueError("Directory self-reference")
    cpu = TransferProbe(fixture, p, index, command, delay=delay)
    cpu.expected = asm.address(item["start"].replace(":", ""))
    blocks = item["blocks"]
    count = sum(b["count"] for b in blocks)
    cpu.run(p.entry, limit=(24+delay*3)*(count+8*len(blocks))+300)
    if ([asm.label(a) for a in cpu.headers] != [b["header"] for b in blocks] or
            asm.label(cpu.expected) != item["after"] or cpu.zeroes != count):
        raise ValueError("Transfer boundaries disagree")
    actual = [(a & 65535, v) for a, v in cpu.writes if 0x2140 <= (a & 65535) <= 0x2143]
    expected = [(0x2140, command)] if index else []
    token = 0xCC
    for b in blocks:
        dest = int(b["target"], 16)
        n = b["count"]
        expected.extend([(0x2143, dest >> 8), (0x2142, dest & 255),
                         (0x2141, int(n != 0)), (0x2140, token)])
        for i in range(n):
            expected.extend([(0x2140, i & 255), (0x2141, 0)])
        token = (n+3) & 255
        if not token:
            token = 4
    if actual != expected or (cpu.m, cpu.ix, cpu.byte(0x7EFFFE)) != (8, 8, 1):
        raise ValueError(f"{game} {index:02X} control mismatch")
    return cpu


def render_game(d):
    game = d["game"]
    profile = PROFILES[game]
    lines = [
        f"# {game} transfer directory and bounds", "",
        f"Image `{d['romSha1']}`. The [commented uploader](../native-code/{game.lower()}/"
        f"{profile.review}.md) starts at `{d['uploader']}`, file `{asm.offset(profile.entry):06X}`. "
        f"The directory at `{d['directory']}` is indexed by three times the selector. "
        "Each address is hexadecimal. Sizes count bytes in decimal.", "",
        "The [JSON companion]("+game.lower()+".json) records each header position, count and "
        "destination, the exclusive source end, and bank-local source digests. The last two "
        "bytes of a zero-length header still reach the ports. No payload is exported.", "",
        "| Selector | Pointer | File | First header | File | Data blocks | Opaque bytes | "
        "Last destination or status |",
        "| --- | --- | --- | --- | --- | ---: | ---: | --- |",
    ]
    for s in d["entries"]:
        prefix = f"| `{s['id']}` | `{s['entry']}` | `{s['fileOffset']}` |"
        if "aliasOf" in s:
            lines.append(f"{prefix} `{s['start']}` | `{s['startOffset']}` | | | Same as `{s['aliasOf']}` |")
        elif "blocks" in s:
            rows = s["blocks"]
            n = sum(b["count"] for b in rows)
            lines.append(f"{prefix} `{s['start']}` | `{s['startOffset']}` | {len(rows)-1} | "
                         f"{n:,} | `{rows[-1]['target']}` |")
        else:
            lines.append(f"{prefix} | | | | Points to directory |")
    holes = ", ".join("`"+r["fileOffset"]+"`" for r in d["gaps"])
    lines.extend(["", "## Unconsumed positions", "",
                  f"One byte separates adjacent ranges at each of these file offsets. "
                  f"The transfer ledger does not claim them. Their purpose is unknown.", "", holes, ""])
    return "\n".join(lines)


def documents(reports):
    lines = [
        "# CPU transfer framing at $2140 through $2143", "",
        "This study follows the 65C816 uploader from a selector to the terminal header. It covers "
        "directory words, source bounds, counters and CPU-visible port traffic. The contents of all "
        "transfers remain opaque. No receiving processor, playback, timing or device state is modeled.", "",
        "| Game | Slots | Assigned | Distinct | Blocks | Directory | Headers | Opaque | "
        "Bank crossings | Excluded gaps |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    files = {}
    for g, d in reports.items():
        k = g.lower()
        assigned = sum("blocks" in r or "aliasOf" in r for r in d["entries"])
        lines.append(f"| [{g}]({k}.md) | {len(d['entries'])} | {assigned} | {d['streams']} | "
                     f"{d['blocks']} | {d['directoryBytes']} | {d['headerBytes']} | "
                     f"{d['opaqueBytes']:,} | {d['crossings']} | {sum(v['size'] for v in d['gaps'])} |")
        files[k+".md"] = render_game(d)
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
    lines += [
        "", "## Source and limits", "",
        "The first pointer supplies the inferred end of the three-byte table. All other assigned starts "
        "follow it. Directory self-references are excluded, since their destination is the table itself. "
        "The uploader lacks this bounds check. A listed slot establishes a structural candidate. "
        "Its use in a scene needs a caller. On X3, 2B shares 2A and 32 shares 28. Aliases receive "
        "independent CPU tests and contribute one physical interval per distinct start.", "",
        "The low 15 bits of the first word initialize Y. The third byte adds to the table bank in M8. "
        "The pointer at direct-page 10 has low word 8000h. Each increment that turns Y negative "
        "resets it to zero and increments the bank. The directory and each distinct transfer have "
        "bank-local digests, split at FFFFh. Gaps remain outside these spans.", "",
        "## Observed contract", "",
        "Enter in native mode with M8, X8, decimal clear, D zero, A as selector and Y as command. "
        "Tests set DB to 86h on X1 and 06h on X2/X3. A zero selector skips queue clearing and "
        "command submission. For a nonzero selector, a matching 2142h and 7E:FFFE permits the "
        "command. X3 accepts F9h or FAh here and diverts other commands to 00:80F5. A word read "
        "of BBAAh at 2140h starts the transfer with token CCh.", "",
        "Each little-endian header supplies a count in X16 and a destination word. The uploader "
        "writes its high byte first to 2143h, then its low byte to 2142h. CPX #0001 supplies carry "
        "to ROL. The resulting byte goes to 2141h and ADC #7F sets V on a nonzero count. PLA "
        "and the token comparison preserve V, so BVS enters the data path only for nonzero X. "
        "The zero-count path still publishes the destination, waits for the echoed token, "
        "sets M8 and X8, stores 01h to 7E:FFFE and returns via RTS.", "",
        "A word store at 2140h combines a modulo-256 sequence and one opaque byte. The first "
        "sequence is zero. A successful CMP leaves carry set at the last byte. ADC #03 therefore "
        "advances that sequence by four. A zero result takes the branch and adds four again. "
        "Delayed acknowledgements repeat the wait without advancing the source again.", "",
        "## XSharp and tests", "",
        "`AudioExtractor/AudioRom.cs`, method `ReadBank`, follows the same nonempty headers on the "
        "assigned slots. The managed list omits the last zero-count header, including its destination. "
        "It cannot provide the final pair of port writes on its own. Its bounds guard also permits "
        "directory indices beyond the inferred slot count when the file still has space. Verify the "
        "selector separately before using metadata in an editor.", "",
        "Run `python -B tools/parity/native_port_transfers.py` to verify structure. Add `--write` to "
        "regenerate. With `--execute-all` the probes use only the reviewed uploader, directory and "
        "headers in a zero-filled fixture. Each opaque load returns zero and checks its address. "
        "The harness checks every sequence, header and termination against the structural scan. "
        "It supplies readiness and echoes explicitly. These synthetic probes stay outside the "
        "[original image execution counts](../cloud-reviews/execution.md).", "",
        "`--compare-managed` includes those probes, builds the checkout’s reader with .NET 9 and "
        "compares each nonempty header. The reader receives only control fields and zeros. The "
        "unused core dependency throws if called. Neither route runs a sound processor.", "",
    ]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true", help="Check every assigned slot with zero payloads")
    parser.add_argument("--compare-managed", action="store_true", help="Also test the .NET 9 header reader")
    parser.add_argument("--write", action="store_true", help="Regenerate metadata")
    args = parser.parse_args()
    images = {g: asm.load_game(g) for g in PROFILES}
    reports = {g: catalogue(g, image) for g, image in images.items()}
    if args.execute_all or args.compare_managed:
        fixtures = {g: control_fixture(images[g], d) for g, d in reports.items()}
        for g, d in reports.items():
            for i, r in enumerate(d["entries"]):
                if "blocks" in r or "aliasOf" in r:
                    probe(fixtures[g], d, i)
        if args.compare_managed:
            from native_port_comparison import compare
            compare(reports, fixtures)
    asm.verify(documents(reports), DEST, args.write)
    print("Checked the 65C816 transfer directories in all three USA revisions.")


if __name__ == "__main__":
    main()
