"""Reproduce the X2 Moth interrupt returns and compare both entrances without publishing traces.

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
WIDE = (468, 499)
MOVIE = "Moth Stage (begin with neons).bk2"
BURNER = "Moth Stage (begin with burner).bk2"
BEAM = {
    MOVIE: (2631, "b5d1e5e0bd6f9110cbc67f2834226edd9ff6e744605f51b03fc63744d283837e"),
    BURNER: (2561, "0cdc0cdd0ec5ad216fae0f5b0f53176459de4ac4a3bce5bfb7b782f3bbf00ae2"),
}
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


def beam_events(rows, movie):
    """Check every observation in the common interval, independent of the hook's start time."""
    count, expected = BEAM[movie]
    players = [int(r["frame"]) for r in rows if r["event"] == "player"]
    holds = (484, 491) if movie == MOVIE else ()
    require(players == [f for f in range(WINDOW[0], WINDOW[1] + 1) if f not in holds],
            "Wrong player admissions")
    require(len(rows) == count, "Wrong number of scheduler callbacks")
    data = "".join(",".join(r[k] for k in ("frame", "event", "cycles", "h", "v")) + "\n" for r in rows)
    actual = sha256(data.encode("ascii")).hexdigest()
    require(actual == expected, "The order, event clock or beam coordinates changed")
    return dict(callbacks=count, players=len(players), beam_sha256=actual)


def check(folder, ref, window=WINDOW):
    movie = folder / "recording.bk2"
    require(digest(movie) == ref["movie_sha256"] and
            audit.inspect(movie, folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom")
            == ("X2", ref["inputs"]), "Private source mismatch")
    warnings = audit.playback_checks(folder, "normal", "X2")
    samples = wram.check_samples(folder, ref)
    report = scheduler_report(folder, window)
    with (folder / report["file"]).open(newline="") as stream:
        rows = [row for row in csv.DictReader(stream) if WINDOW[0] <= int(row["frame"]) <= WINDOW[1]]
    result = beam_events(rows, ref["movie"])
    if ref["movie"] == MOVIE:
        result["arrivals_sha256"] = check_schedule(rows)
    return dict(**result, movie=ref["movie"], samples=samples["samples"], warnings=warnings,
                scope="BSNESv115+ low WRAM and scheduler visits on 474..493. No image comparison.")


def run(opt):
    folder = opt.folder.resolve()
    require(not any((parent / ".git").exists() for parent in (folder, *folder.parents)),
            "Use a private directory outside Git")
    name = BURNER if opt.burner else MOVIE
    window = WIDE if opt.wide else WINDOW
    ref, = (r for r in wram.references() if r["movie"] == name)
    if opt.capture:
        require(all((opt.movies, opt.rom, opt.cx4, opt.emulator)), "Missing private inputs")
        movie = opt.movies / name
        require(digest(movie) == ref["movie_sha256"] and
                audit.inspect(movie, opt.rom, opt.cx4) == ("X2", ref["inputs"]), "Wrong recording or hardware")
        sources = (movie, opt.rom, opt.cx4, opt.emulator)
        before = list(map(digest, sources))
        try:
            audit.capture(folder, opt.emulator, movie, opt.rom, opt.cx4, "X2", "normal", opt.timeout,
                          script_text=wram.script(folder, "X2", ref["inputs"], scheduler_window=window),
                          x11_shm=False)
        finally:
            require(before == list(map(digest, sources)), "Private source changed")
    return check(folder, ref, window)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--burner", action="store_true", help="Use the Burner entrance")
    parser.add_argument("--wide", action="store_true", help="Observe 468..499 and compare the common 474..493")
    parser.add_argument("--timeout", type=int, default=3600)
    for name in ("emulator", "movies", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    print(json.dumps(run(parser.parse_args()), sort_keys=True))
