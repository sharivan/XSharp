"""Verify stage palette selectors and ordered CPU copies. Emit read receipts, never color values."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
from hashlib import sha1, sha256
from io import BytesIO
import json
from struct import pack
from zipfile import ZipFile

import annotated_routines as asm
import native_checkpoints as checkpoints
import native_placements as placements
from native_probe import Probe
from native_object_programs import intervals


DEST = asm.ROOT / "docs/parity/native-stage-palettes"


@dataclass(frozen=True)
class Profile:
    root: int
    stage: int
    selector: int
    source_bank: int
    slot: int
    player: int
    camera: int
    events: int
    checkpoint: int
    resume: int
    call: int
    loader: int
    copy: int
    reverse: int
    forward: int
    review: str


GAMES = {
    "X1": Profile(0x86A260, 0x1F7A, 0x1F0A, 0x85, 0x1D08, 0x0BA8, 0x1E48, 0x80D3B1,
                  0x809DB4, 0x809DD0, 0x809E72, 0x80B4FD, 0x80B56B, 0x83FE2F, 0x83FE36, "x1-service-80b4f3"),
    "X2": Profile(0x069DD1, 0x1FAD, 0x1F1A, 0x05, 0x1D18, 0x09D8, 0x1E58, 0x00D05E,
                  0x009D6E, 0x009D95, 0x009F2A, 0x00B1B2, 0x00B222, 0x01FDDF, 0x01FDE6, "x2-dynamic-trigger"),
    "X3": Profile(0x06A172, 0x1FAE, 0x1F1A, 0x0C, 0x1D18, 0x09D8, 0x1E58, 0x00DB5D,
                  0x00A1D0, 0x00A201, 0x00A2E6, 0x00B684, 0x00B6F4, 0x39C04D, 0x39C054, "x3-shared-00b67a"),
}


@dataclass(frozen=True)
class Request:
    stage_word: int
    selector_word: int
    start: int
    transfers: tuple

    @property
    def length(self):
        return 3 * len(self.transfers) + 2


def _relative(root, offset):
    if not 0 <= offset < 0x10000 - (root & 0xFFFF):
        raise ValueError("Palette offset leaves the directory bank")
    return root + offset


def resolve(image, spec, stage, selector, extra):
    """Read one reachable pair of relative words and the three-byte entries through the sentinel."""
    word = checkpoints.word
    root = spec.root
    size = word(image, root)
    if not 2 <= size <= 0x200 or size & 1:
        raise ValueError("Invalid stage directory size")
    if not 0 <= stage < size // 2 or not 0 <= selector <= 15:
        raise ValueError("Unsupported stage or selector")
    if extra not in (0, 5) or (extra and (spec != GAMES["X1"] or stage not in (4, 6))):
        raise ValueError("Unverified palette displacement")
    first = _relative(root, stage * 2)
    offset = word(image, first)
    if offset < size or offset & 1:
        raise ValueError("Invalid stage displacement")
    second = _relative(root, offset + 2 * (selector + extra))
    start = _relative(root, word(image, second))
    cursor = start
    transfers = []
    while (source := word(image, cursor)) != 0xFFFF:
        index = word(image, cursor + 2) & 255
        if len(transfers) >= 8 or not source & 0x8000 or index > 0x70 or index & 15:
            raise ValueError(f"Unreviewed stage palette entry at {asm.label(cursor)}")
        bus = spec.source_bank << 16 | source
        asm.read(image, bus, 32)
        transfers.append((bus, 0x0300 + 2 * index))
        cursor = _relative(root, cursor + 3 - root)
    return Request(first, second, start, tuple(transfers))


def _ordered_reads(req):
    # Word reads overlap by one byte. The low destination index is masked from the second word.
    expected = []
    for ptr in (req.stage_word, req.selector_word):
        expected.extend((ptr, ptr + 1))
    pos = req.start
    for source, _ in req.transfers:
        expected.extend(range(pos, pos + 4))
        expected.extend(range(source, source + 32))
        pos += 3
    return expected + [pos, pos + 1]


class Reader(Probe):
    def __init__(self, image, spec, stage, extra):
        super().__init__(image, db=spec.root >> 16)
        self.spec = spec
        self.reads = []
        self.put(spec.stage, stage)
        if extra:
            self.put(0x1F95 if stage == 4 else 0x1F8F, 0x4000, 2)

    def byte(self, addr):
        if addr & 0x8000 and self.trace and self.spec.loader <= self.trace[-1] <= self.spec.copy:
            self.reads.append(addr)
        return super().byte(addr)

    def check(self, entry, selector, req, stop=()):
        spec = self.spec
        previous = self.word(0xA1)
        page = self.d
        self.reads.clear()
        self.run(entry, stop=stop, limit=2500)
        if self.reads != _ordered_reads(req):
            raise ValueError(f"Unexpected source read order at {asm.label(req.start)}")
        if (self.trace.count(spec.loader), self.byte(spec.selector), self.word(0xA1),
                self.db, self.m, self.ix, self.s, self.d) != (
                    1, selector, (previous + 1) & 65535, spec.root >> 16, 8, 8, 0x1FF, page):
            raise ValueError("Incorrect selector, request counter or caller register restoration")
        actual = [(a, v) for a, v in self.writes if 0x300 <= a & 0xFFFF < 0x500]
        expected = [(spec.source_bank << 16 | (dest + j), b) for source, dest in req.transfers
                    for j, b in enumerate(asm.read(self.image, source, 32))]
        if actual != expected or self.trace.count(spec.copy) != len(req.transfers) * 16:
            raise ValueError("Incorrect stage palette writes")


def _extras(game, stage):
    return (0, 5) if game == "X1" and stage in (4, 6) else (0,)


def crossings(image, game, packages):
    """Exercise actual event slots from equality through the negative side and back to equality."""
    spec = GAMES[game]
    for stage, (_, _, events) in enumerate(placements.decode_directory(image, placements.DIRECTORIES[game])):
        for row in events:
            if row.kind != 2 or row.selector not in (0x17, 0x1A):
                continue
            for extra in _extras(game, stage):
                p = Reader(image, spec, stage, extra)
                d = spec.slot
                p.put(d, 1)
                p.put(d + 10, row.selector)
                p.put(d + 11, row.parameter)
                for base in (d, spec.player, spec.camera):
                    p.put(base + 5, row.x, 2)
                    p.put(base + 8, row.y, 2)
                axis = 5 if row.selector == 0x17 else 8
                point = p.word(d + axis)
                for backward in (True, False):
                    # Admission on equality, then one unchanged visit on the negative side.
                    p.run(spec.events, limit=500)
                    if spec.loader in p.trace or p.word(d) != 0x0201 or p.byte(d + 2) != (0 if backward else 2):
                        raise ValueError("Initial or unchanged side dispatched an unexpected handler")
                    p.put(spec.player + axis, (point - int(backward)) & 65535, 2)
                    selector = row.parameter >> 4 if backward else row.parameter & 15
                    req = resolve(image, spec, stage, selector, extra)
                    previous = row.parameter & 15 if backward else row.parameter >> 4
                    before = packages[stage, previous, extra][0]
                    _seed(p, before)
                    p.put(spec.selector, previous)
                    p.check(spec.events, selector, req)
                    if (spec.reverse if backward else spec.forward) not in p.trace or p.byte(d + 2) != 2 * int(backward):
                        raise ValueError("Side or palette handler mismatch")
                    direction = "reverse" if backward else "forward"
                    case = _transition(p, game, stage, row, extra, direction, previous, selector, packages, req)
                    yield (stage, selector, extra), req, direction, row.address, case


def restarts(image, game):
    """Resolve the checkpoint byte in ROM, then resume at the palette JSR after resource waits."""
    spec = GAMES[game]
    for stage, index, _, _, record in checkpoints.directory(image, checkpoints.LAYOUTS[game]):
        for extra in _extras(game, stage):
            p = Reader(image, spec, stage, extra)
            p.put(spec.stage + 7, index)
            p.run(spec.checkpoint, stop=(spec.resume,))
            selector = asm.read(image, record + 2, 1)[0]
            if p.byte(spec.selector) != selector:
                raise ValueError("Unexpected checkpoint palette selector")
            req = resolve(image, spec, stage, selector, extra)
            p.check(spec.call, selector, req, (spec.call + 3,))
            yield (stage, selector, extra), req, "checkpoint", record, None


def _rgba(word, index):
    """Compare only the exporter's map representation. Index zero of each 16-entry row is transparent."""
    if index % 16 == 0:
        return 0
    return 0xFF000000 | (word & 31) << 3 | (word & 0x03E0) << 6 | (word & 0x7C00) << 9


