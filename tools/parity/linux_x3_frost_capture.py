"""Collect private X3 USA Frost Shield CPU and DMA controls on Linux BizHawk 2.11."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path

import linux_field_interrupts as live
from linux_movie_audit import require
import linux_x2_moth_entry as entry
import native_x3_frost_origin as origin

CASE = "FZ"
LAST = 5515
SCREENS = (*range(15), 18, 349, 718, 719, 732, 733, 734, 735, 757, 762, 763, 778, 781, 784, 788, 790,
           792, 794, 796, 801, 805, 817, 828, 830, 2905, 2911, 2917, 3962, 3985, 4012, 4035, 4337, 4355,
           4363, 5514, 5515)
live.MOVIES[CASE] = ("X3", "Frost Shield.bk2", ((1, LAST),))
live.SITES[CASE] = origin.SITES


def script(folder, mode, *, terminal=True):
    registers = ("0x420B,0x420C,0x4300,0x4301,0x4302,0x4303,0x4304,0x4305,0x4306,\n"
                 "    0x09CE,0x09CC,0x00A1,0x00A2,0x00A4,0x00A6,0x1F22")
    banks = "0,0x060000,0x070000,0x080000,0x030000"
    require(registers in entry.TRANSFERS and banks in entry.TRANSFERS, "Review shared port filter")
    changes = entry.TRANSFERS.replace(registers, "0x420B,0x420C,0x4305,0x4306")
    changes = changes.replace(banks, "0,0x060000,0x080000")
    text = entry.script(folder, CASE, mode, screens=SCREENS, changes=changes)
    return live.audit.through_last_input(text) if terminal else text


def checkpoints(folder, mode, scene, last):
    """Check only the indicated prefix. The full-run receipt requires live.paired separately."""
    from PIL import Image
    check = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
    require(check[:4] == ["version 2.11 Lua 5.4", "image SNES "+live.audit.REVISIONS["X3"].upper(),
                          f"movie true true {LAST} PLAY true", "core BSNESv115+ BSNESv115+"],
            "Unexpected movie or core")
    module = folder/"emulator/dll/bsnes.wbx.zst"
    require(live.digest(module).upper() == origin.rx.MODULE and
            live.digest(folder/"recording.bk2").upper() == live.reference(CASE)["movie_sha256"].upper(),
            "Unexpected core build or archive")
    lua = (folder/"read.lua").read_text(encoding="utf-8")
    # An earlier prefix-only capture used a stricter normal-speed pause assertion.
    matches = lua == script(folder.resolve(), mode)
    if last < LAST and not matches:
        matches = lua == script(folder.resolve(), mode, terminal=False)
    require(matches, "Unexpected private observation script or mode")
    with (folder/"domains.csv").open(encoding="ascii", newline="") as f:
        reader = csv.reader(f)
        header = next(reader)
        require(header[0] == "frame" and all(f"{k}:{n}" in header for k, n in live.audit.SIZES.items()),
                "Missing private memory domains")
        samples, images = [], []
        for i in range(last+1):
            row = next(reader)
            require(len(row) == (len(header)+1 if i in SCREENS else 2) and row[0] == str(i) and
                    all(live.audit.SHA256.fullmatch(h) for h in row[1:]) and
                    row[-1] == sha256(scene.sample(i)).hexdigest().upper(), f"Changed memory at {i}")
            samples.append(row)
            if i in SCREENS:
                with Image.open(folder/f"native-{i}.png") as source:
                    require(source.format == "PNG" and source.width in (256, 512) and
                            source.height in (224, 239, 448, 478), "Different native image dimensions")
                    images.append((source.size, sha256(source.convert("RGBA").tobytes()).digest()))
    return header, samples, images


def collect(pair, mode, emulator, movie, image, firmware, timeout):
    folder = pair.resolve()/mode
    require(not any((p/".git").exists() for p in (folder, *folder.parents)) and not folder.exists(),
            "Use a new private folder outside Git")
    require(live.digest(movie).upper() == live.reference(CASE)["movie_sha256"].upper() and
            live.audit.inspect(movie, image, firmware) == ("X3", LAST), "Different movie or image")
    live.audit.capture(folder, emulator, movie, image, firmware, "X3", mode, timeout,
                       script_text=script(folder, mode), x11_shm=False)
    print(CASE, mode, live.audit.playback_checks(folder, mode, "X3"))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("pair", "emulator", "movie", "image", "firmware"):
        parser.add_argument("--"+name, type=Path, required=True)
    parser.add_argument("--mode", choices=live.MODES, required=True)
    parser.add_argument("--timeout", type=int, default=3600)
    collect(**vars(parser.parse_args()))


if __name__ == "__main__":
    main()
