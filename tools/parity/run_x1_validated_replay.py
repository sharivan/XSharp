"""Recheck the validated Iceless production-engine invariants without running an emulator."""
import argparse
import csv
import gzip
import json
import shutil
import subprocess
from pathlib import Path
from audit_movie_motion import audit, require

ROOT = Path(__file__).resolve().parents[2]


def verify_contract(rows, report):
    require(len(rows) == 419, 'Expected all418 input results and frame zero.')
    require(not report['nativeCadenceAssistance'] and report['heldUpdates'] == 0,
            'A validated autonomous replay cannot use source-assisted cadence.')
    for frame, row in enumerate(rows):
        for key in ('dy', 'dvx', 'dvy', 'y_residue', 'vx_residue', 'vy_residue'):
            require(int(row[key]) == 0, f'Iceless{frame}: validated {key} regressed.')
        require(row['original_rng'] == row['xsharp_rng'], f'Iceless{frame}: RNG regressed.')
        require(float(row['original_health']) == float(row['xsharp_health']), f'Iceless{frame}: HP regressed.')
        # The native stale-slot platform carry at319 is a separate open task.
        # Protect the proven X prefix without blessing the later discrepancy.
        if frame <= 318:
            require(int(row['dx']) == int(row['x_residue']) == 0,
                    f'Iceless{frame}: validated horizontal motion regressed.')


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--movie', type=Path, required=True)
    p.add_argument('--output', type=Path, required=True)
    args = p.parse_args()
    output = args.output.resolve()
    require(not output.exists(), 'Use an absent output directory.')
    output.mkdir(parents=True)
    reference = output/'reference'
    reference.mkdir()
    original = ROOT/'docs/parity/iceless/native'
    for name in ('frames.csv', 'metadata.json'):
        shutil.copyfile(original/name, reference/name)
    (reference/'scene.bin').write_bytes(gzip.decompress((original/'scene.bin.gz').read_bytes()))
    subprocess.run(['dotnet', 'build', str(ROOT/'tools/XSharp.X1MovieParity/XSharp.X1MovieParity.csproj'),
                    '--no-restore', '--verbosity', 'quiet'], cwd=ROOT, check=True)
    host = ROOT/'tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe'
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    comparison = output/'engine'
    with (output/'host.log').open('w', encoding='utf-8') as log:
        subprocess.run([str(host), str(args.movie.resolve()), str(reference),
                        str(ROOT/'XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel'), str(comparison)],
                       cwd=ROOT, startupinfo=startup, stdout=log, stderr=subprocess.STDOUT,
                       check=True, timeout=240)
    result = audit(reference, comparison)
    rows = list(csv.DictReader((comparison/'comparison.csv').open(encoding='utf-8-sig')))
    report = json.loads((comparison/'report.json').read_text(encoding='utf-8-sig'))
    verify_contract(rows, report)
    (output/'motion-audit.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print('Validated Iceless Y/VX/VY/HP/RNG across418 inputs and X through318; camera and later X remain outside this contract.')


if __name__ == '__main__':
    main()
