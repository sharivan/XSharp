"""Reproduce the three paired CPU observations at the start of Catfish Stage."""
import argparse
from pathlib import Path

import linux_field_interrupts as live
from linux_movie_audit import digest, require
from linux_x2_water import private
from native_x2_moth_transfer import CLOCKS
import native_x3_begin_clock as clock


GAME, MOVIE, _ = live.MOVIES["CB"]
ROUTES = ("vectors", "xc3joy", "xc3count")
for route in ROUTES:
    live.MOVIES[route] = (GAME, MOVIE, ((1, 75),) if route == "vectors" else ((39, 74),))
    live.SITES[route] = ((clock.VECTOR,) if route == "vectors" else
                         (clock.VECTOR, clock.PAD, clock.END_PAD, clock.RTI))


def script(folder, route, mode):
    text = live.script(folder, route, mode)
    if route != "xc3count":
        return text
    # Group only execution sites and cycle counts. The callback for frame
    # 39 runs while frame 38 is the last completed display.
    extra = CLOCKS.replace("@POINTS@", ",".join(hex(n) for n in clock.SITES))
    hook = "  if pc~=last then"
    require(extra.count(hook) == 1, "Review the shared loop counter")
    extra = extra.replace(hook, "  if emu.framecount()<38 then return end\n" + hook)
    for before, after in (("local function sample(i)", extra + "local function sample(i)"),
                          ("records:close()", "output()\ntimes:close()\nrecords:close()")):
        require(text.count(before) == 1, "Review the shared field observer")
        text = text.replace(before, after)
    return text


def capture(base, emulator, movie, rom, cx4):
    base = private(base)
    require(not base.exists(), "Choose a new private folder")
    ref = live.reference("CB")
    require(digest(movie).upper() == ref["movie_sha256"].upper()
            and live.audit.inspect(movie, rom, cx4) == (GAME, ref["inputs"]), "Different movie, core or ROM")
    base.mkdir(mode=0o700, parents=True)
    for route in ROUTES:
        (base / route).mkdir(mode=0o700)
        for mode in live.MODES:
            folder = base / route / mode
            live.audit.capture(folder, emulator, movie, rom, cx4, GAME, mode, 400,
                               script_text=script(folder, route, mode))


def verify(base, scene):
    evidence = {}
    reference = vectors = None
    for route in ROUTES:
        normal, paused = (base / route / mode for mode in live.MODES)
        events, proof = live.paired(route, normal, paused, scene)
        if route == "vectors":
            require([row["frame"] for row in events if row["pc"] == clock.VECTOR] == list(range(1, 76)),
                    "Expected one interrupt vector per display")
            vectors = list(clock.samples(normal / "beam.csv"))
        else:
            for mode in live.MODES:
                rows = list(clock.samples(base / route / mode / "beam.csv"))
                if reference is None:
                    reference = rows
                require(rows == reference, "The grouped counter changed the controller path")
                require([e for e in rows if e["pc"] == clock.VECTOR] == vectors,
                        "Interrupt timing changed between captures")
        evidence[route] = proof
    normal, paused = (clock.groups(base / "xc3count" / mode / "counts.csv") for mode in live.MODES)
    require(len(normal) == 52147 and normal == paused, "Incomplete or inconsistent Begin CPU groups")
    return evidence


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("--scene", type=Path, required=True)
    for name in ("emulator", "movie", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    options = parser.parse_args()
    paths = options.emulator, options.movie, options.rom, options.cx4
    base = private(options.directory)
    if any(paths):
        require(all(paths), "Supply all four sources for recording")
        capture(base, *(p.resolve() for p in paths))
    for name, proof in verify(base, options.scene).items():
        print(name, proof["samples"], proof["images"], proof["callbacks"], proof["warnings"])


if __name__ == "__main__":
    main()
