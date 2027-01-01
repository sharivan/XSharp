"""Compare isolated X1 package runs against the controller port and low WRAM.

There is no movie decoder here. Retained samples cannot identify the input
during a scripted port clear or the contents of high WRAM. Keep this separate
from the original BK2 checks and verified-movie manifest.
"""
import argparse
import gzip
import hashlib
import io
import json
from pathlib import Path

import compare_movie_scene as scene
from movie_scene_actors import SUBMISSION_GROUPS
from movie_scene_actors_x1 import POOLS
from verified_movies import ROOT, require


BASE = ROOT / 'docs/parity'
OUTPUT = BASE / 'cloud-reviews/x1-port-replay.json'
ROUTES = {
    'iceless': ('iceless',),
    'walls': ('x1-collision-regression',),
    'opening': ('penguin-stage-begin', 'penguin-stage-cave'),
    'capsule': ('penguin-stage-capsule',),
    'ride': ('penguin-stage-post-capsule', 'penguin-stage-ride-armor', 'penguin-stage-ending', 'penguin-fight')
}
ORDER = 'R L X A Right Left Down Up Start Select Y B'.split()
OUTCOMES = ('matched', 'unlinked', 'ambiguous', 'selectorMismatch', 'unmappedSelector')
COUNTS = ('equal', 'different', 'unavailable')


# $80:D23D..D29D visits each pool in ascending address order. The
# $0C98 group has no paired owner in these five port replays.
SWEEPS = ('shot', 'child', 'item', 'enemy', 'effect')
RANK = {slot: (SWEEPS.index(pool), slot)
        for pool, start, end, size in POOLS if pool in SWEEPS for slot in range(start, end, size)}


class SweepProjection:
    """Separate diagnostic for X1 queues sampled after their count was cleared.

    A normal sweep predicts submission order. It cannot prove that a given
    pair was packed. Never add these pairs to the measured order totals.
    """
    def __init__(self, raw):
        self.raw = raw
        self.counts = dict(consistent=0, inverted=0, excluded=0)

    def __call__(self, frame, address, peer, native, managed):
        if native is not None and managed is not None:
            return
        base = frame * scene.SIZE

        def queue(addr):
            selector = self.raw[base + addr + 18]
            return SUBMISSION_GROUPS.get(10 if selector & 128 else selector)

        group = queue(address)
        if (managed is None or address not in RANK or peer not in RANK or
                group is None or group != queue(peer) or self.raw[base + 0xE7 + (group if group < 3 else group - 1)]):
            self.counts['excluded'] += 1
        elif int(RANK[address] < RANK[peer]) == managed:
            self.counts['consistent'] += 1
        else:
            self.counts['inverted'] += 1
            self.counts.setdefault('firstInversion', dict(frame=frame, address=address, peer=peer))


def capture(route):
    """Require exact full-record overlaps. Cut only the post-victory reset."""
    source = bytearray()
    for folder in ROUTES[route]:
        directory = BASE / folder
        stem = directory / ('native-metadata.json' if route == 'walls' else 'native/metadata.json')
        receipt = scene.document(stem)
        with gzip.open(stem.with_name(stem.name.replace('metadata.json', 'scene.bin.gz'))) as f:
            chunk = f.read()
        require(receipt['scene_bytes_per_frame'] == scene.SIZE and
                len(chunk) == (receipt['frames'] + 1) * scene.SIZE and
                hashlib.sha256(chunk).hexdigest() == receipt['scene_sha256'].lower(),
                f'Wrong native capture in {folder}')
        if source:
            require(source[-scene.SIZE:] == chunk[:scene.SIZE], f'Broken join at {folder}')
            source.extend(chunk[scene.SIZE:])
        else:
            source.extend(chunk)
    if route == 'ride':
        flags = source[0x1F26::scene.SIZE]
        require(flags.index(0) == len(flags) - 15, 'Victory reset moved')
        del source[-15 * scene.SIZE:]
    return source


