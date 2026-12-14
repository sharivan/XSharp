"""Protect the measured Penguin begin gameplay prefix, not its unresolved whole-scene parity."""
import argparse
import csv
import gzip
import json
import shutil
import subprocess
from pathlib import Path
from audit_movie_motion import audit, require
from audit_x1_lifetimes import audit_lifetimes

ROOT = Path(__file__).resolve().parents[2]


def verify_contract(rows, report, *, motion_last=380, rng_last=419, velocity_last=397, camera_last=380, hp_last=412):
    require(len(rows) == 834 and [int(r['frame']) for r in rows] == list(range(158, 992)),
            'Expected original frame158 and all833 subsequent input results.')
    require(report['firstComparedFrame'] == 158 and not report['completeMovie'] and
            not report['nativeCadenceAssistance'] and report['heldUpdates'] == 0,
            'Expected an explicit unassisted gameplay suffix, not complete-movie parity.')
    for row in rows:
        frame = int(row['frame'])
        if frame <= motion_last:
            for field in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'):
                require(int(row[field]) == 0, f'Penguin{frame}: validated {field} regressed.')
        if frame <= 270:
            # Native init/standing, walking preparation and walking have distinct
            # engine FSM phases; preserve the reviewed transition categories.
            state = 'STAND' if frame == 158 else 'PRE_WALK' if frame <= 163 else 'WALK'
            native = 0 if frame == 158 else 2 if frame <= 163 else 4
            require(row['xsharp_state'] == state and int(row['original_state']) == native,
                    f'Penguin{frame}: validated standing/walking transition regressed.')
        if frame <= velocity_last:
            for field in ('dvx', 'dvy', 'vx_residue', 'vy_residue'):
                require(int(row[field]) == 0, f'Penguin{frame}: validated velocity regressed.')
        if frame <= camera_last:
            for axis in ('x', 'y'):
                require(float(row['original_camera_'+axis]) == float(row['xsharp_camera_'+axis]),
                        f'Penguin{frame}: validated camera prefix regressed.')
        if frame <= rng_last:
            require(row['original_rng'] == row['xsharp_rng'], f'Penguin{frame}: validated RNG prefix regressed.')
        if frame <= hp_last:
            require(float(row['original_health']) == float(row['xsharp_health']),
                    f'Penguin{frame}: validated HP prefix regressed.')


def verify_raybit_contacts(scene, directory):
    """Compare the reviewed first Ray Bit window, not every native actor slot."""
    for frame in range(200,221):
        source=scene[frame*8192+0xE68:frame*8192+0xE68+64]
        allocated=source[0]!=0 and source[10]==0x51
        active=allocated and source[1]!=0
        data=json.loads((Path(directory)/f'{frame}.json').read_text(encoding='utf-8-sig'))
        candidates=[a for a in data['actors'] if a['type']=='RayBit' and a['x']==347 and a['y']==1173]
        require(len(candidates)==1,f'Ray Bit{frame}: expected one matching placement')
        actor=candidates[0]
        require(actor['Alive']==active and actor['Spawning']==(allocated and not active),f'Ray Bit{frame}: native admission/lifecycle regressed')
        if active:
            require(actor['health']==(source[0x27]&127),f'Ray Bit{frame}: normalized HP regressed')
            require(actor['nativePhase']==source[1],f'Ray Bit{frame}: native controller phase regressed')
            require(actor['direction']==('RIGHT' if source[0x11]&64 else 'LEFT'),f'Ray Bit{frame}: native facing regressed')
            for axis,offset in [('x',4),('y',7)]:
                require(actor[axis]==int.from_bytes(source[offset:offset+3],'little')/256,f'Ray Bit{frame}: {axis} regressed')


def verify_axemax_clocks(scene, directory, *, regeneration_last=336, health_last=338):
    """Defaults retain the bounds of the historical partial capture."""
    for frame in range(292,365):
        source=scene[frame*8192+0xE68:frame*8192+0xE68+64]
        require(source[0]!=0 and source[10]==0x0B,f'Axe Max{frame}: native slot is not the reviewed actor')
        data=json.loads((Path(directory)/f'{frame}.json').read_text(encoding='utf-8-sig'))['actors']
        root=next(a for a in data if a['type']=='AxeMax' and a['x']==469 and a['y']==1160)
        require(root['Alive']==(source[1]!=0) and root['Spawning']==(source[1]==0),f'Axe Max{frame}: native admission regressed')
        if frame>=293:
            body=next(a for a in data if a['type']=='AxeMaxLumberjack' and a['parent']==root['Index'])
            pile=next(a for a in data if a['type']=='AxeMaxTrunkBase' and a['parent']==root['Index'])
            if frame<=regeneration_last:
                require(pile['nativeRegenerationTimer']==source[11],f'Axe Max{frame}: regeneration clock regressed')
        if 293<=frame<=364:
            require(body['Alive'],f'Axe Max{frame}: body retired before its reviewed clock window')
            for name,offset in [('nativePhase',1),('nativeSubphase',2),('nativeActionTimer',0x3B)]:
                require(body[name]==source[offset],f'Axe Max{frame}: {name} regressed')
            for axis,offset in [('x',4),('y',7)]:
                require(body[axis]==int.from_bytes(source[offset:offset+3],'little')/256,f'Axe Max{frame}: body {axis} regressed')
            if frame<=health_last:
                require(body['health']==(source[0x27]&127),f'Axe Max{frame}: validated HP regressed')


