"""Recompare live global and inventory fields for each saved-start recording.

Only fields that agree through the last input are listed. Each reference
digest is resolved from the independent WRAM receipt, never from the run.
An entry here does not certify the movie or supply any playback state.
"""
import json
from pathlib import Path
import re

import check_movie_timelines as timeline
import compare_movie_scene as scene
import movie_wram_receipts
from movie_progress_receipts import one
from verified_movies import ROOT, require


FIXTURE = ROOT / 'docs/parity/movie-world-state.json'
FIELDS = ('stage', 'checkpoint', 'health', 'healthCapacity', 'rng', 'bounds', 'requestedBounds',
          'logicCounter', 'taskCounter', 'brightness', 'invincibilityTimer', 'chargePhase', 'chargeClock',
          'chargePaletteTimer', 'lives', 'heartTankCount', 'armorMask', 'chipMask', 'rideArmorMask',
          'subTanks', 'weaponMask', 'weaponEnergy', 'selectedWeaponOffset')
COMMON = {'stage', 'healthCapacity', 'heartTankCount', 'armorMask'}


def cases(fixture=None):
    if fixture is None:
        fixture = scene.document(FIXTURE)
    rows = fixture['cases']
    inventory = scene.document(ROOT / 'docs/parity/movie-coverage.json')['movies']
    saved = {r['movie']: r for r in inventory if r['startsFromSavestate'] is True}
    require(fixture['schema'] == 'xsharp-movie-world-state-v1' and fixture['wholeSceneParity'] is False and
            len(saved) == len(rows) and {r['movie'] for r in rows} == saved.keys(), 'Invalid world state scope')
    native = movie_wram_receipts.read_manifest(ROOT / movie_wram_receipts.RECEIPT)['movies']
    result = []
    for row in rows:
        name, fields = row['movie'], row['fields']
        entry = saved[name]
        receipt = one(native, entry, 'native scene')
        game = entry['game']
        require(name.endswith('.bk2') and not any(c in name for c in '/\\:') and
                set(row) == {'movie', 'stage', 'checkpoint', 'fields'} and
                re.fullmatch(game.upper() + r'/[0-9A-F]{2}', row['stage']) and
                type(row['checkpoint']) is int and 0 <= row['checkpoint'] <= 255 and
                fields == [key for key in FIELDS if key in fields] and COMMON.issubset(fields) and
                (game == 'x3' or not {'chipMask', 'rideArmorMask'}.intersection(fields)),
                f'Invalid world state case for {name}')
        result.append(dict(row, movieSha256=entry['movieSha256'], game=game, states=receipt['states'],
                           sceneSha256=receipt['sceneSha256']))
    return result


def check(movies: Path, run: Path, captures, *, with_timelines=False):
    if with_timelines:
        scopes = timeline.check_scopes(movies, run, captures, world=cases(), timelines=timeline.cases())
        return dict(wholeSceneParity=False, **scopes)
    return timeline.check_scopes(movies, run, captures, world=cases())['world']


if __name__ == '__main__':
    parser = timeline.arguments(__doc__)
    parser.add_argument('--with-timelines', action='store_true',
                        help='Check timeline and world fields in one pass over each recording.')
    args = parser.parse_args()
    print(json.dumps(check(args.movies, args.run, args.captures, with_timelines=args.with_timelines), indent=2))
