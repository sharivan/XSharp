"""Replay the Kuwanger wall recording with the production player and audit its reviewed states."""
import argparse
import csv
import gzip
import json
import os
from pathlib import Path
import shutil
import subprocess
import zipfile

from audit_movie_motion import audit, require, sha256, verify_x1_resources

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'docs/parity/x1-collision-regression'
LEVEL = ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel'
FRAMES = 1149
STRIDE = 8192
LIFT_SLOT = 0xE68
STATES = {0: ('STAND',), 2: ('PRE_WALK',), 4: ('WALK',), 6: ('JUMP', 'GOING_UP'),
          8: ('FALL',), 20: ('PRE_DASH', 'DASH'), 32: ('POST_DASH',)}


def movie_inputs(movie):
    """Decode this recording's SNES port layout. Frame zero precedes the first input."""
    with zipfile.ZipFile(movie) as archive:
        lines = archive.read('Input Log.txt').decode('utf-8-sig').splitlines()
    buttons = ('Up', 'Down', 'Left', 'Right', 'Select', 'Start', 'Y', 'B', 'X', 'A', 'L', 'R')
    masks = (2, 8, 1, 4, 2048, 1024, 16, 32, 128, 64, 256, 512)
    key = 'LogKey:#Reset|Power|#' + ''.join('P1 ' + name + '|' for name in buttons)
    require(lines[:2] == ['[Input]', key] and lines[-1] == '[/Input]', 'Unexpected wall movie input layout.')
    inputs = [0]
    for frame, line in enumerate(lines[2:-1], 1):
        require(line.startswith('|..|') and line.endswith('|') and len(line) == 5 + len(masks),
                f'Invalid wall movie input at frame {frame}.')
        inputs.append(sum(mask for mask, value in zip(masks, line[4:-1]) if value not in '. '))
    return inputs


def prepare_reference(movie, reference):
    metadata = json.loads((SOURCE / 'native-metadata.json').read_text(encoding='utf-8-sig'))
    fixture = json.loads((SOURCE / 'fixture.json').read_text(encoding='utf-8-sig'))
    require(sha256(movie) == metadata['movie_sha256'] == fixture['movieSha256'], 'Wrong wall movie SHA-256.')
    inputs = movie_inputs(movie)
    require(metadata['frames'] == FRAMES and len(inputs) == len(fixture['frames']) == FRAMES + 1,
            'Expected 1149 wall movie inputs and the initial state.')
    for frame, row in enumerate(fixture['frames']):
        require(row['frame'] == frame and row['input'] == inputs[frame], f'Wall fixture input mismatch at frame {frame}.')
    reference.mkdir(parents=True)
    for name in ('frames.csv', 'metadata.json'):
        shutil.copyfile(SOURCE / ('native-' + name), reference / name)
    scene = reference / 'scene.bin'
    scene.write_bytes(gzip.decompress((SOURCE / 'native-scene.bin.gz').read_bytes()))
    require(metadata['scene_bytes_per_frame'] == STRIDE and scene.stat().st_size == (FRAMES + 1) * STRIDE
            and sha256(scene) == metadata['scene_sha256'] and sha256(reference / 'frames.csv') == metadata['trace_sha256'],
            'Wall reference size or hash mismatch.')
    return inputs