def _seed(cpu, colors):
    """Use the previous package snapshot as an explicit starting fixture for one crossing."""
    for i, rgba in enumerate(colors):
        word = (rgba >> 3 & 31) | (rgba >> 6 & 0x03E0) | (rgba >> 9 & 0x7C00)
        if _rgba(word, i) != rgba:
            raise ValueError("Package entry cannot be projected to the native map representation")
        cpu.put(0x300 + 2 * i, word, 2)


def _bindings(archive, game, stage):
    result = {}
    for extra in _extras(game, stage):
        layers = []
        for name in ("Foreground", "Background"):
            key = f"palettes/{name}Palette{'Alternate' if extra else ''}.json"
            colors = json.loads(archive.read(key))["colors"]
            if len(colors) != 256:
                raise ValueError("Expected full package palette")
            layers.append(tuple(int(value[1:], 16) for value in colors[:128]))
        if layers[0] != layers[1]:
            raise ValueError("Package layers need separate lower-palette comparisons")
        result[extra] = layers[0]
    return result


def _packages(game, root):
    """Collect palette bindings for all object and background combinations, in memory only."""
    result = {}
    count = 0
    for stage in range(14 if game == "X3" else 13):
        with ZipFile(root / game / f"{stage:02d}.xlevel") as archive:
            level = json.loads(archive.read("level.json"))
            if (level["game"], level["stageId"], level["sourceSha1"].lower()) != (game, stage, asm.REVISIONS[game]):
                raise ValueError("Package references another game, stage or revision")
            cache = {None: _bindings(archive, game, stage)}
            for state in json.loads(archive.read("resources/index.json")):
                path = state["path"]
                if path not in cache:
                    with ZipFile(BytesIO(archive.read(path))) as snapshot:
                        cache[path] = _bindings(snapshot, game, stage)
                for extra, colors in cache[path].items():
                    key = (stage, state["palette"], extra)
                    first, pairs = result.setdefault(key, (colors, set()))
                    if colors != first:
                        raise ValueError("Palette varies independently with object or background selection")
                    pair = state["objectTile"], state["backgroundTile"]
                    if pair in pairs:
                        raise ValueError("Duplicate resource combination")
                    pairs.add(pair)
                    count += 1
    return result, count