def verify_normal_buster_flight(scene, directory):
    """Two native normal shots before their first impact; contact presentation is separate."""
    compared = 0
    for frame in range(200, 211):
        native = []
        for slot in range(0x1228, 0x1428, 64):
            source = scene[frame * 8192 + slot:frame * 8192 + slot + 64]
            if source[0] and source[1] == 2 and source[10] == 0:
                native.append(source)
        actors = json.loads((Path(directory) / f'{frame}.json').read_text(encoding='utf-8-sig'))['actors']
        host = sorted((a for a in actors if a['type'] == 'BusterLemon' and a['Alive'] and not a['MarkedToRemove']), key=lambda a: a['Index'])
        require(len(native) == len(host) == 2, f'Normal buster{frame}: native flight admission regressed')
        for source, shot in zip(native, host):
            for axis, offset in [('x', 4), ('y', 7)]:
                require(shot[axis] == int.from_bytes(source[offset:offset + 3], 'little') / 256,
                        f'Normal buster{frame}: {axis} regressed')
            for axis, offset, sign in [('vx', 26, 1), ('vy', 28, -1)]:
                require(shot[axis] == sign * int.from_bytes(source[offset:offset + 2], 'little', signed=True) / 256,
                        f'Normal buster{frame}: {axis} regressed')
            compared += 1
    require(compared == 22, 'Expected22 native pre-impact projectile states')


def verify_first_encounters(scene, directory):
    """Shield specific projectile and placement lifetimes, including the first absent frame."""
    for frame in range(158, 992):
        actors = json.loads((Path(directory) / f'{frame}.json').read_text(encoding='utf-8-sig'))['actors']
        live = [a for a in actors if (a['Alive'] or a['Spawning']) and not a['MarkedToRemove']]
        base = frame * 8192
        for kind, name, start, end in [(0x19, 'BombBeen', 0xE68, 0x1228),
                                        (0x51, 'RayBit', 0xE68, 0x1228),
                                        (0x0B, 'BombBeenBomb', 0x1428, 0x1628)]:
            # Include both retained subpixels and pending (not yet active) slots.
            expected = sorted((int.from_bytes(scene[i+4:i+7], 'little') / 256,
                               int.from_bytes(scene[i+7:i+10], 'little') / 256,
                               bool(scene[i+1])) for i in range(base + start, base + end, 64)
                              if scene[i] and scene[i+10] == kind)
            actual = sorted((a['x'], a['y'], a['Alive']) for a in live if a['type'] == name)
            require(actual == expected, f'{name} at {frame}: expected {expected}, got {actual}')
        drops = {(1, 0): 'BigAmmoRecover', (1, 1): 'SmallAmmoRecover',
                 (2, 0): 'BigHealthRecover', (2, 1): 'SmallHealthRecover'}
        expected = sorted((drops[scene[i+10], scene[i+11]],
                           int.from_bytes(scene[i+4:i+7], 'little') / 256,
                           int.from_bytes(scene[i+7:i+10], 'little') / 256)
                          for i in range(base + 0x1628, base + 0x1928, 48) if scene[i])
        actual = sorted((a['type'], a['x'], a['y']) for a in live if a['type'] in drops.values())
        require(expected == actual, f'Pickup motion at {frame}: expected {expected}, got {actual}')
        if 186 <= frame <= 365:
            for kind, name in [(0, 'BusterLemon'), (3, 'X1FullCharge')]:
                slots = [slot for slot in range(base + 0x1228, base + 0x1428, 64)
                         if scene[slot] and scene[slot + 10] == kind]
                shots = [a for a in live if a['type'] == name]
                require(len(slots) == len(shots), f'{name} count at {frame}: expected {len(slots)}, got {len(shots)}')
                if kind != 3 or not slots:
                    continue
                source = scene[slots[0]:slots[0]+64]
                shot = shots[0]
                for axis, offset in [('x', 4), ('y', 7)]:
                    require(shot[axis] == int.from_bytes(source[offset:offset+3], 'little') / 256,
                            f'Full charge {axis} at {frame}')
                if 333 <= frame <= 342:
                    require(shot['vx'] == int.from_bytes(source[26:28], 'little', signed=True) / 256 and
                            shot['vy'] == 0, f'Full charge velocity at {frame}')


