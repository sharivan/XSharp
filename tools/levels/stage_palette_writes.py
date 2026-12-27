"""Check native map-palette writes and regenerate masks without exporting any color data."""

import argparse
from hashlib import sha1, sha256
from io import BytesIO
import json
import os
from pathlib import Path
from struct import pack, unpack_from
from zipfile import ZipFile


ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "XSharp/Engine/IO/StagePaletteWriteMasks.Generated.cs"
FIXTURE = ROOT / "docs/parity/stage-palette-retention/crossings.json"
# List directory, source bank, placement directory. All addresses are CPU addresses.
TABLES = {
    "X1": (0x86A260, 0x85, 0x8582C2),
    "X2": (0x069DD1, 0x05, 0x29D3D1),
    "X3": (0x06A172, 0x0C, 0x3CCE4B),
}
VARIANTS = {("X1", 4): "shotgun_ice", ("X1", 6): "storm_tornado"}


def games():
    return json.loads((ROOT / "tools/levels/native-levels.json").read_text(encoding="utf-8"))["games"]


def rom_path(game, profile):
    return Path(os.environ.get(f"XSHARP_TEST_ROM_{game}", ROOT / "XSharp/Assets/ROMs" / profile["rom"]))


def label(address):
    return f"{address >> 16:02X}:{address & 0xFFFF:04X}"


def offset(address):
    if not address & 0x8000:
        raise ValueError(f"Unmapped LoROM address {label(address)}")
    return ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF)


def word(image, address):
    return unpack_from("<H", image, offset(address))[0]


