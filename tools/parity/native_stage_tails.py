"""Trace stage DMA source histories from direct requests to the NMI register writes."""
import argparse
from collections import Counter
from hashlib import sha256
import json

import annotated_routines as asm
from native_probe import Probe
import native_object_programs as objects
import native_resource_streams as streams
import native_stage_jobs as jobs

DEST = asm.ROOT/"docs/parity/native-stage-tails"
LIMITS = {"X2": (3, 0x6320, 0x6400), "X3": (0, 0x7DA0, 0x7E00)}


def tail(cpu, game):
    _, start, end = LIMITS[game]
    return bytes(cpu.byte(0x7F0000+i) for i in range(start, end))


class TailWorker(streams.WorkerProbe):
    def __init__(self, game, image):
        super().__init__(game, image)
        _, first, stop = LIMITS[game]
        self.first, self.stop = 0x7F0000+first, 0x7F0000+stop
        self.sites = Counter()

    def _write(self, addr, value, bits):
        if self.first <= addr < self.stop:
            if bits != 8:
                raise ValueError("Expected byte-wide staging writes")
            self.sites[asm.label(self.trace[-1])] += 1
        super()._write(addr, value, bits)


class History:
    def __init__(self, game, image, fill):
        self.game = game
        self.image = image
        self.p = Probe(image, db=6, s=0x2FF)
        self.status = jobs.PROFILES[game]
        self.worker = streams.WORKERS[game]
        self.object = objects.PROFILES[game]
        self.p.run(0x801A, stop=(0x8047,), limit=6000)
        stage, self.start, self.end = LIMITS[game]
        self.p.put(self.object.stage, stage)
        self.p.put(0x4210, 0)
        for i in range(self.start, self.end):
            self.p.put(0x7F0000+i, (i + fill) & 255)
        self.owners = ["initial"]*(self.end-self.start)
        self.results = []
        self.pending = None
        display = 0x86CD if game == "X2" else 0x86F5
        self.hooks = {display: self.display, self.object.launch: self.request, self.status.suspend: self.wait}
        self.last = tail(self.p, game)

    def display(self, c):
        # The direct reset ends in a tail jump to the scheduler. Keep its real WRAM stores.
        helper = Probe(self.image, db=c.db, d=c.d, s=0x1FF)
        helper._ram = c._ram
        helper.run(0x86CD if self.game == "X2" else 0x86F5,
                   stop=(self.status.suspend,), limit=1000)
        if helper.pc != self.status.suspend or tail(c, self.game) != self.last:
            raise ValueError("Unexpected display reset")
        self.wait(c)

    def request(self, c):
        if self.pending is not None or c.word(0xF9) or c.byte(0xA4):
            raise ValueError(f"Unexpected staging start {c.word(0xF9):04X}, queue {c.byte(0xA4):02X}")
        origin = c.word(0x10)
        self.pending = (origin, c.byte(0x98))
        c.put(0xF5, 1, 2)

    def wait(self, c):
        if self.pending is None:
            return self.drain()
        origin, index = self.pending
        self.pending = None
        _, start, end = LIMITS[self.game]
        _, _, size = streams.descriptor(self.game, self.image, index)
        before = tail(c, self.game)
        if before != self.last:
            raise ValueError("Untracked write before launch")
        cpu = TailWorker(self.game, self.image)
        cpu._ram = c._ram
        cpu.run(self.worker.entry, stop=(self.worker.retire,), limit=90*size+256)
        written = [addr for addr, _ in cpu.writes if 0x7F0000 <= addr < 0x7F8000]
        if (cpu.pc != self.worker.retire or c.word(0xF5) or c.word(0xF9) != size
                or written != list(range(0x7F0000, 0x7F0000+size))):
            raise ValueError(f"Unexpected job extent {index:02X}")
        after = tail(c, self.game)
        count = max(0, min(end,size)-start)
        self.last = after
        if sum(cpu.sites.values()) != count or before[count:] != after[count:]:
            raise ValueError("Unwritten tail changed")
        self.owners[:count] = [f"{index:02X}"] * count
        self.results.append(dict(name=self.name, list=f"06:{origin:04X}", resource=f"{index:02X}",
                                 written=size, tailWrites=count, sites=dict(cpu.sites), owner=self.ranges(),
                                 before=sha256(before).hexdigest(), after=sha256(after).hexdigest(),
                                 dma=[]))

    def ranges(self):
        result = []
        for pos, owner in enumerate(self.owners, self.start):
            if not result or result[-1]["owner"] != owner:
                result.append(dict(first=f"7F:{pos:04X}",owner=owner,count=0))
            result[-1]["count"] += 1
        return result

    def drain(self):
        cursor = self.p.byte(0xA4)
        if not cursor:
            return
        if not self.results or cursor & 7:
            raise ValueError("Invalid $0500 queue")
        q = Probe(self.image, db=0, s=0x1FF)
        q._ram = self.p._ram
        old = tail(q, self.game)
        q.run(0x7E2239, stop=(0x7E227F,))
        regs = {}
        rows = []
        for addr, value in q.writes:
            regs[addr] = value
            if addr == 0x420B:
                def word(address):
                    return regs[address] | regs[address+1] << 8
                if (value,regs[0x4300],regs[0x4301],regs[0x4304]) != (1,1,24,127):
                    raise ValueError("Expected channel zero and bank $7F")
                rows.append(dict(source=f"7F:{word(0x4302):04X}",count=word(0x4305),
                                 destination=f"{word(0x2116):04X}"))
        if q.byte(0xA4) or len(rows)*8 != cursor or tail(q, self.game) != old or old != self.last:
            raise ValueError("Incomplete DMA descriptor pass")
        self.results[-1]["dma"].extend(rows)

    def section(self, name, first, last, extra=None):
        self.name = name
        self.p.run(first, stop=(last,), hooks=self.hooks | (extra or {}), limit=650000)
        if self.p.pc != last or self.pending is not None:
            raise ValueError(f"Unexpected return {self.p.pc:06X}")
        self.drain()
        for addr, _ in self.p.writes:
            if (0x7F0000+self.start <= addr < 0x7F0000+self.end or
                    (addr >> 16) & 127 < 64 and (addr & 65535) in (0x2180, 0x420B)):
                raise ValueError(f"Check intervening write at {addr:06X}")
        if tail(self.p, self.game) != self.last:
            raise ValueError("Untracked change at end of section")


