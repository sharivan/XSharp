"""Aggregate bounded 65C816 observations with an exact match on instruction bytes."""
from collections import defaultdict
import json

import annotated_routines as asm

CONDITIONAL = {"BCC", "BCS", "BEQ", "BNE", "BMI", "BPL", "BVS", "BVC"}


class Execution:
    """Hold physical hits separately from status-width matches and branch outcomes."""

    def __init__(self, reviews):
        self.reviews = reviews
        self.widths = defaultdict(lambda: defaultdict(set))
        self.edges = defaultdict(dict)
        self.open = defaultdict(dict)

    def record(self, game, ins, mask, test):
        source = asm.storage(game, ins.bus)
        pos = asm.offset(source)
        review = self.reviews[game]
        known = review.code.get(pos)
        if not known or ins.raw != known.raw:
            reason = ("operand length" if known else
                      "inside instruction" if pos in review.covered else "unlisted")
            key = pos, ins.bus, ins.m, ins.x
            self.open[game].setdefault(key, (ins, reason, test))
            return False
        self.widths[game][pos].add((ins.m, ins.x))
        if known.mnemonic in CONDITIONAL:
            if not 1 <= mask <= 3:
                raise ValueError(f"Missing conditional result at {asm.label(ins.bus)}")
            results = self.edges[game]
            results[pos] = results.get(pos, 0) | mask
        return True

    def candidates(self, game):
        """Join only consecutive fetches sharing a test, bus, reason and widths."""
        runs = []
        last = {}
        for key, (ins, reason, test) in sorted(self.open[game].items()):
            pos, pc, m, x = key
            source = asm.storage(game, pc)
            size = len(ins.raw)
            identity = (reason, test, m, x, pc >> 16, source >> 16)
            prior = last.get(identity)
            if prior is not None and prior[:3] == (pc, source, pos):
                run = prior[3]
                run["count"] += 1
                run["length"] += size
            else:
                run = dict(entry=asm.label(pc), source=asm.label(source), fileOffset=f"{pos:06X}",
                           m=m, x=x, count=1, length=size, reason=reason, example=test)
                runs.append(run)
            last[identity] = (pc + size, source + size, pos + size, run)
        return runs

    def game_report(self, game, tracked):
        review = self.reviews[game]
        widths = self.widths[game]
        branches = self.edges[game]
        candidates = self.candidates(game)
        covered_width = set()
        owners = {}
        for key, items in sorted(review.by_note.items()):
            hits = exact = branch = observed = both = 0
            for source, item in items.items():
                pos = asm.offset(source)
                if pos in widths:
                    hits += 1
                    if (item.m, item.x) in widths[pos]:
                        exact += 1
                        covered_width.add(pos)
                if item.mnemonic in CONDITIONAL:
                    branch += 1
                    observed += pos in branches
                    both += branches.get(pos) == 3
            if hits or key in tracked:
                owners[key] = dict(instructions=len(items), reached=hits, matchingWidths=exact,
                                   conditionals=branch, observed=observed, bothDirections=both)
        missing = []
        for pos, mask in sorted(branches.items()):
            if mask == 3:
                continue
            item = review.code[pos]
            pc = asm.runtime(game, item.bus)
            unseen = (asm.destination(game, item) if mask == 1 else
                      (pc & 0xFF0000) | ((pc + len(item.raw)) & 0xFFFF))
            missing.append(dict(fileOffset=f"{pos:06X}", canonicalSite=asm.label(pc),
                                condition=item.mnemonic, unseenOutcome="taken" if mask == 1 else "not taken",
                                canonicalNext=asm.label(unseen),
                                review=min(key for key in review.owners[pos] if item.bus in review.by_note[key])))
        return dict(romSha1=asm.REVISIONS[game], instructions=len(review.code), reached=len(widths),
                    matchingWidths=len(covered_width),
                    conditionals=sum(i.mnemonic in CONDITIONAL for i in review.code.values()),
                    observed=len(branches), bothDirections=len(branches) - len(missing),
                    openStarts=len({pos for pos, *_ in self.open[game]}), candidateRuns=candidates,
                    partialBranches=missing, reviews=owners)

    def report(self, cases, tests):
        tracked = sorted({case["review"] for case in cases})
        return dict(schemaVersion=1, tests=tests, tracked=tracked,
                    games={g: self.game_report(g, tracked) for g in sorted(self.reviews)})


def render(report):
    lines = [
        "# Instruction and conditional branch evidence", "",
        f"The [queue](status.md) and [additional entry probes](follow-ups.md) together ran "
        f"{report['tests']} test methods. Counts below include only instructions actually fetched "
        "by those bounded tests on the pinned revisions. A passing test can exercise callees. "
        "A hook can supply data or replace a service. The counters describe controlled CPU paths "
        "and do not measure console time, gameplay reachability or whole-scene parity.", "",
        "An instruction counts when its actual bytes, including operand length, match a reviewed "
        "instruction at the same file offset. The width column additionally requires M and X to "
        "match at least one review of that offset. An opcode with a fixed length can execute under "
        "several width combinations. This distinction matters for accumulator and index operations. "
        "Relocated code must still match the installed template. The probe records each conditional "
        "decision before changing PC, including zero-displacement branches.", "",
        "| Game | Reviewed starts | Executed | Matching widths | Conditional sites | Visited | Both outcomes | Other starts or lengths |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, item in report["games"].items():
        lines.append(f"| {g} | {item['instructions']:,} | {item['reached']:,} | {item['matchingWidths']:,} | "
                     f"{item['conditionals']:,} | {item['observed']:,} | {item['bothDirections']:,} | "
                     f"{item['openStarts']:,} |")
    lines += ["", "The [machine-readable record](execution.json) lists partially exercised branches, "
              "unmatched instruction runs and all reviews touched. Each run groups adjacent addresses "
              "with the same widths, example test and reason. It can include disjoint paths in that test. "
              "Use the cited fixture to reproduce it. No unlisted instruction is added to verified "
              "byte coverage here. Check the [open transfers](frontier.md) for known predecessors. "
              "The next addresses are expressed in the canonical listing’s program bank.", "",
              "## Reviews assigned to tests", "",
              "The table includes each review named by the two registers. A review can share code "
              "with other pages. Its denominator includes supporting blocks and alternate paths, "
              "so these per-page values must not be added together. Width counts here use only "
              "the specific page’s decode context.", "",
              "| Review | Reached / listed | Matching widths | Conditional sites reached / listed | Both outcomes |",
              "| --- | ---: | ---: | ---: | ---: |"]
    for name in report["tracked"]:
        g = name[:2].upper()
        row = report["games"][g]["reviews"][name]
        lines.append(f"| [{name}](../native-code/{g.lower()}/{name}.md) | "
                     f"{row['reached']} / {row['instructions']} | {row['matchingWidths']} | "
                     f"{row['observed']} / {row['conditionals']} | {row['bothDirections']} |")
    lines += ["", "Regenerate with `python -B tools/parity/native_review_queue.py --write`.", ""]
    return {"execution.md": "\n".join(lines), "execution.json": json.dumps(report, indent=2) + "\n"}
