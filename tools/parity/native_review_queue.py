"""Reconcile the December handoff with the live annotated corpus and isolated tests.

The immutable table identifies the assignments, not today's state. Keep historical
coverage, a decoded entry, an isolated CPU probe and a certified movie distinct.
"""
import argparse
from collections import Counter, defaultdict
from functools import lru_cache
from hashlib import sha256
import importlib
import json
from pathlib import Path
import re
import subprocess
import unittest
from unittest.mock import patch

import annotated_routines as asm
import audit_research_symbols as audit
import native_execution
import native_frontier
import native_port_transfers as ports
import native_pose_programs as poses
import native_animation_graph as clocks
import native_tile_programs as tiles
import native_stage_jobs as stage_jobs
import native_aux_maps as auxiliary
import native_door_maps as doors
import native_stage_palettes as palettes
import native_hdma_tables as hdma
import native_cx4_programs as hg
import native_actor_headers as actor_headers
import native_palette_cycles as cycles
import native_x1_stage01_columns as columns
import native_resource_streams as streams
from native_probe import Probe
import verified_movies

HERE = Path(__file__).resolve().parent
DEST = asm.DEST.parent / "cloud-reviews"
BASE = "6296622899fcf110fd7c283d3690fdb74bfbf6eb"
STUDIO_BASE = "e438a835e50bce3748154b8190f5c7e4cff188a1"
ORIGINAL = {"X1": (316, 194941, 201215), "X2": (327, 228506, 244829), "X3": (318, 232206, 235400)}
HANDOFF = "a07b0b82ffd72bb0e64c32a6bafb711e08e71844caf7adcf7f22e2448a231a2e"
ROW = re.compile(r"\| `([\dA-F]{2}:[\dA-F]{4})` \| (Open|Recheck existing listing) \| (.+) \|")
SITE = re.compile(r"\[(JSR|JSL|JMP|JML) ([\dA-F]{2}:[\dA-F]{4})\]\(\.\./native-code/(x[123])/([a-z0-9-]+)\.md\)")


def assignments(text):
    """Parse the versioned assignment and every example site without guessing callers."""
    result = {}
    game = None
    for line in text.splitlines():
        if re.fullmatch(r"## X[123]", line):
            game = line[-2:]
        elif line.startswith("| `"):
            row = ROW.fullmatch(line)
            if not game or not row:
                raise ValueError(f"Invalid assignment {line}")
            label, state, examples = row.groups()
            key = game, asm.address(label.replace(":", ""))
            if key in result:
                raise ValueError(f"Duplicate assignment {game} {label}")
            sites = {}
            for example in examples.split(", "):
                site = SITE.fullmatch(example)
                if not site or site[3] != game.lower() or not site[4].startswith(site[3] + "-"):
                    raise ValueError(f"Invalid caller for {game} {label}: {example}")
                pc = asm.address(site[2].replace(":", ""))
                if pc in sites:
                    raise ValueError(f"Duplicate caller {example}")
                sites[pc] = (site[1], site[4])
            result[key] = state, sites
    return result


def handoff():
    text = (DEST / "README.md").read_text(encoding="utf-8-sig")
    body = text[text.index("## X1\n"):]
    if sha256(body.encode()).hexdigest() != HANDOFF:
        raise ValueError("The December assignment table changed. Keep the original handoff intact.")
    return assignments(body)


def base_file(path):
    relative = path.relative_to(asm.ROOT).as_posix()
    return subprocess.check_output(["git", "show", f"{BASE}:{relative}"], cwd=asm.ROOT)


def check_base(rows, images):
    """Optional historical audit for checkouts that retain the original handoff commit."""
    catalog = json.loads(base_file(asm.DEST / "ranges.json"))["entries"]
    if Counter(row["game"] for row in catalog) != Counter({g: n[0] for g, n in ORIGINAL.items()}):
        raise ValueError("Unexpected base corpus")
    covered = defaultdict(set)
    for record in catalog:
        game = record["game"]
        if record["romSha1"] != asm.REVISIONS[game]:
            raise ValueError(f"Wrong base revision for {record['document']}")
        for span in record["ranges"]:
            covered[game].update(audit.verify(images[game], span["address"], span["length"],
                                             span["sha256"], record["document"]))
    indexes = {g: base_file(asm.DEST / f"{g.lower()}-calls.md").decode() for g in ORIGINAL}
    for (game, pc), (state, _) in rows.items():
        line, = (line for line in indexes[game].splitlines() if line.startswith(f"| `{asm.label(pc)}` |"))
        owners = line.split("|")[2].strip()
        if (owners == "—") != (state == "Open"):
            raise ValueError(f"Wrong base classification at {game} {asm.label(pc)}")
        if state != "Open" and asm.offset(pc) not in covered[game]:
            raise ValueError(f"Missing base range at {game} {asm.label(pc)}")
    if asm.offset(0x08A4D4) in covered["X2"]:
        raise ValueError("The Giga continuation was already in the base routine catalog")
    print(f"Checked {len(catalog)} original range sets and {len(rows)} original call-index decisions.")


def address_key(game, pc):
    return f"{game} {asm.label(pc)}"


