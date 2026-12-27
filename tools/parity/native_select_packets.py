"""Trace the Stage Select byte lists into the variable-size channel-zero queue.

No payload leaves the reader. All packet values and ordered source reads are
compared in memory with execution on the pinned, unmodified USA cartridges.
"""
import argparse
from dataclasses import dataclass
from hashlib import sha256
import json
from pathlib import Path
from struct import pack
import subprocess
from tempfile import TemporaryDirectory

import annotated_routines as asm
from native_door_maps import _reset_copy
from native_probe import Probe
from native_screen_transfers import pointers, snes


DEST = asm.ROOT/"docs/parity/native-select-packets"


@dataclass(frozen=True)
class Profile:
    start: int
    directory: int
    bound: int
    lengths: tuple
    review: str


PROFILES = {
    "X2": Profile(0x2AAD17, 0x06998C, 0x069B9C, (64, 96, 58, 44, 64, 22, 64, 40, 46, 46), "x2-shared-2aad17"),
    "X3": Profile(0x03807D, 0x069CB2, 0x069F65, (56,) + (80,)*8, "x3-shared-03807d"),
}
# Start, first instruction beyond inline work, self-branch, end byte.
READERS = {"X1": (0x808378, 0x8083C5, 0x8083BC, 0xA4),
           "X2": (0x7E227F, 0x7E22CC, 0x7E22C3, 0xA5),
           "X3": (0x7E227F, 0x7E22CC, 0x7E22C3, 0xA5)}


def require(condition, message):
    if not condition:
        raise ValueError(message)


class Watch(Probe):
    """Trace only the two directory reads and the four source readers."""
    def __init__(self, image, profile):
        super().__init__(image, db=6, d=0x1E58)
        self.sites = {profile.start+i for i in (13, 18, 27, 43, 50, 58)}
        self.reads = []

    def byte(self, addr):
        if self.trace and self.trace[-1] in self.sites and addr & 0xFFFF >= 0x8000:
            require((self.db, self.d, self.m, self.ix, addr >> 16) == (6, 0, 8, 8, 6), "Changed packet read context")
            self.reads.append((self.trace[-1], addr))
        return super().byte(addr)


