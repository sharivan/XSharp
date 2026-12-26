"""Shared recording format for controlled native and managed visit comparisons."""
import argparse
import csv
from hashlib import sha256
import io
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture


SUPPORT = ("tools/parity/native_visit_reports.py", "tools/parity/native_managed_fixture.py")


def fingerprint(files):
    return {path: sha256((asm.ROOT/path).read_bytes()).hexdigest() for path in (*files, *SUPPORT)}


def require_visits(samples, count, columns, first=1):
    """Reject skipped, duplicated, reordered or malformed visits."""
    if len(samples) != count:
        raise ValueError(f"Expected {count} visits starting at {first}")
    for i, row in enumerate(samples, first):
        if (len(row) != columns or any(type(v) is not int for v in row) or row[0] != i):
            raise ValueError(f"Invalid visit {i}")
    return samples


def table(columns, rows):
    output = io.StringIO()
    writer = csv.writer(output, lineterminator="\n")
    writer.writerow(columns)
    for row in rows:
        if len(columns) != len(row):
            raise ValueError("Row width does not match header")
        writer.writerow(row)
    return output.getvalue()


def read_cases(root, cases):
    return {key: json.loads((root/(key+".json")).read_text(encoding="utf-8")) for key in cases}


def recorded(destination, cases):
    """Use the historical inputs unless a fresh comparison was explicitly requested."""
    data = json.loads((destination/"comparison.json").read_text(encoding="utf-8"))
    rows = {k: [] for k in cases}
    for line in (destination/"managed.csv").read_text(encoding="utf-8").splitlines():
        key, *sample = line.split(",")
        if key not in rows:
            raise ValueError(f"Unexpected managed scenario {key}")
        rows[key].append(list(map(int, sample)))
    return rows, data["inputs"]


def pack(games, files, cases, observations, report, markdown, hashes=None):
    if set(observations) != set(cases) or len(set(cases)) != len(cases):
        raise ValueError("Unexpected or missing scenarios")
    recorded_files = fingerprint(files) if hashes is None else hashes
    if set(recorded_files) != {*files, *SUPPORT}:
        raise ValueError("Recording covers a different set of inputs")
    data = dict(romSha1={game: asm.REVISIONS[game] for game in games}, inputs=recorded_files,
                outcomes=report)
    output = io.StringIO()
    writer = csv.writer(output, lineterminator="\n")
    for key in cases:
        if not observations[key]:
            raise ValueError(f"Empty scenario {key}")
        for sample in observations[key]:
            writer.writerow([key, *sample])
    return {"README.md": markdown.rstrip()+"\n", "comparison.json": json.dumps(data, indent=2)+"\n",
            "managed.csv": output.getvalue()}


def compare(module):
    """Use the same clean test assembly for one report or several at once."""
    return run_fixture({module.CS_NAME: module.FIXTURE}, module.FILTER,
                       lambda root: read_cases(root, module.CASES), enemy_definitions=True,
                       extra_definitions=getattr(module, "EXTRA_DEFINITIONS", ()))


def publish(module, measured, hashes=None, *, write=False):
    documents = module.documents(module.native(), measured, hashes)
    asm.verify(documents, module.DEST, write)
    print(f"{module.DEST.name} checked {len(module.CASES)} managed cases")


def command(module):
    parser = argparse.ArgumentParser(description=module.__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires --compare-managed and a fresh .NET run")
    measured, hashes = (compare(module), None) if args.compare_managed else recorded(module.DEST, module.CASES)
    publish(module, measured, hashes, write=args.write)
