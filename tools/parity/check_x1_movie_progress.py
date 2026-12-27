"""Check measured X1 movie coverage against fresh diagnostic traces and native WRAM.

The fixture describes where comparisons succeeded or were available. It supplies
neither gameplay values nor expected divergences to the simulator.
"""
import argparse
from collections import Counter, defaultdict
import hashlib
import json
from pathlib import Path
import re
import sys

import compare_movie_scene as scene
from movie_scene_actors_x1 import POOLS
from verified_movies import require


FIXTURE = Path(__file__).resolve().parents[2] / 'docs/parity/x1-movie-progress.json'
SLOTS = [(pool, address) for pool, start, end, stride in POOLS for address in range(start, end, stride)]
STATES = ('equal', 'different', 'unavailable')


def indices(text, count):
    """Decode ordered, inclusive 0-based ranges. No duplicates or out-of-bounds indices."""
    result = set()
    last = -1
    for part in text.split(','):
        require(re.fullmatch(r'[0-9]+(?:-[0-9]+)?', part), f'Invalid range {part!r}')
        ends = part.split('-')
        start, end = int(ends[0]), int(ends[-1])
        require(last < start <= end < count, f'Overlapping or invalid range {part!r}')
        result.update(range(start, end + 1))
        last = end
    return result


class Coverage:
    """Ordered stream of all movie frames or of all occurrences of a native selector."""
    def __init__(self):
        self.locations = []
        self.present = Counter()
        self.equal = defaultdict(set)
        self.measured = defaultdict(set)

    def add(self, location, statuses):
        index = len(self.locations)
        self.locations.append(location)
        self.present.update(statuses.keys())
        for name, status in statuses.items():
            require(status in STATES, f'Unexpected status for {name} at {location}')
            if status != 'unavailable':
                self.measured[name].add(index)
            if status == 'equal':
                self.equal[name].add(index)

    def check(self, scope, label):
        require(set(scope) <= {'full', 'equal', 'measured'}, f'Unknown coverage key for {label}')
        full = scope.get('full', [])
        equal = scope.get('equal', {})
        measured = scope.get('measured', {})
        require((full or equal or measured) and len(set(full)) == len(full)
                and not set(full).intersection(set(equal) | set(measured)), f'Invalid coverage for {label}')
        count = len(self.locations)
        for name in sorted(set(full) | set(equal) | set(measured)):
            hits = indices(equal[name], count) if name in equal else set()
            if name in full:
                hits = set(range(count))
            samples = indices(measured[name], count) if name in measured else hits
            require(hits <= samples, f'Inconsistent equality and measurement ranges for {label} {name}')
            for expected, observed, reason in ((hits, self.equal, 'no longer equal'),
                                               (samples, self.measured, 'no longer measured')):
                missing = expected - observed.get(name, set())
                if missing:
                    first = self.locations[min(missing)]
                    raise ValueError(f'{label} {name} {reason} at {first} ({len(missing)} observations)')

    def counts(self, name):
        hits = len(self.equal.get(name, ()))
        samples = len(self.measured.get(name, ()))
        return dict(equal=hits, different=samples-hits, unavailable=len(self.locations)-samples)

    def selector_counts(self):
        """Separate omitted phase-specific fields from explicitly unavailable observations."""
        fields = {}
        for key in sorted(self.present):
            record = self.counts(key)
            record['omitted'] = len(self.locations) - self.present[key]
            record['unavailable'] -= record['omitted']
            fields[key] = record
        return fields


def valid_link(event, selector, owner, native_only):
    """A native-only slot may gain a unique owner. Reviewed links always require a selector."""
    outcome = event['outcome']
    if native_only and outcome == 'unlinked':
        return (type(event.get('claims')) is int and event['claims'] == 0
                and not event['fields'] and not {'type', 'key', 'managedSelector'}.intersection(event))
    if 'claims' in event or not event.get('key'):
        return False
    if owner is not None and event.get('type') != owner:
        return False
    if native_only and outcome == 'unmappedSelector':
        return bool(event.get('type')) and event['managedSelector'] is None and not event['fields']
    return (outcome == 'matched' and type(event['managedSelector']) is int
            and event['managedSelector'] == selector)


