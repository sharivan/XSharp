"""Observe X2 palette sources, WRAM staging and the next shared upload request."""
import argparse
from hashlib import sha1, sha256
import json
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
from native_probe import Probe, M, X


DEST = asm.ROOT / "docs/parity/native-x2-palette-requests"
LEVEL = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel"
SUN = 0x1D18
ROLE_8, ROLE_10 = 0xD58, 0xD98
PROGRAM = "animations/gator-sunset.json"
PAUSES = {4800: (1, 16), 4801: (0, 0x80), 4803: (1, 16), 4804: (0, 0)}
READERS = {0x04DE08: 0x04DE0C, 0x2FFDB6: 0x2FFDB8}


def require(value, why):
    if not value:
        raise ValueError(why)


class Observer(Probe):
    """Track effective ROM reads, then the low and high bytes of each actual WRAM store."""

    def __init__(self, image):
        if sha1(image).hexdigest() != asm.REVISIONS["X2"]:
            raise ValueError("Expected the approved X2 USA cartridge")
        super().__init__(image, db=6)
        self.active_reader = None
        self.run(0x801A, stop=(0x8047,), limit=4000)
        require((self.pc, self.m, self.ix, self.db, self.s) == (0x8047, 8, 8, 6, 0x1FF),
                "Unexpected reset copy")
        self.put(0x9FF, 16)

    def byte(self, addr):
        value = super().byte(addr)
        if (self.active_reader is not None and addr >> 16 == 5 and self.trace
                and self.trace[-1] == self.active_reader):
            self.sources.append(addr)
        return value

    def _write(self, addr, value, bits):
        if self.active_reader is not None and self.trace and self.trace[-1] == READERS[self.active_reader]:
            require(bits == 16 and addr >> 16 == 6, "Unexpected staging width or bank")
            self.stores.append(addr & 0xFFFF)
        super()._write(addr, value, bits)

    def visit(self, slot, entry, reader, limit=1000):
        self.d = slot
        self.p |= M | X
        self.x &= 255
        self.y &= 255
        self.active_reader = reader
        self.sources, self.stores = [], []
        try:
            self.run(entry, limit=limit)
        finally:
            self.active_reader = None
        require((self.db, self.d, self.m, self.ix, self.s) == (6, slot, 8, 8, 0x1FF),
                "Actor changed the observation boundary")

    def receipt(self, entry, target, count, descending=False):
        order = list(range(0, count, 2))
        if descending:
            order.reverse()
        require(self.sources == [entry+i+j for i in order for j in range(2)]
                and self.stores == [target+i for i in order], "Unexpected source or destination order")
        data = bytes(self.byte(target+i) for i in range(count))
        require(data == asm.read(self.image, entry, count), "Staged bytes disagree with cartridge")
        return dict(address=asm.label(entry), fileOffset=f"{asm.offset(entry):06X}",
                    length=count, sha256=sha256(data).hexdigest())

    def upload(self):
        """Run the relocated routine until the common exit of the palette branches."""
        before = (self.byte(0xA1), self.byte(0xA2))
        self.d = 0
        self.run(0x7E2043, stop=(0x7E20BB,))
        require((self.m, self.ix, self.db, self.s) == (8, 16, 6, 0x1FF), "Unexpected upload state")
        ports, requests = {}, []
        for addr, value in self.writes:
            addr &= 0xFFFF
            ports[addr] = value
            if addr == 0x420B:
                require(value == 1 and not ports[0x4300], "Channel zero must use mode zero")
                requests.append((ports[0x4301], ports[0x4302] | ports[0x4303] << 8 | ports[0x4304] << 16,
                                 ports[0x4305] | ports[0x4306] << 8, ports.get(0x2121)))
        require(requests[0][:3] == (4, 0x6000, 544), "Expected OAM before palette")
        palette = requests[1:]
        expected = [(0x22, 0x300, 512, 0)] if before[0] else [(0x22, 0x420, 96, 144)] if before[1] else []
        require(palette == expected, f"Unexpected palette DMA requests {palette}")
        require(self.word(0xA1) == 0, "Request was not acknowledged")
        return before, palette


