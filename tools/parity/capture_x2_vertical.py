"""Capture X2 USA jump/free-fall WRAM traces using a local Snes9x libretro core, without devices."""

import argparse
import csv
import hashlib
import json
from pathlib import Path
from libretro_snes import HeadlessSnes


ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
COLUMNS = "frame jump x y vx vy gravity state substate".split()


def sample(core, frame, held):
    return dict(zip(COLUMNS, (frame, int(held), core.read(0x9DC, 3), core.read(0x9DF, 3),
        core.read(0x9F2, 2, True), core.read(0x9F4, 2, True), core.read(0x9F6), core.read(0x9DA), core.read(0x9DB))))


def capture(rom_path, core_path, output):
    raw = rom_path.read_bytes()
    rom = raw[512:] if len(raw) % 0x8000 == 512 else raw
    sha1 = hashlib.sha1(rom).hexdigest().upper()
    if sha1 != ROM_SHA1:
        raise ValueError("Unsupported revision: this experiment requires the documented X2 USA ROM.")
    if output.exists() and any(output.iterdir()):
        raise ValueError("Choose an absent or empty output directory.")
    with HeadlessSnes(core_path, rom_path, rom) as core:
        # Natural title/menu/intro progression, then walk away from the nearby enemy and release all inputs.
        for frame in range(2300):
            buttons = {3} if frame < 1200 and frame % 120 == 20 else set()
            if 2000 <= frame < 2230:
                buttons = {6}
            core.run(buttons)
        initial = sample(core, -1, False)
        expected = dict(x=1009876, y=167842, vx=0, vy=0, state=0, substate=2)
        if any(initial[key] != value for key, value in expected.items()):
            raise RuntimeError(f"Unexpected starting scene; refuse to certify traces: {initial}")
        state = core.snapshot()
        traces = {}
        cases = {}
        for held in (1, 2, 3, 8, 22, 60):
            core.restore(state)
            rows = [sample(core, -1, False)]
            for frame in range(48):
                core.run({0} if frame < held else ())
                rows.append(sample(core, frame, frame < held))
            # Observed velocity/position relation bounds the unobstructed prefix, independently of the C# model.
            last = 0
            if rows[1]["state"] != 6 or rows[1]["substate"] != 0 or rows[1]["y"] != initial["y"]:
                raise RuntimeError("Ground-jump preparation did not match the expected original substate.")
            for index in range(2, len(rows)):
                row, previous = rows[index], rows[index - 1]
                if row["state"] not in (6, 8) or row["y"] - previous["y"] != -row["vy"]:
                    break
                last = row["frame"]
            name = f"jump-{held:02d}.csv"
            traces[name] = rows
            cases[name] = {"held_frames": held, "first_free_frame": 0, "last_free_frame": last}

        # Controlled fall: relocate only this private emulator's player, with no ROM or disk-state modification.
        core.restore(state)
        for address, value, size in ((0x9DF, 200 * 256, 3), (0x9F4, 0, 2), (0x9F6, 64, 1), (0x9DA, 8, 1), (0x9DB, 2, 1)):
            core.write(address, value, size)
        # Existing ground-contact flags cause a landing transition; settle until the real falling substate starts.
        for settle in range(20):
            if core.read(0x9DA) == 8 and core.read(0x9DB) == 0:
                break
            core.run()
        else:
            raise RuntimeError("Controlled fall did not reach its initialization substate.")
        rows = [sample(core, -1, False)]
        for frame in range(65):
            core.run()
            row = sample(core, frame, False)
            if row["state"] != 8 or row["y"] - rows[-1]["y"] != -row["vy"]:
                raise RuntimeError(f"Controlled free fall was interrupted at frame {frame}.")
            rows.append(row)
        traces["fall.csv"] = rows
        cases["fall.csv"] = {"first_free_frame": 0, "last_free_frame": 64, "settle_frames": settle}

        output.mkdir(parents=True, exist_ok=True)
        hashes = {}
        for name, rows in traces.items():
            with (output / name).open("w", newline="", encoding="utf-8") as stream:
                writer = csv.DictWriter(stream, fieldnames=COLUMNS, lineterminator="\n")
                writer.writeheader()
                writer.writerows(rows)
            hashes[name] = hashlib.sha256((output / name).read_bytes()).hexdigest().upper()
        metadata = dict(schema=1, rom_sha1=sha1, core_sha256=hashlib.sha256(core_path.read_bytes()).hexdigest().upper(),
            core=core.name, version=core.version, boot_frames=2300, initial=initial,
            snapshot_sha256=hashlib.sha256(state).hexdigest().upper(),
            y_convention="original positive velocity upward; positions use 8 fractional bits",
            cases=cases, files_sha256=hashes)
        (output / "capture.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
        print(json.dumps(metadata, indent=2))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--core", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    capture(args.rom, args.core, args.output)
