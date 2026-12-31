"""Extract the reviewed X3 basic-buster animation, gun and collision metadata.

This is a revision-pinned data extractor, not an assembly transpiler. The generated
C# metadata has no dependency on a ROM, emulator, renderer or audio device.
"""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"
SPANS = [
    (0x0187B8, 0x018851, "Effect34 charged/fused trail: one unused RNG advance, signed deceleration, subid-indexed Y offset, parent-crossing retirement and marker lifetime."),
    (0x0188D2, 0x018AE9, "Normal/semi buster dispatch, movement, reflection and impact."),
    (0x018AE9, 0x018B6B, "Dash lemon id06: immediate +/-0600 velocity, no horizontal acceleration, reflected shot gains 0040 downward gravity before motion."),
    (0x018B6B, 0x018C24, "X/Zero gun-position lookup; integer writes retain weapon-slot fractions."),
    (0x018FA2, 0x019143, "Basic fully charged shot dispatch, anchoring, flight, impact and visual trail emission."),
    (0x01C0E8, 0x01C3FD, "Arm orb id1D: core plus three orbiters, delayed acceleration, parent attachment, detached motion and trail-drain lifetime."),
    (0x01C3FD, 0x01C4D0, "Orb parent validity, collision with eligible flying id03 full shot, fusion animation and five-piece emission."),
    (0x01C4D0, 0x01C54D, "Private WRAM per-orbiter trail ring initialization, recording, and small-object trail allocation; retained for the future presentation adapter."),
    (0x01C54D, 0x01C6CD, "Cross-shot id1F/20 initialization, signed acceleration, pre-movement velocity cap, impact and delayed removal."),
    (0x01C6CD, 0x01C743, "Periodic cross-shot trail emission and history references; retained separately from device-free projectile motion."),
    (0x01C743, 0x01C763, "Cross-shot impact selects an independent sprite/script family from BBD2."),
    (0x04D781, 0x04D88B, "Integer impact positioning: half the inclusive overlap from the nearer enemy edge; retain projectile coordinate on the fallback branch."),
    (0x04AB61, 0x04AD88, "Charge dispatcher: palette first; charged-shot (+7D)/death/control gates; held counter at +57; intermediate 14, full 50, arm double 8C and cross C8 transitions. Native arm branches require armor bit02."),
    (0x04ADCA, 0x04AF67, "Charge release state admission, upgraded stored-shot continuation and two-update palette clock."),
    (0x0493FC, 0x0494EA, "Ground charge states4A/4C: fresh Jump invokes 986B and requests air charge4E/50, including when entered from an air-dash release."),
    (0x04986B, 0x049885, "Charge-state jump stores animation subphase in +90, +2F=08, gravity40, upward velocity0553, then resets motion state."),
    (0x04989B, 0x049C31, "Air charge states4E/50: delayed entry, retained animation subphase on landing, horizontal input, wall/dash admission, fire markers and second-shot buffering."),
    (0x049C86, 0x049CDC, "Stored arm emissions: first id1D, second id01/id03, independent stored-slot clear, and shared native sound05 even for the semi-charge second shot."),
    (0x04A62A, 0x04A63C, "Held Left/Right updates the facing used by air-firing horizontal motion."),
    (0x04AFA6, 0x04AFBE, "Air-firing horizontal input reapplies the retained +5C speed after clearing VX."),
    (0x04B905, 0x04B90F, "Jump/support-loss motion helper resets +5C to walking speed0178."),
    (0x02D636, 0x02D6B3, "Shared camera-relative object bounds."),
    (0x02D6F8, 0x02D73A, "Accelerate, then move; caller clamps the stored velocity afterward."),
    (0x02D7C2, 0x02D7F3, "Signed per-axis acceleration used by detached orbiters and fused rays."),
]


