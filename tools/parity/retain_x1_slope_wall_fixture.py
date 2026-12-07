"""Retain the reported Penguin slope/wall terrain and a pre-contact engine state."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[2]
MOVIE_SHA256 = "6F43077F10F15350C34F83BD5317AC7FFEBCE5FFE6F89A574383750D3C814655"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--movie", type=Path, required=True)
    parser.add_argument("--trace", type=Path, required=True)
    args = parser.parse_args()
    assert hashlib.sha256(args.movie.read_bytes()).hexdigest().upper() == MOVIE_SHA256
    rows = list(csv.DictReader(args.trace.open(encoding="utf-8-sig")))
    assert len(rows) == 1212 and [int(r["frame"]) for r in rows] == list(range(1212))
    assert rows[130]["state"] == "WALK" and rows[130]["input"] == "1"
    level = ROOT / "XSharpDemo/Assets/Levels/Penguin.xlevel"
    with zipfile.ZipFile(level) as archive:
        layout = json.loads(archive.read("layouts/layouts.json"))[0]
        scenes = {v["id"]: v for v in json.loads(archive.read("scenes/scenes.json"))}
        blocks = {v["id"]: v for v in json.loads(archive.read("blocks/blocks.json"))}
        maps = {v["id"]: v for v in json.loads(archive.read("tilemaps/ForegroundTilemap.json"))["maps"]}
    cells = []
    for y in range(832, 1024, 16):
        for x in range(4480, 4672, 16):
            scene = scenes[layout["scenes"][y // 256][x // 256]]
            block = blocks[scene["blocks"][y % 256 // 32][x % 256 // 32]]
            material = maps[block["maps"][y % 32 // 16][x % 32 // 16]]["collision"]
            if material:
                cells.append([x - 4480, y - 832, material])
    value = dict(schema=1, scope="Reported XSharp engine regression, not an original-game golden trace",
                 movieSha256=MOVIE_SHA256, levelSha256=hashlib.sha256(level.read_bytes()).hexdigest().upper(),
                 profile="x1-strict", translation=[4480, 832], initialMovieFrame=130,
                 rawFixedBits=16, initialState={key: int(rows[130][key]) for key in ("x", "y", "vx", "vy")}, cells=cells)
    output = ROOT / "docs/parity/x1-left-slope-wall/fixture.json"
    output.write_text(json.dumps(value, indent=2) + "\n", encoding="utf-8")
    print("Retained the reported terrain and frame130 walking state without embedding the complete engine snapshot.")


if __name__ == "__main__":
    main()
