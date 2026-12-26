"""Bounded HG51B command probes. Never export data ROM words, point sets or pixel buffers."""
from collections import Counter
from hashlib import sha1, sha256
from pathlib import Path

import native_cx4_programs as code
import native_cx4_geometry as geometry


MASK = 0xFFFFFF
SIGN = 0x800000
FIRMWARE = "a002f4efba42775a31185d443f3ed1790b0e949a"


def data_rom(path):
    raw = Path(path).read_bytes()
    if len(raw) != 3072 or sha1(raw).hexdigest() != FIRMWARE:
        raise ValueError("Expected the pinned CX4 data ROM")
    return tuple(int.from_bytes(raw[i:i+3], "little") for i in range(0, len(raw), 3))


def signed(value, bits=24):
    sign = 1 << (bits-1)
    return ((value & (2*sign-1)) ^ sign)-sign


def address(value):
    low = value & 4095
    return low if low < 3072 else low-1024


class SegmentProbe:
    """Only the observed scalar instructions. Defer each bus read to its explicit WAIT."""
    def __init__(self, image, firmware):
        self.image = image
        self.table = code.words(image)
        self.firmware = firmware
        self.gpr = [0]*16
        self.data = bytearray(3072)
        self.flags = {name: False for name in "NZCV"}
        self.a = self.p = self.ram = self.rom = self.mar = self.mdr = self.dpr = self.mul = 0
        self.pending = None
        self.pc = None
        self.stack = []
        self.hits = Counter()
        self.decisions = Counter()
        self.bus = []
        self.reads = Counter()
        self.stores = Counter()
        self.max_depth = 0

    def read(self, reg):
        if reg >= 0x60:
            return self.gpr[reg & 15]
        if reg >= 0x50:
            return code.CONSTANTS[reg & 15]
        if reg == 0x2E:
            if self.pending is not None:
                raise ValueError("Overlapping external reads")
            self.pending = self.mar
            return 0
        if reg == 3 and self.pending is not None:
            raise ValueError("Reading MDR before WAIT")
        if reg == 1:
            return self.mul >> 24
        if reg == 2:
            return self.mul & MASK
        return {3: self.mdr, 8: self.rom, 12: self.ram, 19: self.mar, 28: self.dpr,
                32: self.pc & 255, 40: self.p}[reg]

    def store(self, reg, val):
        if reg >= 0x60:
            self.gpr[reg & 15] = val
        elif reg == 3:
            self.mdr = val
        elif reg == 12:
            self.ram = val
        elif reg == 19:
            self.mar = val
        elif reg == 28:
            self.dpr = val
        else:
            raise ValueError(f"Unexpected destination {reg:02X}")

    def nz(self, result):
        value = result & MASK
        self.flags["N"], self.flags["Z"] = bool(value & SIGN), value == 0
        return value

    def alu(self, h, lo):
        group = h & 0xF8
        right = lo if h & 4 else self.read(lo & 127)
        left = self.a
        if group == 0x98:
            self.mul = (signed(left)*signed(right)) & ((1 << 48)-1)
            return
        if 0xC0 <= group <= 0xD8:
            s = right & 31
            if s > 24:
                s = 0
            if group == 0xC0:
                value = left >> s
            elif group == 0xC8:
                value = signed(left) >> s
            elif group == 0xD0:
                value = (left >> s) | (left << (24-s))
            else:
                value = left << s
            self.a = self.nz(value)
            return
        left = (left << code.SHIFT[h & 3]) & MASK
        if group in (0x48, 0x50, 0x80, 0x88, 0x90):
            if group in (0x48, 0x88):
                left, right = right, left
            value = left+right if group == 0x80 else left-right
            self.flags["C"] = value > MASK if group == 0x80 else value >= 0
            self.flags["V"] = bool(~(left ^ right) & (left ^ value) & SIGN)
            result = self.nz(value)
            if group not in (0x48, 0x50):
                self.a = result
            return
        if group == 0xA0:
            self.a = self.nz(~(left ^ right))
        elif group == 0xA8:
            self.a = self.nz(left ^ right)
        elif group == 0xB0:
            self.a = self.nz(left & right)
        elif group == 0xB8:
            self.a = self.nz(left | right)
        else:
            raise ValueError(f"Unexpected arithmetic group {group:02X}")

    def step(self):
        pc = self.pc
        if not 0 <= pc < len(self.table) or pc & 255 >= code.WORDS[pc >> 8]:
            raise ValueError(f"Execution outside the listed words at {pc:04X}")
        self.hits[pc] += 1
        op = self.table[pc]
        ins = code.decode(op)
        h, lo = op >> 8, op & 255
        self.pc += 1
        name = ins.name
        if name == "NOP":
            return
        if name == "HALT":
            if self.stack or self.pending is not None:
                raise ValueError("Early halt")
            self.pc = None
        elif name == "RTS":
            if not self.stack:
                raise ValueError("Return without caller")
            self.pc = self.stack.pop()
        elif name == "SKIP":
            take = self.flags[ins.test] == bool(lo & 1)
            self.decisions[pc, take] += 1
            self.pc += take
        elif name.startswith("J"):
            take = not ins.test or self.flags[ins.test]
            if ins.test:
                self.decisions[pc, take] += 1
            if take:
                if name.startswith("JSR"):
                    if len(self.stack) >= 8:
                        raise ValueError("CX4 stack limit")
                    self.stack.append(self.pc)
                    self.max_depth = max(self.max_depth, len(self.stack))
                self.pc = ((self.p if ins.far else pc >> 8) << 8) | lo
        elif name == "LD":
            if h == 0x7C:
                self.p = (self.p & 0x7F00) | lo
            elif h == 0x7D:
                self.p = (self.p & 255) | ((lo & 127) << 8)
            elif h & 3 == 3:
                self.p = lo if h & 4 else self.gpr[lo & 15] & 0x7FFF
            else:
                value = lo if h & 4 else self.read(lo & 127)
                if h & 3 == 0:
                    self.a = value
                elif h & 3 == 1:
                    self.mdr = value
                else:
                    self.mar = value
        elif name == "ST":
            self.store(lo & 127, self.mdr if h & 1 else self.a)
        elif name == "SWAP":
            i = lo & 15
            self.a, self.gpr[i] = self.gpr[i], self.a
        elif name == "INC":
            self.mar = (self.mar+1) & MASK
        elif name == "WAIT":
            if self.pending is None:
                raise ValueError("No outstanding external read")
            self.bus.append(self.pending)
            self.mdr = code.asm.read(self.image, self.pending, 1)[0]
            self.pending = None
        elif name == "RDROM":
            self.rom = self.firmware[(op if h & 4 else self.a) & 1023]
        elif name in ("RDRAM", "WRRAM"):
            pos = address(self.dpr+lo if h & 4 else self.a)
            shift = 8*(h & 3)
            if name == "RDRAM":
                self.reads[pos] += 1
                self.ram = (self.ram & ~(255 << shift)) | (self.data[pos] << shift)
            else:
                self.stores[pos] += 1
                self.data[pos] = (self.ram >> shift) & 255
        elif name in ("SXB", "SXW"):
            self.a = self.nz(signed(self.a, 8 if name == "SXB" else 16))
        elif name == "CLEAR":
            self.a = self.p = self.dpr = self.ram = 0
        else:
            self.alu(h, lo)

    def run(self, pc, *, stop=(), limit=2000000, visit=None):
        self.pc = pc
        for _ in range(limit):
            if self.pc is None or self.pc in stop:
                return
            if visit:
                visit(self)
            self.step()
        raise ValueError("Exceeded the CX4 instruction budget")


