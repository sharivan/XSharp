"""ENG-20261229-05. Private complete Moth entrance controls, with weapon and worker hooks."""
import argparse
import csv
from pathlib import Path

from linux_movie_audit import require
import linux_x2_moth_entry as entry

live = entry.live
DEST = live.DEST / "p01-moth-workers"
END = {"MN": 917, "MB": 797}
WORKERS = (0x819D, 0x8156, 0x8157, 0xB28B, 0xAD38, 0xAE88)
WEAPON = (0x089428, 0x08946D, 0x089470, 0x08BF0B, 0x08BF0D, 0x08BF0F, 0x08BF17,
          0x08BF5E, 0x08BF70, 0x08BF8E, 0x08BF9D)
SITES = entry.SITES + WORKERS + WEAPON
for key, end in END.items():
    game, title, _ = live.MOVIES[key]
    live.MOVIES[key+"ALL"] = game, title, ((1, end),)
    live.SITES[key+"ALL"] = SITES


def screens(key):
    end = END[key]
    choices = (496, 497, 501, 525, 549, 600, 676, 699, 720, 763, 782, 796, 797, 890, 910, end-1, end)
    return entry.SCREENS + tuple(dict.fromkeys(i for i in choices if entry.END < i <= end))


def script(folder, key, mode):
    text = entry.script(folder, key+"ALL", mode, screens=screens(key))
    return live.audit.through_last_input(text)


def collect(base, key, mode, emulator, movie, image, firmware, timeout):
    folder = base.resolve()/key/mode
    require(not any((p/".git").exists() for p in (folder, *folder.parents)) and not folder.exists(),
            "Use a new private folder outside Git")
    ref = live.reference(key)
    require(ref["inputs"] == END[key] and live.digest(movie).upper() == ref["movie_sha256"].upper() and
            live.audit.inspect(movie, image, firmware) == ("X2", END[key]), "Wrong image, firmware or movie")
    folder.parent.mkdir(parents=True, exist_ok=True, mode=0o700)
    live.audit.capture(folder, emulator, movie, image, firmware, "X2", mode, timeout,
                       script_text=script(folder, key, mode), x11_shm=False)
    print(key, mode, live.audit.playback_checks(folder, mode, "X2"))


def writes(folder, key):
    with (folder/"ports.csv").open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == entry.WRITTEN, "Changed port trace")
        rows = [{k: int(v) for k, v in row.items()} for row in reader]
    require(rows and rows[0]["bus"] == rows[0]["frame"] == 0 and rows[-1]["frame"] == END[key] and
            all(a["frame"] <= b["frame"] <= END[key] and a["cycles"] < b["cycles"] and
                0 <= b["value"] < 256 and b["bus"] for a, b in zip(rows, rows[1:])),
            "Truncated or reordered full Moth trace")
    return rows


def paired(base, root, key):
    """Check both modes against the independent low-WRAM stream and recorded firmware."""
    folders = [base/key/mode for mode in live.MODES]
    for folder, mode in zip(folders, live.MODES, strict=True):
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder.resolve(), key, mode),
                "Changed hooks, mode or read-only check")
    previous = root/Path(live.MOVIES[key][1]).stem/"scene-memory.bin"
    events, proof = live.paired(key+"ALL", *folders, previous, checkpoints=screens(key))
    normal, paused = [writes(folder, key) for folder in folders]
    require(normal == paused, "DMA and task writes disagree")
    require(len(events) == proof["callbacks"] and proof["samples"] == END[key]+1, "Missing final sample")
    return events, proof


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("base", "emulator", "movie", "image", "firmware"):
        parser.add_argument("--"+name, type=Path, required=True)
    parser.add_argument("--key", choices=END, required=True)
    parser.add_argument("--mode", choices=live.MODES, required=True)
    parser.add_argument("--timeout", type=int, default=2400)
    collect(**vars(parser.parse_args()))


if __name__ == "__main__":
    main()
