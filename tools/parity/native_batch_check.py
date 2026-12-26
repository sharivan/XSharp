"""Check selected native follow-ups before regenerating the full ledger.

Run from the repository checkout with the names of one or more scheduled
test modules. Checks the ROMs, decoded instruction ownership, bus address
and per-method execution. No public files or coverage totals are written.
"""
import argparse
from collections import Counter
import re

import native_review_queue as queue

asm = queue.asm


def select(schedule, modules):
    names = set(modules)
    if not names or len(names) != len(modules):
        raise ValueError("Choose one or more distinct modules")
    if any(not re.fullmatch("test_[a-z0-9_]+", name) for name in names):
        raise ValueError("Invalid module name")
    groups = [row for row in schedule if row["tests"] in names]
    unknown = names.difference(row["tests"] for row in groups)
    if unknown:
        raise ValueError("Unscheduled modules " + ", ".join(sorted(unknown)))
    all_keys = Counter(k for row in schedule for k in row["targets"])
    for row in groups:
        if not row["targets"] or row["tests"] in queue.PROBES:
            raise ValueError("Expected a follow-up group with targets")
        for key in row["targets"]:
            if all_keys[key] != 1:
                raise ValueError(f"Duplicate scheduled target {key}")
    return groups


def diagnose(groups, reviews, hits):
    """Report every invalid target in the selection, including any runtime alias."""
    errors = []
    for group in groups:
        for key, owner in group["targets"].items():
            try:
                one = dict(group, targets={key: owner})
                queue.native_frontier.follow_ups([one], reviews, hits, queue.local_flow)
            except ValueError as failure:
                info = f"{group['tests']} {key} ({owner}) {failure}"
                match = re.fullmatch(r"(X[123]) ([0-9A-F]{2}):([0-9A-F]{4})", key)
                if match:
                    game, bank, word = match.groups()
                    pc = int(bank+word, 16)
                    address = asm.runtime(game, pc)
                    if address != pc:
                        info += f". Check the WRAM copy at {asm.label(address)}"
                errors.append(info)
    if errors:
        raise ValueError("\n".join(errors))


def check(images, groups):
    if not groups or any(not (queue.HERE / (row["tests"] + ".py")).is_file() for row in groups):
        raise ValueError("Expected scheduled modules under tools/parity")
    reviews = {}
    asm.compile_notes(asm.SOURCE.glob("*.json"), images, reviews=reviews)
    modules = sorted({row["tests"] for row in groups})
    evidence = queue.native_execution.Execution(reviews)
    hits, tests = queue.trace_cases(images, modules, evidence)
    diagnose(groups, reviews, hits)
    return tests, sum(len(row["targets"]) for row in groups)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("modules", nargs="+", help="Scheduled module name, e.g. test_x3_drain_timing")
    opt = parser.parse_args()
    schedule = asm.read_note(queue.HERE / "native_review_batches.json")
    groups = select(schedule, opt.modules)
    tests, targets = check({g: asm.load_game(g) for g in queue.ORIGINAL}, groups)
    print(f"Verified {targets} entries with {tests} tests in {len(opt.modules)} modules.")
    print("Partial check only. Run native_review_queue.py for global coverage.")


if __name__ == "__main__":
    main()