SETUP = {"X2": (0x0080D5, 0x00CE41), "X3": (0x0080D8, 0x00D8BF)}
LOADS = (0x7F80, 0x7F81, 0x7F82, 0x7F83, 0x6295, 0x6296,
         0x7F86, 0x7F87, 0x7F88, 0x7F8F, 0x7F90, 0x7F91, 0x7FA4, 0x7FA5, 0x7FA6)
TRIGGER = (0x7F4D, 0x7F4E, 0x7F48, 0x7F4F)


def host(game, image, source):
    """Run the actual service table, with the busy flag held clear in this synchronous control."""
    profile = code.inputs.PROFILES[game]
    init, install = SETUP[game]
    boot = code.inputs.Probe(image, d=0, db=6)
    boot.run(init, limit=32)
    setup = [(w & 0xFFFF, val) for w, val in boot.writes if 0x7F00 <= w & 0xFFFF < 0x8000]
    if setup != [(0x7F50, 0x44), (0x7F51, 1), (0x7F49, 0), (0x7F4A, 0x80),
                 (0x7F4B, 2), (0x7F4C, 0)]:
        raise ValueError("Unexpected program cache setup")
    cpu = code.inputs.publish(image, source)
    cpu.d = 0
    cpu.run(install, limit=1400)
    cpu.put(0x7F5E, 0)
    cpu.put(0xC3, 0x81)
    cpu.run(profile.consume)
    if (cpu.byte(0x1F69), cpu.byte(0x1F67), cpu.m, cpu.ix) != (0, 1, 8, 8):
        raise ValueError("Queue was not retired")
    calls = [pc for pc in cpu.trace if pc in (profile.command, profile.command+6)]
    if calls != [profile.command]*len(source.headers)+[profile.command+6]:
        raise ValueError("Unexpected command service order")
    writes = [(w & 65535, v) for w, v in cpu.writes if 0x6000 <= w & 65535 < 0x8000]
    if writes[:1] != [(0x7F4C, 0)] or writes[-4:] != [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 0), (0x7F4C, 1)]:
        raise ValueError("Missing initial select or final preload")
    rows = []
    remaining = writes[1:-4]
    size = len(LOADS+TRIGGER)
    for i, header in enumerate(source.headers):
        row, remaining = remaining[:size], remaining[size:]
        if tuple(w for w, _ in row) != LOADS+TRIGGER or [v for _, v in row[-4:]] != [8, 0, 1, int(i == 0)]:
            raise ValueError("Unexpected register sequence")
        expected = code.asm.read(image, profile.base+header, 4)
        if bytes([row[k][1] for k in (0, 1, 4, 3)]) != expected or row[2][1] != profile.base >> 16:
            raise ValueError("Host registers disagree with ROM header")
        rows.append(row)
    if remaining:
        raise ValueError("Extra host writes")
    return rows


