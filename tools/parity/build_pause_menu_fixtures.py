"""Build immutable native display expectations from completed, hash-checked menu captures."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", choices=("X1", "X2", "X3"), required=True)
    parser.add_argument("--preview-capture", type=Path, required=True)
    parser.add_argument("--capture", type=Path, action="append", required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--label-prefix", default="", help="Restrict fixtures to one named probe")
    args = parser.parse_args()
    read_png = runpy.run_path(str(Path(__file__).resolve().parents[1] / "Compare-NativeSpritePixels.py"))["read_png"]
    x1 = args.game == "X1"
    x3 = args.game == "X3"
    count = 8 if x1 else 9 if x3 else 10
    previews = [(args.preview_capture / f"preview-{i}-CGRAM.bin").read_bytes() for i in range(count + 1)]
    cases, rom_sha1 = [], None
    for root in args.capture:
        metadata = json.loads((root / "manifest.json").read_text())
        if metadata["game"] != args.game or rom_sha1 is not None and metadata["romSha1"] != rom_sha1:
            raise ValueError("Mixed game or ROM revisions in menu fixtures")
        rom_sha1 = metadata["romSha1"]
        for file in sorted(root.glob("*-WRAM.bin")):
            label = file.name.removesuffix("-WRAM.bin")
            if not label.startswith(args.label_prefix):
                continue
            memory = file.read_bytes()
            if hashlib.sha256(memory).hexdigest().upper() != metadata["files"][file.name]:
                raise ValueError("WRAM capture checksum mismatch")
            if memory[0x1EC9 if x1 else 0x1ED9] != (4 if x1 else 2) or x3 and memory[0x1EDA] >= 6:
                continue
            cgram_path = root / f"{label}-CGRAM.bin"
            cgram = cgram_path.read_bytes()
            if hashlib.sha256(cgram).hexdigest().upper() != metadata["files"][cgram_path.name]:
                raise ValueError("Palette capture checksum mismatch")
            cursor = memory[0x1ED2] if x1 else memory[0x1EE2] // 2
            eligible = [i for i, palette in enumerate(previews) if palette == cgram]
            if not eligible:
                raise ValueError(f"Missing palette projection for {root.name}/{label}")
            preview = cursor if cursor in eligible else eligible[0]
            width, height, pixels = read_png(root / f"{label}.png")
            if (width, height) != (256, 224):
                raise ValueError("Expected native-sized framebuffer")
            bgra = bytes(channel for r, g, b, a in pixels for channel in (b, g, r, a))
            weapon_base, tank_base = (0x1F88, 0x1F83) if x1 else (0x1FBC, 0x1FB7) if x3 else (0x1FBB, 0x1FB6)
            view = dict(Health=memory[0xBCF if x1 else 0x9FF] & 127,
                        HealthCapacity=memory[0x1F9A if x1 else 0x1FD2 if x3 else 0x1FD1], Lives=memory[0x1F80 if x1 else 0x1FB4 if x3 else 0x1FB3],
                        ArmorMask=memory[0x1F99 if x1 else 0x1FD1 if x3 else 0x1FD0] & 15, Cursor=cursor, PreviewWeapon=preview,
                        WeaponEnergy=[memory[weapon_base + i * 2] & 31 if memory[weapon_base + i * 2] & 64 else -1 for i in range(count)],
                        TankEnergy=[memory[tank_base + i] & 15 if memory[tank_base + i] & 128 else -1 for i in range(4)])
            if x3:
                view["RideArmorMask"] = memory[0x1FD7] & 15
            elif not x1:
                view["ZeroPartsMask"] = sum(1 << part for part in range(3) if memory[0x1FD6 + part] & 128)
            cases.append(dict(Name=f"{root.name}/{label}", ExpectedBgraSha256=hashlib.sha256(bgra).hexdigest().upper(),
                              OriginalPngSha256=hashlib.sha256((root / f"{label}.png").read_bytes()).hexdigest().upper(), View=view))
    if not cases or len({case["Name"] for case in cases}) != len(cases):
        raise ValueError("Missing or duplicate native display cases")
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(dict(Schema=1, Game=args.game, RomSha1=rom_sha1,
        Scope="Original native display states. Does not establish transition, unpause or complete movie parity.", Cases=cases), indent=2) + "\n", encoding="utf-8")
    print(f"{args.game}: wrote {len(cases)} native display fixtures")


if __name__ == "__main__":
    main()
