"""Audit low WRAM before the first X1 Intro player dispatch, including frame zero."""
import json
from struct import unpack_from


_SIZE = 8192
_HUD = 0x1CE8


def expected_opening(memory):
    """Read the loading task and READY slot. Fields remain stale after release."""
    def word(address):
        return unpack_from('<H', memory, address)[0]

    ready = None
    if memory[_HUD]:
        ready = [memory[_HUD + 10], memory[_HUD + 1], memory[_HUD + 12], memory[_HUD + 14],
                 memory[_HUD + 19], word(_HUD + 20), memory[_HUD + 22], memory[_HUD + 23]]
    return dict(phase=memory[0xD3], step=memory[0xD4], slot=memory[0xBA9],
                cameraX=word(0x1E4D), cameraY=word(0x1E50), logic=memory[0xB9C],
                rng=word(0xBA6), brightness=memory[0xB3], ready=ready)


def _match(index, name, actual, expected):
    # JSON booleans compare equal to 0 and 1 in Python. Reject type drift too.
    if (type(actual) is not type(expected) or actual != expected
            or isinstance(expected, list) and any(type(x) is not int for x in actual)):
        raise ValueError(f'Intro opening {index} {name}: expected {expected!r}, got {actual!r}')


def check_ready_prefix(scene, trace, rows=None):
    """Consume only pre-dispatch JSONL records, keeping the gameplay scores independent.

    The loading task, camera fill and READY progress while the gameplay clock
    is stopped. The first nonzero player state byte +1 marks the start of the
    existing teleport comparison. The task phase alone changes too early.
    """
    if len(scene) % _SIZE:
        raise ValueError('Truncated Intro opening reference')
    memory = memoryview(scene)
    counts = dict(samples=0, ready=0, initialized=0, enabled=0, forcedBlank=0)
    for index in range(len(scene) // _SIZE):
        expected = expected_opening(memory[index * _SIZE:(index + 1) * _SIZE])
        if expected['slot']:
            if index == 0:
                raise ValueError('Intro reference starts after loading')
            return counts
        line = next(trace, None)
        if line is None:
            raise ValueError(f'Missing Intro opening sample {index}')
        sample = json.loads(line)
        if not isinstance(sample, dict) or not isinstance(sample.get('opening'), dict):
            raise ValueError(f'Missing Intro opening state at {index}')
        _match(index, 'clip', sample.get('clip'), 0)
        _match(index, 'frame', sample.get('frame'), index)
        if index == 0:
            tick = sample.get('gameplayTick')
            if type(tick) is not int:
                raise ValueError('Missing initial Intro gameplay clock')
        _match(index, 'gameplayTick', sample.get('gameplayTick'), tick)
        opening = sample['opening']
        for name, value in expected.items():
            if name not in opening:
                raise ValueError(f'Missing Intro opening {name} at {index}')
            _match(index, name, opening[name], value)
        if rows is not None:
            if index >= len(rows):
                raise ValueError(f'Missing Intro engine CSV row {index}')
            for name in ('clip', 'frame', 'cameraX', 'cameraY', 'rng'):
                value = sample[name] if name in ('clip', 'frame') else expected[name]
                _match(index, f'CSV {name}', rows[index].get(name), str(value))
        counts['samples'] += 1
        counts['forcedBlank'] += bool(expected['brightness'] & 0x80)
        if (ready := expected['ready']) is not None:
            counts['ready'] += 1
            counts['initialized'] += bool(ready[1])
            counts['enabled'] += bool(ready[3] & 0x80)
    raise ValueError('Intro reference never enters player dispatch')
