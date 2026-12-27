"""Build a per-bank byte partition and the next direct transfers to investigate.

The inputs are the exact unions from audit_research_symbols, validated reviews
and hits from isolated tests. This module never reads an unreviewed range as code.
"""
from collections import Counter, defaultdict
import json
import re

import annotated_routines as asm
import native_gap_survey


BANK_SIZE = 0x8000
GROUPS = ("instructions", "otherDocumented", "localOnly", "unaccounted")


def bank_inventory(size, review, documented, local):
    """Use file offsets only. Each byte belongs to the first matching column."""
    if not size or size % BANK_SIZE or size > 0x400000:
        raise ValueError("Expected a headerless LoROM image with complete banks")
    code = review.covered.keys()
    if not code <= documented <= local:
        raise ValueError("Expected instruction bytes inside documented and local unions")
    if local and (min(local) < 0 or max(local) >= size):
        raise ValueError("An evidence range falls outside the revision")
    markers = bytearray(size)
    for category, positions in ((3, local), (2, documented), (1, code)):
        for pos in positions:
            markers[pos] = category
    banks = []
    for start in range(0, size, BANK_SIZE):
        chunk = markers[start:start + BANK_SIZE]
        counts = dict(zip(GROUPS, (chunk.count(v) for v in (1, 2, 3, 0))))
        gaps = [f"{start + m.start():06X}..{start + m.end() - 1:06X}"
                for m in re.finditer(b"\x00+", chunk)]
        banks.append(dict(bank=f"{0x80 | start // BANK_SIZE:02X}", fileOffset=f"{start:06X}",
                          **counts, unaccountedFileRanges=gaps))
    return banks


def destination_state(pos, size, documented, local):
    if pos is None:
        return "unmapped"
    if not 0 <= pos < size:
        return "outside image"
    if pos in documented:
        return "documented byte"
    if pos in local:
        return "local only"
    return "unaccounted"


def direct_gaps(game, size, review, calls, documented, local):
    """A transfer inside a known operand is handled separately by Review.direct_calls."""
    pending = []
    for (target, pos), sites in calls.items():
        if pos in review.code:
            continue
        source_rows = []
        for site in sorted(sites):
            op = review.code[site]
            if asm.destination(game, op) != target:
                raise ValueError(f"Stale transfer at {asm.label(op.bus)}")
            owners = sorted(name for name in review.owners[site] if op.bus in review.by_note[name])
            source_rows.append(dict(source=asm.label(op.bus), site=asm.label(asm.runtime(game, op.bus)),
                                    fileOffset=f"{site:06X}", operation=op.mnemonic,
                                    m=op.m, x=op.x, review=owners[0]))
        state = destination_state(pos, size, documented, local)
        pending.append(dict(target=asm.label(target), fileOffset=f"{pos:06X}" if pos is not None else None,
                            evidence=state, callers=source_rows))
    return sorted(pending, key=lambda row: (-len(row["callers"]), row["target"]))


def boundary_gaps(game, review):
    """Find possible successors of a reviewed instruction that have no decode.

    A conditional branch counts both edges. A P change or callee can invalidate
    a literal fallthrough. These are investigation leads, never inferred widths.
    """
    edges = defaultdict(lambda: defaultdict(set))

    def record(target, reason, source):
        addr = asm.storage(game, target)
        if addr >> 16 not in (0x7E, 0x7F) and addr & 0x8000 and asm.offset(addr) in review.code:
            return
        edges[target][reason].add(source)

    for op in review.code.values():
        pc = asm.runtime(game, op.bus)
        target = asm.destination(game, op)
        if target is not None and op.mnemonic not in ("JSR", "JSL", "JML", "JMP"):
            record(target, "branch", pc)
        if op.mnemonic in asm.TERMINATORS - {"PLP"} or op.mnemonic in ("WAI", "WDM"):
            continue
        after = (pc & 0xFF0000) | ((pc + len(op.raw)) & 65535)
        reason = {"JSR": "return site", "JSL": "return site", "PLP": "restored P"}.get(
            op.mnemonic, "fallthrough")
        record(after, reason, pc)
    result = []
    for target, sources in sorted(edges.items()):
        storage = asm.storage(game, target)
        pos = None if storage >> 16 in (0x7E, 0x7F) or not storage & 0x8000 else asm.offset(storage)
        result.append(dict(target=asm.label(target), fileOffset=f"{pos:06X}" if pos is not None else None,
                           edges={kind: [asm.label(pc) for pc in sorted(sites)]
                                  for kind, sites in sorted(sources.items())}))
    return result


