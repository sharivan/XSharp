"""Verify the pinned Wire Sponge opening capture without publishing raw scene memory."""
import argparse
import hashlib
import json
from pathlib import Path

from compare_movie_player import read_frames, scene
from verified_movies import ROOT, require


def project(rows, slot):
    require(slot in range(0x1818, 0x1D18, 32), 'Invalid small slot')
    digest = hashlib.sha256()
    timing = hashlib.sha256()
    result = dict(regions=[], holds=[], body_decisions=[])
    previous = None
    for frame, row in enumerate(rows):
        require(len(row) == 8192 and row[slot] and row[slot + 1] == 2 and row[slot + 10] == 0x19,
                f'Expected an active weather controller at sample {frame}')
        region, tick, weather = row[slot + 16], row[0x9CC], row[0x1F53]
        state = dict(weather=weather, action=row[slot + 2], phase=row[slot + 3],
                     region=region, timer=row[slot + 30], hold=row[slot + 31])
        digest.update(bytes(state.values()))
        timing.update(bytes((row[slot + 15], row[slot + 20], row[slot + 21])))
        if previous is None or previous[slot + 16] != region:
            result['regions'].append(dict(frame=frame, playerX=int.from_bytes(row[0x9DD:0x9DF], 'little'),
                                          region=region))
        if previous is None:
            result.update(logic_counter=tick, first_state=state)
        else:
            delta = (tick - previous[0x9CC]) & 255
            require(delta in (0, 1), f'Unexpected logic clock at sample {frame}')
            if delta:
                result.setdefault('first_logic_advance', frame)
            elif 'first_logic_advance' in result:
                result['holds'].append(frame)
            for body in range(0xD18, 0x10D8, 64):
                if not (previous[body] and row[body] and previous[body + 10] == row[body + 10] == 0x17
                        and previous[body + 1] == row[body + 1] == 2 and previous[body + 2] == 2
                        and row[body + 2] != 2):
                    continue
                # These frame-end observations do not resolve simultaneous changes in two pools.
                require(previous[0x1F53] == weather, f'Weather also changed at decision {frame}')
                result['body_decisions'].append(dict(
                    frame=frame, slot=body, weather=weather, action=row[body + 2],
                    x=int.from_bytes(row[body + 5:body + 7], 'little'),
                    y=int.from_bytes(row[body + 8:body + 10], 'little')))
        previous = row
    result['projection_sha256'] = digest.hexdigest().upper()
    result['row_projection_sha256'] = timing.hexdigest().upper()
    require('first_logic_advance' in result, 'Missing dispatched state')
    return result


def verify(movie, capture, root=ROOT):
    pin = scene.document(root / 'XSharp.Tests/Fixtures/X2/basic-weather-source.json')
    first, samples, _ = read_frames(capture / 'frames.csv', scene.inspect_movie(movie), [pin])
    meta = pin['scene_memory']
    require(first == meta['first_frame'] == 0 and len(samples) == meta['frame_count']
            and meta['bytes_per_frame'] == 8192, 'Inconsistent row dimensions')
    with (capture / 'scene-memory.bin').open('rb') as source:
        digest = hashlib.sha256()

        def rows():
            for _ in samples:
                row = source.read(8192)
                digest.update(row)
                yield row

        observed = project(rows(), pin['slot'])
        require(not source.read(1) and digest.hexdigest().upper() == meta['sha256'], 'Scene digest mismatch')
    for key, value in observed.items():
        require(value == pin[key], f'Weather observation mismatch for {key}')
    return dict(states=len(samples), regions=len(observed['regions']), holds=len(observed['holds']),
                decisions=len(observed['body_decisions']), projectionSha256=observed['projection_sha256'],
                rowProjectionSha256=observed['row_projection_sha256'], wholeSceneParity=False)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movie', type=Path, required=True)
    parser.add_argument('--capture', type=Path, required=True)
    args = parser.parse_args()
    try:
        print(json.dumps(verify(args.movie, args.capture), indent=2))
    except scene.ERRORS as error:
        parser.error(str(error))


if __name__ == '__main__':
    main()