def apply(device, writes):
    for w, val in writes:
        if 0x7F80 <= w < 0x7FB0:
            reg, offset = divmod(w-0x7F80, 3)
            shift = offset*8
            device.gpr[reg] = (device.gpr[reg] & ~(255 << shift)) | (val << shift)
        elif 0x6000 <= w < 0x6C00:
            device.data[w-0x6000] = val
    return writes[-1][1]


def expected_reads(image, start, count):
    """Independent traversal of the existing five-byte format in bus order."""
    raw = code.asm.read(image, start, count*5)
    bus, points, attrs = [], [], []
    for k in range(0, len(raw), 5):
        for offset in (k, k+2):
            bus.extend((start+offset, start+offset+1))
            near = int.from_bytes(raw[offset:offset+2], "big")
            if near == 0xFFFF:
                if offset != k or not k:
                    raise ValueError("Invalid continuation marker")
                continue
            address = (start & 0xFF0000) | near
            point = code.asm.read(image, address, 6)
            bus.extend(range(address, address+6))
            values = tuple(int.from_bytes(point[j:j+2], "big") << 8 for j in (0, 2, 4))
            points.append((start+offset+2, values))
        bus.append(start+k+4)
        flag = raw[k+4]
        attrs.append(((flag & 1) << 7) | ((flag & 2) << 14))
    return bus, points, attrs


