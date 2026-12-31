"""Check BSNESv115+ saved X2 video domains with no controller input or frame advances."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
from shutil import disk_usage

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private


MODE = "paused-a"
DOMAINS = ("VRAM:65536", "CGRAM:512", "OAM:544")


def script(folder):
    source = audit.render(folder, "X2", MODE)
    require(source.count("local LAST = 60") == source.count("sample(0)") == 1,
            "Review frame zero after audit changes")
    first = source.index("\n", source.index("sample(0)"))
    last = source.index('put("verified"', first)
    text = (source[:first]+source[last-1:]).replace("local LAST = 60", "local LAST = 0")
    require("frameadvance" not in text and "unpause" not in text and "memory.write" not in text,
            "Expected a paused state with no advances")
    return text


def check_inputs(movie, rom, firmware):
    game, count = audit.inspect(movie, rom, firmware)
    rows = json.loads((audit.ROOT / "docs/parity/movie-coverage.json").read_bytes())["movies"]
    digest = audit.digest(movie)
    refs = [r for r in rows if r["movieSha256"].upper() == digest]
    require(game == "X2" and len(refs) == 1 and refs[0]["game"] == "x2" and
            refs[0]["startsFromSavestate"] and refs[0]["inputs"] == count,
            "Expected a known X2 recording with an initial state")
    return refs[0]


def video_digest(fields, row):
    require(len(fields) == len(set(fields)) == len(row) and row[0] == "0" and
            all(k in fields for k in DOMAINS) and all(audit.SHA256.fullmatch(h) for h in row[1:]),
            "Invalid frame-zero domains")
    values = [bytes.fromhex(row[fields.index(key)]) for key in DOMAINS]
    return sha256(b"".join(values)).hexdigest().upper()


def capture(folder, emulator, movie, rom, firmware):
    check_inputs(movie, rom, firmware)
    require(not folder.exists() and disk_usage(folder.parent).free >= 200 * 2**20,
            "Use a fresh private directory with 200 MiB available")
    audit.capture(folder, emulator, movie, rom, firmware, "X2", MODE, 120, script_text=script(folder))


def verify(folder):
    ref = check_inputs(folder / "recording.bk2", folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom")
    require((folder / "read.lua").read_text(encoding="utf-8") == script(folder), "Unexpected observer")
    warnings = audit.playback_checks(folder, MODE, "X2")
    proof = (folder / "runtime.txt").read_text(encoding="utf-8").splitlines()
    expected = ("version 2.11 Lua 5.4", f"image SNES {ref['romSha1'].upper()}",
                f"movie true true {ref['inputs']} PLAY true", "core BSNESv115+ BSNESv115+",
                "verified 1 paused false 100 true 0")
    require(all(proof.count(line) == 1 for line in expected), "Expected only the initial paused display")
    fields, rows = audit.read_trace(folder / "domains.csv", MODE, 1)
    labels, _ = audit.read_trace(folder / "frames.csv", MODE, 1)
    require(labels == audit.FIELDS and fields[0] == "frame", "Unexpected frame trace")
    return dict(movie=ref["movie"], video=video_digest(fields, rows[0]), warnings=warnings)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    for name in ("emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--capture", action="store_true")
    args = parser.parse_args()
    folder = private(args.output)
    if args.capture:
        require(all((args.emulator, args.movie, args.rom, args.cx4)), "Supply all private inputs")
        capture(folder, args.emulator, args.movie, args.rom, args.cx4)
    print(verify(folder))


if __name__ == "__main__":
    main()
