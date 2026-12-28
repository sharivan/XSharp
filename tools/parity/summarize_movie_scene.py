"""Render public, per-recording Markdown from private scene diagnostics.

Run with --before OLD/report.json --after NEW/report.json --output review.md.
Use --all to include inventory rows missing from both runs. Leave out --before
to report a single batch. Only the reviewed inventory supplies public names.
"""
import argparse
from collections import defaultdict
import json
from pathlib import Path
import re

from verified_movies import ROOT, require, unique_fields


SCHEMA = 'xsharp-movie-scene-diagnostic-v1'
MAIN = ('position', 'velocity', 'health', 'camera', 'rng')
STARTS = ('CoreState', 'PowerOn', 'SaveRam', 'InputsOnly', 'XSharpSnapshot')
OUTCOMES = ('unlinked', 'ambiguous', 'unmappedSelector', 'selectorMismatch')


def number(value):
    require(type(value) is int and value >= 0, 'Expected a nonnegative integer count')
    return value


def digest(value):
    require(isinstance(value, str) and re.fullmatch('[a-fA-F0-9]{64}', value), 'Invalid SHA-256')
    return value.lower()


def field(value):
    require(re.fullmatch('[a-z][A-Za-z0-9_]{0,63}', value), 'Unexpected metric or pool identifier')
    return value


def first(context, states):
    if context is None:
        return ' @?'  # The address-only census has no per-frame witness.
    frame = number(context['frame'])
    require(frame < states, 'First difference outside the timeline')
    return f' @{frame}'


def score(record, states, matched=None):
    equal, different, skipped = (number(record[k]) for k in ('equal', 'different', 'unavailable'))
    total = equal + different + skipped
    # Actor fields are sampled conditionally and can have several visits per frame.
    require(total == states if matched is None else total <= matched, 'Inconsistent metric denominator')
    require(different or record.get('firstDifference') is None, 'Unexpected first difference')
    suffix = first(record.get('firstDifference'), states) if different else ''
    return f'{equal}/{equal + different}{suffix}' + (f' U{skipped}' if skipped else '')


def actors(row, fields):
    states = row['comparedStates']
    detail = row.get('actorComparison')
    if detail is None:
        # This older count uses candidate addresses alone. Never mix it with
        # the newer per-selector metrics, even for the same BK2 and trace.
        counts = row.get('observations', {})
        if 'occupiedEnemySlots' in counts:
            occupied, unlinked, equal, different = (number(counts.get(k, 0)) for k in
                ('occupiedEnemySlots', 'noUniqueManagedLink', 'linkedPositionsEqual', 'linkedPositionsDifferent'))
            require(unlinked + equal + different == occupied, 'Inconsistent enemy census')
            fields['Address only', 'enemy positions'] = (f'{equal}/{equal + different}'
                + (' @?' if different else '') + f', unlinked {unlinked} of {occupied}')
        else:
            fields['Actors', 'field checks'] = 'not reported'
        return
    require(detail['wholeSceneParity'] is False and number(detail['states']) == states,
            'Invalid actor scope or state count')
    for name, pool in detail['pools'].items():
        label = 'Actors / ' + field(name)
        matched, occupied = number(pool['matched']), number(pool['occupied'])
        require(matched + sum(number(pool[k]) for k in OUTCOMES) == occupied, 'Inconsistent actor links')
        links = [f'{matched}/{occupied} linked']
        for key in (*OUTCOMES, 'emptyLinked'):
            count = number(pool[key])
            if count:
                links.append(f'{key} {count}' + first(pool.get('first', {}).get(key), states))
        fields[label, 'slot links'] = ', '.join(links)
        for key, metric in pool['metrics'].items():
            column = ('Graphics layers', name + ' OBJ priority') if key == 'objPriority' else (label, field(key))
            fields[column] = score(metric, states, matched)