def verify_contract(rows, report, native, inputs):
    require(len(rows) == len(native) == len(inputs) == FRAMES + 1, 'Expected exactly 1150 wall states.')
    require(report['playFromState'] and report['muted'] and report['diagnostics']['traceActors']
            and not report['automaticWholeSceneParity'], 'Expected muted partial playback from the saved movie state.')
    config = report['configuration']
    require(config['originalObjectSlots'] and all(config[k] == 'x1-strict' for k in
            ('playerProfile', 'physicsProfile', 'busterProfile')), 'Expected strict X1 profiles and original object slots.')
    timing = report['timingAssistance']
    require(not report['nativeCadenceAssistance'] and not timing['enabled']
            and report['heldUpdates'] == timing['heldUpdates'] == 0, 'Unexpected wall replay cadence assistance.')
    require(report['completeMovie'] and report['firstComparedFrame'] == 0 and report['lastComparedFrame'] == FRAMES
            and report['exactFrames'] == FRAMES + 1, 'Wall replay does not cover the entire recording.')
    for key in ('comparedInputFrames', 'exactMotion', 'exactPosition', 'exactVelocity',
                'exactCamera', 'exactRenderCamera', 'exactRng'):
        require(report[key] == FRAMES, f'Wall report {key} differs from {FRAMES}.')

    for frame, (row, source) in enumerate(zip(rows, native)):
        prefix = f'Wall frame {frame}: '
        require(int(row['frame']) == int(source['frame']) == frame, prefix + 'nonconsecutive sample.')
        require(int(row['input']) == inputs[frame] and (frame or inputs[frame] == 0), prefix + 'input mismatch.')
        require(row['alive'] == 'True', prefix + 'player is not alive.')
        for axis in ('x', 'y', 'vx', 'vy'):
            require(int(row['d' + axis]) == int(row[axis + '_residue']) == 0
                    and int(row['xsharp_' + axis]) == int(row['original_' + axis]) == int(source[axis]),
                    prefix + axis + ' motion mismatch.')
        for axis in ('camera_x', 'camera_y'):
            require(float(row['xsharp_' + axis]) == int(row['original_' + axis]) ==
                    int(row['render_' + axis]) == int(source[axis]), prefix + axis + ' mismatch.')
        require(int(row['original_rng']) == int(row['xsharp_rng']) == int(source['rng']), prefix + 'RNG mismatch.')
        require(int(row['original_health']) == float(row['xsharp_health']) == (int(source['health']) & 0x7F),
                prefix + 'HP mismatch.')
        state = int(source['state'])
        require(int(row['original_state']) == state and int(row['original_substate']) == int(source['substate'])
                and row['xsharp_state'] in STATES.get(state, ()), prefix + 'locomotion state mismatch.')


