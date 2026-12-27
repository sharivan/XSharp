"""Opt-in serial Windows LevelSmoke traces. No emulator, external clock or reference data in playback."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess

import compare_movie_scene as comparison
from movie_identity import inspect_movie
from verified_movies import ROOT, require

BIN = 'bin/Release/net9.0-windows7.0'
SANDBOX = ROOT / 'XSharp.LevelSandbox'
ASSETS = [f'XSharp.Assets.{game}.dll' for game in ('X1', 'X2', 'X3')]


def digest(path):
    h = hashlib.sha256()
    with path.open('rb') as source:
        for chunk in iter(lambda: source.read(1024 * 1024), b''):
            h.update(chunk)
    return h.hexdigest()


def playback_build(host, content, levels):
    """Identify files used by the host while the serial replay batch runs."""
    modules = {p.name: digest(p) for p in sorted(host.parent.glob('XSharp*.dll')) if p.is_file()}
    return dict(hostSha256=modules.get(host.name) or digest(host), modules=modules,
                assets={name: digest(content / name) for name in ASSETS},
                levels={p.relative_to(levels).with_suffix('').as_posix(): digest(p)
                        for p in sorted(levels.rglob('*.xlevel')) if p.is_file()})


def save(path, data):
    with path.open('x', encoding='utf-8', newline='\n') as out:
        json.dump(data, out, indent=2, allow_nan=False)
        out.write('\n')


def launch(movie, identity, output, executable, levels, content, timeout, *,
           trace_x2_animation=False, trace_x1_transfers=False, original_ground_jumps=False):
    game = identity['game']
    profile = 'x1-strict' if game == 'x1' else game
    transfers = game == 'x1' and trace_x1_transfers
    # Strict X1 already uses the native jump policy. X2 and X3 both
    # otherwise allow held Dash to boost a jump after a rejected dash.
    ground = game in ('x2', 'x3') and original_ground_jumps
    trace = output / (movie.stem + '.jsonl.gz')
    failed = output / (movie.stem + '.failure.json')
    if trace.exists() or failed.exists():
        raise FileExistsError(f'Existing replay result for {movie.name}')
    # Match Test-Regressions.ps1's startup profiles in the child process only.
    env = {k: v for k, v in os.environ.items() if not k.upper().startswith('XSHARP_')}
    env.update(XSHARP_PLAYER=profile, XSHARP_PHYSICS=profile, XSHARP_BUSTER=profile,
               XSHARP_MUTE_AUDIO='1', DOTNET_NOLOGO='1', DOTNET_CLI_TELEMETRY_OPTOUT='1',
               DOTNET_DISABLE_GUI_ERRORS='1')
    command = [*executable, f'--trace-levels={levels}', '--trace-checkpoint', f'--content-root={content}',
               *(f'--asset-package={content / name}' for name in ASSETS), '--original-object-slots',
               *(['--native-camera-bounds'] if game == 'x2' else []),
               *(['--trace-x1-transfers'] if transfers else []),
               *(['--original-ground-jumps'] if ground else []),
               *(['--trace-x2-animation'] if game == 'x2' and trace_x2_animation else []),
               f'--trace-movie={movie}', f'--trace-output={trace}']
    # D3D9 needs access to the session display. The trace host creates only
    # a hidden, nonactivating HWND and routes errors to stderr.
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = subprocess.SW_HIDE
    stdout = stderr = b''
    reason = None
    try:
        result = subprocess.run(command, cwd=str(output), env=env, timeout=timeout,
                                stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                                startupinfo=startup, creationflags=subprocess.CREATE_NO_WINDOW)
        code, stdout, stderr = result.returncode, result.stdout, result.stderr
    except subprocess.TimeoutExpired as error:
        stdout, stderr = error.stdout, error.stderr
        code, reason = 124, f'LevelSmoke exceeded {timeout} seconds'
    except OSError as error:
        code, reason = 126, str(error)
    log = (stdout or b'').decode('utf-8', errors='replace')
    errors = (stderr or b'').decode('utf-8', errors='replace')
    lines = log.splitlines()
    starts = [line.removeprefix('MovieStart=') for line in lines if line.startswith('MovieStart=')]
    stage = next((line.removeprefix('MovieStage=') for line in lines
                  if re.fullmatch(r'MovieStage=X[123]/[0-9]{2}', line)), None)
    checkpoint = next((int(line.split('=')[1]) for line in lines
                       if re.fullmatch(r'MovieCheckpoint=[0-9]+', line)), None)
    if code and not reason:
        messages = errors.splitlines() + lines
        markers = ('MovieStart=', 'MovieStage=', 'MovieCheckpoint=')
        reason = next((line for line in messages if 'Exception:' in line),
                      next((line for line in messages if line and not line.startswith(markers)),
                           f'LevelSmoke exited with code {code}'))[:500]
    elif not code and starts and starts != ['CoreState']:
        code, reason = 1, 'Host reported an incompatible movie start for a stage trace'
    elif not code and ground != ('OriginalGroundJumps=1' in lines):
        code, reason = 1, 'Host did not confirm the requested ground jump profile'
    elif not code and transfers != ('X1TransferTiming=1' in lines):
        code, reason = 1, 'Host did not confirm the requested X1 transfer timing'
    elif not code and (not trace.is_file() or not stage or not stage.startswith(game.upper() + '/') or checkpoint is None):
        code, reason = 1, 'Host did not publish the expected trace and stage'
    if digest(movie) != identity['movieSha256']:
        code, reason = 1, 'BK2 changed during playback'
        starts.clear()
    receipt = dict(movie=movie.name, movieSha256=identity['movieSha256'], profile=profile,
                   stage=stage, checkpoint=checkpoint, exitCode=code, x1TransferTiming='X1TransferTiming=1' in lines,
                   originalGroundJumps='OriginalGroundJumps=1' in lines)
    if len(starts) == 1 and starts[0] in comparison.MOVIE_STARTS:
        receipt['movieStart'] = starts[0]
    if reason:
        receipt['reason'] = reason
        save(failed, dict(receipt, stderr=errors, stdoutTail=log[-4096:]))
    return receipt


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument('--movies', type=Path)
    source.add_argument('--movie', type=Path)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--host', type=Path, default=ROOT / 'tests/XSharp.LevelSmoke' / BIN / 'XSharp.LevelSmoke.dll')
    parser.add_argument('--content-root', type=Path, default=SANDBOX / BIN)
    parser.add_argument('--levels', type=Path, default=SANDBOX / 'Assets/Levels')
    parser.add_argument('--captures', type=Path, action='append', default=[])
    parser.add_argument('--trace-x1-transfers', action='store_true',
                        help='Use the engine transfer scheduler under strict X1 without supplying captured hold frames')
    parser.add_argument('--original-ground-jumps', action='store_true',
                        help='Disable the optional held-Dash ground jump extension on X2 and X3 comparison profiles')
    parser.add_argument('--trace-x2-animation', action='store_true',
                        help='Observe the X2 sprite-00 player script and tile requests independently of drawing')
    parser.add_argument('--inventory', type=Path, default=ROOT / 'docs/parity/movie-coverage.json')
    parser.add_argument('--timeout', type=int, default=600, help='Seconds per recording')
    args = parser.parse_args()
    if os.name != 'nt':
        parser.error('The bundled LevelSmoke bootstrap requires Windows')
    host, content, levels, output = (p.resolve() for p in (args.host, args.content_root, args.levels, args.output))
    require(args.timeout > 0, 'Positive timeout required')
    require(host.is_file() and host.suffix.lower() in ('.dll', '.exe'), 'Build LevelSmoke first')
    require((content / 'Assets/Sounds/Native').is_dir() and all((content / a).is_file() for a in ASSETS),
            'Supply a complete LevelSandbox content root')
    require(levels.is_dir(), 'Missing XSharp level packages')
    require(not output.is_relative_to(ROOT.resolve()), 'Use a private output directory outside the checkout')
    require(not output.exists() or not any(output.iterdir()), 'Expected an absent or empty output directory')
    if host.suffix.lower() == '.dll':
        dotnet = shutil.which('dotnet')
        require(dotnet, 'dotnet runtime not found')
        executable = [dotnet, str(host)]
    else:
        executable = [str(host)]
    cases = [args.movie.resolve()] if args.movie else sorted(
        p.resolve() for p in args.movies.iterdir() if p.is_file() and p.suffix.lower() == '.bk2')
    require(cases, 'No BK2 movies found')
    entries = comparison.document(args.inventory)['movies']
    index = {e['movieSha256']: e for e in entries}
    require(len(index) == len(entries), 'Duplicate BK2 digest in inventory')
    output.mkdir(parents=True, exist_ok=True)
    build = playback_build(host, content, levels)
    launches = []
    for i, movie in enumerate(cases, 1):
        print(f'[{i}/{len(cases)}] {movie.name}', flush=True)
        try:
            identity = inspect_movie(movie)
            launch_result = launch(movie, identity, output, executable, levels, content, args.timeout,
                                   trace_x2_animation=args.trace_x2_animation, trace_x1_transfers=args.trace_x1_transfers,
                                   original_ground_jumps=args.original_ground_jumps)
        except comparison.ERRORS as error:
            launch_result = dict(movie=movie.name, stage=None, exitCode=1, reason=str(error))
            save(output / (movie.stem + '.failure.json'), launch_result)
        launches.append(launch_result)
        print(launch_result.get('reason', 'Trace saved'), flush=True)
    # A new build during the offline comparison must not be attributed to
    # the traces just collected. Fail before scoring if playback spanned
    # different binaries or level packages.
    require(build == playback_build(host, content, levels), 'Build inputs changed during playback')
    stages = {r['stage'] for r in launches if r['stage']}
    build['levels'] = {k: v for k, v in build['levels'].items() if k in stages}
    # Original measurements are read only after the final process has exited.
    report = comparison.batch(cases, output, index, args.captures)
    report.update(build, launches=launches)
    save(output / 'report.json', report)
    print(json.dumps(report['byStatus']))
    return int(bool(set(report['byStatus']) & {'failed', 'invalid', 'missing'}))


if __name__ == '__main__':
    raise SystemExit(main())