def follow_ups(batches, reviews, visits, local_flow):
    """Require a real instruction in the named review and a visit in the stated suite."""
    result = []
    seen = set()
    titles = {}
    for group in batches:
        module = group["tests"]
        for key, owner in group["targets"].items():
            game, entry = key.split()
            pc = asm.address(entry.replace(":", ""))
            if key != f"{game} {asm.label(pc)}" or key in seen:
                raise ValueError(f"Invalid or duplicate follow-up {key}")
            seen.add(key)
            review = reviews[game]
            source = asm.storage(game, pc)
            ins = review.by_note.get(owner, {}).get(source)
            if ins is None or asm.runtime(game, ins.bus) != pc:
                raise ValueError(f"Missing exact instruction for {key} in {owner}")
            tests = sorted(test for test in visits.get((game, pc), ()) if test.startswith(module + "."))
            if not tests:
                raise ValueError(f"No passing probe from {module} reached {key}")
            flow = local_flow(game, pc, review)
            if owner not in titles:
                titles[owner] = asm.read_note(asm.SOURCE / (owner + ".json"))["title"]
            title = titles[owner]
            result.append(dict(game=game, entry=entry, source=asm.label(source), fileOffset=f"{asm.offset(source):06X}",
                               m=ins.m, x=ins.x, review=owner, group=asm.text(group["title"]), title=title,
                               tests=tests, **flow))
    return result


def inventory(audited, reviews, calls, offsets, followups, tests, images):
    games = {}
    for game in sorted(reviews):
        review = reviews[game]
        doc, local = offsets[game]
        size = audited[game]["rom_bytes"]
        if (len(doc), len(local)) != (audited[game]["xsharp_bytes"], audited[game]["local_bytes"]):
            raise ValueError(f"Bank totals disagree with the audit for {game}")
        banks = bank_inventory(size, review, doc, local)
        gaps = direct_gaps(game, size, review, calls[game], doc, local)
        boundaries = boundary_gaps(game, review)
        counts = {key: sum(bank[key] for bank in banks) for key in GROUPS}
        if sum(counts.values()) != size:
            raise ValueError(f"Byte partition does not cover {game}")
        games[game] = dict(sha1=asm.REVISIONS[game], romBytes=size, totals=counts,
                           banks=banks, directGaps=gaps, possibleSuccessors=boundaries)
        games[game]["gapSurvey"] = native_gap_survey.survey(images[game], games[game])
    return dict(schemaVersion=1, games=games, probeTests=tests, followUps=followups)


def table_link(game, note, text):
    return f"[{text}](../native-code/{game.lower()}/{note}.md)"


def render_banks(report):
    lines = [
        "# Byte coverage by LoROM bank", "",
        "Each row covers one 32 KiB bank of the headerless USA image. The bank column uses a high "
        "mirror for display. Use the file offset when comparing revisions. "
        "The [JSON inventory](frontier.json) lists every gap as an inclusive hexadecimal file interval. "
        "An interval ends at a bank boundary even when the next bank is also unaccounted for.", "",
        "The columns below are disjoint. Decoded instructions take precedence over other documented "
        "bytes, which in turn take precedence over evidence confined to local tests and catalogs. "
        "Other documentation can include operands, tables, data and code snippets outside the annotated "
        "corpus. Unknown ranges may contain programs, tables, padding or media. They have no implied "
        "type. The [gap survey](gaps.md) separates long runs of identical bytes for inspection. "
        "The [main audit](../../reverse-engineering-coverage.md) reports semantic and behavioral "
        "evidence separately.", "",
        "Regenerate all tables from XSharp with `python -B tools/parity/native_review_queue.py --write`. "
        "The [direct targets](frontier.md) and [additional probes](follow-ups.md) are generated together.",
    ]
    for game, g in report["games"].items():
        lines += ["", f"## {game}", "", f"USA SHA-1 `{g['sha1']}`", "",
                  "| Bank | First offset | Instructions | Other documented | Local only | Unknown | Gap count |",
                  "| --- | --- | ---: | ---: | ---: | ---: | ---: |"]
        for b in g["banks"]:
            counts = " | ".join(f"{b[key]:,}" for key in GROUPS)
            lines.append(f"| `{b['bank']}` | `{b['fileOffset']}` | {counts} | {len(b['unaccountedFileRanges']):,} |")
        totals = " | ".join(f"{g['totals'][key]:,}" for key in GROUPS)
        lines.append(f"| Total | | {totals} | {sum(len(b['unaccountedFileRanges']) for b in g['banks']):,} |")
    return "\n".join(lines) + "\n"