def exercise(device, writes, *, flip=False, transform=None):
    """Account for every host ROM read and verify register contents at both call boundaries."""
    entry = apply(device, writes)
    start, count = device.gpr[0], device.data[0x295]
    if not count:
        raise ValueError("Expected a nonzero record count")
    if flip:
        device.data[0x296] ^= 255
    if transform is not None:
        device.gpr[2], device.gpr[5] = transform
    angles, scale, center = (device.gpr[k] for k in (2, 5, 12))
    neighbor = device.data[0x296]
    bus, points, attrs = expected_reads(device.image, start, count)
    for collection in (device.hits, device.decisions, device.bus, device.reads, device.stores):
        collection.clear()
    device.max_depth = 0
    calls, draws = [], []
    initial = bytes(device.data[0x300:])
    checks = Counter()
    predicted = []
    pixels = []
    actual = []

    def visit(d):
        if d.pc == 0x0815:
            if bytes(d.data[0x300:]) != (bytes(2304) if entry else initial):
                raise ValueError("Wrong internal buffer at join")
            if d.stores != (Counter(range(0x300, 0xC00)) if entry else Counter()):
                raise ValueError("Clear loop did not cover the intended bytes")
        elif d.pc == 0x0836:
            checks["reuse"] += 1
        elif d.pc == 0x083A:
            if d.data[0x280] != d.data[0x286] or d.data[0x283] != d.data[0x289]:
                raise ValueError("Projected endpoint was not retained")
        elif d.pc == 0x0AF1:
            calls.append((d.mar, tuple(d.gpr[2:5])))
        elif d.pc == 0x08E8:
            expected = geometry.project(d.firmware, angles, scale, center, points[len(predicted)][1])
            if (d.gpr[15], d.a, d.gpr[4]) != expected:
                raise ValueError(f"Unexpected projection at point {len(predicted)}")
            predicted.append(tuple(w & 255 for w in expected[:2]))
        elif d.pc == 0x0857:
            if d.mar != start+5*(len(draws)+1):
                raise ValueError("Input cursor did not advance by one complete record")
            if (tuple(d.data[k] for k in (0x280, 0x283)), tuple(d.data[k] for k in (0x286, 0x289))) != tuple(predicted[-2:]):
                raise ValueError("Unexpected endpoint layout")
            pixels[:] = geometry.path(d.firmware, predicted[-2], predicted[-1], attrs[len(draws)])
            actual.clear()
            draws.append(d.gpr[1])
        elif d.pc == 0x0A79:
            if len(actual) >= len(pixels):
                raise ValueError("Extra internal word write")
            at, mask = pixels[len(actual)]
            old = d.data[at] | (d.data[at+1] << 8)
            if d.dpr & 4095 != at or d.ram & 65535 != old | mask:
                raise ValueError("Unexpected internal word address or mask")
            actual.append(at)
        elif d.pc == 0x0A85:
            if len(pixels) != len(actual):
                raise ValueError("Incomplete inclusive path")
            checks["wordWrites"] += len(pixels)

    device.run(0x0800+entry, visit=visit)
    if device.bus != bus or calls != points or draws != attrs or len(predicted) != len(points):
        raise ValueError("Unexpected point fetch, decoded component, cursor or attribute mapping")
    if (device.hits[0x0815], device.hits[0x0809], device.hits[0x082A], device.hits[0x0AC4],
            device.hits[0x085C], device.hits[0x0860]) != (1, entry*576, count, count, count, 1):
        raise ValueError("Wrong loop counts")
    if len(points) != 2*count-checks["reuse"] or device.hits[0x083B] != count-checks["reuse"]:
        raise ValueError("Continuation paths disagree with the point count")
    if (device.data[0x295], device.data[0x296], device.reads[0x296], device.stores[0x296]) != (0, neighbor, 0, 0):
        raise ValueError("Count overlapped the adjacent byte")
    return dict(source=code.asm.label(start), entry=code.location(0x0800+entry), records=count,
                continuations=checks["reuse"], points=len(points), romReads=len(bus), wordWrites=checks["wordWrites"],
                instructions=sum(device.hits.values()), distinctWords=len(device.hits), stackDepth=device.max_depth,
                romReadSha256=sha256(b"".join(w.to_bytes(3,"little") for w in bus)).hexdigest())


