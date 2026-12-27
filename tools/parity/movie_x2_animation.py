"""Offline checks for the optional X2 player script projection and transfer requests."""
import csv
import hashlib
import io
import json

from verified_movies import require, unique_fields


OWNER = 'XSharp.Gameplay.X2.PlayerWeaponController'
FIELDS = ('image', 'frameFlags', 'timer', 'flags', 'scriptAddress', 'cachedFrame', 'dispatch')
TRANSFER = ('vramIncrement', 'destinationWord', 'sourceAddress', 'byteCount')


def transfer_receipt(root, identity):
    """Find independently recorded $08:949C..94AD requests by movie and CSV digests."""
    folder = root / 'XSharp.Tests/Fixtures/X2'
    matches = []
    for path in folder.glob('x2-player-graphics*-source.json'):
        meta = json.loads(path.read_text(encoding='utf-8'), object_pairs_hook=unique_fields)
        if meta['movie_sha256'].lower() == identity['movieSha256']:
            matches.append(meta)
    if not matches:
        return None, None
    require(len(matches) == 1 and matches[0]['rom_sha1'].upper() == identity['romSha1'],
            'X2 animation transfer receipt conflicts with the source')
    meta = matches[0]
    expected = meta['fixture_sha256'].lower()
    for path in folder.glob('player-graphics-transfers*.csv'):
        text = path.read_text(encoding='utf-8')
        if hashlib.sha256(text.encode()).hexdigest() != expected:
            continue
        result = {}
        previous = 0
        for row in csv.DictReader(io.StringIO(text)):
            frame = int(row['frame'])
            require(previous < frame <= identity['inputs'], 'X2 animation transfer order')
            previous = frame
            result[frame] = [[int(value) for value in request.split(':')]
                             for request in row['transfers'].split(';') if request]
        requests = [item for items in result.values() for item in items]
        require(len(result) == meta['logic_updates'] and sum(map(bool, result.values())) == meta['requests'] and
                len(requests) == meta['transfers'] and all(len(item) == 4 for item in requests) and
                sum(item[3] for item in requests) == meta['transfer_bytes'], 'X2 animation transfer totals')
        return result, expected
    raise ValueError('X2 animation transfer digest mismatch or missing fixture')


def sample(actor):
    details = actor.get('nativeActor') if isinstance(actor, dict) and actor.get('type') == OWNER else None
    return details.get('x2PlayerAnimation') if isinstance(details, dict) else None


def begin(root, identity, actors):
    if identity['game'] != 'x2':
        return None
    owners = [key for key, actor in actors.items() if sample(actor) is not None]
    if not owners:
        return None
    require(len(owners) == 1, 'X2 animation requires one observer')
    return Animation(root, identity, owners[0], sample(actors[owners[0]]))


def number(value, maximum=255):
    return type(value) is int and 0 <= value <= maximum


class Animation:
    def __init__(self, root, identity, owner, initial):
        self.owner = owner
        self.previous = None
        self.counter = None
        self.shots = self.transfers = self.transfer_bytes = 0
        require(isinstance(initial, dict) and type(initial.get('supported')) is bool,
                'X2 animation requires support metadata')
        self.supported = initial['supported']
        if not self.supported:
            self.reason = initial.get('reason')
            require(isinstance(self.reason, str) and self.reason.strip(), 'X2 animation requires a reason')
            return
        self.queue, self.digest = transfer_receipt(root, identity)
        self.metrics = {k: dict(equal=0, different=0, unavailable=0) for k in FIELDS}
        if self.queue is not None:
            self.metrics['transferQueue'] = dict(equal=0, different=0, unavailable=0)

    def observe(self, frame, actors, data, score):
        record = sample(actors.get(self.owner))
        require(isinstance(record, dict) and record.get('supported') is self.supported,
                f'X2 animation observer changed at frame {frame}')
        if not self.supported:
            require(record == {'supported': False, 'reason': self.reason}, 'X2 animation support changed')
            return
        updates = record.get('updates')
        shots, requests = record.get('shots'), record.get('transfers')
        require(number(updates, frame) and number(record.get('scriptAddress'), 65535) and
                all(number(record.get(k)) for k in ('timer', 'flags', 'frameFlags', 'cachedFrame')) and
                isinstance(shots, list) and all(number(p) and p % 2 == 0 for p in shots) and
                isinstance(requests, list) and all(isinstance(t, dict) and
                all(number(t.get(k), limit) for k, limit in zip(TRANSFER, (255, 65535, 0xFFFFFF, 65535))) and
                t['byteCount'] > 0 for t in requests), f'X2 animation malformed at frame {frame}')
        tick = updates - (self.previous['updates'] if self.previous is not None else 0)
        require(tick in (0, 1) and (tick or (not frame and not shots and not requests) or record == self.previous),
                f'X2 animation changed without one update at frame {frame}')
        self.previous = record
        transfers = [[t[k] for k in TRANSFER] for t in requests] if tick else []
        self.shots += len(shots) if tick else 0
        self.transfers += len(transfers)
        self.transfer_bytes += sum(t[3] for t in transfers)
        observed = {}
        if data is not None:
            x = 0x9D8
            current = data[0x9CC]
            dispatch = int(frame != 0 and current != self.counter)
            self.counter = current
            observed['dispatch'] = (dispatch, tick)
            if data[x + 1] == 2:
                for key, offset in [('timer', 0x13), ('flags', 0x0F), ('frameFlags', 0x17), ('cachedFrame', 0xA4)]:
                    observed[key] = (data[x + offset], record[key])
                observed['scriptAddress'] = (int.from_bytes(data[x + 0x14:x + 0x16], 'little'), record['scriptAddress'])
                observed['image'] = (data[x + 0x17] & 127, record['frameFlags'] & 127)
            if self.queue is not None:
                require(bool(dispatch) == (frame in self.queue), f'X2 animation receipt cadence at frame {frame}')
        if self.queue is not None:
            observed['transferQueue'] = (self.queue.get(frame, []), transfers)
        score(self.metrics, frame, observed)

    def report(self):
        if not self.supported:
            return dict(status='unsupported', reason=self.reason)
        status = 'compared' if self.counter is not None else ('queue-only' if self.queue is not None else 'managed-only')
        return dict(status=status, updates=self.previous['updates'], shots=self.shots, transfers=self.transfers,
                    transferBytes=self.transfer_bytes, queueSha256=self.digest, metrics=self.metrics)
