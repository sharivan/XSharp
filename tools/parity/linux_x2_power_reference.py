"""Recheck the reviewed X2 reset recording at normal speed, with no saved startup state."""
import argparse
import json
from pathlib import Path

import linux_movie_audit as audit
import linux_wram_reference as wram
from linux_movie_audit import ROOT, CORES, REVISIONS, digest, require

MOVIE = 'Chop Register Floor Travel With CSG.bk2'
TRACE_LF = '77633A9202E0DFFEDCCEA8B4FE24DC7358C144EF1454381F673C0D0CCEB3551F'


def reference():
    inventory = json.loads((ROOT / 'docs/parity/movie-coverage.json').read_bytes())
    entry, = (e for e in inventory['movies'] if e['movie'] == MOVIE)
    receipts = json.loads((ROOT / 'docs/parity/movie-wram-receipts.json').read_bytes())
    row, = (e for e in receipts['movies'] if e['movieSha256'] == entry['movieSha256'])
    require(row['game'] == 'x2' and row['core'] == CORES['X2'] and row['startsFromSavestate'] is False
            and row['romSha1'].lower() == REVISIONS['X2'] and row['states'] == row['inputs'] + 1
            and row['inputs'] == entry['inputs'], 'Unexpected X2 power-on receipt')
    return dict(movie=MOVIE, movie_sha256=row['movieSha256'].upper(), game='x2', inputs=row['inputs'],
                scene_sha256=row['sceneSha256'].upper())


def script(folder, count):
    lua = wram.script(folder, 'X2', count)
    check = 'and movie.startsfromsavestate()'
    sample = '  local function sample()'
    require(lua.count(check) == lua.count(sample) == 1, 'Review the upstream Lua capture')
    lua = lua.replace(check, 'and not movie.startsfromsavestate()')
    return lua.replace(sample, sample + f'''
    assert(not client.isturbo() and not client.isseeking() and cfg.SpeedPercent==100 and not client.GetSoundOn())
    assert(movie.getreadonly() and movie.length()=={count} and (movie.mode()=="PLAY" or emu.framecount()=={count}))''')


def run(opt):
    folder = opt.folder.resolve()
    require(not any((p / '.git').exists() for p in (folder, *folder.parents)), 'Use a directory outside Git')
    ref = reference()
    lua = script(folder, ref['inputs'])

    def check_sources(movie, rom, cx4):
        require(digest(movie) == ref['movie_sha256'] and
                audit.inspect(movie, rom, cx4, power_on=True) == ('X2', ref['inputs']),
                'Wrong reset recording or hardware')

    if opt.capture:
        require(all((opt.movies, opt.rom, opt.cx4, opt.emulator)) and opt.timeout > 0, 'Missing private inputs or timeout')
        movie = opt.movies / ref['movie']
        check_sources(movie, opt.rom, opt.cx4)
        sources = (movie, opt.rom, opt.cx4, opt.emulator)
        before = list(map(digest, sources))
        try:
            audit.capture(folder, opt.emulator, movie, opt.rom, opt.cx4, 'X2', 'normal', opt.timeout,
                          script_text=lua, x11_shm=False)
        finally:
            require(before == list(map(digest, sources)), 'Private source changed')
    portable = folder / 'emulator'
    check_sources(folder / 'recording.bk2', folder / 'source.sfc', portable / 'Firmware/SNES_cx4.rom')
    require((folder / 'read.lua').read_text(encoding='utf-8') == lua, 'Capture script or directory changed')
    warnings = audit.playback_checks(folder, 'normal', 'X2')
    row = wram.check_samples(folder, ref)
    # Lag is a core observation, independent of the WRAM digest. Retain
    # the complete trace comparison so a shifted lag flag cannot pass.
    require(row['lagAfterInput'] == 43 and row['traceLfSha256'] == TRACE_LF,
            'X2 reset trace or lag flags changed')
    if opt.adapter:
        wram.write_adapter(folder, ref, row, digest(portable / 'EmuHawk.exe'))
    return dict(row, core=CORES['X2'], warnings=warnings, start='PowerOn', wholeSceneParity=False)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('folder', type=Path)
    parser.add_argument('--capture', action='store_true')
    parser.add_argument('--adapter', action='store_true', help='Prepare the private XSHARP_TEST_X2_OPENING directory')
    parser.add_argument('--timeout', type=int, default=10800)
    for name in ('emulator', 'movies', 'rom', 'cx4'):
        parser.add_argument('--' + name, type=Path)
    print(json.dumps(run(parser.parse_args()), sort_keys=True))
