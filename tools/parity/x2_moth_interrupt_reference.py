"""Reproduce the two observed X2 Moth interrupt returns without publishing a trace.

The observer starts at the embedded state. Only the pre-instruction callbacks
are bounded. Keep the portable instance, movie, WRAM and logs outside Git.
"""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path
from struct import pack

import linux_movie_audit as audit
import linux_wram_reference as wram
from capture_bizhawk_movie import scheduler_report
from linux_movie_audit import digest, require


WINDOW = (474, 493)
MOVIE = "Moth Stage (begin with neons).bk2"
ARRIVALS = ("main", "armor", "event-scan", "hud", "ack-slot")
EXPECTED = "A012FD99F164FAB091CC90D5EE01EF493366766A311396BB1CE05BF3201C98BD"


def check_schedule(rows):
    """Hash every arrival in task order, keeping split passes across RTI."""
    events = {}
    sequence = []
    for row in rows:
        frame = int(row["frame"])
        kind = row["event"]
        if kind not in (*ARRIVALS, "nmi", "rti", "pause"):
            continue
        key = frame, kind
        require(key not in events, f"Repeated {key}")
        events[key] = row
        if kind in ARRIVALS and 476 <= frame <= 491:
            sequence.append((frame, kind, int(row["cycles"])))

    def at(frame, kind):
        require((frame, kind) in events, f"Missing {frame} {kind}")
        return events[frame, kind]

    require(int(at(475, "ack-slot")["cycles"]) == 2398056718, "Unexpected clock origin")
    expected = []
    for frame in range(476, 492):
        if frame in (484, 491):
            continue
        for kind in ARRIVALS:
            split = (frame == 483 and kind in ("hud", "ack-slot")) or (frame == 490 and kind == "ack-slot")
            expected.append((frame + split, kind))
    require([(f, k) for f, k, _ in sequence] == expected, "Incorrect pass boundaries")
    for frame, pc, entry, elapsed in ((484, "00DD18", 2401091800, 5312), (491, "00817E", 2403593372, 5378)):
        nmi, rti = at(frame, "nmi"), at(frame, "rti")
        require(nmi["pending"] == "255" and nmi["stack_pc"] == pc == rti["stack_pc"] and
                nmi["sp"] == rti["sp"] and int(nmi["cycles"]) == entry and
                int(rti["cycles"]) - entry == elapsed, f"Unexpected interrupt return at {frame}")
    result = sha256(b"".join(pack("<q", tick) for _, _, tick in sequence)).hexdigest().upper()
    require(result == EXPECTED, "One or more CPU arrivals changed")
    return result


def check(folder, ref):
    movie = folder / "recording.bk2"
    require(digest(movie) == ref["movie_sha256"] and
            audit.inspect(movie, folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom")
            == ("X2", ref["inputs"]), "Private source mismatch")
    warnings = audit.playback_checks(folder, "normal", "X2")
    samples = wram.check_samples(folder, ref)
    report = scheduler_report(folder, WINDOW)
    with (folder / report["file"]).open(newline="") as stream:
        arrivals = check_schedule(csv.DictReader(stream))
    return dict(samples=samples["samples"], arrivals_sha256=arrivals, warnings=warnings,
                scope="BSNESv115+ low WRAM and two interrupted passes. No image comparison.")


def run(opt):
    folder = opt.folder.resolve()
    require(not any((parent / ".git").exists() for parent in (folder, *folder.parents)),
            "Use a private directory outside Git")
    ref, = (r for r in wram.references() if r["movie"] == MOVIE)
    if opt.capture:
        require(all((opt.movies, opt.rom, opt.cx4, opt.emulator)), "Missing private inputs")
        movie = opt.movies / MOVIE
        require(digest(movie) == ref["movie_sha256"] and
                audit.inspect(movie, opt.rom, opt.cx4) == ("X2", ref["inputs"]), "Wrong recording or hardware")
        sources = (movie, opt.rom, opt.cx4, opt.emulator)
        before = list(map(digest, sources))
        try:
            audit.capture(folder, opt.emulator, movie, opt.rom, opt.cx4, "X2", "normal", opt.timeout,
                          script_text=wram.script(folder, "X2", ref["inputs"], scheduler_window=WINDOW),
                          x11_shm=False)
        finally:
            require(before == list(map(digest, sources)), "Private source changed")
    return check(folder, ref)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--timeout", type=int, default=3600)
    for name in ("emulator", "movies", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    print(json.dumps(run(parser.parse_args()), sort_keys=True))