def site_records(game, pc, sites, review, calls):
    """Require an actual operand in the cited review, even when another page also owns it."""
    rows = []
    callers = calls.get((pc, asm.offset(asm.storage(game, pc))), set())
    for site, (name, source) in sites.items():
        pos = asm.offset(asm.storage(game, site))
        if pos not in callers or source not in review.owners.get(pos, ()):
            raise ValueError(f"Missing caller {source} at {asm.label(site)} for {address_key(game, pc)}")
        ins = review.by_note[source].get(asm.storage(game, site))
        if ins is None or ins.mnemonic != name or asm.destination(game, ins) != pc:
            raise ValueError(f"Unexpected {name} destination from {asm.label(site)}")
        rows.append({"site": asm.label(site), "fileOffset": f"{pos:06X}", "operation": name,
                     "m": ins.m, "x": ins.x, "review": source})
    return rows


def trace_cases(images, modules, execution=None):
    """Attribute executed instructions only to passing tests with the pinned input.

    A mocked target, an unexecuted stop or a probe with modified ROM bytes is
    never credited. Code fetched from RAM must match a known copy in the image.
    This is instruction reach within tests, not branch coverage.
    """
    identities = {image: (name, image) for name, image in images.items()}
    exact_images = all(type(image) is bytes for image in images.values())
    previous_image = previous_match = None

    def identify(image):
        # A class fixture often reloads the same multi-megabyte cartridge.
        # Compare its complete contents once, then retain the exact immutable
        # object, so only that same instance can reuse the result.
        nonlocal previous_image, previous_match
        if not exact_images or type(image) is not bytes:
            return identities[image] if isinstance(image, bytes) and image in identities else None
        if image is not previous_image:
            previous_match = identities.get(image)
            previous_image = image
        return previous_match

    visits = defaultdict(set)
    suite = unittest.TestSuite()
    for name in modules:
        module = importlib.import_module(name)
        # A previous report may have built a room before Probe.run was
        # instrumented. Replay its setup in the first test that requests
        # it, including fixtures imported from another local test module.
        # Keep library caches and reuse within this suite intact.
        for fixture in vars(module).values():
            if not (callable(getattr(fixture, "cache_info", None)) and
                    callable(getattr(fixture, "cache_clear", None))):
                continue
            owner = getattr(fixture, "__module__", "") or ""
            if owner == name or (owner.startswith("test_") and (HERE / f"{owner}.py").is_file()):
                fixture.cache_clear()
        suite.addTest(unittest.defaultTestLoader.loadTestsFromModule(module))
    run = Probe.run
    # Visits are sets per test. Deduplicate only after cartridge identity and
    # WRAM provenance checks. A new width or branch mask is new evidence.
    recorded = set()

    # Probe already caches immutable ROM within one instance. Reuse the same
    # pure default decode across fresh probes in one test only. Never cache
    # WRAM, a reader override, a comment, or data from an unpinned image.
    decode = asm.decode
    pinned_decode = lru_cache(maxsize=8192, typed=True)(decode)

    class TraceResult(unittest.TestResult):
        case = None

        def startTest(self, test):
            super().startTest(test)
            self.case = test.id()
            recorded.clear()

        def stopTest(self, test):
            self.case = None
            pinned_decode.cache_clear()
            super().stopTest(test)

    result = TraceResult()

    def decode_rom(image, bus, m, x, *args, **kwargs):
        if exact_images and type(image) is bytes and result.case is not None and not args and not kwargs:
            match = identify(image)
            if match is not None:
                return pinned_decode(match[1], bus, m, x)
        return decode(image, bus, m, x, *args, **kwargs)

    def trace(probe, *args, **kwargs):
        out = run(probe, *args, **kwargs)
        # Module and class fixtures run outside any method. Never attribute
        # their work to the previous test or the first method of the next class.
        if result.case is not None and (match := identify(probe.image)) is not None:
            game, _ = match
            for ins in probe.executed.values():
                pc = ins.bus
                if pc in probe.ram_code:
                    source = asm.storage(game, pc)
                    raw = probe.ram_code[pc]
                    if source == pc or not raw or asm.storage(game, pc + len(raw) - 1) != source + len(raw) - 1:
                        continue
                    if asm.read(probe.image, source, len(raw)) != raw:
                        continue
                mask = probe.branch_results.get(pc, 0)
                sample = game, pc, ins.raw, ins.m, ins.x, mask
                if sample in recorded:
                    continue
                recorded.add(sample)
                if execution is not None and not execution.record(game, ins, mask, result.case):
                    continue
                visits[game, pc].add(result.case)
        return out

    with patch.object(Probe, "run", trace), patch.object(asm, "decode", decode_rom):
        suite.run(result)
    if (not result.wasSuccessful() or result.skipped or result.expectedFailures
            or not result.testsRun):
        raise ValueError(f"Probe suite incomplete: {result.errors} {result.failures} {result.skipped}")
    return visits, result.testsRun