def render_frontier(report):
    lines = [
        "# Open direct transfers", "",
        "This queue is regenerated from live annotated callers. Start with the linked caller and "
        "confirm its program bank, direct page, data bank, status and execution gates. The widths "
        "shown belong to that call instruction. A new note can expose additional destinations. "
        "See the [original queue](README.md), [completed follow-ups](follow-ups.md) and "
        "[byte partition](banks.md).", "",
        "A documented byte already has a verified range in the documentation. Local only means "
        "the evidence is in a test or catalog. Neither implies an instruction starts there. "
        "Before extending a note, use `python -B tools/parity/native_lookup.py X2 --bus 7E:2683` "
        "with the wanted game and address. Check prior actor studies and symbol catalogs. "
        "Treat an unmapped target as a bank or runtime question before decoding.", "",
        "The [JSON inventory](frontier.json) includes all direct callers and a separate list of "
        "possible missing successors at relative branches and block ends. They can overlap the direct "
        "queue. A return site can be inline data, a jump may never run and a restored P can change "
        "widths. These candidates need independent evidence. Indirect dispatch, unmatched data "
        "references and paths with no reviewed predecessor remain outside this inventory.", "",
        "| Game | Direct targets | Distinct callers | Already documented | Local only | Unknown | Unmapped or outside | Possible successors |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, g in report["games"].items():
        rows = g["directGaps"]
        c = Counter(r["evidence"] for r in rows)
        lines.append(f"| {game} | {len(rows)} | {sum(len(r['callers']) for r in rows)} | "
                     f"{c['documented byte']} | {c['local only']} | {c['unaccounted']} | "
                     f"{c['unmapped'] + c['outside image']} | {len(g['possibleSuccessors'])} |")
    for game, g in report["games"].items():
        lines += ["", f"## {game}", "",
                  f"The [call index](../native-code/{game.lower()}-calls.md) links the remaining sites. "
                  "Rows are sorted by number of distinct instruction offsets and then by runtime address.", "",
                  "| Target | File | Evidence | Sites | Example caller | M/X |",
                  "| --- | --- | --- | ---: | --- | --- |"]
        for r in g["directGaps"]:
            src = r["callers"][0]
            example = table_link(game, src["review"], f"{src['operation']} {src['site']}")
            offset = "—" if r["fileOffset"] is None else f"`{r['fileOffset']}`"
            lines.append(f"| `{r['target']}` | {offset} | {r['evidence']} | {len(r['callers'])} | "
                         f"{example} | {src['m']}/{src['x']} |")
    lines += ["", "Run `python -B tools/parity/native_review_queue.py --write` to update this list "
              "after regenerating the native code and staging any new evidence files.", ""]
    return "\n".join(lines)


def render_follow_ups(report):
    cases = report["followUps"]
    lines = [
        "# Additional routine probes", "",
        f"After the [41 original assignments](status.md), {report['probeTests']} additional test methods "
        f"exercise the {len(cases)} entries listed here. Multiple entries may share a review, and an "
        "existing listing can gain an execution check. A probe uses the pinned ROM revision and private "
        "memory. Status reads, command results and unrelated services can be controlled by the fixture. "
        "These tests establish no elapsed console time or whole-scene parity.", "",
        "Follow the entry link for the contract, dependencies, known engine differences and unanswered "
        "questions. The [JSON inventory](frontier.json) records every qualifying test name and local "
        "control-flow boundary. A local gap is a missing instruction before an exit or a jump to another "
        "contract. Open direct destinations remain in the [live queue](frontier.md).",
    ]
    previous = None
    for case in cases:
        if case["group"] != previous:
            previous = case["group"]
            lines += ["", f"## {previous}", "",
                      "| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |",
                      "| --- | --- | --- | --- | --- | ---: | --- | --- |"]
        label = table_link(case["game"], case["review"], "`" + case["entry"] + "`")
        misses = ", ".join(case["missing"]) or "—"
        lines.append(f"| {case['game']} | {label} | `{case['source']}` | `{case['fileOffset']}` | "
                     f"{case['m']}/{case['x']} | {len(case['tests'])} | {misses} | {asm.cell(case['title'])} |")
    lines += ["", "Add the entry, canonical review and test module to `tools/parity/native_review_batches.json` "
              "and run `python -B tools/parity/native_review_queue.py --write`. A skipped test, a mocked "
              "entry or a stale address cannot satisfy the execution check.", ""]
    return "\n".join(lines)


def render(report):
    return {
        "banks.md": render_banks(report),
        "gaps.md": native_gap_survey.render(report),
        "frontier.md": render_frontier(report),
        "follow-ups.md": render_follow_ups(report),
        "frontier.json": json.dumps(report, indent=2, ensure_ascii=False) + "\n",
    }