def occupied(memory, frame, events, *, owners=None, native_only=()):
    """Check one record per native occupant in canonical address order. Default to strict links."""
    links = {event['address']: event for event in events}
    require(len(links) == len(events), f'Duplicate actor observation at frame {frame}')
    result = []
    for pool, address in SLOTS:
        if not memory[address]:
            continue
        selector = memory[address + 10]
        event = links.pop(address, None)
        label = f'{pool}/{selector:02X}'
        require(event and event['frame'] == frame and event['pool'] == pool
                and type(event['nativeSelector']) is int and event['nativeSelector'] == selector
                and valid_link(event, selector, (owners or {}).get(label), label in native_only),
                f'{label} missing or incorrectly linked at frame {frame} ${address:04X}')
        result.append((label, address, event))
    require(not links, f'Extra actor links at frame {frame}')
    return result


def check_profile(level, frame):
    require(level['game'] == 'X1' and level.get('originalSlots') is True and level.get('x1TransferTiming') is True
            and all(level.get(name) == 'x1-strict' for name in ('physics', 'player', 'buster')),
            f'Expected strict X1, original slots and transfer timing at frame {frame}')


class Scan:
    def __init__(self, native, case):
        self.native = native
        self.case = case
        self.native_only = case.get('nativeOnly', {})
        require(not (case['actors'].keys() & self.native_only.keys()), 'Overlapping actor coverage')
        self.owners = {k: spec['owner'] for k, spec in case['actors'].items() if 'owner' in spec}
        require(all(isinstance(owner, str) and owner.strip() for owner in self.owners.values()),
                'Invalid actor owner type')
        self.counts = {k: spec['count'] for k, spec in case['actors'].items()}
        self.counts.update(self.native_only)
        require(all(type(n) is int and n > 0 for n in self.counts.values()), 'Invalid actor count')
        self.digest = hashlib.sha256()
        self.frames = Coverage()
        self.actors = defaultdict(Coverage)
        self.outcomes = defaultdict(Counter)
        self.events = []

    def observe(self, frame, row):
        level = row['other']['level']
        check_profile(level, frame)
        require(row['camera'] and scene.vector(row['camera'].get('foreground')),
                f'Missing foreground scroll at frame {frame}')
        if not frame:
            require(self.case['stage'] == f"X1/{level['stage']:02d}" and type(level['checkpoint']) is int
                    and level['checkpoint'] == self.case['checkpoint'], 'Wrong stage or checkpoint at frame zero')
        data = self.native.read(scene.SIZE)
        require(frame == len(self.frames.locations) and len(data) == scene.SIZE,
                f'Unexpected native input at frame {frame}')
        self.digest.update(data)
        # Preserve controller-family membership and combined score semantics from the reader.
        observed = scene.measurements('x1', data, row)
        scores = {key: dict.fromkeys(STATES, 0) for key in set(observed) | {'motionCameraHealthRng'}}
        scene.score(scores, frame, observed)
        self.frames.add(f'frame {frame}', {key: next(s for s in STATES if record[s])
                                           for key, record in scores.items()})
        slots = occupied(data, frame, self.events, owners=self.owners, native_only=self.native_only)
        for label, address, event in slots:
            self.outcomes[label][event['outcome']] += 1
            statuses = {name: pair['status'] for name, pair in event['fields'].items()}
            self.actors[label].add(f'frame {frame} ${address:04X}', statuses)
        self.events.clear()

    def finish(self, result):
        require(not self.events and not self.native.read(1) and self.digest.hexdigest() == result['sceneSha256'],
                'Native input or slot observation stream changed during comparison')
        require(self.frames.measured.keys() <= result['metrics'].keys(), 'Unreported X1 metric')
        for key, record in result['metrics'].items():
            require(all(record[k] == v for k, v in self.frames.counts(key).items()),
                    f'Inconsistent frame counts for {key}')
        pools = result['actorComparison']['pools']
        require(pools.keys() == {pool for pool, *_ in POOLS}, 'Incomplete slot inventory')
        for pool, reported in pools.items():
            labels = [k for k in self.actors if k.startswith(pool + '/')]
            outcomes = Counter()
            fields = defaultdict(Counter)
            for label in labels:
                outcomes.update(self.outcomes[label])
                for name, counts in self.actors[label].selector_counts().items():
                    fields[name].update(counts)
            require(sum(len(self.actors[k].locations) for k in labels) == reported['occupied']
                    and all(reported[k] == outcomes[k] for k in ('matched', 'unmappedSelector', 'unlinked'))
                    and not any(reported[k] for k in ('ambiguous', 'emptyLinked', 'selectorMismatch')),
                    f'Inconsistent slot counts for {pool}')
            require(fields.keys() == reported['metrics'].keys()
                    and all(reported['metrics'][k][s] == counts[s] for k, counts in fields.items() for s in STATES),
                    f'Inconsistent slot metrics for {pool}')
        managed = result['actorComparison']['managed']
        require(not managed.get('outsidePoolLinks') and not managed.get('conflictingSlots'),
                'Invalid managed slot ownership')

    def check(self):
        case = self.case
        movie = case['movie']
        require(len(self.frames.locations) == case['states'], f'Wrong frame count for {movie}')
        self.frames.check(case['fields'], movie)
        require(self.actors.keys() == self.counts.keys(), f'Changed native selector inventory for {movie}')
        for label, expected in self.counts.items():
            actual = self.actors[label]
            require(len(actual.locations) == expected, f'Wrong occurrence count for {movie} {label}')
            if label in case['actors']:
                actual.check(case['actors'][label]['fields'], f'{movie} {label}')