def markers(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[8][2]
    return [(i, e) for i, e in enumerate(events) if e.kind == 2 and e.selector == 0x12]


def start(p, event, slot=SUN):
    for offset, value, size in ((0, 1, 1), (5, event.x, 2), (8, event.y, 2),
                                (10, event.selector, 1), (11, event.parameter, 1)):
        p.put(slot+offset, value, size)
    p.visit(slot, 0x80F8D0, 0x04DE08)
    require((p.pc, p.word(slot), p.word(slot+4), p.byte(slot+6), p.sources, p.stores)
            == (0x80F8D4, 0x0101, 4800, event.parameter, [], []), "Unexpected initialization")


def sunset(image, event, pauses=False):
    """Return every timed copy and the first two terminal reads, retaining the entire countdown."""
    p = Observer(image)
    start(p, event)
    frames, terminal = [], []
    for t in range(1, 19000):
        hold, hp = PAUSES.get(t, (0, 16)) if pauses else (0, 16)
        p.put(0x1F2C, hold)
        p.put(0x9FF, hp)
        left, cursor = p.word(SUN+4), p.byte(SUN+6)
        p.visit(SUN, 0x80F8D0, 0x04DE08)
        require(p.pc == 0x80F8D4, "Wrong return from the sunset veneer")
        if hold or not hp & 127 or left:
            decrement = int(not hold and bool(hp & 127))
            require(p.word(SUN+4) == left-decrement and p.byte(SUN+6) == cursor
                    and 0x04DDEF not in p.trace and not p.sources and not p.stores and not p.byte(0xA1),
                    "An ineligible or counting visit read a frame")
            continue
        directory = 0x06F1A0 + cursor
        offset = int.from_bytes(asm.read(image, directory, 2), "little")
        require(0x04DDEF in p.trace and cursor % 2 == 0, "Unexpected directory lookup")
        if offset & 0x8000:
            require(not p.sources and not p.stores and not p.byte(0xA1) and p.word(SUN+4) == 0
                    and p.byte(SUN+6) == cursor and 0x04DE01 not in p.trace, "Unexpected terminal write")
            terminal.append(t)
            if len(terminal) == 2:
                return frames, terminal
            continue
        require(p.word(SUN+4) == 1200 and p.byte(SUN+6) == cursor+2 and 0x04DE01 in p.trace,
                "Timer or cursor moved at the wrong time")
        source = 0x05B100 + offset
        span = p.receipt(source, 0x3A0, 64)
        require(p.upload()[0] == (1, 0), "Expected one ordinary palette request")
        frames.append(dict(visit=t, frame=cursor//2, directory=asm.label(directory), source=span))
    raise ValueError("Did not reach a stationary terminator")



def scene(image):
    """Admit both late scene roles through the controller setup from the previous study."""
    p = Observer(image)
    for address, value, size in ((0xD18, 0x0100, 2), (0xD2, 0x0202, 2), (0xD4, 0x0802, 2),
                                 (0x1FAD, 3, 1), (0x1FB4, 5, 1), (0x9CC, 1, 1), (0x7FE20D, 0xE1, 1)):
        p.put(address, value, size)
    p.run(0xA250, stop=(0xA3C2,), limit=1600)
    require((p.word(ROLE_8+10), p.word(ROLE_10+10), p.trace.count(0xA6CF)) == (0x086B, 0x0A6B, 2),
            "Did not create both palette roles")
    return p


def roles(image):
    """Advance both slots before asking the original NMI service to consume their shared request."""
    p = scene(image)
    calls, singles, together = [], [], []
    for t in range(1, 2501):
        current = []
        for slot in (ROLE_8, ROLE_10):
            if not p.word(slot):
                continue
            group, frame = p.byte(slot+53), p.byte(slot+54)
            before = p.byte(0xA1)
            p.visit(slot, 0xD211, 0x2FFDB6)
            if not p.sources:
                require(not p.stores and p.byte(0xA1) == before, "Unexpected write outside the copy")
                continue
            if slot == ROLE_8:
                ptr = 0x06DCA8 + 2*group
                base = 0x050000 | int.from_bytes(asm.read(image, ptr, 2), "little")
                source, dest, size = base+32*frame, 0x380, 32
                require(0x2FFD7A in p.trace and group < 4 and frame < (4 if group == 3 else 8),
                        "Unverified role-eight frame")
            else:
                source, dest, size = 0x05FEB8+16*frame, 0x342, 16
                require(0x2FFB24 in p.trace and frame < 8, "Unverified role-ten frame")
            require(p.byte(0xA1) == 1 and 0x2FFDC6 in p.trace, "Unexpected request value")
            current.append(dict(visit=t, role=8 if slot == ROLE_8 else 10,
                                group=group, frame=frame, before=before, after=p.byte(0xA1),
                                dest=asm.label(dest), source=p.receipt(source, dest, size, True)))
        if current:
            for row in current:
                region = row["source"]
                address = int(row["dest"].replace(":", ""), 16)
                block = bytes(p.byte(address+i) for i in range(region["length"]))
                require(sha256(block).hexdigest() == region["sha256"], "Staged bytes lost before publication")
            require(p.upload()[0] == (1, 0), "Expected a single shared request")
            (together if len(current) == 2 else singles).append(t)
            calls.extend(current)
            if sum(r["role"] == 8 for r in calls) == 35:
                return calls, singles, together
        if p.word(ROLE_10) == 0:
            require(t >= 556, "Role ten retired early")
    raise ValueError("Missing role-eight visit")


def conformance(image):
    """Return the three branches of the DMA selector with supplied requests."""
    p = Observer(image)
    for full, part in ((0, 0), (0, 1), (1, 0), (1, 1), (255, 1)):
        p.put(0xA1, full)
        p.put(0xA2, part)
        yield p.upload()



def packaged(image, events, early):
    """Compare the original frames privately. Export addresses, lengths and digests only."""
    with ZipFile(LEVEL) as level:
        data = json.loads(level.read(PROGRAM))
        rows = json.loads(level.read("entities/entities.json"))
    props = [r["Properties"] for r in rows if r["ClassName"] == "env_palette_animation"
             and r["Properties"].get("Program") == PROGRAM]
    markers_in_level = sorted((int(v["origin"]["x"]), int(v["origin"]["y"]), v["StartFrame"],
                               v["InitialDelay"]) for v in props)
    require(markers_in_level == sorted((e.x, e.y, e.parameter//2, 4800) for _, e in events)
            and all(e.parameter in (0, 8) for _, e in events), "Changed program admission")
    require((data["FirstColor"], data["LoopFrame"]) == (80, -1)
            and len(early) == len(data["Frames"]), "Unexpected sunset program")
    for row, frame in zip(early, data["Frames"], strict=True):
        src = row["source"]
        colors = b"".join(word.to_bytes(2, "little") for word in frame["Colors"])
        offset = int(src["fileOffset"], 16)
        require(frame["Duration"] == 1201 and len(colors) == src["length"]
                and image[offset:offset+len(colors)] == colors, "Frame contents or duration changed")
    return [dict(index=i, placement=asm.label(e.address), x=e.x, y=e.y, firstFrame=e.parameter//2)
            for i, e in events]


def collect(image):
    events = markers(image)
    require([i for i, _ in events] == [1, 56, 102, 114, 135], "Unexpected sunset markers")
    early, end = sunset(image, events[0][1])
    late, end_late = sunset(image, events[-1][1])
    held, end_hold = sunset(image, events[0][1], True)
    level = packaged(image, events, early)
    for extra, sequence, tick in ((4, held, end_hold), (-4*1201, late, end_late)):
        require([dict(row, visit=row["visit"]+extra) for row in early[len(early)-len(sequence):]] == sequence
                and [v+extra for v in end] == tick, "Different frame sequence")
    emitted, singles, joint = roles(image)
    ranges = {}
    for row in (*early, *emitted):
        record = row["source"]
        earlier = ranges.setdefault(record["address"], record)
        require(earlier == record, "One address gave two different observations")
    occupied = set()
    for row in ranges.values():
        offset = int(row["fileOffset"], 16)
        interval = set(range(offset, offset+row["length"]))
        require(occupied.isdisjoint(interval), "Unexpected partial overlap")
        occupied.update(interval)
    return dict(game="X2", romSha1=asm.REVISIONS["X2"], distinctBytes=len(occupied),
                ranges=[ranges[k] for k in sorted(ranges)], sunsetMarkers=level,
                sunset=[dict(frame=row["frame"], visit=row["visit"], directory=row["directory"],
                             source=row["source"]["address"]) for row in early],
                late=[row["visit"] for row in late], paused=[row["visit"] for row in held],
                terminal=dict(early=end, late=end_late, paused=end_hold),
                scene=[dict(row, source=row["source"]["address"]) for row in emitted],
                singleUploads=singles, combinedUploads=joint,
                dma=[dict(full=f, partial=p, transfers=[list(item) for item in data])
                     for (f, p), data in conformance(image)])


def documents(data):
    ranges = {r["address"]: r for r in data["ranges"]}
    lines = [
        "# X2 palette updates that share an upload",
        "",
        f"On the X2 USA image `{data['romSha1']}`, {len(ranges)} distinct reads account for "
        f"{data['distinctBytes']:,} source bytes before overlap with other studies. The "
        "[receipts](x2.json) contain addresses and SHA-256 hashes. Only reads reached in the "
        "two trials below contribute bytes. No palette entries are distributed.",
        "",
        "## Wheel Gator sunset",
        "",
        "Use [the selector $12 veneer](../native-code/x2/x2-event-12.md) at `$80:F8D0` "
        "(file `$0078D0`) and `$04:DDB0` (file `$025DB0`). D=$1D18, DBR=$06, "
        "A8 and X8. Supply one active stage 08 slot with the original marker coordinates, "
        "selector and raw parameter. The admission pass initializes the 16-bit delay to "
        "4800 and replaces +6 with a byte offset into `$06:F1A0`. It returns through the "
        "veneer with byte widths and no decrement. Count the next pass as visit one.",
        "",
        "The five original markers are paired with the exported level's positions, "
        "delay and start frames. The test compares each of the eleven 32-color blocks "
        "privately with the matching exported frame. Only two distinct initial offsets "
        "require timed runs. See the [level validator](../../../tools/levels/palette_programs.py) "
        "for the independent check of the packed program.",
        "",
        "| Marker | Bus | X, Y | Start frame |",
        "| ---: | --- | ---: | ---: |",
    ]
    for m in data["sunsetMarkers"]:
        lines.append(f"| {m['index']} | `{m['placement']}` | {m['x']}, {m['y']} | {m['firstFrame']} |")
    lines.extend([
        "",
        "A nonzero low byte of `$1F2C` or zero in the low seven HP bits at `$09FF` freezes "
        "the countdown and the zero-time directory read. The paused test holds at 4800 and "
        "4803 and uses HP $80 and $00 on 4801 and 4804. The two copies from the directory "
        "word use different index widths. `$04:DDEF` tests its sign with X8. `$04:DE01` "
        "reloads it with X16. `$04:DE08` reads from `$05:B100+X`, ascending by words. "
        "`$04:DE0C` stores to `$03A0+Y`. The 32nd word ends at $03DF. "
        "The controller then increments $00A1 and advances the cursor by two.",
        "",
        "| Frame | Directory | Source | File | Start 0 | Start 4 | Four holds |",
        "| ---: | --- | --- | --- | ---: | ---: | ---: |",
    ])
    for i, r in enumerate(data["sunset"]):
        start = data["late"][i-4] if i >= 4 else "—"
        lines.append(f"| {i} | `{r['directory']}` | `{r['source']}` | `{ranges[r['source']]['fileOffset']}` "
                     f"| {r['visit']} | {start} | {data['paused'][i]} |")
    terminal = data["terminal"]
    lines.extend([
        "",
        f"The first two visits that see the negative word at $06:F1B6 are {terminal['early'][0]} "
        f"and {terminal['early'][1]} for frame zero, {terminal['late'][0]} and {terminal['late'][1]} "
        f"for frame four and {terminal['paused'][0]} and {terminal['paused'][1]} with the holds. "
        "The timer stays zero. There is no next frame or new request.",
        "",
        "## Roles eight and ten in the late scene",
        "",
        "The [existing role tests](../../../tools/parity/test_x2_late_successors.py) established "
        "the individual durations and the reverse sequence. This trial advances both records "
        "before the upload. Run the setup at $00:A250 with $1FAD=3 and $1FB4=5 and the "
        "same scene inputs. It allocates actors $6B/08 and $6B/0A at $0D58 and $0D98. "
        "At $00:D211, supply each live D in that order with DBR=$06 and byte widths. "
        "[Role eight](../native-code/x2/x2-shared-2ffd7a.md) uses +$35 for the group "
        "and +$36 for the frame. [Role ten](../native-code/x2/x2-shared-2ffaf6.md) "
        "uses its own frame. Their shared $2F:FDB6 reads descending words through "
        "[$10],Y at D=0 with A16/X8. $2F:FDB8 writes $0300,X and the copy ends with "
        "byte widths. Both set $00A1 to one.",
        "",
        f"Of {len(data['scene'])} updates, {len(data['singleUploads'])} publish alone "
        f"and {len(data['combinedUploads'])} pairs share a request. In each pair, role "
        "ten still sees one before its own store. Both WRAM slices match the two "
        "original source ranges when the service starts.",
        "",
        "| Visit | Role | Group | Frame | Bus | File | Bytes | WRAM | $A1 in |",
        "| ---: | ---: | ---: | ---: | --- | --- | ---: | --- | ---: |",
    ])
    for row in data["scene"]:
        ref = ranges[row["source"]]
        group = row["group"] if row["role"] == 8 else "—"
        lines.append(f"| {row['visit']} | {row['role']} | {group} | {row['frame']} | "
                     f"`{ref['address']}` | `{ref['fileOffset']}` | {ref['length']} | "
                     f"`{row['dest']}` | {row['before']} |")
    lines.extend([
        "",
        "## From staged bytes to DMA",
        "",
        "The [relocated service](../native-code/x2/x2-service-7e2043.md) is installed by "
        "the original reset copy. Enter $7E:2043 with D=0 after the controller visits. "
        "It requests OAM first. `$7E:2079` reads $A1 as a byte. A full transfer takes "
        "precedence over $A2. Each table entry lists only the palette request, after OAM. "
        "Stop at $7E:20BB with both flags clear, A8 and X16.",
        "",
        "| $A1 | $A2 | Channel zero source | Bytes | First CGRAM color |",
        "| ---: | ---: | --- | ---: | ---: |",
    ])
    for r in data["dma"]:
        tx = r["transfers"]
        description = f"`{asm.label(tx[0][1])}` | {tx[0][2]} | {tx[0][3]}" if tx else "— | 0 | —"
        lines.append(f"| {r['full']} | {r['partial']} | {description} |")
    lines.extend([
        "",
        "The selected service is called after the bounded passes. No beam position, "
        "live NMI schedule, resulting pixels or complete level parity is inferred. "
        "The role order is a supplied slot schedule. This trial keeps the negative exit "
        "signal clear and stops on the 35th update of role eight.",
        "",
        "Use the private X2 image and Python 3.14.",
        "",
        "```sh", "python -B tools/parity/native_x2_palette_requests.py",
        "python -B tools/parity/native_x2_palette_requests.py --write", "```", "",
    ])
    return {"README.md": "\n".join(lines), "x2.json": json.dumps(data, indent=2)+"\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = collect(asm.load_game("X2"))
    asm.verify(documents(report), DEST, args.write)
    print(f"Checked {len(report['ranges'])} X2 sources across {report['distinctBytes']} bytes.")
