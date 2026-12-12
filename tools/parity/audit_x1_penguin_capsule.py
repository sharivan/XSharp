"""Check the initial capsule camera and scene handoff against a retained trace."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import require
from audit_x1_lifetimes import audit_lifetimes


def audit_capsule(reference, engine):
    report = json.loads((engine / 'report.json').read_bytes())
    require(report['muted'] and report['initialCameraBounds'] and report['firstComparedFrame'] == 0
            and not report['nativeCadenceAssistance'], 'Expected independent muted playback from frame zero')
    memory = (reference / 'scene.bin').read_bytes()
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    require(len(rows) == 1610, 'Expected initial state and all 1609 input results')

    def snapshot(frame):
        return json.loads((engine / 'actors' / f'{frame}.json').read_bytes())

    def ram(frame, address):
        return memory[frame * 8192 + address]

    # The savestate begins with Shot held and a fully charged base buster.
    require(ram(0, 0xBDF) & 0x40 and ram(0, 0xC00) == 4 and ram(0, 0xC03) == 2,
            'Expected a held full charge at the movie boundary')
    def shots(frame):
        return sorted(a['type'] for a in snapshot(frame)['actors']
                      if a['type'] in ('BusterLemon', 'BusterSemiCharged', 'X1FullCharge')
                      and (a['Alive'] or a['Spawning']))
    require(not shots(1), 'Frame 1: inherited Shot was treated as a new press')
    require(shots(85) == ['X1FullCharge'], 'Frame 85: expected a full buster release')

    lifetimes = audit_lifetimes(memory, engine / 'actors', rows)
    def projectiles(side):
        return sorted((a['kind'], a['spawn'], a['active'], a['despawn'])
                      for a in lifetimes[side] if a['kind'] in ('BusterLemon', 'BusterSemiCharged', 'X1FullCharge'))
    expected = projectiles('original')
    require(len(expected) == 5 and sum(end == 947 for _, _, _, end in expected) == 3,
            'Expected five shots and three removals on capsule entry')
    require(projectiles('xsharp') == expected, f"Shot lifetime mismatch: {projectiles('xsharp')} vs {expected}")

    require(report.get('restoredIdleCapsules') == 1, 'Expected one active capsule from the initial viewport')
    for event, counts in lifetimes['events'].items():
        require(counts['original'] == counts['sameFrame'] == counts['xsharp'],
                f'Mapped {event} differs: {counts}')

    # The captured body occupies the same enemy slot throughout this movie.
    source = Path(__file__).resolve().parents[2] / 'docs/parity/x1-capsule-world-source.json'
    animations = json.loads(source.read_bytes())['animations']
    for frame in range(len(rows)):
        scenes = snapshot(frame)['capsuleScenes']
        require(len(scenes) == 1, f'Frame {frame}: expected one active capsule')
        body = scenes[0]['body']
        animation, entry = body['Animation'], body['Entry']
        require(animation >= 0 and entry >= 0, f'Frame {frame}: capsule animation missing')
        record = animations[animation]['entries'][entry]
        cursor = ram(frame, 0xE7C) | ram(frame, 0xE7D) << 8
        require(cursor == int(record['address'], 16) & 0xFFFF and ram(frame, 0xE7F) == record['image'] == scenes[0]['image']
                and ram(frame, 0xE7B) == body['AnimationRemaining'],
                f'Frame {frame}: capsule animation entry or timer differs')

    # Body at $0E68, hologram at $0EA8. Confirm the trace itself before checking the replay.
    require([ram(f, 0xE6B) for f in (158, 159, 160, 161)] == [0, 0, 2, 4],
            'Unexpected reference camera wait')
    require([ram(f, 0xEA8) for f in (166, 167, 168)] == [0, 1, 1]
            and [ram(f, 0xEAB) for f in (167, 168)] == [0, 1],
            'Unexpected reference hologram initialization')
    for frame, phase in ((158, 3), (159, 3), (160, 4), (161, 5)):
        require(snapshot(frame)['capsuleScenes'][0]['body']['Phase'] == phase,
                f'Frame {frame}: camera wait or opening began on the wrong update')
    queued = snapshot(167)['holograms']
    require(len(queued) == 1 and queued[0]['Spawning'] and queued[0]['state'] is None,
            'Frame 167: expected a queued child with no controller update')
    active = snapshot(168)['holograms']
    require(len(active) == 1 and active[0]['Alive'] and active[0]['state']['Phase'] == 1,
            'Frame 168: expected the first hologram controller update')

    for frame in range(1, len(rows)):
        row = rows[frame]
        require(int(row['frame']) == frame, f'Missing frame {frame}')
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Frame {frame}: {field} differs')
        for field in ('rng', 'health'):
            require(row['original_' + field] == row['xsharp_' + field], f'Frame {frame}: {field} differs')
        for field in ('camera_x', 'camera_y'):
            require(row['original_' + field] == row['xsharp_' + field], f'Frame {frame}: {field} differs')
    require(rows[936]['xsharp_state'] == 'FALL', 'Frame 936: the player landed before the controller contact')
    require([ram(f, 0xE6B) for f in (946, 947)] == [0, 2]
            and [ram(f, 0xBAC) for f in (946, 947)] == [136, 0],
            'Unexpected reference capture timing or horizontal fraction')
    require(rows[946]['xsharp_state'] == 'WALK', 'Frame 946: capture began before the next capsule update')
    require(snapshot(946)['capsuleScenes'][0]['player'] == 4
            and snapshot(947)['capsuleScenes'][0]['player'] == 1,
            'Frame 946–947: expected released scene followed by acquisition wait')
    require(rows[1489]['xsharp_state'] == 'PRE_WALK',
            'Frame 1489: grounded walkout was interrupted by landing')

    def lower_edge(frame, address):
        return ram(frame, address) | (ram(frame, address + 1) << 8)

    require([lower_edge(f, 0x1E6E) for f in range(1562, 1579)] == [1280] + [512] * 16,
            'Unexpected lower camera request')
    require([lower_edge(f, 0x1E5C) for f in range(1562, 1579)] ==
            [1280, 1280, *range(538, 511, -2), 512], 'Unexpected effective lower camera limit')

    # This recording leaves the slope before the ground-dash counter expires.
    # These checks describe the reference tail independently of replay alignment.
    last_descent = rows[1567]
    for frame in range(1568, 1578):
        row = rows[frame]
        require(row['original_y'] == last_descent['original_y']
                and int(row['original_x']) - int(rows[frame - 1]['original_x']) == 885
                and int(row['original_state']) == 0x14
                and ram(frame, 0x0BFA) == 1577 - frame,
                f'Frame {frame}: unexpected native dash timing on level ground')
    require(int(rows[1578]['original_state']) == 0x20
            and rows[1578]['original_x'] == rows[1577]['original_x'],
            'Frame 1578: expected original dash exit with no displacement')

    for frame in range(1567, 1588):
        row = rows[frame]
        expected_state = 'DASH' if frame < 1578 else 'POST_DASH' if frame < 1586 else 'STAND'
        require(row['xsharp_state'] == expected_state, f'Frame {frame}: slope exit changed the dash state')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    audit_capsule(args.reference, args.engine)