def verify_gameplay(rows, report, lifetimes):
    verify_contract(rows, report, motion_last=991, velocity_last=991, camera_last=991, rng_last=991, hp_last=991)
    for field in ('exactMotion', 'exactPosition', 'exactVelocity', 'exactCamera', 'exactRng'):
        require(report[field] == 833, f'Unexpected {field} in gameplay report')
    require(report['muted'] and report['configuration']['playerProfile'] == 'x1-strict',
            'Expected muted strict X1 gameplay')
    for event, count in [('spawn', 81), ('active', 81), ('despawn', 79)]:
        result = lifetimes['events'][event]
        for side in ('onlyOriginal', 'onlyXSharp'):
            if result[side]:
                raise ValueError(f'{event} {side} regression: {result[side][0]}')
        require(result['original'] == result['xsharp'] == result['sameFrame'] == count,
                f'{event} count regression: expected {count} comparable events')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movie', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    output = args.output.resolve()
    require(not output.exists(), 'Use an absent output directory.')
    reference = output/'reference'
    reference.mkdir(parents=True)
    source = ROOT/'docs/parity/penguin-stage-begin/native'
    for name in ('metadata.json', 'frames.csv'):
        shutil.copyfile(source/name, reference/name)
    (reference/'scene.bin').write_bytes(gzip.decompress((source/'scene.bin.gz').read_bytes()))
    subprocess.run(['dotnet', 'build', str(ROOT/'tools/XSharp.X1MovieParity/XSharp.X1MovieParity.csproj'),
                    '--verbosity', 'quiet'], cwd=ROOT, check=True)
    host = ROOT/'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    with (output/'mute-factory.log').open('w', encoding='utf-8') as log:
        subprocess.run([str(host), '--verify-muted-channel-factory'], cwd=ROOT, startupinfo=startup,
                       stdout=log, stderr=subprocess.STDOUT, check=True, timeout=30)
    comparison = output/'engine'
    command = [str(host), str(args.movie.resolve()), str(reference),
               str(ROOT/'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel')]
    with (output/'startup-rejection.log').open('w', encoding='utf-8') as log:
        rejected = subprocess.run(command+[str(output/'unsupported-startup')], cwd=ROOT,
                                  startupinfo=startup, stdout=log, stderr=subprocess.STDOUT, timeout=240)
    require(rejected.returncode == 1 and 'not initialized' in (output/'startup-rejection.log').read_text(),
            'The gameplay adapter must explicitly reject this unsupported pre-spawn state.')
    with (output/'ready.log').open('w', encoding='utf-8') as log:
        subprocess.run(command+[str(output/'ready'), '--verify-ready'], cwd=ROOT, startupinfo=startup,
                       stdout=log, stderr=subprocess.STDOUT, check=True, timeout=240)
    with (output/'host.log').open('w', encoding='utf-8') as log:
        subprocess.run(command+[str(comparison), '--start-frame=158', '--trace-actors'], cwd=ROOT, startupinfo=startup,
                       stdout=log, stderr=subprocess.STDOUT, check=True, timeout=240)
    result = audit(reference, comparison, allow_clip=True)
    with (comparison/'comparison.csv').open(encoding='utf-8-sig') as stream:
        rows = list(csv.DictReader(stream))
    report = json.loads((comparison/'report.json').read_text(encoding='utf-8-sig'))
    lifetimes = audit_lifetimes((reference/'scene.bin').read_bytes(), comparison/'actors', rows)
    (output/'actor-lifetimes.json').write_text(json.dumps(lifetimes, indent=2)+'\n', encoding='utf-8')
    verify_gameplay(rows, report, lifetimes)
    verify_raybit_contacts((reference/'scene.bin').read_bytes(), comparison/'actors')
    verify_axemax_clocks((reference/'scene.bin').read_bytes(), comparison/'actors', regeneration_last=364, health_last=364)
    verify_normal_buster_flight((reference/'scene.bin').read_bytes(), comparison/'actors')
    verify_first_encounters((reference/'scene.bin').read_bytes(), comparison/'actors')
    (output/'motion-audit.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print('Validated Penguin begin motion, velocity, camera, RNG and HP on all 833 inputs after frame 158. '
          'Checked 81 allocations, 81 activations and 79 retirements. Separate READY replay matched all 991 inputs from frame zero.')


if __name__ == '__main__':
    main()
