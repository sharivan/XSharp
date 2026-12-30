"""Capture only execution sites and clocks for the first Catfish Begin acknowledgement."""
import argparse
import csv
from pathlib import Path

from linux_movie_audit import require
import linux_x3_catfish_full as capture

live = capture.live
MARKS = (0x842A, 0x8431, 0x84A9, 0x84AC, 0x84B1, 0x8458, 0x8450, 0x8460, 0x8455, 0x8465)


def script(folder, mode):
    key = "BCMARK"
    live.MOVIES[key] = ("X3", capture.KEYS["BC"]+".bk2", ((38, 38),))
    live.SITES[key] = MARKS
    text = live.script(folder, key, mode)
    start, stop = text.index("  local r=emu.getregisters()"), text.index(' end,site,"SNES task observer"')
    text = text[:start]+'  records:write(site,",",emu.totalexecutedcycles(),"\\n")\n'+text[stop:]
    return text.replace(",".join(live.COLUMNS), "pc,cycles")


def paired(base):
    observations = []
    for mode in live.MODES:
        folder = base.resolve()/mode
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
                "Different recording points or clock observer")
        require(live.digest(folder/"emulator/dll/bsnes.wbx.zst").upper() == capture.origin.rx.MODULE and
                live.digest(folder/"recording.bk2").upper() == live.reference("BC")["movie_sha256"].upper(),
                "Unexpected core module or movie")
        live.audit.playback_checks(folder, mode, "X3")
        lines = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
        require(lines[:4] == ["version 2.11 Lua 5.4", "image SNES "+live.audit.REVISIONS["X3"].upper(),
                              "movie true true 1354 PLAY true", "core BSNESv115+ BSNESv115+"],
                "Unexpected version, movie, core or game")
        with (folder/"beam.csv").open(encoding="ascii", newline="") as file:
            reader = csv.reader(file)
            require(next(reader) == ["pc", "cycles"], "Unexpected control columns")
            visits = [(int(pc), int(clock)) for pc, clock in reader]
        require(visits and all(pc in MARKS for pc, t in visits) and
                all(a[1] < b[1] for a, b in zip(visits, visits[1:])), "Unordered control events")
        observations.append(visits)
    require(len(observations) == 2 and observations[0] == observations[1], "Different control clocks")
    return observations[0]


def collect(base, mode, emulator, movie, image, firmware, timeout):
    folder = base.resolve()/mode
    require(not any((p/".git").exists() for p in (folder, *folder.parents)) and not folder.exists(),
            "Use a fresh private folder outside Git")
    require(live.digest(movie).upper() == live.reference("BC")["movie_sha256"].upper()
            and live.audit.inspect(movie, image, firmware) == ("X3", 1354), "Different movie or game")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    live.audit.capture(folder, emulator, movie, image, firmware, "X3", mode, timeout,
                       script_text=script(folder, mode), x11_shm=False)
    print(mode, live.audit.playback_checks(folder, mode, "X3"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "emulator", "movie", "image", "firmware"):
        parser.add_argument("--"+name, type=Path, required=True)
    parser.add_argument("--mode", choices=live.MODES, required=True)
    parser.add_argument("--timeout", type=int, default=600)
    collect(**vars(parser.parse_args()))