def metrics(row):
    fields = {}
    for name, counts, keys in (
            ('Managed census', row.get('observations', {}), ('actors', 'logical', 'hiddenSprites', 'pending')),
            ('Managed slots', row.get('actorComparison', {}).get('managed', {}),
             ('eligible', 'withoutSlot', 'conflictingSlots', 'outsidePoolLinks', 'inactive', 'inactiveWithSlot'))):
        visits = [f'{k} {number(counts[k])}' for k in keys if k in counts]
        if visits:
            fields[name, 'observations'] = ', '.join(visits)
    if row['status'] == 'compared':
        for key, metric in row['metrics'].items():
            if key in MAIN:
                domain = 'Overview'
            elif key == 'playerObjPriority':
                domain = 'Graphics layers'
            elif key in ('bounds', 'requestedBounds'):
                domain = 'Camera'
            elif key in ('image', 'imageTimer', 'controllerFamily'):
                domain = 'Player animation'
            elif key in ('motion', 'motionCameraHealthRng'):
                domain = 'Recorded joint metric'
            else:
                domain = 'Globals'
            fields[domain, field(key)] = score(metric, row['comparedStates'])
        for domain in ('Camera', 'Globals', 'Player animation'):
            if not any(kind == domain for kind, _ in fields):
                fields[domain, 'other fields'] = 'not reported'
        fields.setdefault(('Graphics layers', 'playerObjPriority'), 'not reported')
        fields['Graphics layers', 'tile masks and OAM order'] = 'unavailable in low WRAM'
        actors(row, fields)
        if not any(kind == 'Graphics layers' and name.endswith(' OBJ priority') for kind, name in fields):
            fields['Graphics layers', 'actor OBJ priority'] = 'not reported'
    else:
        require(not row.get('metrics') and not row.get('actorComparison'), 'Unpaired trace with paired scores')
        fields['Native', 'scene checks'] = 'no paired WRAM'
    animation = row.get('x2PlayerAnimation')
    if animation is None and row.get('game') == 'x2':
        fields['X2 script', 'observer'] = 'not reported'
    elif animation is not None:
        require(row.get('game') == 'x2', 'Unexpected X2 animation observer')
        status = animation['status']
        require(status in ('unsupported', 'queue-only', 'managed-only', 'compared'), 'Unknown animation scope')
        script = animation.get('metrics', {})
        require(status != 'unsupported' or not script, 'Unsupported script has scores')
        require(status == 'unsupported' or (status == 'compared') == (row['status'] == 'compared'),
                'Script and scene disagree about the WRAM reference')
        require(status != 'queue-only' or 'transferQueue' in script, 'Missing queue comparison')
        fields['X2 script', 'observer'] = status
        for key, metric in script.items():
            # Only the independently recorded transfer queue can be scored without WRAM.
            if status != 'compared' and not (status == 'queue-only' and key == 'transferQueue'):
                require(not metric['equal'] and not metric['different'], 'Script scores without a reference')
            fields['X2 script', field(key)] = score(metric, row['observedStates'])
    return fields


def inspect(row, launch, schema):
    if schema != SCHEMA:
        return 'unsupported schema', '-', {}
    require(row['wholeSceneParity'] is False and row.get('assisted', False) is False,
            'Expected an unassisted partial scene diagnostic')
    status = row['status']
    require(status in ('compared', 'managed-only', 'failed', 'invalid', 'missing'), 'Unknown replay status')
    start = row.get('movieStart', launch.get('movieStart'))
    require(start is None or start in STARTS and launch.get('movieStart', start) == start,
            'Inconsistent decoder start')
    seen, compared = number(row['observedStates']), number(row['comparedStates'])
    if status in ('compared', 'managed-only'):
        require(seen == number(row['inputs']) + 1 and compared == (seen if status == 'compared' else 0)
                and start in (None, 'CoreState') and launch.get('exitCode', 0) == 0, 'Incomplete diagnostic timeline')
        return status, f'{seen} / {compared}', metrics(row)
    require(not seen and not compared, 'A failed or absent trace cannot supply measurements')
    if status == 'failed':
        if start and start != 'CoreState':
            status += ' · unsupported start ' + start
        else:
            status += ' · ' + (start or 'start unknown')
        code = row.get('exitCode', launch.get('exitCode'))
        if code is not None:
            require(type(code) is int and code and launch.get('exitCode', code) == code, 'Inconsistent exit code')
            status += f' · exit {code}'
    return status, '0 / 0', {}


def collect(reports, side, identities, batches):
    cases = {}
    for index, report in enumerate(reports, 1):
        label, schema = f'{side}{index}', report.get('schema')
        known = schema == SCHEMA
        require(not known or report['wholeSceneParity'] is False and report.get('assisted', False) is False,
                'Expected an unassisted partial diagnostic')
        version = re.fullmatch(r'xsharp-movie-scene-diagnostic-(v[0-9]+)', schema or '')
        flavor = version[1] if version else 'unknown'
        host = digest(report['hostSha256'])[:12] if 'hostSha256' in report else 'unreported'
        batches.append(f'| {label} | {flavor} | {host} |')
        launches = {}
        for launch in report.get('launches', []):
            if 'movieSha256' in launch:
                key = digest(launch['movieSha256'])
                require(key not in launches, 'Duplicate launch')
                launches[key] = launch
        rows = report['movies']
        require(len(rows) == number(report['movieCount']), 'Wrong movie count')
        for i, row in enumerate(rows, 1):
            if 'movieSha256' in row:
                key = digest(row['movieSha256'])
            else:
                require(not known or row['status'] == 'invalid', 'Missing BK2 digest')
                key = f'unknown-{label}-{i}'  # Never merge invalid cases by a private filename.
            require(key not in cases, f'Duplicate recording on side {side}')
            metadata = identities.setdefault(key, {})
            for name in ('game', 'inputs', 'romSha1', 'core'):
                if name in row:
                    require(metadata.setdefault(name, row[name]) == row[name], 'Conflicting BK2 metadata')
            result, counts, fields = inspect(row, launches.get(key, {}), schema)
            scene = digest(row['sceneSha256']) if known and row.get('sceneSha256') else None
            cases[key] = (label, result, counts, fields, scene)
    return cases


