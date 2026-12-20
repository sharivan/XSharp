"""Create a temporary Penguin-derived package exercising declarative music, Lua and ambient_generic.

Usage: python tools/Create-ScriptingSmokeLevel.py INPUT.xlevel OUTPUT.xlevel
The input is preserved; no ROM or extracted audio is copied into the fixture.
"""
import argparse
import json
from pathlib import Path
from zipfile import ZipFile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    if args.input.resolve() == args.output.resolve():
        parser.error("The output must differ from the input.")
    with ZipFile(args.input) as source:
        scripts = json.loads(source.read("scripts/scripts.json")) if "scripts/scripts.json" in source.namelist() else []
        if any(item["id"] == "package/test" for item in scripts):
            parser.error("The input already contains the smoke fixture script.")
        with ZipFile(args.output, "w") as target:
            for entry in source.infolist():
                if entry.filename == "scripts/scripts.json":
                    continue
                data = source.read(entry)
                if entry.filename == "entities/entities.json":
                    entities = json.loads(data)
                    entities.extend([
                        {"ClassName": "ambient_generic", "Properties": {
                            "targetname": "$audio.smoke", "name": "smoke.track",
                            "file": "OST/X1/12 - Chill Penguin.mp3", "startSilent": True,
                            "stopTime": 83, "loopTime": 50.152}},
                        {"ClassName": "logic_timer", "Properties": {
                            "targetname": "$timer.smoke", "StartDisabled": True,
                            "RefireTime": 0.1, "UpDown": True}},
                        {"ClassName": "logic_script", "Properties": {
                            "script": "package/test", "targetname": "$package.smoke"}},
                    ])
                    data = json.dumps(entities, separators=(",", ":")).encode("utf-8")
                target.writestr(entry, data)
            scripts.extend([
                {"id": "package/test", "language": "lua", "source":
                 "local n=0; function Think() n=n+1 end; function Value() return n end"}
            ])
            target.writestr("scripts/scripts.json", json.dumps(scripts))
    print(args.output.resolve())


if __name__ == "__main__":
    main()