def scenario(game, image, earlier, fill, points):
    """Replay the selected work sections in order, retaining the same WRAM across transitions."""
    h = History(game, image, fill)
    if game == "X2":
        if earlier == "select":
            h.section("select", 0xBCA4, 0xBCE4)
            h.section("presentation", 0xBA2E, 0xBA4E)
        elif earlier != "unknown":
            raise ValueError("Unknown X2 history")
        h.section("entry", 0x972A, 0x976C)
        h.section("mode", 0x97B7, 0x97DB)
        first, last, stage_job, expected = 0x9D67, 0x9F11, "0E", 0x6400
    else:
        if earlier == "stage-01-then-06":
            for stage in (1, 6):
                h.p.put(0x1FAE, stage)
                h.section(f"prior-{stage:02X}", 0x9ABC, 0x9ACD)
            h.p.put(0x1FAE, 0)
        elif earlier != "unknown":
            raise ValueError("Unknown X3 history")
        h.section("entry", 0x9A75, 0x9ACD)
        h.section("mode", 0x9B0A, 0x9B2E)
        first, last, stage_job, expected = 0xA1C9, 0xA2AA, "1B", 0x7E00
    for point in points:
        if not 0 <= point < (6 if game == "X2" else 7):
            raise ValueError("Outside the physical checkpoint row")
        h.p.put(h.object.stage+7, point)
        h.section(f"point-{point}", first, last)
    stage_dma = [row for row in h.results if row["resource"] == stage_job]
    if len(stage_dma) != 1 + (len(points) if game == "X3" else 0):
        raise ValueError("Unexpected number of stage loads")
    for row in stage_dma:
        if (row["tailWrites"] or row["written"] != h.start or row["dma"] != [
                dict(source="7F:0000", count=expected, destination="1100")]):
            raise ValueError("Wrong stage DMA range")
    return dict(history=earlier, pattern=fill, checkpoints=list(points),
                jobs=h.results, finalOwners=h.ranges(), finalHash=sha256(h.last).hexdigest())


