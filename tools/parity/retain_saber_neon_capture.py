"""Retain consecutive X3 Saber Neon free-flight windows, stopping before native floor clipping."""
import argparse
import csv
import hashlib
import json
from pathlib import Path


def retain(root):
    def digest(path):
        return hashlib.sha256(path.read_bytes()).hexdigest()

    raw = root / "saber-neon.csv"
    with raw.open(encoding="utf-8") as stream:
        rows = list(csv.DictReader(stream))
    manifest = json.loads((root / "manifest.json").read_text())
    if manifest["romSha1"] != "B226F7EC59283B05C1E276E2F433893F45027CAC" or manifest["core"] != "BSNESv115+":
        raise ValueError("Unsupported Saber Neon capture")
    selected, windows = [], {}
    for name in dict.fromkeys(row["case"] for row in rows):
        case = [row for row in rows if row["case"] == name]
        window = []
        for index, row in enumerate(case):
            tick = int(row["step"])
            if tick < 23 or tick > 44:
                continue
            if row["lag"] != "0":
                raise ValueError("A lag update needs separate input/simulation accounting")
            previous = case[index - 1]
            if tick >= 26 and (int(row["x"]) - int(previous["x"]) != int(row["vx"]) or
                               int(row["y"]) - int(previous["y"]) != -int(row["vy"])):
                # Collision resolution precedes publishing the next floor bit.
                if not int(case[index + 1]["contacts"]) & 4:
                    raise ValueError("Unexplained non-ballistic source update: " + name)
                break
            window.append(row)
        if len(window) < 14:
            raise ValueError("Insufficient free-flight window: " + name)
        windows[name] = dict(first=23, last=int(window[-1]["step"]), rows=len(window))
        selected.extend(window)
    output = Path("XSharp.Tests/Fixtures/Armor/x3-saber-neon.csv")
    with output.open("w", encoding="utf-8", newline="") as stream:
        writer = csv.DictWriter(stream, fieldnames=selected[0].keys(), lineterminator="\n")
        writer.writeheader()
        writer.writerows(selected)
    report = dict(schema=1, game="X3", core=manifest["core"], romSha1=manifest["romSha1"],
        rows=len(selected), cases=len(windows), windows=windows, rawTraceSha256=digest(raw),
        traceSha256=digest(output), scriptSha256=digest(root / "capture.lua"),
        initialStateSha256=digest(root / "source.State"), preparedStateSha256=digest(root / "saber-ready.State"),
        method="Normally initialized intro; pad walking to headroom, boots-only08 and saber inventory preparation; charge/release/retire by pad. Horizontal/upward active dash and recovery, Jump offsets -2..4. No motion, contact, charge, camera or palette writes.",
        scope="Request and consecutive free-flight updates only. Each window ends before native floor clipping, or at44. Position translation is allowed; landing geometry, hurt, rendered parity and all-level parity are separate.")
    output.with_name("x3-saber-neon-capture.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(f"Retained {len(selected)} rows in {len(windows)} Saber Neon windows")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--capture", type=Path, required=True)
    retain(parser.parse_args().capture)
