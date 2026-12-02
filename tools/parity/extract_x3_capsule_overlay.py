"""Regenerate X3 capsule reward-overlay/walkout timelines and pinned evidence.

This extracts data, not a generic assembly-to-C# translation. The reviewed
controller lives in X3ArmorCapsuleOverlayControl. No ROM is needed at runtime.
"""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"


def extract(path):
    rom = path.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X3 ROM revision")

    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + size]
        if len(data) != size:
            raise ValueError("Truncated X3 capsule data")
        return data

    sheets = []
    for part, sheet in zip(("helmet", "arms", "body", "legs"), range(0x8D, 0x91)):
        table = int.from_bytes(read(0x3F8000 + sheet * 3, 3), "little")
        animations = []
        for selector in range(3):
            offset = int.from_bytes(read(table + selector * 2, 2), "little")
            pointer = (table & 0xFF0000) | ((table + offset) & 65535)
            entries, visited = [], {}
            while pointer not in visited:
                if len(entries) >= 128:
                    raise ValueError("Unexpected unbounded overlay script")
                visited[pointer] = len(entries)
                duration, flags, image = read(pointer, 3)
                if not duration:
                    raise ValueError("Unexpected zero-duration overlay entry")
                next_pointer = pointer + 3
                if flags & 128:
                    next_pointer = (pointer & 0xFF0000) | ((next_pointer +
                        int.from_bytes(read(next_pointer, 2), "little", signed=True)) & 65535)
                entries.append(dict(address=f"{pointer:06X}", duration=duration,
                    flags=flags, image=image, nextAddress=f"{next_pointer:06X}"))
                pointer = next_pointer
            animations.append(dict(selector=selector, entries=entries, loop=visited[pointer]))
        frame_table = int.from_bytes(read(0x8D8000 + sheet * 3, 3), "little")
        frame_tables = [int.from_bytes(read(0x8D8000 + index * 3, 3), "little") for index in range(256)]
        frame_extent = min(pointer for pointer in frame_tables if pointer > frame_table) - frame_table
        if frame_extent != 90:
            raise ValueError("Unexpected X3 part overlay frame-table extent")
        frames = []
        for index in range(frame_extent // 3):
            address = int.from_bytes(read(frame_table + index * 3, 3), "little")
            count = read(address, 1)[0]
            if not 1 <= count <= 128:
                raise ValueError("Invalid X3 overlay sprite assembly")
            data = read(address, 1 + count * 4)
            frames.append(dict(index=index, address=f"{address:06X}", parts=count,
                bytes=data.hex().upper(), sha256=hashlib.sha256(data).hexdigest().upper()))
        if any(entry["image"] >= len(frames) for animation in animations for entry in animation["entries"]):
            raise ValueError("Overlay animation references an absent source image")
        resource = 0xC0 + (sheet - 0x8D) * 2
        resource_table = 0x86F3C3 + resource
        load = 0x860000 | int.from_bytes(read(resource_table, 2), "little")
        transfer = read(load, 6)
        if transfer[0] != 0x94 + sheet - 0x8D or transfer[5] != 0xFF:
            raise ValueError("Unexpected X3 overlay dynamic-graphics binding")
        sheets.append(dict(part=part, sheet=sheet, table=f"{table:06X}", animations=animations,
            frameTable=f"{frame_table:06X}", frames=frames,
            graphics=dict(request=resource, tableEntry=f"{resource_table:06X}", loadAddress=f"{load:06X}",
                bytes=transfer.hex().upper(), graphicsId=transfer[0])))
    # All four sheets currently share script addresses but select different art.
    # Reject a changed association rather than silently applying helmet timing.
    if any(s["animations"] != sheets[0]["animations"] for s in sheets[1:]):
        raise ValueError("Part overlay timelines are no longer shared")
    walkouts = []
    input_bits = {0x8000: "JUMP", 0x4000: "SHOT", 0x0800: "UP", 0x0200: "LEFT", 0x0100: "RIGHT", 0x0080: "DASH", 0x0020: "LWS"}
    for stage in [*range(1, 9), 10]:
        offset = read(0x86CD09 + stage, 1)[0]
        pointer = 0x86CD09 + offset
        entries = []
        while read(pointer, 1)[0] != 0xFF:
            duration = read(pointer, 1)[0]
            held = int.from_bytes(read(pointer + 1, 2), "little")
            if not duration or len(entries) >= 32 or held & ~sum(input_bits):
                raise ValueError("Unexpected capsule walkout input")
            entries.append(dict(address=f"{pointer:06X}", duration=duration, nativeHeld=held,
                keys=[name for bit, name in input_bits.items() if held & bit]))
            pointer += 3
        walkouts.append(dict(stage=stage, entries=entries))
    spans = []
    for start, end in ((0x05C6C7, 0x05C837), (0x13C00B, 0x13C071), (0x86BBFD, 0x86BC06), (0x04B94A, 0x04B9B2),
                       (0x86CDDB, 0x86CDE3), (0x3FDD00, 0x3FDD76),
                       (0x13C278, 0x13C46F), (0x86CD09, 0x86CD9F),
                       (0x038FA4, 0x038FE2), (0x86F483, 0x86F48B), (0x86F6CC, 0x86F6E4),
                       (0x88D8F9, 0x88D8FB), (0x88DC63, 0x88DC67), (0x00B2DB, 0x00B3A8)):
        data = read(start, end - start)
        spans.append(dict(address=f"{start:06X}", bytes=data.hex().upper(),
            sha256=hashlib.sha256(data).hexdigest().upper()))
    receipt = dict(schema=1, romSha1=SHA1, sheets=sheets, walkouts=walkouts, source=spans,
        hyperChip=dict(nativeReward=8, parts=["helmet", "arms", "body", "legs"],
            firstSelectorInbound=0, firstSelectorOutbound=1, subsequentSelector=2,
            sourceSwitch="05C76E..05C78F", resamplePosition=False, repeatInitialLoadWait=False),
        scope="Part/chip and Hyper Chip overlay timelines. Hyper Chip world admission, outer scene and complete palette projection remain separate.")
    lines = ["// Generated by tools/parity/extract_x3_capsule_overlay.py; do not edit.",
        f"// X3 USA SHA-1 {SHA1}. Runtime requires no ROM.",
        "namespace XSharp.Engine.Players;", "", "internal static class X3ArmorCapsuleOverlayData", "{",
        "    internal readonly record struct Entry(byte Duration, byte Flags, byte Image);" ]
    for animation in sheets[0]["animations"]:
        selector = animation["selector"]
        lines.append(f"    internal static readonly Entry[] Animation{selector} =")
        lines.append("    [")
        for entry in animation["entries"]:
            lines.append(f'        new({entry["duration"]}, 0x{entry["flags"]:02X}, 0x{entry["image"]:02X}), // {entry["address"]}')
        lines.extend(["    ];", f'    internal const int Loop{selector} = {animation["loop"]};'])
    lines.append("}")
    lines.extend(["", "internal static class X3ArmorCapsuleWalkoutData", "{",
        "    internal readonly record struct Entry(byte Duration, Keys Held);"])
    for walkout in walkouts:
        entries = []
        for entry in walkout["entries"]:
            keys = " | ".join("Keys." + name for name in entry["keys"]) or "Keys.NONE"
            entries.append(f'new({entry["duration"]}, {keys})')
        lines.append(f'    private static readonly Entry[] Stage{walkout["stage"]} = [{", ".join(entries)}];')
    lines.extend(["    internal static Entry[] Get(int stage) => stage switch", "    {"])
    for walkout in walkouts:
        lines.append(f'        {walkout["stage"]} => Stage{walkout["stage"]},')
    lines.extend(["        _ => throw new System.ArgumentOutOfRangeException(nameof(stage))", "    };", "}"])
    return receipt, "\n".join(lines) + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    receipt, code = extract(args.rom)
    outputs = {
        Path("docs/parity/x3-capsule-overlay-source.json"): json.dumps(receipt, indent=2) + "\n",
        Path("XSharp/Engine/Players/X3ArmorCapsuleOverlayData.g.cs"): code,
    }
    for path, content in outputs.items():
        if args.check:
            if path.read_text(encoding="utf-8") != content:
                raise ValueError(f"Stale capsule overlay artifact: {path}")
        else:
            path.write_text(content, encoding="utf-8")
    print("Verified" if args.check else "Extracted", "four X3 part overlay sheets, three shared timelines and nine walkouts")


if __name__ == "__main__":
    main()
