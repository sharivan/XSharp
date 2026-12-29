"""Measure X3 task returns on Linux. Keep all files in a private directory.

Read-only CPU hooks are active only in the selected windows. The complete
recording must still agree with the independent low-WRAM and player hashes.
No video, input or memory series belongs in a public receipt.
"""
import argparse
from collections import namedtuple
import csv
from itertools import groupby
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import ROOT, digest, require
import linux_wram_reference as wram
from linux_x2_water import private


SITES = (
    0x1FF3, 0x1FF7, 0x7E2000, 0x7E2011, 0x7E2024, 0x7E2027, 0x7E2034, 0x7E203A,
    0x7E203D, 0x7E2042, 0x7E2303, 0x7E230B, 0x7E230E, 0x7E2311, 0x7E2314, 0x7E232B,
    0x7E23C0, 0x7E2409, 0x7E25DC, 0x8108, 0x8128, 0x812E, 0x813C, 0x814B, 0x8178,
    0x817F, 0x9987, 0x998C, 0x998F, 0x9C54, 0xD957, 0xD973, 0x048000, 0xDA08, 0xDA20,
    0xDA23, 0xDA30, 0xDA3A, 0xDD59, 0x038DAE, 0x038F70, 0x7E26A0, 0x7E26B6, 0x7E26C8,
    0x7E26D8, 0x7E26E5, 0x7E26ED, 0x7E26F1, 0x7E26F4, 0x038DF0, 0x038DF4)
Event = namedtuple("Event", "frame pc previous tick v h sp p d b a x y stackP stackPC task logic post nmi "
                   "gate hdma mode irq nmitimen slot dma strip palette fx taskstack")
RAM = 0x20000
FIELD = 262 * 1364


def boundaries():
    with (ROOT / "docs/parity/x23-movies/task-boundaries.csv").open(encoding="utf-8") as stream:
        return list(csv.DictReader(stream))


def windows(samples):
    """Watch the preceding task, sampled display, next vector and possible second post."""
    return sorted({i + delta for i in samples for delta in (-1, 0, 1, 2)})


def review_samples(ref):
    name = Path(ref["movie"]).stem
    return [int(r["sample"]) for r in boundaries() if r["movie"] == name]


def review_windows(ref):
    samples = review_samples(ref)
    if ref["movie"] == "Frost Shield.bk2":
        # Include the return from pause, ordinary controls and both strip crossings.
        samples.extend([*range(2, 15), 50, 150, 350, 573, *range(709, 736)])
    return windows(samples)


def script(folder, count, frames):
    require(frames and list(frames) == sorted(set(frames)) and all(type(n) is int and 1 <= n <= count
                                                                 for n in frames), "Invalid CPU window")
    require("]]" not in str(folder), "Invalid Lua path")
    lua = wram.script(folder, "X3", count)
    observer = Path(__file__).with_name("x3_task_clock.lua").read_text(encoding="utf-8")
    observer = observer.replace("@FRAMES@", ",".join(map(str, frames))).replace("@SITES@", ",".join(map(str, SITES)))
    for old, new in (
            ("  client.unpause()", "\n" + observer + "  client.unpause()"),
            ("    emu.frameadvance()", "    prepare(frame)\n    emu.frameadvance()\n    if hook then log:flush() end"),
            ("  scene:close()", "  prepare(-1)\n  full:close()\n  log:close()\n  scene:close()")):
        require(lua.count(old) == 1, "Review the WRAM capture template")
        lua = lua.replace(old, new)
    return lua


def capture(folder, ref, frames, opt):
    sources = (opt.emulator, opt.movies / ref["movie"], opt.rom, opt.cx4)
    require(sys.platform == "linux" and opt.emulator.name == "EmuHawk.exe" and opt.timeout > 0,
            "Use the BizHawk 2.11 Linux release")
    before = list(map(digest, sources))
    require(before[1] == ref["movie_sha256"] and audit.inspect(*sources[1:]) == ("X3", ref["inputs"]),
            "Wrong movie, cartridge or CX4")
    try:
        lua = script(folder, ref["inputs"], frames) if frames else wram.script(folder, "X3", ref["inputs"])
        audit.capture(private(folder), *sources, "X3", "normal", opt.timeout,
                      script_text=lua, x11_shm=False)
    finally:
        require(before == list(map(digest, sources)), "Private source changed")


def read_events(path, frames):
    with path.open(encoding="ascii", newline="") as stream:
        lines = csv.reader(stream)
        require(next(lines, []) == list(Event._fields), "Unexpected X3 CPU columns")
        rows = [Event(*map(int, row)) for row in lines]
    require([n for n, _ in groupby(rows, lambda e: e.frame)] == list(frames), "Incomplete CPU windows")
    last = -1
    for e in rows:
        require(e.pc in SITES and 0 <= e.v < 262 and 0 <= e.h < 340 and e.tick > last and not e.tick & 1,
                "Invalid CPU edge")
        last = e.tick
    return rows


def origins(e, short):
    """Possible V225 H0 ticks. H is a dot, not a count of master clocks."""
    line = (e.v - 225) % 262
    elapsed = line * 1364 - 4 * (short and line > 15)
    short_line = short and line == 15
    for h in range(4 * e.h, min(1360 if short_line else 1364, 4 * e.h + 10), 2):
        dot = h // 4 if short_line else (h - 2 * (h > 1292) - 2 * (h > 1310)) // 4
        start = e.tick - elapsed - h
        if dot == e.h and start % 4 == 0:
            yield start, short