def local_flow(game, pc, review):
    """Follow both relative branch arms and the return site of each call.

    Stop at direct jumps, dynamic dispatch, returns and hard CPU boundaries.
    No speculation past an instruction omitted from the canonical catalog.
    """
    todo = [pc]
    seen, missing, exits, dependencies = set(), set(), set(), set()
    while todo:
        site = todo.pop()
        if site in seen:
            continue
        src = asm.storage(game, site)
        if src >> 16 in (0x7E, 0x7F) or not src & 0x8000 or asm.offset(src) not in review.code:
            missing.add(asm.label(site))
            continue
        seen.add(site)
        ins = review.code[asm.offset(src)]._replace(bus=src)
        name = ins.mnemonic
        target = asm.destination(game, ins)
        if name in ("JMP", "JML", "JSR", "JSL"):
            edge = f"{name} {asm.label(target) if target is not None else ins.operand}"
            if name in ("JMP", "JML"):
                exits.add(edge)
                continue
            dependencies.add(edge)
        elif target is not None:
            todo.append(target)
            if name in ("BRA", "BRL"):
                continue
        elif name in asm.TERMINATORS and name != "PLP":
            exits.add(f"{name} {asm.label(site)}")
            continue
        todo.append((site & 0xFF0000) | ((site + len(ins.raw)) & 0xFFFF))
    return dict(localInstructions=len(seen), missing=sorted(missing), exits=sorted(exits),
                calls=sorted(dependencies))


def reconcile(rows, decisions, reviews, calls, visits):
    assigned = {address_key(*key) for key in rows}
    if assigned != set(decisions):
        raise ValueError(f"Missing or unrelated decisions: {assigned ^ set(decisions)}")
    output = []
    for (game, pc), (state, sites) in rows.items():
        key = address_key(game, pc)
        decision = decisions[key]
        action = decision["decision"]
        if action not in (("new",) if state == "Open" else ("reuse", "extend")):
            raise ValueError(f"Contradictory decision for {key}")
        review = reviews[game]
        offset = asm.offset(asm.storage(game, pc))
        owner = decision.get("review", f"{game.lower()}-shared-{pc:06x}")
        if owner not in review.owners.get(offset, set()):
            raise ValueError(f"Missing instruction in {owner} at {key}")
        example = site_records(game, pc, sites, review, calls[game])
        entry = review.by_note[owner].get(asm.storage(game, pc))
        if entry is None:
            raise ValueError(f"Wrong program bank in {owner} at {key}")
        flow = local_flow(game, pc, review)
        tests = sorted(visits.get((game, pc), ()))
        if not tests:
            raise ValueError(f"No isolated regression reached {key}")
        output.append(dict(game=game, entry=asm.label(pc), fileOffset=f"{offset:06X}",
                           romSha1=asm.REVISIONS[game], decision=action, review=owner,
                           m=entry.m, x=entry.x, examples=example,
                           indexedSites=len(calls[game][pc, offset]),
                           contract=asm.text(decision["contract"]), followUp=asm.text(decision["followUp"]),
                           tests=tests, **flow))
    return output


PROBES = ("test_native_rechecks", "test_x1_shared_queue", "test_x2_shared_queue", "test_x3_shared_queue")
COVERAGE = asm.ROOT / "docs/reverse-engineering-coverage.md"
BEGIN = "<!-- native-review-coverage:begin -->"
END = "<!-- native-review-coverage:end -->"


def summarize(audited, reviews, calls, cases, movies):
    """Keep file offsets, reviewed interpretations, test execution and scene parity separate."""
    references = Counter(movie["game"].upper() for movie in movies)
    if references.keys() - ORIGINAL.keys():
        raise ValueError("Unknown game in the scene registry")
    games = {}
    for game, (base_count, base_docs, base_local) in ORIGINAL.items():
        row = audited[game]
        review = reviews[game]
        entries = [case for case in cases if case["game"] == game]
        actions = Counter(case["decision"] for case in entries)
        games[game] = dict(
            sha1=asm.REVISIONS[game], romBytes=row["rom_bytes"],
            baseDocuments=base_count, baseDocumentedBytes=base_docs, baseLocalBytes=base_local,
            documentedBytes=row["xsharp_bytes"], localBytes=row["local_bytes"],
            documents=len(review.by_note), instructionStarts=len(review.code),
            instructionBytes=len(review.covered), pointerSites=len(review.pointer_sites),
            fieldDescriptions=review.fields, directTargets=len(calls[game]),
            targetsWithListing=sum(offset in review.code for _, offset in calls[game]),
            unresolvedTargets=sum(offset not in review.code for _, offset in calls[game]),
            assignments=len(entries), new=actions["new"], extended=actions["extend"],
            reused=actions["reuse"], citedSites=sum(len(case["examples"]) for case in entries),
            entriesReached=sum(bool(case["tests"]) for case in entries),
            casesWithLocalGaps=sum(bool(case["missing"]) for case in entries),
            registeredScenes=references[game])
        r = games[game]
        if not 0 <= r["instructionBytes"] <= r["documentedBytes"] <= r["localBytes"] <= r["romBytes"]:
            raise ValueError(f"Inconsistent byte coverage for {game}")
    return games