def run(game, image, firmware, transform=None):
    rows = []
    hits = Counter()
    branches = Counter()
    for src in code.inputs.SOURCES[game]:
        first, second = (SegmentProbe(image, firmware) for _ in range(2))
        for device in (first, second):
            device.data[0x300:] = b"\xA5"*2304
        for header, writes in zip(src.headers, host(game, image, src), strict=True):
            row = exercise(first, writes, transform=transform)
            other = exercise(second, writes, flip=True, transform=transform)
            if (row != other or first.hits != second.hits or first.decisions != second.decisions
                    or first.gpr != second.gpr or first.data[:0x296] != second.data[:0x296]
                    or first.data[0x297:] != second.data[0x297:]):
                raise ValueError("The neighboring byte changed the command result")
            rows.append(dict(producer=code.asm.label(src.producer), selector=src.raw, header=header, **row))
            hits.update(first.hits)
            branches.update(first.decisions)
    if sorted(r["header"] for r in rows) != list(range(0, 4*code.inputs.PROFILES[game].size, 4)):
        raise ValueError("Expected every command header exactly once")
    keys = ("instructions", "records", "points", "continuations", "romReads", "wordWrites")
    totals = {k: sum(r[k] for r in rows) for k in keys}
    decisions = {code.location(i): [branches[i, False], branches[i, True]] for i in sorted({i for i, _ in branches})}
    return dict(game=game, romSha1=code.asm.REVISIONS[game], cx4Sha1=FIRMWARE, rows=rows,
                totals=totals, visits={code.location(i): n for i, n in sorted(hits.items())}, branches=decisions)


PROFILES = {"host": None, "oblique": (0x13762D, 0x1400), "axes": (0x602040, 0x2000)}


def trial(images, firmware):
    """Each nonzero trial replaces only R2 and R5 after the host writes."""
    return {game: {name: run(game, image, firmware, transform) for name, transform in PROFILES.items()}
            for game, image in images.items()}


def validate(images, records):
    if set(records) != set(SETUP):
        raise ValueError("Missing command receipt")
    for game, profiles in records.items():
        if set(profiles) != set(PROFILES):
            raise ValueError("Unexpected control set")
        listing = code.program(images[game])
        allowed = {code.location(i) for i in listing if i >> 8 in (8, 10)}
        decisions = {code.location(i) for i in listing if i >> 8 in (8, 10) and listing[i].test}
        requests = [(src, header, row) for src in code.inputs.SOURCES[game]
                    for header, row in zip(src.headers, host(game, images[game], src), strict=True)]
        for name, receipt in profiles.items():
            if (receipt["game"], receipt["romSha1"], receipt["cx4Sha1"]) != (
                    game, code.asm.REVISIONS[game], FIRMWARE):
                raise ValueError("Unrelated command receipt")
            for (src, header, payload), row in zip(requests, receipt["rows"], strict=True):
                raw = dict(payload)
                start = sum(raw[0x7F80+k] << (k*8) for k in range(3))
                bus, points, attrs = expected_reads(images[game], start, raw[0x6295])
                fields = dict(source=code.asm.label(start), entry=code.location(0x0800+raw[0x7F4F]),
                              producer=code.asm.label(src.producer), header=header, selector=src.raw,
                              records=len(attrs), points=len(points), continuations=2*len(attrs)-len(points),
                              romReads=len(bus), romReadSha256=sha256(b"".join(w.to_bytes(3, "little")
                                                                            for w in bus)).hexdigest())
                if any(row[k] != value for k, value in fields.items()) or row["wordWrites"] < row["records"]:
                    raise ValueError("Stale address, header or count")
            visited = receipt["visits"]
            if (not visited or not set(visited) <= allowed or any(n < 1 for n in visited.values())
                    or set(receipt["branches"]) != decisions):
                raise ValueError("Unrelated program address")
            for pc, row in receipt["branches"].items():
                if len(row) != 2 or min(row) < 0 or sum(row) != visited[pc]:
                    raise ValueError("Inconsistent decision count")
            if name == "axes" and (set(visited) != allowed or
                                   any(not all(row) for row in receipt["branches"].values())):
                raise ValueError("Incomplete axis control")
            if (sum(visited.values()) != receipt["totals"]["instructions"] or
                    any(sum(row[key] for row in receipt["rows"]) != total for key, total in receipt["totals"].items())):
                raise ValueError("Inconsistent command totals")


