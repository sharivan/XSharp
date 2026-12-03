"""Extract X2 capsule messages, native BG3 font/palette and window/text source."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
MESSAGE_IDS = (0x0B, 0x0C, 0x0D, 0x0E, 0x19)
ARGUMENTS = {0x80: 0, 0x81: 0, 0x82: 0, 0x86: 1, 0x87: 1, 0x88: 1, 0x89: 2, 0x8A: 0}


def extract(path):
    rom = path.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X2 ROM revision")

    def read(address, size):
        offset = (address >> 16 & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + size]
        if len(data) != size:
            raise ValueError("Truncated X2 dialogue source")
        return data

    def word(address):
        return int.from_bytes(read(address, 2), "little")

    wrapper = 0x800000 | word(0x80F653 + 0x2A * 2)
    if wrapper != 0x80F7A9 or read(wrapper, 5) != bytes.fromhex("220FE50260"):
        raise ValueError("Unreviewed X2 scene-pool window dispatcher")
    messages, scripts = [], []
    for mid in MESSAGE_IDS:
        pointer = start = 0x270000 | word(0x27D800 + mid * 2)
        commands = []
        while pointer - start < 1024:
            opcode = read(pointer, 1)[0]
            argc = 0 if opcode < 128 or opcode >= 192 else ARGUMENTS.get(opcode)
            if argc is None:
                raise ValueError(f"Unreviewed X2 capsule text opcode {opcode:02X}")
            if opcode >= 128:
                commands.append(dict(offset=pointer-start, opcode=opcode, operands=list(read(pointer + 1, argc))))
            pointer += 1 + argc
            if opcode == 0x82:
                break
        else:
            raise ValueError("Unterminated X2 dialogue")
        raw = read(start, pointer-start); digest = hashlib.sha256(raw).hexdigest().upper()
        messages.append(dict(Id=mid, Address=f"{start:06X}", Program=raw.hex().upper(), Sha256=digest))
        scripts.append(dict(message=mid, address=f"{start:06X}", length=len(raw), sha256=digest, commands=commands))
    font_transfer = 0x860000 | word(0x869664 + 14)
    palette_transfer = 0x860000 | word(0x86817A + 0x11C)
    if read(font_transfer, 8) != bytes.fromhex("00090000A0C12BFF") or read(palette_transfer, 5) != bytes.fromhex("10A0C00000"):
        raise ValueError("Unreviewed X2 font/palette resource binding")
    font, palette = read(0x2BC1A0, 0x900), read(0x05C0A0, 32)
    metadata = dict(BitsPerPixel=2, TileCount=144, HardwareLayer="BG3", VramWordAddress=0,
        FontAsset="Capsules/X2/ArmorCapsuleFontX2.bin", PaletteAsset="Capsules/X2/ArmorCapsuleTextPaletteX2.bin",
        FontAddress="2BC1A0", FontSha256=hashlib.sha256(font).hexdigest().upper(),
        PaletteAddress="05C0A0", PaletteSha256=hashlib.sha256(palette).hexdigest().upper())
    spans = []
    for start, end in ((0x00CFF4, 0x00D05E), (0x80F7A9, 0x80F7AE), (0x02E50F, 0x02E813),
                       (0x00E6B3, 0x00EA36), (0x008707, 0x008792), (0x00810B, 0x008188),
                       (0x869672, 0x869674), (font_transfer, font_transfer+8),
                       (0x868296, 0x868298), (palette_transfer, palette_transfer+5)):
        raw = read(start, end-start)
        spans.append(dict(address=f"{start:06X}", bytes=raw.hex().upper(), sha256=hashlib.sha256(raw).hexdigest().upper()))
    asset = dict(Schema=1, Game="X2", RomSha1=SHA1, Font=metadata, Messages=messages)
    receipt = dict(schema=1, romSha1=SHA1, scenePool=dict(first=0x1818, end=0x1D18, stride=32,
        table="80F653", wrapper="80F7A9", entry="02E50F"), messages=scripts, font=metadata, source=spans,
        scope="X2 capsule text subset: no random glyph substitution, sound suppression, slow scroll or preserved palette/scroll flags. Default capsule programs use the shared X3-compatible bytecode subset; noncapsule text opcodes are not enabled.")
    return asset, receipt, font, palette


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    asset, receipt, font, palette = extract(args.rom)
    outputs = {Path("XSharp.Assets.X2/Capsules/ArmorCapsuleDialogueX2.json"): json.dumps(asset, indent=2) + "\n",
        Path("docs/parity/x2-capsule-dialogue-source.json"): json.dumps(receipt, indent=2) + "\n"}
    for path, content in outputs.items():
        if args.check:
            if path.read_text(encoding="utf-8") != content:
                raise ValueError("Stale X2 dialogue artifact: " + str(path))
        else:
            path.write_text(content, encoding="utf-8")
    for name, raw in (("ArmorCapsuleFontX2.bin", font), ("ArmorCapsuleTextPaletteX2.bin", palette)):
        path = Path("XSharp.Assets.X2/Capsules") / name
        if args.check:
            if path.read_bytes() != raw:
                raise ValueError("Stale X2 text art: " + str(path))
        else:
            path.write_bytes(raw)
    print("Verified" if args.check else "Extracted", "five X2 capsule programs and native BG3 assets")


if __name__ == "__main__":
    main()