def title(key, metadata):
    # Only use labels from the reviewed inventory. No paths, host messages,
    # trace values, actor keys or unlisted BK2 names enter the public report.
    game = metadata.get('game')
    require(game in ('x1', 'x2', 'x3', None), 'Unexpected game')
    name = metadata.get('movie', '')
    if not re.fullmatch(r"[\w ,.'()\-]+\.bk2", name, re.IGNORECASE):
        name = 'Unlisted.bk2'
    suffix = key if key.startswith('unknown-') else key[:12]
    return f"{(game or '?').upper()} · {name[:-4]} · {suffix}"


def details(name, cases):
    values = defaultdict(dict)
    for i, (_, _, _, fields, _) in enumerate(cases):
        for (domain, key), result in fields.items():
            if domain != 'Overview':
                values[domain, key][i] = result
    if not values:
        return []
    # Group identical cells visually without summing unrelated fields.
    groups = defaultdict(list)
    for (domain, key), scores in values.items():
        groups[domain, tuple(scores.get(i, '-') for i in range(len(cases)))].append(key)
    header = ['Domain', 'Field', *[c[0] for c in cases]]
    lines = [f'<details><summary>{name}</summary>', '', '| ' + ' | '.join(header) + ' |',
             '| ' + ' | '.join(['---'] * len(header)) + ' |']
    for (domain, scores), keys in groups.items():
        lines.append('| ' + ' | '.join([domain, ', '.join(keys), *scores]) + ' |')
    return [*lines, '', '</details>', '']


def render(before, after, inventory, *, include_all=False):
    identities = {digest(row['movieSha256']): dict(row) for row in inventory['movies']}
    require(len(identities) == len(inventory['movies']), 'Duplicate inventory identity')
    batch_rows = []
    sides = []
    if before:
        sides.append(collect(before, 'B', identities, batch_rows))
    sides.append(collect(after, 'A', identities, batch_rows))
    keys = set(identities) if include_all else set().union(*sides)
    require(after and keys, 'No recordings to report')
    lines = [
        '# Unassisted BK2 scene diagnostics', '',
        'B identifies the earlier batches and A the later ones. Recordings are joined by the full BK2 SHA-256.',
        'Only digest prefixes appear here. These component checks cannot certify a whole scene.',
        '',
        '| Batch | Scene schema | Host SHA-256 |', '| --- | --- | --- |', *batch_rows, '',
        'Expected states include frame zero and all inputs. Seen and compared count managed and paired',
        'states respectively. Each field shows **equal/scored**, with scored equal to matches plus differences.',
        '**@** marks the first difference, **@?** an unrecorded frame and **U** unavailable observations',
        'excluded from the denominator.',
        'A dash means the report did not supply a field. Motion uses separate position and velocity counts.',
        'Unknown schema versions are listed without scores. Reports can differ in scope even within v1.',
        '',
        '| Recording | Batch | Status | Expected | Seen / compared | Position | Velocity | HP | Camera | RNG |',
        '| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |',
    ]
    extras = []
    for key in sorted(keys, key=lambda k: title(k, identities[k]).casefold()):
        name = title(key, identities[key])
        inputs = identities[key].get('inputs')
        expected = str(number(inputs) + 1) if inputs is not None else '?'
        cases = [side.get(key, ('-' if len(sides) == 1 else 'BA'[i], 'not run', '-', {}, None))
                 for i, side in enumerate(sides)]
        if len({case[4] for case in cases if case[4]}) > 1:
            name += ' (reference changed)'
        for label, status, counts, fields, _ in cases:
            cells = [fields.get(('Overview', k), '-') for k in MAIN]
            lines.append('| ' + ' | '.join([name, label, status, expected, counts, *cells]) + ' |')
        extras.extend(details(name, cases))
    if extras:
        lines.extend([
            '', '## Other fields by recording', '',
            'Fields sharing a row have identical counts and first reported differences. X2 script measurements',
            'are separate from the player pose. Managed-only traces can still have an independent queue check.',
            '',
            'Census counts describe visits across frames. Actor links count unique owners with the matching',
            'selector over occupied slot visits. Each link problem shows its first occurrence. Links to empty',
            'slots are outside the denominator.',
            'Field scores use only the visits inspected for that field. The older address-only census lacks',
            'selector checks and divergence frames. Neither method establishes actor identity across lifetimes.',
            '', *extras,
        ])
    return '\n'.join(lines).rstrip() + '\n'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--before', type=Path, action='append', default=[],
                        help='Earlier report, repeat for split batches')
    parser.add_argument('--after', type=Path, action='append', required=True,
                        help='Later report, repeat for split batches')
    parser.add_argument('--inventory', type=Path, default=ROOT / 'docs/parity/movie-coverage.json')
    parser.add_argument('--all', action='store_true', help='Include reviewed recordings absent from both batches')
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    text = render([read(p) for p in args.before], [read(p) for p in args.after], read(args.inventory),
                  include_all=args.all)
    with args.output.open('x', encoding='utf-8', newline='\n') as stream:
        stream.write(text)


if __name__ == '__main__':
    main()
