"""Resolve retained placement links from the independently verified X2 and X3 event streams."""
from functools import lru_cache
from hashlib import sha256
import json
from zipfile import ZipFile

from movie_identity import GAMES_BY_SHA1
from verified_movies import ROOT, require


@lru_cache(maxsize=2)
def _streams(game):
    receipt = ROOT / 'docs/levels/native-event-handlers-source.json'
    games = json.loads(receipt.read_text(encoding='utf-8-sig'))['games']
    source, = (entry for entry in games if entry['game'] == game)
    require(game in ('X2', 'X3') and GAMES_BY_SHA1.get(source['romSha1']) == game.lower(),
            f'Wrong {game} event inventory')
    return {level['stage']: level['nativeEventsSha256'] for level in source['levels']}


@lru_cache(maxsize=28)
def _markers(game, stage):
    # The link indexes the complete ordered source stream, including
    # non-event actors. The managed entities and trace are independent.
    expected = _streams(game).get(stage)
    if expected is None:
        return {}
    secondary = game == 'X3' and stage == 14
    package = 11 if secondary else stage
    key = 'events/vile-alive.json' if secondary else 'events/native.json'
    path = ROOT / f'XSharp.LevelSandbox/Assets/Levels/{game}/{package:02d}.xlevel'
    with ZipFile(path) as archive:
        require(archive.namelist().count(key) == 1, f'Expected one {game} event stream')
        raw = archive.read(key)
    if secondary:
        # extract_native_event_handlers records the compact event array
        # independently of Doppler II's secondary route wrapper.
        route = json.loads(raw)
        require(route['stageId'] == stage, 'Wrong X3 secondary route')
        raw = json.dumps(route['events'], separators=(',', ':')).encode()
    require(sha256(raw).hexdigest().upper() == expected, f'Unverified {game} event stream')
    markers = {}
    for index, row in enumerate(json.loads(raw)):
        require(row['index'] == index, f'Unordered {game} source rows')
        markers[0xFA02 + index * 5, row['type'], row['id'], row['subtype']] = row['x'], row['y']
    return markers


def marker(game, stage, link, family, selector, subtype):
    if link < 0xFA02 or (link - 0xFA02) % 5:
        return None
    point = _markers(game, stage).get((link, family, selector, subtype))
    return None if point is None else [point[0] << 16, point[1] << 16]