def documents(images, results):
    import json
    validate(images, results)
    lines = [
        "# From CPU command 08 to the CX4 segment reader", "",
        "[Program map](README.md) · [Page 08](program.md#page-08) · [Page 0A](program.md#page-0a) · "
        "[Trace counts](commands.json) · [Queue input formats](../native-cx4-inputs/README.md)", "",
        "## What the host submits", "",
        "The test executes the original producers with the [directory study's entry states]"
        "(../../../tools/parity/native_cx4_inputs.py). It runs the service installer and the queue, "
        "including the relocated wrappers. Busy is clear and `$C3=81` hex. For each producer a fresh "
        "device starts with an internal buffer filled with a sentinel. The second command, where present, "
        "receives the results of the first.", "",
        "| Game | Installer | Queue | Service | Source bank |",
        "| --- | --- | --- | --- | --- |"]
    for game, (_, installer) in SETUP.items():
        profile = code.inputs.PROFILES[game]
        lines.append(f"| {game} | `{code.asm.label(installer)}` | `{code.asm.label(profile.consume)}` | "
                     f"`{code.asm.label(profile.command)}` | `{profile.base >> 16:02X}` |")
    lines += ["", "| Host bytes | Meaning at the start of this command |",
              "| --- | --- |",
              "| `7F80–82` | R0 points to the first record. The word store also writes zero to `7F83`. |",
              "| `7F86–88` | R2 holds the three angle controls, low byte first. |",
              "| `7F8F–91` | R5 is the projection multiplier. |",
              "| `7FA4–A6` | R12 shifts the depth origin. |",
              "| `6295–96` | Record count and one adjacent byte. Only the low byte is consumed. |",
              "| `7F4D–4E, 7F48, 7F4F` | Page 08, cache 1, PC 01 for the first command and 00 for an append. |",
              "", "The final page 02 preload selects cache 0 without a start write. These trials finish "
              "with the host queue empty and `$1F67=1`. CPU writes and CX4 execution are joined at "
              "command boundaries. Neither CPU polling time nor PPU delivery is measured.", "",
              "## Record and count checks", "",
              "At `08:01` the clear loop writes each byte from `$300` through `$BFF` once. Entry "
              "`08:00` skips the clear. Both paths join at `08:15`. Internal RAM at `$280–289` "
              "holds endpoint bytes at offsets 0, 3, 6 and 9. `$28C–294` temporarily saves R6–R8. "
              "The record counter at `$295` is decremented after every segment and the low byte "
              "is tested for zero. The host never supplies an empty list in these trials.", "",
              "Each five-byte record supplies two big-endian near addresses and an attribute byte. "
              "A first pointer of `FFFF` reuses the last projected endpoint. Otherwise the bank at "
              "`08:3B` completes the first address. The second bank comes from `0A:C4`. "
              "The helper at `0A:CD` advances through three big-endian components shifted left eight "
              "bits and restores the caller's MAR. The fifth byte contributes bits 0 and 1 to "
              "bits 7 and 15 of R1.", "",
              "| Game | Command rows | Records | Reused | Point fetches | External bytes read |",
              "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for game, row in results.items():
        r = row["host"]["totals"]
        lines.append(f'| {game} | {len(row["host"]["rows"])} | {r["records"]} | {r["continuations"]} | '
                     f'{r["points"]} | {r["romReads"]:,} |')
    lines += ["", "The probe checks every address in order, all component and cursor returns, both bytes of "
              "each internal row update and the final halt. Each trial repeats with all bits at `$296` "
              "inverted. Branches, registers, address traces and the remaining internal RAM agree. "
              "The command reads and writes that neighbor zero times. This resolves the adjacent-byte "
              "question for the tested lists only.", "",
              "## Fixed-point controls", "",
              "The [independent calculation](../../../tools/parity/native_cx4_geometry.py) uses signed "
              "24-bit coordinates. Each angle byte selects a phase in units of 1/128 turn. `0A:8C` "
              "folds the phase into the data ROM and handles a quarter turn explicitly. The factor "
              "pair has a maximum positive magnitude of 65535. The three rotations operate on Y/Z, "
              "X/Z and X/Y in order. Each signed product is shifted right 16 before combining terms. "
              "The final coordinates take the signed high half of the products with R5 plus 48. "
              "The stored endpoint keeps the low byte.", "",
              "The walk at `0A:00` takes the larger absolute difference plus one samples. For a tie it "
              "chooses Y. The dominant step has magnitude 256. The minor step uses the smaller "
              "absolute difference times the reciprocal table word for the larger difference shifted "
              "right 15. For zero minor difference it skips the lookup. The internal row address "
              "is `$300 + 192 × (y >> 3) + 16 × (x >> 3) + 2 × (y & 7)`. The word gains "
              "`R1 >> (x & 7)` by bitwise OR.", "",
              "In the isolated host setup R2 and R5 start at zero. All projected endpoints coincide. "
              "The two synthetic controls replace those registers to exercise other paths. No "
              "in-game distribution or measured frame is implied.", "",
              "| Game | Trial | R2 / R5 hex | Executed words | Distinct PCs | Branches both ways | Row updates |",
              "| --- | --- | --- | ---: | ---: | ---: | ---: |"]
    for game, profiles in results.items():
        for name, transform in PROFILES.items():
            r = profiles[name]
            pair = "host" if transform is None else f"`{transform[0]:06X} / {transform[1]:06X}`"
            both = sum(all(row) for row in r["branches"].values())
            lines.append(f'| {game} | {name} | {pair} | {r["totals"]["instructions"]:,} | '
                         f'{len(r["visits"])} | {both}/{len(r["branches"])} | {r["totals"]["wordWrites"]:,} |')
    lines += ["", "The axis control visits all words in pages 08 and 0A. Counts are per primary execution. "
              "The neighbor control is excluded from the totals. A branch pair in the JSON counts "
              "fall-through and taken outcomes in that order. The ROM read digest hashes the sequence "
              "of 24-bit little-endian addresses. The receipts omit point arrays, firmware values and "
              "the internal output buffer.", "",
              "The [XSharp heading and polar velocity utility](../../../XSharpShared/Engine/Parity/X2Cx4Geometry.cs) "
              "has a different contract. These tests do not compare that utility with command 08. "
              "A live match for the projected frame and the consumer of the transfer remain open.", "",
              "## Reproduction", "",
              "With the supported X2 and X3 images configured, run "
              "`python -B tools/parity/native_cx4_segments.py` to recheck the host and recorded receipts. "
              "To repeat the instruction probes supply `--execute --cx4 PATH` or set `XSHARP_TEST_CX4` "
              "and pass `--execute`. The private file must contain 1024 little-endian 24-bit words "
              f"with SHA-1 `{FIRMWARE}`. Add `--write` to that execution to regenerate both reports.", ""]
    return {"segments.md": "\n".join(lines), "commands.json": json.dumps(results, indent=2)+"\n"}


def main():
    import argparse
    import json
    import os
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--cx4", default=os.environ.get("XSHARP_TEST_CX4"))
    args = parser.parse_args()
    if (args.write and not args.execute) or (args.execute and not args.cx4):
        parser.error("Regeneration requires --execute and a private data ROM")
    images = {game: code.asm.load_game(game) for game in SETUP}
    if args.execute:
        records = trial(images, data_rom(args.cx4))
    else:
        records = json.loads((code.DEST/"commands.json").read_text(encoding="utf-8"))
    code.asm.verify(documents(images, records), code.DEST, args.write)


if __name__ == "__main__":
    main()
