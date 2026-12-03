"""Extract X1 capsule programs, native BG3 font/palette and window/text source."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"


def extract(path):
    rom = path.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 ROM revision")

    def read(address, length):
        offset = (address >> 16 & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + length]
        if len(data) != length:
            raise ValueError("Truncated X1 window source")
        return data

    # Pool identity is essential: normal enemy2A is87:9B70; small-pool2A
    # dispatches through80:F423 ->80:F51D ->83:F51A, not83:F781's curtain.
    wrapper = int.from_bytes(read(0x80F3CF + 0x2A * 2, 2), "little") | 0x800000
    if wrapper != 0x80F51D or read(wrapper, 5) != bytes.fromhex("221AF58360"):
        raise ValueError("Unreviewed small-pool window dispatcher")
    messages, scripts = [], []
    args = {0x80: 0, 0x81: 0, 0x82: 0, 0x83: 1, 0x86: 1, 0x87: 1, 0x88: 1, 0x89: 2, 0x8A: 0}
    for mid in (0x0B, 0x0C, 0x0D, 0x0E, 0x19):
        start = 0x840000 | int.from_bytes(read(0x84C886 + mid * 2, 2), "little")
        pointer, commands = start, []
        while pointer - start < 1024:
            opcode = read(pointer, 1)[0]
            argc = 0 if opcode < 128 or opcode >= 192 else args.get(opcode)
            if argc is None:
                raise ValueError(f"Unreviewed X1 capsule opcode {opcode:02X}")
            operands = list(read(pointer + 1, argc))
            if opcode >= 128:
                commands.append(dict(offset=pointer-start, opcode=opcode, operands=operands))
            pointer += 1 + argc
            if opcode == 0x82:
                break
        else:
            raise ValueError("Unterminated X1 capsule program")
        program = read(start, pointer - start)
        digest = hashlib.sha256(program).hexdigest().upper()
        messages.append(dict(Id=mid, Address=f"{start:06X}", Program=program.hex().upper(), Sha256=digest))
        scripts.append(dict(message=mid, address=f"{start:06X}", length=len(program), sha256=digest, commands=commands))
    # Resource0E's raw AB:F0E0 page is Japanese, not the English stage font.
    # The common compressed graphics config loads ID0F at VRAM word0080:
    # sixteen blank tiles precede the240 decoded tiles. MegaEDX.LoadFont's
    # fontCache+400h placement independently records this glyph-index bias.
    font_transfer = 0x86F63F
    if read(font_transfer, 6) != bytes.fromhex("0F000F8080FF") or read(0x86F742, 5) != bytes.fromhex("000FB4E99C"):
        raise ValueError("Unreviewed X1 English font graphics binding")
    compressed_offset = (0x9CE9B4 >> 16 & 127) * 32768 + (0x9CE9B4 & 32767)
    cursor, decoded = compressed_offset, bytearray()
    for _ in range(0xF00 // 8):
        control, repeated = rom[cursor:cursor + 2]
        cursor += 2
        for bit in range(7, -1, -1):
            if control & (1 << bit):
                decoded.append(rom[cursor])
                cursor += 1
            else:
                decoded.append(repeated)
    font = bytes(0x100) + decoded
    palette_transfer = 0x860000 | int.from_bytes(read(0x868133 + 0x12, 2), "little")
    if read(palette_transfer, 5) != bytes.fromhex("2040D10000"):
        raise ValueError("Unreviewed X1 text palette transfer")
    palette = read(0x85D140, 64)
    metadata = dict(BitsPerPixel=2, TileCount=256, PaletteColors=32, HardwareLayer="BG3", VramWordAddress=0,
        FontAsset="Capsules/X1/ArmorCapsuleFontX1.bin", PaletteAsset="Capsules/X1/ArmorCapsuleTextPaletteX1.bin",
        FontAddress="9CE9B4", GraphicsId=0x0F, DecodedBytes=0xF00, LeadingBlankTiles=16,
        NativeVramWordAddress=0x80, CompressedBytes=cursor-compressed_offset,
        FontSha256=hashlib.sha256(font).hexdigest().upper(),
        PaletteAddress="85D140", PaletteSha256=hashlib.sha256(palette).hexdigest().upper())
    source = []
    for start, end in [(0x80D35B, 0x80D380), (0x80F423, 0x80F425), (0x80F51D, 0x80F522),
                       (0x83F51A, 0x83F74A), (0x83F74A, 0x83F781),
                       (0x88A84A, 0x88A86B), (0x80E833, 0x80E84A), (0x80E9EE, 0x80EA1D),
                       (0x80E6C7, 0x80E9EE), (0x8082C8, 0x808332), (0x808A87, 0x808B19),
                       (0x86F742, 0x86F747), (font_transfer, font_transfer + 6),
                       (0x9CE9B4, 0x9CE9B4 + cursor - compressed_offset),
                       (0x868145, 0x868147), (palette_transfer, palette_transfer + 5)]:
        raw = read(start, end - start)
        source.append(dict(address=f"{start:06X}", bytes=raw.hex().upper(), sha256=hashlib.sha256(raw).hexdigest().upper()))
    receipt = dict(schema=1, romSha1=SHA1, pool="small", actor=0x2A, entry="83F51A",
                center=[128, 80], targetHalfExtents=[88, 48], paletteTransfer=0x12,
                paletteAlreadyPresentStage=5, messages=scripts, font=metadata, source=source,
                scope="Five ordinary/Hadouken capsule messages, native BG3 font/palette, window and text tasks. Full world-scene integration and original rendered equivalence remain separate.")
    asset = dict(Schema=1, Game="X1", RomSha1=SHA1, Font=metadata, Messages=messages)
    return asset, receipt, font, palette


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    asset, receipt, font, palette = extract(args.rom)
    outputs = {Path("docs/parity/x1-capsule-dialogue-source.json"): json.dumps(receipt, indent=2) + "\n",
        Path("XSharp.Assets.X1/Capsules/ArmorCapsuleDialogueX1.json"): json.dumps(asset, indent=2) + "\n"}
    for path, text in outputs.items():
        if args.check:
            if path.read_text(encoding="utf-8") != text:
                raise ValueError("Stale X1 capsule dialogue asset: " + str(path))
        else:
            path.write_text(text, encoding="utf-8")
    for name, data in (("ArmorCapsuleFontX1.bin", font), ("ArmorCapsuleTextPaletteX1.bin", palette)):
        path = Path("XSharp.Assets.X1/Capsules") / name
        if args.check:
            if path.read_bytes() != data:
                raise ValueError("Stale X1 capsule font/palette: " + str(path))
        else:
            path.write_bytes(data)
    print("Verified" if args.check else "Extracted", "five X1 capsule programs, BG3 font/palette and source")


if __name__ == "__main__":
    main()
