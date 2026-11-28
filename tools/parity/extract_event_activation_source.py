"""Pin trilogy camera streaming and reviewed event retirement/approach branches."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OUTPUT = ROOT / "docs/parity/event-activation-source.json"
PROFILES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", [
        (0x00DC61, 0x00DCF1, "Camera streaming: horizontal 32-pixel entering column; vertical 10 columns and 32-pixel strip."),
        (0x82806E, 0x82808F, "Actor retirement rectangle: unsigned x-camera+64 <384 and y-camera+64 <352."),
        (0x828387, 0x8283A3, "8387 clears pointed event byte then falls into8398;8398 alone removes actor without rearming event."),
        (0x82D9E8, 0x82DA25, "Gun Volt: death jumps8398; subtype bit80 skips camera retirement, otherwise outside bounds jumps8387."),
        (0x82DA2D, 0x82DA6D, "Gun Volt init: subtype bit80 bypasses rejection. Otherwise event X below player X jumps8387; equal X is admitted. Translate this into the existing SpawnOnlyOnDirection and KillOnOffscreen settings, not a packed flag or a new compound property."),
    ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x00DC50, 0x00DDB5, "Camera bands and event allocator: nonzero event byte skips allocation; success writes01 and stores event-record pointer at actor+0C."),
        (0x00DB36, 0x00DB67, "DB36 marks event87;DB4B clears pointed event byte;DB5C only clears actor routine/state/animation flags."),
        (0x29AE7B, 0x29AE84, "Aclanda low nibble selects body0 or linked head2; this is an internal part distinction, not an authored packed subtype."),
        (0x29AE93, 0x29AEAF, "Aclanda init copies high flag bits; facing bit40 is translated to FacesRight."),
        (0x29AF19, 0x29AF29, "Aclanda camera retirement uses DB4B, rearming the event."),
        (0x29B110, 0x29B151, "Aclanda body destruction emits debris/drop then calls DB5C, retaining the event byte and preventing reactivation."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x00DE3A, 0x00DED3, "Camera streaming shares X1/X2 entering-column and vertical-strip arithmetic; camera WRAM words match X2."),
    ]),
}


def extract(rom_root):
    result = {"scope": "Static source receipts, not whole-scene replay equivalence. Actor-specific policies remain individually reviewed.", "games": {}}
    for game, (name, expected, spans) in PROFILES.items():
        rom = (rom_root / name).read_bytes()
        if len(rom) % 32768 == 512:
            rom = rom[512:]
        if hashlib.sha1(rom).hexdigest().upper() != expected:
            raise ValueError("Unsupported ROM revision for " + game)
        ranges = []
        for start, end, meaning in spans:
            offset = ((start >> 16) & 127) * 32768 + (start & 32767)
            data = rom[offset:offset + end - start]
            if len(data) != end - start:
                raise ValueError("Truncated source range")
            ranges.append({"address": f"{start:06X}", "length": len(data), "sha256": hashlib.sha256(data).hexdigest().upper(), "bytes": data.hex().upper(), "interpretation": meaning})
        result["games"][game] = {"romSha1": expected, "ranges": ranges}
    return json.dumps(result, indent=2) + "\n"


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-root", type=Path, default=ROOT / "XSharp/Assets/ROMs")
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    text = extract(args.rom_root)
    if args.check:
        if not OUTPUT.exists() or OUTPUT.read_text() != text:
            raise SystemExit("Event activation source receipt is stale")
        print("Trilogy event activation source receipt matches pinned ROMs")
    else:
        OUTPUT.write_text(text, encoding="utf-8")