def inventory(game, image):
    _, start, end = LIMITS[game]
    direct = jobs.catalogue(game, image)
    resources = []
    for key, listing in direct["lists"].items():
        if listing.get("outputBytes", 0) > start:
            resources.append(dict(resource=listing["resource"], selectors=listing["selectors"],
                                  list=key, writes=min(end, listing["outputBytes"])-start))
    outputs = {f"{i:02X}": streams.descriptor(game, image, i)[2]
               for i in range(streams.WORKERS[game].count)}
    if {i for i, size in outputs.items() if size > start} != {r["resource"] for r in resources}:
        raise ValueError("Unlisted resource at base zero")
    data = objects.catalogue(game, image)
    high = max(r["stagingOffset"]+r["outputBytes"] for row in data["loadSets"] for r in row["records"]
               if not r["bypass"] and r["outputBytes"])
    if high > start:
        raise ValueError("Inspect cumulative object staging writes")
    return dict(revision=asm.REVISIONS[game], first=f"7F:{start:04X}", last=f"7F:{end-1:04X}",
                resources=len(outputs), overlaps=resources, loadSets=len(data["loadSets"]), maxObjectEnd=high)


def measure(game):
    image = asm.load_game(game)
    result = inventory(game, image)
    runs = result["runs"] = []
    if game == "X2":
        runs.append(scenario(game, image, "select", 23, range(6)))
        runs.append(scenario(game, image, "unknown", 23, [3]))
        runs.append(scenario(game, image, "unknown", 181, []))
    else:
        runs.append(scenario(game, image, "unknown", 23, range(7)))
        runs.append(scenario(game, image, "unknown", 181, [3]))
        runs.append(scenario(game, image, "stage-01-then-06", 23, [3]))
    if len({run["finalHash"] for run in runs}) != 3:
        raise ValueError("Expected distinct input histories to survive")
    return result


