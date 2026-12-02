"""Rebuild small, revision-pinned sound call-site evidence; never writes a ROM."""
import argparse
import hashlib
import json
from pathlib import Path

REPO = Path(__file__).resolve().parents[1]
PROFILES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", {0x8088A2, 0x8088CD}),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", {0x00851E, 0x008549}),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", {0x018000, 0x01802B, 0x008579}),
}
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--rom-root", type=Path, default=REPO / "XSharp/Assets/ROMs")
parser.add_argument("--catalog", type=Path, default=REPO / "AudioExtractor/Data/native-sound-names.json")
parser.add_argument("--output", type=Path, default=REPO / "docs/native-content-sound-source.json")
args = parser.parse_args()
roms = {}
for game, (name, sha, _) in PROFILES.items():
    data = (args.rom_root / name).read_bytes()
    if len(data) % 32768 == 512:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != sha:
        raise ValueError("Unsupported ROM revision for " + game)
    roms[game] = data
records = []
for definition in json.loads(args.catalog.read_text(encoding="utf-8-sig")):
    game = definition["Game"]
    data = roms[game]
    calls = []
    for text in definition["Evidence"].split(";"):
        address = int(text, 16)
        if (address & 65535) < 32768:
            raise ValueError("Not a LoROM code address: " + text)
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        opcode = data[offset]
        target = ((address & 0xFF0000) | int.from_bytes(data[offset + 1:offset + 3], "little")) if opcode in (0x20, 0x4C) else int.from_bytes(data[offset + 1:offset + 4], "little")
        if opcode not in (0x20, 0x4C, 0x22, 0x5C) or (target & 0x7FFFFF) not in {x & 0x7FFFFF for x in PROFILES[game][2]}:
            raise ValueError("Evidence is not a native queue call: " + game + " " + text)
        span = data[offset - 16:offset + 8]
        calls.append(dict(address=text, target=f"{target:06X}", spanStart=f"{address - 16:06X}",
                          bytes=span.hex().upper(), sha256=hashlib.sha256(span).hexdigest().upper()))
    record = dict(game=game, romSha1=PROFILES[game][1], context=definition["Context"],
                  command=definition["Command"], name=definition["Name"], calls=calls)
    if definition.get("EvidenceNotes"):
        # Context prose is retained for reviewers, never accepted as a queue call.
        record["evidenceNotes"] = definition["EvidenceNotes"]
    if definition.get("DataEvidence"):
        tables = []
        for reference in definition["DataEvidence"]:
            address = int(reference["Address"], 16)
            length = reference["Length"]
            if address & 65535 < 32768 or not 1 <= length <= 256 or (address & 65535) + length > 65536:
                raise ValueError("Invalid bounded sound data table")
            offset = ((address >> 16) & 127) * 32768 + (address & 32767)
            span = data[offset:offset + length]
            digest = hashlib.sha256(span).hexdigest().upper()
            if len(span) != length or digest != reference["Sha256"]:
                raise ValueError("Sound data evidence differs from ROM: " + game + " " + reference["Address"])
            command_offset = reference["CommandOffset"]
            if not 0 <= command_offset < length or span[command_offset] != definition["Command"]:
                raise ValueError("Sound command differs from its reviewed ROM table")
            tables.append(dict(address=reference["Address"], length=length, bytes=span.hex().upper(),
                               sha256=digest, commandOffset=command_offset, purpose=reference["Purpose"]))
        record["dataEvidence"] = tables
    records.append(record)
args.output.write_text(json.dumps(dict(schema=1, method="tools/Export-NativeSoundEvidence.py; revision and queue-target validation", mappings=records), indent=2) + "\n", encoding="utf-8")
unique = {(r["game"], c["address"]) for r in records for c in r["calls"]}
print(f"Verified {len(records)} sound identities, {len(unique)} unique native queue call sites and {sum(len(r['calls']) for r in records)} command/call references.")
