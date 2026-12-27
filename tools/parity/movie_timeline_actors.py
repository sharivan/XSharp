"""Preserve measured actor links on opted-in timelines. No complete scene claim."""
from collections import Counter, defaultdict
import hashlib
import json
import re

import compare_movie_scene as scene
from check_x1_movie_progress import indices
from movie_progress_receipts import one
from movie_scene_actors import claims, exact, profile
from movie_scene_armor_x2 import include_followers
from verified_movies import require


FIXTURE = scene.ROOT / 'docs/parity/movie-timeline-actors.json'
STATES = ('equal', 'different', 'unavailable')


def attach(rows):
    """A missing case must fail instead of silently removing its actor protection."""
    fixture = scene.document(FIXTURE)
    scopes = fixture['cases']
    require(fixture['schema'] == 'xsharp-movie-timeline-actors-v1' and fixture['wholeSceneParity'] is False
            and len(scopes) == 4 and len({s['movieSha256'] for s in scopes}) == 4, 'Invalid actor fixture')
    for scope in scopes:
        case = one(rows, scope, 'protected actor timeline')
        require('actors' not in case and 'pools' not in scope and case['game'] in ('x1', 'x2')
                and all(exact(scope[k], case[k]) for k in ('movie', 'states', 'sceneSha256'))
                and all(re.fullmatch('[0-9a-f]{64}', scope[k]) for k in ('linksSha256', 'baselineTraceSha256')),
                f"Incorrect actor fixture for {case['movie']}")
        case['actors'] = scope


def expand(spec):
    """Decode zero-based occurrences within one native pool/selector stream."""
    n = spec['count']
    allowed = {'count', 'owners', 'fields', 'hidden', 'logical', 'pending', 'linkOnly'}
    require(type(n) is int and n > 0 and spec.keys() <= allowed, 'Invalid selector scope')

    def mask(text):
        return set(range(n)) if text == '*' else indices(text, n)

    hidden, logical, pending = (mask(spec[k]) if k in spec else set() for k in ('hidden', 'logical', 'pending'))
    owners = [None] * n
    required = [set() for _ in range(n)]
    for owner, text in spec['owners'].items():
        for i in mask(text):
            require(owner.strip() and owners[i] is None, 'Invalid or overlapping owner ranges')
            owners[i] = owner
    seen = set()
    for names, text in spec['fields'].items():
        fields = names.split()
        require(fields and len(fields) == len(set(fields) - seen), 'Duplicate or empty actor field group')
        seen.update(fields)
        for i in mask(text):
            required[i].update(fields)
    # A logical controller can own its slot before its first measurable
    # dispatch. Declare each such link separately, never a pending sprite.
    links = mask(spec['linkOnly']) if 'linkOnly' in spec else set()
    require(all(owners) and not hidden & logical and links <= logical - pending
            and links == {i for i in range(n) if not required[i]}, 'Incomplete actor mask')
    return [(owners[i], None if i in logical else i not in hidden, i in pending, required[i]) for i in range(n)]


