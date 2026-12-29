"""Device-free, unassisted logic traces. This diagnostic never certifies a scene."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess

import compare_movie_scene as comparison
from movie_identity import inspect_movie
from run_movie_scene import digest, save
from verified_movies import ROOT, require

CASE = 'XSharp.Tests.PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState'


def destination(path):
    path = path.resolve()
    require(not path.is_relative_to(ROOT.resolve()) and
            not any((folder / '.git').exists() for folder in (path, *path.parents)),
            'Choose a private output directory outside Git')
    require(not path.exists() or path.is_dir() and not any(path.iterdir()),
            'Expected a new or empty output directory')
    path.mkdir(mode=0o700, parents=True, exist_ok=True)
    return path


def build_inputs(assembly):
    """The memory host mounts data files directly rather than loading the optional packages."""
    modules = {p.name: digest(p) for p in sorted(assembly.parent.glob('XSharp*.dll')) if p.is_file()}
    data = hashlib.sha256()
    files = set((ROOT / 'XSharp.LevelSandbox/Assets/Levels').rglob('*.xlevel'))
    for game in ('X1', 'X2', 'X3'):
        for folder in ('Capsules', 'HUD', 'Menus', 'Objects', 'Profiles', 'Techniques', 'Weapons'):
            files.update(p for p in (ROOT / f'XSharp.Assets.{game}' / folder).glob('*') if p.is_file())
    for file in sorted(files):
        data.update(file.relative_to(ROOT).as_posix().encode() + b'\0' + bytes.fromhex(digest(file)))
    return dict(hostSha256=digest(assembly), modules=modules, dataSha256=data.hexdigest())


def launch(movie, identity, output, assembly, dotnet, timeout):
    trace = output / (movie.stem + '.jsonl.gz')
    failed = output / (movie.stem + '.failure.json')
    unverified = Path(str(trace) + '.unverified')
    require(not any(p.exists() for p in (trace, unverified, failed, Path(str(trace) + '.partial'))),
            'Expected an unused trace destination')
    result = dict(movie=movie.name, movieSha256=identity['movieSha256'], exitCode=1)
    if not identity['startsFromSavestate']:
        # A missing CoreState alone does not prove whether SaveRAM is present.
        result['reason'] = 'No initial stage state. Reset and SaveRAM playback require a separate startup path.'
    else:
        env = {k: v for k, v in os.environ.items() if not k.upper().startswith('XSHARP_')}
        env.update(XSHARP_TRACE_MOVIE=str(movie), XSHARP_TRACE_OUTPUT=str(trace), XSHARP_MUTE_AUDIO='1',
                   XSHARP_TEST_AUDIO_DEVICE='0', DOTNET_DISABLE_GUI_ERRORS='1')
        args = [dotnet, 'vstest', str(assembly), '--TestCaseFilter:FullyQualifiedName=' + CASE]
        try:
            proc = subprocess.run(args, env=env, cwd=assembly.parent, timeout=timeout, stdin=subprocess.DEVNULL,
                                  stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
            if proc.returncode:
                lines = proc.stdout.decode('utf-8', errors='replace').splitlines()
                result.update(exitCode=proc.returncode, reason=next((s.strip()[:500] for s in lines if 'Exception' in s),
                                                                    f'vstest exited with {proc.returncode}'),
                              stdoutTail='\n'.join(lines)[-4096:])
            elif not trace.is_file() or not trace.stat().st_size:
                result['reason'] = 'The requested host did not produce a complete trace'
            else:
                result['exitCode'] = 0
        except subprocess.TimeoutExpired:
            result['reason'] = f'Playback timed out after {timeout} seconds'
        except OSError as exc:
            result['reason'] = str(exc)
    if not movie.is_file() or digest(movie) != identity['movieSha256']:
        result.update(exitCode=1, reason='BK2 changed during playback')
    if result['exitCode']:
        if trace.exists():
            trace.rename(unverified)
        save(failed, result)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument('--movies', type=Path)
    source.add_argument('--movie', type=Path)
    parser.add_argument('--assembly', type=Path, default=ROOT / 'XSharp.Tests/bin/Release/net9.0/XSharp.Tests.dll')
    parser.add_argument('--inventory', type=Path, default=ROOT / 'docs/parity/movie-coverage.json')
    parser.add_argument('--captures', type=Path, action='append', default=[])
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--timeout', type=int, default=1800)
    args = parser.parse_args()
    dotnet = shutil.which('dotnet')
    assembly = args.assembly.resolve()
    require(dotnet and assembly.is_file() and assembly.name == 'XSharp.Tests.dll', 'Build XSharp.Tests first')
    require(args.timeout > 0, 'Positive timeout required')
    movies = [args.movie.resolve()] if args.movie else sorted(
        p.resolve() for p in args.movies.iterdir() if p.is_file() and p.suffix.lower() == '.bk2')
    require(movies and len({m.stem.casefold() for m in movies}) == len(movies), 'No movies or duplicate trace names')
    inventory = comparison.document(args.inventory)['movies']
    index = {e['movieSha256']: e for e in inventory}
    require(len(index) == len(inventory), 'Duplicate movie digest in inventory')
    cases = []
    for movie in movies:
        identity = inspect_movie(movie)
        entry = index.get(identity['movieSha256'])
        require(entry and all(entry[k] == identity[k] for k in ('game', 'core', 'romSha1', 'inputs')),
                f'No matching reviewed input for {movie.name}')
        cases.append((movie, identity))
    output = destination(args.output)
    build = build_inputs(assembly)
    launches = []
    for n, (movie, identity) in enumerate(cases, 1):
        print(f'[{n}/{len(cases)}] {movie.name}', flush=True)
        receipt = launch(movie, identity, output, assembly, dotnet, args.timeout)
        launches.append(receipt)
        print(receipt.get('reason', 'Trace saved'), flush=True)
    require(build == build_inputs(assembly), 'Host or assets changed during playback')
    # No reference path or expected field enters the child process.
    report = comparison.batch(movies, output, index, args.captures)
    report.update(build, launches=launches, host='PackagedStage', rendered=False)
    save(output / 'report.json', report)
    print(json.dumps(report['byStatus']))
    return int(bool(set(report['byStatus']) & {'failed', 'invalid', 'missing'}))


if __name__ == '__main__':
    raise SystemExit(main())