def phases(rows):
    """Require a single alternating NTSC timeline, even across unwatched displays."""
    anchor = rows[0].frame
    candidates = set()
    for short in (False, True):
        candidates.update(origins(rows[0], short))
    result = {}
    for frame, group in groupby(rows, lambda e: e.frame):
        delta = frame - anchor
        local = {(start + delta * FIELD - 4 * ((delta + int(short)) // 2), short ^ bool(delta & 1)): (start, short)
                 for start, short in candidates}
        for e in group:
            local = {key: value for key, value in local.items() if key in origins(e, key[1])}
            require(local, f"Inconsistent beam at display {frame}, PC {e.pc:06X}")
        candidates = set(local.values())
        result[frame] = {value: key for key, value in local.items()}
    require(len(candidates) == 1, "Ambiguous beam or short line")
    initial, = candidates
    return {frame: entries[initial] for frame, entries in result.items()}


def verify(folder, ref, frames, *, adapter=False):
    folder = private(folder)
    movie = folder / "recording.bk2"
    require(digest(movie) == ref["movie_sha256"] and audit.inspect(
        movie, folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom") == ("X3", ref["inputs"]),
        "Different recording or hardware")
    require((folder / "read.lua").read_text(encoding="utf-8") == script(folder, ref["inputs"], frames),
            "Unexpected observer script")
    warnings = audit.playback_checks(folder, "normal", "X3")
    row = wram.check_samples(folder, ref)
    initial = (folder / "initial.bin").read_bytes()
    with (folder / "scene-memory.bin").open("rb") as stream:
        require(len(initial) == RAM and initial[:wram.SIZE] == stream.read(wram.SIZE), "Wrong initial WRAM")
    events = read_events(folder / "events.csv", frames)
    beam = phases(events)
    tasks = sum(e.pc == 0x9987 for e in events)
    require((folder / "tasks.bin").stat().st_size == tasks * RAM, "Incomplete task memory")
    if adapter:
        wram.write_adapter(folder, ref, row, digest(folder / "emulator/EmuHawk.exe"))
    return events, beam, warnings


def collect(events, samples):
    """Inspect the vector before later calls can reuse the interrupted stack."""
    for n in samples:
        task, = [i for i, e in enumerate(events) if e.frame == n and e.pc == 0x9987]
        vector, = [i for i, e in enumerate(events) if e.frame == n + 1 and e.pc == 0x1FF3]
        e = events[vector]
        require(events[vector+1].pc == 0x7E2000 and events[vector+1].tick == e.tick + 32,
                "Missing native interrupt stub")
        entry = events[task]
        require(entry.post == 255 and entry.slot == 0 and entry.task == e.task and
                e.gate == e.hdma == e.fx == 0 and e.mode in (0, 2), "Unexpected task or display path")
        advanced = [r for r in events[vector:] if r.frame == n + 1 and r.pc == 0x9987]
        require(len(advanced) == (e.post == 0), "Unexpected dispatch after vector")
        resume, = [r for r in events[vector:] if r.frame == n + 1 and r.pc == 0x7E2042]
        require(resume.sp == e.sp and resume.stackPC == e.stackPC, "RTI changed the stacked return")
        yield n, entry, e, resume


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path, help="private parent directory outside Git")
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--all-x3", action="store_true",
                        help="also verify all ordinary X3 recordings without extra CPU hooks")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--movies", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--work", type=Path, help="new private inputs for X3TaskClockCaptureTests")
    parser.add_argument("--complete-frost", action="store_true",
                        help="with --work, extend the Frost Shield CPU comparison to the final input")
    parser.add_argument("--timeout", type=int, default=14400)
    opt = parser.parse_args()
    require(not opt.complete_frost or opt.work, "--complete-frost needs --work")
    base = private(opt.folder)
    if opt.capture:
        require(all((opt.emulator, opt.movies, opt.rom, opt.cx4)), "Missing private capture inputs")
        base.mkdir(mode=0o700, exist_ok=True)
    builds = set()
    for ref in wram.references():
        if ref["game"] != "x3" or not (opt.all_x3 or review_samples(ref)):
            continue
        folder = private(base / Path(ref["movie"]).stem)
        frames = review_windows(ref)
        if opt.capture:
            capture(folder, ref, frames, opt)
        if not frames:
            row, executable, module = wram.verify(folder, ref, adapter=opt.capture)
            builds.add((executable, module))
            print(ref["movie"], row["samples"], "samples", row["warnings"], file=sys.stderr)
            continue
        events, beam, warnings = verify(folder, ref, frames, adapter=opt.capture)
        builds.add((digest(folder / "emulator/EmuHawk.exe"), digest(folder / "emulator/dll/bsnes.wbx.zst")))
        print(ref["movie"], ref["inputs"] + 1, "samples", warnings, file=sys.stderr)
        if opt.work:
            from x3_task_work import export
            export(folder, ref, events, beam, opt.work, complete_frost=opt.complete_frost)
        for n, _, vector, _ in collect(events, review_samples(ref)):
            print(folder.name, n, f"{vector.stackPC:06X}", f"{vector.sp + 4:04X}", vector.v, vector.h,
                  "hold" if vector.post else "advance", sep=",")
    require(len(builds) == 1, "Use a single BizHawk and BSNES build for the review")


if __name__ == "__main__":
    main()
