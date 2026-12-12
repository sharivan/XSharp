"""Check the initial capsule camera and scene handoff against a retained trace."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import require


def audit_capsule(reference, engine):
    report = json.loads((engine / 'report.json').read_bytes())
    require(report['muted'] and report['initialCameraBounds'] and report['firstComparedFrame'] == 0
            and not report['nativeCadenceAssistance'], 'Expected independent muted playback from frame zero')
    memory = (reference / 'scene.bin').read_bytes()
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))

    def snapshot(frame):
        return json.loads((engine / 'actors' / f'{frame}.json').read_bytes())

    def ram(frame, address):
        return memory[frame * 8192 + address]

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

    for frame in range(1, 936):
        row = rows[frame]
        require(int(row['frame']) == frame, f'Missing frame {frame}')
        for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[field]) == 0, f'Frame {frame}: {field} differs')
        for field in ('camera_x', 'camera_y', 'rng', 'health'):
            require(row['original_' + field] == row['xsharp_' + field], f'Frame {frame}: {field} differs')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    audit_capsule(args.reference, args.engine)