def _digest(values):
    return sha256(pack("<128I", *values)).hexdigest()


def _transition(cpu, game, stage, row, extra, direction, previous, selector, packages, req):
    before, sources = packages[stage, previous, extra]
    target, destinations = packages[stage, selector, extra]
    obj, bg = min(sources & destinations)
    observed = tuple(_rgba(cpu.word(0x300 + 2 * i), i) for i in range(128))
    different = [i for i in range(128) if observed[i] != target[i]]
    touched = {i for _, dest in req.transfers for i in range((dest - 0x300) // 2, (dest - 0x300) // 2 + 16)}
    if not touched.isdisjoint(different):
        raise ValueError("Exporter and native list differ on a written entry")
    ident = f"{game}-{stage:02X}-{row.index:03d}-{direction[0].upper()}{int(bool(extra))}"
    axis = "X" if row.selector == 0x17 else "Y"
    coordinate = row.x if axis == "X" else row.y
    reverse = direction == "reverse"
    return dict(id=ident, game=game, stage=stage, eventIndex=row.index, eventAddress=asm.label(row.address),
                eventFileOffset=f"{asm.offset(row.address):06X}", kind=row.kind, selector=row.selector,
                parameter=row.parameter, x=row.x, y=row.y, axis=axis, direction=direction,
                axisBefore=coordinate - int(not reverse), axisAfter=coordinate - int(reverse),
                objectTile=obj, backgroundTile=bg, fromPalette=previous, toPalette=selector,
                alternate=bool(extra), weapon={4: "shotgun_ice", 6: "storm_tornado"}[stage] if extra else None,
                slot=f"{cpu.spec.slot:04X}", eventEntry=asm.label(cpu.spec.events),
                branch=asm.label(cpu.spec.reverse if reverse else cpu.spec.forward),
                selectorWord=asm.label(req.selector_word), program=asm.label(req.start),
                programFileOffset=f"{asm.offset(req.start):06X}",
                writtenRows=sorted({(d - 0x300) // 32 for _, d in req.transfers}),
                differentIndices=different, firstWram=asm.label(0x7E0300 + 2 * different[0]) if different else None,
                beforeSha256=_digest(before), nativeSha256=_digest(observed), packageSha256=_digest(target))


def transition_cases(game, image, *, root=placements.LEVELS):
    """Return the two directions of every placed palette marker and all supported X1 inventory states."""
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} revision")
    packages, _ = _packages(game, root)
    return [case for *_, case in crossings(image, game, packages)]


def cf0(image):
    """The X2 stage-zero owner selects five separately from the crossing and checkpoint directories."""
    spec = GAMES["X2"]
    cpu = Reader(image, spec, 0, 0)
    cpu.d = 0x0D18
    cpu.run(0x07935D, stop=(0x079362,))
    req = resolve(image, spec, 0, 5, 0)
    cpu.check(0x079377, 5, req)
    return (0, 5, 0), req, "cf0", 0x07935D, None


def _verify_written_rows(image, req, package):
    # Only the final write to each destination controls the result.
    last = {dest: source for source, dest in req.transfers}
    for dest, source in last.items():
        begin = (dest - 0x0300) // 2
        expected = tuple(_rgba(checkpoints.word(image, source + i * 2), i) for i in range(16))
        if package[begin:begin + 16] != expected:
            raise ValueError("The exported selector disagrees with a written row")


def _sources(image, requests):
    by_kind = {"directory": set(), "program": set(), "source": set()}
    for req in requests:
        by_kind["directory"].update(((req.stage_word, 2), (req.selector_word, 2)))
        by_kind["program"].add((req.start, req.length))
        by_kind["source"].update((source, 32) for source, _ in req.transfers)
    spans = []
    occupied = set()
    for kind, records in by_kind.items():
        for span in intervals(image, records):
            start = int(span["fileOffset"], 16)
            covered = range(start, start + span["length"])
            if not occupied.isdisjoint(covered):
                raise ValueError("Overlapping stage palette receipts")
            occupied.update(covered)
            spans.append(dict(kind=kind, **span))
    return spans


def _record(req):
    return dict(address=asm.label(req.start), length=req.length,
                transfers=[dict(source=asm.label(src), destination=asm.label(0x7E0000 | dest))
                           for src, dest in req.transfers])


def describe(game, image, *, root=placements.LEVELS):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} revision")
    spec = GAMES[game]
    packages, bindings = _packages(game, root)
    observations = list(restarts(image, game))
    observations.extend(crossings(image, game, packages))
    if game == "X2":
        observations.append(cf0(image))
    counts, transfers = Counter(), Counter()
    selectors, programs, cases = {}, {}, []
    uses = defaultdict(lambda: defaultdict(list))
    for key, req, route, location, case in observations:
        if selectors.setdefault(key, req) != req:
            raise ValueError("A stage, selector and inventory state reached two lists")
        counts[route] += 1
        transfers[route] += len(req.transfers)
        programs[req.start] = _record(req)
        uses[key][route].append(asm.label(location))
        if case:
            cases.append(case)
    if len({c["id"] for c in cases}) != len(cases):
        raise ValueError("Non-unique transition identifier")
    for key, (package, _) in packages.items():
        _verify_written_rows(image, selectors[key], package)
    rows = []
    for (stage, selector, extra), req in sorted(selectors.items()):
        key = stage, selector, extra
        rows.append(dict(stage=stage, selector=selector, extra=extra, stageWord=asm.label(req.stage_word),
                         selectorWord=asm.label(req.selector_word), program=asm.label(req.start),
                         packaged=key in packages, evidence=dict(uses[key])))
    first = min(programs)
    stage_words = {req.stage_word for req in selectors.values()}
    selector_words = {req.selector_word for req in selectors.values()}
    if stage_words != set(range(spec.root, spec.root + checkpoints.word(image, spec.root), 2)):
        raise ValueError("Unverified stage word")
    holes = [asm.label(ptr) for ptr in range(max(stage_words) + 2, first, 2) if ptr not in selector_words]
    ranges = _sources(image, selectors.values())
    changes = [case for case in cases if case["differentIndices"]]
    return dict(schemaVersion=1, game=game, romSha1=asm.REVISIONS[game], root=asm.label(spec.root),
                loader=asm.label(spec.loader), eventScan=asm.label(spec.events),
                checkpointEntry=asm.label(spec.checkpoint), checkpointStop=asm.label(spec.resume),
                checkpointCall=asm.label(spec.call), stageWords=len(stage_words), selectorWords=len(selector_words),
                unclaimedWords=holes, requests=dict(counts), transfers=dict(transfers), bindings=bindings,
                packageKeys=len(packages), transitions=len(cases), differences=len(changes), selectors=rows,
                programs=[programs[k] for k in sorted(programs)], ranges=ranges), changes


def _statistics(report):
    sizes = Counter()
    for span in report["ranges"]:
        sizes[span["kind"]] += span["length"]
    return sizes


def render(reports, changes):
    lines = [
        "# Stage palette changes", "",
        "The native handler copies only the rows named by the selected list. A package can instead "
        "replace the entire palette with a prepared snapshot. The table compares both outcomes from "
        "the same starting snapshot. Each case runs the event dispatcher against the approved USA "
        "image, with an explicit starting side and inventory.", "",
        "| Game | Placed lines | Crossings checked | Matching | Differing | Differing entries |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for report in reports:
        game = report["game"]
        markers = {item for row in report["selectors"] for item in row["evidence"].get("forward", ())}
        count, diff = report["transitions"], report["differences"]
        entries = sum(len(case["differentIndices"]) for case in changes if case["game"] == game)
        lines.append(f"| [{game}]({game.lower()}.json) | {len(markers)} | {count} | "
                     f"{count - diff} | {diff} | {entries} |")
    lines += [
        "", "**Every differing entry belongs to a row the native handler retained.** On rows the CPU "
        "actually writes, the final values agree with the corresponding package after projection to "
        "the map format. This isolates the effect of history. The initial palette is the snapshot "
        "for the opposite side of the line. A prior animation or a different approach can change "
        "the live starting state.", "",
        "[Difference manifest](differences.json) · [Generator](../../../tools/parity/native_stage_palettes.py) · "
        "[Tests](../../../tools/parity/test_native_stage_palettes.py)", "",
        "## Repeatable examples", "",
        "For each case, arm the marker on the first side and move to the second coordinate on the "
        "listed axis. Keep the other player coordinate equal to the event position. These direct "
        "event-slot probes place the camera at the same position as the marker to retain it. "
        "Numbers in the table are decimal except addresses and case IDs.", "",
        "| Case | Event | Position | Crossing | Palette | First differing WRAM word | Differing entries |",
        "| --- | --- | --- | --- | --- | --- | ---: |",
    ]
    for case in changes:
        lines.append(f"| {case['id']} | {case['eventAddress']} | {case['x']}, {case['y']} | "
                     f"{case['axis']} {case['axisBefore']} → {case['axisAfter']} | "
                     f"{case['fromPalette']} → {case['toPalette']} | {case['firstWram']} | "
                     f"{len(case['differentIndices'])} |")
    lines += [
        "", "Case IDs contain the game, hexadecimal stage, decimal placement index, direction "
        "F (forward) or R (reverse), and inventory 0 (ordinary) or 1 (alternate). For X1 stage "
        "$04 the alternate requires Shotgun Ice. Stage $06 uses Storm Tornado. Only X1 tries "
        "both inventory settings. The paired control runs X2 stage $02 (Wire Sponge) and X3 "
        "stage $05 (Volt Catfish) show no difference on any of their tested marker crossings.", "",
        "For **X1-06-004-F0**, the player crosses X=416 at Y=800. The marker at $85:94F4 selects "
        "four after zero. Without Storm Tornado, both selectors point to $86:A38D. Its sole "
        "transfer updates row seven. Package selector four also differs in retained entries "
        "beginning at $7E:0344. Verify the actual approach and animation phase before treating "
        "a snapshot difference as a screen defect.", "",
        "## ROM evidence", "",
        "All file offsets use headerless images. The three JSON files list the measured selectors, "
        "placement and checkpoint addresses, programs, ordered sources, destinations and SHA-256 "
        "receipts. Aliased selector words and shared source rows count once per game. Other "
        "inventories may already cover some of these bytes.", "",
        "| Game | USA SHA-1 | Root | Stage words | Selector words | Lists | Directory bytes | List bytes | Source bytes |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for report in reports:
        game = report["game"]
        sizes = _statistics(report)
        review = GAMES[game].review
        link = f"../native-code/{game.lower()}/{review}.md"
        lines.append(f"| [{game}]({link}) | `{report['romSha1']}` | {report['root']} | "
                     f"{report['stageWords']} | {report['selectorWords']} | {len(report['programs'])} | "
                     f"{sizes['directory']} | {sizes['program']} | {sizes['source']} |")
    lines += [
        "", "Each type 2 ID $17 or $1A uses the player’s X or Y. Admission on equality establishes "
        "the nonnegative side. A coordinate one unit less than the marker selects the high parameter nibble. "
        "Staying there does nothing. Returning to equality selects the low nibble. The probes "
        "use the full ordinary event scans and verify the effective data reads, including the "
        "overlap of consecutive word loads in each three-byte transfer entry.", "",
        "| Game | Event scan | Checkpoint selection | Palette JSR | Requests from checkpoints | All requests | "
        "32-byte copies | Package bindings |",
        "| --- | --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]
    for report in reports:
        lines.append(f"| {report['game']} | {report['eventScan']} | {report['checkpointEntry']} to "
                     f"{report['checkpointStop']} exclusive | {report['checkpointCall']} | "
                     f"{report['requests']['checkpoint']} | {sum(report['requests'].values())} | "
                     f"{sum(report['transfers'].values())} | {report['bindings']} |")
    lines += [
        "", "Checkpoint trials run the [record lookup](../native-checkpoints/README.md), then resume "
        "at the stage palette JSR after intervening resource waits. X2 also has a selector five "
        "witness for [CF-0](../native-code/x2/x2-shared-07a3c4.md). Execute $07:935D to before "
        "$07:9362 and resume at $07:9377 with stage zero. This isolates the separate resource request.", "",
        "The service works with D zero and M16/X16. It adds two offsets to the same directory "
        "base. X1 adds ten to the selector byte displacement when the applicable inventory word "
        "has bit 14 set. X2 and X3 unconditionally skip the adjacent adjustment. Source banks are "
        "$85, $05 and $0C. After each copy DBR returns to $86, $06 or $06 respectively. An entry "
        "with source $FFFF ends the list. The service increments the word at $00A1 even for "
        "an empty list or unchanged selector. Downstream consumers may inspect its two bytes separately.", "",
        "X2 stage $0B selector two writes row two twice. The last write wins. X3 stage $04 "
        "checkpoint selector seven and stage $05 selector one both use $06:A1D4. No measured "
        "path selects the words at $06:A1D8, $06:A204 or $06:A20C. The final word is $FFFF "
        "and was never followed as an offset.", "",
        "## Package comparison and limits", "",
        "[MMXCore.LoadPaletteDynamic](../../../MegaEDXCore/MegaEDX/MMXCore.cs) processes selectors "
        "from zero through the requested index. [The exporter](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) "
        "builds the X1 alternate using a five-word displacement. "
        "[ChangeDynamicPropertyTrigger](../../../XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs) "
        "assigns the requested value. [SetPackageResources](../../../XSharp/Engine/BaseEngine.cs) "
        "can skip an unchanged state. [SelectGraphics](../../../XSharp/Engine/IO/JsonLevelLoader.cs) "
        "binds the selected layer pair. The comparison uses committed package snapshots and native "
        "instructions. It does not run the managed dispatcher or display pipeline.", "",
        "Every object and background combination for a given package selector and inventory has "
        "the same lower 128 palette entries on both layers. The manifest chooses the lowest common "
        "object and background pair for each transition. To reproduce the digest, encode the 128 "
        "packed ToRgba values as little-endian unsigned 32-bit integers and compute SHA-256. Each "
        "row’s index zero is projected to transparent zero. This omits the hardware backdrop, bit "
        "15, animation overlays and sprite palettes. No color data is emitted.", "",
        "The API `transition_cases(game, image)` also returns matching controls. The command "
        "`python -B tools/parity/native_stage_palettes.py` checks all three games. Use "
        "`--write` to regenerate the reports with the same local images and level packages.", "",
    ]
    return "\n".join(lines)


def documents(images, *, root=placements.LEVELS):
    reports, changes = [], []
    for game in GAMES:
        report, differences = describe(game, images[game], root=root)
        reports.append(report)
        changes.extend(differences)
    manifest = dict(schemaVersion=1, revisions={r["game"]: r["romSha1"] for r in reports}, cases=changes)
    files = {f"{r['game'].lower()}.json": json.dumps(r, indent=2) + "\n" for r in reports}
    files["differences.json"] = json.dumps(manifest, indent=2) + "\n"
    files["README.md"] = render(reports, changes)
    return files


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate read receipts and the comparison manifest")
    args = parser.parse_args()
    result = documents({g: asm.load_game(g) for g in GAMES})
    asm.verify(result, DEST, args.write)
    print("Verified stage palette requests and compared placed crossings with the level packages.")