def verify_actors(frame, sample, scene):
    prefix = f'Wall frame {frame}: '
    require(sample['frame'] == frame, prefix + 'wrong actor frame.')
    live = [a for a in sample['actors'] if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
    require(not any(a['type'] == 'MegaTortoise' for a in live), prefix + 'unexpected active or pending MegaTortoise.')

    def active(kind):
        actors = [a for a in live if a['type'] == kind]
        require(len(actors) == 1 and actors[0]['Alive'] and not actors[0]['Spawning'],
                prefix + f'expected one active {kind}.')
        return actors[0]

    base = frame * STRIDE
    facing = 'RIGHT' if scene[base + 0xBA8 + 0x11] & 64 else 'LEFT'
    require(active('Player')['direction'] == facing, prefix + 'Player facing mismatch.')
    lift = active('BoomerKuwangerElevator')
    slot = scene[base + LIFT_SLOT:base + LIFT_SLOT + 64]
    require(slot[0] and slot[1] == 2 and slot[10] == 0x3D, prefix + 'native Elevator allocation changed.')
    require(lift.get('nativeSlot') == LIFT_SLOT and lift.get('nativePhase') == slot[2] == 0,
            prefix + 'Elevator slot or idle phase mismatch.')
    for axis, start, length, expected in (('x', 4, 3, 1408), ('y', 7, 3, 4480.5), ('vx', 26, 2, 0), ('vy', 28, 2, 0)):
        native = int.from_bytes(slot[start:start + length], 'little') / 256
        require(lift[axis] == native == expected, prefix + f'Elevator {axis} mismatch.')
    verify_x1_resources(prefix, sample, scene, base)


def verify_idle_pose(frame, sample, scene):
    """Check live idle cells and the outgoing image on pre-walk, quick resume and jump requests."""
    offset = frame * STRIDE + 0xBA8
    slot = scene[offset:offset + 24]
    idle = slot[2:4] == bytes((0, 2))
    if not idle and not (frame and slot[3] == 0 and slot[2] in (2, 4, 6)
                         and scene[offset - STRIDE + 2:offset - STRIDE + 4] == bytes((0, 2))):
        return None
    player = sample['playerState']
    key = 'stand' if idle else 'request'
    pose = player[key]
    prefix = f'Wall frame {frame}: idle {key} '
    index = {0: 0, 1: 80, 2: 84}.get(slot[0x17])
    require(player['dash'] is None and (not idle or player['request'] is None)
            and pose is not None and pose['Sequence'] == 'Stand' and index is not None
            and pose['Image'] == slot[0x17] and pose['Index'] == index, prefix + 'image or atlas cell mismatch.')
    if idle:
        require(pose['Ticks'] == slot[0x13] and pose['Cursor'] == int.from_bytes(slot[0x14:0x16], 'little'),
                prefix + 'timer or cursor mismatch.')
    return key


# The atlas repeats each walking cell for a different length than $AF:A39E.
# The trace records the index selected by the controller, including index zero.
WALK_CELLS = {tick: image for image, tick in enumerate((0, 1, 3, 6, 9, 12, 14, 16, 19, 22), 3)}


def verify_player_pose(frame, sample, scene):
    """Resolve the first applicable player presentation in the same order as the renderer."""
    idle = verify_idle_pose(frame, sample, scene)
    if idle:
        return idle

    player = sample['playerState']
    offset = frame * STRIDE + 0xBA8
    slot = scene[offset:offset + 24]
    image, ticks = slot[0x17], slot[0x13]
    prefix = f'Wall frame {frame}: player pose '
    if (dash := player.get('dash')) is not None:
        require(dash['image'] == image and 0x36 <= image <= 0x38, prefix + 'dash image mismatch.')
        return 'dash'
    if (request := player.get('request')) is not None:
        cell = (0x51 if request['Sequence'] == 'PreWalking' and request['Index'] == 0
                else WALK_CELLS.get(request['Index']) if request['Sequence'] == 'Walking' else None)
        require(slot[3] == 0 and request['Image'] == image == cell, prefix + 'outgoing walk image mismatch.')
        return 'request'
    require(all(player.get(key) is None for key in ('slide', 'landing', 'stand')), prefix + 'unexpected override.')
    if (air := player.get('air')) is not None:
        require(slot[2] in (6, 8) and air['Image'] == image and air['Ticks'] == ticks,
                prefix + 'air image or timer mismatch.')
        return 'air'
    if (walk := player.get('walk')) is not None:
        require(slot[2:4] == bytes((4, 2)) and WALK_CELLS.get(walk) == image and player['walkTimer'] == ticks,
                prefix + 'walk image or timer mismatch.')
        return 'walk'
    require(slot[2:4] == bytes((2, 2)) and player.get('sequence') == 'PreWalking'
            and player.get('tick') in range(5) and image == 0x51, prefix + 'missing or wrong pre-walk image.')
    return 'prewalk'


def verify_replay(reference, comparison, inputs):
    result = audit(reference, comparison)
    report = json.loads((comparison / 'report.json').read_text(encoding='utf-8-sig'))
    require(report['referenceSceneSha256'] == sha256(reference / 'scene.bin') and report['levelSha256'] == sha256(LEVEL),
            'Wall playback used a different scene or level.')
    with (reference / 'frames.csv').open(encoding='utf-8-sig', newline='') as stream:
        native = list(csv.DictReader(stream))
    with (comparison / 'comparison.csv').open(encoding='utf-8-sig', newline='') as stream:
        rows = list(csv.DictReader(stream))
    verify_contract(rows, report, native, inputs)
    scene = (reference / 'scene.bin').read_bytes()
    pose_samples = {}
    for frame in range(FRAMES + 1):
        path = comparison / 'actors' / f'{frame}.json'
        sample = json.loads(path.read_text(encoding='utf-8-sig'))
        verify_actors(frame, sample, scene)
        pose = verify_player_pose(frame, sample, scene)
        pose_samples[pose] = pose_samples.get(pose, 0) + 1
    require(pose_samples == dict(stand=563, request=27, prewalk=32, walk=381, air=104, dash=43),
            f'Incomplete wall player pose coverage {pose_samples}.')
    result.update(wholeSceneParity=False, playFromState=True, checkedActorSamples=FRAMES + 1,
                  checkedResourceSamples=FRAMES + 1, checkedPlayerPoses=pose_samples)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movie', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    output, movie = args.output.resolve(), args.movie.resolve()
    require(not output.exists(), 'Use an absent output directory.')
    reference, comparison = output / 'reference', output / 'engine'
    inputs = prepare_reference(movie, reference)
    project = ROOT / 'tools/XSharp.X1MovieParity'
    subprocess.run(['dotnet', 'build', str(project / 'XSharp.X1MovieParity.csproj'), '--no-restore', '--verbosity', 'quiet'],
                   cwd=ROOT, check=True)
    host = project / 'bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    with (output / 'host.log').open('w', encoding='utf-8') as log:
        subprocess.run([str(host), str(movie), str(reference), str(LEVEL), str(comparison),
                        '--play-bizhawk-start', '--trace-actors'], cwd=ROOT, startupinfo=startup,
                       env=dict(os.environ, XSHARP_MUTE_AUDIO='1'), stdout=log, stderr=subprocess.STDOUT,
                       check=True, timeout=240)
    result = verify_replay(reference, comparison, inputs)
    (output / 'motion-audit.json').write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
    print('Verified 1150 Kuwanger wall states including initial alignment, all 1149 inputs, player motion, '
          'facing, locomotion, HP, RNG, cameras and the idle elevator. Whole-scene parity remains open.')


if __name__ == '__main__':
    main()