def extract(rom):
    actual = hashlib.sha1(rom).hexdigest().upper()
    if actual != SHA1:
        raise ValueError(f"Unsupported X3 ROM revision: {actual}")

    def read(address, count):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + count]
        if len(data) != count:
            raise ValueError("Truncated source metadata")
        return data

    def number(address, count):
        return int.from_bytes(read(address, count), "little")

    animations = []
    for sheet, selectors in [(8, [4]), (14, range(4)), (158, range(5)), (77, range(4)), (78, range(4)),
                             (58,range(6)), (84,range(2)), (100,[0]), (101,range(3)), (0,range(42,80))]:
        table = number(0x3F8000 + sheet * 3, 3)
        for selector in selectors:
            address = (table & 0xFF0000) | ((table + number(table + selector * 2, 2)) & 65535)
            first = address
            seen = {}
            entries = []
            while address not in seen:
                if len(entries) > 128:
                    raise ValueError("Animation budget exceeded")
                seen[address] = len(entries)
                entry = list(read(address, 3))
                entries.append(entry)
                address += 3
                if entry[1] & 128:
                    address = (address & 0xFF0000) | ((address + int.from_bytes(read(address, 2), "little", signed=True)) & 65535)
            animations.append(dict(sheet=sheet, selector=selector, address=first,
                                   entries=entries, loop=seen[address]))
    data = dict(schema=1, romSha1=SHA1, animations=animations,
                gunImages=list(read(0x399000, 100)), gunOffsets=list(read(0x399064, 60)),
                zeroGunImages=list(read(0x399161, 120)), zeroGunOffsets=list(read(0x3991D9, 76)),
                semiHitboxes=list(read(0x06B7FF, 24)), chargedHitboxes=list(read(0x06B867, 8)),
                trailOffsets=list(read(0x06B7E7,16)), trailSpeeds=list(read(0x06B7F7,4)),
                armOrbHitboxes=list(read(0x06BB1A,8)), armOrbOffsets=list(read(0x06BB22,6)),
                armOrbSeeds=list(read(0x06BB28,4)), armOrbDetach=list(read(0x06BB30,2)),
                armOrbPattern=list(read(0x06BB37,97)),
                armCrossHitboxes=list(read(0x06BB98,8)), armCrossMotion=list(read(0x06BBA0,40)),
                armCrossStart=list(read(0x06BBCA,8)), armCrossImpact=list(read(0x06BBD2,8)),
                source=[dict(address=f"{start:06X}", length=end-start,
                             bytes=read(start, end-start).hex().upper(), interpretation=note)
                        for start, end, note in SPANS])
    return data


def render(data):
    text = ["// Generated by tools/parity/extract_x3_buster.py; do not edit.",
            f"// X3 USA SHA-1 {SHA1}.", "namespace XSharp.Engine.Players;", "",
            "internal readonly record struct X3BusterAnimationEntry(byte Duration, byte Flags, byte Frame);",
            "internal sealed record X3BusterAnimationScript(ushort Address, X3BusterAnimationEntry[] Entries, int Loop);",
            "internal static class X3BusterAnimationData", "{",
            "    internal static X3BusterAnimationScript Get(byte sheet, byte selector) => (sheet, selector) switch", "    {"]
    for anim in data["animations"]:
        entries = ", ".join(f"new({t}, 0x{f:02X}, {i})" for t, f, i in anim["entries"])
        text.append(f"        ({anim['sheet']}, {anim['selector']}) => new(0x{anim['address'] & 65535:04X}, [{entries}], {anim['loop']}),")
    text += ["        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))", "    };"]
    for name, key in [("GunImages", "gunImages"), ("GunOffsets", "gunOffsets"),
                      ("ZeroGunImages", "zeroGunImages"), ("ZeroGunOffsets", "zeroGunOffsets"),
                      ("SemiHitboxes", "semiHitboxes"), ("ChargedHitboxes", "chargedHitboxes"),
                      ("TrailOffsets", "trailOffsets"), ("TrailSpeeds", "trailSpeeds"),
                      ("ArmOrbHitboxes","armOrbHitboxes"), ("ArmOrbOffsets","armOrbOffsets"),
                      ("ArmOrbSeeds","armOrbSeeds"), ("ArmOrbDetach","armOrbDetach"), ("ArmOrbPattern","armOrbPattern"),
                      ("ArmCrossHitboxes","armCrossHitboxes"), ("ArmCrossMotion","armCrossMotion"),
                      ("ArmCrossStart","armCrossStart"), ("ArmCrossImpact","armCrossImpact")]:
        text.append(f"    internal static readonly byte[] {name} = [{', '.join(map(str, data[key]))}];")
    return "\n".join(text + ["}", ""])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    data = extract(args.rom.read_bytes())
    outputs = {Path("docs/parity/x3-basic-buster-source.json"): json.dumps(data, indent=2) + "\n",
               Path("XSharp/Engine/Players/X3BusterAnimationData.g.cs"): render(data)}
    for path, content in outputs.items():
        if args.check:
            if path.read_text(encoding="utf-8") != content:
                raise SystemExit(f"Generated metadata differs: {path}")
        else:
            path.write_text(content, encoding="utf-8")
    print("Verified X3 buster metadata." if args.check else "Extracted X3 buster metadata.")


if __name__ == "__main__":
    main()
