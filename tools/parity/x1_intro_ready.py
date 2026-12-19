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


def audit_highway_light(entities, frame):
    """Check all 16 bytes, including scratch words on holds and table boundaries."""
    slots = [i for i in range(0x1D08, 0x1E08, 16) if frame[i] and frame[i+10] == 0x11]
    lights = [e for e in entities if e['type'] == 'HighwayLight'
              and (e['Alive'] or e['Spawning']) and not e['MarkedToRemove']]
    if not (slots or lights):
        return None
    if (len(slots) != 1 or len(lights) != 1 or lights[0].get('cameraEventSlot') != slots[0]
            or lights[0].get('highwayMarker') is not None or not lights[0].get('highwayLight')):
        return False, False
    light = lights[0]['highwayLight']
    state = bytearray(16)
    state[0], state[1], state[4] = 1, light['Phase'], light['Level']
    state[5:7] = light['Left'].to_bytes(2, 'little')
    state[7:9] = light['Gap'].to_bytes(2, 'little')
    state[9:12] = bytes((light['Wait'], 0x11, light['Parameter']))
    return True, state == frame[slots[0]:slots[0]+16]


def check_ready_prefix(scene, trace, rows=None):
    """Consume only pre-dispatch JSONL records, keeping the gameplay scores independent.

    The loading task, camera fill and READY progress while the gameplay clock
    is stopped. The first nonzero player state byte +1 marks the start of the
    existing teleport comparison. The task phase alone changes too early.
    """
    if len(scene) % _SIZE:
        raise ValueError('Truncated Intro opening reference')
    memory = memoryview(scene)
    counts = dict(samples=0, ready=0, initialized=0, enabled=0, forcedBlank=0, highwayMarker=0, highwayLight=0)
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
        # Before $82:F0D9 dispatches, the map entity is only a definition.
        # An allocated marker, a resident light and an idle definition are
        # mutually exclusive, even though all three draw exactly zero sprites.
        frame = memory[index * _SIZE:(index + 1) * _SIZE]
        actors = [e for e in sample.get('entities', []) if e['type'] == 'HighwayLight'
                  and (e['Alive'] or e['Spawning']) and not e['MarkedToRemove']]
        markers = [dict(address=i, x=unpack_from('<H', frame, i+5)[0], y=unpack_from('<H', frame, i+8)[0],
                        kind=frame[i+10], placement=unpack_from('<H', frame, i+12)[0])
                   for i in range(0x1928, 0x1D08, 32) if frame[i] and frame[i+10] == 0x19]
        active = [e for e in actors if e.get('cameraEventSlot') is not None]
        if len(actors) > 1 or [e['highwayMarker'] for e in actors if e.get('highwayMarker')] != markers:
            raise ValueError(f'Intro opening {index} highway marker diverged')
        if audit_highway_light(active, frame) not in (None, (True, True)):
            raise ValueError(f'Intro opening {index} highway light diverged')
        counts['highwayMarker'] += len(markers)
        counts['highwayLight'] += len(active)
        counts['samples'] += 1
        counts['forcedBlank'] += bool(expected['brightness'] & 0x80)
        if (ready := expected['ready']) is not None:
            counts['ready'] += 1
            counts['initialized'] += bool(ready[1])
            counts['enabled'] += bool(ready[3] & 0x80)
    raise ValueError('Intro reference never enters player dispatch')
