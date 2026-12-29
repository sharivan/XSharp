"""P04. Private CPU and transfer observations through the last input in Catfish."""
import argparse
from pathlib import Path

from linux_x3_frost_capture import live, entry, require, origin
from native_x3_catfish_scenes import BEGIN, CLIMB, HEART, NEONS, TORNADO, SCENES

KEYS = {"BC": BEGIN, "HC": HEART, "NC": NEONS, "AC": CLIMB, "TF": TORNADO}
POINTS = {
    "BC": (7, 13, 16, 27, 28, 37, 38, 39, 68, 69, 70, 74, 75, 107, 112, 129, 168, 189, 322, 537, 538, 539,
           872, 878, 881, 884, 887, 891, 895, 905, 999, 1104, 1301),
    "HC": (81, 82, 83, 84, 177, 194, 195, 196, 208, 209, 210, 304, 305, 306, 307, 310,
           311, 317, 321, 322, 323, 324, 327, 348, 349),
    "NC": (189, 190, 191, 387, 388, 405, 406, 433, 434, 435, 436, 439, 442, 443, 448, 449,
           452, 453, 454, 458, 620, 621, 622, 624),
    "AC": (107, 108, 109, 154, 155, 161, 192, 236, 237, 239, 242, 245, 249, 250, 526, 528,
           529, 532, 533, 534, 537, 538, 539, 541, 650, 801, 802),
    "TF": (204, 205, 206, 387, 388, 389, 625, 993, 1024, 1200, 1600, 2010),
}
EXTRA = (0x8148, 0x8159, 0x8189, 0x81A0, 0xB1FC, 0xB730, 0xB816, 0x01EA26)
SITES = origin.SITES + EXTRA
BEGIN_SITES = SITES + (0x04DA70, 0x04DA73, 0x04DA79, 0x8415, 0x8431, 0x84B3, 0x84BB)
for key, name in KEYS.items():
    live.MOVIES[key] = ("X3", name+".bk2", ((1, SCENES[name][0]-1),))
    live.SITES[key] = BEGIN_SITES if key == "BC" else SITES


def screens(key):
    last = SCENES[KEYS[key]][0]-1
    return (0, 1, 2, 3, 4, 5, 6, 12, 18, *POINTS[key], last-1, last)


def script(folder, key, mode):
    registers = ("0x420B,0x420C,0x4300,0x4301,0x4302,0x4303,0x4304,0x4305,0x4306,\n"
                 "    0x09CE,0x09CC,0x00A1,0x00A2,0x00A4,0x00A6,0x1F22")
    banks = "0,0x060000,0x070000,0x080000,0x030000"
    require(registers in entry.TRANSFERS and banks in entry.TRANSFERS, "Review shared port filter")
    changes = entry.TRANSFERS.replace(registers, "0x420B,0x420C,0x4305,0x4306")
    changes = changes.replace(banks, "0,0x060000,0x080000")
    text = entry.script(folder, key, mode, screens=screens(key), changes=changes)
    return live.audit.through_last_input(text)


def collect(base, key, mode, emulator, movie, image, firmware, timeout):
    folder = base.resolve()/key/mode
    require(not any((p/".git").exists() for p in (folder, *folder.parents)) and not folder.exists(),
            "Use a new private folder outside Git")
    expected, _, digest = SCENES[KEYS[key]]
    require(live.digest(movie).lower() == digest == live.reference(key)["movie_sha256"].lower()
            and live.audit.inspect(movie, image, firmware) == ("X3", expected-1),
            "Different ROM revision, firmware, movie or duration")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    live.audit.capture(folder, emulator, movie, image, firmware, "X3", mode, timeout,
                       script_text=script(folder, key, mode), x11_shm=False)
    print(key, mode, live.audit.playback_checks(folder, mode, "X3"))


def paired(base, key, root):
    folders = [base/key/mode for mode in live.MODES]
    for folder, mode in zip(folders, live.MODES, strict=True):
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder.resolve(), key, mode),
                "Expected terminal playback script with all observation points")
    events, proof = live.paired(key, *folders, root/KEYS[key]/"scene-memory.bin", checkpoints=screens(key))
    require(proof["module"].upper() == origin.rx.MODULE and proof["samples"] == SCENES[KEYS[key]][0] and
            proof["images"] == len(screens(key)), "Unexpected module, observations or image count")
    require(live.digest(folders[0]/"ports.csv") == live.digest(folders[1]/"ports.csv"),
            "Mode-dependent transfer observations")
    return events


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for option in ("base", "emulator", "movie", "image", "firmware"):
        parser.add_argument("--"+option, type=Path, required=True)
    parser.add_argument("--key", choices=KEYS, required=True)
    parser.add_argument("--mode", choices=live.MODES, required=True)
    parser.add_argument("--timeout", type=int, default=2700)
    collect(**vars(parser.parse_args()))


if __name__ == "__main__":
    main()
