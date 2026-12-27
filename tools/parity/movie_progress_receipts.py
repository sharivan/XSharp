"""Shared identity and launch checks for partial movie regression tests."""
import re

from verified_movies import require


def one(rows, case, label):
    matches = [row for row in rows if row.get('movieSha256') == case['movieSha256']]
    require(len(matches) == 1, f"Expected exactly one {label} for {case['movie']}")
    return matches[0]


def check_launch(case, launch, receipt, *, game='x1'):
    require(game in ('x1', 'x2', 'x3'), 'Unknown game')
    first = game == 'x1'
    name, length = case['movie'], case['states']
    require(launch['movie'] == receipt['movie'] == name and receipt['movieSha256'] == launch['movieSha256']
            == case['movieSha256'] and launch['stage'] == case['stage'] and launch['checkpoint'] == case['checkpoint']
            and type(launch['checkpoint']) is int and type(launch['exitCode']) is int
            and launch['profile'] == ('x1-strict' if first else game) and launch['movieStart'] == 'CoreState'
            and launch['exitCode'] == 0 and launch['x1TransferTiming'] is first
            and launch['originalGroundJumps'] is (not first), f'Invalid LevelSmoke launch for {name}')
    actors = receipt['actorComparison']
    require(receipt['game'] == game and receipt['status'] == 'compared' and receipt['wholeSceneParity'] is False
            and all(type(receipt[k]) is int for k in ('observedStates', 'comparedStates', 'inputs'))
            and receipt['observedStates'] == receipt['comparedStates'] == length == receipt['inputs'] + 1
            and actors['wholeSceneParity'] is False and type(actors['states']) is int and actors['states'] == length
            and re.fullmatch('[0-9a-f]{64}', receipt['traceSha256']) and receipt['sceneSha256'] == case['sceneSha256'],
            f'Incomplete or stale comparison for {name}')


def check_identity(identity, entry, receipt):
    for label, source in (('inventory', entry), ('receipt', receipt)):
        require(all(type(source.get(k)) is type(v) and source[k] == v for k, v in identity.items()),
                f"BK2 identity disagrees with {label} for {identity['movie']}")