def one(rows, case, label):
    matches = [row for row in rows if row.get('movieSha256') == case['movieSha256']]
    require(len(matches) == 1, f"Expected exactly one {label} for {case['movie']}")
    return matches[0]


def check_launch(case, launch, receipt):
    name, length = case['movie'], case['states']
    require(launch['movie'] == receipt['movie'] == name and receipt['movieSha256'] == launch['movieSha256']
            == case['movieSha256'] and launch['stage'] == case['stage'] and launch['checkpoint'] == case['checkpoint']
            and type(launch['checkpoint']) is int and type(launch['exitCode']) is int
            and launch['profile'] == 'x1-strict' and launch['movieStart'] == 'CoreState'
            and launch['exitCode'] == 0 and launch['x1TransferTiming'] is True
            and launch['originalGroundJumps'] is False, f'Invalid LevelSmoke launch for {name}')
    actors = receipt['actorComparison']
    require(receipt['game'] == 'x1' and receipt['status'] == 'compared' and receipt['wholeSceneParity'] is False
            and all(type(receipt[k]) is int for k in ('observedStates', 'comparedStates', 'inputs'))
            and receipt['observedStates'] == receipt['comparedStates'] == length == receipt['inputs'] + 1
            and actors['wholeSceneParity'] is False and type(actors['states']) is int and actors['states'] == length
            and re.fullmatch('[0-9a-f]{64}', receipt['traceSha256']) and receipt['sceneSha256'] == case['sceneSha256'],
            f'Incomplete or stale comparison for {name}')


def check_identity(identity, entry, receipt):
    for label, source in (('inventory', entry), ('receipt', receipt)):
        require(all(type(source.get(k)) is type(v) and source[k] == v for k, v in identity.items()),
                f"BK2 identity disagrees with {label} for {identity['movie']}")


