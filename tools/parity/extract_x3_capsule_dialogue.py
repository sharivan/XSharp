"""Extract X3 capsule dialogue bytecode and retain the reviewed window/text source."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"
MESSAGE_IDS = [0x0B, 0x0C, 0x0D, 0x0E, 0x14, 0x40, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46, 0x47]
ARGUMENTS = {0x80: 0, 0x81: 0, 0x82: 0, 0x86: 1, 0x87: 1, 0x88: 1, 0x89: 2, 0x8A: 0}


def extract(path):
    rom = path.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X3 ROM revision")

    def read(address, length):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        result = rom[offset:offset + length]
        if len(result) != length:
            raise ValueError("Truncated dialogue source")
        return result

    messages, scripts = [], []
    for message_id in MESSAGE_IDS:
        start = 0x390000 | int.from_bytes(read(0x39C1BC + message_id * 2, 2), "little")
        address, commands = start, []
        while True:
            if address - start >= 1024:
                raise ValueError("Unterminated dialogue program")
            opcode = read(address, 1)[0]
            argc = 0 if opcode < 128 or opcode >= 192 else ARGUMENTS.get(opcode)
            if argc is None:
                raise ValueError(f"Unreviewed dialogue opcode {opcode:02X} at {address:06X}")
            operands = list(read(address + 1, argc))
            if opcode >= 128:
                commands.append(dict(offset=address-start, opcode=opcode, operands=operands))
            address += 1 + argc
            if opcode == 0x82:
                break
        data = read(start, address - start)
        digest = hashlib.sha256(data).hexdigest().upper()
        messages.append(dict(Id=message_id, Address=f"{start:06X}", Program=data.hex().upper(), Sha256=digest))
        scripts.append(dict(message=message_id, address=f"{start:06X}", length=len(data), sha256=digest, commands=commands))
    spans = []
    for start, end in ((0x02F9E3, 0x02FBDD), (0x02FBDD, 0x02FCB1),
                       (0x02FCB1, 0x02FD1E), (0x00E624, 0x00E97B), (0x00E97B, 0x00E9AA),
                       (0x00810B, 0x00815A), (0x008162, 0x008183), (0x0081A3, 0x0081AF)):
        data = read(start, end-start)
        spans.append(dict(address=f"{start:06X}", bytes=data.hex().upper(), sha256=hashlib.sha256(data).hexdigest().upper()))
    font_transfer = 0x860000 | int.from_bytes(read(0x8697BB, 2), "little")
    if read(font_transfer, 8) != bytes.fromhex("0009000000803EFF"):
        raise ValueError("Unexpected font transfer for resource0E")
    palette_transfer = 0x860000 | int.from_bytes(read(0x86829C, 2), "little")
    if read(palette_transfer, 5) != bytes.fromhex("10A0A60000"):
        raise ValueError("Unexpected text palette load for resource11C")
    font, palette = read(0x3E8000, 0x900), read(0x0CA6A0, 32)
    metadata = dict(BitsPerPixel=2, TileCount=144, HardwareLayer="BG3", VramWordAddress=0,
        FontAsset="Capsules/X3/ArmorCapsuleFontX3.bin", PaletteAsset="Capsules/X3/ArmorCapsuleTextPaletteX3.bin",
        FontAddress="3E8000", FontSha256=hashlib.sha256(font).hexdigest().upper(),
        PaletteAddress="0CA6A0", PaletteSha256=hashlib.sha256(palette).hexdigest().upper())
    for address, length in ((0x8697BB, 2), (font_transfer, 8), (0x86829C, 2), (palette_transfer, 5),
                            (0x00872F, 0x9E), (0x01805B, 0x58)):
        data = read(address, length)
        spans.append(dict(address=f"{address:06X}", bytes=data.hex().upper(), sha256=hashlib.sha256(data).hexdigest().upper()))
    asset = dict(Schema=1, Game="X3", RomSha1=SHA1, Font=metadata, Messages=messages)
    receipt = dict(schema=1, romSha1=SHA1, messages=scripts, font=metadata, source=spans,
        scope="Thirteen ordinary/Hyper Chip capsule messages, native BG3 font/palette and shared actor2A/text-task source. Runtime world integration and original rendered-cutscene equivalence remain separate.")
    return asset, receipt, font, palette


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    asset, receipt, font, palette = extract(args.rom)
    outputs = {Path("XSharp.Assets.X3/Capsules/ArmorCapsuleDialogueX3.json"): asset,
               Path("docs/parity/x3-capsule-dialogue-source.json"): receipt}
    for path, value in outputs.items():
        text = json.dumps(value, indent=2) + "\n"
        if args.check:
            if path.read_text(encoding="utf-8") != text:
                raise ValueError(f"Stale dialogue extraction: {path}")
        else:
            path.write_text(text, encoding="utf-8")
    for name, data in (("ArmorCapsuleFontX3.bin", font), ("ArmorCapsuleTextPaletteX3.bin", palette)):
        path = Path("XSharp.Assets.X3/Capsules") / name
        if args.check:
            if path.read_bytes() != data:
                raise ValueError(f"Stale text art: {path}")
        else:
            path.write_bytes(data)
    print("Verified" if args.check else "Extracted", "thirteen X3 capsule programs, native BG3 font/palette and source receipts")


if __name__ == "__main__":
    main()
