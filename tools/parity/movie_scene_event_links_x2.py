"""Resolve X2 USA placement links independently of the actor's current position."""
from functools import lru_cache
from hashlib import sha256
import json
from zipfile import ZipFile

from verified_movies import ROOT, require


@lru_cache(maxsize=1)
def _streams():
    receipt = ROOT / 'docs/levels/native-event-handlers-source.json'
    games = json.loads(receipt.read_text(encoding='utf-8-sig'))['games']
    source, = (game for game in games if game['game'] == 'X2')
    require(source['romSha1'] == '637079014421563283CDED6AEAA0604597B2E33C', 'Wrong X2 event inventory')
    return {level['stage']: level['nativeEventsSha256'] for level in source['levels']}


@lru_cache(maxsize=13)
def _markers(stage):
    # The receipt covers the original, ordered stream, including non-event
    # actors. It is independent of the managed entity definitions and trace.
    expected = _streams().get(stage)
    if expected is None:
        return {}
    path = ROOT / f'XSharp.LevelSandbox/Assets/Levels/X2/{stage:02d}.xlevel'
    with ZipFile(path) as archive:
        raw = archive.read('events/native.json')
    require(sha256(raw).hexdigest().upper() == expected, 'Unverified X2 event stream')
    markers = {}
    for index, row in enumerate(json.loads(raw)):
        require(row['index'] == index, 'Unordered X2 source rows')
        if (row['type'], row['id']) in ((2, 0), (0, 4)):
            markers[0xFA02 + index * 5, row['type'], row['id'], row['subtype']] = row['x'], row['y']
    return markers


def _marker(stage, link, family, selector, subtype):
    point = _markers(stage).get((link, family, selector, subtype))
    return None if point is None else [point[0] << 16, point[1] << 16]


def lock_marker(stage, selector, link, rectangle):
    # $00:DD92 retains the admission row even after $02:EB51 overwrites
    # the marker with a bank-$02 rectangle pointer. A selector can recur.
    if not 0xEE6F <= rectangle < 0xFAE4 or link < 0xFA02 or (link - 0xFA02) % 5:
        return None
    return _marker(stage, link, 2, 0, selector)


def life_marker(memory, address):
    # $00:DD92 stores the same admission link for family zero. Reject
    # conflicting active claims even if the other row has no managed owner.
    if memory[address+11] != 0x80:
        return None
    link = int.from_bytes(memory[address+12:address+14], 'little')
    if link < 0xFA02 or (link - 0xFA02) % 5:
        return None
    for other in range(0x1518, 0x1818, 0x30):
        if other != address and memory[other] and int.from_bytes(memory[other+12:other+14], 'little') == link:
            return None
    return _marker(memory[0x1FAD], link, 0, 4, 0x80)