def palette_program(image, game, stage, palette, alternate):
    root, bank, _ = TABLES[game]
    # The X2 and X3 entry points branch past the X1 inventory test.
    extra = 5 if alternate and (game, stage) in VARIANTS else 0
    selector = root + word(image, root + 2 * stage) + 2 * (palette + extra)
    program = root + word(image, selector)
    cursor = program
    rows = 0
    writes = []
    while (source := word(image, cursor)) != 0xFFFF:
        index = image[offset(cursor + 2)]
        if index >= 128 or index % 16 or not 0x8000 <= source <= 0xFFE0:
            raise ValueError(f"Invalid row transfer at {label(cursor)}")
        rows |= 1 << (index // 16)
        writes.append({"row": index // 16, "source": label(bank << 16 | source)})
        cursor += 3
    return {"game": game, "stage": stage, "palette": palette, "alternate": alternate,
            "selectorWord": label(selector), "program": label(program), "rows": rows, "writes": writes}


def apply_program(image, program, incoming):
    # Write in list order. X2 stage $0B selector two writes row two twice.
    result = list(incoming)
    for write in program["writes"]:
        source = int(write["source"].replace(":", ""), 16)
        start = 16 * write["row"]
        for i, color in enumerate(unpack_from("<16H", image, offset(source))):
            # Project BGR555 to the package's packed RGBA, including its transparent row starts.
            result[start + i] = (0 if not i else 0xFF000000 | ((color & 31) << 3)
                                 | ((color & 0x3E0) << 6) | ((color & 0x7C00) << 9))
    return tuple(result)


def map_palette(package, alternate):
    values = []
    for layer in ("Foreground", "Background"):
        name = layer + "Palette" + ("Alternate" if alternate else "")
        data = json.loads(package.read(f"palettes/{name}.json"))
        if data["name"] != name or len(data["colors"]) < 128:
            raise ValueError(f"Invalid palette {name}")
        values.append(tuple(int(c.removeprefix("#"), 16) for c in data["colors"][:128]))
    if values[0] != values[1]:
        raise ValueError("Foreground and background palette rows disagree")
    return values[0]


def bindings(package, game, stage):
    weapon = VARIANTS.get((game, stage))
    variant = "layouts/palette-variant.json"
    if weapon:
        if json.loads(package.read(variant)) != {"weapon": weapon, "foreground": "ForegroundPaletteAlternate",
                                               "background": "BackgroundPaletteAlternate"}:
            raise ValueError(f"Wrong inventory palette binding in {game}/{stage:02}")
    elif variant in package.namelist():
        raise ValueError(f"Unexpected inventory palette binding in {game}/{stage:02}")

    cache = {}
    palettes = {}
    pairs = {}
    for state in json.loads(package.read("resources/index.json")):
        path = state["path"]
        for alternate in ((False, True) if weapon else (False,)):
            key = state["palette"], alternate
            if (path, alternate) not in cache:
                if path is None:
                    cache[path, alternate] = map_palette(package, alternate)
                else:
                    with ZipFile(BytesIO(package.read(path))) as snapshot:
                        cache[path, alternate] = map_palette(snapshot, alternate)
            current = cache[path, alternate]
            if current != palettes.setdefault(key, current):
                raise ValueError(f"Tile-dependent palette in {game}/{stage:02}, selector {key}")
            pairs.setdefault(key, set()).add((state["objectTile"], state["backgroundTile"]))
    return palettes, pairs


def markers(image, package, game, stage):
    # Verify the original seven-byte records and recover their bus addresses using
    # the exported stream order. Bit 15 ends each column. See native-placements.
    directory = TABLES[game][2]
    cursor = (directory & 0xFF0000) | word(image, directory + 2 * stage)
    column_end = True
    for index, event in enumerate(json.loads(package.read("events/native.json"))):
        if column_end:
            cursor += 1
        header, y, kind, parameter, position = unpack_from("<BHBBH", image, offset(cursor))
        if (index, header & 3, kind, parameter, position & 0x1FFF, y) != tuple(
                event[k] for k in ("index", "type", "id", "subtype", "x", "y")):
            raise ValueError(f"Event mismatch at {label(cursor)}")
        if header & 3 == 2 and kind in (0x17, 0x1A):
            yield event, label(cursor)
        column_end = position & 0x8000
        cursor += 7


def digest(colors):
    return sha256(pack("<128I", *colors)).hexdigest()


def measure(game, profile, image):
    if len(image) % 0x8000 == 512:
        image = image[512:]
    if sha1(image).hexdigest() != profile["sha1"].lower():
        raise ValueError(f"Unsupported {game} revision")

    selectors, cases = [], []
    for stage in range(profile["stages"]):
        path = ROOT / f"XSharp.LevelSandbox/Assets/Levels/{game}/{stage:02}.xlevel"
        with ZipFile(path) as package:
            level = json.loads(package.read("level.json"))
            if (level["game"], level["stageId"], level["sourceSha1"]) != (game, stage, profile["sha1"]):
                raise ValueError(f"Unsupported package identity in {game}/{stage:02}")
            palettes, pairs = bindings(package, game, stage)
            events = list(markers(image, package, game, stage))

        programs = {}
        for key, colors in sorted(palettes.items()):
            program = palette_program(image, game, stage, *key)
            # Substituting target package rows is valid only if the final CPU writes
            # agree for every selector, including selectors without a placed line.
            if apply_program(image, program, colors) != colors:
                raise ValueError(f"Written rows disagree in {game}/{stage:02}, selector {key}")
            selectors.append(program)
            programs[key] = program

        for event, address in events:
            axis = "X" if event["id"] == 0x17 else "Y"
            at = event[axis.lower()]
            left, right = event["subtype"] >> 4, event["subtype"] & 15
            for alternate in ((False, True) if (game, stage) in VARIANTS else (False,)):
                for direction, old, new, before, after in (
                        ("R", right, left, at, at - 1), ("F", left, right, at - 1, at)):
                    obj, bg = min(pairs[old, alternate] & pairs[new, alternate])
                    program = programs[new, alternate]
                    incoming = palettes[old, alternate]
                    result = apply_program(image, program, incoming)
                    cases.append({
                        "id": f"{game}-{stage:02X}-{event['index']:03}-{direction}{int(alternate)}",
                        "game": game, "stage": stage, "eventIndex": event["index"], "eventAddress": address,
                        "x": event["x"], "y": event["y"], "axis": axis, "axisBefore": before, "axisAfter": after,
                        "objectTile": obj, "backgroundTile": bg, "fromPalette": old, "toPalette": new,
                        "alternate": alternate, "rows": program["rows"], "beforeSha256": digest(incoming),
                        "nativeSha256": digest(result), "packageSha256": digest(palettes[new, alternate]),
                    })
    return selectors, cases


def render_source(data):
    guards = "\n".join(
        f'        OriginalGame.{game} => string.Equals(sourceSha1, "{revision.upper()}", StringComparison.OrdinalIgnoreCase),'
        for game, revision in data["revisions"].items())
    masks = {(s["game"], s["stage"], s["palette"], s["alternate"]): s["rows"] for s in data["selectors"]}
    entries = []
    for (game, stage, palette, alternate), rows in masks.items():
        if alternate:
            continue
        value = f"0x{rows:02X}"
        if (game, stage, palette, True) in masks:
            value = f"alternate ? 0x{masks[game, stage, palette, True]:02X} : {value}"
        entries.append(f"            (OriginalGame.{game}, {stage}, {palette}) => {value},")
    return f"""// Generated by tools/levels/stage_palette_writes.py. See docs/parity/stage-palette-retention.
using System;
using XSharp.Engine.Content;

namespace XSharp.Engine.IO;

internal static class StagePaletteWriteMasks
{{
    internal static bool IsSupported(OriginalGame game, string sourceSha1) => game switch
    {{
{guards}
        _ => false
    }};

    // Each bit selects one 16-entry map palette row. An empty list is a valid zero mask.
    internal static bool TryGet(OriginalGame game, int stage, int selector, bool alternate, out byte rows)
    {{
        int mask = (game, stage, selector) switch
        {{
{chr(10).join(entries)}
            _ => -1
        }};

        rows = mask < 0 ? (byte)0 : (byte)mask;
        return mask >= 0;
    }}
}}
"""


def generate():
    data = {"schemaVersion": 1, "revisions": {}, "selectors": [], "cases": []}
    for game, profile in games().items():
        selectors, cases = measure(game, profile, rom_path(game, profile).read_bytes())
        data["revisions"][game] = profile["sha1"].lower()
        data["selectors"].extend(selectors)
        data["cases"].extend(cases)

    # Keep one selector or directed crossing per line for review.
    lines = ['{', '  "schemaVersion": 1,', '  "revisions": ' + json.dumps(data["revisions"]) + ',']
    for name in ("selectors", "cases"):
        lines.append(f'  "{name}": [')
        lines.append(",\n".join("    " + json.dumps(item) for item in data[name]))
        lines.append("  ]" + ("," if name == "selectors" else ""))
    return {SOURCE: render_source(data), FIXTURE: "\n".join(lines) + "\n}\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the mask table and comparison receipts")
    args = parser.parse_args()
    for filename, generated in generate().items():
        if args.write:
            filename.parent.mkdir(exist_ok=True, parents=True)
            filename.write_text(generated, encoding="utf-8", newline="\n")
        elif filename.read_text(encoding="utf-8") != generated:
            raise SystemExit(f"Regenerate {filename} with --write")
