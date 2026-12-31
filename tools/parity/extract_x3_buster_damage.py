"""Extract X3's default and reviewed enemy damage rows, indexed by original weapon id."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"


def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X3 ROM revision")
    def read(a, n):
        p = ((a >> 16) & 127) * 32768 + (a & 32767)
        return rom[p:p + n]
    table = 0x06E4A5
    address = table + int.from_bytes(read(table, 2), "little")
    row = read(address, 38)
    row1_address = table + int.from_bytes(read(table + 2, 2), "little")
    row1 = read(row1_address, 38)
    if len(row1) != 38 or [(i, v) for i, v in enumerate(row1) if v] != [(4, 0x80)]:
        raise ValueError("Unexpected receiver 01 response")
    row2_address = table + int.from_bytes(read(table + 4, 2), "little")
    row2 = read(row2_address, 38)
    if len(row2) != 38 or any(value >= 128 for value in row2):
        raise ValueError("Receiver 02 requires a special damage handler")
    row3_address = table + int.from_bytes(read(table + 6, 2), "little")
    row3 = read(row3_address, 38)
    if len(row3) != 38 or [(i, v) for i, v in enumerate(row3) if v >= 128] != [(8, 0x82)]:
        raise ValueError("Unexpected receiver 03 special response")
    row4_address = table + int.from_bytes(read(table + 8, 2), "little")
    row4 = read(row4_address, 38)
    row5_address = table + int.from_bytes(read(table + 10, 2), "little")
    row5 = read(row5_address, 38)
    if len(row5) != 38 or [(i, v) for i, v in enumerate(row5) if v >= 128] != [(8, 0x84)]:
        raise ValueError("Unexpected receiver 05 special response")
    row6_address = table + int.from_bytes(read(table + 12, 2), "little")
    row6 = read(row6_address, 38)
    if len(row6) != 38 or [(i, v) for i, v in enumerate(row6) if v >= 128] != [(8, 0x86)]:
        raise ValueError("Unexpected receiver 06 special response")
    row7_address = table + int.from_bytes(read(table + 14, 2), "little")
    row7 = read(row7_address, 38)
    if len(row7) != 38 or [(i, v) for i, v in enumerate(row7) if v >= 128] != [(i, 0x80) for i in (8, 14, 17, 23, 30)]:
        raise ValueError("Unexpected receiver 07 special response")
    row9_address = table + int.from_bytes(read(table + 18, 2), "little")
    row9 = read(row9_address, 38)
    if len(row9) != 38 or any(value >= 128 for value in row9):
        raise ValueError("Receiver 09 requires a special damage handler")
    row_d_address = table + int.from_bytes(read(table + 2 * 0x0D, 2), "little")
    row_d = read(row_d_address, 38)
    if len(row_d) != 38 or set(row_d) != {0, 0x80}:
        raise ValueError("Unexpected receiver 0D response")
    row_e_address = table + int.from_bytes(read(table + 2 * 0x0E, 2), "little")
    row_e = read(row_e_address, 38)
    if len(row_e) != 38 or any(value > 0x80 for value in row_e):
        raise ValueError("Unexpected receiver 0E special response")
    row_f_address = table + int.from_bytes(read(table + 2 * 0x0F, 2), "little")
    row_f = read(row_f_address, 38)
    if len(row_f) != 38 or any(value >= 0x80 for value in row_f):
        raise ValueError("Unexpected receiver 0F special response")
    row1a_address = table + int.from_bytes(read(table + 2 * 0x1A, 2), "little")
    row1a = read(row1a_address, 38)
    if len(row1a) != 38 or [(i, v) for i, v in enumerate(row1a) if v >= 128] != [(i, 0x80) for i in (14, 23, 30)]:
        raise ValueError("Unexpected receiver 1A response")
    row21_address = table + int.from_bytes(read(table + 2 * 0x21, 2), "little")
    row22_address = table + int.from_bytes(read(table + 2 * 0x22, 2), "little")
    row21, row22 = read(row21_address, 38), read(row22_address, 38)
    if len(row21) != 38 or max(row21) > 0x80 or len(row22) != 38 or set(row22) != {0, 0x80}:
        raise ValueError("Unexpected Worm Seeker-R receivers")
    spans = [(0x04CEDE, 0x04CF6A, "Receiver +28 selects row; weapon +0A indexes it. Negative entries dispatch special handlers; selected positive damage is subtracted from HP."),
             (table, table + 12, "First six receiver-row offsets, relative to06E4A5."),
             (address, address + 38, "Default receiver00: basic, dash and compound arm weapon columns."),
             (row1_address, row1_address + 38, "Receiver01 for Caterkiller charges. Column 04 reflects, others absorb without HP loss."),
             (row2_address, row2_address + 38, "Receiver02 shared by Crablaster and its attached discharge."),
             (row3_address, row3_address + 38, "Earth Commander rotor. Column 08 dispatches response 82 through 04:D00E."),
             (0x04D00E, 0x04D034, "Link special attack and receiver without ordinary damage."),
             (table + 12, table + 14, "Receiver 06 offset, relative to 06E4A5."),
             (row6_address, row6_address + 38, "Blady. Column 08 dispatches response 86 through 04:D00E."),
             (table + 14, table + 16, "Receiver 07 offset, relative to 06E4A5."),
             (row7_address, row7_address + 38, "Wild Tank shell. 80 reflects and 00 ignores."),
             (table + 18, table + 20, "Receiver 09 offset, relative to 06E4A5."),
             (row9_address, row9_address + 38, "Tombort. Nonlethal hits in columns 0A and 13 trigger falling."),
             (table + 26, table + 28, "Receiver 0D offset, relative to 06E4A5."),
             (row_d_address, row_d_address + 38, "Drimole-W drill responses. 80 reflects and 00 ignores."),
             (table + 28, table + 30, "Receiver 0E offset, relative to 06E4A5."),
             (row_e_address, row_e_address + 38, "Mine Tortoise after release. 80 reflects and 00 ignores."),
             (table + 30, table + 32, "Receiver 0F offset, relative to 06E4A5."),
             (row_f_address, row_f_address + 38, "Hamma Hamma guarding the Crawfish hatch."),
             (table + 66, table + 70, "Receiver 21 and 22 offsets, relative to 06E4A5."),
             (row21_address, row21_address + 38, "Worm Seeker-R head. Response 80 reflects."),
             (row22_address, row22_address + 38, "Links can ignore or reflect a hit."),
             (table + 52, table + 54, "Receiver 1A offset, relative to 06E4A5."),
             (row1a_address, row1a_address + 38, "Hotareeca body. Response 80 reflects the incoming weapon."),
             (0x04CFE4, 0x04D00E, "Negative entry dispatch and response 80. Attack 12 skips the reflection sound."),
             (row4_address, row4_address + 38, "Receiver04 for both Head Gunner types. Column 08 is a special handler."),
             (row5_address, row5_address + 38, "Receiver05 for Wall Cancer and Caterkiller. Column 08 dispatches response 84.")]
    return dict(schema=1, game="X3", romSha1=SHA1, commonRowAddress=f"{address:06X}", commonRowHex=row.hex().upper(),
        receiver01Address=f"{row1_address:06X}", receiver01Hex=row1.hex().upper(),
        receiver02Address=f"{row2_address:06X}", receiver02Hex=row2.hex().upper(),
        receiver03Address=f"{row3_address:06X}", receiver03Hex=row3.hex().upper(),
        receiver0DAddress=f"{row_d_address:06X}", receiver0DHex=row_d.hex().upper(),
        receiver0EAddress=f"{row_e_address:06X}", receiver0EHex=row_e.hex().upper(),
        receiver0FAddress=f"{row_f_address:06X}", receiver0FHex=row_f.hex().upper(),
        receiver21Address=f"{row21_address:06X}", receiver21Hex=row21.hex().upper(),
        receiver22Address=f"{row22_address:06X}", receiver22Hex=row22.hex().upper(),
        receiver1AAddress=f"{row1a_address:06X}", receiver1AHex=row1a.hex().upper(),
        receiver09Address=f"{row9_address:06X}", receiver09Hex=row9.hex().upper(),
        receiver06Address=f"{row6_address:06X}", receiver06Hex=row6.hex().upper(),
        receiver07Address=f"{row7_address:06X}", receiver07Hex=row7.hex().upper(),
        receiver05Address=f"{row5_address:06X}", receiver05Hex=row5.hex().upper(),
        receiver04Address=f"{row4_address:06X}", receiver04Hex=row4.hex().upper(),
        weapons={"normal": 0, "semi": 1, "charged": 3, "dashNormal": 6, "armOrb": 29, "crossCore": 31, "crossRay": 32},
        damage={"normal": row[0], "semi": row[1], "charged": row[3], "dashNormal": row[6],
                "armOrb": row[29], "crossCore": row[31], "crossRay": row[32]},
        scope="Default common receiver, receiver02, receiver03, receiver04, receiver05, receiver07, receiver09, receiver0D, receiver0E, receiver0F, receiver1A, receiver21 and receiver22. Boss/special receiver rows and high-bit handler entries are not universal outgoing damage.",
        source=[dict(address=f"{a:06X}", bytes=read(a, b-a).hex().upper(), interpretation=note) for a,b,note in spans])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    data = extract(args.rom.read_bytes())
    values = ", ".join(str(x) for x in bytes.fromhex(data["commonRowHex"]))
    row3_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver03Hex"]))
    code = "// Generated by tools/parity/extract_x3_buster_damage.py; do not edit.\n" + \
        f"// X3 USA SHA-1 {SHA1}; default receiver00 at ${data['commonRowAddress']}.\n" + \
        "namespace XSharp.Engine.Players;\n\ninternal static class X3BusterDamageData\n{\n" + \
        f"    private static readonly byte[] row = [{values}];\n" + \
        f"    internal static System.ReadOnlySpan<byte> Receiver03 => [{row3_values}];\n" + \
        "    internal static byte Common(byte weapon) => weapon < row.Length ? row[weapon] : throw new System.ArgumentOutOfRangeException(nameof(weapon));\n}\n"
    row1_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver01Hex"]))
    row2_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver02Hex"]))
    row21_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver21Hex"]))
    row22_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver22Hex"]))
    row1a_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver1AHex"]))
    row_e_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver0EHex"]))
    row_f_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver0FHex"]))
    row_d_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver0DHex"]))
    row9_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver09Hex"]))
    row6_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver06Hex"]))
    row7_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver07Hex"]))
    row5_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver05Hex"]))
    row4_values = ", ".join(str(x) for x in bytes.fromhex(data["receiver04Hex"]))
    enemy_code = f"""// Generated by tools/parity/extract_x3_buster_damage.py; do not edit.
