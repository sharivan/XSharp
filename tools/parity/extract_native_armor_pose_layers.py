"""Replace reviewed special-pose artwork with independently validated native layers.

Consumes existing CPU-labelled PPU captures; never launches an emulator. Every
layer must match its own ROM assembly in consecutive OAM entries. Missing layers
remain authored fallbacks and are explicitly listed in the receipt.
"""
import argparse
import csv
import hashlib
import json
from pathlib import Path

from extract_player_armor_pose_map import REVISIONS, load_atlas, native_pixels
from extract_x3_barrier import png

ROLES = ["blue", "helmet", "arms", "legs", "body"]


def extract(repo, game, rom, captures):
    if hashlib.sha1(rom).hexdigest().upper() != REVISIONS[game]:
        raise ValueError("Unsupported ROM revision")
    found = {}
    verified_composites = 0
    for folder in captures:
        for row in csv.DictReader((folder / "player-armor-poses.csv").open()):
            sheet, image, armor = (int(row[k]) for k in ("sheet", "image", "armor"))
            upward = sheet in (0x33, 0x34)
            if not (sheet in (0, 24) and 82 <= image <= 98 or
                    game == "X3" and upward and 22 <= image <= 28):
                continue
            if int(row["attributes"]) != 0x62:
                raise ValueError("Expected the retained right-facing player draw")
            layers = [("helmet" if armor & 1 else "blue", sheet)]
            layers += [(role, part_sheet) for role, bit, part_sheet in
                       zip(("arms", "body", "legs"), (2, 4, 8),
                           (0x35, 0x36, 0x37) if upward else (0x5D, 0x5E, 0x5F)) if armor & bit]
            for role, part_sheet in layers:
                native_row = dict(row, sheet=str(part_sheet))
                pixels, assemblies, hashes = native_pixels(rom, native_row, folder)
                key = (upward, image, role)
                if key in found:
                    if found[key][0] != pixels:
                        raise ValueError(f"Conflicting native layer {game} {key}")
                    continue
                found[key] = (pixels, dict(role=role, upward=upward, image=image,
                    captureDirectory=folder.name, capture=native_row,
                    assemblies=assemblies, ppuSha256=hashes))
            composite = {}
            selected = dict(layers)
            for role in ROLES:
                if role in selected:
                    composite.update(found[upward, image, role][0])
            expected, _, _ = native_pixels(rom, row, folder, include_player_parts=True)
            if composite != expected:
                raise ValueError(f"Layer priority differs from native OAM: {row['name']}")
            verified_composites += 1
    if not found:
        raise ValueError("No reviewed special-pose layers")
    # Encode Player.PALETTE indices rather than baking temporary charge flashes.
    palette = {index: bytes(color) for color, index in load_atlas(repo)[3].items()}
    width, height = 17 * 64, (10 if game == "X3" else 5) * 64
    rgba, frames = bytearray(width * height * 4), []
    for (upward, image, role), (pixels, evidence) in sorted(found.items()):
        left = (image - (22 if upward else 82)) * 64
        top = (ROLES.index(role) + (5 if upward else 0)) * 64
        for (x, y), index in pixels.items():
            if not (-32 <= x < 32 and -32 <= y < 32):
                raise ValueError("Native layer exceeds its canvas")
            at = ((top + y + 32) * width + left + x + 32) * 4
            # Native X3 swaps the two whites relative to Player.PALETTE. Keep
            # their color identities through the engine's indexed charge fades.
            mapped = {1: 13, 13: 1}.get(index, index) if game == "X3" else index
            rgba[at:at + 4] = palette[mapped]
        frames.append(dict(evidence, sourceBox=[left, top, 64, 64], pivot=[32, 32],
                           opaquePixels=len(pixels)))
    expected = [(up, image, role) for up, images in
                [(False, range(82, 99))] + ([(True, range(22, 29))] if game == "X3" else [])
                for image in images for role in ROLES]
    encoded = png(width, height, rgba)
    receipt = dict(schema=1, game=game, romSha1=REVISIONS[game],
        method="Individual ROM/OAM-validated layers; right-facing integer origin pivot32; X3 native white indices1/13 remapped to Player.PALETTE13/1.",
        verifiedComposites=verified_composites,
        atlasSha256=hashlib.sha256(encoded).hexdigest(), frames=frames,
        authoredFallbacks=[dict(upward=up, image=image, role=role)
                           for up, image, role in expected if (up, image, role) not in found])
    return encoded, receipt


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--rom-dir", type=Path, required=True)
    p.add_argument("--x2-capture", type=Path, action="append", required=True)
    p.add_argument("--x3-capture", type=Path, action="append", required=True)
    p.add_argument("--check", action="store_true")
    args = p.parse_args()
    repo = Path(__file__).resolve().parents[2]
    generated = ["// Generated by extract_native_armor_pose_layers.py; do not edit.",
                 "using XSharp.Engine.Content;", "using XSharp.Engine.Games;",
                 "using XSharp.Math.Fixed.Geometry;", "namespace XSharp.Engine.Players;",
                 "internal static class ExtractedArmorPoseLayers", "{",
                 "    internal readonly record struct Entry(OriginalGame Game, bool Upward, byte Image, ArmorParts Part, Box Source);",
                 "    internal static readonly Entry[] Frames =", "    ["]
    outputs = []
    parts = dict(blue="None", helmet="Helmet", arms="Arms", legs="Legs", body="Body")
    for game, name, folders in [("X2", "BestGame.mmx", args.x2_capture),
                                ("X3", "ZeroIsJegue.mmx", args.x3_capture)]:
        encoded, receipt = extract(repo, game, (args.rom_dir / name).read_bytes(), folders)
        outputs += [(repo / f"XSharp/Assets/Sprites/X/{game}NativeArmorPoses.png", encoded),
                    (repo / f"docs/parity/armor-poses/{game.lower()}-native-layers.json",
                     (json.dumps(receipt, indent=2) + "\n").encode())]
        for f in receipt["frames"]:
            left, top, w, h = f["sourceBox"]
            generated.append(f"        new(OriginalGame.{game}, {str(f['upward']).lower()}, {f['image']}, ArmorParts.{parts[f['role']]}, new({left + 32}, {top + 32}, {left}, {top}, {w}, {h})),")
        print(game, len(receipt["frames"]), "native layers;", len(receipt["authoredFallbacks"]), "authored fallbacks")
    generated += ["    ];", "}", ""]
    outputs.append((repo / "XSharp/Engine/Players/ExtractedArmorPoseLayers.g.cs", "\n".join(generated).encode()))
    for path, data in outputs:
        if args.check:
            if path.read_bytes() != data:
                raise ValueError("Stale output: " + str(path))
        else:
            path.write_bytes(data)


if __name__ == "__main__":
    main()