def documents(data):
    lines = [
        "# DMA reads beyond the final decompressed byte", "",
        "In both USA images the direct load first resets the staging displacement to zero. "
        "The NMI service programs DMA with the list count, including bytes the stage worker never touched. "
        "Retain the staging history when it is known. The observed range alone cannot determine the contents "
        "of uninitialized memory.", "",
        "| Game and stage | Worker | Source beyond output | VRAM words | Extra bytes | Checkpoint selectors |",
        "| --- | --- | --- | --- | ---: | --- |",
    ]
    for game, row in data.items():
        stage, start, end = LIMITS[game]
        lines.append(f"| [{game} {stage:02X}]({game.lower()}.json) | `{asm.label(streams.WORKERS[game].entry)}` "
                     f"| `{row['first']}–{row['last']}` | `{0x1100+start//2:04X}–{0x1100+end//2-1:04X}` "
                     f"| {end-start} | {', '.join(map(str, row['runs'][0]['checkpoints']))} |")
    lines += [
        "", "## X2 stage 03", "",
        "The stage-select request at `$00:BCA6` uses Y=2E and list `$06:F937`. Resource 37 writes "
        "28,160 bytes. All 224 source bytes in question are written by `$00:B2DA`. The rest of the "
        "eight select requests, four presentation requests and common load leave them intact. "
        "The stage-specific request at `$00:9769` selects 0A, resource 0E. It produces 25,376 bytes "
        "but programs a 25,600-byte transfer from `$7F:0000` to VRAM word 1100.", "",
        "Two more loads use resources 0F and 17. The checkpoint section requests 0F, 22, 1C and 0A "
        "for each of the six physical selectors. No worker reaches 6320h. In particular, **resource 0A** "
        "at the checkpoint differs from **list selector 0A** at entry. If selection and presentation are "
        "omitted, both synthetic input patterns survive their stage requests.", "",
        "## X3 stage 00", "",
        "The request at `$00:9ACA` uses Y=04, resource 1B. It programs 32,256 bytes after writing 32,160. "
        "The common resource 0F and the mode requests 0F and 17 stay below the tail. The reload section "
        "orders 0F, 83 and 1B at every physical checkpoint. Only checkpoint 3 also requests 81 after 1B. "
        "The extra load writes 6,496 bytes. Neither the first stage request nor any of the seven reloads "
        "establishes a previous writer.", "",
        "Two different patterns remain different at DMA setup. A separate history control requests stage "
        "01 then 06 before stage 00. Resource 27 writes 96 bytes, then 0D overwrites the first 32. "
        "The final 64 retain the earlier owner. Stores at `$00:B7AC` and `$00:B7EB` cover the ranges. "
        "These two preceding requests test reuse. A normal cold start has no such assumed predecessor.", "",
        "## Which requests can reach these addresses?", "",
        "The table covers every worker resource based at zero. The final column counts the intersection "
        "with the range of interest. Selectors and IDs are hexadecimal.", "",
        "| Game | List selector | Resource | List address | Bytes written in range |",
        "| --- | --- | --- | --- | ---: |",
    ]
    for game, row in data.items():
        for r in row["overlaps"]:
            lines.append(f"| {game} | {', '.join(r['selectors'])} | {r['resource']} | {r['list']} | {r['writes']} |")
    lines.append("")
    for game, row in data.items():
        lines.append(f"- {game} has {row['resources']} worker entries. Across {row['loadSets']} distinct "
                     f"object sets, the maximum exclusive end is {row['maxObjectEnd']:,} bytes.")
    lines += [
        "", "The [object directory](../native-object-programs/README.md) check uses each set's recorded "
        "staging offsets. It cannot exclude unrelated CPU stores or other tasks that start with a nonzero cursor.", "",
        "## Reproduction and boundaries", "",
        "Run `python -B tools/parity/native_stage_tails.py` with both pinned images. Add `--write` to "
        "regenerate the two logs. Each job records the list, resource, output length, store counts, "
        "source owners, before and after SHA-256 digests, DMA source and destination. The logs contain no "
        "decoded graphics. Compare the [editor and reader lengths](../native-stage-jobs/README.md) separately.", "",
        "Start in native mode, decimal clear, D=0, DBR=06 and M8/X8. Run the boot copy at `$00:801A` "
        "through the instruction before `$00:8047`. Provide RDNMI=0 and initialize only the tested range "
        "with `(bank offset + pattern) & 255`. Each history retains one WRAM image. Ranges below give start "
        "and exclusive stop offsets in bank 00.", "",
        "| Game | Selection | Presentation | Entry | Mode | Checkpoint |",
        "| --- | --- | --- | --- | --- | --- |",
        "| X2 | BCA4–BCE4 | BA2E–BA4E | 972A–976C | 97B7–97DB | 9D67–9F11 |",
        "| X3 | none | none | 9A75–9ACD | 9B0A–9B2E | A1C9–A2AA |", "",
        "The X3 history control uses 9ABC–9ACD for each preceding request. Physical checkpoints are injected "
        "in ascending order through `$1FB4` or `$1FB5`. The probes execute the direct list code, resource "
        "worker, display reset and the NMI queue slice `$7E:2239–227E`. Launch and suspension hooks schedule "
        "the worker to completion on shared WRAM, drain the queue at waits or section ends and bypass the "
        "outer scheduler. DMA evidence stops at `$420B`. Display timing, background tasks between these sections, "
        "power-on RAM and later VRAM replacement remain outside the observation. No whole-scene parity follows.",
    ]
    return {"README.md": "\n".join(lines)+"\n", **{
        game.lower()+".json": json.dumps(row, indent=2)+"\n" for game, row in data.items()}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    data = {game: measure(game) for game in LIMITS}
    asm.verify(documents(data), DEST, args.write)
    print("Verified", sum(len(r["jobs"]) for row in data.values() for r in row["runs"]), "worker visits")


if __name__ == "__main__":
    main()