def replay(case, movie, trace, entry, captures, receipt):
    identity = scene.inspect_movie(movie)
    check_identity(identity, entry, receipt)
    require(identity['game'] == 'x1' and identity['startsFromSavestate'] is True
            and identity['movieSha256'] == case['movieSha256']
            and identity['inputs'] + 1 == case['states'], f'Wrong BK2 for {movie.name}')
    source, pin = scene.reference(identity, entry, captures, scene.ROOT)
    require(source and pin == entry['native']['sceneSha256'] == case['sceneSha256'],
            f'Missing or inconsistent native WRAM for {movie.name}')
    # The observer gets validated managed frames. An independent cursor supplies the original
    # bytes, with its own EOF and digest checks, without adding a second managed JSON decoder.
    with scene.open_binary(source) as native:
        scan = Scan(native, case)
        result = scene.compare(movie, trace, entry, captures, observer=scan.observe,
                               actor_observer=scan.events.append)
        require(result['status'] == 'compared' and result['sceneSha256'] == pin
                and result['traceSha256'] == receipt['traceSha256'], f'Changed capture for {movie.name}')
        scan.finish(result)
    scan.check()
    pools = result['actorComparison']['pools']
    return dict(movie=movie.name, movieSha256=identity['movieSha256'], states=case['states'],
                sceneSha256=pin, traceSha256=result['traceSha256'], unmapped=result['unmapped'],
                managedInventory=result['actorComparison']['managed'],
                metrics={key: scan.frames.counts(key) for key in result['metrics']},
                pools={key: {k: pool[k] for k in ('occupied', 'matched', 'unmappedSelector', 'unlinked',
                                                   'matchedHidden', 'matchedLogical', 'matchedPending')}
                       for key, pool in pools.items()},
                selectors={label: dict(count=len(items.locations), outcomes=dict(scan.outcomes[label]),
                                       fields=items.selector_counts())
                           for label, items in sorted(scan.actors.items())})


def check(movies, runs, captures):
    fixture = scene.document(FIXTURE)
    require(fixture['schema'] == 'xsharp-x1-movie-progress-v1' and len(fixture['cases']) == 4
            and all(len({c[key] for c in fixture['cases']}) == 4 for key in ('movie', 'movieSha256', 'sceneSha256'))
            and fixture['pools'] == [list(p) for p in POOLS], 'Invalid progress fixture or changed slot layout')
    inventory = scene.document(scene.ROOT / 'docs/parity/movie-coverage.json')['movies']
    reports = [(run, scene.document(run / 'report.json')) for run in runs]
    sources = {}
    jobs = []
    for case in fixture['cases']:
        name, stage = case['movie'], case['stage']
        selected = [(run, report) for run, report in reports
                    if any(m.get('movieSha256') == case['movieSha256']
                           for m in report['movies'] + report['launches'])]
        require(len(selected) == 1, f'Expected a single run for {name}')
        run, report = selected[0]
        require(report['schema'] == 'xsharp-movie-scene-diagnostic-v1' and report['wholeSceneParity'] is False,
                f'Invalid scene report for {name}')
        receipt = one(report['movies'], case, 'movie receipt')
        check_launch(case, one(report['launches'], case, 'launch'), receipt)
        for key, digest in [('host', report['hostSha256']), ('assets', report['assets']['XSharp.Assets.X1.dll']),
                            (stage, report['levels'][stage])]:
            require(re.fullmatch('[0-9a-f]{64}', digest) and sources.setdefault(key, digest) == digest,
                    f'Missing or inconsistent {key} digest for {name}')
        entry = one(inventory, case, 'inventory record')
        trace = run / (Path(name).stem + '.jsonl.gz')
        jobs.append((case, movies / name, trace, entry, captures, receipt))
    return dict(schema='xsharp-x1-movie-progress-check-v1', wholeSceneParity=False,
                sources=sources, movies=[replay(*job) for job in jobs])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', type=Path, required=True, help='Directory containing the four original BK2s')
    parser.add_argument('--run', type=Path, action='append', required=True, help='LevelSmoke report and trace folder')
    parser.add_argument('--captures', type=Path, action='append', default=[], help='Additional native capture folder')
    args = parser.parse_args()
    try:
        print(json.dumps(check(args.movies, args.run, args.captures), indent=2))
    except scene.ERRORS as error:
        print(f'X1 movie progress check failed: {error}', file=sys.stderr)
        return 1
    return 0


if __name__ == '__main__':
    sys.exit(main())
