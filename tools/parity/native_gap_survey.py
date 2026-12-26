"""Profile unexplained intervals without treating repeated bytes as understood data."""
from collections import defaultdict
from hashlib import sha256
import re

import annotated_routines as asm


UNIFORM = re.compile(rb"([\x00-\xff])\1{31,}")


def high(pos):
    return asm.label(0x808000 | (pos // 32768) << 16 | (pos & 32767))


def survey(image, game):
    edges = defaultdict(set)
    for name in ("directGaps", "possibleSuccessors"):
        for row in game[name]:
            if row["fileOffset"] is not None:
                edges[int(row["fileOffset"], 16)].add(row["target"])
    repeated, rest = [], []

    def record(start, end, value=None):
        if start == end:
            return
        row = dict(fileOffset=f"{start:06X}", highMirror=high(start), size=end-start,
                   targets=sorted({label for pos in edges if start <= pos < end for label in edges[pos]}))
        if value is None:
            rest.append(row)
        else:
            repeated.append(dict(**row, value=f"{value:02X}",
                                 digest=sha256(image[start:end]).hexdigest()))

    previous = 0
    for bank in game["banks"]:
        bank_start = int(bank["fileOffset"], 16)
        for gap in bank["unaccountedFileRanges"]:
            a, b = map(lambda addr: int(addr, 16), gap.split(".."))
            if not (previous <= a <= b < len(image) and bank_start <= a <= b < bank_start+32768):
                raise ValueError(f"Invalid unaccounted interval {gap}")
            cursor, end = a, b+1
            for match in UNIFORM.finditer(image, a, end):
                record(cursor, match.start())
                record(match.start(), match.end(), match[1][0])
                cursor = match.end()
            record(cursor, end)
            previous = end
    repeated_size = sum(r["size"] for r in repeated)
    rest_size = sum(r["size"] for r in rest)
    if repeated_size+rest_size != game["totals"]["unaccounted"]:
        raise ValueError("Unexplained byte counts changed")
    rest.sort(key=lambda r: (-r["size"], r["fileOffset"]))
    return dict(uniformBytes=repeated_size, remainingBytes=rest_size, uniformRuns=repeated,
                remaining=rest, uniformWithTargets=sum(bool(r["targets"]) for r in repeated))


def render(report):
    lines = [
        "# Unexplained intervals by byte pattern", "",
        "Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs "
        "of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank "
        "boundaries and at verified evidence, even when the next byte has the same value. A repeated "
        "byte can belong to a table, an operand or a resource. Establish its reader before calling it "
        "padding. Both columns remain outside the current documented and local byte totals.", "",
        "The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. "
        "`uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. "
        "The targets column includes direct transfers and candidate successors whose file positions "
        "lie anywhere in the interval. A blank column leaves indirect readers and data access open. "
        "Targets use the runtime bank. Other bus labels use the high LoROM mirror.", "",
        "| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, data in report["games"].items():
        s = data["gapSurvey"]
        lines.append(f"| {game} | {data['totals']['unaccounted']:,} | {len(s['uniformRuns']):,} | "
                     f"{s['uniformBytes']:,} | {s['uniformWithTargets']} | {len(s['remaining']):,} | "
                     f"{s['remainingBytes']:,} |")
    for game, data in report["games"].items():
        s = data["gapSurvey"]
        lines.extend(["", f"## {game}", "", "### Largest intervals after splitting", "",
                      "| High mirror | File | Bytes | Targets |", "| --- | --- | ---: | --- |"])
        for r in s["remaining"][:20]:
            targets = ", ".join(f"`{pc}`" for pc in r["targets"])
            lines.append(f"| `{r['highMirror']}` | `{r['fileOffset']}` | {r['size']:,} | {targets} |")
        lines.extend(["", "### Repeated bytes by value", "", "| Value | Runs | Bytes | Longest |",
                      "| --- | ---: | ---: | ---: |"])
        by_value = defaultdict(list)
        for r in s["uniformRuns"]:
            by_value[r["value"]].append(r["size"])
        for value, sizes in sorted(by_value.items(), key=lambda x: (-sum(x[1]), x[0])):
            lines.append(f"| `{value}` | {len(sizes)} | {sum(sizes):,} | {max(sizes):,} |")
    lines += ["", "Regenerate from the three revisions with "
              "`python -B tools/parity/native_review_queue.py --write`.", ""]
    return "\n".join(lines)
