"""Audit regenerated assets against the pre-fix Git revision, without ROMs/devices."""
import argparse
import copy
import io
import json
from pathlib import Path
import subprocess
import zipfile


def documents(archive):
    return {name: json.loads(archive.read(name).decode("utf-8-sig"))
            for name in archive.namelist() if name.endswith(".json")}


def selectors(entries):
    return {(item["objectTile"], item["backgroundTile"], item["palette"]): item["path"]
            for item in entries["resources/index.json"]}


def graphics(archive, entries, path):
    if path is None:
        return entries
    with zipfile.ZipFile(io.BytesIO(archive.read(path))) as snapshot:
        return documents(snapshot)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--baseline", default="ce8cdcc")
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[1]
    paths = [root / "XSharpDemo/Assets/Levels/Penguin.xlevel"]
    paths += sorted((root / "XSharp.LevelSandbox/Assets/Levels").rglob("*.xlevel"))
    report = {"baseline": args.baseline, "packages": 0, "logicalStates": 0,
              "distinctGraphics": 0, "mapRecords": 0, "changedMaps": 0,
              "unchangedGeometryEventsCheckpointsTilesAndPalettes": True}
    for path in paths:
        relative = path.relative_to(root).as_posix()
        previous = subprocess.check_output(["git", "show", f"{args.baseline}:{relative}"], cwd=root)
        with zipfile.ZipFile(io.BytesIO(previous)) as old, zipfile.ZipFile(path) as new:
            before, after = documents(old), documents(new)
            for name in before:
                if not name.startswith(("tilemaps/", "resources/")):
                    assert before[name] == after[name], (relative, name, "unrelated data changed")
            original, corrected = selectors(before), selectors(after)
            assert original.keys() == corrected.keys(), (relative, "selector coverage changed")
            pairs = {(None, None)} | {(original[key], corrected[key]) for key in original}
            for old_path, new_path in pairs:
                old_graphics = graphics(old, before, old_path)
                new_graphics = graphics(new, after, new_path)
                for name, definition in old_graphics.items():
                    if name.startswith(("tilesets/", "palettes/")):
                        assert definition == new_graphics[name], (relative, name, "pixel/palette change")
                    elif name.startswith("tilemaps/"):
                        expected = copy.deepcopy(definition)
                        for map_record in expected["maps"]:
                            cells = map_record["cells"]
                            if cells[0][1] != cells[1][0]:
                                report["changedMaps"] += 1
                            cells[0][1], cells[1][0] = cells[1][0], cells[0][1]
                            report["mapRecords"] += 1
                        assert expected == new_graphics[name], (relative, name, "unexpected map change")
                report["distinctGraphics"] += 1
            report["logicalStates"] += len(original)
            report["packages"] += 1
    assert report["packages"] == 42 and report["logicalStates"] == 1722, report
    assert report["changedMaps"] > 0, report
    text = json.dumps(report, indent=2) + "\n"
    if args.output:
        args.output.write_text(text, encoding="utf-8")
    print(text, end="")


if __name__ == "__main__":
    main()