def coverage(games):
    total = {key: sum(row[key] for row in games.values())
             for key, value in games["X1"].items() if type(value) is int}
    rows = {**games, "Total": total}
    lines = [
        BEGIN, "## Current audit of the three USA revisions", "",
        "The long-term aim is to account for each image, explain its routines and data, and test the "
        "resulting behavior independently. The [review ledger](parity/cloud-reviews/status.md) links "
        "the December assignments to source listings, isolated regressions and remaining engine work. "
        "See the [engine findings](parity/cloud-reviews/engine-findings.md) for controlled "
        "comparisons with the C# implementation. Use the [bank breakdown](parity/cloud-reviews/banks.md), "
        "[unexplained intervals](parity/cloud-reviews/gaps.md), [additional probes]"
        "(parity/cloud-reviews/follow-ups.md) and [open direct transfers](parity/cloud-reviews/frontier.md) "
        "to plan the next investigation. See [level layout evidence](parity/native-layouts/README.md) "
        "for the structural data included here and the map positions that differ from the export. "
        "The [terrain inventory](parity/native-materials/README.md) follows those IDs to the floor "
        "handlers. The [sprite assembly study](parity/native-sprite-assemblies/README.md) separates "
        "frame pointers from shared records and excludes the unresolved bank tails. "
        "Compare the [initial staging requests](parity/native-stage-jobs/README.md) with the "
        "[dynamic background study](parity/native-tile-programs/README.md) for "
        "tile transfer queues and checkpoint state. See the "
        "[screen transfer inventory](parity/native-screen-transfers/README.md) for "
        "inline words, externally addressed data, aliased suffixes and queue sizes. "
        "The [title input study](parity/native-attract-inputs/README.md) distinguishes controller "
        "visits from elapsed scene frames. "
        "The [dialogue inventory](parity/native-dialogue-programs/README.md) links the message "
        "readers to their inputs and waits. "
        "See the [linked group comparison](parity/native-linked-roles/README.md) for the X2 CF-0 "
        "caller schedule and isolated X3 reader. "
        "The [CX4 window study](parity/native-cx4-windows/README.md) follows the staged edges through the X2 and X3 callers. "
        "The [X3 cursor transitions](parity/native-cx4-preview/README.md) cover two consecutive launches through the CX4. "
        "The [X1 contact rectangles](parity/native-x1-contact-boxes/README.md) link actor stores to the comparator. "
        "The [X2 and X3 observations](parity/native-x23-contact-boxes/README.md) identify which records survive to the reader. "
        "The [edge comparison](parity/native-contact-edges/README.md) tests the three readers and the managed box queries. "
        "The [CX4 input directories](parity/native-cx4-inputs/README.md) connect X2 and X3 queue "
        "writers to CPU port writes and referenced records. "
        "The [HG51B listing](parity/native-cx4-programs/README.md) counts decoded program spans "
        "in the byte union. The [separate probes](parity/native-cx4-programs/segments.md) measure "
        "the device's word addresses independently of 65C816 instruction visits. "
        "The dated audits below this section are historical snapshots.", "",
        "### Verified offsets", "",
        f"Deltas use the {total['baseDocuments']:,} reviews at `{BASE[:12]}`. "
        "The documentation column counts the union of hashed ranges in tracked XSharp reports. "
        "Local evidence adds test assertions, source receipts and catalog code. Each file offset counts "
        "once per image, including mirrored and relocated code. Counts include tables and can overlap the "
        "instruction subset. A missing byte may belong to code, data, padding or media.", "",
        "| Game | Image bytes | Documented | Share | Change | With local evidence | Share | Change |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, row in rows.items():
        size, docs, local = row["romBytes"], row["documentedBytes"], row["localBytes"]
        lines.append(f"| {game} | {size:,} | {docs:,} | {docs / size:.3%} | "
                     f"{docs - row['baseDocumentedBytes']:+,} | {local:,} | {local / size:.3%} | "
                     f"{local - row['baseLocalBytes']:+,} |")
    lines += ["", "### Map and palette reads within the documented bytes", "",
              "The [auxiliary X1 maps](parity/native-aux-maps/README.md) count descriptors outside the "
              "level layout inventory. The [palette study](parity/native-stage-palettes/README.md) "
              "checks selectors, lists and source rows across the three images. Requests include "
              "checkpoints and placed events. Each crossing starts with the package on the previous "
              "side of a line. A difference means that applying the CPU writes to this starting state "
              "leaves a different palette from the destination package. Starting conditions in an "
              "actual scene remain separate. Source ranges can overlap other studies.", "",
              "| Game | Auxiliary X1 bytes | Palette bytes | Lists | Requests | Transfers | Crossings | Differences |",
              "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, row in rows.items():
        lines.append(f"| {game} | {row['auxiliaryMapBytes']:,} | {row['paletteBytes']:,} | "
                     f"{row['palettePrograms']:,} | {row['paletteRequests']:,} | {row['paletteTransfers']:,} | "
                     f"{row['paletteCrossings']:,} | {row['paletteDifferences']:,} |")
    lines += ["", "### Door edits and collision queries", "",
              "The [door probes](parity/native-door-maps/README.md) run the opening, repeated "
              "opening and restore calls in isolation. Variants repeat a placement with a "
              "different progress flag. DMA counts are requests with a controlled camera and "
              "an empty queue. Layout overlap is a subset of the measured ROM bytes. The "
              "global union counts each offset once across all reports. "
              "See the [managed comparison](parity/native-door-geometry/README.md) for scene "
              "aliases and the closing exceptions.", "",
              "| Game | Placements | Scenarios | DMA requests | Source bytes | Also in layouts |",
              "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for game, row in rows.items():
        lines.append(f"| {game} | {row['doorPlacements']:,} | {row['doorScenarios']:,} | "
                     f"{row['doorDmaRequests']:,} | {row['doorSourceBytes']:,} | {row['doorLayoutBytes']:,} |")
    x1 = rows["X1"]
    lines += ["", "### X1 stage 01 map writes and collision", "",
              "The [four-column cycle](parity/native-x1-stage01-columns/README.md) "
              f"compares {x1['stage01ColumnVisits']} dispatch visits and "
              f"{x1['stage01ColumnContacts']:,} contact probes. The "
              f"{x1['stage01ColumnBytes']} bytes at `$86:DE03` describe contact regions. "
              "The map offsets use a separate table. These counts cover a controlled "
              "cycle and the measured descriptors, without certifying a whole scene."]
    lines += ["", "### Actor initialization and palette cycles", "",
              "The [type 3 actor study](parity/native-actor-headers/README.md) counts placed "
              "events that reached the initializer in a controlled first visit. Header bytes "
              "also include direct tests of dispatch slots. A matching resource set supplies "
              "a possible mapping, not proof of its presence during play.", "",
              "The [palette cycles](parity/native-palette-cycles/README.md) cover type 1 ID "
              "`$33`. Counts include directory selectors without placements and the reads before "
              "a probe stopped. Both reports can overlap other documented ranges.", "",
              "| Game | Initializations | Event/set pairs | Distinct headers | Header bytes | Cycle events | Selectors | Cycle bytes |",
              "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, row in rows.items():
        lines.append(f"| {game} | {row['actorInitializations']:,} | {row['actorSetPairs']:,} | "
                     f"{row['actorHeaders']:,} | {row['actorHeaderBytes']:,} | "
                     f"{row['paletteCycleEvents']:,} | {row['paletteCycleSelectors']:,} | "
                     f"{row['paletteCycleBytes']:,} |")
    lines += ["", "### HDMA sources within the documented bytes", "",
              "The [HDMA review](parity/native-hdma-tables/README.md) follows the producers, "
              "descriptors, staged data and channel enables. The counts cover distinct source "
              "bytes in this study. Other reports can describe the same bytes. A hardware "
              "request alone cannot establish the final on-screen color.", "",
              "| Game | Source ranges | Bytes |",
              "| --- | ---: | ---: |"]
    for game, row in rows.items():
        lines.append(f"| {game} | {row['hdmaRanges']:,} | {row['hdmaBytes']:,} |")
    lines += ["", "### Staging streams within the documented bytes", "",
              "The [worker audit](parity/native-resource-streams/README.md) separates selectors, "
              "control and reference bytes, and opaque literal or shared values. The opaque bytes "
              "have verified source boundaries and positions in staging memory. Their eventual "
              "use on screen remains separate. These columns already contribute to the union "
              "above. Repeated selectors on X3 do not duplicate input bytes.", "",
              "| Game | Directory bytes | Control and reference bytes | Opaque input bytes |",
              "| --- | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['resourceDirectoryBytes']:,} | {r['resourceControlBytes']:,} | "
                     f"{r['resourceOpaqueBytes']:,} |")
    lines += ["", "### CPU transfer boundaries within the documented bytes", "",
              "The [port transfer audit](parity/native-port-transfers/README.md) verifies the "
              "source intervals of distinct streams and how their counts and destination fields "
              "are consumed. Opaque bytes have a checked location and length. No credit for "
              "their content or receiving processor behavior follows from these bounds. "
              "The totals above include each interval once.", "",
              "| Game | Directory bytes | Header bytes | Opaque payload bytes |",
              "| --- | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['portDirectoryBytes']:,} | {r['portHeaderBytes']:,} | "
                     f"{r['portOpaqueBytes']:,} |")
    lines += ["", "### Pose transfer requests within the documented bytes", "",
              "The [pose table inventory](parity/native-pose-programs/README.md) follows bounded "
              "relative words to request descriptors. Source intervals assume zero resource "
              "displacement. They include only mapped ROM inputs, with overlaps removed. "
              "Slots include repeated lists, empty lists and candidate tables awaiting caller evidence. "
              "An isolated queue result leaves rendering and scene reachability open.", "",
              "| Game | Tables | With example store | Slots | Control bytes | Opaque ROM bytes |",
              "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['poseTables']:,} | {r['poseInitialized']:,} | "
                     f"{r['poseSlots']:,} | {r['poseControlBytes']:,} | {r['poseOpaqueBytes']:,} |")
    lines += ["", "The [timed animation graphs](parity/native-animation-graph/README.md) distinguish "
              "aliased selectors from distinct rows. Ticks sum a full countdown per unique row, "
              "including the 256 visits required by a zero duration. Open edges stop before an "
              "overlapping field or an address outside the ROM window. Which selectors run during "
              "a particular scene remains a separate question.", "",
              "| Game | Groups | Group and selector pairs | Starts | Rows | Ticks | Open edges |",
              "| --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['clockGroups']:,} | {r['clockPairs']:,} | "
                     f"{r['clockStarts']:,} | {r['clockRows']:,} | {r['clockTicks']:,} | "
                     f"{r['clockOpenEdges']:,} |")
    lines += ["", "### Semantic review", "",
              "Reviews connect decoded control flow to the fields and pointers it consumes. A field "
              "can have several descriptions. The two counts for direct targets use the runtime "
              "destination of a JSR, JSL, JMP or JML found in reviewed code. A listing at an entry "
              "can still have open questions. Additional reviews may expose new targets. "
              "There is no established denominator for semantic coverage across a whole game.", "",
              "| Game | Reviews | Instructions | Code bytes | Pointer sites | Field descriptions | "
              "Direct targets with a listing | Without a listing |",
              "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['documents']:,} | {r['instructionStarts']:,} | "
                     f"{r['instructionBytes']:,} | {r['pointerSites']:,} | {r['fieldDescriptions']:,} | "
                     f"{r['targetsWithListing']:,} | {r['unresolvedTargets']:,} |")
    lines += ["", "### Isolated behavior and whole-scene parity", "",
              "The first two counts apply only to the frozen December assignments. A passing CPU "
              "probe executes the assigned entry with explicit memory and register inputs. It can "
              "replace a device response or external callee. It cannot establish console timing or "
              "equivalence with XSharp. The final column counts [registered scene references]"
              "(parity/verified-movies.json) under the exact frame-by-frame policy. The audit "
              "checks the registry without replaying a movie. "
              "The [instruction and branch report](parity/cloud-reviews/execution.md) covers both "
              "the original assignments and later probes.", "",
              "| Game | Assigned contracts | Entries reached by a passing probe | Registered scenes |",
              "| --- | ---: | ---: | ---: |"]
    for game, r in rows.items():
        lines.append(f"| {game} | {r['assignments']} | {r['entriesReached']} | {r['registeredScenes']} |")
    lines += ["", "Regenerate this section with `python -B tools/parity/native_review_queue.py --write` "
              "after checking the generated listings and staging any new evidence files. "
              "Omit `--write` to detect drift.", END]
    return "\n".join(lines)


def replace_section(original, generated):
    if original.count(BEGIN) != 1 or original.count(END) != 1 or original.index(BEGIN) > original.index(END):
        raise ValueError("Expected one marked review coverage section")
    before = original[:original.index(BEGIN)]
    after = original[original.index(END) + len(END):]
    return before + generated + after


def render_status(report):
    games, cases = report["games"], report["assignments"]
    totals = Counter(case["decision"] for case in cases)
    lines = [
        "# December shared routine reviews", "",
        f"The [original handoff](README.md) cited {sum(r['citedSites'] for r in games.values())} "
        f"caller examples for {len(cases)} entries. Of the nine entries already in the index, "
        f"{totals['reuse']} had enough local instructions for the question and "
        f"{totals['extend']} needed a continuation. The other {totals['new']} entries now have "
        "dedicated listings. Existing actor studies and data receipts remain the starting point.", "",
        "At X2 `08:A4D0` the prior block ended at the initial JSL. The five instructions at "
        "`08:A4D4..A4DE` were present in a [Giga Crush receipt](../x2-giga-crush-source.json). "
        "The extended annotation explains the descriptor and player cleanup without assigning "
        "those eleven bytes a second time.", "",
        f"The check ran {report['probeTests']} test methods. Each assignment links to a canonical "
        "listing with the decoded instructions, widths, data references and limitations. "
        "`M/X` gives the accumulator and index widths in bits at the documented entry. "
        "File offsets are hexadecimal and zero-based in the headerless revision. "
        "The [machine-readable ledger](status.json) gives each caller, test identifier, "
        "local path boundary and dependency. [Coverage](../../reverse-engineering-coverage.md) "
        "separates this evidence from scene parity.", "",
        "Local traversal follows both conditional branches, relative jumps and call continuations. "
        "A tail jump, indirect transfer or return ends that path. Callees have separate contracts. "
        "Only instructions actually executed in a passing probe count as reached. "
        "The tests do not establish that every path occurs during gameplay.", "",
        "| Game | New | Extended | Reused | Caller examples | Entries reached | Entries with a local gap |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, r in games.items():
        lines.append(f"| {game} | {r['new']} | {r['extended']} | {r['reused']} | {r['citedSites']} | "
                     f"{r['entriesReached']}/{r['assignments']} | {r['casesWithLocalGaps']} |")
    for game, r in games.items():
        lines += ["", f"## {game}", "", f"USA SHA-1 `{r['sha1']}`", "",
                  "| SNES | File | M/X | Review | Local contract | Follow-up for the engine |",
                  "| --- | --- | --- | --- | --- | --- |"]
        for c in cases:
            if c["game"] != game:
                continue
            review = f"../native-code/{game.lower()}/{c['review']}.md"
            gap = " Missing local starts " + ", ".join(c["missing"]) + "." if c["missing"] else ""
            lines.append(f"| [`{c['entry']}`]({review}) | `{c['fileOffset']}` | {c['m']}/{c['x']} | "
                         f"{c['decision']} | {asm.cell(c['contract'])}{gap} | {asm.cell(c['followUp'])} |")
    lines += ["", "## Reproduction", "",
              f"Source baselines are XSharp `{BASE}` and HunterBaseStudio `{STUDIO_BASE}`. "
              "The assignment rows are frozen. Edit the annotations and "
              "`tools/parity/cloud_review_cases.json` in XSharp, then run these commands "
              "with the three local `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and "
              "`XSHARP_TEST_ROM_X3` paths configured.", "",
              "```sh", "python -B tools/parity/annotated_routines.py --write",
              "python -B tools/parity/native_review_queue.py --write",
              "python -B tools/parity/native_review_queue.py", "```", "",
              "The byte audit reads Git-tracked files, including staged additions. "
              "Use `--check-base` to revalidate the historical range sets and classifications "
              "when the XSharp baseline is present in local Git history. "
              "Run `python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio` "
              "after staging the reviewed documents. Add `--apply` to update the Studio mirror.", ""]
    return "\n".join(lines)


def build(images, *, check_history=False, jobs=1):
    if type(jobs) is not int or jobs < 1:
        raise ValueError("Expected a positive worker count")
    rows = handoff()
    if check_history:
        check_base(rows, images)
    decisions = asm.read_note(HERE / "cloud_review_cases.json")
    reviews = {}
    files = asm.compile_notes(asm.SOURCE.glob("*.json"), images, reviews=reviews)
    asm.verify(files, asm.DEST)
    calls = {g: review.direct_calls() for g, review in reviews.items()}
    execution = native_execution.Execution(reviews)
    visits, tests = trace_cases(images, PROBES, execution)
    cases = reconcile(rows, decisions, reviews, calls, visits)
    offsets = {}
    audited = audit.audit(None, images, include_local=True, offset_sets=offsets)
    games = summarize(audited, reviews, calls, cases, verified_movies.collection(asm.ROOT))
    aux_files = auxiliary.documents(images)
    asm.verify(aux_files, auxiliary.DEST)
    aux_bytes = json.loads(aux_files["x1.json"])["bytes"]
    door_files = doors.documents(images)
    asm.verify(door_files, doors.DEST)
    for game, row in games.items():
        edits = json.loads(door_files[game.lower()+".json"])
        row.update(doorPlacements=edits["placements"], doorScenarios=edits["scenarios"],
                   doorDmaRequests=edits["queueEntries"], doorSourceBytes=edits["bytes"],
                   doorLayoutBytes=edits["sharedBytes"])
    palette_files = palettes.documents(images)
    asm.verify(palette_files, palettes.DEST)
    for game in games:
        palette = json.loads(palette_files[game.lower()+".json"])
        games[game].update(auxiliaryMapBytes=aux_bytes if game == "X1" else 0,
                           palettePrograms=len(palette["programs"]),
                           paletteRequests=sum(palette["requests"].values()),
                           paletteTransfers=sum(palette["transfers"].values()),
                           paletteBytes=sum(s["length"] for s in palette["ranges"]),
                           paletteCrossings=palette["transitions"], paletteDifferences=palette["differences"])
    column_files = columns.documents(images["X1"])
    asm.verify(column_files, columns.DEST)
    column = json.loads(column_files["x1.json"])
    for game, metrics in games.items():
        metrics.update(stage01ColumnVisits=column["replay"]["visits"] if game == "X1" else 0,
                       stage01ColumnContacts=column["replay"]["totals"]["contacts"] if game == "X1" else 0,
                       stage01ColumnBytes=sum(r["length"] for r in column["ranges"]) if game == "X1" else 0)
    header_files = actor_headers.documents(images)
    cycle_files = cycles.documents(images)
    asm.verify(header_files, actor_headers.DEST)
    asm.verify(cycle_files, cycles.DEST)
    for game, row in games.items():
        filename = game.lower() + ".json"
        headers = json.loads(header_files[filename])["counts"]
        cycle = json.loads(cycle_files[filename])["counts"]
        row.update(actorHeaderBytes=headers["headerBytes"], actorHeaders=headers["distinctHeaders"],
                   actorInitializations=headers["placements"]["initialized"],
                   actorSetPairs=headers["placementSetPairs"], paletteCycleBytes=cycle["bytes"],
                   paletteCycleEvents=cycle["events"], paletteCycleSelectors=cycle["selectors"])
    device_files = hg.documents({g: images[g] for g in hg.inputs.PROFILES})
    asm.verify(device_files, hg.DEST)
    for game in hg.inputs.PROFILES:
        program = json.loads(device_files[game.lower()+".json"])
        games[game].update(cx4ProgramBytes=program["programBytes"], cx4DecodedWords=program["words"])
    hdma_files = hdma.documents(images)
    asm.verify(hdma_files, hdma.DEST)
    for game, row in games.items():
        receipts = json.loads(hdma_files[game.lower()+".json"])["ranges"]
        row.update(hdmaRanges=len(receipts), hdmaBytes=sum(s["length"] for s in receipts))
    envelopes = {game: ports.catalogue(game, image) for game, image in images.items()}
    asm.verify(ports.documents(envelopes), ports.DEST)
    for game, data in envelopes.items():
        games[game].update(portDirectoryBytes=data["directoryBytes"], portHeaderBytes=data["headerBytes"],
                           portOpaqueBytes=data["opaqueBytes"])
    pose_data = {game: poses.catalogue(game, image) for game, image in images.items()}
    asm.verify(poses.documents(pose_data), poses.DEST)
    for game, data in pose_data.items():
        for table in data["tables"]:
            if init := table.get("initializer"):
                pc = asm.address(init["store"].replace(":", ""))
                ins = reviews[game].code.get(asm.offset(pc))
                if not ins or ins.mnemonic != "STA" or ins.operand != "$31" or ins.m != init["m"]:
                    raise ValueError(f"Unverified pose initializer at {game} {init['store']}")
        games[game].update(poseControlBytes=data["controlBytes"], poseOpaqueBytes=data["opaqueBytes"],
                           poseTables=len(data["tables"]), poseInitialized=data["initialized"],
                           poseSlots=data["slots"])
    graphs = {game: clocks.catalogue(game, image) for game, image in images.items()}
    asm.verify(clocks.documents(graphs), clocks.DEST)
    for game, data in graphs.items():
        games[game].update(clockGroups=data["groups"], clockPairs=data["pairs"],
                           clockStarts=len(data["paths"]), clockRows=len(data["frames"]),
                           clockTicks=data["ticks"],
                           clockOpenEdges=sum("stop" in r for r in data["frames"].values()))
    tile_data = {game: tiles.catalogue(game, image) for game, image in images.items()}
    asm.verify(tiles.documents(tile_data), tiles.DEST)
    for game, data in tile_data.items():
        games[game].update(tileControlBytes=data["controlBytes"],
                           tileRomInputBytes=data["verifiedBytes"]-data["controlBytes"],
                           tileSelectors=sum(len(s["selectors"]) for s in data["stages"]),
                           tileRecords=len(data["commands"]), tileStaged=len(data["staged"]))
    initial_jobs = {game: stage_jobs.catalogue(game, image) for game, image in images.items()}
    asm.verify(stage_jobs.documents(initial_jobs), stage_jobs.DEST)
    for game, data in initial_jobs.items():
        rows = data["lists"].values()
        games[game].update(initialSelectors=len(data["slots"]), initialLists=len(rows),
                           initialControlBytes=data["controlBytes"],
                           recordsPastDirectOutput=sum(v.get("directDelta", 0) > 0 for v in rows),
                           recordsPastTaskOutput=sum(v.get("deferredDelta", 0) > 0 for v in rows))
    resources = {game: streams.catalogue(game, image) for game, image in images.items()}
    asm.verify(streams.documents(resources), streams.DEST)
    for game, data in resources.items():
        counts = data["uniqueTotals"]
        games[game].update(resourceDirectoryBytes=data["entriesCount"] * 5,
                           resourceControlBytes=counts["controlBytes"] + 2 * counts.get("references", 0),
                           resourceOpaqueBytes=counts["literalBytes"] + counts.get("sharedBytes", 0))
    schedule = asm.nonempty(asm.read_note(HERE / "native_review_batches.json"))
    modules = sorted({group["tests"] for group in schedule})
    if any(not re.fullmatch(r"test_[a-z0-9_]+", name) or name in PROBES
           or not (HERE / (name + ".py")).is_file() for name in modules):
        raise ValueError("Expected distinct follow-up probe modules under tools/parity")
    if jobs == 1:
        reached, count = trace_cases(images, modules, execution)
    else:
        from native_probe_workers import parallel
        reached, count = parallel(images, modules, schedule, execution, jobs)
    additions = native_frontier.follow_ups(schedule, reviews, reached, local_flow)
    detail = native_frontier.inventory(audited, reviews, calls, offsets, additions, count, images)
    return dict(schemaVersion=1, xsharpBase=BASE, studioBase=STUDIO_BASE, assignmentSha256=HANDOFF,
                probeTests=tests, games=games, assignments=cases, frontier=detail,
                execution=execution.report(cases + additions, tests + count))


def verify(report, write=False):
    original = COVERAGE.read_text(encoding="utf-8")
    updated = replace_section(original, coverage(report["games"]))
    ledger = {k: v for k, v in report.items() if k not in ("frontier", "execution")}
    asm.verify({"status.json": json.dumps(ledger, indent=2, ensure_ascii=False) + "\n",
                "status.md": render_status(report), **native_frontier.render(report["frontier"]),
                **native_execution.render(report["execution"])}, DEST, write)
    if original != updated:
        if not write:
            raise ValueError("Stale current audit in docs/reverse-engineering-coverage.md")
        COVERAGE.write_text(updated, encoding="utf-8", newline="\n")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="refresh the review ledger and current audit")
    parser.add_argument("--check-base", action="store_true", help="also verify the original Git snapshot")
    parser.add_argument("--jobs", type=int, default=1, help="worker processes for independent follow-up modules")
    args = parser.parse_args()
    report = build({g: asm.load_game(g) for g in ORIGINAL}, check_history=args.check_base, jobs=args.jobs)
    verify(report, args.write)
    print(f"{len(report['assignments'])} assignments checked with {report['probeTests']} isolated tests.")
    detail = report["frontier"]
    print(f"{len(detail['followUps'])} follow-ups checked with {detail['probeTests']} additional tests.")
    for g, r in report["games"].items():
        print(f"{g}: {r['documents']} reviews, {r['documentedBytes']} documented bytes, "
              f"{r['localBytes']} local bytes, {r['registeredScenes']} registered scenes.")


if __name__ == "__main__":
    main()