def inputs(raw, route):
    """Check independent previous/new button words before translating SNES bits."""
    def word(k):
        return raw[k] | (raw[k + 1] << 8)

    require(raw and len(raw) % scene.SIZE == 0, 'Incomplete low WRAM')
    pad = [None]
    previous, scripted, locked = word(0xA7), 0, False
    for k in range(scene.SIZE, len(raw), scene.SIZE):
        current = word(k + 0xA7)
        script = raw[k + 0x1F48] != 0
        last = 0 if script and not locked else previous
        require(last == word(k + 0xA9) and current & ~last == word(k + 0xAB),
                f'Controller history differs at {len(pad)}')
        key = current
        if script:
            require(route == 'capsule' and (locked or current == 0), 'Unexpected controller override')
            # One admissible last free input, followed by a neutral host.
            # The later rightward walk comes from the game, not the host.
            key = 0 if locked else previous
            scripted += 1
        pad.append(sum(scene.BUTTONS[name] for bit, name in enumerate(ORDER, 4) if key & (1 << bit)))
        previous, locked = current, script
    require(scripted == (662 if route == 'capsule' else 0), 'Unexpected scripted input count')
    return pad


def fields(metrics):
    summary = {key: sum(counter[key] for counter in metrics.values()) for key in COUNTS}
    # Keep both the result per metric and the first failure. Improvement on
    # one field must not hide a regression or a missing reader on another.
    summary['byField'] = {name: [counter[k] for k in COUNTS] for name, counter in sorted(metrics.items())}
    summary['firstDifference'] = {name: counter['firstDifference']['frame'] for name, counter in metrics.items()
                                  if counter['different']}
    return summary


def compare(route, trace):
    raw = capture(route)
    pad = inputs(raw, route)
    pin = hashlib.sha256(raw).hexdigest()
    # MovieSceneTrace requires an input identity. The port replay uses the
    # low-memory digest here and never publishes it as a movie digest.
    identity = dict(movieSha256=pin, game='x1', core='unspecified', inputs=len(pad) - 1)
    projection = SweepProjection(raw)
    report = scene.compare_records(trace, identity, pad, lambda: io.BytesIO(raw), pin, order_observer=projection)
    # Keep previously reviewed field counts independent from the additional
    # graphics comparisons, including pending and hidden owner visits.
    layers = {'player': report['metrics'].pop('playerObjPriority')}
    pools = {}
    for name, pool in report['actorComparison']['pools'].items():
        require(pool['occupied'] == sum(pool[k] for k in OUTCOMES), f'Incomplete {name} accounting')
        if 'objPriority' in pool['metrics']:
            layers[name] = pool['metrics'].pop('objPriority')
        first = {k: pool['first'][k]['frame'] for k in (*OUTCOMES[1:], 'emptyLinked') if pool[k]}
        pools[name] = dict(occupied=pool['occupied'], **{k: pool[k] for k in OUTCOMES},
                           emptyLinked=pool['emptyLinked'], firstMismatch=first, fields=fields(pool['metrics']))
    return dict(clips=list(ROUTES[route]), states=report['comparedStates'], sceneSha256=report['sceneSha256'],
                unmapped=report['unmapped'], globals=fields(report['metrics']), layers=fields(layers),
                order=report['actorComparison']['sameLayerOrder'], sweepProjection=projection.counts, pools=pools)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory', type=Path, help='Fresh XSHARP_TEST_X1_PORT_DIR from XSharp.Tests')
    parser.add_argument('--write', action='store_true', help='Replace the reviewed diagnostic after inspection')
    args = parser.parse_args()
    result = dict(wholeSceneParity=False, scope='Partial low WRAM comparisons, not BK2 validation.',
                  byFieldOrder=list(COUNTS), modeledInitialPlacements={'walls': [22, 25, 28]},
                  controlledInputs={'capsule': 662}, excludedResetStates={'ride': 15},
                  routes={key: compare(key, args.directory / f'{key}.jsonl.gz') for key in ROUTES})
    for key, report in result['routes'].items():
        slots = list(report['pools'].values())
        print(key, report['states'], 'states,', report['globals']['different'], 'global differences,',
              sum(p['matched'] for p in slots), 'matched of', sum(p['occupied'] for p in slots), 'occupied')
    if args.write:
        OUTPUT.write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
    else:
        require(scene.document(OUTPUT) == result, 'Port comparison changed. Review new results before --write.')


if __name__ == '__main__':
    main()