// X3 USA SHA-1 {SHA1}; receiver02 at ${data['receiver02Address']}.
namespace XSharp.Enemies.X3;

internal static class X3EnemyDamageData
{{
    internal static System.ReadOnlySpan<byte> Receiver01 => [{row1_values}];
    internal static System.ReadOnlySpan<byte> Receiver02 => [{row2_values}];
    internal static System.ReadOnlySpan<byte> Receiver03 => [{row3_values}];
    internal static System.ReadOnlySpan<byte> Receiver04 => [{row4_values}];
    internal static System.ReadOnlySpan<byte> Receiver05 => [{row5_values}];
    internal static System.ReadOnlySpan<byte> Receiver06 => [{row6_values}];
    internal static System.ReadOnlySpan<byte> Receiver07 => [{row7_values}];
    internal static System.ReadOnlySpan<byte> Receiver09 => [{row9_values}];
    internal static System.ReadOnlySpan<byte> Receiver0D => [{row_d_values}];
    internal static System.ReadOnlySpan<byte> Receiver0E => [{row_e_values}];
    internal static System.ReadOnlySpan<byte> Receiver0F => [{row_f_values}];
    internal static System.ReadOnlySpan<byte> Receiver1A => [{row1a_values}];
    internal static System.ReadOnlySpan<byte> Receiver21 => [{row21_values}];
    internal static System.ReadOnlySpan<byte> Receiver22 => [{row22_values}];
}}
"""
    outputs = {root / "XSharp.Enemies.X3/X3EnemyDamageData.g.cs": enemy_code,
               root / "docs/parity/x3-buster-damage-source.json": json.dumps(data, indent=2) + "\n",
               root / "XSharp/Engine/Players/X3BusterDamageData.g.cs": code}
    for path, content in outputs.items():
        if args.check:
            equal = json.loads(path.read_text(encoding="utf-8")) == json.loads(content) if path.suffix == ".json" else path.read_text(encoding="utf-8") == content
            if not equal: raise ValueError(f"Stale X3 damage metadata: {path.name}")
        else: path.write_text(content, encoding="utf-8")
    print("Verified" if args.check else "Extracted", "X3 default and enemy damage rows")


if __name__ == "__main__": main()