def parse(image, profile, index, start, limit):
    """Bounds are exclusive. Refuse source rollover or a missing terminator."""
    at = start
    data = bytearray()
    reads = [(profile.start+13, profile.directory+2*index), (profile.start+18, profile.directory+2*index+1)]
    records = []
    while True:
        require(start <= at < limit and at-start <= 255, "Unterminated or wrapped stream")
        length = asm.read(image, at, 1)[0]
        reads.append((profile.start+27, at))
        if not length:
            break
        require(length % 2 == 0 and at+length+3 < limit and len(data)+4+length <= 255, "Invalid packet length")
        address = int.from_bytes(asm.read(image, at+1, 2), "little")
        require(address+length//2 <= 0x8000, "Unreviewed VRAM wrap")
        reads.extend(((profile.start+43, at+1), (profile.start+50, at+2)))
        reads.extend((profile.start+58, at+3+j) for j in range(length))
        records.append([asm.label(at), len(data), f"{address:04X}", length])
        data.extend(pack("<BHB", 0x80, address, length))
        data.extend(asm.read(image, at+3, length))
        at += 3+length
    require(len(data) == profile.lengths[index], "Different Stage Select queue size")
    return data, records, reads, at+1


def emit(p, profile, index, raw, records, reads, end):
    """Predict every store, including the count written before the mode byte."""
    cursor = p.byte(0xA5)
    writes = []
    for _, offset, _, length in records:
        x = (cursor+offset) & 255
        writes.append((0x603+x, length))
        writes.extend((0x600+((x+j) & 255), raw[offset+j]) for j in range(4+length) if j != 3)
    writes.append((0xA5, (cursor+len(raw)) & 255))
    p.a = index
    p.reads.clear()
    p.run(profile.start, limit=2000)
    require(p.reads == reads, "Changed order or width of source reads")
    got = [(addr & 65535, value) for addr, value in p.writes
           if 0x600 <= addr & 65535 <= 0x702 or addr & 65535 == 0xA5]
    require(got == writes, "Literal queue store order or publication changed")
    pointer = reads[2][1]
    require((p.m, p.ix, p.s, p.d, p.db, p.a & 255, p.x, p.y) ==
            (8, 8, 0x1FF, 0x1E58, 6, 0, (cursor+len(raw)) & 255, end-1-pointer), "Changed writer return")
    require(p.byte(2) == index and p.word(16) == pointer & 65535, "Different selector or source pointer")
    return [a for a, _ in writes if a >= 0x700]


def reader(p, game):
    if game != "X1":
        for i, value in enumerate(_reset_copy(game, p.image)):
            p.put(0x7E2000+i, value)
    p.d = 0
    entry, end, _, _ = READERS[game]
    p.run(entry, stop=(end,), limit=2400)


def consume(p, game, packets):
    """Run the real transfer-register writer. The probe does not perform DMA."""
    reader(p, game)
    expected = [(0x4300, 1), (0x4301, 0x18)]
    cursor = 0
    for dest, n in packets:
        expected.extend([(0x2115, 0x80), (0x2116, dest & 255), (0x2117, dest >> 8), (0x4305, n),
                         (0x4306, 0), (0x4302, cursor+4), (0x4303, 6), (0x4304, 0), (0x420B, 1)])
        cursor += n+4
    expected.append((READERS[game][3], 0))
    require([(a & 65535, v) for a, v in p.writes] == expected and p.x == cursor, "Wrong DMA programming")
    return len(packets)


def lists(game, image):
    profile = PROFILES[game]
    targets, first = pointers(image, profile.directory, profile.bound)
    require(None not in targets and len(targets) == len(profile.lengths), "Different directory extent")
    starts = list(map(snes, targets))
    require(starts[0] == first and starts == sorted(set(starts)), "Nonmonotone or shared source")
    spans, streams = [], []
    for index, start in enumerate(starts):
        stop = starts[index+1] if index+1 < len(starts) else profile.bound
        data, records, reads, end = parse(image, profile, index, start, stop)
        require(end == stop or index+1 == len(starts), "Hole between adjacent streams")
        spans.append(dict(fileOffset=f"{asm.offset(start):06X}", **asm.receipt(image, start, end-start)))
        for flag in (0, 0x80):
            p = Watch(image, profile)
            require(not emit(p, profile, index | flag, data, records, reads, end), "Store past the queue")
            require(bytes(p.byte(0x600+j) for j in range(len(data))) == data, "Different literal output")
            consume(p, game, [(int(addr, 16), n) for _, _, addr, n in records])
        streams.append(dict(index=index, word=asm.label(profile.directory+2*index), source=asm.label(start),
                            terminator=asm.label(end-1), cursor=len(data), lastSafe=255-len(data), records=records))
    return dict(game=game, romSha1=asm.REVISIONS[game], ranges=spans, streams=streams,
                unassigned=profile.bound-end)



def packets(stream):
    return [(int(addr, 16), n) for _, _, addr, n in stream["records"]]


def empty(p, game):
    """When the published cursor is zero the worker leaves even the input X intact."""
    p.x = 0x93
    reader(p, game)
    require(not p.writes and p.x == 0x93, "Empty queue programmed DMA or clobbered X")
    return 0


def boundaries(game, image):
    result = []
    for length in (250, 251, 252):
        p = Probe(image, db=0)
        p.put(0x600, 0x80)
        p.put(0x603, length)
        p.put(READERS[game][3], (length+4) & 255)
        calls = empty(p, game) if length == 252 else consume(p, game, [(0, length)])
        result.append([length+4, (length+4) & 255, calls])
    return result


SIX = (2, 3, 5, 7, 8, 9)


def cumulative(image, streams, batches):
    """Call unmodified X2 producers directly, with one drain after each group."""
    p = Watch(image, PROFILES["X2"])
    profile = PROFILES["X2"]
    targets, _ = pointers(image, profile.directory, profile.bound)
    drains = []
    for indices in batches:
        out = bytearray()
        chunks = []
        ends = []
        for i in indices:
            p.d = 0x1E58
            start = snes(targets[i])
            limit = snes(targets[i+1]) if i+1 < len(targets) else profile.bound
            data, records, reads, end = parse(image, profile, i, start, limit)
            require(not emit(p, profile, i, data, records, reads, end), "Count byte outside page")
            ends.append(p.byte(0xA5))
            out.extend(data)
            chunks.extend(packets(streams[i]))
        require(len(out) <= 256 and bytes(p.byte(0x600+j) for j in range(len(out))) == out, "Buffer overlap")
        calls = empty(p, "X2") if len(out) == 256 else consume(p, "X2", chunks)
        require(p.byte(0xA5) == 0, "Queue was not drained")
        drains.append(dict(selectors=list(indices), ends=ends, expanded=len(out), records=len(chunks), dma=calls))
    return drains


SLOTS = (4, 1, 5, 6, 8, 3, 2, 7)


class Grant:
    """Supply only the NMI worker and scheduler wake flag at the spin loop."""
    def __init__(self, cpu, streams, mask):
        self.cpu, self.streams, self.mask = cpu, streams, mask
        self.owned = [j for j in range(8) if mask & (1 << j)]
        self.accepted, self.drains = [], []

    def __contains__(self, pc):
        p = self.cpu
        if pc == 0xC32A:
            require(p.x == self.owned[len(self.accepted)] and p.a & 255 == SLOTS[p.x], "Wrong weapon selected")
            require(p.byte(0xA5) == 0, "Previous list pending")
            self.accepted.append(p.x)
        elif pc in (0xC32E, 0xC331):
            bit = self.accepted[-1]
            require((p.d, p.s, p.p, p.x, p.y, p.byte(0x136), p.byte(0x137)) ==
                    (0x1E58, 0x135, 0x74 if bit == 6 else 0x34, 80, 75, bit, self.mask), "Wrong caller state")
            require(p.byte(0xA5) == (80 if pc == 0xC32E else 0), "Wrong queue at yield or resume")
        elif pc in (0x817F, 0x814B, 0x8159):
            require((p.word(0x1E88), p.s) == {0x817F: (0x102, 0x130), 0x814B: (2, 0x2FF),
                                              0x8159: (3, 0x133)}[pc], "Wrong task transition")
            require((p.byte(0x30), p.word(0x1E8C), p.byte(0x1EF8), p.d) ==
                    (3, 0x130, 0, 0x1E58), "Wrong task page")
        elif pc == 0x8103:
            require(p.byte(0xA5) == 80 and p.s == 0x2FF, "Unexpected wait at the spin loop")
            slot = SLOTS[self.accepted[-1]]
            interrupt = Probe(p.image, db=6, s=0x2FB)
            interrupt._ram = p._ram
            self.drains.append(consume(interrupt, "X3", packets(self.streams[slot])))
            p.put(0x09CE, 255)
        elif pc == 0xC33A:
            require((p.a & 255, p.x, p.s) == (self.mask, 7, 0x137), "Loop register mismatch")
        return pc == 0xC20D


def step(image, streams, mask):
    p = Probe(image, db=6, p=0x34, s=0x13B)
    p.put(0x1E59, 0x0202, 2)
    p.put(0x30, 3)
    for i in range(8):
        p.put(0x1FBC+2*i, 0x40 if mask & (1 << i) else 0)
    observer = Grant(p, streams, mask)
    p.run(0xC203, stop=observer, limit=5200)
    require((p.pc, p.s, p.d, p.word(0x1E59)) == (0xC20D, 0x139, 0x1E58, 4), "Wrong completion state")
    require(observer.accepted == observer.owned and observer.drains == [5]*len(observer.owned), "Wrong queues")
    for site in (0xC32E, 0x8162, 0x8178, 0x817F, 0x8103, 0x810B, 0x814B, 0x8159, 0xC331):
        require(p.trace.count(site) == len(observer.owned), "Wrong number of yields or resumes")
    return [SLOTS[i] for i in observer.accepted]


def ownership(image, streams):
    rows = [step(image, streams, mask) for mask in range(256)]
    counts = [sum(len(row) == n for row in rows) for n in range(9)]
    return dict(maskCount=len(rows), byWeaponCount=counts, grants=sum(map(len, rows)),
                selectorOrderSha256=sha256(b"".join(bytes([len(r), *r]) for r in rows)).hexdigest())


PLANNER = ("XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs", "XSharpShared/Engine/Parity/SnesDmaTiming.cs",
           "XSharpShared/Engine/Parity/SnesNtscCpuClock.cs", "XSharpShared/Serialization/SerializableAttribute.cs")
PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <NuGetAudit>false</NuGetAudit>
    <UseSharedCompilation>false</UseSharedCompilation>
  </PropertyGroup>
</Project>"""
PROGRAM = r"""
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using System.Text.Json;

var result = new Dictionary<string, long[]>();
foreach (var (name, values) in JsonSerializer.Deserialize<Dictionary<string, int[]>>(File.ReadAllText("in.json")))
{
    var clock = new SnesNtscCpuClock();
    byte[] sizes = Array.ConvertAll(values, n => checked((byte)n));
    try
    {
        var p = X2NormalNmiWorkPlanner.Run(clock, Array.Empty<ushort>(), sizes);
        result[name] = [p.DmaTransfers, p.CpuMasterCycles, p.DmaMasterCycles, p.RefreshStalls, p.ElapsedMasterCycles];
    }
    catch (ArgumentOutOfRangeException e) when (e.ParamName == "tileUploadByteCounts")
    {
        if (clock.MasterCycles != 0) throw;
        result[name] = [];
    }
}
File.WriteAllText("out.json", JsonSerializer.Serialize(result));
"""


def planner_cases(streams):
    def flatten(indices):
        return [n for i in indices for _, n in packets(streams[i])]
    return dict(empty=[], zero=[0], end254=[250], end255=[251], end256=[252], end257=[253],
                end2047=[252]*7+[251], end2048=[252]*8, prefix=flatten((0, 1)), together=flatten(SIX),
                splitA=flatten(SIX[:3]), splitB=flatten(SIX[3:]))


def measure(cases):
    """Build only the planner, clock, timing type and their attribute in a fresh directory."""
    files = {path: asm.source_sha256(asm.ROOT/path) for path in PLANNER}
    with TemporaryDirectory(prefix="stage-select-") as temp:
        root = Path(temp)
        for path in PLANNER:
            target = root/Path(path).name
            target.write_bytes((asm.ROOT/path).read_bytes())
            require(asm.source_sha256(target) == files[path], "Planner source changed during copy")
        (root/"Planner.csproj").write_text(PROJECT, encoding="utf-8")
        (root/"Program.cs").write_text(PROGRAM, encoding="utf-8")
        (root/"in.json").write_text(json.dumps(cases), encoding="utf-8")
        subprocess.run(["dotnet", "run", "--configuration", "Release"], cwd=root, check=True, timeout=300)
        result = json.loads((root/"out.json").read_bytes())
    return dict(files=files, harness=sha256((PROJECT+PROGRAM).encode()).hexdigest(),
                columns="allTransfers cpuMaster dmaMaster refreshStalls elapsedMaster".split(),
                rows={k: [sum(v)+4*len(v), len(v), result[k]] for k, v in cases.items()})


WIDE = {"X1": (0x80BA09, 0x80BA5E, 0xA5),
        "X2": (0x7E2408, 0x7E245D, 0xA6),
        "X3": (0x7E244E, 0x7E24A3, 0xA6)}


class Loop:
    """Stop only after the same taken carry branch points back to itself."""
    def __init__(self, cpu, branch):
        self.cpu, self.branch = cpu, branch

    def __contains__(self, pc):
        return pc == self.branch and self.cpu.trace[-1:] == [pc]


def wide(game, image, data):
    start, spin, end = WIDE[game]
    p = Probe(image, db=0, p=0x34)
    if game != "X1":
        for i, value in enumerate(_reset_copy(game, image)):
            p.put(0x7E2000+i, value)
    p.put(end, len(data), 2)
    for i, b in enumerate(data):
        p.put(0x7EF000+i, b)
    p.run(start, stop=Loop(p, spin), limit=1900)
    writes = [(0x1FF, 0x34)] + ([(0x4300, 1), (0x4301, 0x18)] if data else [])
    at = count = 0
    while at < len(data):
        mode, lo, hi, n = data[at:at+4]
        require(n and at+4+n <= len(data), "Invalid control packet")
        source = 0xF004+at
        writes.extend([(0x2115, mode), (0x2116, lo), (0x2117, hi), (0x4305, n), (0x4306, 0),
                       (0x1FE, 0), (0x1FD, n), (0x4302, source & 255), (0x4303, source >> 8), (0x4304, 0x7E), (0x420B, 1)])
        at += 4+n
        count += 1
    if at == 2048:
        require(p.pc == spin and p.p & 1 and p.word(end) == at, "Expected carry loop with a retained end")
    else:
        if at:
            writes.extend([(end, 0), (end+1, 0)])
        require(p.p == 0x34 and p.s == 0x1FF and p.word(end) == 0, "Worker did not return normally")
    require([(a & 65535, v) for a, v in p.writes] == writes, "Changed word-cursor programming")
    return [at, count, asm.label(p.pc) if p.pc == spin else "return"]


def overflow(game, image):
    start, _, spin, end = READERS[game]
    p = Probe(image, db=0)
    if game != "X1":
        for i, value in enumerate(_reset_copy(game, image)):
            p.put(0x7E2000+i, value)
    p.put(0x600, 0x80)
    p.put(0x603, 253)
    p.put(end, 1)
    p.run(start, stop=Loop(p, spin), limit=100)
    require(p.pc == spin and p.p & 1 and p.byte(end) == 1 and p.writes.count((0x420B, 1)) == 1,
            "Expected one request before the short carry loop")
    return asm.label(spin)


def compare_queues(images, streams, planner):
    vectors = planner_cases(streams)
    actual = {}
    for indices, label in (((0, 1), "prefix"), (SIX, "together"), (SIX[:3], "splitA"), (SIX[3:], "splitB")):
        payload = bytearray()
        for i in indices:
            for origin, _, addr, n in streams[i]["records"]:
                source = int(origin.replace(":", ""), 16)
                payload.extend(pack("<BHB", 0x80, int(addr, 16), n))
                payload.extend(asm.read(images["X2"], source+3, n))
        actual[label] = payload
    controls = {}
    for game in READERS:
        runs = {}
        for key, ns in vectors.items():
            if key == "zero":
                continue
            raw = actual.get(key, b"".join(pack("<BHB", 0x80, 0, n)+bytes(n) for n in ns))
            result = wide(game, images[game], raw)
            size, count, work = planner["rows"][key]
            require(result[:2] == [size, count], "Different count in the long queue")
            if game == "X2":
                require((result[-1] == "return") == bool(work) and (not work or result[1]+1 == work[0]),
                        "Planner and X2 long worker disagree")
            runs[key] = result
        controls[game] = dict(short257=overflow(game, images[game]), long=runs)
    return controls


def check_planner(rows, streams):
    cases = planner_cases(streams)
    require(rows["harness"] == sha256((PROJECT+PROGRAM).encode()).hexdigest(), "Changed planner fixture")
    require(set(rows["files"]) == set(PLANNER) and set(cases) == set(rows["rows"]), "Wrong planner inputs")
    for name, sizes in cases.items():
        end, count, result = rows["rows"][name]
        require((end, count) == (sum(sizes)+4*len(sizes), len(sizes)), "Changed length vector")
        if name in ("zero", "end2048"):
            require(result == [], "Planner accepted an invalid size")
        else:
            require(len(result) == 5 and result[0] == 1+count and result[4] == result[1]+result[2]+40*result[3],
                    "Unexpected planner count or time")
    return rows


def study(images, planner=None):
    entries = [lists(g, images[g]) for g in PROFILES]
    x2, x3 = [e["streams"] for e in entries]
    if planner is None:
        planner = measure(planner_cases(x2))
    controls = {k: cumulative(images["X2"], x2, v) for k, v in
                [("prefix", [(0, 1)]), ("together", [SIX]), ("split", [SIX[:3], SIX[3:]])]}
    return dict(entries=entries, boundaries={g: boundaries(g, images[g]) for g in READERS},
                queues=compare_queues(images, x2, planner), x2=controls, x3=ownership(images["X3"], x3), planner=check_planner(planner, x2))


def render(data):
    lines = [
        "# Stage Select transfer lists and the byte cursor",
        "",
        "**A full 256-byte buffer publishes the same zero as an empty one.**",
        "The inventory loop in X3 can place 640 bytes in the queue over eight",
        "waits. The [live scheduler observations](../native-x3-select-tasks/README.md)",
        "show each 80-byte list draining before the next one in those trials.",
        "The CPU checks below isolate the consequences of a missing drain.",
        "",
        "## Producer and consumer",
        "",
        "The [X2 writer](../native-code/x2/x2-shared-2aad17.md) at `$2A:AD17`",
        "and the [X3 writer](../native-code/x3/x3-shared-03807d.md) at `$03:807D`",
        "enter with D=`$1E58`, DBR=6 and byte registers. In each case the",
        "writer saves D, sets D=0, stores A.low at `$02` and uses twice its",
        "low seven bits to load `$10:11`. Both values of bit 7 produce the",
        "same reads and buffer. The low selector byte in `$02` keeps that bit.",
        "",
        "For each nonzero length N, the source contains N, a little-endian",
        "VRAM word address and N literal bytes. At `$0600+X` the packet holds",
        "mode `$80`, the address, N and the N bytes. The count at `$0603+X`",
        "is written first. On the source terminator Y indexes that zero and",
        "X holds the published end at `$A5`. The return restores D and S.",
        "Every byte and the order of reads and stores are checked privately.",
        "",
        "The [X1 reader](../native-code/x1/x1-service-8082c8.md) starts at",
        "`$80:8378` with end `$A4`. X2 and X3 use the reset copy at `$7E:227F`",
        "and `$A5`. With D=0 a nonzero end enables the worker. All three",
        "program channel 0 for `$2118/19`, set `$2115..17`, transfer length",
        "and source `$00:0604+X`, request DMA through `$420B` and advance by",
        "4+N. Checks end before subsequent video work. The probe inspects",
        "register writes, leaving device behavior to separate tests.",
        "",
        "## Reviewed streams",
        "",
        "Source lengths include the terminator. The last column is the",
        "largest initial cursor for which the new end still fits in one byte.",
        "",
        "| Game | Index | Directory word | Source | File offset | Bytes | Records | Queued | Latest start |",
        "| --- | ---: | --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]
    for group in data["entries"]:
        for row, span in zip(group["streams"], group["ranges"], strict=True):
            lines.append(f"| {group['game']} | {row['index']} | `{row['word']}` | `{row['source']}` | "
                         f"`{span['fileOffset']}` | {span['length']} | {len(row['records'])} | "
                         f"{row['cursor']} | {row['lastSafe']} |")
    sizes = [sum(r["length"] for r in g["ranges"]) for g in data["entries"]]
    tail = [g["unassigned"] for g in data["entries"]]
    grant = data["x3"]
    lines += [
        "",
        f"The streams occupy {sizes[0]} bytes in X2 and {sizes[1]} bytes in X3.",
        f"These reads do not establish the meaning of the next {tail[0]} and",
        f"{tail[1]} bytes respectively, up to the search bounds. The [receipt](observed.json)",
        "lists each record as source, buffer offset, destination word and length.",
        "It includes the hash of each source range. Directory words are already",
        "in the listings. Literal contents stay in the private images.",
        "",
        "## Three games, one boundary",
        "",
        "A single artificial packet ending at 254 or 255 produces one DMA",
        "request in each game. At 256 the worker leaves X unchanged and",
        "writes no registers. The 255 case is a byte-width test with odd length.",
        "",
        "The [X2 screen test](../../../tools/parity/test_x2_bank00_select.py)",
        "reaches 160 bytes on visit 2 of its complete path. Calling the writers",
        "for selectors 0 and 1 in sequence gives that end and ten requests.",
        "The remaining two controls call the writers directly with six existing",
        "streams. They test capacity without asserting a screen takes this path.",
        "",
        "| Lists before each drain | Published ends | Bytes | Records | DMA requests |",
        "| --- | --- | ---: | ---: | ---: |",
    ]
    for controls in data["x2"].values():
        for c in controls:
            lines.append("| {} | {} | {} | {} | {} |".format(", ".join(map(str, c["selectors"])),
                         ", ".join(map(str, c["ends"])), c["expanded"], c["records"], c["dma"]))
    lines += [
        "",
        "## X3 ownership loop",
        "",
        "The screen starts at `$00:C203` with phase and substate both 2,",
        "S=`$013B`, P=`$34`, DBR=6, D=0 and `$30`=3. Only bit 6 at the eight",
        "even addresses `$1FBC..1FCA` varies. The CPU builds its own mask at",
        "`$00:A493`. For each owned bit `$00:C32A` calls the producer, `$00:C32E`",
        "saves the task and `$00:C331` restores the loop. The temporary task",
        "at `$1E88` changes from `$0102` to `$0002` to `$0003`. Its saved stack",
        "is `$0130` at `$1E8C`. The scan uses the same direct page throughout.",
        "",
        "At `$00:8103` this control runs the relocated inline worker on shared",
        "WRAM with D=0 and supplies a nonzero `$09CE`. This models one completed",
        "interrupt per wait. It does not run the full interrupt or predict stalls.",
        f"All {grant['maskCount']} masks finished in phase 4 and substate zero.",
        f"The {grant['grants']:,} grants each drained five records. Only the live",
        "pairs establish the interleaving and timing for the measured branches.",
        "",
        "## XSharp planner boundary",
        "",
        "The [X2 planner](../../../XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs)",
        "at `3f93d11e` accepts explicit payload sizes. An isolated .NET 9 build",
        "uses a fresh clock, no general uploads and no pending palette or audio.",
        "The empty vector still schedules one transfer for OAM. Subtract that",
        "one to compare inline counts. Clock values below come from XSharp alone.",
        "",
        "| Input | Expanded bytes | Tile records | All transfers | Elapsed master cycles |",
        "| --- | ---: | ---: | ---: | ---: |",
    ]
    for k, (size, count, r) in data["planner"]["rows"].items():
        lines.append(f"| {k} | {size} | {count} | {r[0] if r else 'rejected'} | {r[-1] if r else '—'} |")
    lines += [
        "",
        "## Matching the worker to the planner",
        "",
        "**The planner agrees with the long queue on all ten accepted vectors.**",
        "The same serialized X2 records were supplied in memory at `$7E:F000`",
        "with a word end. For the six streams together X2 issued 26 requests",
        "there and none from `$0600`. The planner returned 27 transfers including",
        "OAM. Compare its tile count to the word-cursor worker. Applying it to",
        "the byte cursor without checking publication would overcount work.",
        "",
        "| Game | Short carry loop at 257 | Long worker | Word end | Long carry loop at 2048 |",
        "| --- | --- | --- | --- | --- |",
    ]
    for game, d in data["queues"].items():
        start, _, off = WIDE[game]
        lines.append(f"| {game} | `{d['short257']}` | `{asm.label(start)}` | `${off:02X}` | "
                     f"`{d['long']['end2048'][2]}` |")
    lines += [
        "",
        "With a short end of 1 and a synthetic count of 253 the worker issues",
        "one request before adding the length to 4 and branching to itself on",
        "carry. With a word end of 2047 all three long workers return after",
        "eight requests. At 2048 the eighth request precedes the carry loop",
        "and the cursor stays published. Each probe stops on the first repeated",
        "branch. These are direct worker inputs. Ordinary gameplay reaching",
        "either invalid boundary has not been established.",
        "",
        "The planner rejects a zero payload or an expanded end at 2048 before",
        "advancing the clock. The zero payload was tested only in .NET. The",
        "planner is disconnected from default pacing. Transfer counts alone",
        "do not validate the cost model or establish a gameplay failure.",
        "",
        "## Regeneration",
        "",
        "Run `python -B tools/parity/native_select_packets.py` with the three",
        "project revisions. Add `--compare-managed` to build the four recorded",
        "sources in a temporary directory and repeat the planner checks.",
        "Add `--write` to regenerate the files. Without the managed option",
        "the program reuses the recorded counts and source identities.",
        "",
    ]
    return "\n".join(lines)


def documents(data):
    return {"observed.json": json.dumps(data, indent=2)+"\n", "README.md": render(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    prior = None if args.compare_managed else json.loads((DEST/"observed.json").read_bytes())["planner"]
    result = study({g: asm.load_game(g) for g in READERS}, prior)
    asm.verify(documents(result), DEST, args.write)
    print("Checked 19 Stage Select streams, three queue boundaries and 256 X3 masks.")


if __name__ == "__main__":
    main()
