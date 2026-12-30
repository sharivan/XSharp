"""Run complete native probe modules in isolated workers and reduce in serial suite order.

Only the parent determines instruction matches. Workers keep a first witness for
each fetch shape, the union of branch outcomes and every test at requested PCs.
No ROM data or run cache is written to disk.
"""
from collections import defaultdict
from concurrent.futures import ProcessPoolExecutor
from hashlib import sha1
import multiprocessing

import annotated_routines as asm


class Observations:
    def __init__(self, targets):
        self.targets = targets
        self.events = {}

    def record(self, game, ins, mask, test):
        # Do not combine two immediate lengths, mirrors or entry modes. A
        # matching opcode alone cannot qualify a test at an assigned address.
        key = game, ins.bus, ins.raw, ins.m, ins.x
        if key not in self.events:
            names = set() if (game, ins.bus) in self.targets else None
            self.events[key] = [game, ins, 0, test, names]
        row = self.events[key]
        row[2] |= mask
        if row[4] is not None:
            row[4].add(test)
        # The parent will validate these events against its canonical listings.
        return False


def collect(images, module, targets):
    import native_review_queue as queue
    events = Observations(targets)
    _, count = queue.trace_cases(images, [module], events)
    return count, list(events.events.values())


def reduce_results(results, execution):
    visits = defaultdict(set)
    tests = 0
    for count, events in results:
        tests += count
        for game, ins, mask, first, names in events:
            if execution.record(game, ins, mask, first) and names:
                visits[game, ins.bus].update(names)
    return visits, tests


def _load(games):
    global _images
    _images = {game: asm.load_game(game) for game in games}


def _run(item):
    return collect(_images, *item)


def parallel(images, modules, schedule, execution, jobs):
    """Run the follow-up schedule only. The original assignments are traced separately."""
    if type(jobs) is not int or jobs <= 0 or not modules or len(set(modules)) != len(modules):
        raise ValueError("Expected positive worker count and distinct probe modules")
    for game, image in images.items():
        if sha1(image).hexdigest() != asm.REVISIONS[game]:
            raise ValueError("Expected the same pinned images in parent and workers")
    wanted = defaultdict(set)
    for batch in schedule:
        for key in batch["targets"]:
            game, at = key.split()
            wanted[batch["tests"]].add((game, asm.address(at.replace(":", ""))))
    if set(modules) != set(wanted):
        raise ValueError("Mismatch between schedule and selected modules")
    # Spawn also on Unix. Inheriting the parent's monkey patches or partially
    # populated module fixtures would undermine the isolation of each test.
    context = multiprocessing.get_context("spawn")
    with ProcessPoolExecutor(max_workers=min(jobs, len(modules)), mp_context=context,
                             initializer=_load, initargs=(tuple(images),)) as workers:
        results = workers.map(_run, [(module, wanted[module]) for module in modules])
        return reduce_results(results, execution)