class Scan:
    def __init__(self, case, native):
        self.case, self.native = case, native
        scope = case['actors']
        self.expected = {k: expand(spec) for k, spec in scope['selectors'].items()}
        self.occupied = sum(map(len, self.expected.values()))
        self.measured = sum(len(row[3]) for rows in self.expected.values() for row in rows)
        require(self.occupied and exact(scope['occupied'], self.occupied) and exact(scope['measured'], self.measured),
                'Wrong protected slot or field count')
        self.layout = profile(case['game']).POOLS
        selected = scope.get('pools', '*')
        names = {p[0] for p in self.layout}
        groups = {label.partition('/')[0] for label in self.expected}
        require(groups <= names and all(re.fullmatch('[^/]+/[0-9A-F]{2}', label) for label in self.expected),
                'Invalid native actor selector')
        if selected != '*':
            require(type(selected) is list and selected and all(isinstance(p, str) for p in selected)
                    and len(set(selected)) == len(selected)
                    and set(selected) < names and set(selected) == groups,
                    'Missing, duplicate or unsupported protected actor pool')
            names = set(selected)
        self.pools = [p for p in self.layout if p[0] in names]
        # The address layout decides what belongs to a pool. The observed
        # selector, owner and event labels cannot move a slot out of scope.
        self.excluded = {pool for pool, *_ in self.layout if pool not in names}
        self.excluded_slots = {a for pool, start, end, stride in self.layout if pool in self.excluded
                               for a in range(start, end, stride)}
        if not self.excluded:
            require(all(row[3] for rows in self.expected.values() for row in rows),
                    'Full actor inventories require a measured field at every occurrence')
        self.link_only = []
        self.excluded_claims = 0
        self.events, self.owners, self.frames = [], {}, 0
        self.links, self.digest = hashlib.sha256(), hashlib.sha256()
        self.counts, self.totals = Counter(), defaultdict(Counter)
        self.metrics = defaultdict(lambda: defaultdict(Counter))
        self.extra = defaultdict(Counter)

    def observe(self, frame, row):
        game = self.case['game']
        level = row['other']['level']
        expected = 'x1-strict' if game == 'x1' else game
        require(exact(frame, self.frames) and level['game'] == game.upper() and level['originalSlots'] is True
                and level['x1TransferTiming'] is (game == 'x1')
                and all(level[k] == expected for k in ('physics', 'player', 'buster'))
                and self.case['stage'] == f"{level['game']}/{level['stage']:02d}"
                and (frame or exact(level['checkpoint'], self.case['checkpoint'])), f'Wrong actor profile at {frame}')
        data = self.native.read(scene.SIZE)
        require(len(data) == scene.SIZE, f'Missing native state at frame {frame}')
        self.digest.update(data)
        events = {e['address']: e for e in self.events}
        require(len(events) == len(self.events), f'Duplicate actor link at frame {frame}')
        if self.excluded:
            events = {a: event for a, event in events.items() if a not in self.excluded_slots}
        actors = row['entities']
        if game == 'x2':
            actors = include_followers(actors, row['player'])
        active = {}
        for key, actor in actors.items():
            state = actor['state']
            if state.get('removing', False) or not (state['spawning'] or state['alive']):
                continue
            slots = claims(actor)
            require(len(slots) <= 1 and not slots.intersection(active), f'Ambiguous actor claims at frame {frame}')
            for address in slots:
                if address in self.excluded_slots:
                    self.excluded_claims += 1
                else:
                    active[address] = key
        # The native bytes, never the emitted events, define the occurrence order.
        for pool, start, end, stride in self.pools:
            for address in range(start, end, stride):
                if not data[address]:
                    continue
                selector = data[address + 10]
                label = f'{pool}/{selector:02X}'
                where = f'{label} frame {frame} slot {address:#06x}'
                event = events.pop(address, None)
                key = active.pop(address, None)
                i = self.counts[label]
                require(key and event and 'claims' not in event and event.get('key') == key
                        and event['outcome'] == 'matched' and event['pool'] == pool
                        and exact(event['frame'], frame) and exact(event['address'], address)
                        and exact(event['nativeSelector'], selector) and exact(event['managedSelector'], selector)
                        and i < len(self.expected.get(label, ())), f'Missing or incorrect actor link at {where}')
                kind, visible, pending, required = self.expected[label][i]
                actor = actors[key]
                require(event['type'] == actor['type'] == kind and actor['visible'] is visible
                        and actor['state']['spawning'] is pending, f'Changed owner or visibility at {where}')
                if not required:
                    self.link_only.append(where)
                # Pin identity continuity without requiring any absolute factory index.
                owner = self.owners.setdefault(key, len(self.owners))
                self.links.update(f'{frame}:{address}:{selector}:{owner}\n'.encode())
                self.counts[label] += 1
                self.totals[pool].update(dict(occupied=1, matched=1, matchedHidden=int(visible is False),
                                              matchedLogical=int(visible is None), matchedPending=int(pending)))
                self.score(pool, label, where, event['fields'], required)
        require(not events and not active, f'Extra actor links at frame {frame}')
        self.events.clear()
        self.frames += 1

    def score(self, pool, label, where, fields, required):
        missing = required - fields.keys()
        require(not missing, f'No longer measured at {where}: {sorted(missing)}')
        for name, pair in fields.items():
            native, managed = pair['native'], pair['managed']
            status = ('unavailable' if native is None or managed is None else
                      'equal' if exact(native, managed) else 'different')
            require(status == pair['status'] and (name not in required or status == 'equal'),
                    f'Incorrect {name} at {where} ({status})')
            self.metrics[pool][name][status] += 1
            if name not in required:
                self.extra[f'{label} {name}'][status] += 1

    def verify_counts(self, result):
        actors = result['actorComparison']
        managed = actors['managed']
        require(result['wholeSceneParity'] is actors['wholeSceneParity'] is False and exact(actors['states'], self.frames)
                and all(type(n) is int and n >= 0 for n in managed.values())
                and managed['eligible'] - managed.get('withoutSlot', 0) == self.occupied + self.excluded_claims
                and not managed.get('outsidePoolLinks') and not managed.get('conflictingSlots')
                and actors['pools'].keys() == {p[0] for p in self.layout}, 'Invalid actor inventory')
        for pool, start, end, stride in self.pools:
            summary = actors['pools'][pool]
            keys = ('occupied', 'matched', 'matchedHidden', 'matchedLogical', 'matchedPending', 'unlinked',
                    'ambiguous', 'unmappedSelector', 'selectorMismatch', 'emptyLinked')
            require((summary['start'], summary['endExclusive'], summary['stride']) == (start, end, stride)
                    and all(exact(summary[k], self.totals[pool][k]) for k in keys), f'Wrong {pool} slot counts')
            metrics = summary['metrics']
            require(metrics.keys() == self.metrics[pool].keys()
                    and all(exact(metrics[name][s], counts[s]) for name, counts in self.metrics[pool].items()
                            for s in STATES), f'Wrong {pool} field counts')

    def excluded_counts(self, actual, receipt):
        summaries = {}
        for pool in sorted(self.excluded):
            current = actual['actorComparison']['pools'][pool]
            previous = receipt['actorComparison']['pools'][pool]
            require(json.dumps(current, sort_keys=True) == json.dumps(previous, sort_keys=True),
                    f'Changed {pool} counts outside the protected actor scope')
            summary = {k: current[k] for k in ('occupied', 'matched', 'matchedHidden', 'matchedLogical',
                                               'matchedPending', 'unlinked', 'ambiguous', 'unmappedSelector',
                                               'selectorMismatch', 'emptyLinked')}
            summary['fields'] = {s: sum(m[s] for m in current['metrics'].values()) for s in STATES}
            summaries[pool] = summary
        return summaries

    def finish(self, actual, receipt):
        require(self.frames == self.case['states'] and not self.events and not self.native.read(1)
                and self.digest.hexdigest() == actual['sceneSha256'] == self.case['sceneSha256']
                and self.links.hexdigest() == self.case['actors']['linksSha256']
                and self.counts == {k: len(rows) for k, rows in self.expected.items()},
                f"Incomplete actor coverage or changed owner continuity for {self.case['movie']}")
        self.verify_counts(actual)
        self.verify_counts(receipt)
        totals = sum(self.totals.values(), Counter())
        return dict(wholeSceneParity=False, states=self.frames, occupied=self.occupied, measuredEqual=self.measured,
                    matchedHidden=totals['matchedHidden'], matchedLogical=totals['matchedLogical'],
                    matchedPending=totals['matchedPending'], selectors=len(self.expected),
                    managed=actual['actorComparison']['managed'], protectedPools=[p[0] for p in self.pools],
                    excludedPools=self.excluded_counts(actual, receipt), linkOnly=self.link_only,
                    additional={s: sum(v[s] for v in self.extra.values()) for s in STATES},
                    additionalFields={k: dict(v) for k, v in self.extra.items()})


def replay(case, movie, trace, entry, captures, identity, receipt):
    source, pin = scene.reference(identity, entry, captures, scene.ROOT)
    require(source and pin == case['sceneSha256'], f"Missing native actor reference for {case['movie']}")
    with scene.open_binary(source) as native:
        scan = Scan(case, native)
        result = scene.compare(movie, trace, entry, captures, observer=scan.observe, actor_observer=scan.events.append)
        return result, scan.finish(result, receipt)
