"""Protect the measured Penguin begin gameplay prefix, not its unresolved whole-scene parity."""
import argparse
import csv
import gzip
import json
import shutil
import subprocess
from pathlib import Path
from audit_movie_motion import audit, require

ROOT = Path(__file__).resolve().parents[2]


def verify_contract(rows, report, *, motion_last=380, rng_last=419):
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
        if frame <= 397:
            for field in ('dvx', 'dvy', 'vx_residue', 'vy_residue'):
                require(int(row[field]) == 0, f'Penguin{frame}: validated velocity regressed.')
        if frame <= 380:
            for axis in ('x', 'y'):
                require(float(row['original_camera_'+axis]) == float(row['xsharp_camera_'+axis]),
                        f'Penguin{frame}: validated camera prefix regressed.')
        if frame <= rng_last:
            require(row['original_rng'] == row['xsharp_rng'], f'Penguin{frame}: validated RNG prefix regressed.')
        if frame <= 412:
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
                    '--no-restore', '--verbosity', 'quiet'], cwd=ROOT, check=True)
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
    with (output/'host.log').open('w', encoding='utf-8') as log:
        subprocess.run(command+[str(comparison), '--start-frame=158', '--trace-actors'], cwd=ROOT, startupinfo=startup,
                       stdout=log, stderr=subprocess.STDOUT, check=True, timeout=240)
    result = audit(reference, comparison, allow_clip=True)
    with (comparison/'comparison.csv').open(encoding='utf-8-sig') as stream:
        rows = list(csv.DictReader(stream))
    report = json.loads((comparison/'report.json').read_text(encoding='utf-8-sig'))
    verify_contract(rows, report)
    verify_raybit_contacts((reference/'scene.bin').read_bytes(), comparison/'actors')
    (output/'motion-audit.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print('Validated Penguin begin motion159..380, velocity through397, camera through380, RNG through419, HP through412 and Ray Bit admission/HP/phase/facing200..220; startup and later discrepancies remain open.')


if __name__ == '__main__':
    main()
